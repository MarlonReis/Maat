using System;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.Mte
{
    /// <summary>Trabalho noturno: tempo no período noturno e conversão para a hora noturna reduzida de 52 minutos e 30 segundos.</summary>
    /// <remarks>
    /// CLT, art. 73, caput e §§ 1º e 2º: no trabalho urbano, das 22h às 5h, cada hora noturna tem 52 min 30 s, de modo que 7 horas de relógio
    /// valem 8 horas de trabalho. Lei 5.889/1973, art. 7º: no rural (21h às 5h na lavoura, 20h às 4h na pecuária) não há redução.
    /// </remarks>
    /// <example>
    /// <code>
    /// WorkShift shift = WorkShift.Create(new DateTime(2026, 3, 2, 22, 0, 0), new DateTime(2026, 3, 3, 5, 0, 0)).Value;
    /// TimeSpan paid = NightWork.ReducedHours(shift); // 8 horas
    /// </code>
    /// </example>
    public static class NightWork
    {
        /// <summary>Duração da hora noturna urbana: 52 minutos e 30 segundos.</summary>
        public static readonly TimeSpan ReducedHour = new TimeSpan(0, 52, 30);

        /// <summary>Tempo de relógio do turno dentro do período noturno do tipo de trabalho.</summary>
        /// <param name="shift">Turno.</param>
        /// <param name="kind">Tipo de trabalho noturno.</param>
        /// <returns>O tempo noturno de relógio.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="shift"/> é nulo.</exception>
        public static TimeSpan Hours(WorkShift shift, NightWorkKind kind)
        {
            Guard.NotNull(shift, nameof(shift));
            int startHour;
            int endHour;
            switch (kind)
            {
                case NightWorkKind.Agriculture:
                    startHour = 21;
                    endHour = 5;
                    break;
                case NightWorkKind.Livestock:
                    startHour = 20;
                    endHour = 4;
                    break;
                default:
                    startHour = 22;
                    endHour = 5;
                    break;
            }

            var total = TimeSpan.Zero;
            for (var day = shift.Start.Date.AddDays(-1); day <= shift.End.Date; day = day.AddDays(1))
            {
                var start = Math.Max(shift.Start.Ticks, day.AddHours(startHour).Ticks);
                var end = Math.Min(shift.End.Ticks, day.AddDays(1).AddHours(endHour).Ticks);
                total += TimeSpan.FromTicks(Math.Max(0L, end - start));
            }

            return total;
        }

        /// <summary>Converte o tempo noturno urbano do turno em horas de trabalho, com a hora de 52 min 30 s.</summary>
        /// <param name="shift">Turno.</param>
        /// <returns>O tempo noturno convertido (relógio × 60 / 52,5).</returns>
        /// <exception cref="ArgumentNullException"><paramref name="shift"/> é nulo.</exception>
        public static TimeSpan ReducedHours(WorkShift shift) => TimeSpan.FromTicks(Hours(shift, NightWorkKind.Urban).Ticks * 8 / 7);
    }
}
