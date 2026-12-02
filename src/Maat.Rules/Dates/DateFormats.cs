namespace MaatLib.Rules.Dates
{
    /// <summary>Formatos de data usuais nos leiautes brasileiros, para <c>IsDate</c> e <c>Converters.DateTime</c>.</summary>
    /// <remarks>Todos são lidos com <see cref="System.Globalization.CultureInfo.InvariantCulture"/> e de forma exata.</remarks>
    /// <example>
    /// <code>
    /// Maat.For(line).Field(x =&gt; x.IssueDate).IsDate(new[] { DateFormats.DayMonthYear, DateFormats.Compact }).Validate();
    /// </code>
    /// </example>
    public static class DateFormats
    {
        /// <summary><c>ddMMyyyy</c>, como <c>31012025</c>, comum no SPED e em arquivos de largura fixa.</summary>
        public const string Compact = "ddMMyyyy";

        /// <summary><c>dd/MM/yyyy</c>, como <c>31/01/2025</c>.</summary>
        public const string DayMonthYear = "dd/MM/yyyy";

        /// <summary><c>yyyy-MM-dd</c>, data ISO 8601, como <c>2025-01-31</c>.</summary>
        public const string IsoDate = "yyyy-MM-dd";

        /// <summary><c>yyyy-MM-ddTHH:mm:ss</c>, data e hora ISO 8601 sem fuso, como <c>2025-01-31T13:45:00</c>.</summary>
        public const string IsoDateTime = "yyyy-MM-ddTHH:mm:ss";

        /// <summary><c>yyyy-MM-ddTHH:mm:sszzz</c>, data e hora ISO 8601 com fuso, como <c>2025-01-31T13:45:00-03:00</c> (leiaute da NF-e).</summary>
        public const string IsoDateTimeOffset = "yyyy-MM-ddTHH:mm:sszzz";
    }
}
