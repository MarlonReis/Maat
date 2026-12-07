using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial.Rules
{
    /// <summary>REGRA_VALIDA_ID_EVENTO: O tipo e o número de inscrição do Id devem ser os do Id do S-1000 aceito.</summary>
    /// <remarks>Leiaute S-1.3 do eSocial, regra REGRA_VALIDA_ID_EVENTO (Id do evento com inscrição diferente da do empregador do S-1000). Código de erro <see cref="ESocialErrorCodes.RegraValidaIdEvento"/>.</remarks>
    /// <example>
    /// <code>
    /// var sequence = new ESocialEventSequence(new IESocialEventRule[] { new RegraValidaIdEvento() });
    /// </code>
    /// </example>
    public sealed class RegraValidaIdEvento : OfficialESocialRule
    {
        /// <summary>Cria a regra.</summary>
        public RegraValidaIdEvento()
            : base(ESocialErrorCodes.RegraValidaIdEvento, () => LaborMessages.RegraValidaIdEvento)
        {
        }

        private protected override bool Check(ESocialEvent current, ESocialHistory history) =>
            !(current.Id is ESocialEventId id) || !(history.EmployerId is ESocialEventId employer) || (id.InscriptionType == employer.InscriptionType && id.Inscription == employer.Inscription);
    }
}
