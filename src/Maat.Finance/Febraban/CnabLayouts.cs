using System.Collections.Generic;

namespace MaatLib.Finance.Febraban
{
    /// <summary>Leiautes CNAB embutidos: cobrança no padrão FEBRABAN 240 e o esqueleto comum do CNAB 400.</summary>
    /// <remarks>
    /// FEBRABAN, Layout Padrão CNAB 240 versão 10.11 (cobrança, segmentos P, Q, R, T e U): os campos declarados são os usados nas conferências e
    /// nas regras do ERP; os demais ficam livres para o leiaute do banco. CNAB 400: não há padrão FEBRABAN único; <see cref="Cnab400"/> declara
    /// só o que todos os bancos compartilham (tipo de registro na posição 1, ocorrência nas posições 109 e 110 do detalhe de retorno e sequencial
    /// nas posições 395 a 400). Cada banco declara o próprio leiaute como um novo <see cref="CnabLayout"/>.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;CnabSummary&gt; summary = CnabReader.Validate(reader, CnabLayouts.Febraban240);
    /// </code>
    /// </example>
    public static class CnabLayouts
    {
        /// <summary>Cobrança no Layout Padrão FEBRABAN 240. Cada acesso monta uma instância nova e imutável.</summary>
        public static CnabLayout Febraban240 => new CnabLayout("FEBRABAN 240 cobrança", 240, new[]
        {
            Record240("HeaderArquivo", CnabRecordRole.FileHeader, '0', null),
            Record240("HeaderLote", CnabRecordRole.BatchHeader, '1', null),
            Record240("SegmentoP", CnabRecordRole.Detail, '3', 'P', Num("NossoNumero", 38, 20, alphanumeric: true), Num("Vencimento", 78, 8), Num("Valor", 86, 15)),
            Record240("SegmentoQ", CnabRecordRole.Detail, '3', 'Q', Num("TipoInscricaoPagador", 18, 1), Num("InscricaoPagador", 19, 15), Num("NomePagador", 34, 40, alphanumeric: true)),
            Record240("SegmentoR", CnabRecordRole.Detail, '3', 'R'),
            Record240("SegmentoT", CnabRecordRole.Detail, '3', 'T', Num("NossoNumero", 38, 20, alphanumeric: true), Num("Vencimento", 74, 8), Num("Valor", 82, 15)),
            Record240("SegmentoU", CnabRecordRole.Detail, '3', 'U', Num("ValorPago", 78, 15), Num("DataOcorrencia", 138, 8)),
            Record240("TrailerLote", CnabRecordRole.BatchTrailer, '5', null, Num("QuantidadeRegistros", 18, 6)),
            Record240("TrailerArquivo", CnabRecordRole.FileTrailer, '9', null, Num("QuantidadeLotes", 18, 6), Num("QuantidadeRegistros", 24, 6)),
        });

        /// <summary>Esqueleto comum do CNAB 400: header, detalhe e trailer, com o sequencial do registro. Cada acesso monta uma instância nova e imutável.</summary>
        public static CnabLayout Cnab400 => new CnabLayout("CNAB 400", 400, new[]
        {
            Record400("Header", CnabRecordRole.FileHeader, '0'),
            Record400("Detalhe", CnabRecordRole.Detail, '1', Num("Ocorrencia", 109, 2)),
            Record400("Trailer", CnabRecordRole.FileTrailer, '9'),
        });

        private static CnabField Num(string name, int start, int length, bool alphanumeric = false) =>
            new CnabField(name, start, length, alphanumeric ? CnabFieldType.Alphanumeric : CnabFieldType.Numeric);

        private static CnabRecordLayout Record240(string name, CnabRecordRole role, char type, char? segment, params CnabField[] fields)
        {
            var selectors = new Dictionary<int, char> { [8] = type };
            var all = new List<CnabField> { Num("Banco", 1, 3), Num("Lote", 4, 4), Num("TipoRegistro", 8, 1) };
            if (segment is char letter)
            {
                selectors[14] = letter;
                all.Add(Num("SequencialLote", 9, 5));
                all.Add(Num("Segmento", 14, 1, alphanumeric: true));
                all.Add(Num("CodigoMovimento", 16, 2));
            }

            all.AddRange(fields);
            return new CnabRecordLayout(name, role, selectors, all);
        }

        private static CnabRecordLayout Record400(string name, CnabRecordRole role, char type, params CnabField[] fields)
        {
            var all = new List<CnabField> { Num("TipoRegistro", 1, 1), Num("Sequencial", 395, 6) };
            all.AddRange(fields);
            return new CnabRecordLayout(name, role, new Dictionary<int, char> { [1] = type }, all);
        }
    }
}
