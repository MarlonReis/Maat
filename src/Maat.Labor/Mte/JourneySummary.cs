using System;

namespace MaatLib.Labor.Mte
{
    /// <summary>Resumo de uma jornada conferida por <see cref="WorkJourney.Check(System.Collections.Generic.IEnumerable{WorkShift})"/>.</summary>
    /// <remarks>CLT, arts. 58, 59 e 73.</remarks>
    /// <example>
    /// <code>
    /// JourneySummary summary = WorkJourney.Check(shifts).Value;
    /// TimeSpan overtime = summary.Overtime;
    /// </code>
    /// </example>
    public sealed class JourneySummary
    {
        internal JourneySummary(TimeSpan total, TimeSpan overtime, TimeSpan night)
        {
            Total = total;
            Overtime = overtime;
            Night = night;
        }

        /// <summary>Tempo total trabalhado, no relógio.</summary>
        public TimeSpan Total { get; }

        /// <summary>Horas extras: o que passa de 8 horas em cada dia.</summary>
        public TimeSpan Overtime { get; }

        /// <summary>Tempo noturno urbano convertido em horas de 52 min 30 s.</summary>
        public TimeSpan Night { get; }
    }
}
