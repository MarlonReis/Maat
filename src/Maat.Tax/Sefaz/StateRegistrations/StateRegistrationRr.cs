namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>Inscrição Estadual de Roraima (RR): 9 dígitos começando por 24 e um dígito verificador pelo módulo 9 (pesos de 1 a 8 pela esquerda).</summary>
    /// <remarks>Roteiro de crítica da IE da SEFAZ-RR e do SINTEGRA.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationRr().Validate("24006628-1");
    /// </code>
    /// </example>
    public sealed class StateRegistrationRr : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 9 };

        /// <summary>Cria a estratégia da UF RR.</summary>
        public StateRegistrationRr()
            : base("RR", Lengths, "24")
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value)
        {
            var sum = 0;
            var weight = 0;
            foreach (var character in value.Substring(0, 8))
            {
                sum += (int)char.GetNumericValue(character) * ++weight;
            }

            return (int)char.GetNumericValue(value[8]) == sum % 9;
        }

        /// <inheritdoc/>
        protected override string MaskFor(string value) => "00000000-0";
    }
}
