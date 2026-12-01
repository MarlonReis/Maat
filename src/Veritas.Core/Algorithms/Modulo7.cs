using System;

namespace VeritasLib.Algorithms
{
    /// <summary>Dígito verificador pelo módulo 7, com pesos configuráveis.</summary>
    /// <remarks>Usado em numerações bancárias e cadastrais que adotam base 7.</remarks>
    public static class Modulo7
    {
        private const int Modulus = 7;

        /// <summary>Calcula o dígito verificador.</summary>
        /// <param name="digits">Dígitos de 0 a 9, sem máscara.</param>
        /// <param name="weights">Pesos aplicados aos dígitos.</param>
        /// <param name="mode">Usa o resto, ou o complemento (7 menos o resto, com 7 virando 0).</param>
        /// <returns>
        /// O dígito calculado; ou a falha <see cref="CoreErrorCodes.AlgorithmEmptyInput"/> ou <see cref="CoreErrorCodes.AlgorithmNonDigit"/>.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="digits"/> ou <paramref name="weights"/> é nulo.</exception>
        public static Result<char> ComputeDigit(string digits, WeightSequence weights, CheckDigitMode mode)
        {
            if (digits is null)
            {
                throw new ArgumentNullException(nameof(digits));
            }

            if (weights is null)
            {
                throw new ArgumentNullException(nameof(weights));
            }

            return DigitString.Validate(digits).Map(_ =>
            {
                var remainder = DigitString.WeightedSum(digits, weights) % Modulus;
                var digit = mode == CheckDigitMode.Complement ? (Modulus - remainder) % Modulus : remainder;
                return (char)('0' + digit);
            });
        }
    }
}
