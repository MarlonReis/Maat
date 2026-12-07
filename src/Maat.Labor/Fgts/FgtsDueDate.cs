using System;
using MaatLib.Brazil;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.Fgts
{
    /// <summary>Vencimento do recolhimento mensal do FGTS: dia 20 do mês seguinte no FGTS Digital (dia 7 antes dele).</summary>
    /// <remarks>
    /// Lei 8.036/1990, art. 15, na redação da Lei 14.438/2022, e Portaria MTE 240/2024: a partir da competência março de 2024 (FGTS Digital),
    /// o depósito vence no dia 20 do mês seguinte ao da competência; nas competências anteriores (GFIP/SEFIP), no dia 7. Quando o dia não é útil,
    /// o vencimento é antecipado para o dia útil anterior.
    /// </remarks>
    /// <example>
    /// <code>
    /// DateTime due = FgtsDueDate.For(new DateTime(2026, 11, 1)); // 18/12/2026 (o dia 20 é domingo)
    /// </code>
    /// </example>
    public static class FgtsDueDate
    {
        /// <summary>Primeira competência do FGTS Digital.</summary>
        public static readonly DateTime FgtsDigitalStart = new DateTime(2024, 3, 1);

        /// <summary>Calcula o vencimento com o calendário nacional.</summary>
        /// <param name="competence">Data dentro da competência.</param>
        /// <returns>O vencimento, sem hora.</returns>
        public static DateTime For(DateTime competence) => For(competence, BusinessCalendar.National);

        /// <summary>Calcula o vencimento com o calendário informado (feriados estaduais e municipais).</summary>
        /// <param name="competence">Data dentro da competência.</param>
        /// <param name="calendar">Calendário de dias úteis.</param>
        /// <returns>O vencimento, sem hora.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="calendar"/> é nulo.</exception>
        public static DateTime For(DateTime competence, BusinessCalendar calendar)
        {
            Guard.NotNull(calendar, nameof(calendar));
            var month = new DateTime(competence.Year, competence.Month, 1);
            var day = month < FgtsDigitalStart ? 7 : 20;
            return Deadline.OnOrBefore(month.AddMonths(1).AddDays(day - 1), calendar);
        }
    }
}
