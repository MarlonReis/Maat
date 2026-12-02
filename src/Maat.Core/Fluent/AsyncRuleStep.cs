using System;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Internal;

namespace MaatLib.Fluent
{
    /// <summary>Passo que executa uma <see cref="IAsyncFieldRule{T, TField}"/>. Só roda em <c>ValidateAsync</c>.</summary>
    internal sealed class AsyncRuleStep<T, TField> : RuleStep<T, TField>
    {
        private readonly IAsyncFieldRule<T, TField> rule;

        internal AsyncRuleStep(IAsyncFieldRule<T, TField> rule, Func<T, bool> condition, Func<T, string?> message, string? code)
            : base(rule.Code, rule.DefaultMessage, condition, message, code) => this.rule = rule;

        internal override bool Check(T instance, TField value, FieldContext context) =>
            throw new InvalidOperationException(CoreMessages.AsyncRuleRequiresValidateAsync);

        internal override async Task<bool> CheckAsync(T instance, TField value, FieldContext context, CancellationToken cancellationToken)
        {
            var outcome = await rule.EvaluateAsync(instance, value, cancellationToken).ConfigureAwait(false);
            return Report(instance, value, outcome, context);
        }
    }
}
