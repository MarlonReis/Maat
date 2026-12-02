using MaatLib.Brazil;
using Xunit;

namespace MaatLib.Identity.Tests.Brazil
{
    public sealed class PhoneAndCurrencyTests
    {
        [Theory]
        [InlineData("(11) 91234-5678", "11912345678", "11", "912345678", true, "(11) 91234-5678", "(11) *****-5678")]
        [InlineData("+55 11 91234-5678", "11912345678", "11", "912345678", true, "(11) 91234-5678", "(11) *****-5678")]
        [InlineData("5511912345678", "11912345678", "11", "912345678", true, "(11) 91234-5678", "(11) *****-5678")]
        [InlineData("55912345678", "55912345678", "55", "912345678", true, "(55) 91234-5678", "(55) *****-5678")]
        [InlineData("(21) 2345-6789", "2123456789", "21", "23456789", false, "(21) 2345-6789", "(21) ****-6789")]
        [InlineData("+55 (99) 5345-6789", "9953456789", "99", "53456789", false, "(99) 5345-6789", "(99) ****-6789")]
        [InlineData("551132345678", "1132345678", "11", "32345678", false, "(11) 3234-5678", "(11) ****-5678")]
        public void Create_TelefonesValidos(string text, string value, string area, string number, bool mobile, string format, string mask)
        {
            var phone = BrazilianPhone.Create(text).Value;
            Assert.Equal(value, phone.Value);
            Assert.Equal(area, phone.AreaCode);
            Assert.Equal(number, phone.Number);
            Assert.Equal(mobile, phone.IsMobile);
            Assert.Equal(format, phone.Format());
            Assert.Equal(mask, phone.Mask());
            Assert.Equal("+55" + value, phone.ToE164());
            Assert.True(BrazilianPhone.IsValid(text));
        }

        [Theory]
        [InlineData("1112345678")]
        [InlineData("1162345678")]
        [InlineData("11812345678")]
        [InlineData("1191234567")]
        [InlineData("119123456789")]
        [InlineData("11 9123A-5678")]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("+5511812345678")]
        public void Create_FormatoInvalido_FalhaComPhone(string? text)
        {
            Assert.Equal(
                new Error(BrazilErrorCodes.Phone, "O telefone " + text + " deve ter DDD e 8 dígitos (fixo, começando por 2 a 5) ou 9 dígitos (celular, começando por 9)."),
                Assert.Single(BrazilianPhone.Create(text).Errors));
            Assert.False(BrazilianPhone.IsValid(text));
        }

        [Theory]
        [InlineData("(10) 91234-5678", "10")]
        [InlineData("(20) 2345-6789", "20")]
        [InlineData("(00) 91234-5678", "00")]
        public void Create_DddInexistente_FalhaComAreaCode(string text, string area) =>
            Assert.Equal(new Error(BrazilErrorCodes.AreaCode, "O DDD " + area + " não existe no plano de numeração brasileiro."), Assert.Single(BrazilianPhone.Create(text).Errors));

        [Theory]
        [InlineData("11", true)]
        [InlineData("(99)", true)]
        [InlineData("19", true)]
        [InlineData("20", false)]
        [InlineData("23", false)]
        [InlineData("1", false)]
        [InlineData("111", false)]
        [InlineData("1A", false)]
        [InlineData(null, false)]
        public void IsAreaCode_ConfereOPlanoDeNumeracao(string? text, bool expected) => Assert.Equal(expected, BrazilianPhone.IsAreaCode(text));

        [Fact]
        public void IsAreaCode_Exatamente67Ddds()
        {
            var count = 0;
            for (var code = 0; code < 100; code++)
            {
                count += BrazilianPhone.IsAreaCode(code.ToString("00", System.Globalization.CultureInfo.InvariantCulture)) ? 1 : 0;
            }

            Assert.Equal(67, count);
        }

        [Theory]
        [InlineData("2.345", "2.34")]
        [InlineData("2.355", "2.36")]
        [InlineData("2.3451", "2.35")]
        [InlineData("-2.345", "-2.34")]
        [InlineData("10", "10")]
        public void Round_MetadeParaOPar(string value, string expected) =>
            Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), BrazilianCurrency.Round(decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture)));

        [Theory]
        [InlineData("1234.5", "R$ 1.234,50")]
        [InlineData("0", "R$ 0,00")]
        [InlineData("0.005", "R$ 0,00")]
        [InlineData("-10", "-R$ 10,00")]
        [InlineData("1234567.891", "R$ 1.234.567,89")]
        [InlineData("999", "R$ 999,00")]
        public void Format_PadraoBrasileiro(string value, string expected) =>
            Cultures.Each(() => Assert.Equal(expected, BrazilianCurrency.Format(decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture))));

        [Theory]
        [InlineData("1.234,56", "1234.56")]
        [InlineData("R$ 1.234,56", "1234.56")]
        [InlineData("R$1234,5", "1234.5")]
        [InlineData(" -R$ 10 ", "-10")]
        [InlineData("-10,00", "-10")]
        [InlineData("0,01", "0.01")]
        [InlineData("12.345.678,90", "12345678.90")]
        [InlineData("100", "100")]
        [InlineData("123.456", "123456")]
        [InlineData("- R$ 10,00", "-10")]
        [InlineData("1,5", "1.5")]
        public void Parse_ValoresValidos(string text, string expected) =>
            Cultures.Each(() => Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), BrazilianCurrency.Parse(text).Value));

        [Theory]
        [InlineData("1,234")]
        [InlineData("1.23,45")]
        [InlineData("1234.56")]
        [InlineData("1.2345,6")]
        [InlineData("1234.567")]
        [InlineData(".123,00")]
        [InlineData("1..234")]
        [InlineData("1,")]
        [InlineData(",50")]
        [InlineData("R$")]
        [InlineData("abc")]
        [InlineData("1,a")]
        [InlineData("1a.234")]
        [InlineData("1.23a")]
        [InlineData("US$ 10")]
        [InlineData("--10")]
        [InlineData("1,555")]
        [InlineData("1,50,5")]
        [InlineData("")]
        [InlineData("99999999999999999999999999999,00")]
        [InlineData(null)]
        public void Parse_ValoresInvalidos_FalhaComCurrency(string? text)
        {
            Assert.Equal(new Error(BrazilErrorCodes.Currency, "O valor " + text + " não está no formato de reais, como 1.234,56."), Assert.Single(BrazilianCurrency.Parse(text).Errors));
            Assert.False(BrazilianCurrency.IsValid(text));
        }

        [Theory]
        [InlineData("0", "zero real")]
        [InlineData("1", "um real")]
        [InlineData("2", "dois reais")]
        [InlineData("0.01", "um centavo")]
        [InlineData("0.5", "cinquenta centavos")]
        [InlineData("1.01", "um real e um centavo")]
        [InlineData("10", "dez reais")]
        [InlineData("15", "quinze reais")]
        [InlineData("19", "dezenove reais")]
        [InlineData("20", "vinte reais")]
        [InlineData("21", "vinte e um reais")]
        [InlineData("99.99", "noventa e nove reais e noventa e nove centavos")]
        [InlineData("100", "cem reais")]
        [InlineData("101", "cento e um reais")]
        [InlineData("110", "cento e dez reais")]
        [InlineData("200", "duzentos reais")]
        [InlineData("999", "novecentos e noventa e nove reais")]
        [InlineData("1000", "mil reais")]
        [InlineData("1001.01", "mil e um reais e um centavo")]
        [InlineData("1100", "mil e cem reais")]
        [InlineData("1234.56", "mil duzentos e trinta e quatro reais e cinquenta e seis centavos")]
        [InlineData("2000", "dois mil reais")]
        [InlineData("21000", "vinte e um mil reais")]
        [InlineData("100000", "cem mil reais")]
        [InlineData("1000000", "um milhão de reais")]
        [InlineData("1000001", "um milhão e um reais")]
        [InlineData("1200000", "um milhão e duzentos mil reais")]
        [InlineData("1234567", "um milhão duzentos e trinta e quatro mil quinhentos e sessenta e sete reais")]
        [InlineData("2000000", "dois milhões de reais")]
        [InlineData("1000000000", "um bilhão de reais")]
        [InlineData("3000000000", "três bilhões de reais")]
        [InlineData("1000000000000", "um trilhão de reais")]
        [InlineData("2000000000000.5", "dois trilhões de reais e cinquenta centavos")]
        [InlineData("999999999999999.99", "novecentos e noventa e nove trilhões novecentos e noventa e nove bilhões novecentos e noventa e nove milhões novecentos e noventa e nove mil novecentos e noventa e nove reais e noventa e nove centavos")]
        [InlineData("-10", "menos dez reais")]
        [InlineData("14", "quatorze reais")]
        [InlineData("13", "treze reais")]
        [InlineData("3", "três reais")]
        [InlineData("4", "quatro reais")]
        [InlineData("5", "cinco reais")]
        [InlineData("6", "seis reais")]
        [InlineData("7", "sete reais")]
        [InlineData("8", "oito reais")]
        [InlineData("9", "nove reais")]
        [InlineData("11", "onze reais")]
        [InlineData("12", "doze reais")]
        [InlineData("16", "dezesseis reais")]
        [InlineData("17", "dezessete reais")]
        [InlineData("18", "dezoito reais")]
        [InlineData("30", "trinta reais")]
        [InlineData("40", "quarenta reais")]
        [InlineData("50", "cinquenta reais")]
        [InlineData("60", "sessenta reais")]
        [InlineData("70", "setenta reais")]
        [InlineData("80", "oitenta reais")]
        [InlineData("90", "noventa reais")]
        [InlineData("300", "trezentos reais")]
        [InlineData("400", "quatrocentos reais")]
        [InlineData("500", "quinhentos reais")]
        [InlineData("600", "seiscentos reais")]
        [InlineData("700", "setecentos reais")]
        [InlineData("800", "oitocentos reais")]
        [InlineData("900", "novecentos reais")]
        [InlineData("1099", "mil e noventa e nove reais")]
        [InlineData("1101", "mil cento e um reais")]
        [InlineData("1000099", "um milhão e noventa e nove reais")]
        [InlineData("2000000000000", "dois trilhões de reais")]
        public void ToWords_PorExtenso(string value, string expected) =>
            Assert.Equal(expected, BrazilianCurrency.ToWords(decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture)).Value);

        [Theory]
        [InlineData("0.001")]
        [InlineData("1.005")]
        [InlineData("1000000000000000")]
        [InlineData("-1000000000000000")]
        public void ToWords_ForaDoIntervalo_FalhaComCurrencyRange(string value) =>
            Assert.Equal(
                new Error(BrazilErrorCodes.CurrencyRange, "O valor " + value + " não pode ser escrito por extenso: use até 2 casas decimais e no máximo 999 trilhões."),
                Assert.Single(BrazilianCurrency.ToWords(decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture)).Errors));
    }
}
