using System;
using System.Globalization;
using MaatLib.Identity.ReceitaFederal;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial
{
    /// <summary>Identificador do evento do eSocial (atributo <c>Id</c>): 36 posições.</summary>
    /// <remarks>
    /// Leiaute S-1.3, regra REGRA_VALIDA_ID_EVENTO e Manual de Orientação do Desenvolvedor: <c>ID</c> + tipo de inscrição (1 CNPJ, 2 CPF, 1 posição)
    /// + número de inscrição (14 posições: a raiz do CNPJ com 8 posições seguida de 6 zeros, ou o CPF com 11 posições seguido de 3 zeros) + data e
    /// hora da geração (<c>AAAAMMDDHHMMSS</c>) + sequencial de 1 a 99999 (5 posições). A raiz do CNPJ pode ser alfanumérica (IN RFB 2.229/2024).
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;ESocialEventId&gt; id = ESocialEventId.Create("ID1123456780000002026120710300000001");
    /// Result&lt;ESocialEventId&gt; generated = ESocialEventId.Generate("12.345.678/0001-95", new DateTime(2026, 12, 7, 10, 30, 0), 1);
    /// </code>
    /// </example>
    public sealed class ESocialEventId : IEquatable<ESocialEventId>
    {
        private const int Length = 36;

        private ESocialEventId(string value, string inscription, DateTime generatedAt, int sequence)
        {
            Value = value;
            Inscription = inscription;
            GeneratedAt = generatedAt;
            Sequence = sequence;
        }

        /// <summary>As 36 posições do Id.</summary>
        public string Value { get; }

        /// <summary>Tipo de inscrição: 1 para CNPJ e 2 para CPF.</summary>
        public int InscriptionType => Value[2] - '0';

        /// <summary>Inscrição do empregador sem os zeros de complemento: a raiz do CNPJ (8 posições) ou o CPF (11 dígitos).</summary>
        public string Inscription { get; }

        /// <summary>Data e hora da geração.</summary>
        public DateTime GeneratedAt { get; }

        /// <summary>Sequencial do evento na mesma data e hora, de 1 a 99999.</summary>
        public int Sequence { get; }

        /// <summary>Compara dois Ids pelo valor.</summary>
        /// <param name="left">Primeiro Id.</param>
        /// <param name="right">Segundo Id.</param>
        /// <returns><see langword="true"/> quando os valores são iguais ou os dois são nulos.</returns>
        public static bool operator ==(ESocialEventId? left, ESocialEventId? right) => left is null ? right is null : left.Equals(right);

        /// <summary>Compara dois Ids pelo valor.</summary>
        /// <param name="left">Primeiro Id.</param>
        /// <param name="right">Segundo Id.</param>
        /// <returns><see langword="true"/> quando os valores diferem.</returns>
        public static bool operator !=(ESocialEventId? left, ESocialEventId? right) => !(left == right);

        /// <summary>Cria o Id a partir do texto.</summary>
        /// <param name="text">Texto com 36 posições.</param>
        /// <returns>Sucesso com o Id; ou falha <see cref="ESocialErrorCodes.EventId"/> quando alguma parte está fora do formato.</returns>
        /// <remarks>Leiaute S-1.3, REGRA_VALIDA_ID_EVENTO.</remarks>
        public static Result<ESocialEventId> Create(string? text)
        {
            var value = string.Concat(text, null).Trim().ToUpperInvariant();
            if (value.Length != Length || !value.StartsWith("ID", StringComparison.Ordinal))
            {
                return Invalid(text);
            }

            var inscription = ParseInscription(value[2], value.Substring(3, 14));
            var generated = DateTime.TryParseExact(value.Substring(17, 14), "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date);
            var sequence = value.Substring(31, 5);
            return inscription is string found && generated && Chars.AreDigits(sequence, 5) && sequence != "00000"
                ? Result.Success(new ESocialEventId(value, found, date, int.Parse(sequence, NumberStyles.None, CultureInfo.InvariantCulture)))
                : Invalid(text);
        }

        /// <summary>Indica se o texto é um Id de evento válido.</summary>
        /// <param name="text">Texto.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Gera o Id a partir do CNPJ ou CPF do empregador, da data e hora e do sequencial.</summary>
        /// <param name="employer">CNPJ (numérico ou alfanumérico) ou CPF do empregador, com ou sem máscara.</param>
        /// <param name="generatedAt">Data e hora da geração (segundos inclusos).</param>
        /// <param name="sequence">Sequencial de 1 a 99999.</param>
        /// <returns>Sucesso com o Id; ou falha <see cref="ESocialErrorCodes.EventId"/> quando o documento não é CNPJ nem CPF válido ou o sequencial está fora de 1 a 99999.</returns>
        public static Result<ESocialEventId> Generate(string? employer, DateTime generatedAt, int sequence)
        {
            if (sequence < 1 || sequence > 99999)
            {
                return Invalid(sequence.ToString(CultureInfo.InvariantCulture));
            }

            string inscription;
            if (Cnpj.Create(employer).TryGetValue(out var cnpj))
            {
                inscription = "1" + cnpj.Root + "000000";
            }
            else if (Cpf.Create(employer).TryGetValue(out var cpf))
            {
                inscription = "2" + cpf.Value + "000";
            }
            else
            {
                return Invalid(employer);
            }

            return Create("ID" + inscription + generatedAt.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) + sequence.ToString("D5", CultureInfo.InvariantCulture));
        }

        /// <summary>Compara com outro Id pelo valor.</summary>
        /// <param name="other">Outro Id.</param>
        /// <returns><see langword="true"/> quando os valores são iguais.</returns>
        public bool Equals(ESocialEventId? other) => other is not null && string.Equals(Value, other.Value, StringComparison.Ordinal);

        /// <inheritdoc/>
        public override bool Equals(object? obj) => Equals(obj as ESocialEventId);

        /// <inheritdoc/>
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);

        /// <summary>Devolve as 36 posições.</summary>
        /// <returns>O mesmo que <see cref="Value"/>.</returns>
        public override string ToString() => Value;

        private static string? ParseInscription(char type, string number)
        {
            if (type == '1')
            {
                var root = number.Substring(0, 8);
                return Chars.AreAlphanumeric(root) && number.Substring(8) == "000000" ? root : null;
            }

            return type == '2' && number.Substring(11) == "000" && Cpf.IsValid(number.Substring(0, 11)) ? number.Substring(0, 11) : null;
        }

        private static Result<ESocialEventId> Invalid(string? text) => Fail.Format<ESocialEventId>(ESocialErrorCodes.EventId, "Id do evento", text, "ID + tipo e número de inscrição + AAAAMMDDHHMMSS + sequencial, 36 posições");
    }
}
