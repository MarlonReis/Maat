using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial.Rules
{
    /// <summary>REGRA_EXISTE_EVENTO_DESLIGAMENTO: A reintegração (S-2298) exige desligamento (S-2299) vigente do CPF.</summary>
    /// <remarks>Leiaute S-1.3 do eSocial, regra REGRA_EXISTE_EVENTO_DESLIGAMENTO (Reintegração (S-2298) sem desligamento (S-2299) anterior). Código de erro <see cref="ESocialErrorCodes.RegraExisteEventoDesligamento"/>.</remarks>
    /// <example>
    /// <code>
    /// var sequence = new ESocialEventSequence(new IESocialEventRule[] { new RegraExisteEventoDesligamento() });
    /// </code>
    /// </example>
    public sealed class RegraExisteEventoDesligamento : OfficialESocialRule
    {
        /// <summary>Cria a regra.</summary>
        public RegraExisteEventoDesligamento()
            : base(ESocialErrorCodes.RegraExisteEventoDesligamento, () => LaborMessages.RegraExisteEventoDesligamento)
        {
        }

        private protected override bool Check(ESocialEvent current, ESocialHistory history) =>
            !current.Is("S-2298") || (current.WorkerCpf is string cpf && history.TryGetTermination(cpf, out _));
    }
}
