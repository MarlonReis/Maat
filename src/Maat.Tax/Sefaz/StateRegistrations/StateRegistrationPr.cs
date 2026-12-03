using MaatLib.Algorithms;

namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>Inscrição Estadual de Paraná (PR): 10 dígitos e dois dígitos verificadores pelo módulo 11 (pesos de 2 a 7).</summary>
    /// <remarks>Roteiro de crítica da IE do SINTEGRA (Convênio ICMS 57/1995) e da SEFAZ-PR.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationPr().Validate("4100161414");
    /// </code>
    /// </example>
    public sealed class StateRegistrationPr : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 10 };

        /// <summary>Cria a estratégia da UF PR.</summary>
        public StateRegistrationPr()
            : base("PR", Lengths)
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value) => Matches(value, 8, TwoToSeven, Usual) && Matches(value, 9, TwoToSeven, Usual);

        /// <inheritdoc/>
        protected override string MaskFor(string value) => "00000000-00";

        private static WeightSequence TwoToSeven { get; } = WeightSequence.Cyclic(2, 7);
    }
}
