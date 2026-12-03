using MaatLib.Algorithms;

namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>
    /// Inscrição Estadual da Bahia (BA): 8 ou 9 dígitos com dois dígitos verificadores, calculados do último para o penúltimo,
    /// pelo módulo 10 ou pelo módulo 11 conforme o primeiro dígito (8 posições) ou o segundo (9 posições).
    /// </summary>
    /// <remarks>
    /// Roteiro de crítica da IE da SEFAZ-BA: dígito de teste 0, 1, 2, 3, 4, 5 ou 8 usa o módulo 10; 6, 7 ou 9 usa o módulo 11.
    /// O segundo dígito é calculado sobre a raiz; o primeiro, sobre a raiz seguida do segundo, com pesos crescentes a partir de 2 pela direita.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationBa().Validate("123456-63");
    /// </code>
    /// </example>
    public sealed class StateRegistrationBa : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 8, 9 };

        private const string ModuloTenDigits = "0123458";

        private static readonly WeightSequence FromTwo = WeightSequence.Descending(2);

        /// <summary>Cria a estratégia da UF BA.</summary>
        public StateRegistrationBa()
            : base("BA", Lengths)
        {
        }

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value)
        {
            var root = value.Substring(0, value.Length - 2);
            var test = value[value.Length - 8];
            var moduloTen = Internal.Chars.Contains(ModuloTenDigits, test);
            var second = Digit(root, moduloTen);
            var first = Digit(root + second, moduloTen);
            return value.EndsWith(string.Concat(first, second), System.StringComparison.Ordinal);
        }

        /// <inheritdoc/>
        protected override string MaskFor(string value) => value.Length == 8 ? "000000-00" : "0000000-00";

        private static char Digit(string digits, bool moduloTen)
        {
            if (!moduloTen)
            {
                return Modulo11.ComputeDigit(digits, FromTwo, Usual).Value;
            }

            var sum = 0;
            for (var index = 0; index < digits.Length; index++)
            {
                sum += (digits[index] - '0') * (digits.Length + 1 - index);
            }

            return (char)('0' + ((10 - (sum % 10)) % 10));
        }
    }
}
