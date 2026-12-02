using System;
using System.Collections.Generic;
using MaatLib.Tables;

namespace MaatLib.Identity.Internal
{
    /// <summary>Tabela carregada uma vez, sob demanda e de forma thread-safe, a partir de um <see cref="ITableProvider"/>.</summary>
    internal sealed class LookupTable<TItem>
    {
        private readonly Lazy<Result<Dictionary<string, TItem>>> items;

        internal LookupTable(ITableProvider provider, string name, string keyColumn, Func<CsvTable, IReadOnlyList<string>, TItem> map) =>
            items = new Lazy<Result<Dictionary<string, TItem>>>(() => Load(provider.GetTable(name), keyColumn, map));

        internal Result<TItem> Find(string key, Func<Result<TItem>> notFound) =>
            items.Value.Bind(dictionary => dictionary.TryGetValue(key, out var item) ? Result.Success(item) : notFound());

        private static Result<Dictionary<string, TItem>> Load(Result<CsvTable> source, string keyColumn, Func<CsvTable, IReadOnlyList<string>, TItem> map) =>
            source.Map(table =>
            {
                var key = table.IndexOf(keyColumn);
                var dictionary = new Dictionary<string, TItem>(StringComparer.Ordinal);
                foreach (var row in table.Rows)
                {
                    dictionary[row[key]] = map(table, row);
                }

                return dictionary;
            });
    }
}
