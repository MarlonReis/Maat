using System;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Fluent;

namespace MaatLib.Finance.Internal
{
    /// <summary>Regra assíncrona sobre texto: nulo é válido; os demais valores passam pela consulta, que recebe também o objeto validado.</summary>
    internal sealed class AsyncQueryRule<T> : IAsyncFieldRule<T, string?>
    {
        private readonly Func<string> message;
        private readonly Func<T, string, CancellationToken, Task<bool>> accepts;

        internal AsyncQueryRule(string code, Func<string> message, Func<T, string, CancellationToken, Task<bool>> accepts)
        {
            Code = code;
            this.message = message;
            this.accepts = accepts;
        }

        public string Code { get; }

        public string DefaultMessage => message();

        public async Task<RuleOutcome> EvaluateAsync(T instance, string? value, CancellationToken cancellationToken) =>
            value is null || await accepts(instance, value, cancellationToken).ConfigureAwait(false) ? RuleOutcome.Valid : RuleOutcome.Invalid();
    }
}
