using System;
using System.Text;
using MaatLib.Text;

namespace MaatLib.Brazil
{
    /// <summary>Normalização de texto antes de validar ou comparar: remove máscara, acentos, caixa e espaços repetidos.</summary>
    /// <remarks>Usa o <see cref="Normalizer"/> do Core (decomposição Unicode FormD) e cultura invariante.</remarks>
    /// <example>
    /// <code>
    /// BrazilNormalizer.ForDocument(" 529.982.247-25 ");      // "52998224725"
    /// BrazilNormalizer.ForComparison("  São   Paulo ");      // "SAO PAULO"
    /// </code>
    /// </example>
    public static class BrazilNormalizer
    {
        /// <summary>Prepara um documento para validação: remove a máscara (<c>. - / ( )</c> e espaços) e põe em maiúsculas.</summary>
        /// <param name="value">Documento como digitado.</param>
        /// <returns>O documento sem máscara e em maiúsculas.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> é nulo.</exception>
        public static string ForDocument(string value) => Normalizer.RemoveMask(value).ToUpperInvariant();

        /// <summary>Prepara um nome para comparação: sem acentos, em maiúsculas, sem espaços nas extremidades e com espaços simples.</summary>
        /// <param name="value">Nome, razão social ou endereço.</param>
        /// <returns>O texto normalizado.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> é nulo.</exception>
        public static string ForComparison(string value)
        {
            var builder = new StringBuilder();
            foreach (var character in Normalizer.RemoveAccents(value).ToUpperInvariant())
            {
                var space = char.IsWhiteSpace(character);
                if (!space || (builder.Length > 0 && builder[builder.Length - 1] != ' '))
                {
                    builder.Append(space ? ' ' : character);
                }
            }

            return builder.ToString().TrimEnd();
        }
    }
}
