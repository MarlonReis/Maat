using MaatLib.Algorithms;

namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>Inscrição Estadual de Rio de Janeiro (RJ): 8 dígitos e um dígito verificador pelo módulo 11 (pesos de 2 a 7).</summary>
    /// <remarks>Roteiro de crítica da IE do SINTEGRA (Convênio ICMS 57/1995) e da SEFAZ-RJ.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationRj().Validate("78890169");
    /// </code>
    /// </example>
    public sealed class StateRegistrationRj : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 8 };

        /// <summary>Cria a estratégia da UF RJ.</summary>
        public StateRegistrationRj()
            : base("RJ", Lengths)
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value) => Matches(value, 7, TwoToSeven, Usual);

        /// <inheritdoc/>
        protected override string MaskFor(string value) => "00.000.00-0";

        private static WeightSequence TwoToSeven { get; } = WeightSequence.Cyclic(2, 7);
    }
}
