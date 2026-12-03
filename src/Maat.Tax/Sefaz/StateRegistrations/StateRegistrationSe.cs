namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>Inscrição Estadual de Sergipe (SE): 9 dígitos e um dígito verificador pelo módulo 11 (pesos de 2 a 9).</summary>
    /// <remarks>Roteiro de crítica da IE do SINTEGRA (Convênio ICMS 57/1995) e da SEFAZ-SE.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationSe().Validate("271126973");
    /// </code>
    /// </example>
    public sealed class StateRegistrationSe : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 9 };

        /// <summary>Cria a estratégia da UF SE.</summary>
        public StateRegistrationSe()
            : base("SE", Lengths)
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value) => Matches(value, 8, TwoToNine, Usual);

        /// <inheritdoc/>
        protected override string MaskFor(string value) => "00000000-0";
    }
}
