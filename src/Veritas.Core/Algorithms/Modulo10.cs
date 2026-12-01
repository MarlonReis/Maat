using System;

namespace VeritasLib.Algorithms
{
    /// <summary>Dígito verificador pelo módulo 10, nas variantes FEBRABAN (pesos 2 e 1) e GS1 (pesos 3 e 1).</summary>
    /// <remarks>
    /// A variante de pesos 2 e 1, com soma dos algarismos dos produtos, é a das linhas digitáveis de boletos (FEBRABAN)
    /// e equivale ao algoritmo de Luhn (ISO/IEC 7812-1). A variante de pesos 3 e 1 é a dos códigos GTIN-8, GTIN-12, GTIN-13
    /// e GTIN-14 (GS1 General Specifications, seção 7.9).
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;char&gt; dv = Modulo10.ComputeGtinDigit("789835741001"); // '5'
    /// </code>
    /// </example>
    public static class Modulo10
    {
        private const int Modulus = 10;

        private static readonly WeightSequence TwoOne = WeightSequence.Explicit(1, 2);
        private static readonly WeightSequence ThreeOne = WeightSequence.Explicit(1, 3);

        /// <summary>Calcula o dígito com pesos 2 e 1 a partir da direita, somando os algarismos de cada produto (FEBRABAN/Luhn).</summary>
        /// <param name="digits">Dígitos de 0 a 9, sem o dígito verificador.</param>
        /// <returns>O dígito calculado; ou a falha <see cref="CoreErrorCodes.AlgorithmEmptyInput"/> ou <see cref="CoreErrorCodes.AlgorithmNonDigit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="digits"/> é nulo.</exception>
        public static Result<char> ComputeDigit(string digits) => Compute(digits, TwoOne, reduceProducts: true);

        /// <summary>Calcula o dígito GTIN com pesos 3 e 1 a partir da direita (GS1).</summary>
        /// <param name="digits">Dígitos de 0 a 9, sem o dígito verificador.</param>
        /// <returns>O dígito calculado; ou a falha <see cref="CoreErrorCodes.AlgorithmEmptyInput"/> ou <see cref="CoreErrorCodes.AlgorithmNonDigit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="digits"/> é nulo.</exception>
        public static Result<char> ComputeGtinDigit(string digits) => Compute(digits, ThreeOne, reduceProducts: false);

        private static Result<char> Compute(string digits, WeightSequence weights, bool reduceProducts)
        {
            if (digits is null)
            {
                throw new ArgumentNullException(nameof(digits));
            }

            return DigitString.Validate(digits).Map(_ =>
            {
                var sum = 0;
                for (var index = 0; index < digits.Length; index++)
                {
                    var product = (digits[index] - '0') * weights.WeightAt(index, digits.Length);
                    sum += reduceProducts && product > 9 ? product - 9 : product;
                }

                return (char)('0' + ((Modulus - (sum % Modulus)) % Modulus));
            });
        }
    }
}
