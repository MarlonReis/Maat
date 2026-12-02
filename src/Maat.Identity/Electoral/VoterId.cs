using MaatLib.Identity.Internal;
using MaatLib.Text;

namespace MaatLib.Identity.Electoral
{
    /// <summary>Título de eleitor: 8 dígitos sequenciais, 2 do código da UF e 2 verificadores módulo 11.</summary>
    /// <remarks>
    /// Resolução TSE 21.538/2003, art. 8º. Primeiro DV: pesos 2 a 9 sobre os 8 dígitos sequenciais; segundo DV: pesos 7, 8 e 9 sobre os
    /// dois dígitos da UF e o primeiro DV. Resto 10 vira 0; em SP (01) e MG (02), resto 0 vira 1. Códigos de UF de 01 (SP) a 27 (TO)
    /// e 28 (ZZ, eleitor no exterior).
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;VoterId&gt; voter = VoterId.Create("1023 8501 0574"); // UF 05 (BA)
    /// Maat.For(person).Field(x =&gt; x.VoterId).VoterId().Validate();
    /// </code>
    /// </example>
    public sealed class VoterId : Identifier<VoterId>
    {
        private const string Name = "título de eleitor";

        private static readonly string[] States =
        {
            "SP", "MG", "RJ", "RS", "BA", "PR", "CE", "PE", "SC", "GO", "MA", "PB", "PA", "ES", "PI", "RN", "AL", "MT", "MS", "DF",
            "SE", "AM", "RO", "AC", "AP", "RR", "TO", "ZZ",
        };

        private VoterId(string value)
            : base(value)
        {
        }

        /// <summary>Os 8 dígitos sequenciais.</summary>
        public string Sequence => Value.Substring(0, 8);

        /// <summary>Código da UF no título, de <c>01</c> a <c>28</c>.</summary>
        public string StateCode => Value.Substring(8, 2);

        /// <summary>Sigla da UF de emissão, ou <c>ZZ</c> para o exterior.</summary>
        public string State => States[int.Parse(StateCode, System.Globalization.CultureInfo.InvariantCulture) - 1];

        /// <summary>Valida e cria o título.</summary>
        /// <param name="text">Título com ou sem espaços e pontuação.</param>
        /// <returns>
        /// O título; ou a falha <see cref="VoterIdErrorCodes.Format"/> (não tem 12 dígitos), <see cref="VoterIdErrorCodes.State"/>
        /// (código de UF fora de 01 a 28) ou <see cref="VoterIdErrorCodes.CheckDigit"/>.
        /// </returns>
        public static Result<VoterId> Create(string? text)
        {
            var value = Chars.Clean(text);
            if (!Chars.AreDigits(value, 12))
            {
                return Fail.Format<VoterId>(VoterIdErrorCodes.Format, Name, text!, "12 dígitos");
            }

            return ComputeCheckDigits(value.Substring(0, 8), value.Substring(8, 2)).Bind(digits => digits == value.Substring(10)
                ? Result.Success(new VoterId(value))
                : Fail.CheckDigit<VoterId>(VoterIdErrorCodes.CheckDigit, Name, text!));
        }

        /// <summary>Indica se o texto é um título de eleitor válido.</summary>
        /// <param name="text">Título com ou sem pontuação.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Calcula os dois dígitos verificadores.</summary>
        /// <param name="sequence">Os 8 dígitos sequenciais.</param>
        /// <param name="stateCode">Código da UF com 2 dígitos, de 01 a 28.</param>
        /// <returns>Os dois dígitos; ou a falha <see cref="VoterIdErrorCodes.Format"/> ou <see cref="VoterIdErrorCodes.State"/>.</returns>
        public static Result<string> ComputeCheckDigits(string? sequence, string? stateCode)
        {
            var digits = Chars.Clean(sequence);
            var state = Chars.Clean(stateCode);
            if (!Chars.AreDigits(digits, 8) || !Chars.AreDigits(state, 2))
            {
                return Fail.Format<string>(VoterIdErrorCodes.Format, "base do " + Name, sequence + state, "8 dígitos e 2 de UF");
            }

            var code = (Chars.Digit(state, 0) * 10) + Chars.Digit(state, 1);
            if (code < 1 || code > States.Length)
            {
                return Fail.With<string>(VoterIdErrorCodes.State, IdentityMessages.VoterIdStateCreate, sequence, state);
            }

            var exception = code <= 2;
            var first = Digit(digits, exception);
            var second = Digit(state, first, exception);
            return Result.Success(new string(new[] { (char)('0' + first), (char)('0' + second) }));
        }

        /// <summary>Título agrupado de 4 em 4 dígitos.</summary>
        /// <returns>Texto como <c>1023 8501 0574</c>.</returns>
        public override string Format() => Masker.Apply(Value, "0000 0000 0000").Value;

        /// <summary>Título com os dígitos sequenciais ocultos.</summary>
        /// <returns>Texto como <c>**** **** 0574</c>.</returns>
        public override string Mask() => "**** **** " + Value.Substring(8);

        private static int Digit(string sequence, bool exception)
        {
            var sum = 0;
            for (var index = 0; index < 8; index++)
            {
                sum += Chars.Digit(sequence, index) * (index + 2);
            }

            return Adjust(sum % 11, exception);
        }

        private static int Digit(string state, int first, bool exception) =>
            Adjust(((Chars.Digit(state, 0) * 7) + (Chars.Digit(state, 1) * 8) + (first * 9)) % 11, exception);

        private static int Adjust(int remainder, bool exception)
        {
            if (remainder == 10)
            {
                return 0;
            }

            return remainder == 0 && exception ? 1 : remainder;
        }
    }
}
