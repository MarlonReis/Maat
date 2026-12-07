using System;
using MaatLib.Labor.Internal;
using MaatLib.Time;

namespace MaatLib.Labor.ESocial.Rules
{
    /// <summary>REGRA_VALIDA_PERIODO_APURACAO: O período de apuração dos eventos periódicos não pode ser futuro nem anterior ao mês do início das informações do empregador.</summary>
    /// <remarks>Leiaute S-1.3 do eSocial, regra REGRA_VALIDA_PERIODO_APURACAO (Período de apuração futuro ou anterior ao início das informações do empregador). Código de erro <see cref="ESocialErrorCodes.RegraValidaPeriodoApuracao"/>.</remarks>
    /// <example>
    /// <code>
    /// var sequence = new ESocialEventSequence(new IESocialEventRule[] { new RegraValidaPeriodoApuracao(SystemClock.Instance) });
    /// </code>
    /// </example>
    public sealed class RegraValidaPeriodoApuracao : OfficialESocialRule
    {
        private readonly IClock clock;

        /// <summary>Cria a regra com o relógio que dá a data de hoje.</summary>
        /// <param name="clock">Relógio.</param>
        /// <exception cref="ArgumentNullException"><paramref name="clock"/> é nulo.</exception>
        public RegraValidaPeriodoApuracao(IClock clock)
            : base(ESocialErrorCodes.RegraValidaPeriodoApuracao, () => LaborMessages.RegraValidaPeriodoApuracao) => this.clock = Guard.NotNull(clock, nameof(clock));

        private protected override bool Check(ESocialEvent current, ESocialHistory history) =>
            !(current.Period is DateTime period) || (period <= Month(clock.Today) && !(history.EmployerStart is DateTime start && period < Month(start)));

        private static DateTime Month(DateTime date) => new DateTime(date.Year, date.Month, 1);
    }
}
