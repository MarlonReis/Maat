namespace VeritasLib.Algorithms
{
    /// <summary>Dígito verificador pelo algoritmo de Luhn (ISO/IEC 7812-1), usado em cartões e, após converter letras em números, no ISIN (ISO 6166).</summary>
    /// <example>
    /// <code>
    /// Result&lt;char&gt; dv = Luhn.ComputeDigit("7992739871"); // '3'
    /// </code>
    /// </example>
    public static class Luhn
    {
        /// <summary>Calcula o dígito de Luhn.</summary>
        /// <param name="digits">Dígitos de 0 a 9, sem o dígito verificador.</param>
        /// <returns>O dígito calculado; ou a falha <see cref="CoreErrorCodes.AlgorithmEmptyInput"/> ou <see cref="CoreErrorCodes.AlgorithmNonDigit"/>.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="digits"/> é nulo.</exception>
        public static Result<char> ComputeDigit(string digits) => Modulo10.ComputeDigit(digits);
    }
}
