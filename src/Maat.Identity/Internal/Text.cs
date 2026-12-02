using MaatLib.Text;

namespace MaatLib.Identity.Internal
{
    /// <summary>Utilitários de texto dos identificadores.</summary>
    internal static class Chars
    {
        internal static bool IsDigit(char value) => value >= '0' && value <= '9';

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

        /// <summary>Posição do caractere no texto, ou −1 (sem as sobrecargas com StringComparison, ausentes em netstandard2.0).</summary>
        internal static int IndexOf(string value, char character)
        {
            for (var index = 0; index < value.Length; index++)
            {
                if (value[index] == character)
                {
                    return index;
                }
            }

            return -1;
        }

        /// <summary>Valor numérico de um dígito.</summary>
        internal static int Digit(string value, int index) => value[index] - '0';
    }
}
