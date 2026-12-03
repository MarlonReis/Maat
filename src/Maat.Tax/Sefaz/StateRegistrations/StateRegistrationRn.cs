using MaatLib.Algorithms;

namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>
    /// Inscrição Estadual do Rio Grande do Norte (RN): 9 ou 10 dígitos começando por 20 e um dígito verificador pelo módulo 11,
    /// com pesos crescentes a partir de 2 pela direita.
    /// </summary>
    /// <remarks>Roteiro de crítica da IE da SET-RN: dígito = (soma × 10) mod 11, e 10 vira 0.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationRn().Validate("20.040.040-1");
    /// </code>
    /// </example>
    public sealed class StateRegistrationRn : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 9, 10 };

        private static readonly WeightSequence FromTwo = WeightSequence.Descending(2);

        /// <summary>Cria a estratégia da UF RN.</summary>
        public StateRegistrationRn()
            : base("RN", Lengths, "20")
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value) => Matches(value, value.Length - 1, FromTwo, Usual);

        /// <inheritdoc/>
        protected override string MaskFor(string value) => value.Length == 9 ? "00.000.000-0" : "00.0.000.000-0";
    }
}
