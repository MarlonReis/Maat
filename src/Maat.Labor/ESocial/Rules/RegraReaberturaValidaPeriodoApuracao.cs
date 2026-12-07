using System;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial.Rules
{
    /// <summary>REGRA_REABERTURA_VALIDA_PERIODO_APURACAO: A reabertura (S-1298) só pode ser enviada para período fechado.</summary>
    /// <remarks>Leiaute S-1.3 do eSocial, regra REGRA_REABERTURA_VALIDA_PERIODO_APURACAO (Reabertura (S-1298) de um período que não está fechado). Código de erro <see cref="ESocialErrorCodes.RegraReaberturaValidaPeriodoApuracao"/>.</remarks>
    /// <example>
    /// <code>
    /// var sequence = new ESocialEventSequence(new IESocialEventRule[] { new RegraReaberturaValidaPeriodoApuracao() });
    /// </code>
    /// </example>
    public sealed class RegraReaberturaValidaPeriodoApuracao : OfficialESocialRule
    {
        /// <summary>Cria a regra.</summary>
        public RegraReaberturaValidaPeriodoApuracao()
            : base(ESocialErrorCodes.RegraReaberturaValidaPeriodoApuracao, () => LaborMessages.RegraReaberturaValidaPeriodoApuracao)
        {
        }

        private protected override bool Check(ESocialEvent current, ESocialHistory history) =>
            !current.Is("S-1298") || (current.Period is DateTime period && history.IsClosed(period));
    }
}
