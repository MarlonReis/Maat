using MaatLib.Algorithms;

namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>Inscrição Estadual de Rondônia (RO): 14 dígitos (leiaute de 08/2000) e um dígito verificador pelo módulo 11 (pesos de 2 a 9), em que 11 menos o resto acima de 9 perde 10.</summary>
    /// <remarks>Roteiro de crítica da IE do SINTEGRA (Convênio ICMS 57/1995) e da SEFAZ-RO.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationRo().Validate("00000001656554");
    /// </code>
    /// </example>
    public sealed class StateRegistrationRo : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 14 };

        /// <summary>Cria a estratégia da UF RO.</summary>
        public StateRegistrationRo()
            : base("RO", Lengths)
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value) => Matches(value, 13, TwoToNine, ElevenIsOne);

        /// <inheritdoc/>
        protected override string MaskFor(string value) => "0000000000000-0";

        private static Modulo11Policy ElevenIsOne { get; } = Modulo11Policy.Complement(whenTen: '0', whenEleven: '1');
    }
}
