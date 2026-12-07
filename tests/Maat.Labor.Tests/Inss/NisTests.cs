using MaatLib.Labor.Inss;
using Xunit;

namespace MaatLib.Labor.Tests.Inss
{
    public class NisTests
    {
        [Theory]
        [InlineData("120.50503.73-5", "12050503735")]
        [InlineData("12050503735", "12050503735")]
        [InlineData(" 170.12345.67-3 ", "17012345673")]
        public void Create_NisValido_GuardaOsDigitos(string text, string value)
        {
            var nis = Nis.Create(text).Value;

            Assert.Equal(value, nis.Value);
            Assert.True(Nis.IsValid(text));
        }

        [Fact]
        public void Format_NisValido_AplicaAMascaraOficial()
        {
            var nis = Nis.Create("12050503735").Value;

            Assert.Equal("120.50503.73-5", nis.Format());
            Assert.Equal("120.50503.73-5", nis.ToString());
        }

        [Theory]
        [InlineData("1205050373", "O NIS 1205050373 não está no formato esperado (11 dígitos).")]
        [InlineData("120505037355", "O NIS 120505037355 não está no formato esperado (11 dígitos).")]
        [InlineData("1205050373A", "O NIS 1205050373A não está no formato esperado (11 dígitos).")]
        [InlineData(null, "O NIS  não está no formato esperado (11 dígitos).")]
        public void Create_FormatoInvalido_FalhaComFormato(string? text, string message)
        {
            Assert.Equal(new Error(NisErrorCodes.Format, message), Assert.Single(Nis.Create(text).Errors));
            Assert.False(Nis.IsValid(text));
        }

        [Fact]
        public void Create_DigitosRepetidos_FalhaComRepeticao() =>
            Assert.Equal(new Error(NisErrorCodes.RepeatedDigits, "O NIS 111.11111.11-1 não pode ter todos os dígitos iguais."), Assert.Single(Nis.Create("111.11111.11-1").Errors));

        [Fact]
        public void Create_DigitoErrado_FalhaComDigitoVerificador()
        {
            Assert.Equal(new Error(NisErrorCodes.CheckDigit, "O NIS 12050503736 tem dígito verificador inválido."), Assert.Single(Nis.Create("12050503736").Errors));
            Assert.False(Nis.IsValid("12050503736"));
        }

        [Fact]
        public void ComputeCheckDigit_Base_DevolveODigito()
        {
            Assert.Equal('5', Nis.ComputeCheckDigit("1205050373").Value);
            Assert.Equal('3', Nis.ComputeCheckDigit("170.12345.67").Value);
        }

        [Theory]
        [InlineData("120505037")]
        [InlineData("12050503735")]
        [InlineData("120505037A")]
        public void ComputeCheckDigit_BaseInvalida_FalhaComFormato(string text) =>
            Assert.Equal(new Error(NisErrorCodes.Format, "O número-base do NIS " + text + " não está no formato esperado (10 dígitos)."), Assert.Single(Nis.ComputeCheckDigit(text).Errors));

        [Fact]
        public void ComputeCheckDigit_Nulo_FalhaComFormato() =>
            Assert.Equal(NisErrorCodes.Format, Nis.ComputeCheckDigit(null).Errors[0].Code);

        [Fact]
        public void Equals_MesmoNumero_SaoIguais()
        {
            var first = Nis.Create("120.50503.73-5").Value;
            var second = Nis.Create("12050503735").Value;
            var other = Nis.Create("17012345673").Value;

            Assert.True(first == second);
            Assert.False(first != second);
            Assert.True(first.Equals(second));
            Assert.True(first.Equals((object)second));
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
            Assert.False(first == other);
            Assert.True(first != other);
            Assert.False(first.Equals(other));
            Assert.False(first.Equals((object)"12050503735"));
            Assert.False(first.Equals(null));
            Assert.False(first == null);
            Assert.False(null == first);
            Assert.True((Nis?)null == null);
        }
    }
}
