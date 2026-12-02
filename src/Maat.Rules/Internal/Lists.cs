using System;
using System.Collections.Generic;

namespace MaatLib.Rules.Internal
{
    /// <summary>Cópia defensiva de listas de configuração.</summary>
    internal static class Lists
    {
        internal static TItem[] NotEmpty<TItem>(IEnumerable<TItem> items, string parameterName)
        {
            var copy = new List<TItem>(Guard.NotNull(items, parameterName)).ToArray();
            if (copy.Length == 0)
            {
                throw new ArgumentException(RuleMessages.EmptyList, parameterName);
            }

            foreach (var item in copy)
            {
                if (item is null)
                {
                    throw new ArgumentException(RuleMessages.NullItem, parameterName);
                }
            }

            return copy;
        }
    }
}
