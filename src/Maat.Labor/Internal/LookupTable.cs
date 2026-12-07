using System;
using System.Collections.Generic;
using System.Linq;
using MaatLib.Tables;
using MaatLib.Time;

namespace MaatLib.Labor.Internal
{
    /// <summary>Tabela carregada uma vez, sob demanda e de forma thread-safe, a partir de um <see cref="ITableProvider"/>.</summary>
    internal sealed class LookupTable<TItem>
    {
        private readonly Lazy<Result<Dictionary<string, TItem>>> items;

        internal LookupTable(ITableProvider provider, string name, string keyColumn, Func<CsvRow, TItem> map) =>
            items = new Lazy<Result<Dictionary<string, TItem>>>(() => Read(provider, name, keyColumn, map));

        internal Result<TItem> Find(string key, Func<Result<TItem>> notFound) =>
            items.Value.Bind(dictionary => dictionary.TryGetValue(key, out var item) ? Result.Success(item) : notFound());

        // Método próprio, e não lambda dentro da lambda do Lazy, para não gerar o ramo do delegate em cache, que nunca se repete.
        private static Result<Dictionary<string, TItem>> Read(ITableProvider provider, string name, string keyColumn, Func<CsvRow, TItem> map) =>
            provider.GetTable(name).Map(table => Load(table, keyColumn, map));

        private static Dictionary<string, TItem> Load(CsvTable table, string keyColumn, Func<CsvRow, TItem> map)
        {
            var dictionary = new Dictionary<string, TItem>(StringComparer.Ordinal);
            for (var index = 0; index < table.Rows.Count; index++)
            {
                var row = new CsvRow(table, index);
                dictionary[row[keyColumn]] = map(row);
            }

            return dictionary;
        }
    }

    /// <summary>
    /// Tabela com vigência (colunas <c>inicio</c> e <c>fim</c>), carregada uma vez em um <see cref="VersionedTable{TKey, TValue}"/>.
    /// As linhas com a mesma chave e a mesma vigência formam um único item (por exemplo, as faixas de uma tabela progressiva).
    /// </summary>
    internal sealed class VersionedLookup<TItem>
    {
        private readonly Lazy<Result<VersionedTable<string, TItem>>> items;

        internal VersionedLookup(ITableProvider provider, string name, Func<CsvRow, string> key, Func<IReadOnlyList<CsvRow>, TItem> map) =>
            items = new Lazy<Result<VersionedTable<string, TItem>>>(() => Read(provider, name, key, map));

        internal Result<TItem> Find(string key, DateTime date, Func<Result<TItem>> notFound) =>
            items.Value.Bind(table => table.Get(key, date).TryGetValue(out var item) ? Result.Success(item) : notFound());

        private static Result<VersionedTable<string, TItem>> Read(ITableProvider provider, string name, Func<CsvRow, string> key, Func<IReadOnlyList<CsvRow>, TItem> map) =>
            provider.GetTable(name).Map(table => Load(table, key, map));

        private static VersionedTable<string, TItem> Load(CsvTable table, Func<CsvRow, string> key, Func<IReadOnlyList<CsvRow>, TItem> map)
        {
            var rows = Enumerable.Range(0, table.Rows.Count).Select(index => new CsvRow(table, index));
            var entries = rows
                .GroupBy(row => (Key: key(row), Start: row["inicio"], End: row["fim"]))
                .Select(group => new VersionedEntry<string, TItem>(
                    group.Key.Key,
                    new Validity(Parse.Date(group.Key.Start), Parse.OptionalDate(group.Key.End)),
                    map(group.ToList())));
            return new VersionedTable<string, TItem>(entries, StringComparer.Ordinal);
        }
    }
}
