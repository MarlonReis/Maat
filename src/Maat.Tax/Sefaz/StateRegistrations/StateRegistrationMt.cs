namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>Inscrição Estadual de Mato Grosso (MT): 11 dígitos e um dígito verificador pelo módulo 11 (pesos de 2 a 9).</summary>
    /// <remarks>Roteiro de crítica da IE do SINTEGRA (Convênio ICMS 57/1995) e da SEFAZ-MT.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationMt().Validate("00133337413");
    /// </code>
    /// </example>
    public sealed class StateRegistrationMt : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 11 };

        /// <summary>Cria a estratégia da UF MT.</summary>
        public StateRegistrationMt()
            : base("MT", Lengths)
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value) => Matches(value, 10, TwoToNine, Usual);

        /// <inheritdoc/>
        protected override string MaskFor(string value) => "0000000000-0";
    }
}
