using MaatLib.Text;

namespace MaatLib.Tax.Internal
{
    /// <summary>Utilitários de texto dos identificadores.</summary>
    internal static class Chars
    {
        internal static bool IsDigit(char value) => value >= '0' && value <= '9';

        internal static bool Contains(string text, char character)
        {
            foreach (var candidate in text)
            {
                if (candidate == character)
                {
                    return true;
                }
            }

            return false;
        }

        internal static bool IsUpperLetter(char value) => value >= 'A' && value <= 'Z';

        /// <summary>Indica se o texto tem o tamanho informado e só dígitos.</summary>
        internal static bool AreDigits(string value, int length)
        {
            if (value.Length != length)
            {
                return false;
            }

            foreach (var character in value)
            {
                if (!IsDigit(character))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Remove a máscara (<c>. - / ( )</c> e espaços) e põe em maiúsculas, com cultura invariante.</summary>
        // string.Concat troca nulo por texto vazio sem literal: o resultado é o mesmo, mas sem mutante equivalente.
        internal static string Clean(string? value) => Normalizer.RemoveMask(string.Concat(value, null)).ToUpperInvariant();

        internal static bool AreAlphanumeric(string value)
        {
            foreach (var character in value)
            {
                if (!IsDigit(character) && !IsUpperLetter(character))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
