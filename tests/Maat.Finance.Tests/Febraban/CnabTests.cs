using System.Collections.Generic;
using System.IO;
using System.Linq;
using MaatLib.Finance.Febraban;
using Xunit;

namespace MaatLib.Finance.Tests.Febraban
{
    public class CnabTests
    {
        [Fact]
        public void Validate_Cnab240Correto_DevolveTotais()
        {
            var summary = CnabReader.Validate(new StringReader(File240()), CnabLayouts.Febraban240).Value;
            Assert.Equal(7, summary.Records);
            Assert.Equal(1, summary.Batches);
            Assert.Equal(3, summary.Details);
        }

        [Fact]
        public void Validate_DoisLotes_ContaLotesERegistros()
        {
            var lines = new[]
            {
                L240('0'), L240('1'), Detail('P', 1), L240('5', ("QuantidadeRegistros", 18, "000003")),
                L240('1'), Detail('T', 1), Detail('U', 2), L240('5', ("QuantidadeRegistros", 18, "000004")),
                L240('9', ("QuantidadeLotes", 18, "000002"), ("QuantidadeRegistros", 24, "000009")),
            };
            var summary = CnabReader.Validate(new StringReader(string.Join("\n", lines)), CnabLayouts.Febraban240).Value;
            Assert.Equal(9, summary.Records);
            Assert.Equal(2, summary.Batches);
            Assert.Equal(3, summary.Details);
        }

        [Fact]
        public void ReadRecords_Linha_ExpoeCamposELeiaute()
        {
            var records = CnabReader.ReadRecords(new StringReader(File240()), CnabLayouts.Febraban240).Select(result => result.Value).ToList();
            var detail = records[2];
            Assert.Equal(3, detail.LineNumber);
            Assert.Equal("SegmentoP", detail.Layout.Name);
            Assert.Equal(CnabRecordRole.Detail, detail.Layout.Role);
            Assert.Equal("P", detail.Fields["Segmento"]);
            Assert.Equal("00001", detail.Fields["SequencialLote"]);
            Assert.Equal("000000000000000015000", detail.Fields["Valor"].PadLeft(21, '0'));
            Assert.Equal("NOSSO1              ", detail.Fields["NossoNumero"]);
            Assert.Equal("341", detail.Fields["Banco"]);
        }

        [Fact]
        public void ReadRecords_EmStreaming_LeSoOQueForPedido()
        {
            using var reader = new CountingReader(File240());
            var first = CnabReader.ReadRecords(reader, CnabLayouts.Febraban240).First();
            Assert.True(first.IsSuccess);
            Assert.Equal(1, reader.Lines);
        }

        [Fact]
        public void ReadRecords_ArgumentosNulos_LancamNaChamada()
        {
            Check.ThrowsNull("reader", () => CnabReader.ReadRecords(null!, CnabLayouts.Cnab400));
            Check.ThrowsNull("layout", () => CnabReader.ReadRecords(new StringReader(string.Empty), null!));
            Check.ThrowsNull("reader", () => CnabReader.Validate(null!, CnabLayouts.Cnab400));
        }

        [Fact]
        public void Validate_LinhasInvalidas_DevolveErroPorLinha()
        {
            var lines = new[] { L240('0'), L240('1').Substring(1), L240('7'), Detail('P', 1, ("Valor", 86, "00000000001500X")), L240('5', ("QuantidadeRegistros", 18, "000004")), L240('9', ("QuantidadeLotes", 18, "000001"), ("QuantidadeRegistros", 24, "000006")) };
            var errors = CnabReader.Validate(new StringReader(string.Join("\r\n", lines)), CnabLayouts.Febraban240).Errors;
            Assert.Equal(new Error(CnabErrorCodes.Length, "A linha 2 do arquivo CNAB tem 239 posições, mas o leiaute exige 240."), errors[0]);
            Assert.Equal(new Error(CnabErrorCodes.Record, "A linha 3 do arquivo CNAB não corresponde a nenhum registro do leiaute."), errors[1]);
            Assert.Equal(new Error(CnabErrorCodes.Numeric, "A linha 4 do arquivo CNAB tem caracteres não numéricos no campo Valor."), errors[2]);
            Assert.Equal(CnabErrorCodes.Order, errors[3].Code);
            Assert.Equal("A linha 5 do arquivo CNAB está fora da ordem esperada (header, lotes e trailer).", errors[3].Message);
            Assert.Equal(new Error(CnabErrorCodes.Count, "A linha 5 do arquivo CNAB deveria ter 2 no campo QuantidadeRegistros."), errors[4]);
            Assert.Equal(new Error(CnabErrorCodes.Count, "A linha 6 do arquivo CNAB deveria ter 0 no campo QuantidadeLotes."), errors[5]);
            Assert.Equal(6, errors.Count);
        }

        [Fact]
        public void Validate_Vazio_DevolveErro()
        {
            Assert.Equal(new Error(CnabErrorCodes.Empty, "O arquivo CNAB não tem registros."), Assert.Single(CnabReader.Validate(new StringReader(string.Empty), CnabLayouts.Febraban240).Errors));
        }

        public static IEnumerable<object[]> OrderCases()
        {
            yield return new object[] { new[] { L240('1') }, new[] { 1, 1 } };
            yield return new object[] { new[] { Detail('P', 1), Trailer(2, 0) }, new[] { 1 } };
            yield return new object[] { new[] { L240('0'), L240('0') }, new[] { 2, 2 } };
            yield return new object[] { new[] { L240('0'), Detail('P', 1), Trailer(2, 0) }, new[] { 2 } };
            yield return new object[] { new[] { L240('0'), L240('1'), L240('1'), Detail('P', 1), L240('5', ("QuantidadeRegistros", 18, "000002")), Trailer(6, 2) }, new[] { 3 } };
            yield return new object[] { new[] { L240('0'), L240('5', ("QuantidadeRegistros", 18, "000001")), Trailer(3, 0) }, new[] { 2 } };
            yield return new object[] { new[] { L240('0'), L240('1'), Trailer(3, 1) }, new[] { 3, 3 } };
            yield return new object[] { new[] { L240('0'), Trailer(2, 0), Trailer(3, 0) }, new[] { 3 } };
            yield return new object[] { new[] { L240('0'), Trailer(2, 0), L240('1') }, new[] { 3, 3 } };
            yield return new object[] { new[] { L240('0'), L240('1'), Detail('P', 1), L240('5', ("QuantidadeRegistros", 18, "000003")) }, new[] { 4 } };
            yield return new object[] { new[] { L240('9', ("QuantidadeLotes", 18, "000000"), ("QuantidadeRegistros", 24, "000001")) }, new[] { 1 } };
        }

        [Theory]
        [MemberData(nameof(OrderCases))]
        public void Validate_ForaDeOrdem_DevolveErroNaLinha(string[] lines, int[] errorLines)
        {
            var errors = CnabReader.Validate(new StringReader(string.Join("\n", lines)), CnabLayouts.Febraban240).Errors.Where(error => error.Code == CnabErrorCodes.Order).ToList();
            Assert.Equal(errorLines.Select(line => "A linha " + line + " do arquivo CNAB está fora da ordem esperada (header, lotes e trailer)."), errors.Select(error => error.Message));
        }

        [Fact]
        public void Validate_TotaisErrados_DevolveErroDeContagem()
        {
            var lines = new[]
            {
                L240('0'), L240('1'), Detail('P', 1), L240('5', ("QuantidadeRegistros", 18, "000004")),
                L240('9', ("QuantidadeLotes", 18, "000002"), ("QuantidadeRegistros", 24, "000006")),
            };
            var errors = CnabReader.Validate(new StringReader(string.Join("\n", lines)), CnabLayouts.Febraban240).Errors;
            Assert.Equal(
                new[]
                {
                    new Error(CnabErrorCodes.Count, "A linha 4 do arquivo CNAB deveria ter 3 no campo QuantidadeRegistros."),
                    new Error(CnabErrorCodes.Count, "A linha 5 do arquivo CNAB deveria ter 5 no campo QuantidadeRegistros."),
                    new Error(CnabErrorCodes.Count, "A linha 5 do arquivo CNAB deveria ter 1 no campo QuantidadeLotes."),
                },
                errors);
        }

        [Fact]
        public void Validate_SequencialDoLote_ConfereOrdemDosDetalhes()
        {
            var lines = new[] { L240('0'), L240('1'), Detail('P', 2), Detail('Q', 2), L240('5', ("QuantidadeRegistros", 18, "000004")), Trailer(6, 1) };
            var errors = CnabReader.Validate(new StringReader(string.Join("\n", lines)), CnabLayouts.Febraban240).Errors;
            Assert.Equal(new Error(CnabErrorCodes.Sequence, "A linha 3 do arquivo CNAB deveria ter 1 no campo SequencialLote."), Assert.Single(errors));
        }

        [Fact]
        public void Validate_Cnab400_ConfereSequencialEDetalhesSemLote()
        {
            var valid = new[] { L400('0', 1), L400('1', 2, "06"), L400('1', 3, "02"), L400('9', 4) };
            var summary = CnabReader.Validate(new StringReader(string.Join("\n", valid)), CnabLayouts.Cnab400).Value;
            Assert.Equal(4, summary.Records);
            Assert.Equal(0, summary.Batches);
            Assert.Equal(2, summary.Details);
            Assert.False(CnabLayouts.Cnab400.UsesBatches);
            Assert.True(CnabLayouts.Febraban240.UsesBatches);

            var wrong = new[] { L400('0', 1), L400('1', 3, "06"), L400('9', 3) };
            Assert.Equal(new Error(CnabErrorCodes.Sequence, "A linha 2 do arquivo CNAB deveria ter 2 no campo Sequencial."), Assert.Single(CnabReader.Validate(new StringReader(string.Join("\n", wrong)), CnabLayouts.Cnab400).Errors));
            var numeric = new[] { L400('0', 1), L400('1', 2, "0A"), L400('9', 3) };
            Assert.Equal(CnabErrorCodes.Numeric, CnabReader.Validate(new StringReader(string.Join("\n", numeric)), CnabLayouts.Cnab400).Errors[0].Code);
        }

        [Fact]
        public void Layouts_Declarados_TemCamposEsperados()
        {
            Assert.Equal(240, CnabLayouts.Febraban240.RecordLength);
            Assert.Equal("FEBRABAN 240 cobrança", CnabLayouts.Febraban240.Name);
            Assert.Equal(9, CnabLayouts.Febraban240.Records.Count);
            var segmentU = CnabLayouts.Febraban240.Records.Single(record => record.Name == "SegmentoU");
            Assert.Equal('3', segmentU.Selectors[8]);
            Assert.Equal('U', segmentU.Selectors[14]);
            var paid = segmentU.Fields.Single(field => field.Name == "ValorPago");
            Assert.Equal(78, paid.Start);
            Assert.Equal(15, paid.Length);
            Assert.Equal(CnabFieldType.Numeric, paid.Type);
            Assert.Equal(CnabFieldType.Alphanumeric, CnabLayouts.Febraban240.Records.Single(record => record.Name == "SegmentoQ").Fields.Single(field => field.Name == "NomePagador").Type);
            Assert.Equal(CnabFieldType.Alphanumeric, segmentU.Fields.Single(field => field.Name == "Segmento").Type);
            Assert.Equal(CnabFieldType.Numeric, segmentU.Fields.Single(field => field.Name == "Banco").Type);
            Assert.Single(CnabLayouts.Febraban240.Records.Single(record => record.Name == "HeaderArquivo").Selectors);
            Assert.Equal(400, CnabLayouts.Cnab400.RecordLength);
            Assert.Equal(CnabRecordRole.FileTrailer, CnabLayouts.Cnab400.Records[2].Role);
        }

        [Fact]
        public void Construtores_ArgumentosInvalidos_Lancam()
        {
            Check.ThrowsNull("name", () => new CnabField(null!, 1, 1, CnabFieldType.Numeric));
            Check.ThrowsOutOfRange("start", () => new CnabField("a", 0, 1, CnabFieldType.Numeric));
            Check.ThrowsOutOfRange("length", () => new CnabField("a", 1, 0, CnabFieldType.Numeric));
            Assert.Equal(1, new CnabField("a", 1, 1, CnabFieldType.Numeric).Start);
            Check.ThrowsNull("name", () => new CnabRecordLayout(null!, CnabRecordRole.Detail, new Dictionary<int, char>(), new CnabField[0]));
            Check.ThrowsNull("selectors", () => new CnabRecordLayout("a", CnabRecordRole.Detail, null!, new CnabField[0]));
            Check.ThrowsNull("fields", () => new CnabRecordLayout("a", CnabRecordRole.Detail, new Dictionary<int, char>(), null!));
            Check.ThrowsNull("name", () => new CnabLayout(null!, 1, new CnabRecordLayout[0]));
            Check.ThrowsOutOfRange("recordLength", () => new CnabLayout("a", 0, new CnabRecordLayout[0]));
            Check.ThrowsNull("records", () => new CnabLayout("a", 1, null!));
            Assert.Equal(1, new CnabLayout("a", 1, new CnabRecordLayout[0]).RecordLength);
        }

        [Fact]
        public void LeiauteDoBanco_DeclaradoEmDados_ValidaArquivoProprio()
        {
            var selectors = new Dictionary<int, char> { [1] = 'H' };
            var layout = new CnabLayout("Banco X", 10, new[]
            {
                new CnabRecordLayout("H", CnabRecordRole.FileHeader, selectors, new[] { new CnabField("Data", 2, 8, CnabFieldType.Numeric) }),
                new CnabRecordLayout("D", CnabRecordRole.Detail, new Dictionary<int, char> { [1] = 'D' }, new CnabField[0]),
                new CnabRecordLayout("T", CnabRecordRole.FileTrailer, new Dictionary<int, char> { [1] = 'T' }, new[] { new CnabField("QuantidadeRegistros", 2, 9, CnabFieldType.Numeric) }),
            });
            selectors[1] = 'Z';
            Assert.True(CnabReader.Validate(new StringReader("H20260101X\nDqualquer!\nT000000003"), layout).IsSuccess);
            Assert.Equal(CnabErrorCodes.Count, CnabReader.Validate(new StringReader("H20260101X\nT000000003"), layout).Errors[0].Code);
        }

        [Fact]
        public void FindOccurrence_BancoOuPadrao_DevolveDescricao()
        {
            Assert.Equal("Baixa por ter sido liquidado", FinanceTables.Embedded.FindOccurrence("341", "10").Value.Description);
            var fallback = FinanceTables.Embedded.FindOccurrence("341", "06").Value;
            Assert.Equal("000", fallback.BankCode);
            Assert.Equal("06", fallback.Code);
            Assert.Equal("Liquidação", fallback.Description);
            Assert.Equal(new Error(CnabErrorCodes.Occurrence, "O código de ocorrência CNAB 10 não existe na tabela oficial."), Assert.Single(FinanceTables.Embedded.FindOccurrence("001", "10").Errors));
        }

        private static string File240() => string.Join("\n", new[]
        {
            L240('0'), L240('1'), Detail('P', 1, ("NossoNumero", 38, "NOSSO1              "), ("Valor", 86, "000000000015000")), Detail('Q', 2), Detail('R', 3),
            L240('5', ("QuantidadeRegistros", 18, "000005")), Trailer(7, 1),
        });

        private static string Trailer(int records, int batches) =>
            L240('9', ("QuantidadeLotes", 18, batches.ToString("000000", System.Globalization.CultureInfo.InvariantCulture)), ("QuantidadeRegistros", 24, records.ToString("000000", System.Globalization.CultureInfo.InvariantCulture)));

        private static string Detail(char segment, int sequence, params (string Name, int Start, string Value)[] fields)
        {
            var all = new List<(string Name, int Start, string Value)> { ("Seq", 9, sequence.ToString("00000", System.Globalization.CultureInfo.InvariantCulture)), ("Seg", 14, segment.ToString()), ("Mov", 16, "06") };
            all.AddRange(fields);
            return L240('3', all.ToArray());
        }

        private static string L240(char type, params (string Name, int Start, string Value)[] fields)
        {
            var line = ("3410001" + type).PadRight(240, '0').ToCharArray();
            for (var index = 33; index < 73; index++)
            {
                line[index] = type == '3' ? ' ' : line[index];
            }

            foreach (var (_, start, value) in fields)
            {
                value.CopyTo(0, line, start - 1, value.Length);
            }

            return new string(line);
        }

        private static string L400(char type, int sequence, string occurrence = "00")
        {
            var line = (type + new string(' ', 107) + occurrence).PadRight(394, ' ') + sequence.ToString("000000", System.Globalization.CultureInfo.InvariantCulture);
            return line;
        }

        private sealed class CountingReader : StringReader
        {
            public CountingReader(string text)
                : base(text)
            {
            }

            public int Lines { get; private set; }

            public override string? ReadLine()
            {
                Lines++;
                return base.ReadLine();
            }
        }
    }
}
