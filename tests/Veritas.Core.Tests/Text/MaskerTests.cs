using VeritasLib.Text;
using Xunit;

namespace VeritasLib.Tests.Text
{
    public sealed class MaskerTests
    {
        [Theory]
        [InlineData("52998224725", "000.000.000-00", "529.982.247-25")]
        [InlineData("ab", "AA", "ab")]
        [InlineData("aZ", "A-A", "a-Z")]
        [InlineData("a1", "**", "a1")]
        [InlineData("12ABC34501DE35", "**.***.***/****-00", "12.ABC.345/01DE-35")]
        [InlineData("", "--", "--")]
        [InlineData("09", "(00)", "(09)")]
        public void Apply_ValorCompativel_Formata(string value, string pattern, string expected) =>
            Assert.Equal(expected, Masker.Apply(value, pattern).Value);

        [Theory]
        [InlineData("5299822472", "000.000.000-00")]
        [InlineData("529982247250", "000.000.000-00")]
        [InlineData("a", "0")]
        [InlineData("/", "0")]
        [InlineData(":", "0")]
        [InlineData("1", "A")]
        [InlineData("@", "A")]
        [InlineData("[", "A")]
        [InlineData("-", "*")]
        [InlineData("x", "")]
        public void Apply_ValorIncompativel_FalhaMascara(string value, string pattern)
        {
            var error = Support.SingleError(Masker.Apply(value, pattern));
            Assert.Equal(new Error("VER.MASK.MISMATCH", "O valor não corresponde à máscara " + pattern + "."), error);
        }

        [Fact]
        public void Apply_Nulos_LancaArgumentNullException()
        {
            Support.ThrowsNull("value", () => Masker.Apply(null!, "0"));
            Support.ThrowsNull("pattern", () => Masker.Apply("1", null!));
        }

        [Theory]
        [InlineData("529.982.247-25", 3, 2, '*', "529.***.***-25")]
        [InlineData("52998224725", 0, 0, '#', "###########")]
        [InlineData("1234", 2, 2, '*', "1234")]
        [InlineData("1234", 3, 3, '*', "1234")]
        [InlineData("1234", 1, 0, '*', "1***")]
        [InlineData("1234", 0, 1, '*', "***4")]
        [InlineData("ab-cd", 1, 1, '*', "a*-*d")]
        public void Redact_Valor_OcultaMeio(string value, int keepStart, int keepEnd, char mask, string expected) =>
            Assert.Equal(expected, Masker.Redact(value, keepStart, keepEnd, mask));

        [Fact]
        public void Redact_CaracterePadrao_Asterisco() => Assert.Equal("1**4", Masker.Redact("1234", 1, 1));

        [Fact]
        public void Redact_ArgumentosInvalidos_LancaExcecao()
        {
            const string message = "A quantidade de caracteres preservados não pode ser negativa.";
            Support.ThrowsNull("value", () => Masker.Redact(null!, 0, 0));
            Support.ThrowsOutOfRange("keepStart", message, () => Masker.Redact("1", -1, 0));
            Support.ThrowsOutOfRange("keepEnd", message, () => Masker.Redact("1", 0, -1));
        }
    }
}
