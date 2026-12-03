namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>
    /// Inscrição Estadual do Tocantins (TO): 9 dígitos (leiaute atual) ou 11 dígitos (leiaute anterior, com o tipo de empresa 01, 02, 03 ou 99
    /// nas posições 3 e 4, que não entram no cálculo), e um dígito verificador pelo módulo 11 (pesos de 2 a 9).
    /// </summary>
    /// <remarks>Portaria SEFAZ-TO 676/2002 e roteiro de crítica da IE do SINTEGRA.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationTo().Validate("29.01.022783-6");
    /// </code>
    /// </example>
    public sealed class StateRegistrationTo : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 9, 11 };

        private static readonly string[] CompanyTypes = { "01", "02", "03", "99" };

        /// <summary>Cria a estratégia da UF TO.</summary>
        public StateRegistrationTo()
            : base("TO", Lengths)
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value) => Matches(Short(value), 8, TwoToNine, Usual);

        /// <inheritdoc/>
        protected override string MaskFor(string value) => value.Length == 9 ? "00000000-0" : "00.00.000000-0";

        private protected override bool HasValidPrefix(string value) => value.Length == 9 || System.Array.IndexOf(CompanyTypes, value.Substring(2, 2)) >= 0;

        private static string Short(string value) => value.Length == 9 ? value : value.Substring(0, 2) + value.Substring(4);
    }
}
