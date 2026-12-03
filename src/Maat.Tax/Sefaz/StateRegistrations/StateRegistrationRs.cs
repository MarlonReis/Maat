namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>Inscrição Estadual de Rio Grande do Sul (RS): 10 dígitos (os três primeiros são o município) e um dígito verificador pelo módulo 11 (pesos de 2 a 9).</summary>
    /// <remarks>Roteiro de crítica da IE do SINTEGRA (Convênio ICMS 57/1995) e da SEFAZ-RS.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationRs().Validate("0240130111");
    /// </code>
    /// </example>
    public sealed class StateRegistrationRs : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 10 };

        /// <summary>Cria a estratégia da UF RS.</summary>
        public StateRegistrationRs()
            : base("RS", Lengths)
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value) => Matches(value, 9, TwoToNine, Usual);

        /// <inheritdoc/>
        protected override string MaskFor(string value) => "000/0000000";
    }
}
