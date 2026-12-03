namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>
    /// Inscrição Estadual do Amapá (AP): 9 dígitos começando por 03 e um dígito verificador pelo módulo 11 (pesos de 2 a 9),
    /// com as constantes <c>p</c> e <c>d</c> definidas pela faixa da inscrição.
    /// </summary>
    /// <remarks>
    /// Roteiro de crítica da IE do SINTEGRA e da SEFAZ-AP: até 03017000, p = 5 e d = 0; de 03017001 a 03019022, p = 9 e d = 1;
    /// acima, p = 0 e d = 0. A soma ponderada recebe p; resto 1 dá dígito 0 e resto 0 dá dígito d.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationAp().Validate("03.012.345-9");
    /// </code>
    /// </example>
    public sealed class StateRegistrationAp : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 9 };

        /// <summary>Cria a estratégia da UF AP.</summary>
        public StateRegistrationAp()
            : base("AP", Lengths, "03")
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value)
        {
            var number = Number(value, 0, 8);
            var p = number <= 3017000 ? 5 : number <= 3019022 ? 9 : 0;
            var d = p == 9 ? 1 : 0;
            var sum = p;
            for (var index = 0; index < 8; index++)
            {
                sum += (int)char.GetNumericValue(value[index]) * (9 - index);
            }

            var remainder = sum % 11;
            var digit = remainder == 0 ? d : remainder == 1 ? 0 : 11 - remainder;
            return (int)char.GetNumericValue(value[8]) == digit;
        }

        /// <inheritdoc/>
        protected override string MaskFor(string value) => "00.000.000-0";
    }
}
