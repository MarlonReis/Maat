namespace MaatLib.Finance.Internal
{
    /// <summary>Linha de uma tabela CSV, com acesso às colunas pelo nome.</summary>
    internal readonly struct CsvRow
    {
        internal CsvRow(Tables.CsvTable table, int index)
        {
            Table = table;
            Index = index;
        }

        internal Tables.CsvTable Table { get; }

        internal int Index { get; }

        internal string this[string column] => Table.Rows[Index][Table.IndexOf(column)];
    }
}
