using System;
using MaatLib.Brazil;

namespace MaatLib.Labor.Internal
{
    /// <summary>Ajustes de prazo do módulo.</summary>
    internal static class Deadline
    {
        /// <summary>Devolve a própria data, quando útil, ou o dia útil anterior (vencimento antecipado).</summary>
        internal static DateTime OnOrBefore(DateTime date, BusinessCalendar calendar) =>
            calendar.AddBusinessDays(date.AddDays(1), -1);

        /// <summary>Dia 15 do mês seguinte ao da data.</summary>
        internal static DateTime FifteenthOfNextMonth(DateTime date) => new DateTime(date.Year, date.Month, 15).AddMonths(1);
    }
}
