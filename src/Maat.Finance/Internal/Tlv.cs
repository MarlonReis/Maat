using System;
using System.Collections.Generic;
using System.Globalization;

namespace MaatLib.Finance.Internal
{
    /// <summary>Leitura e escrita de campos TLV do padrão EMV: ID com 2 dígitos, tamanho com 2 dígitos e valor.</summary>
    internal static class Tlv
    {
        /// <summary>Lê os campos; nulo quando o texto está vazio ou malformado.</summary>
        internal static IReadOnlyList<KeyValuePair<string, string>>? Read(string text)
        {
            var fields = new List<KeyValuePair<string, string>>();
            var position = 0;
            while (position < text.Length)
            {
                if (text.Length - position < 4 || !Chars.AreDigits(text.Substring(position, 4), 4))
                {
                    return null;
                }

                var length = int.Parse(text.Substring(position + 2, 2), NumberStyles.None, CultureInfo.InvariantCulture);
                if (text.Length - position - 4 < length)
                {
                    return null;
                }

                fields.Add(new KeyValuePair<string, string>(text.Substring(position, 2), text.Substring(position + 4, length)));
                position += 4 + length;
            }

            return fields.Count == 0 ? null : fields;
        }

        internal static string? Find(IReadOnlyList<KeyValuePair<string, string>> fields, string id)
        {
            foreach (var field in fields)
            {
                if (string.Equals(field.Key, id, StringComparison.Ordinal))
                {
                    return field.Value;
                }
            }

            return null;
        }

        internal static string Field(string id, string value) => id + value.Length.ToString("00", CultureInfo.InvariantCulture) + value;
    }
}
