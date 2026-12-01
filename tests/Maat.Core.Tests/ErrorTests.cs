using Xunit;

namespace MaatLib.Tests
{
    public sealed class ErrorTests
    {
        [Fact]
        public void Construtor_ValoresCompletos_PreenchePropriedades()
        {
            var error = new Error("MAAT.CPF.INVALID", "CPF inválido.", "Cpf", Severity.Warning);
            Assert.Equal("MAAT.CPF.INVALID", error.Code);
            Assert.Equal("CPF inválido.", error.Message);
            Assert.Equal("Cpf", error.Field);
            Assert.Equal(Severity.Warning, error.Severity);
        }

        [Fact]
        public void Construtor_SemCampoNemGravidade_UsaPadroes()
        {
            var error = new Error("MAAT.X", "Mensagem");
            Assert.Null(error.Field);
            Assert.Equal(Severity.Error, error.Severity);
        }

        [Fact]
        public void Construtor_CodigoNulo_LancaArgumentNullException() =>
            Support.ThrowsNull("code", () => new Error(null!, "m"));

        [Fact]
        public void Construtor_MensagemNula_LancaArgumentNullException() =>
            Support.ThrowsNull("message", () => new Error("MAAT.X", null!));

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Construtor_CodigoVazio_LancaArgumentException(string code) =>
            Support.ThrowsArgument("code", "O código do erro é obrigatório.", () => new Error(code, "m"));

        [Fact]
        public void Construtor_CodigoComEspacosNasPontas_Aceita() =>
            Assert.Equal(" MAAT.X ", new Error(" MAAT.X ", "m").Code);

        [Fact]
        public void WithField_NovoCampo_CopiaDemaisValores()
        {
            var copy = Support.ErrorC.WithField("Outro");
            Assert.Equal(new Error("MAAT.C", "Erro C", "Outro", Severity.Warning), copy);
        }

        [Fact]
        public void Equals_MesmosValores_Iguais()
        {
            var left = new Error("MAAT.X", "m", "f", Severity.Information);
            var right = new Error("MAAT.X", "m", "f", Severity.Information);
            Assert.True(left.Equals(right));
            Assert.True(left.Equals((object)right));
            Assert.True(left == right);
            Assert.False(left != right);
            Assert.Equal(left.GetHashCode(), right.GetHashCode());
        }

        [Theory]
        [InlineData("MAAT.Y", "m", "f", Severity.Information)]
        [InlineData("MAAT.X", "n", "f", Severity.Information)]
        [InlineData("MAAT.X", "m", "g", Severity.Information)]
        [InlineData("MAAT.X", "m", null, Severity.Information)]
        [InlineData("MAAT.X", "m", "f", Severity.Error)]
        [InlineData("ver.x", "m", "f", Severity.Information)]
        public void Equals_AlgumValorDiferente_Diferentes(string code, string message, string? field, Severity severity)
        {
            var left = new Error("MAAT.X", "m", "f", Severity.Information);
            var right = new Error(code, message, field, severity);
            Assert.False(left.Equals(right));
            Assert.False(left == right);
            Assert.True(left != right);
        }

        [Fact]
        public void Equals_NuloOuOutroTipo_Falso()
        {
            Assert.False(Support.ErrorA.Equals(null));
            Assert.False(Support.ErrorA.Equals((object)"MAAT.A"));
            Assert.False(Support.ErrorA == null);
            Assert.True((Error?)null == null);
        }

        [Fact]
        public void GetHashCode_BaseadoNoCodigo_IgualAoHashOrdinal() =>
            Assert.Equal(System.StringComparer.Ordinal.GetHashCode("MAAT.A"), Support.ErrorA.GetHashCode());

        [Fact]
        public void ToString_ComCampo_IncluiCampo() => Assert.Equal("[MAAT.A] CampoA: Erro A", Support.ErrorA.ToString());

        [Fact]
        public void ToString_SemCampo_OmiteCampo() => Assert.Equal("[MAAT.B] Erro B", Support.ErrorB.ToString());
    }
}
