namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>Inscrição Estadual de Espírito Santo (ES): 9 dígitos e um dígito verificador pelo módulo 11 (pesos de 2 a 9).</summary>
    /// <remarks>Roteiro de crítica da IE do SINTEGRA (Convênio ICMS 57/1995) e da SEFAZ-ES.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationEs().Validate("082376123");
    /// </code>
    /// </example>
    public sealed class StateRegistrationEs : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 9 };

        /// <summary>Cria a estratégia da UF ES.</summary>
        public StateRegistrationEs()
            : base("ES", Lengths)
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value) => Matches(value, 8, TwoToNine, Usual);

        /// <inheritdoc/>
        protected override string MaskFor(string value) => "000.000.00-0";
    }
}
