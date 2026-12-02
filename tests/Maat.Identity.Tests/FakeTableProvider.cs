using MaatLib.Tables;

namespace MaatLib.Identity.Tests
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
}
