using VeritasLib.Algorithms;
using Xunit;

namespace VeritasLib.Tests.Algorithms
{
    public sealed class WeightSequenceTests
    {
        private const string Positive = "O peso deve ser maior ou igual a 1.";

        [Theory]
        [InlineData(0, 5, 2)]
        [InlineData(4, 5, 6)]
        public void Ascending_Posicao_PesoCrescente(int index, int length, int expected) =>
            Assert.Equal(expected, WeightSequence.Ascending(2).WeightAt(index, length));

        [Theory]
        [InlineData(0, 9, 10)]
        [InlineData(8, 9, 2)]
        [InlineData(0, 10, 11)]
        public void Descending_Posicao_PesoDecrescente(int index, int length, int expected) =>
            Assert.Equal(expected, WeightSequence.Descending(2).WeightAt(index, length));

        [Theory]
        [InlineData(11, 12, 2)]
        [InlineData(4, 12, 9)]
        [InlineData(3, 12, 2)]
        [InlineData(0, 12, 5)]
        public void Cyclic_Posicao_PesoCiclicoDaDireita(int index, int length, int expected) =>
            Assert.Equal(expected, WeightSequence.Cyclic(2, 9).WeightAt(index, length));

        [Theory]
        [InlineData(2, 3, 2)]
        [InlineData(1, 3, 1)]
        [InlineData(0, 3, 2)]
        public void Explicit_MaisDigitosQuePesos_RepeteParaEsquerda(int index, int length, int expected) =>
            Assert.Equal(expected, WeightSequence.Explicit(1, 2).WeightAt(index, length));

        [Fact]
        public void Explicit_ArrayAlterado_NaoAfetaSequencia()
        {
            var weights = new[] { 3, 4 };
            var sequence = WeightSequence.Explicit(weights);
            weights[1] = 9;
            Assert.Equal(4, sequence.WeightAt(0, 1));
        }

        [Fact]
        public void Cyclic_MinIgualMax_PesoUnico() => Assert.Equal(7, WeightSequence.Cyclic(7, 7).WeightAt(0, 3));

        [Fact]
        public void Fabricas_PesoUm_Aceito()
        {
            Assert.Equal(1, WeightSequence.Ascending(1).WeightAt(0, 1));
            Assert.Equal(1, WeightSequence.Descending(1).WeightAt(0, 1));
            Assert.Equal(1, WeightSequence.Cyclic(1, 2).WeightAt(0, 1));
        }

        [Fact]
        public void Fabricas_PesoMenorQueUm_LancaArgumentOutOfRangeException()
        {
            Support.ThrowsOutOfRange("first", Positive, () => WeightSequence.Ascending(0));
            Support.ThrowsOutOfRange("last", Positive, () => WeightSequence.Descending(0));
            Support.ThrowsOutOfRange("min", Positive, () => WeightSequence.Cyclic(0, 3));
        }

        [Fact]
        public void Cyclic_MaxMenorQueMin_LancaArgumentOutOfRangeException() =>
            Support.ThrowsOutOfRange("max", "O peso máximo deve ser maior ou igual ao peso mínimo.", () => WeightSequence.Cyclic(3, 2));

        [Fact]
        public void Explicit_NuloOuVazio_LancaExcecao()
        {
            Support.ThrowsNull("weights", () => WeightSequence.Explicit(null!));
            Support.ThrowsArgument("weights", "Informe ao menos um peso.", () => WeightSequence.Explicit());
        }
    }
}
