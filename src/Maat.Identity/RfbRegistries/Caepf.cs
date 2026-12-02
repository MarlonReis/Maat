using System.Globalization;
using MaatLib.Identity.Internal;
using MaatLib.Identity.ReceitaFederal;
using MaatLib.Text;

namespace MaatLib.Identity.RfbRegistries
{
    /// <summary>CAEPF (Cadastro de Atividade Econômica da Pessoa Física): 9 dígitos da base do CPF, 3 do estabelecimento e 2 verificadores.</summary>
    /// <remarks>
    /// IN RFB 1.828/2018. Os DV são calculados como os do CNPJ sobre as 12 primeiras posições; ao número de dois dígitos obtido somam-se 12
    /// e, se passar de 99, subtrai-se 100. Usado no eSocial e na EFD-Reinf (tpInsc = 3).
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;string&gt; dv = Caepf.ComputeCheckDigits("529982247001");
    /// Maat.For(employer).Field(x =&gt; x.Caepf).Caepf().Validate();
    /// </code>
    /// </example>
    public sealed class Caepf : Identifier<Caepf>
    {
        private const string Name = "CAEPF";

        private Caepf(string value)
            : base(value)
        {
        }

        /// <summary>Os 9 dígitos da base do CPF do titular.</summary>
        public string CpfBase => Value.Substring(0, 9);

        /// <summary>Os 3 dígitos do estabelecimento.</summary>
        public string Establishment => Value.Substring(9, 3);

        /// <summary>Valida e cria o CAEPF.</summary>
        /// <param name="text">CAEPF com ou sem máscara.</param>
        /// <returns>O CAEPF; ou a falha <see cref="CaepfErrorCodes.Format"/>, <see cref="CaepfErrorCodes.RepeatedDigits"/> ou <see cref="CaepfErrorCodes.CheckDigit"/>.</returns>
        public static Result<Caepf> Create(string? text)
        {
            var value = Chars.Clean(text);
            if (!Chars.AreDigits(value, 14))
            {
                return Fail.Format<Caepf>(CaepfErrorCodes.Format, Name, text!, "14 dígitos");
            }

            if (Normalizer.IsRepeatedSequence(value))
            {
                return Fail.Repeated<Caepf>(CaepfErrorCodes.RepeatedDigits, Name, text!);
            }

            return Compute(value.Substring(0, 12)) == value.Substring(12)
                ? Result.Success(new Caepf(value))
                : Fail.CheckDigit<Caepf>(CaepfErrorCodes.CheckDigit, Name, text!);
        }

        /// <summary>Indica se o texto é um CAEPF válido.</summary>
        /// <param name="text">CAEPF com ou sem máscara.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Calcula os dois dígitos verificadores de uma base de 12 dígitos.</summary>
        /// <param name="base12">Base do CPF (9) e estabelecimento (3).</param>
        /// <returns>Os dois dígitos; ou a falha <see cref="CaepfErrorCodes.Format"/> quando a base não tem 12 dígitos.</returns>
        public static Result<string> ComputeCheckDigits(string? base12)
        {
            var value = Chars.Clean(base12);
            return Chars.AreDigits(value, 12)
                ? Result.Success(Compute(value))
                : Fail.Format<string>(CaepfErrorCodes.Format, "base do " + Name, base12!, "12 dígitos");
        }

        /// <summary>CAEPF com máscara.</summary>
        /// <returns>Texto no formato <c>000.000.000/000-00</c>.</returns>
        public override string Format() => Masker.Apply(Value, "000.000.000/000-00").Value;

        /// <summary>CAEPF com os dígitos que completam o CPF ocultos.</summary>
        /// <returns>Texto como <c>***.982.247/001-**</c>.</returns>
        public override string Mask() => "***." + Value.Substring(3, 3) + "." + Value.Substring(6, 3) + "/" + Establishment + "-**";

        private static string Compute(string base12)
        {
            var cnpj = int.Parse(Cnpj.ComputeCheckDigits(base12).Value, CultureInfo.InvariantCulture);
            return ((cnpj + 12) % 100).ToString("00", CultureInfo.InvariantCulture);
        }
    }
}
