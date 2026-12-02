using MaatLib.Algorithms;
using MaatLib.Identity.Internal;
using MaatLib.Text;

namespace MaatLib.Identity.RfbRegistries
{
    /// <summary>CIB (Cadastro Imobiliário Brasileiro) do imóvel rural, antigo NIRF: 8 dígitos, o último verificador módulo 11.</summary>
    /// <remarks>
    /// Cadastro de Imóveis Rurais (CAFIR) da Receita Federal, em que o NIRF passou a se chamar CIB. DV módulo 11 com pesos 8 a 2 sobre os 7 primeiros dígitos;
    /// resto menor que 2 vira 0, senão 11 − resto. O CIB urbano e rural do SINTER, alfanumérico, não é tratado aqui.
    /// </remarks>
    /// <example>
    /// <code>
    /// Maat.For(property).Field(x =&gt; x.Cib).When(x =&gt; x.IsRural).Required().Cib().Validate();
    /// </code>
    /// </example>
    public sealed class Cib : Identifier<Cib>
    {
        private const string Name = "CIB";
        private static readonly WeightSequence Weights = WeightSequence.Descending(2);
        private static readonly Modulo11Policy Policy = Modulo11Policy.Complement();

        private Cib(string value)
            : base(value)
        {
        }

        /// <summary>Valida e cria o CIB.</summary>
        /// <param name="text">CIB ou NIRF com ou sem máscara.</param>
        /// <returns>O CIB; ou a falha <see cref="CibErrorCodes.Format"/>, <see cref="CibErrorCodes.RepeatedDigits"/> ou <see cref="CibErrorCodes.CheckDigit"/>.</returns>
        public static Result<Cib> Create(string? text)
        {
            var value = Chars.Clean(text);
            if (!Chars.AreDigits(value, 8))
            {
                return Fail.Format<Cib>(CibErrorCodes.Format, Name, text!, "8 dígitos");
            }

            if (Normalizer.IsRepeatedSequence(value))
            {
                return Fail.Repeated<Cib>(CibErrorCodes.RepeatedDigits, Name, text!);
            }

            return Compute(value.Substring(0, 7)) == value[7]
                ? Result.Success(new Cib(value))
                : Fail.CheckDigit<Cib>(CibErrorCodes.CheckDigit, Name, text!);
        }

        /// <summary>Indica se o texto é um CIB válido.</summary>
        /// <param name="text">CIB com ou sem máscara.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Calcula o dígito verificador de uma base de 7 dígitos.</summary>
        /// <param name="base7">Os 7 primeiros dígitos.</param>
        /// <returns>O dígito; ou a falha <see cref="CibErrorCodes.Format"/> quando a base não tem 7 dígitos.</returns>
        public static Result<char> ComputeCheckDigit(string? base7)
        {
            var value = Chars.Clean(base7);
            return Chars.AreDigits(value, 7)
                ? Result.Success(Compute(value))
                : Fail.Format<char>(CibErrorCodes.Format, "base do " + Name, base7!, "7 dígitos");
        }

        /// <summary>CIB com máscara.</summary>
        /// <returns>Texto no formato <c>0.000.000-0</c>.</returns>
        public override string Format() => Masker.Apply(Value, "0.000.000-0").Value;

        /// <summary>CIB com os quatro primeiros dígitos ocultos.</summary>
        /// <returns>Texto como <c>*.***.567-8</c>.</returns>
        public override string Mask() => "*.***." + Value.Substring(4, 3) + "-" + Value.Substring(7);

        private static char Compute(string base7) => Modulo11.ComputeDigit(base7, Weights, Policy).Value;
    }
}
