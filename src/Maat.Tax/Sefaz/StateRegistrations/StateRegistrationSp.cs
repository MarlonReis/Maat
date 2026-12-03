using MaatLib.Algorithms;

namespace MaatLib.Tax.Sefaz.StateRegistrations
{
    /// <summary>
    /// Inscrição Estadual de São Paulo (SP): 12 dígitos com dois dígitos verificadores (posições 9 e 12) ou, para o produtor rural,
    /// a letra P seguida de 12 dígitos começando por 0, com um dígito verificador na posição 9.
    /// </summary>
    /// <remarks>
    /// Roteiro de crítica da IE da SEFAZ-SP: o primeiro dígito usa os pesos 1, 3, 4, 5, 6, 7, 8 e 10 e o segundo os pesos de 2 a 10;
    /// em ambos o dígito é o algarismo das unidades do resto da divisão por 11.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; ie = new StateRegistrationSp().Validate("110.042.490.114");
    /// Result&lt;string&gt; rural = new StateRegistrationSp().Validate("P-01100424.3/002");
    /// </code>
    /// </example>
    public sealed class StateRegistrationSp : StateRegistrationValidator
    {
        private static readonly int[] Lengths = { 12 };

        private const char Rural = 'P';

        private static readonly WeightSequence FirstDigit = WeightSequence.Explicit(1, 3, 4, 5, 6, 7, 8, 10);

        private static readonly WeightSequence SecondDigit = WeightSequence.Cyclic(2, 10);

        private static readonly Modulo11Policy Remainder = Modulo11Policy.Remainder();

        /// <summary>Cria a estratégia da UF SP.</summary>
        public StateRegistrationSp()
            : base("SP", Lengths)
        {
        }

        /// <inheritdoc/>
        protected override string ExpectedFormat => "12 dígitos, ou P seguido de 12 dígitos no produtor rural";

        /// <inheritdoc/>
        protected override bool HasValidCheckDigits(string value)
        {
            var digits = Digits(value);
            return Matches(digits, 8, FirstDigit, Remainder) && (IsRural(value) || Matches(digits, 11, SecondDigit, Remainder));
        }

        /// <inheritdoc/>
        protected override string MaskFor(string value) => IsRural(value) ? "A-00000000.0/000" : "000.000.000.000";

        private protected override bool HasValidLength(string value) => base.HasValidLength(Digits(value));

        private protected override bool HasValidPrefix(string value) => !IsRural(value) || value[1] == '0';

        private static bool IsRural(string value) => value.Length > 0 && value[0] == Rural;

        private static string Digits(string value) => IsRural(value) ? value.Substring(1) : value;
    }
}
