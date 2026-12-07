using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial.Rules
{
    /// <summary>REGRA_EXISTE_VINCULO: Alteração cadastral (S-2205), alteração contratual (S-2206), afastamento (S-2230) e desligamento (S-2299) exigem a admissão (S-2200) do CPF.</summary>
    /// <remarks>Leiaute S-1.3 do eSocial, regra REGRA_EXISTE_VINCULO (Evento do vínculo sem a admissão (S-2200) do trabalhador). Código de erro <see cref="ESocialErrorCodes.RegraExisteVinculo"/>.</remarks>
    /// <example>
    /// <code>
    /// var sequence = new ESocialEventSequence(new IESocialEventRule[] { new RegraExisteVinculo() });
    /// </code>
    /// </example>
    public sealed class RegraExisteVinculo : OfficialESocialRule
    {
        private static readonly string[] BondEvents = { "S-2205", "S-2206", "S-2230", "S-2299" };

        /// <summary>Cria a regra.</summary>
        public RegraExisteVinculo()
            : base(ESocialErrorCodes.RegraExisteVinculo, () => LaborMessages.RegraExisteVinculo)
        {
        }

        private protected override bool Check(ESocialEvent current, ESocialHistory history) =>
            !current.Is(BondEvents) || (current.WorkerCpf is string cpf && history.IsAdmitted(cpf));
    }
}
