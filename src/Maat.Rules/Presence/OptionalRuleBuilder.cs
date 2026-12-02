using System;
using System.Collections;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Fluent;

namespace MaatLib.Rules.Presence
{
    /// <summary>Construtor que só aplica as regras seguintes quando o valor está presente.</summary>
    /// <remarks>Presente: não nulo, texto com algum caractere que não seja espaço e coleção com itens.</remarks>
    internal sealed class OptionalRuleBuilder<T, TField> : IRuleBuilder<T, TField>
    {
        private readonly IRuleBuilder<T, TField> inner;

        internal OptionalRuleBuilder(IRuleBuilder<T, TField> inner) => this.inner = inner;

        public IRuleBuilder<T, TNew> Field<TNew>(Expression<Func<T, TNew>> selector) => inner.Field(selector);

        public Result<T> Validate() => inner.Validate();

        public Result<T> Validate(ValidationMode mode) => inner.Validate(mode);

        public Task<Result<T>> ValidateAsync(CancellationToken cancellationToken = default) => inner.ValidateAsync(cancellationToken);

        public Task<Result<T>> ValidateAsync(ValidationMode mode, CancellationToken cancellationToken = default) => inner.ValidateAsync(mode, cancellationToken);

        public IContractBuilder<T> Include(IValidator<T, T> contract) => inner.Include(contract);

        public IRuleBuilder<T, TField> AddRule(IFieldRule<T, TField> rule, string? message = null, string? code = null)
        {
            inner.AddRule(new OptionalRule<T, TField>(rule), message, code);
            return this;
        }

        public IRuleBuilder<T, TField> AddRule(IFieldRule<T, TField> rule, Func<T, string> message, string? code = null)
        {
            inner.AddRule(new OptionalRule<T, TField>(rule), message, code);
            return this;
        }

        public IRuleBuilder<T, TField> AddAsyncRule(IAsyncFieldRule<T, TField> rule, string? message = null, string? code = null)
        {
            inner.AddAsyncRule(new OptionalAsyncRule<T, TField>(rule), message, code);
            return this;
        }

        public IRuleBuilder<T, TField> AddAsyncRule(IAsyncFieldRule<T, TField> rule, Func<T, string> message, string? code = null)
        {
            inner.AddAsyncRule(new OptionalAsyncRule<T, TField>(rule), message, code);
            return this;
        }

        public IRuleBuilder<T, TField> When(Func<T, bool> condition)
        {
            inner.When(condition);
            return this;
        }

        public IRuleBuilder<T, TField> WithMessage(string message)
        {
            inner.WithMessage(message);
            return this;
        }

        public IRuleBuilder<T, TField> WithMessage(Func<T, string> message)
        {
            inner.WithMessage(message);
            return this;
        }

        public IRuleBuilder<T, TField> WithCode(string code)
        {
            inner.WithCode(code);
            return this;
        }

        public IRuleBuilder<T, TField> WithSeverity(Severity severity)
        {
            inner.WithSeverity(severity);
            return this;
        }

        public IRuleBuilder<T, TField> WithName(string displayName)
        {
            inner.WithName(displayName);
            return this;
        }

        public IRuleBuilder<T, TField> AddContract<TOutput>(IValidator<TField, TOutput> contract)
        {
            inner.AddContract(contract);
            return this;
        }
    }

    /// <summary>Decide se um valor está presente.</summary>
    internal static class Presence
    {
        internal static bool IsPresent(object? value)
        {
            switch (value)
            {
                case null:
                    return false;
                case string text:
                    return !string.IsNullOrWhiteSpace(text);
                case IEnumerable items:
                    return items.GetEnumerator().MoveNext();
                default:
                    return true;
            }
        }
    }

    /// <summary>Executa a regra interna só quando o valor está presente.</summary>
    internal sealed class OptionalRule<T, TField> : IFieldRule<T, TField>
    {
        private readonly IFieldRule<T, TField> inner;

        internal OptionalRule(IFieldRule<T, TField> rule) => inner = rule ?? throw new ArgumentNullException(nameof(rule));

        public string Code => inner.Code;

        public string DefaultMessage => inner.DefaultMessage;

        public RuleOutcome Evaluate(T instance, TField value) =>
            Presence.IsPresent(value) ? inner.Evaluate(instance, value) : RuleOutcome.Valid;
    }

    /// <summary>Executa a regra assíncrona interna só quando o valor está presente.</summary>
    internal sealed class OptionalAsyncRule<T, TField> : IAsyncFieldRule<T, TField>
    {
        private readonly IAsyncFieldRule<T, TField> inner;

        internal OptionalAsyncRule(IAsyncFieldRule<T, TField> rule) => inner = rule ?? throw new ArgumentNullException(nameof(rule));

        public string Code => inner.Code;

        public string DefaultMessage => inner.DefaultMessage;

        public Task<RuleOutcome> EvaluateAsync(T instance, TField value, CancellationToken cancellationToken) =>
            Presence.IsPresent(value) ? inner.EvaluateAsync(instance, value, cancellationToken) : Task.FromResult(RuleOutcome.Valid);
    }
}
