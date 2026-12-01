using System;
using System.Linq;
using VeritasLib.Internal;

namespace VeritasLib.Algorithms
{
    /// <summary>Sequência de pesos aplicada aos dígitos em uma soma ponderada.</summary>
    /// <remarks>
    /// Imutável e thread-safe. As formas mais comuns nos documentos brasileiros são:
    /// <list type="bullet">
    /// <item><description><see cref="Descending"/>: CPF (10 a 2 e 11 a 2).</description></item>
    /// <item><description><see cref="Cyclic"/>: CNPJ, chave de acesso da NF-e e boleto (2 a 9, da direita para a esquerda).</description></item>
    /// <item><description><see cref="Ascending"/>: título de eleitor (2 a 9, da esquerda para a direita).</description></item>
    /// <item><description><see cref="Explicit"/>: PIS/PASEP (3, 2, 9, 8, 7, 6, 5, 4, 3, 2).</description></item>
    /// </list>
    /// </remarks>
    public sealed class WeightSequence
    {
        private readonly Func<int, int, int> weightAt;

        private WeightSequence(Func<int, int, int> weightAt) => this.weightAt = weightAt;

        /// <summary>Pesos crescentes da esquerda para a direita: <paramref name="first"/>, <paramref name="first"/> + 1, e assim por diante.</summary>
        /// <param name="first">Peso do dígito mais à esquerda, maior ou igual a 1.</param>
        /// <returns>A sequência.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="first"/> é menor que 1.</exception>
        public static WeightSequence Ascending(int first)
        {
            EnsurePositive(first, nameof(first));
            return new WeightSequence((index, _) => first + index);
        }

        /// <summary>Pesos decrescentes da esquerda para a direita, terminando em <paramref name="last"/> no dígito mais à direita.</summary>
        /// <param name="last">Peso do dígito mais à direita, maior ou igual a 1. Para o CPF, use 2.</param>
        /// <returns>A sequência.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="last"/> é menor que 1.</exception>
        public static WeightSequence Descending(int last)
        {
            EnsurePositive(last, nameof(last));
            return new WeightSequence((index, length) => last + length - 1 - index);
        }

        /// <summary>Pesos de <paramref name="min"/> a <paramref name="max"/> aplicados da direita para a esquerda, recomeçando ao chegar em <paramref name="max"/>.</summary>
        /// <param name="min">Peso do dígito mais à direita, maior ou igual a 1.</param>
        /// <param name="max">Maior peso, maior ou igual a <paramref name="min"/>.</param>
        /// <returns>A sequência.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="min"/> é menor que 1 ou <paramref name="max"/> é menor que <paramref name="min"/>.</exception>
        public static WeightSequence Cyclic(int min, int max)
        {
            EnsurePositive(min, nameof(min));
            if (max < min)
            {
                throw new ArgumentOutOfRangeException(nameof(max), max, CoreMessages.WeightRangeInvalid);
            }

            return FromRight(Enumerable.Range(min, max - min + 1).Reverse().ToArray());
        }

        /// <summary>Pesos explícitos, alinhados à direita: o último peso vale para o último dígito. Se houver mais dígitos que pesos, a sequência se repete para a esquerda.</summary>
        /// <param name="weights">Pesos, da esquerda para a direita.</param>
        /// <returns>A sequência.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="weights"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="weights"/> é vazio.</exception>
        public static WeightSequence Explicit(params int[] weights)
        {
            if (weights is null)
            {
                throw new ArgumentNullException(nameof(weights));
            }

            if (weights.Length == 0)
            {
                throw new ArgumentException(CoreMessages.WeightsEmpty, nameof(weights));
            }

            return FromRight((int[])weights.Clone());
        }

        internal int WeightAt(int index, int length) => weightAt(index, length);

        private static WeightSequence FromRight(int[] weights) =>
            new WeightSequence((index, length) => weights[weights.Length - 1 - ((length - 1 - index) % weights.Length)]);

        private static void EnsurePositive(int weight, string parameterName)
        {
            if (weight < 1)
            {
                throw new ArgumentOutOfRangeException(parameterName, weight, CoreMessages.WeightMustBePositive);
            }
        }
    }
}
