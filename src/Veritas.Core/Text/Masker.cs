using System;
using System.Text;
using VeritasLib.Internal;

namespace VeritasLib.Text
{
    /// <summary>Aplicação de máscaras de formatação e ocultação de dados pessoais (LGPD).</summary>
    /// <remarks>
    /// Na máscara, <c>0</c> aceita um dígito, <c>A</c> aceita uma letra ASCII, <c>*</c> aceita letra ou dígito,
    /// e qualquer outro caractere é copiado como está. A ocultação segue o princípio da necessidade da LGPD (Lei 13.709/2018, art. 6º, III).
    /// </remarks>
    /// <example>
    /// <code>
    /// Masker.Apply("52998224725", "000.000.000-00").Value; // "529.982.247-25"
    /// Masker.Redact("529.982.247-25", 3, 2);              // "529.***.***-25"
    /// </code>
    /// </example>
    public static class Masker
    {
        /// <summary>Aplica a máscara a um valor sem formatação.</summary>
        /// <param name="value">Valor sem máscara, como <c>52998224725</c>.</param>
        /// <param name="pattern">Máscara, como <c>000.000.000-00</c>.</param>
        /// <returns>O valor formatado; ou a falha <see cref="CoreErrorCodes.MaskMismatch"/> quando o tamanho ou algum caractere não corresponde à máscara.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> ou <paramref name="pattern"/> é nulo.</exception>
        public static Result<string> Apply(string value, string pattern)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            if (pattern is null)
            {
                throw new ArgumentNullException(nameof(pattern));
            }

            var builder = new StringBuilder();
            var position = 0;
            foreach (var slot in pattern)
            {
                if (!IsSlot(slot))
                {
                    builder.Append(slot);
                }
                else if (position < value.Length && Accepts(slot, value[position]))
                {
                    builder.Append(value[position]);
                    position++;
                }
                else
                {
                    return Mismatch(pattern);
                }
            }

            return position == value.Length ? Result.Success(builder.ToString()) : Mismatch(pattern);
        }

        /// <summary>Oculta os caracteres alfanuméricos do meio, preservando separadores e as pontas informadas.</summary>
        /// <param name="value">Valor a ocultar, com ou sem máscara.</param>
        /// <param name="keepStart">Quantidade de caracteres alfanuméricos preservados no início.</param>
        /// <param name="keepEnd">Quantidade de caracteres alfanuméricos preservados no fim.</param>
        /// <param name="maskCharacter">Caractere que substitui os ocultados.</param>
        /// <returns>O valor com os caracteres do meio substituídos.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="keepStart"/> ou <paramref name="keepEnd"/> é negativo.</exception>
        public static string Redact(string value, int keepStart, int keepEnd, char maskCharacter = '*')
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            EnsureNotNegative(keepStart, nameof(keepStart));
            EnsureNotNegative(keepEnd, nameof(keepEnd));

            var total = 0;
            foreach (var character in value)
            {
                total += char.IsLetterOrDigit(character) ? 1 : 0;
            }

            var builder = new StringBuilder();
            var seen = 0;
            foreach (var character in value)
            {
                if (!char.IsLetterOrDigit(character))
                {
                    builder.Append(character);
                    continue;
                }

                builder.Append(seen < keepStart || seen >= total - keepEnd ? character : maskCharacter);
                seen++;
            }

            return builder.ToString();
        }

        private static bool IsSlot(char slot) => slot == '0' || slot == 'A' || slot == '*';

        private static bool Accepts(char slot, char character)
        {
            var upper = char.ToUpperInvariant(character);
            var isDigit = AsciiChar.IsDigit(upper);
            var isLetter = AsciiChar.IsUpperLetter(upper);
            switch (slot)
            {
                case '0':
                    return isDigit;
                case 'A':
                    return isLetter;
                default:
                    return isDigit || isLetter;
            }
        }

        private static Result<string> Mismatch(string pattern) =>
            Result.Failure<string>(CoreErrorCodes.MaskMismatch, CoreMessages.Format(CoreMessages.MaskMismatch, pattern));

        private static void EnsureNotNegative(int count, string parameterName)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(parameterName, count, CoreMessages.KeepCountNegative);
            }
        }
    }
}
