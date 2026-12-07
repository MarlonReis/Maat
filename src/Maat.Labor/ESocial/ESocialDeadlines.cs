using System;
using MaatLib.Brazil;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial
{
    /// <summary>Prazos de envio dos eventos do eSocial.</summary>
    /// <remarks>
    /// Manual de Orientação do eSocial (MOS), S-1.3: admissão (S-2200) até o dia anterior ao início da prestação do serviço; eventos periódicos
    /// (S-1200 a S-1299) até o dia 15 do mês seguinte ao do período de apuração, antecipado para o dia útil anterior quando não houver expediente
    /// bancário; CAT (S-2210) até o primeiro dia útil seguinte ao do acidente e, em caso de óbito, imediatamente (Lei 8.213/1991, art. 22);
    /// monitoramento da saúde (S-2220) e condições ambientais (S-2240) até o dia 15 do mês seguinte ao do exame ou do início da condição.
    /// </remarks>
    /// <example>
    /// <code>
    /// DateTime due = ESocialDeadlines.Periodic(new DateTime(2026, 11, 1)); // 15/12/2026
    /// </code>
    /// </example>
    public static class ESocialDeadlines
    {
        /// <summary>Prazo da admissão (S-2200).</summary>
        /// <param name="start">Data de início da prestação do serviço.</param>
        /// <returns>O dia anterior ao início.</returns>
        public static DateTime Admission(DateTime start) => start.Date.AddDays(-1);

        /// <summary>Prazo dos eventos periódicos com o calendário nacional.</summary>
        /// <param name="period">Data dentro do mês de apuração.</param>
        /// <returns>Dia 15 do mês seguinte, ou o dia útil anterior.</returns>
        public static DateTime Periodic(DateTime period) => Periodic(period, BusinessCalendar.National);

        /// <summary>Prazo dos eventos periódicos com o calendário informado.</summary>
        /// <param name="period">Data dentro do mês de apuração.</param>
        /// <param name="calendar">Calendário de dias úteis.</param>
        /// <returns>Dia 15 do mês seguinte, ou o dia útil anterior.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="calendar"/> é nulo.</exception>
        public static DateTime Periodic(DateTime period, BusinessCalendar calendar) =>
            Deadline.OnOrBefore(Deadline.FifteenthOfNextMonth(period), Guard.NotNull(calendar, nameof(calendar)));

        /// <summary>Prazo da CAT (S-2210) com o calendário nacional.</summary>
        /// <param name="accident">Data do acidente.</param>
        /// <param name="death">Indica acidente com óbito.</param>
        /// <returns>O próprio dia do acidente, com óbito, ou o primeiro dia útil seguinte.</returns>
        public static DateTime Cat(DateTime accident, bool death) => Cat(accident, death, BusinessCalendar.National);

        /// <summary>Prazo da CAT (S-2210) com o calendário informado.</summary>
        /// <param name="accident">Data do acidente.</param>
        /// <param name="death">Indica acidente com óbito.</param>
        /// <param name="calendar">Calendário de dias úteis.</param>
        /// <returns>O próprio dia do acidente, com óbito, ou o primeiro dia útil seguinte.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="calendar"/> é nulo.</exception>
        public static DateTime Cat(DateTime accident, bool death, BusinessCalendar calendar)
        {
            Guard.NotNull(calendar, nameof(calendar));
            return death ? accident.Date : calendar.AddBusinessDays(accident, 1);
        }

        /// <summary>Prazo do monitoramento da saúde (S-2220) e das condições ambientais (S-2240).</summary>
        /// <param name="date">Data do exame (S-2220) ou do início da condição (S-2240).</param>
        /// <returns>Dia 15 do mês seguinte.</returns>
        public static DateTime OccupationalHealth(DateTime date) => Deadline.FifteenthOfNextMonth(date);
    }
}
