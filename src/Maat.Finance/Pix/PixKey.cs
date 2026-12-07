using System;
using MaatLib.Brazil;
using MaatLib.Finance.Internal;
using MaatLib.Identity.ReceitaFederal;

namespace MaatLib.Finance.Pix
{
    /// <summary>Tipo de chave Pix no DICT.</summary>
    /// <remarks>Regulamento do Pix (Resolução BCB 1/2020, art. 77 e seguintes) e manual do DICT.</remarks>
    public enum PixKeyType
    {
        /// <summary>CPF, 11 dígitos.</summary>
        Cpf = 0,

        /// <summary>CNPJ, 14 caracteres (numérico ou alfanumérico).</summary>
        Cnpj = 1,

        /// <summary>E-mail, até 77 caracteres.</summary>
        Email = 2,

        /// <summary>Celular no formato <c>+55DDD9XXXXXXXX</c>.</summary>
        Phone = 3,

        /// <summary>Chave aleatória (EVP), UUID com 36 caracteres.</summary>
        Random = 4,
    }

    /// <summary>Chave Pix: CPF, CNPJ, e-mail, celular ou aleatória, com o tipo inferido pelo formato.</summary>
    /// <remarks>
    /// Manual do DICT: CPF e CNPJ sem máscara; e-mail com até 77 caracteres, guardado em minúsculas; celular com <c>+55</c>, DDD e 9 dígitos
    /// começando por 9; chave aleatória (EVP) com 36 caracteres hexadecimais em minúsculas e hífens nas posições 9, 14, 19 e 24.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;PixKey&gt; key = PixKey.Create("+5511912345678"); // PixKeyType.Phone
    /// Maat.For(payment).Field(x =&gt; x.PixKey).Required().PixKey("A chave Pix {value} não é válida.").Validate();
    /// </code>
    /// </example>
    public sealed class PixKey : FinanceCode<PixKey>
    {
        /// <summary>Tamanho máximo da chave do tipo e-mail.</summary>
        public const int MaxEmailLength = 77;

        private static readonly char[] LocalSymbols = ".!#$&'*+/=?^_`{|}~".ToCharArray();

        private PixKey(string value, PixKeyType type)
            : base(value) => Type = type;

        /// <summary>Tipo da chave.</summary>
        public PixKeyType Type { get; }

        /// <summary>Cria a chave inferindo o tipo pelo formato: <c>+</c> é celular, <c>@</c> é e-mail, 36 caracteres é aleatória, 11 dígitos é CPF e 14 caracteres é CNPJ.</summary>
        /// <param name="text">Chave.</param>
        /// <returns>Sucesso com a chave; ou falha <see cref="PixErrorCodes.KeyType"/> (formato de nenhum tipo) ou <see cref="PixErrorCodes.KeyInvalid"/>.</returns>
        /// <remarks>Manual do DICT, formatos das chaves.</remarks>
        public static Result<PixKey> Create(string? text)
        {
            var value = string.Concat(text, null).Trim();
            var type = Infer(value);
            return type is PixKeyType found
                ? Create(value, found)
                : Fail.With<PixKey>(PixErrorCodes.KeyType, FinanceMessages.PixKeyTypeCreate, text);
        }

        /// <summary>Cria a chave do tipo informado.</summary>
        /// <param name="text">Chave.</param>
        /// <param name="type">Tipo esperado.</param>
        /// <returns>Sucesso com a chave normalizada; ou falha <see cref="PixErrorCodes.KeyInvalid"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="type"/> não é um valor definido.</exception>
        public static Result<PixKey> Create(string? text, PixKeyType type)
        {
            var value = Normalize(string.Concat(text, null).Trim(), type);
            return value is null
                ? Fail.With<PixKey>(PixErrorCodes.KeyInvalid, FinanceMessages.PixKeyInvalidCreate, text, Describe(type))
                : Result.Success(new PixKey(value, type));
        }

        /// <summary>Indica se o texto é uma chave Pix válida de qualquer tipo.</summary>
        /// <param name="text">Chave.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        internal static string Describe(PixKeyType type) => type switch
        {
            PixKeyType.Cpf => "CPF",
            PixKeyType.Cnpj => "CNPJ",
            PixKeyType.Email => "e-mail",
            PixKeyType.Phone => "celular",
            PixKeyType.Random => "aleatória",
            _ => throw new ArgumentOutOfRangeException(nameof(type)),
        };

        private static PixKeyType? Infer(string value)
        {
            if (value.Length > 0 && value[0] == '+')
            {
                return PixKeyType.Phone;
            }

            if (value.Split('@').Length > 1)
            {
                return PixKeyType.Email;
            }

            if (value.Length == 36)
            {
                return PixKeyType.Random;
            }

            return Chars.Clean(value).Length switch
            {
                11 => PixKeyType.Cpf,
                14 => PixKeyType.Cnpj,
                _ => (PixKeyType?)null,
            };
        }

        private static string? Normalize(string value, PixKeyType type) => type switch
        {
            PixKeyType.Cpf => Cpf.Create(value).Match<string?>(found => found.Value, _ => null),
            PixKeyType.Cnpj => Cnpj.Create(value).Match<string?>(found => found.Value, _ => null),
            PixKeyType.Email => IsEmail(Lower(value)) ? Lower(value) : null,
            PixKeyType.Phone => IsPhone(value) ? value : null,
            PixKeyType.Random => IsUuid(Lower(value)) ? Lower(value) : null,
            _ => throw new ArgumentOutOfRangeException(nameof(type)),
        };

        private static bool IsPhone(string value) =>
            value.Length == 14 && value.StartsWith("+55", StringComparison.Ordinal) && Chars.AreDigits(value.Substring(1), 13)
            && BrazilianPhone.IsAreaCode(value.Substring(3, 2)) && value[5] == '9';

        private static bool IsUuid(string value)
        {
            if (value.Length != 36)
            {
                return false;
            }

            for (var index = 0; index < value.Length; index++)
            {
                var hyphen = index == 8 || index == 13 || index == 18 || index == 23;
                if (hyphen != (value[index] == '-') || (!hyphen && !IsHex(value[index])))
                {
                    return false;
                }
            }

            return true;
        }

        private static string Lower(string value)
        {
            var characters = value.ToCharArray();
            for (var index = 0; index < characters.Length; index++)
            {
                characters[index] = char.ToLowerInvariant(characters[index]);
            }

            return new string(characters);
        }

        private static bool IsHex(char value) => Chars.IsDigit(value) || (value >= 'a' && value <= 'f');

        /// <summary>E-mail no formato aceito pelo DICT: parte local com os caracteres permitidos, arroba e domínio com rótulos separados por ponto.</summary>
        private static bool IsEmail(string value)
        {
            var parts = value.Split('@');
            if (value.Length > MaxEmailLength || parts.Length != 2 || parts[0].Length == 0)
            {
                return false;
            }

            foreach (var character in parts[0])
            {
                if (!IsLocalChar(character))
                {
                    return false;
                }
            }

            foreach (var label in parts[1].Split('.'))
            {
                if (label.Length == 0 || !IsDomainLabel(label))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsLocalChar(char value) => IsDomainChar(value) || Array.IndexOf(LocalSymbols, value) >= 0;

        private static bool IsDomainChar(char value) => Chars.IsDigit(value) || (value >= 'a' && value <= 'z') || value == '-';

        private static bool IsDomainLabel(string label)
        {
            foreach (var character in label)
            {
                if (!IsDomainChar(character))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
