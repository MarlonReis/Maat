using VeritasLib.Algorithms;
using Xunit;

namespace VeritasLib.Tests.Algorithms
{
    public sealed class Modulo11Tests
    {
        private static readonly WeightSequence Cpf = WeightSequence.Descending(2);
        private static readonly WeightSequence Cnpj = WeightSequence.Cyclic(2, 9);

        [Theory]
        [InlineData("529982247", '2')]
        [InlineData("5299822472", '5')]
        [InlineData("111444777", '3')]
        [InlineData("1114447773", '5')]
        [InlineData("100000001", '0')]
        [InlineData("100000006", '0')]
        public void ComputeDigit_Cpf_DigitoConhecido(string digits, char expected) =>
            Assert.Equal(expected, Modulo11.ComputeDigit(digits, Cpf, Modulo11Policy.Complement()).Value);

        [Theory]
        [InlineData("112223330001", '8')]
        [InlineData("1122233300018", '1')]
        public void ComputeDigit_Cnpj_DigitoConhecido(string digits, char expected) =>
            Assert.Equal(expected, Modulo11.ComputeDigit(digits, Cnpj, Modulo11Policy.Complement()).Value);

        [Fact]
        public void ComputeDigit_ComplementoDez_UsaCaractereDeDez() =>
            Assert.Equal('X', Modulo11.ComputeDigit("100000001", Cpf, Modulo11Policy.Complement('X', '0')).Value);

        [Fact]
        public void ComputeDigit_ComplementoOnze_UsaCaractereDeOnze() =>
            Assert.Equal('1', Modulo11.ComputeDigit("100000006", Cpf, Modulo11Policy.Complement('X', '1')).Value);

        [Theory]
        [InlineData("100000003", 'X')]
        [InlineData("100000018", '3')]
        public void ComputeDigit_Resto_UsaRestoOuCaractereDeDez(string digits, char expected) =>
            Assert.Equal(expected, Modulo11.ComputeDigit(digits, WeightSequence.Ascending(2), Modulo11Policy.Remainder('X')).Value);

        [Fact]
        public void ComputeDigit_RestoDezPadrao_Zero() =>
            Assert.Equal('0', Modulo11.ComputeDigit("100000003", WeightSequence.Ascending(2), Modulo11Policy.Remainder()).Value);

        [Fact]
        public void ComputeDigit_PisComPesosExplicitos_DigitoConhecido() =>
            Assert.Equal('3', Modulo11.ComputeDigit("1205643233", WeightSequence.Explicit(3, 2, 9, 8, 7, 6, 5, 4, 3, 2), Modulo11Policy.Complement()).Value);

        [Fact]
        public void ComputeDigit_Vazio_FalhaEntradaVazia()
        {
            var error = Support.SingleError(Modulo11.ComputeDigit(string.Empty, Cpf, Modulo11Policy.Complement()));
            Assert.Equal(new Error("VER.ALGORITHM.EMPTY_INPUT", "A sequência de dígitos não pode ser vazia."), error);
        }

        [Theory]
        [InlineData("12a4", 'a', 2)]
        [InlineData("/123", '/', 0)]
        [InlineData("123:", ':', 3)]
        [InlineData("1 2", ' ', 1)]
        public void ComputeDigit_CaractereNaoDigito_FalhaComPosicao(string digits, char character, int position)
        {
            var error = Support.SingleError(Modulo11.ComputeDigit(digits, Cpf, Modulo11Policy.Complement()));
            Assert.Equal("VER.ALGORITHM.NON_DIGIT", error.Code);
            Assert.Equal($"A sequência contém o caractere '{character}' na posição {position}, mas só aceita dígitos de 0 a 9.", error.Message);
        }

        [Fact]
        public void ComputeDigit_ArgumentosNulos_LancaArgumentNullException()
        {
            Support.ThrowsNull("digits", () => Modulo11.ComputeDigit(null!, Cpf, Modulo11Policy.Complement()));
            Support.ThrowsNull("weights", () => Modulo11.ComputeDigit("1", null!, Modulo11Policy.Complement()));
            Support.ThrowsNull("policy", () => Modulo11.ComputeDigit("1", Cpf, null!));
        }
    }
}
