using MaatLib.Algorithms;

namespace MaatLib.Finance.Bacen
{
    /// <summary>DV do Banco do Brasil (001): agência com 4 dígitos e conta com 8, ambos em módulo 11 com resto 10 representado por <c>X</c>.</summary>
    /// <remarks>Manual de cobrança do Banco do Brasil: agência com pesos 5, 4, 3, 2 e conta com pesos 9 a 2; o DV é 11 menos o resto, com 10 = X e 11 = 0.</remarks>
    /// <example>
    /// <code>
    /// char? agencyDigit = new BancoDoBrasilCheckDigit().ComputeAgencyDigit("0001"); // '9'
    /// </code>
    /// </example>
    public sealed class BancoDoBrasilCheckDigit : IAccountCheckDigitCalculator
    {
        private static readonly Modulo11Policy Policy = Modulo11Policy.Complement('X', '0');

        /// <inheritdoc/>
        public string BankCode => "001";

        /// <inheritdoc/>
        public int AgencyLength => 4;

        /// <inheritdoc/>
        public int AccountLength => 8;

        /// <inheritdoc/>
        public char? ComputeAgencyDigit(string agency) => Modulo11.ComputeDigit(agency, WeightSequence.Explicit(5, 4, 3, 2), Policy).Value;

        /// <inheritdoc/>
        public char ComputeAccountDigit(string agency, string account) => Modulo11.ComputeDigit(account, WeightSequence.Explicit(9, 8, 7, 6, 5, 4, 3, 2), Policy).Value;
    }

    /// <summary>DV do Bradesco (237): agência com 4 dígitos e conta com 7, ambos em módulo 11 com resto 10 representado por <c>P</c>.</summary>
    /// <remarks>Manual de cobrança do Bradesco: agência com pesos 5, 4, 3, 2 e conta com pesos 2, 7, 6, 5, 4, 3, 2; o DV é 11 menos o resto, com 10 = P e 11 = 0.</remarks>
    /// <example>
    /// <code>
    /// char digit = new BradescoCheckDigit().ComputeAccountDigit("1234", "0012345");
    /// </code>
    /// </example>
    public sealed class BradescoCheckDigit : IAccountCheckDigitCalculator
    {
        private static readonly Modulo11Policy Policy = Modulo11Policy.Complement('P', '0');

        /// <inheritdoc/>
        public string BankCode => "237";

        /// <inheritdoc/>
        public int AgencyLength => 4;

        /// <inheritdoc/>
        public int AccountLength => 7;

        /// <inheritdoc/>
        public char? ComputeAgencyDigit(string agency) => Modulo11.ComputeDigit(agency, WeightSequence.Explicit(5, 4, 3, 2), Policy).Value;

        /// <inheritdoc/>
        public char ComputeAccountDigit(string agency, string account) => Modulo11.ComputeDigit(account, WeightSequence.Explicit(2, 7, 6, 5, 4, 3, 2), Policy).Value;
    }

    /// <summary>DV do Itaú (341): agência de 4 dígitos sem DV e conta de 5 dígitos com DV em módulo 10 sobre agência e conta.</summary>
    /// <remarks>Manual de cobrança do Itaú: os 9 dígitos de agência e conta recebem os pesos 2, 1, 2, 1... da esquerda para a direita, somando os algarismos dos produtos.</remarks>
    /// <example>
    /// <code>
    /// char digit = new ItauCheckDigit().ComputeAccountDigit("0057", "12345");
    /// </code>
    /// </example>
    public sealed class ItauCheckDigit : IAccountCheckDigitCalculator
    {
        /// <inheritdoc/>
        public string BankCode => "341";

        /// <inheritdoc/>
        public int AgencyLength => 4;

        /// <inheritdoc/>
        public int AccountLength => 5;

        /// <inheritdoc/>
        public char? ComputeAgencyDigit(string agency) => null;

        /// <inheritdoc/>
        public char ComputeAccountDigit(string agency, string account) => Modulo10.ComputeDigit(agency + account).Value;
    }
}
