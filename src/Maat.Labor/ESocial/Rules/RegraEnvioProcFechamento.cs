using System;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial.Rules
{
    /// <summary>REGRA_ENVIO_PROC_FECHAMENTO: Eventos periódicos (S-1200 a S-1280) não podem ser enviados para período fechado pelo S-1299 e não reaberto pelo S-1298.</summary>
    /// <remarks>Leiaute S-1.3 do eSocial, regra REGRA_ENVIO_PROC_FECHAMENTO (Evento periódico de um período já fechado (S-1299) e não reaberto (S-1298)). Código de erro <see cref="ESocialErrorCodes.RegraEnvioProcFechamento"/>.</remarks>
    /// <example>
    /// <code>
    /// var sequence = new ESocialEventSequence(new IESocialEventRule[] { new RegraEnvioProcFechamento() });
    /// </code>
    /// </example>
    public sealed class RegraEnvioProcFechamento : OfficialESocialRule
    {
        private static readonly string[] PeriodicEvents = { "S-1200", "S-1202", "S-1207", "S-1210", "S-1260", "S-1270", "S-1280" };

        /// <summary>Cria a regra.</summary>
        public RegraEnvioProcFechamento()
            : base(ESocialErrorCodes.RegraEnvioProcFechamento, () => LaborMessages.RegraEnvioProcFechamento)
        {
        }

        private protected override bool Check(ESocialEvent current, ESocialHistory history) =>
            !current.Is(PeriodicEvents) || !(current.Period is DateTime period) || !history.IsClosed(period);
    }
}
