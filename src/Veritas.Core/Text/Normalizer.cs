using System;
using System.Globalization;
using System.Text;
using VeritasLib.Internal;

namespace VeritasLib.Text
{
    /// <summary>Normalização de texto antes da validação: dígitos, alfanuméricos, acentos e máscaras.</summary>
    /// <remarks>Todas as operações são puras, independentes da cultura e thread-safe.</remarks>
    /// <example>
    /// <code>
    /// Normalizer.DigitsOnly("529.982.247-25");      // "52998224725"
    /// Normalizer.AlphanumericOnly("12.abc.345/01de-35"); // "12ABC34501DE35"
    /// Normalizer.RemoveAccents("Ação São João");     // "Acao Sao Joao"
    /// </code>
    /// </example>
    public static class Normalizer
    {
        private const string MaskCharacters = ".-/() ";

        /// <summary>Mantém apenas os dígitos ASCII de 0 a 9.</summary>
        /// <param name="value">Texto de entrada.</param>
        /// <returns>Os dígitos, na ordem original.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> é nulo.</exception>
        public static string DigitsOnly(string value)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            var builder = new StringBuilder();
            foreach (var character in value)
            {
                if (AsciiChar.IsDigit(character))
                {
                    builder.Append(character);
                }
            }

            return builder.ToString();
        }

        /// <summary>Remove acentos e mantém apenas letras ASCII e dígitos, com as letras em maiúsculas. Útil para o CNPJ alfanumérico.</summary>
        /// <param name="value">Texto de entrada.</param>
        /// <returns>As letras maiúsculas e os dígitos, na ordem original.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> é nulo.</exception>
        public static string AlphanumericOnly(string value)
        {
            var builder = new StringBuilder();
            foreach (var character in RemoveAccents(value))
            {
                var upper = char.ToUpperInvariant(character);
                if (AsciiChar.IsDigit(upper) || AsciiChar.IsUpperLetter(upper))
                {
                    builder.Append(upper);
                }
            }

            return builder.ToString();
        }

        /// <summary>Remove acentos e outros sinais diacríticos (decomposição Unicode FormD).</summary>
        /// <param name="value">Texto de entrada.</param>
        /// <returns>O texto sem diacríticos, recomposto em FormC.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> é nulo.</exception>
        public static string RemoveAccents(string value)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            var builder = new StringBuilder();
            foreach (var character in value.Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(character);
                }
            }

            return builder.ToString().Normalize(NormalizationForm.FormC);
        }

        /// <summary>Remove os caracteres de máscara <c>. - / ( )</c> e espaços, mantendo todo o resto.</summary>
        /// <param name="value">Texto de entrada.</param>
        /// <returns>O texto sem máscara.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> é nulo.</exception>
        public static string RemoveMask(string value)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            var builder = new StringBuilder();
            foreach (var character in value)
            {
                if (!IsMaskCharacter(character))
                {
                    builder.Append(character);
                }
            }

            return builder.ToString();
        }

        /// <summary>Indica se o texto é formado por um único caractere repetido, como <c>00000000000</c>.</summary>
        /// <param name="value">Texto de entrada.</param>
        /// <returns><see langword="true"/> quando o texto não é vazio e todos os caracteres são iguais.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> é nulo.</exception>
        /// <remarks>Documentos como CPF e CNPJ com todos os dígitos iguais passam no cálculo do dígito, mas são inválidos.</remarks>
        public static bool IsRepeatedSequence(string value)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            if (value.Length == 0)
            {
                return false;
            }

            foreach (var character in value)
            {
                if (character != value[0])
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsMaskCharacter(char character)
        {
            foreach (var mask in MaskCharacters)
            {
                if (mask == character)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
