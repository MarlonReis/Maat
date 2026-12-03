namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>Inscrição Estadual de Amazonas (AM): 9 dígitos e um dígito verificador pelo módulo 11 (pesos de 2 a 9).</summary>
    /// <remarks>Roteiro de crítica da IE do SINTEGRA (Convênio ICMS 57/1995) e da SEFAZ-AM.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationAm().Validate("042933684");
    /// </code>
    /// </example>
    public sealed class StateRegistrationAm : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 9 };

        /// <summary>Cria a estratégia da UF AM.</summary>
        public StateRegistrationAm()
            : base("AM", Lengths)
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value) => Matches(value, 8, TwoToNine, Usual);

        /// <inheritdoc/>
        protected override string MaskFor(string value) => "00.000.000-0";
    }
}
