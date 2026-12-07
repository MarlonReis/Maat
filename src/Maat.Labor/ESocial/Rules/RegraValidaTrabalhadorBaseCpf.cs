using MaatLib.Identity.ReceitaFederal;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial.Rules
{
    /// <summary>REGRA_VALIDA_TRABALHADOR_BASE_CPF: O CPF do trabalhador, quando informado, deve ser válido.</summary>
    /// <remarks>Leiaute S-1.3 do eSocial, regra REGRA_VALIDA_TRABALHADOR_BASE_CPF (CPF do trabalhador inválido). Código de erro <see cref="ESocialErrorCodes.RegraValidaTrabalhadorBaseCpf"/>.</remarks>
    /// <example>
    /// <code>
    /// var sequence = new ESocialEventSequence(new IESocialEventRule[] { new RegraValidaTrabalhadorBaseCpf() });
    /// </code>
    /// </example>
    public sealed class RegraValidaTrabalhadorBaseCpf : OfficialESocialRule
    {
        /// <summary>Cria a regra.</summary>
        public RegraValidaTrabalhadorBaseCpf()
            : base(ESocialErrorCodes.RegraValidaTrabalhadorBaseCpf, () => LaborMessages.RegraValidaTrabalhadorBaseCpf)
        {
        }

        private protected override bool Check(ESocialEvent current, ESocialHistory history) =>
            current.WorkerCpf is null || Cpf.IsValid(current.WorkerCpf);
    }
}
