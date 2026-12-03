namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>Inscrição Estadual de Mato Grosso do Sul (MS): 9 dígitos começando por 28 (cadastro antigo e rural) ou 50 (novo cadastro de 2025) e um dígito verificador pelo módulo 11 (pesos de 2 a 9).</summary>
    /// <remarks>Roteiro de crítica da IE do SINTEGRA (Convênio ICMS 57/1995) e da SEFAZ-MS.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationMs().Validate("283370645");
    /// </code>
    /// </example>
    public sealed class StateRegistrationMs : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 9 };

        /// <summary>Cria a estratégia da UF MS.</summary>
        public StateRegistrationMs()
            : base("MS", Lengths, "28", "50")
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value) => Matches(value, 8, TwoToNine, Usual);

        /// <inheritdoc/>
        protected override string MaskFor(string value) => "00.000.000-0";
    }
}
