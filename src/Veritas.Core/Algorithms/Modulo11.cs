using System;

namespace VeritasLib.Algorithms
{
    /// <summary>Dígito verificador pelo módulo 11, com pesos e política de resto configuráveis.</summary>
    /// <remarks>
    /// Base de CPF (Receita Federal, IN RFB 2.172/2024), CNPJ (IN RFB 2.119/2022), chave de acesso dos documentos fiscais
    /// eletrônicos (MOC NF-e 7.0) e código de barras de boletos (FEBRABAN).
    /// </remarks>
    /// <example>
    /// <code>
    /// // Primeiro dígito do CPF 529.982.247-25
    /// Result&lt;char&gt; dv = Modulo11.ComputeDigit("529982247", WeightSequence.Descending(2), Modulo11Policy.Complement());
    /// // dv.Value == '2'
    /// </code>
    /// </example>
    public static class Modulo11
    {
        /// <summary>Calcula o dígito verificador.</summary>
        /// <param name="digits">Dígitos de 0 a 9, sem máscara.</param>
        /// <param name="weights">Pesos aplicados aos dígitos.</param>
        /// <param name="policy">Política de conversão do resto.</param>
        /// <returns>
        /// O dígito calculado; ou a falha <see cref="CoreErrorCodes.AlgorithmEmptyInput"/> quando <paramref name="digits"/> é vazio,
        /// ou <see cref="CoreErrorCodes.AlgorithmNonDigit"/> quando contém caractere que não é dígito.
        /// </returns>
        /// <exception cref="ArgumentNullException">Algum argumento é nulo.</exception>
        public static Result<char> ComputeDigit(string digits, WeightSequence weights, Modulo11Policy policy)
        {
            if (digits is null)
            {
                throw new ArgumentNullException(nameof(digits));
            }

            if (weights is null)
            {
                throw new ArgumentNullException(nameof(weights));
            }

            if (policy is null)
            {
                throw new ArgumentNullException(nameof(policy));
            }

            return DigitString.Validate(digits).Map(_ => policy.DigitFor(DigitString.WeightedSum(digits, weights)));
        }
    }
}
