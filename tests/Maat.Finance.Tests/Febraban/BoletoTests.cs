using System;
using MaatLib.Finance.Febraban;
using Xunit;

namespace MaatLib.Finance.Tests.Febraban
{
    public class DueDateFactorTests
    {
        [Theory]
        [InlineData(2000, 7, 3, 1000)]
        [InlineData(2025, 2, 21, 9999)]
        [InlineData(2025, 2, 22, 1000)]
        [InlineData(2025, 2, 23, 1001)]
        [InlineData(2026, 1, 15, 1327)]
        [InlineData(2049, 10, 13, 9999)]
        public void FromDate_Data_DevolveFatorComReinicio(int year, int month, int day, int factor) =>
            Assert.Equal(factor, DueDateFactor.FromDate(new DateTime(year, month, day, 18, 0, 0)).Value);

        [Theory]
        [InlineData(2000, 7, 2, 999)]
        [InlineData(2049, 10, 14, 10000)]
        public void FromDate_ForaDosCiclos_DevolveErro(int year, int month, int day, int factor) =>
            Assert.Equal(new Error(BoletoErrorCodes.DueDateFactor, "O fator de vencimento " + factor + " está fora do intervalo de 1000 a 9999."), Assert.Single(DueDateFactor.FromDate(new DateTime(year, month, day)).Errors));

        [Theory]
        [InlineData(9999, 2025, 2, 1, 2025, 2, 21)]
        [InlineData(1000, 2025, 2, 1, 2025, 2, 22)]
        [InlineData(1001, 2025, 3, 1, 2025, 2, 23)]
        [InlineData(1000, 2001, 1, 1, 2000, 7, 3)]
        [InlineData(5500, 2012, 12, 31, 2012, 10, 28)]
        [InlineData(5500, 2037, 12, 31, 2037, 6, 19)]
        public void ToDate_Fator_EscolheCicloMaisProximo(int factor, int refYear, int refMonth, int refDay, int year, int month, int day) =>
            Assert.Equal(new DateTime(year, month, day), DueDateFactor.ToDate(factor, new DateTime(refYear, refMonth, refDay, 23, 0, 0)).Value);

        [Fact]
        public void ToDate_ZeroOuForaDoIntervalo_TrataSemVencimentoEErro()
        {
            Assert.Equal("O fator de vencimento 0 está fora do intervalo de 1000 a 9999.", DueDateFactor.ToDate(0, DateTime.Today).Errors[0].Message);
            Assert.Equal(BoletoErrorCodes.DueDateFactor, DueDateFactor.ToDate(999, DateTime.Today).Errors[0].Code);
            Assert.Equal(BoletoErrorCodes.DueDateFactor, DueDateFactor.ToDate(10000, DateTime.Today).Errors[0].Code);
            Assert.Equal(BoletoErrorCodes.DueDateFactor, DueDateFactor.ToDate(-1, DateTime.Today).Errors[0].Code);
            Assert.True(DueDateFactor.ToDate(9999, DateTime.Today).IsSuccess);
        }
    }

    public class BoletoTests
    {
        private const string Barcode = "00191132700000150000000001234567890123456789";

        private const string Line = "00190000090123456789701234567897113270000015000";

        [Fact]
        public void BoletoBarcode_Valido_ExpoeCampos()
        {
            var barcode = BoletoBarcode.Create(Barcode).Value;
            Assert.Equal("001", barcode.BankCode);
            Assert.Equal('9', barcode.CurrencyCode);
            Assert.Equal('1', barcode.CheckDigit);
            Assert.Equal(1327, barcode.DueDateFactor);
            Assert.Equal(150.00m, barcode.Amount);
            Assert.Equal("0000001234567890123456789", barcode.FreeField);
            Assert.Equal(new DateTime(2026, 1, 15), barcode.DueDate(new DateTime(2026, 1, 1)).Value);
            Assert.True(barcode.HasDueDate);
            Assert.Equal(Line, barcode.ToLine().Value);
            Assert.True(BoletoBarcode.IsValid(Barcode));
            Assert.True(BoletoBarcode.IsValid("0019 1132 7000 0015 0000 0000 0123 4567 8901 2345 6789"));
        }

        [Theory]
        [InlineData("0019113270000015000000000123456789012345678", "MAAT.BOLETO.FORMAT")]
        [InlineData("001911327000001500000000012345678901234567890", "MAAT.BOLETO.FORMAT")]
        [InlineData("0019113270000015000000000123456789012345678A", "MAAT.BOLETO.FORMAT")]
        [InlineData(null, "MAAT.BOLETO.FORMAT")]
        [InlineData("00192132700000150000000001234567890123456789", "MAAT.BOLETO.CHECK_DIGIT")]
        public void BoletoBarcode_Invalido_DevolveErro(string? text, string code)
        {
            Assert.Equal(code, Assert.Single(BoletoBarcode.Create(text).Errors).Code);
            Assert.False(BoletoBarcode.IsValid(text));
        }

        [Fact]
        public void BoletoBarcode_Mensagens_CitamDocumento()
        {
            Assert.Equal("O código de barras do boleto 123 não está no formato esperado (44 dígitos).", BoletoBarcode.Create("123").Errors[0].Message);
            Assert.Equal("O dígito verificador do código de barras do boleto 00192132700000150000000001234567890123456789 não confere.", BoletoBarcode.Create("00192132700000150000000001234567890123456789").Errors[0].Message);
        }

        [Theory]
        [InlineData("0019", "1327")]
        [InlineData("0019", "0000")]
        public void BoletoBarcode_DvGeral_ResultadosZeroDezOnzeViramUm(string prefix, string factor)
        {
            for (var amount = 0; amount < 40; amount++)
            {
                var body = prefix + factor + amount.ToString("0000000000", System.Globalization.CultureInfo.InvariantCulture) + "0000001234567890123456789";
                var digits = 0;
                for (var candidate = '0'; candidate <= '9'; candidate++)
                {
                    if (BoletoBarcode.IsValid(body.Insert(4, candidate.ToString())))
                    {
                        digits++;
                        Assert.NotEqual('0', candidate);
                    }
                }

                Assert.Equal(1, digits);
            }
        }

        [Fact]
        public void BoletoLine_Valida_ConverteNosDoisSentidos()
        {
            var line = BoletoLine.Create("00190.00009 01234.567897 01234.567897 1 13270000015000").Value;
            Assert.Equal(Line, line.Value);
            Assert.Equal(Barcode, line.ToBarcode().Value);
            Assert.Equal("00190.00009 01234.567897 01234.567897 1 13270000015000", line.Format());
            Assert.True(BoletoLine.IsValid(Line));
        }

        [Theory]
        [InlineData("0019000009012345678970123456789711327000001500", "MAAT.BOLETO.FORMAT")]
        [InlineData(null, "MAAT.BOLETO.FORMAT")]
        [InlineData("00190000080123456789701234567897113270000015000", "MAAT.BOLETO.FIELD_CHECK_DIGIT")]
        [InlineData("00190000090123456789601234567897113270000015000", "MAAT.BOLETO.FIELD_CHECK_DIGIT")]
        [InlineData("00190000090123456789701234567896113270000015000", "MAAT.BOLETO.FIELD_CHECK_DIGIT")]
        [InlineData("00190000090123456789701234567897213270000015000", "MAAT.BOLETO.CHECK_DIGIT")]
        public void BoletoLine_Invalida_DevolveErro(string? text, string code)
        {
            Assert.Equal(code, Assert.Single(BoletoLine.Create(text).Errors).Code);
            Assert.False(BoletoLine.IsValid(text));
        }

        [Fact]
        public void BoletoLine_Mensagens_CitamDocumento()
        {
            Assert.Equal("O linha digitável do boleto 1 não está no formato esperado (47 dígitos).", BoletoLine.Create("1").Errors[0].Message);
            Assert.Equal("O dígito verificador do campo da linha digitável 00190000080123456789701234567897113270000015000 não confere.", BoletoLine.Create("00190000080123456789701234567897113270000015000").Errors[0].Message);
        }
    }

    public class CollectionCodeTests
    {
        private const string Modulo10Barcode = "81630000001500123455555555555555555555555555";

        private const string Modulo10Line = "816300000014500123455551555555555559555555555559";

        private const string Modulo11Barcode = "81840000001500123455555555555555555555555555";

        private const string Modulo11Line = "818400000010500123455555555555555550555555555550";

        [Theory]
        [InlineData(Modulo10Barcode, Modulo10Barcode, true)]
        [InlineData(Modulo10Line, Modulo10Barcode, true)]
        [InlineData(Modulo11Barcode, Modulo11Barcode, false)]
        [InlineData(Modulo11Line, Modulo11Barcode, false)]
        [InlineData("81630000001-4 50012345555-1 55555555555-9 55555555555-9", Modulo10Barcode, true)]
        public void Create_Valido_GuardaCodigoDeBarras(string text, string barcode, bool modulo10)
        {
            var code = CollectionCode.Create(text).Value;
            Assert.Equal(barcode, code.Value);
            Assert.Equal('1', code.Segment);
            Assert.Equal(modulo10, code.UsesModulo10);
            Assert.Equal(modulo10 ? Modulo10Line : Modulo11Line, code.ToLine());
            Assert.True(CollectionCode.IsValid(text));
        }

        [Theory]
        [InlineData("71630000001500123455555555555555555555555555", "MAAT.BOLETO.COLLECTION_FORMAT")]
        [InlineData("81530000001500123455555555555555555555555555", "MAAT.BOLETO.COLLECTION_FORMAT")]
        [InlineData("8163000000150012345555555555555555555555555", "MAAT.BOLETO.COLLECTION_FORMAT")]
        [InlineData("816300000014500123455551555555555559555555555", "MAAT.BOLETO.COLLECTION_FORMAT")]
        [InlineData(null, "MAAT.BOLETO.COLLECTION_FORMAT")]
        [InlineData("81620000001500123455555555555555555555555555", "MAAT.BOLETO.COLLECTION_CHECK_DIGIT")]
        [InlineData("81830000001500123455555555555555555555555555", "MAAT.BOLETO.COLLECTION_CHECK_DIGIT")]
        [InlineData("816300000015500123455551555555555559555555555559", "MAAT.BOLETO.FIELD_CHECK_DIGIT")]
        [InlineData("816300000014500123455552555555555559555555555559", "MAAT.BOLETO.FIELD_CHECK_DIGIT")]
        [InlineData("816300000014500123455551555555555558555555555559", "MAAT.BOLETO.FIELD_CHECK_DIGIT")]
        [InlineData("816300000014500123455551555555555559555555555558", "MAAT.BOLETO.FIELD_CHECK_DIGIT")]
        public void Create_Invalido_DevolveErro(string? text, string code)
        {
            Assert.Equal(code, Assert.Single(CollectionCode.Create(text).Errors).Code);
            Assert.False(CollectionCode.IsValid(text));
        }

        [Fact]
        public void Create_Mensagens_CitamDocumento()
        {
            Assert.Equal("O código de arrecadação 1 não está no formato esperado (44 ou 48 dígitos começando por 8, com identificador de valor de 6 a 9).", CollectionCode.Create("1").Errors[0].Message);
            Assert.Equal("O dígito verificador do código de arrecadação 81620000001500123455555555555555555555555555 não confere.", CollectionCode.Create("81620000001500123455555555555555555555555555").Errors[0].Message);
        }

        [Fact]
        public void Create_LinhaComDvGeralErrado_DevolveErroGeral()
        {
            var barcode = "81620000001500123455555555555555555555555555";
            var line = string.Empty;
            for (var block = 0; block < 4; block++)
            {
                var digits = barcode.Substring(block * 11, 11);
                line += digits + MaatLib.Algorithms.Modulo10.ComputeDigit(digits).Value;
            }

            Assert.Equal(BoletoErrorCodes.CollectionCheckDigit, Assert.Single(CollectionCode.Create(line).Errors).Code);
        }

        [Fact]
        public void Create_IdentificadorSeteENove_UsaModuloCerto()
        {
            Assert.True(CollectionCode.Create(Fix("81730000001500123455555555555555555555555555")).Value.UsesModulo10);
            Assert.False(CollectionCode.Create(Fix("81930000001500123455555555555555555555555555")).Value.UsesModulo10);
        }

        private static string Fix(string barcode)
        {
            for (var digit = '0'; digit <= '9'; digit++)
            {
                var candidate = barcode.Substring(0, 3) + digit + barcode.Substring(4);
                if (CollectionCode.IsValid(candidate))
                {
                    return candidate;
                }
            }

            return barcode;
        }
    }
}
