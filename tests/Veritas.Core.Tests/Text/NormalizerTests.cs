using VeritasLib.Text;
using Xunit;

namespace VeritasLib.Tests.Text
{
    public sealed class NormalizerTests
    {
        [Theory]
        [InlineData("529.982.247-25", "52998224725")]
        [InlineData("/0129:a", "0129")]
        [InlineData("", "")]
        public void DigitsOnly_Texto_SomenteDigitos(string value, string expected) => Assert.Equal(expected, Normalizer.DigitsOnly(value));

        [Theory]
        [InlineData("12.abc.345/01de-35", "12ABC34501DE35")]
        [InlineData("aZ@[`{09/:", "AZ09")]
        [InlineData("São Ç", "SAOC")]
        public void AlphanumericOnly_Texto_AlfanumericosMaiusculos(string value, string expected) => Assert.Equal(expected, Normalizer.AlphanumericOnly(value));

        [Theory]
        [InlineData("Ação São João", "Acao Sao Joao")]
        [InlineData("Ü ç ñ", "U c n")]
        [InlineData("sem acento", "sem acento")]
        public void RemoveAccents_Texto_SemDiacriticos(string value, string expected) => Assert.Equal(expected, Normalizer.RemoveAccents(value));

        [Fact]
        public void RemoveAccents_TextoDecomposto_RecompoeFormC()
        {
            var result = Normalizer.RemoveAccents("ÅÅ");
            Assert.Equal("AÅ".Normalize(System.Text.NormalizationForm.FormD).Length - 1, result.Length);
            Assert.True(result.IsNormalized(System.Text.NormalizationForm.FormC));
        }

        [Theory]
        [InlineData("(11) 98765-4321 / 12.3", "11987654321123")]
        [InlineData("ab.c@d", "abc@d")]
        public void RemoveMask_Texto_SemMascara(string value, string expected) => Assert.Equal(expected, Normalizer.RemoveMask(value));

        [Theory]
        [InlineData("", false)]
        [InlineData("1", true)]
        [InlineData("111", true)]
        [InlineData("112", false)]
        [InlineData("211", false)]
        [InlineData("121", false)]
        public void IsRepeatedSequence_Texto_IndicaRepeticao(string value, bool expected) => Assert.Equal(expected, Normalizer.IsRepeatedSequence(value));

        [Fact]
        public void Metodos_Nulo_LancaArgumentNullException()
        {
            Support.ThrowsNull("value", () => Normalizer.DigitsOnly(null!));
            Support.ThrowsNull("value", () => Normalizer.AlphanumericOnly(null!));
            Support.ThrowsNull("value", () => Normalizer.RemoveAccents(null!));
            Support.ThrowsNull("value", () => Normalizer.RemoveMask(null!));
            Support.ThrowsNull("value", () => Normalizer.IsRepeatedSequence(null!));
        }
    }
}
