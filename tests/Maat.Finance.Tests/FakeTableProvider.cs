using System;
using System.Collections.Generic;
using MaatLib.Tables;

namespace MaatLib.Finance.Tests
{
    /// <summary>Provedor de tabelas escrito à mão: devolve uma tabela pelo nome, ou a falha do Core para os demais nomes.</summary>
    public sealed class FakeTableProvider : ITableProvider
    {
        private readonly string name;
        private readonly string content;

        public FakeTableProvider(string name, string content)
        {
            this.name = name;
            this.content = content;
        }

        public int Calls { get; private set; }

        public Result<CsvTable> GetTable(string name)
        {
            Calls++;
            return name == this.name ? EmbeddedCsvReader.Parse(content) : Result.Failure<CsvTable>("TEST.MISSING", "Tabela " + name + " ausente.");
        }
    }

    /// <summary>Provedor com várias tabelas em memória; conta as leituras de cada uma.</summary>
    public sealed class MapTableProvider : ITableProvider
    {
        private readonly Dictionary<string, string> tables = new Dictionary<string, string>(StringComparer.Ordinal);

        public Dictionary<string, int> Calls { get; } = new Dictionary<string, int>(StringComparer.Ordinal);

        public MapTableProvider With(string name, string content)
        {
            tables[name] = content;
            return this;
        }

        public Result<CsvTable> GetTable(string name)
        {
            Calls[name] = Calls.TryGetValue(name, out var count) ? count + 1 : 1;
            return tables.TryGetValue(name, out var content)
                ? EmbeddedCsvReader.Parse(content)
                : Result.Failure<CsvTable>("TEST.MISSING", "Tabela " + name + " ausente.");
        }
    }
}
