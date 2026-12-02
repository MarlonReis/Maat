using System;
using MaatLib.Identity;
using MaatLib.Identity.Internal;

namespace MaatLib.Brazil
{
    /// <summary>Telefone brasileiro com DDD: fixo (8 dígitos começando por 2 a 5) ou celular (9 dígitos começando por 9).</summary>
    /// <remarks>
    /// Regulamento Geral de Numeração da Anatel: 67 códigos de área (DDD) e nono dígito em todos os celulares desde 2016.
    /// A entrada aceita máscara e o prefixo internacional +55.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;BrazilianPhone&gt; phone = BrazilianPhone.Create("+55 (11) 91234-5678");
    /// // phone.Value.Format() == "(11) 91234-5678"; phone.Value.ToE164() == "+5511912345678"
    /// Maat.For(contact).Field(x =&gt; x.Phone).MobilePhone().Validate();
    /// </code>
    /// </example>
    public sealed class BrazilianPhone : Identifier<BrazilianPhone>
    {
        private const string CountryCode = "55";

        private static readonly int[] AreaCodes =
        {
            11, 12, 13, 14, 15, 16, 17, 18, 19, 21, 22, 24, 27, 28, 31, 32, 33, 34, 35, 37, 38, 41, 42, 43, 44, 45, 46, 47, 48, 49,
            51, 53, 54, 55, 61, 62, 63, 64, 65, 66, 67, 68, 69, 71, 73, 74, 75, 77, 79, 81, 82, 83, 84, 85, 86, 87, 88, 89, 91, 92,
            93, 94, 95, 96, 97, 98, 99,
        };

        private BrazilianPhone(string value)
            : base(value)
        {
        }

        /// <summary>DDD com dois dígitos, como <c>11</c>.</summary>
        public string AreaCode => Value.Substring(0, 2);

        /// <summary>Número sem o DDD (8 ou 9 dígitos).</summary>
        public string Number => Value.Substring(2);

        /// <summary>Indica se é celular (9 dígitos).</summary>
        public bool IsMobile => Value.Length == 11;

        /// <summary>Valida e cria o telefone.</summary>
        /// <param name="text">Telefone com ou sem máscara e com ou sem +55.</param>
        /// <returns>O telefone; ou a falha <see cref="BrazilErrorCodes.Phone"/> (tamanho ou primeiro dígito errado) ou <see cref="BrazilErrorCodes.AreaCode"/> (DDD inexistente).</returns>
        public static Result<BrazilianPhone> Create(string? text)
        {
            var value = Chars.Clean(text).TrimStart('+');
            if (value.Length > 11 && value.StartsWith(CountryCode, StringComparison.Ordinal))
            {
                value = value.Substring(CountryCode.Length);
            }

            if (!(Chars.AreDigits(value, 10) && value[2] >= '2' && value[2] <= '5') && !(Chars.AreDigits(value, 11) && value[2] == '9'))
            {
                return Fail.With<BrazilianPhone>(BrazilErrorCodes.Phone, IdentityMessages.PhoneCreate, text);
            }

            return IsAreaCode(value.Substring(0, 2))
                ? Result.Success(new BrazilianPhone(value))
                : Fail.With<BrazilianPhone>(BrazilErrorCodes.AreaCode, IdentityMessages.AreaCodeCreate, value.Substring(0, 2));
        }

        /// <summary>Indica se o texto é um telefone brasileiro válido.</summary>
        /// <param name="text">Telefone.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Indica se o texto é um DDD existente.</summary>
        /// <param name="text">DDD com dois dígitos, com ou sem parênteses.</param>
        /// <returns><see langword="true"/> quando o DDD existe no plano de numeração.</returns>
        public static bool IsAreaCode(string? text)
        {
            var value = Chars.Clean(text);
            return Chars.AreDigits(value, 2) && Array.IndexOf(AreaCodes, ((value[0] - '0') * 10) + (value[1] - '0')) >= 0;
        }

        /// <summary>Telefone no formato E.164.</summary>
        /// <returns>Texto como <c>+5511912345678</c>.</returns>
        public string ToE164() => "+" + CountryCode + Value;

        /// <summary>Telefone com máscara.</summary>
        /// <returns><c>(11) 91234-5678</c> ou <c>(11) 3234-5678</c>.</returns>
        public override string Format() => "(" + AreaCode + ") " + Number.Substring(0, Number.Length - 4) + "-" + Number.Substring(Number.Length - 4);

        /// <summary>Telefone com o número oculto, exceto os quatro últimos dígitos.</summary>
        /// <returns><c>(11) *****-5678</c> ou <c>(11) ****-5678</c>.</returns>
        public override string Mask() => "(" + AreaCode + ") " + new string('*', Number.Length - 4) + "-" + Number.Substring(Number.Length - 4);
    }
}
