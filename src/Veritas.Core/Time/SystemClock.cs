using System;

namespace VeritasLib.Time
{
    /// <summary><see cref="IClock"/> que lê o relógio do sistema operacional.</summary>
    public sealed class SystemClock : IClock
    {
        private SystemClock()
        {
        }

        /// <summary>A instância única, sem estado.</summary>
        public static SystemClock Instance { get; } = new SystemClock();

        /// <summary>Data local atual (<see cref="DateTime.Today"/>).</summary>
        public DateTime Today => DateTime.Today;

        /// <summary>Data e hora locais atuais (<see cref="DateTimeOffset.Now"/>).</summary>
        public DateTimeOffset Now => DateTimeOffset.Now;
    }
}
