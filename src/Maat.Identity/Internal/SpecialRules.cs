using System;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Fluent;

namespace MaatLib.Identity.Internal
{
    /// <summary>Regra de texto que compara o valor com outro campo e informa esse campo em <c>{compare}</c>. Outro campo nulo é válido.</summary>
    internal sealed class CompareTextRule<T> : Rule<T, string?>
    {
        private readonly Func<string> message;
        private readonly Func<T, string?> other;
        private readonly Func<string, string, bool> accepts;

        internal CompareTextRule(string code, Func<string> message, Func<T, string?> other, Func<string, string, bool> accepts)
        {
            Code = code;
            this.message = message;
            this.other = other;
            this.accepts = accepts;
        }

        public override string Code { get; }

        public override string DefaultMessage => message();

        protected override bool IsValid(T instance, string? value)
        {
            var compare = other(instance);
            return compare is null || accepts(value!, compare);
        }

        protected override RuleOutcome Describe(T instance, string? value) => RuleOutcome.Invalid().WithArgument("compare", other(instance));
    }

    /// <summary>Regra assíncrona que consulta a situação de um identificador por uma porta. Valor nulo ou identificador inválido é válido (outra regra o acusa).</summary>
    internal sealed class StatusQueryRule<T, TId, TStatus> : IAsyncFieldRule<T, string?>
    {
        private readonly Func<string> message;
        private readonly Func<string, Result<TId>> parse;
        private readonly Func<TId, CancellationToken, Task<Result<TStatus>>> query;
        private readonly Func<TStatus, bool> accepts;

        internal StatusQueryRule(string code, Func<string> message, Func<string, Result<TId>> parse, Func<TId, CancellationToken, Task<Result<TStatus>>> query, Func<TStatus, bool> accepts)
        {
            Code = code;
            this.message = message;
            this.parse = parse;
            this.query = query;
            this.accepts = accepts;
        }

        public string Code { get; }

        public string DefaultMessage => message();

        public async Task<RuleOutcome> EvaluateAsync(T instance, string? value, CancellationToken cancellationToken)
        {
            if (value is null || !parse(value).TryGetValue(out var id))
            {
                return RuleOutcome.Valid;
            }

            var status = await query(id, cancellationToken).ConfigureAwait(false);
            return status.TryGetValue(out var found) && accepts(found) ? RuleOutcome.Valid : RuleOutcome.Invalid();
        }
    }
}
