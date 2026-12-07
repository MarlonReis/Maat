using System;
using MaatLib.Labor.Internal;
using MaatLib.Time;

namespace MaatLib.Labor.ESocial.Rules
{
    /// <summary>REGRA_VALIDA_DT_FUTURA: CAT (S-2210), monitoramento (S-2220) e condições ambientais (S-2240) não podem ter data posterior à de hoje.</summary>
    /// <remarks>Leiaute S-1.3 do eSocial, regra REGRA_VALIDA_DT_FUTURA (Data do evento posterior à data atual). Código de erro <see cref="ESocialErrorCodes.RegraValidaDtFutura"/>.</remarks>
    /// <example>
    /// <code>
    /// var sequence = new ESocialEventSequence(new IESocialEventRule[] { new RegraValidaDtFutura(SystemClock.Instance) });
    /// </code>
    /// </example>
    public sealed class RegraValidaDtFutura : OfficialESocialRule
    {
        private readonly IClock clock;

        /// <summary>Cria a regra com o relógio que dá a data de hoje.</summary>
        /// <param name="clock">Relógio.</param>
        /// <exception cref="ArgumentNullException"><paramref name="clock"/> é nulo.</exception>
        public RegraValidaDtFutura(IClock clock)
            : base(ESocialErrorCodes.RegraValidaDtFutura, () => LaborMessages.RegraValidaDtFutura) => this.clock = Guard.NotNull(clock, nameof(clock));

        private protected override bool Check(ESocialEvent current, ESocialHistory history) =>
            !current.Is("S-2210", "S-2220", "S-2240") || !(current.Date > clock.Today.Date);
    }
}
