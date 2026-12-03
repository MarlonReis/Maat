namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>Inscrição Estadual de Distrito Federal (DF): 13 dígitos começando por 07 ou 08 e dois dígitos verificadores pelo módulo 11 (pesos de 2 a 9).</summary>
    /// <remarks>Roteiro de crítica da IE do SINTEGRA (Convênio ICMS 57/1995) e da SEFAZ-DF.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationDf().Validate("0732709900174");
    /// </code>
    /// </example>
    public sealed class StateRegistrationDf : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 13 };

        /// <summary>Cria a estratégia da UF DF.</summary>
        public StateRegistrationDf()
            : base("DF", Lengths, "07", "08")
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value) => Matches(value, 11, TwoToNine, Usual) && Matches(value, 12, TwoToNine, Usual);

        /// <inheritdoc/>
        protected override string MaskFor(string value) => "00.000000.000-00";
    }
}
