using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial.Rules
{
    /// <summary>REGRA_VINCULO_ATIVO_NA_DTEVENTO: Alteração cadastral, alteração contratual, afastamento e desligamento não podem ter data posterior ao desligamento vigente do CPF.</summary>
    /// <remarks>Leiaute S-1.3 do eSocial, regra REGRA_VINCULO_ATIVO_NA_DTEVENTO (Vínculo desligado (S-2299) antes da data do evento). Código de erro <see cref="ESocialErrorCodes.RegraVinculoAtivoNaDtevento"/>.</remarks>
    /// <example>
    /// <code>
    /// var sequence = new ESocialEventSequence(new IESocialEventRule[] { new RegraVinculoAtivoNaDtevento() });
    /// </code>
    /// </example>
    public sealed class RegraVinculoAtivoNaDtevento : OfficialESocialRule
    {
        private static readonly string[] BondEvents = { "S-2205", "S-2206", "S-2230", "S-2299" };

        /// <summary>Cria a regra.</summary>
        public RegraVinculoAtivoNaDtevento()
            : base(ESocialErrorCodes.RegraVinculoAtivoNaDtevento, () => LaborMessages.RegraVinculoAtivoNaDtevento)
        {
        }

        private protected override bool Check(ESocialEvent current, ESocialHistory history) =>
            !current.Is(BondEvents) || !(current.WorkerCpf is string cpf) || !history.TryGetTermination(cpf, out var end) || !(current.Date > end);
    }
}
