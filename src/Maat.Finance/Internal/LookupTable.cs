using System;
using System.Collections.Generic;
using MaatLib.Tables;

namespace MaatLib.Finance.Internal
{
    /// <summary>Tabela carregada uma vez, sob demanda e de forma thread-safe, a partir de um <see cref="ITableProvider"/>.</summary>
    internal sealed class LookupTable<TItem>
    {
        private readonly Lazy<Result<Dictionary<string, TItem>>> items;

        internal LookupTable(ITableProvider provider, string name, Func<CsvRow, string> key, Func<CsvRow, TItem> map) =>
            items = new Lazy<Result<Dictionary<string, TItem>>>(() => Read(provider, name, key, map));

        internal Result<TItem> Find(string key, Func<Result<TItem>> notFound) =>
            items.Value.Bind(dictionary => dictionary.TryGetValue(key, out var item) ? Result.Success(item) : notFound());

        // Método próprio, e não lambda dentro da lambda do Lazy, para não gerar o ramo do delegate em cache, que nunca se repete.
        private static Result<Dictionary<string, TItem>> Read(ITableProvider provider, string name, Func<CsvRow, string> key, Func<CsvRow, TItem> map) =>
            provider.GetTable(name).Map(table => Load(table, key, map));

        private static Dictionary<string, TItem> Load(CsvTable table, Func<CsvRow, string> key, Func<CsvRow, TItem> map)
        {
            var dictionary = new Dictionary<string, TItem>(StringComparer.Ordinal);
            for (var index = 0; index < table.Rows.Count; index++)
            {
                var row = new CsvRow(table, index);
                dictionary[key(row)] = map(row);
            }

            return dictionary;
        }
    }
}
