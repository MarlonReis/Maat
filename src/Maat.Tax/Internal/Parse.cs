using System;
using System.Globalization;

namespace MaatLib.Tax.Internal
{
    /// <summary>Conversões invariantes dos campos das tabelas CSV (datas <c>yyyy-MM-dd</c> e decimais com ponto).</summary>
    /// <remarks>Uma tabela malformada é erro de configuração do provedor: a conversão lança <see cref="FormatException"/>.</remarks>
    internal static class Parse
    {
        internal static DateTime Date(string text) => DateTime.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);

        internal static DateTime? OptionalDate(string text) => text.Length == 0 ? (DateTime?)null : Date(text);

        internal static decimal Decimal(string text) => decimal.Parse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);

        internal static decimal? OptionalDecimal(string text) => text.Length == 0 ? (decimal?)null : Decimal(text);

        internal static string Column(CsvRow row, string column) => row.Table.Rows[row.Index][row.Table.IndexOf(column)];
    }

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

        internal string this[string column] => Parse.Column(this, column);
    }
}
