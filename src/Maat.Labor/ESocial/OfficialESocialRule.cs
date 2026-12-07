using System;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial
{
    /// <summary>Base das regras oficiais do leiaute S-1.3 implementadas pela biblioteca: código, mensagem padrão e conferência dos argumentos.</summary>
    /// <remarks>Cada regra oficial (<c>REGRA_*</c>) é uma classe derivada. Regras próprias do ERP implementam <see cref="IESocialEventRule"/> diretamente.</remarks>
    /// <example>
    /// <code>
    /// IESocialEventRule rule = new MaatLib.Labor.ESocial.Rules.RegraExisteInfoEmpregador();
    /// string code = rule.Code; // MAAT.ESOCIAL.REGRA_EXISTE_INFO_EMPREGADOR
    /// </code>
    /// </example>
    public abstract class OfficialESocialRule : IESocialEventRule
    {
        private readonly Func<string> message;

        private protected OfficialESocialRule(string code, Func<string> message)
        {
            Code = code;
            this.message = message;
        }

        /// <inheritdoc/>
        public string Code { get; }

        /// <inheritdoc/>
        public string DefaultMessage => message();

        /// <inheritdoc/>
        /// <exception cref="ArgumentNullException"><paramref name="current"/> ou <paramref name="history"/> é nulo.</exception>
        public bool Accepts(ESocialEvent current, ESocialHistory history) =>
            Check(Guard.NotNull(current, nameof(current)), Guard.NotNull(history, nameof(history)));

        private protected abstract bool Check(ESocialEvent current, ESocialHistory history);
    }
}
