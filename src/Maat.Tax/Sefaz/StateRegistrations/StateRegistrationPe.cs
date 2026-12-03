using MaatLib.Algorithms;

namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>
    /// Inscrição Estadual de Pernambuco (PE): 9 dígitos do e-Fisco, com dois dígitos verificadores pelo módulo 11 (pesos de 2 a 9),
    /// ou 14 dígitos do antigo CACEPE, com um dígito verificador (pesos de 1 a 9) em que 11 menos o resto acima de 9 perde 10.
    /// </summary>
    /// <remarks>Roteiro de crítica da IE da SEFAZ-PE (e-Fisco) e do SINTEGRA (CACEPE).</remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationPe().Validate("0321418-40");
    /// </code>
    /// </example>
    public sealed class StateRegistrationPe : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 9, 14 };

        private static readonly WeightSequence Cacepe = WeightSequence.Explicit(5, 4, 3, 2, 1, 9, 8, 7, 6, 5, 4, 3, 2);

        private static readonly Modulo11Policy ElevenIsOne = Modulo11Policy.Complement(whenTen: '0', whenEleven: '1');

        /// <summary>Cria a estratégia da UF PE.</summary>
        public StateRegistrationPe()
            : base("PE", Lengths)
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value) =>
            value.Length == 9
                ? Matches(value, 7, TwoToNine, Usual) && Matches(value, 8, TwoToNine, Usual)
                : Matches(value, 13, Cacepe, ElevenIsOne);

        /// <inheritdoc/>
        protected override string MaskFor(string value) => value.Length == 9 ? "0000000-00" : "00.0.000.0000000-0";
    }
}
