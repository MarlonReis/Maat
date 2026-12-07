using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial.Rules
{
    /// <summary>REGRA_EXISTE_INFO_EMPREGADOR: Todo evento, exceto o próprio S-1000, exige o S-1000 aceito antes.</summary>
    /// <remarks>Leiaute S-1.3 do eSocial, regra REGRA_EXISTE_INFO_EMPREGADOR (Evento enviado antes do S-1000 (informações do empregador)). Código de erro <see cref="ESocialErrorCodes.RegraExisteInfoEmpregador"/>.</remarks>
    /// <example>
    /// <code>
    /// var sequence = new ESocialEventSequence(new IESocialEventRule[] { new RegraExisteInfoEmpregador() });
    /// </code>
    /// </example>
    public sealed class RegraExisteInfoEmpregador : OfficialESocialRule
    {
        /// <summary>Cria a regra.</summary>
        public RegraExisteInfoEmpregador()
            : base(ESocialErrorCodes.RegraExisteInfoEmpregador, () => LaborMessages.RegraExisteInfoEmpregador)
        {
        }

        private protected override bool Check(ESocialEvent current, ESocialHistory history) =>
            current.Is("S-1000") || history.HasEmployer;
    }
}
