using MaatLib.Algorithms;

namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>
    /// Inscrição Estadual de Goiás (GO): 9 dígitos começando por 10, 11, 15 ou 20 e um dígito verificador pelo módulo 11 (pesos de 2 a 9);
    /// quando o resto é 1, o dígito é 1 nas inscrições de 10103105 a 10119997 e 0 nas demais.
    /// </summary>
    /// <remarks>Roteiro de crítica da IE do SINTEGRA e da SEFAZ-GO (prefixo 20 para os cadastros novos desde 2023).</remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationGo().Validate("10.987.654-7");
    /// </code>
    /// </example>
    public sealed class StateRegistrationGo : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 9 };

        private static readonly Modulo11Policy RemainderOneIsOne = Modulo11Policy.Complement(whenTen: '1');

        /// <summary>Cria a estratégia da UF GO.</summary>
        public StateRegistrationGo()
            : base("GO", Lengths, "10", "11", "15", "20")
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value)
        {
            var number = Number(value, 0, 8);
            return Matches(value, 8, TwoToNine, number >= 10103105 && number <= 10119997 ? RemainderOneIsOne : Usual);
        }

        /// <inheritdoc/>
        protected override string MaskFor(string value) => "00.000.000-0";
    }
}
