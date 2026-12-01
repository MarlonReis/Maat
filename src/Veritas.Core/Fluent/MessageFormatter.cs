using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace VeritasLib.Fluent
{
    /// <summary>Substitui marcadores <c>{nome}</c> pelos argumentos, com cultura invariante.</summary>
    /// <remarks>Marcadores desconhecidos e chaves sem fechamento são mantidos como estão.</remarks>
    internal static class MessageFormatter
    {
        internal static string Format(string template, IReadOnlyDictionary<string, object?> arguments)
        {
            var builder = new StringBuilder();
            var index = 0;
            while (true)
            {
                var open = template.IndexOf('{', index);
                var close = open == -1 ? -1 : template.IndexOf('}', open);
                if (close == -1)
                {
                    break;
                }

                builder.Append(template, index, open - index);
                var name = template.Substring(open + 1, close - open - 1);
                if (arguments.TryGetValue(name, out var value))
                {
                    builder.Append(Convert.ToString(value, CultureInfo.InvariantCulture));
                }
                else
                {
                    builder.Append(template, open, close - open + 1);
                }

                index = close + 1;
            }

            return builder.Append(template, index, template.Length - index).ToString();
        }
    }
}
