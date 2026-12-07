using System;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial.Rules
{
    /// <summary>REGRA_VALIDA_FECHAMENTO_FOPAG: O fechamento (S-1299) não pode ser enviado para período já fechado.</summary>
    /// <remarks>Leiaute S-1.3 do eSocial, regra REGRA_VALIDA_FECHAMENTO_FOPAG (Fechamento (S-1299) de um período já fechado). Código de erro <see cref="ESocialErrorCodes.RegraValidaFechamentoFopag"/>.</remarks>
    /// <example>
    /// <code>
    /// var sequence = new ESocialEventSequence(new IESocialEventRule[] { new RegraValidaFechamentoFopag() });
    /// </code>
    /// </example>
    public sealed class RegraValidaFechamentoFopag : OfficialESocialRule
    {
        /// <summary>Cria a regra.</summary>
        public RegraValidaFechamentoFopag()
            : base(ESocialErrorCodes.RegraValidaFechamentoFopag, () => LaborMessages.RegraValidaFechamentoFopag)
        {
        }

        private protected override bool Check(ESocialEvent current, ESocialHistory history) =>
            !current.Is("S-1299") || !(current.Period is DateTime period) || !history.IsClosed(period);
    }
}
