using System;
using System.Collections.Generic;
using System.Linq;
using MaatLib.Finance.Internal;

namespace MaatLib.Finance.Febraban
{
    /// <summary>Tipo de conteúdo de um campo CNAB.</summary>
    /// <remarks>FEBRABAN, Layout Padrão CNAB 240: campos numéricos (Num) alinhados à direita com zeros e alfanuméricos (Alfa) à esquerda com espaços.</remarks>
    public enum CnabFieldType
    {
        /// <summary>Só dígitos.</summary>
        Numeric = 0,

        /// <summary>Qualquer caractere.</summary>
        Alphanumeric = 1,
    }

    /// <summary>Papel de um registro no arquivo CNAB.</summary>
    /// <remarks>FEBRABAN, Layout Padrão CNAB 240, tipos de registro 0, 1, 3, 5 e 9; no CNAB 400, registros 0, 1 e 9.</remarks>
    public enum CnabRecordRole
    {
        /// <summary>Header de arquivo.</summary>
        FileHeader = 0,

        /// <summary>Header de lote.</summary>
        BatchHeader = 1,

        /// <summary>Detalhe (segmento).</summary>
        Detail = 2,

        /// <summary>Trailer de lote.</summary>
        BatchTrailer = 3,

        /// <summary>Trailer de arquivo.</summary>
        FileTrailer = 4,
    }

    /// <summary>Campo de largura fixa de um registro CNAB.</summary>
    /// <remarks>As posições seguem os manuais: começam em 1 e incluem o início.</remarks>
    /// <example>
    /// <code>
    /// var amount = new CnabField("Valor", 86, 15, CnabFieldType.Numeric);
    /// </code>
    /// </example>
    public sealed class CnabField
    {
        /// <summary>Cria o campo.</summary>
        /// <param name="name">Nome do campo.</param>
        /// <param name="start">Posição inicial, a partir de 1.</param>
        /// <param name="length">Quantidade de posições.</param>
        /// <param name="type">Tipo de conteúdo.</param>
        /// <exception cref="ArgumentNullException"><paramref name="name"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="start"/> ou <paramref name="length"/> menor que 1.</exception>
        public CnabField(string name, int start, int length, CnabFieldType type)
        {
            Name = Guard.NotNull(name, nameof(name));
            Start = start >= 1 ? start : throw new ArgumentOutOfRangeException(nameof(start));
            Length = length >= 1 ? length : throw new ArgumentOutOfRangeException(nameof(length));
            Type = type;
        }

        /// <summary>Nome do campo.</summary>
        public string Name { get; }

        /// <summary>Posição inicial, a partir de 1.</summary>
        public int Start { get; }

        /// <summary>Quantidade de posições.</summary>
        public int Length { get; }

        /// <summary>Tipo de conteúdo.</summary>
        public CnabFieldType Type { get; }
    }

    /// <summary>Leiaute de um tipo de registro: papel, caracteres que o identificam e campos.</summary>
    /// <remarks>O registro é reconhecido quando cada posição de <see cref="Selectors"/> tem o caractere indicado (por exemplo, posição 8 = 3 e posição 14 = P no segmento P).</remarks>
    /// <example>
    /// <code>
    /// var trailer = new CnabRecordLayout("Trailer", CnabRecordRole.FileTrailer, new Dictionary&lt;int, char&gt; { [1] = '9' }, fields);
    /// </code>
    /// </example>
    public sealed class CnabRecordLayout
    {
        /// <summary>Cria o leiaute do registro.</summary>
        /// <param name="name">Nome do registro.</param>
        /// <param name="role">Papel no arquivo.</param>
        /// <param name="selectors">Posições (a partir de 1) e caracteres que identificam o registro.</param>
        /// <param name="fields">Campos do registro.</param>
        /// <exception cref="ArgumentNullException">Algum argumento é nulo.</exception>
        public CnabRecordLayout(string name, CnabRecordRole role, IDictionary<int, char> selectors, IEnumerable<CnabField> fields)
        {
            Name = Guard.NotNull(name, nameof(name));
            Role = role;
            Selectors = new Dictionary<int, char>(Guard.NotNull(selectors, nameof(selectors)));
            Fields = Guard.NotNull(fields, nameof(fields)).ToList();
        }

        /// <summary>Nome do registro.</summary>
        public string Name { get; }

        /// <summary>Papel no arquivo.</summary>
        public CnabRecordRole Role { get; }

        /// <summary>Posições e caracteres que identificam o registro.</summary>
        public IReadOnlyDictionary<int, char> Selectors { get; }

        /// <summary>Campos do registro.</summary>
        public IReadOnlyList<CnabField> Fields { get; }

        internal bool Matches(string line) => Selectors.All(selector => line[selector.Key - 1] == selector.Value);
    }

    /// <summary>Leiaute de um arquivo CNAB: tamanho do registro e tipos de registro, declarados em dados.</summary>
    /// <remarks>
    /// Os leiautes de cada banco são estratégias: um banco com leiaute próprio declara um novo <see cref="CnabLayout"/>, sem alterar o leitor.
    /// Os nomes de campo <c>QuantidadeRegistros</c>, <c>QuantidadeLotes</c>, <c>Sequencial</c> e <c>SequencialLote</c> ativam as conferências de
    /// totais e de sequência do <see cref="CnabReader"/>.
    /// </remarks>
    /// <example>
    /// <code>
    /// var layout = new CnabLayout("Meu banco 400", 400, records);
    /// </code>
    /// </example>
    public sealed class CnabLayout
    {
        /// <summary>Cria o leiaute.</summary>
        /// <param name="name">Nome do leiaute.</param>
        /// <param name="recordLength">Tamanho de cada registro (240 ou 400, em geral).</param>
        /// <param name="records">Tipos de registro.</param>
        /// <exception cref="ArgumentNullException"><paramref name="name"/> ou <paramref name="records"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="recordLength"/> menor que 1.</exception>
        public CnabLayout(string name, int recordLength, IEnumerable<CnabRecordLayout> records)
        {
            Name = Guard.NotNull(name, nameof(name));
            RecordLength = recordLength >= 1 ? recordLength : throw new ArgumentOutOfRangeException(nameof(recordLength));
            Records = Guard.NotNull(records, nameof(records)).ToList();
            UsesBatches = Records.Any(record => record.Role == CnabRecordRole.BatchHeader);
        }

        /// <summary>Nome do leiaute.</summary>
        public string Name { get; }

        /// <summary>Tamanho de cada registro.</summary>
        public int RecordLength { get; }

        /// <summary>Tipos de registro.</summary>
        public IReadOnlyList<CnabRecordLayout> Records { get; }

        /// <summary>Indica se o leiaute tem lotes (header e trailer de lote).</summary>
        public bool UsesBatches { get; }
    }
}
