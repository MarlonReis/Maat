using System;
using System.Collections.Generic;
using System.Linq;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.Mte
{
    /// <summary>Conferência da jornada CLT: 8 horas por dia, 44 horas por semana, até 2 horas extras por dia e 11 horas entre jornadas.</summary>
    /// <remarks>
    /// CF, art. 7º, XIII (8 horas diárias e 44 semanais); CLT, art. 59 (até 2 horas extras por dia); CLT, art. 66 (11 horas consecutivas entre
    /// duas jornadas); CLT, art. 73 (hora noturna). A jornada de um dia é a soma dos turnos que começam nele; a semana vai de segunda a domingo;
    /// as horas normais da semana são as horas de cada dia até 8. Acordos de compensação e escalas especiais (12x36) ficam a cargo do ERP.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;JourneySummary&gt; result = WorkJourney.Check(shifts);
    /// </code>
    /// </example>
    public static class WorkJourney
    {
        /// <summary>Jornada diária normal.</summary>
        public static readonly TimeSpan DailyHours = TimeSpan.FromHours(8);

        /// <summary>Limite de horas extras por dia.</summary>
        public static readonly TimeSpan DailyOvertime = TimeSpan.FromHours(2);

        /// <summary>Jornada semanal normal.</summary>
        public static readonly TimeSpan WeeklyHours = TimeSpan.FromHours(44);

        /// <summary>Descanso mínimo entre duas jornadas.</summary>
        public static readonly TimeSpan MinimumRest = TimeSpan.FromHours(11);

        /// <summary>Confere os turnos e resume a jornada.</summary>
        /// <param name="shifts">Turnos, em qualquer ordem.</param>
        /// <returns>
        /// Sucesso com o resumo; ou falha com todos os erros encontrados: <see cref="CltErrorCodes.Shift"/> (turnos sobrepostos),
        /// <see cref="CltErrorCodes.DailyLimit"/>, <see cref="CltErrorCodes.WeeklyLimit"/> e <see cref="CltErrorCodes.RestBetweenShifts"/>.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="shifts"/> é nulo ou tem turno nulo.</exception>
        public static Result<JourneySummary> Check(IEnumerable<WorkShift> shifts)
        {
            var ordered = Guard.NotNull(shifts, nameof(shifts)).Select(shift => Guard.NotNull(shift, nameof(shifts))).OrderBy(shift => shift.Start).ToList();
            var errors = new List<Error>();
            for (var index = 1; index < ordered.Count; index++)
            {
                if (ordered[index].Start < ordered[index - 1].End)
                {
                    errors.Add(new Error(CltErrorCodes.Shift, LaborMessages.Format(LaborMessages.ShiftOverlapCreate, ordered[index].Start)));
                }
            }

            var days = ordered.GroupBy(shift => shift.Start.Date).Select(day => new Day(day.Key, day.ToList())).ToList();
            foreach (var day in days.Where(day => day.Total > DailyHours + DailyOvertime))
            {
                errors.Add(new Error(CltErrorCodes.DailyLimit, LaborMessages.Format(LaborMessages.DailyLimitCreate, day.Date, day.Total.TotalHours)));
            }

            for (var index = 1; index < days.Count; index++)
            {
                var rest = days[index].First - days[index - 1].Last;
                if (rest < MinimumRest)
                {
                    errors.Add(new Error(CltErrorCodes.RestBetweenShifts, LaborMessages.Format(LaborMessages.RestCreate, days[index].Date, rest.TotalHours)));
                }
            }

            foreach (var week in days.GroupBy(day => day.Date.AddDays(-(((int)day.Date.DayOfWeek + 6) % 7))))
            {
                var regular = TimeSpan.FromTicks(week.Sum(day => Math.Min(day.Total.Ticks, DailyHours.Ticks)));
                if (regular > WeeklyHours)
                {
                    errors.Add(new Error(CltErrorCodes.WeeklyLimit, LaborMessages.Format(LaborMessages.WeeklyLimitCreate, week.Key, regular.TotalHours)));
                }
            }

            return errors.Count > 0
                ? Result.Failure<JourneySummary>(new ErrorCollection(errors))
                : Result.Success(new JourneySummary(
                    TimeSpan.FromTicks(days.Sum(day => day.Total.Ticks)),
                    TimeSpan.FromTicks(days.Sum(day => Math.Max(0L, (day.Total - DailyHours).Ticks))),
                    TimeSpan.FromTicks(ordered.Sum(shift => NightWork.ReducedHours(shift).Ticks))));
        }

        private sealed class Day
        {
            internal Day(DateTime date, IReadOnlyList<WorkShift> shifts)
            {
                Date = date;
                Total = TimeSpan.FromTicks(shifts.Sum(shift => shift.Duration.Ticks));
                First = shifts[0].Start;
                Last = shifts.Max(shift => shift.End);
            }

            internal DateTime Date { get; }

            internal TimeSpan Total { get; }

            internal DateTime First { get; }

            internal DateTime Last { get; }
        }
    }
}
