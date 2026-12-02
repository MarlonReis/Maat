using System;

namespace MaatLib.Rules.Internal
{
    /// <summary>Busca em texto com comparação explícita, compatível com netstandard2.0.</summary>
    internal static class TextSearch
    {
        internal static bool Contains(string text, string fragment, StringComparison comparison) =>
#if NETSTANDARD2_0
            text.IndexOf(fragment, comparison) != -1;
#else
            text.Contains(fragment, comparison);
#endif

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
    }
}
