using MaatLib.Identity.Internal;
using MaatLib.Text;

namespace MaatLib.Identity.ReceitaFederal
{
    /// <summary>CNPJ numérico ou alfanumérico: raiz (8), ordem do estabelecimento (4) e dois dígitos verificadores módulo 11.</summary>
    /// <remarks>
    /// IN RFB 2.119/2022 (CNPJ) e IN RFB 2.229/2024 (CNPJ alfanumérico, a partir de julho de 2026). As 12 primeiras posições aceitam
    /// A–Z e 0–9; cada caractere vale o código ASCII − 48 (0 = 0 ... 9 = 9, A = 17 ... Z = 42). Os DV continuam numéricos, calculados
    /// com pesos 2 a 9 da direita para a esquerda (primeiro DV: 5 a 2 e 9 a 2; segundo: 6 a 2 e 9 a 2); resto menor que 2 vira 0, senão
    /// 11 − resto. Guarde sempre como texto, nunca como número.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Cnpj&gt; cnpj = Cnpj.Create("12.ABC.345/01DE-35");
    /// // cnpj.Value.Root == "12ABC345"; cnpj.Value.IsAlphanumeric == true
    /// Maat.For(company).Field(x =&gt; x.Cnpj).Required().Cnpj(CnpjFormat.NumericOnly).Validate();
    /// </code>
    /// </example>
    public sealed class Cnpj : Identifier<Cnpj>
    {
        private const string Name = "CNPJ";
        private const string HeadOffice = "0001";

        private Cnpj(string value)
            : base(value)
        {
        }

        /// <summary>Raiz com 8 posições, comum à matriz e às filiais.</summary>
        public string Root => Value.Substring(0, 8);

        /// <summary>Ordem do estabelecimento com 4 posições (<c>0001</c> para a matriz).</summary>
        public string Branch => Value.Substring(8, 4);

        /// <summary>Os dois dígitos verificadores.</summary>
        public string CheckDigits => Value.Substring(12);

        /// <summary>Indica se é a matriz (ordem <c>0001</c>).</summary>
        public bool IsHeadOffice => Branch == HeadOffice;

        /// <summary>Indica se tem letras (CNPJ alfanumérico).</summary>
        public bool IsAlphanumeric => !Chars.AreDigits(Value, 14);

        /// <summary>Valida e cria o CNPJ, aceitando o numérico e o alfanumérico.</summary>
        /// <param name="text">CNPJ com ou sem máscara; letras minúsculas são aceitas.</param>
        /// <returns>
        /// O CNPJ; ou a falha <see cref="CnpjErrorCodes.Format"/> (não tem 12 posições alfanuméricas e 2 dígitos),
        /// <see cref="CnpjErrorCodes.RepeatedDigits"/> ou <see cref="CnpjErrorCodes.CheckDigit"/>.
        /// </returns>
        public static Result<Cnpj> Create(string? text) => Create(text, CnpjFormat.Alphanumeric);

        /// <summary>Valida e cria o CNPJ no formato informado.</summary>
        /// <param name="text">CNPJ com ou sem máscara.</param>
        /// <param name="format">Formatos aceitos.</param>
        /// <returns>
        /// O CNPJ; ou a falha <see cref="CnpjErrorCodes.Format"/>, <see cref="CnpjErrorCodes.RepeatedDigits"/>,
        /// <see cref="CnpjErrorCodes.CheckDigit"/> ou, com <see cref="CnpjFormat.NumericOnly"/>, <see cref="CnpjErrorCodes.NumericOnly"/>.
        /// </returns>
        public static Result<Cnpj> Create(string? text, CnpjFormat format)
        {
            var value = Chars.Clean(text);
            if (value.Length != 14 || !IsBase(value.Substring(0, 12)) || !Chars.AreDigits(value.Substring(12), 2))
            {
                return Fail.Format<Cnpj>(CnpjErrorCodes.Format, Name, text!, "12 letras ou dígitos e 2 dígitos");
            }

            if (Normalizer.IsRepeatedSequence(value))
            {
                return Fail.Repeated<Cnpj>(CnpjErrorCodes.RepeatedDigits, Name, text!);
            }

            if (Compute(value.Substring(0, 12)) != value.Substring(12))
            {
                return Fail.CheckDigit<Cnpj>(CnpjErrorCodes.CheckDigit, Name, text!);
            }

            return format == CnpjFormat.NumericOnly && !Chars.AreDigits(value, 14)
                ? Fail.With<Cnpj>(CnpjErrorCodes.NumericOnly, IdentityMessages.CnpjNumericOnlyCreate, text)
                : Result.Success(new Cnpj(value));
        }

        /// <summary>Indica se o texto é um CNPJ válido, numérico ou alfanumérico.</summary>
        /// <param name="text">CNPJ com ou sem máscara.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Indica se o texto é um CNPJ válido no formato informado.</summary>
        /// <param name="text">CNPJ com ou sem máscara.</param>
        /// <param name="format">Formatos aceitos.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string, CnpjFormat)"/> tem sucesso.</returns>
        public static bool IsValid(string? text, CnpjFormat format) => Create(text, format).IsSuccess;

        /// <summary>Calcula os dois dígitos verificadores de uma base de 12 posições (raiz e ordem), para testes e cadastros.</summary>
        /// <param name="root12">As 12 primeiras posições, com ou sem máscara (A–Z e 0–9).</param>
        /// <returns>Os dois dígitos, como <c>35</c>; ou a falha <see cref="CnpjErrorCodes.Format"/> quando a base não tem 12 posições alfanuméricas.</returns>
        /// <example>
        /// <code>
        /// Result&lt;string&gt; dv = Cnpj.ComputeCheckDigits("12ABC34501DE"); // "35"
        /// </code>
        /// </example>
        public static Result<string> ComputeCheckDigits(string? root12)
        {
            var value = Chars.Clean(root12);
            return value.Length == 12 && IsBase(value)
                ? Result.Success(Compute(value))
                : Fail.Format<string>(CnpjErrorCodes.Format, "base do " + Name, root12!, "12 letras ou dígitos");
        }

        /// <summary>CNPJ com máscara.</summary>
        /// <returns>Texto no formato <c>00.000.000/0000-00</c>, com letras quando alfanumérico.</returns>
        public override string Format() => Masker.Apply(Value, "**.***.***/****-00").Value;

        /// <summary>CNPJ com a ordem e os dígitos verificadores ocultos.</summary>
        /// <returns>Texto como <c>11.222.333/****-**</c>.</returns>
        public override string Mask() => Masker.Apply(Root, "**.***.***").Value + "/****-**";

        private static bool IsBase(string value)
        {
            foreach (var character in value)
            {
                if (!Chars.IsDigit(character) && !Chars.IsUpperLetter(character))
                {
                    return false;
                }
            }

            return true;
        }

        private static string Compute(string base12)
        {
            var first = Digit(base12);
            return new string(new[] { first, Digit(base12 + first) });
        }

        private static char Digit(string text)
        {
            var sum = 0;
            for (var index = 0; index < text.Length; index++)
            {
                sum += (text[index] - '0') * (2 + ((text.Length - 1 - index) % 8));
            }

            var remainder = sum % 11;
            return remainder < 2 ? '0' : (char)('0' + 11 - remainder);
        }
    }
}
