using MaatLib.Identity.Internal;
using MaatLib.Text;

namespace MaatLib.Identity.RfbRegistries
{
    /// <summary>CNO (Cadastro Nacional de Obras, que substituiu a matrícula CEI): 12 dígitos, o último verificador.</summary>
    /// <remarks>
    /// IN RFB 1.845/2018 (CNO), que manteve a numeração e o dígito verificador da matrícula CEI: pesos 7, 4, 1, 8, 5, 2, 1, 6, 3, 7 e 4
    /// sobre os 11 primeiros dígitos; somam-se a unidade e a dezena do total, e o DV é 10 menos a unidade dessa soma (10 vira 0).
    /// </remarks>
    /// <example>
    /// <code>
    /// Maat.For(work).Field(x =&gt; x.Cno).Required().Cno().Validate();
    /// </code>
    /// </example>
    public sealed class Cno : Identifier<Cno>
    {
        private const string Name = "CNO";

        private static readonly int[] Weights = { 7, 4, 1, 8, 5, 2, 1, 6, 3, 7, 4 };

        private Cno(string value)
            : base(value)
        {
        }

        /// <summary>Valida e cria o CNO.</summary>
        /// <param name="text">CNO ou matrícula CEI com ou sem máscara.</param>
        /// <returns>O CNO; ou a falha <see cref="CnoErrorCodes.Format"/>, <see cref="CnoErrorCodes.RepeatedDigits"/> ou <see cref="CnoErrorCodes.CheckDigit"/>.</returns>
        public static Result<Cno> Create(string? text)
        {
            var value = Chars.Clean(text);
            if (!Chars.AreDigits(value, 12))
            {
                return Fail.Format<Cno>(CnoErrorCodes.Format, Name, text!, "12 dígitos");
            }

            if (Normalizer.IsRepeatedSequence(value))
            {
                return Fail.Repeated<Cno>(CnoErrorCodes.RepeatedDigits, Name, text!);
            }

            return Compute(value) == value[11]
                ? Result.Success(new Cno(value))
                : Fail.CheckDigit<Cno>(CnoErrorCodes.CheckDigit, Name, text!);
        }

        /// <summary>Indica se o texto é um CNO válido.</summary>
        /// <param name="text">CNO com ou sem máscara.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Calcula o dígito verificador de uma base de 11 dígitos.</summary>
        /// <param name="base11">Os 11 primeiros dígitos.</param>
        /// <returns>O dígito; ou a falha <see cref="CnoErrorCodes.Format"/> quando a base não tem 11 dígitos.</returns>
        public static Result<char> ComputeCheckDigit(string? base11)
        {
            var value = Chars.Clean(base11);
            return Chars.AreDigits(value, 11)
                ? Result.Success(Compute(value))
                : Fail.Format<char>(CnoErrorCodes.Format, "base do " + Name, base11!, "11 dígitos");
        }

        /// <summary>CNO com máscara.</summary>
        /// <returns>Texto no formato <c>00.000.00000/00</c>.</returns>
        public override string Format() => Masker.Apply(Value, "00.000.00000/00").Value;

        /// <summary>CNO com a parte sequencial oculta.</summary>
        /// <returns>Texto como <c>12.***.*****/34</c>.</returns>
        public override string Mask() => Value.Substring(0, 2) + ".***.*****/" + Value.Substring(10);

        private static char Compute(string digits)
        {
            var sum = 0;
            for (var index = 0; index < Weights.Length; index++)
            {
                sum += Chars.Digit(digits, index) * Weights[index];
            }

            var total = (sum % 10) + (sum / 10 % 10);
            return (char)('0' + ((10 - (total % 10)) % 10));
        }
    }
}
