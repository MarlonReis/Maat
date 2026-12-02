using System;
using System.Text;
using Xunit;

namespace MaatLib.Rules.Tests
{
    public sealed class StringTests
    {
        private static readonly Encoding Latin1 = Encoding.GetEncoding("ISO-8859-1");

        [Fact]
        public void ExactLength_DelegaAoCore()
        {
            Check.Valid<string?>("abc", b => b.ExactLength(3));
            Check.Overloads<string?>("ab", CoreErrorCodes.ExactLength, "O campo Value deve ter exatamente 3 caracteres.", (b, m, c) => b.ExactLength(3, m, c), (b, m, c) => b.ExactLength(3, m, c));
        }

        [Theory]
        [InlineData("ação", 6, true)]
        [InlineData("ação", 5, false)]
        [InlineData("", 0, true)]
        public void ByteLength_Utf8_ContaBytes(string value, int max, bool valid)
        {
            if (valid)
            {
                Check.Valid<string?>(value, b => b.ByteLength(max, Encoding.UTF8));
            }
            else
            {
                Check.Invalid<string?>(value, b => b.ByteLength(max, Encoding.UTF8), StringErrorCodes.ByteLength, "O campo Value deve ter no máximo 5 bytes; tem 6.");
            }
        }

        [Fact]
        public void ByteLength_Latin1_UmBytePorCaractere()
        {
            Check.Valid<string?>("ação", b => b.ByteLength(4, Latin1));
            Check.Overloads<string?>("ação", StringErrorCodes.ByteLength, "O campo Value deve ter no máximo 3 bytes; tem 4.", (b, m, c) => b.ByteLength(3, Latin1, m, c), (b, m, c) => b.ByteLength(3, Latin1, m, c));
            Check.ThrowsNull("encoding", () => Check.Run<string?>("a", b => b.ByteLength(1, null!)));
            Check.ThrowsOutOfRange("max", () => Check.Run<string?>("a", b => b.ByteLength(-1, Latin1)));
            Check.Valid<string?>("a", b => b.When(_ => false).ByteLength(0, Latin1));
        }

        [Theory]
        [InlineData("BR123", "BR", StringComparison.Ordinal, true)]
        [InlineData("br123", "BR", StringComparison.Ordinal, false)]
        [InlineData("br123", "BR", StringComparison.OrdinalIgnoreCase, true)]
        [InlineData("123BR", "BR", StringComparison.Ordinal, false)]
        public void StartsWith_ComparacaoExplicita(string value, string prefix, StringComparison comparison, bool valid) =>
            Assert.Equal(valid, Check.Run<string?>(value, b => b.StartsWith(prefix, comparison)).IsSuccess);

        [Theory]
        [InlineData("123BR", "BR", StringComparison.Ordinal, true)]
        [InlineData("123br", "BR", StringComparison.Ordinal, false)]
        [InlineData("123br", "BR", StringComparison.OrdinalIgnoreCase, true)]
        [InlineData("BR123", "BR", StringComparison.Ordinal, false)]
        public void EndsWith_ComparacaoExplicita(string value, string suffix, StringComparison comparison, bool valid) =>
            Assert.Equal(valid, Check.Run<string?>(value, b => b.EndsWith(suffix, comparison)).IsSuccess);

        [Theory]
        [InlineData("aXb", "X", StringComparison.Ordinal, true)]
        [InlineData("axb", "X", StringComparison.Ordinal, false)]
        [InlineData("axb", "X", StringComparison.OrdinalIgnoreCase, true)]
        [InlineData("X", "X", StringComparison.Ordinal, true)]
        public void Contains_ENotContains_SaoOpostos(string value, string fragment, StringComparison comparison, bool contains)
        {
            Assert.Equal(contains, Check.Run<string?>(value, b => b.Contains(fragment, comparison)).IsSuccess);
            Assert.Equal(!contains, Check.Run<string?>(value, b => b.NotContains(fragment, comparison)).IsSuccess);
        }

        [Fact]
        public void Trechos_Sobrecargas_SeguemAConvencao()
        {
            Check.Overloads<string?>("x", StringErrorCodes.StartsWith, "O campo Value deve começar com BR.", (b, m, c) => b.StartsWith("BR", StringComparison.Ordinal, m, c), (b, m, c) => b.StartsWith("BR", StringComparison.Ordinal, m, c));
            Check.Overloads<string?>("x", StringErrorCodes.EndsWith, "O campo Value deve terminar com BR.", (b, m, c) => b.EndsWith("BR", StringComparison.Ordinal, m, c), (b, m, c) => b.EndsWith("BR", StringComparison.Ordinal, m, c));
            Check.Overloads<string?>("x", StringErrorCodes.Contains, "O campo Value deve conter BR.", (b, m, c) => b.Contains("BR", StringComparison.Ordinal, m, c), (b, m, c) => b.Contains("BR", StringComparison.Ordinal, m, c));
            Check.Overloads<string?>("BR", StringErrorCodes.NotContains, "O campo Value não pode conter BR.", (b, m, c) => b.NotContains("BR", StringComparison.Ordinal, m, c), (b, m, c) => b.NotContains("BR", StringComparison.Ordinal, m, c));
            Check.ThrowsNull("text", () => Check.Run<string?>("a", b => b.Contains(null!, StringComparison.Ordinal)));
        }

        [Theory]
        [InlineData("0123456789", true)]
        [InlineData("", true)]
        [InlineData("12a", false)]
        [InlineData("１２", false)]
        [InlineData("/", false)]
        [InlineData(":", false)]
        public void Digits_SoDigitosAscii(string value, bool valid) =>
            Assert.Equal(valid, Check.Run<string?>(value, b => b.Digits()).IsSuccess);

        [Theory]
        [InlineData("José", true)]
        [InlineData("Jo se", false)]
        [InlineData("Jose1", false)]
        public void Letters_LetrasUnicode(string value, bool valid) =>
            Assert.Equal(valid, Check.Run<string?>(value, b => b.Letters()).IsSuccess);

        [Theory]
        [InlineData("Ação123", true)]
        [InlineData("A-1", false)]
        [InlineData("A ", false)]
        [InlineData("A٣", false)]
        public void Alphanumeric_LetrasEDigitosAscii(string value, bool valid) =>
            Assert.Equal(valid, Check.Run<string?>(value, b => b.Alphanumeric()).IsSuccess);

        [Theory]
        [InlineData("abc~\u007F", true)]
        [InlineData("ação", false)]
        [InlineData("\u0080", false)]
        public void Ascii_AteU007F(string value, bool valid) =>
            Assert.Equal(valid, Check.Run<string?>(value, b => b.Ascii()).IsSuccess);

        [Theory]
        [InlineData("Acao", true)]
        [InlineData("Ação", false)]
        [InlineData("é", false)]
        public void NoAccents_SemDiacriticos(string value, bool valid) =>
            Assert.Equal(valid, Check.Run<string?>(value, b => b.NoAccents()).IsSuccess);

        [Theory]
        [InlineData("SP-1 Ç", true, false)]
        [InlineData("sp-1 ç", false, true)]
        [InlineData("Sp", false, false)]
        [InlineData("12-", true, true)]
        public void UpperCaseLowerCase_ConfereCaixa(string value, bool upper, bool lower)
        {
            Assert.Equal(upper, Check.Run<string?>(value, b => b.UpperCase()).IsSuccess);
            Assert.Equal(lower, Check.Run<string?>(value, b => b.LowerCase()).IsSuccess);
        }

        [Theory]
        [InlineData("a b", true)]
        [InlineData("", true)]
        [InlineData(" a", false)]
        [InlineData("a ", false)]
        [InlineData("a\t", false)]
        public void Trimmed_SemEspacosNasPontas(string value, bool valid) =>
            Assert.Equal(valid, Check.Run<string?>(value, b => b.Trimmed()).IsSuccess);

        [Theory]
        [InlineData("linha única", true)]
        [InlineData("a\tb", false)]
        [InlineData("a\nb", false)]
        [InlineData("\u0000", false)]
        public void NoControlChars_SemControles(string value, bool valid) =>
            Assert.Equal(valid, Check.Run<string?>(value, b => b.NoControlChars()).IsSuccess);

        [Fact]
        public void ClassesDeCaracteres_Sobrecargas_SeguemAConvencao()
        {
            Check.Overloads<string?>("a", StringErrorCodes.Digits, "O campo Value deve conter apenas dígitos.", (b, m, c) => b.Digits(m, c), (b, m, c) => b.Digits(m, c));
            Check.Overloads<string?>("1", StringErrorCodes.Letters, "O campo Value deve conter apenas letras.", (b, m, c) => b.Letters(m, c), (b, m, c) => b.Letters(m, c));
            Check.Overloads<string?>("-", StringErrorCodes.Alphanumeric, "O campo Value deve conter apenas letras e dígitos.", (b, m, c) => b.Alphanumeric(m, c), (b, m, c) => b.Alphanumeric(m, c));
            Check.Overloads<string?>("ç", StringErrorCodes.Ascii, "O campo Value deve conter apenas caracteres ASCII.", (b, m, c) => b.Ascii(m, c), (b, m, c) => b.Ascii(m, c));
            Check.Overloads<string?>("é", StringErrorCodes.NoAccents, "O campo Value não pode ter acentos.", (b, m, c) => b.NoAccents(m, c), (b, m, c) => b.NoAccents(m, c));
            Check.Overloads<string?>("a", StringErrorCodes.UpperCase, "O campo Value deve estar em letras maiúsculas.", (b, m, c) => b.UpperCase(m, c), (b, m, c) => b.UpperCase(m, c));
            Check.Overloads<string?>("A", StringErrorCodes.LowerCase, "O campo Value deve estar em letras minúsculas.", (b, m, c) => b.LowerCase(m, c), (b, m, c) => b.LowerCase(m, c));
            Check.Overloads<string?>(" a", StringErrorCodes.Trimmed, "O campo Value não pode começar nem terminar com espaços.", (b, m, c) => b.Trimmed(m, c), (b, m, c) => b.Trimmed(m, c));
            Check.Overloads<string?>("\t", StringErrorCodes.NoControlChars, "O campo Value não pode ter caracteres de controle.", (b, m, c) => b.NoControlChars(m, c), (b, m, c) => b.NoControlChars(m, c));
        }

        [Fact]
        public void AllowedChars_SoConjunto()
        {
            Check.Valid<string?>("CAFE01", b => b.AllowedChars("ABCDEF0123456789"));
            Check.Valid<string?>(string.Empty, b => b.AllowedChars("A"));
            Check.Overloads<string?>("CAFEX", StringErrorCodes.AllowedChars, "O campo Value só pode conter os caracteres ABCDEF.", (b, m, c) => b.AllowedChars("ABCDEF", m, c), (b, m, c) => b.AllowedChars("ABCDEF", m, c));
            Check.ThrowsNull("allowed", () => Check.Run<string?>("a", b => b.AllowedChars(null!)));
        }

        [Theory]
        [InlineData("Ação Ltda", "ACAO LTDA", true)]
        [InlineData("acao ltda", "AÇÃO LTDA", true)]
        [InlineData("Ação Ltda", "Acao S/A", false)]
        [InlineData("Ação", null, true)]
        public void EqualIgnoringCaseAndAccents_ValorFixo(string value, string? expected, bool valid) =>
            Assert.Equal(valid, Check.Run<string?>(value, b => b.EqualIgnoringCaseAndAccents(expected)).IsSuccess);

        [Fact]
        public void EqualIgnoringCaseAndAccents_OutroCampo()
        {
            Check.Valid<string?>("São Paulo", b => b.EqualIgnoringCaseAndAccents(x => x.Other), "SAO PAULO");
            Check.Overloads<string?>("Rio", StringErrorCodes.EqualIgnoringCaseAndAccents, "O campo Value deve ser igual a São Paulo.", (b, m, c) => b.EqualIgnoringCaseAndAccents(x => x.Other, m, c), (b, m, c) => b.EqualIgnoringCaseAndAccents(x => x.Other, m, c), "São Paulo");
            Check.Overloads<string?>("Rio", StringErrorCodes.EqualIgnoringCaseAndAccents, "O campo Value deve ser igual a Niterói.", (b, m, c) => b.EqualIgnoringCaseAndAccents("Niterói", m, c), (b, m, c) => b.EqualIgnoringCaseAndAccents("Niterói", m, c));
            Check.ThrowsNull("other", () => Check.Run<string?>("a", b => b.EqualIgnoringCaseAndAccents((Func<Box<string?>, string?>)null!)));
        }

        [Fact]
        public void RegrasDeTexto_ValorNulo_Validas() =>
            Check.Valid<string?>(null, b => b.ByteLength(0, Latin1).StartsWith("x", StringComparison.Ordinal).EndsWith("x", StringComparison.Ordinal)
                .Contains("x", StringComparison.Ordinal).NotContains(string.Empty, StringComparison.Ordinal).Digits().Letters().Alphanumeric().Ascii()
                .NoAccents().UpperCase().LowerCase().Trimmed().NoControlChars().AllowedChars("x").EqualIgnoringCaseAndAccents("x"));
    }
}
