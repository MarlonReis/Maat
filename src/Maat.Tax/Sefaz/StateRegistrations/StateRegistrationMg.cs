using MaatLib.Algorithms;

namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>
    /// Inscrição Estadual de Minas Gerais (MG): 13 dígitos (município, ordem e controle) e dois dígitos verificadores; o primeiro pelo módulo 10,
    /// com um zero inserido após o código do município, e o segundo pelo módulo 11 (pesos de 2 a 11).
    /// </summary>
    /// <remarks>Roteiro de crítica da IE da SEF-MG. Desde o Decreto 45.030/2009, o produtor rural também tem IE de 13 dígitos.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationMg().Validate("062.307.904/0081");
    /// </code>
    /// </example>
    public sealed class StateRegistrationMg : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 13 };

        private static readonly WeightSequence TwoToEleven = WeightSequence.Cyclic(2, 11);

        /// <summary>Cria a estratégia da UF MG.</summary>
        public StateRegistrationMg()
            : base("MG", Lengths)
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value) =>
            value[11] == Modulo10.ComputeDigit(value.Substring(0, 3) + "0" + value.Substring(3, 8)).Value
            && Matches(value, 12, TwoToEleven, Usual);

        /// <inheritdoc/>
        protected override string MaskFor(string value) => "000.000.000/0000";
    }
}
