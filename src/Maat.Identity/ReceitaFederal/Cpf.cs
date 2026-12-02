using MaatLib.Algorithms;
using MaatLib.Identity.Internal;

namespace MaatLib.Identity.ReceitaFederal
{
    /// <summary>CPF (Cadastro de Pessoas Físicas): 11 dígitos, sendo 9 de base e 2 dígitos verificadores módulo 11.</summary>
    /// <remarks>
    /// IN RFB 1.548/2015 (CPF). Primeiro DV: pesos 10 a 2 sobre os 9 primeiros dígitos; segundo DV: pesos 11 a 2 sobre os 10 primeiros;
    /// resto menor que 2 vira 0, senão 11 − resto. Sequências repetidas (000.000.000-00 a 999.999.999-99) passam no cálculo, mas são recusadas.
    /// Mesmo algoritmo da regra fluente <c>Cpf()</c> do Core, que continua sendo a forma de validar campos de texto.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Cpf&gt; cpf = Cpf.Create("52998224725");
    /// // cpf.Value.Format() == "529.982.247-25"; cpf.Value.Mask() == "***.982.247-**"
    /// Maat.For(person).Field(x =&gt; x.Cpf).Required().Cpf("O CPF {value} não é válido.").Validate();
    /// </code>
    /// </example>
    public sealed class Cpf : Identifier<Cpf>
    {
        private const string Name = "CPF";
        private static readonly WeightSequence Weights = WeightSequence.Descending(2);
        private static readonly Modulo11Policy Policy = Modulo11Policy.Complement();

        private Cpf(string value)
            : base(value)
        {
        }

        /// <summary>Região fiscal de emissão, dada pelo 9º dígito.</summary>
        public CpfFiscalRegion FiscalRegion => CpfFiscalRegion.All[Chars.Digit(Value, 8)];

        /// <summary>Valida e cria o CPF.</summary>
        /// <param name="text">CPF com ou sem máscara.</param>
        /// <returns>
        /// O CPF; ou a falha <see cref="CpfErrorCodes.Format"/> (não tem 11 dígitos), <see cref="CpfErrorCodes.RepeatedDigits"/>
        /// (todos os dígitos iguais) ou <see cref="CpfErrorCodes.CheckDigit"/> (dígitos verificadores errados).
        /// </returns>
        public static Result<Cpf> Create(string? text)
        {
            var value = Chars.Clean(text);
            if (!Chars.AreDigits(value, 11))
            {
                return Fail.Format<Cpf>(CpfErrorCodes.Format, Name, text!, "11 dígitos");
            }

            if (Text.Normalizer.IsRepeatedSequence(value))
            {
                return Fail.Repeated<Cpf>(CpfErrorCodes.RepeatedDigits, Name, text!);
            }

            return CheckDigits(value.Substring(0, 9)) == value.Substring(9)
                ? Result.Success(new Cpf(value))
                : Fail.CheckDigit<Cpf>(CpfErrorCodes.CheckDigit, Name, text!);
        }

        /// <summary>Indica se o texto é um CPF válido.</summary>
        /// <param name="text">CPF com ou sem máscara.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Calcula os dois dígitos verificadores de uma base de 9 dígitos, para testes e cadastros.</summary>
        /// <param name="baseDigits">Os 9 primeiros dígitos, com ou sem máscara.</param>
        /// <returns>Os dois dígitos, como <c>25</c>; ou a falha <see cref="CpfErrorCodes.Format"/> quando a base não tem 9 dígitos.</returns>
        public static Result<string> ComputeCheckDigits(string? baseDigits)
        {
            var value = Chars.Clean(baseDigits);
            return Chars.AreDigits(value, 9)
                ? Result.Success(CheckDigits(value))
                : Fail.Format<string>(CpfErrorCodes.Format, "base do " + Name, baseDigits!, "9 dígitos");
        }

        /// <summary>CPF com máscara.</summary>
        /// <returns>Texto no formato <c>000.000.000-00</c>.</returns>
        public override string Format() => Text.Masker.Apply(Value, "000.000.000-00").Value;

        /// <summary>CPF com os três primeiros e os dois últimos dígitos ocultos, como na publicação de atos oficiais.</summary>
        /// <returns>Texto como <c>***.982.247-**</c>.</returns>
        /// <remarks>Padrão de anonimização da LGPD adotado pelo governo federal (Lei 13.709/2018).</remarks>
        public override string Mask() => "***." + Value.Substring(3, 3) + "." + Value.Substring(6, 3) + "-**";

        private static string CheckDigits(string nine)
        {
            var first = Modulo11.ComputeDigit(nine, Weights, Policy).Value;
            var second = Modulo11.ComputeDigit(nine + first, Weights, Policy).Value;
            return new string(new[] { first, second });
        }
    }
}
