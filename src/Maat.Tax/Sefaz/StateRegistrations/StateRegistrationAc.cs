namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>Inscrição Estadual de Acre (AC): 13 dígitos começando por 01 e dois dígitos verificadores pelo módulo 11 (pesos de 2 a 9).</summary>
    /// <remarks>Roteiro de crítica da IE do SINTEGRA (Convênio ICMS 57/1995) e da SEFAZ-AC.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationAc().Validate("0102190200165");
    /// </code>
    /// </example>
    public sealed class StateRegistrationAc : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 13 };

        /// <summary>Cria a estratégia da UF AC.</summary>
        public StateRegistrationAc()
            : base("AC", Lengths, "01")
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value) => Matches(value, 11, TwoToNine, Usual) && Matches(value, 12, TwoToNine, Usual);

        /// <inheritdoc/>
        protected override string MaskFor(string value) => "00.000.000/000-00";
    }
}
