using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial.Rules
{
    /// <summary>REGRA_CONTROLE_DUPLICIDADE: Um Id não pode ser recebido duas vezes.</summary>
    /// <remarks>Leiaute S-1.3 do eSocial, regra REGRA_CONTROLE_DUPLICIDADE (Id do evento repetido). Código de erro <see cref="ESocialErrorCodes.RegraControleDuplicidade"/>.</remarks>
    /// <example>
    /// <code>
    /// var sequence = new ESocialEventSequence(new IESocialEventRule[] { new RegraControleDuplicidade() });
    /// </code>
    /// </example>
    public sealed class RegraControleDuplicidade : OfficialESocialRule
    {
        /// <summary>Cria a regra.</summary>
        public RegraControleDuplicidade()
            : base(ESocialErrorCodes.RegraControleDuplicidade, () => LaborMessages.RegraControleDuplicidade)
        {
        }

        private protected override bool Check(ESocialEvent current, ESocialHistory history) =>
            !(current.Id is ESocialEventId id) || !history.Contains(id);
    }
}
