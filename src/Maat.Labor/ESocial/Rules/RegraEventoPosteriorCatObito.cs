using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial.Rules
{
    /// <summary>REGRA_EVENTO_POSTERIOR_CAT_OBITO: Depois da CAT com óbito, só o desligamento (S-2299) e a exclusão (S-3000) podem ter data posterior à do óbito.</summary>
    /// <remarks>Leiaute S-1.3 do eSocial, regra REGRA_EVENTO_POSTERIOR_CAT_OBITO (Evento posterior à data do óbito informada na CAT (S-2210)). Código de erro <see cref="ESocialErrorCodes.RegraEventoPosteriorCatObito"/>.</remarks>
    /// <example>
    /// <code>
    /// var sequence = new ESocialEventSequence(new IESocialEventRule[] { new RegraEventoPosteriorCatObito() });
    /// </code>
    /// </example>
    public sealed class RegraEventoPosteriorCatObito : OfficialESocialRule
    {
        /// <summary>Cria a regra.</summary>
        public RegraEventoPosteriorCatObito()
            : base(ESocialErrorCodes.RegraEventoPosteriorCatObito, () => LaborMessages.RegraEventoPosteriorCatObito)
        {
        }

        private protected override bool Check(ESocialEvent current, ESocialHistory history) =>
            current.Is("S-2299", "S-3000") || !(current.WorkerCpf is string cpf) || !history.TryGetDeath(cpf, out var death) || !(current.Date > death);
    }
}
