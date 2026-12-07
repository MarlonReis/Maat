using System;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.Mte
{
    /// <summary>Turno de trabalho: início e fim com data e hora, com fim depois do início e no máximo 24 horas.</summary>
    /// <remarks>
    /// Um turno que cruza a meia-noite tem o fim no dia seguinte. A jornada do dia é a soma dos turnos que começam nele (o intervalo intrajornada
    /// é o espaço entre dois turnos do mesmo dia).
    /// </remarks>
    /// <example>
    /// <code>
    /// WorkShift shift = WorkShift.Create(new DateTime(2026, 3, 2, 22, 0, 0), new DateTime(2026, 3, 3, 5, 0, 0)).Value;
    /// TimeSpan duration = shift.Duration; // 7 horas
    /// </code>
    /// </example>
    public sealed class WorkShift
    {
        private WorkShift(DateTime start, DateTime end)
        {
            Start = start;
            End = end;
        }

        /// <summary>Início do turno.</summary>
        public DateTime Start { get; }

        /// <summary>Fim do turno.</summary>
        public DateTime End { get; }

        /// <summary>Duração do turno no relógio.</summary>
        public TimeSpan Duration => End - Start;

        /// <summary>Cria o turno.</summary>
        /// <param name="start">Início.</param>
        /// <param name="end">Fim.</param>
        /// <returns>Sucesso com o turno, ou falha <see cref="CltErrorCodes.Shift"/> quando o fim não é posterior ao início ou o turno passa de 24 horas.</returns>
        public static Result<WorkShift> Create(DateTime start, DateTime end) =>
            end > start && end - start <= TimeSpan.FromDays(1)
                ? Result.Success(new WorkShift(start, end))
                : Fail.With<WorkShift>(CltErrorCodes.Shift, LaborMessages.ShiftCreate, start, end);
    }
}
