using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Internal;

namespace MaatLib.Fluent
{
    /// <summary>Implementação de <see cref="IRuleBuilder{T, TField}"/> para um campo.</summary>
    internal sealed class RuleBuilder<T, TField> : IRuleBuilder<T, TField>, IFieldEvaluator<T>
    {
        private static readonly Func<T, bool> Always = _ => true;

        private readonly ContractBuilder<T> parent;
        private readonly FieldAccessor<T, TField> accessor;
        private readonly List<FieldStep<T, TField>> steps = new List<FieldStep<T, TField>>();
        private Func<T, bool> activeCondition = Always;
        private RuleStep<T, TField>? lastRule;
        private string displayName;

        internal RuleBuilder(ContractBuilder<T> parent, FieldAccessor<T, TField> accessor)
        {
            this.parent = parent;
            this.accessor = accessor;
            displayName = accessor.Name;
        }

        public IRuleBuilder<T, TNew> Field<TNew>(Expression<Func<T, TNew>> selector) => parent.Field(selector);

        public Result<T> Validate() => parent.Validate();

        public Result<T> Validate(ValidationMode mode) => parent.Validate(mode);

        public Task<Result<T>> ValidateAsync(CancellationToken cancellationToken = default) => parent.ValidateAsync(cancellationToken);

        public Task<Result<T>> ValidateAsync(ValidationMode mode, CancellationToken cancellationToken = default) =>
            parent.ValidateAsync(mode, cancellationToken);

        public IContractBuilder<T> Include(IValidator<T, T> contract) => parent.Include(contract);

        public IRuleBuilder<T, TField> AddRule(IFieldRule<T, TField> rule, string? message = null, string? code = null) =>
            Add(rule, _ => message, code);

        public IRuleBuilder<T, TField> AddRule(IFieldRule<T, TField> rule, Func<T, string> message, string? code = null)
        {
            if (message is null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            return Add(rule, message, code);
        }

        public IRuleBuilder<T, TField> AddAsyncRule(IAsyncFieldRule<T, TField> rule, string? message = null, string? code = null)
        {
            if (rule is null)
            {
                throw new ArgumentNullException(nameof(rule));
            }

            return Add(new AsyncRuleStep<T, TField>(rule, activeCondition, _ => message, code));
        }

        public IRuleBuilder<T, TField> AddAsyncRule(IAsyncFieldRule<T, TField> rule, Func<T, string> message, string? code = null)
        {
            if (rule is null)
            {
                throw new ArgumentNullException(nameof(rule));
            }

            if (message is null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            return Add(new AsyncRuleStep<T, TField>(rule, activeCondition, message, code));
        }

        public IRuleBuilder<T, TField> When(Func<T, bool> condition)
        {
            if (condition is null)
            {
                throw new ArgumentNullException(nameof(condition));
            }

            var previous = activeCondition;
            activeCondition = instance => previous(instance) && condition(instance);
            return this;
        }

        public IRuleBuilder<T, TField> WithMessage(string message)
        {
            if (message is null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            LastRule(nameof(WithMessage)).Message = _ => message;
            return this;
        }

        public IRuleBuilder<T, TField> WithMessage(Func<T, string> message)
        {
            if (message is null)
            {
                throw new ArgumentNullException(nameof(message));
            }

            LastRule(nameof(WithMessage)).Message = message;
            return this;
        }

        public IRuleBuilder<T, TField> WithCode(string code)
        {
            if (code is null)
            {
                throw new ArgumentNullException(nameof(code));
            }

            LastRule(nameof(WithCode)).Code = code;
            return this;
        }

        public IRuleBuilder<T, TField> WithSeverity(Severity severity)
        {
            LastRule(nameof(WithSeverity)).Severity = severity;
            return this;
        }

        public IRuleBuilder<T, TField> WithName(string displayName)
        {
            this.displayName = displayName ?? throw new ArgumentNullException(nameof(displayName));
            return this;
        }

        public IRuleBuilder<T, TField> AddContract<TOutput>(IValidator<TField, TOutput> contract)
        {
            if (contract is null)
            {
                throw new ArgumentNullException(nameof(contract));
            }

            steps.Add(new ContractStep<T, TField, TOutput>(contract, activeCondition));
            lastRule = null;
            return this;
        }

        public void Evaluate(T instance, IMessageProvider messageProvider, List<Error> errors)
        {
            var value = accessor.Getter(instance);
            var context = new FieldContext(accessor.Name, displayName, messageProvider, errors);
            foreach (var step in steps)
            {
                if (step.Condition(instance) && !step.Check(instance, value, context))
                {
                    return;
                }
            }
        }

        public async Task EvaluateAsync(T instance, IMessageProvider messageProvider, List<Error> errors, CancellationToken cancellationToken)
        {
            var value = accessor.Getter(instance);
            var context = new FieldContext(accessor.Name, displayName, messageProvider, errors);
            foreach (var step in steps)
            {
                if (step.Condition(instance) && !await step.CheckAsync(instance, value, context, cancellationToken).ConfigureAwait(false))
                {
                    return;
                }
            }
        }

        private RuleBuilder<T, TField> Add(IFieldRule<T, TField> rule, Func<T, string?> message, string? code)
        {
            if (rule is null)
            {
                throw new ArgumentNullException(nameof(rule));
            }

            return Add(new SyncRuleStep<T, TField>(rule, activeCondition, message, code));
        }

        private RuleBuilder<T, TField> Add(RuleStep<T, TField> step)
        {
            lastRule = step;
            steps.Add(step);
            return this;
        }

        private RuleStep<T, TField> LastRule(string method) =>
            lastRule ?? throw new InvalidOperationException(CoreMessages.Format(CoreMessages.NoRuleToConfigure, method));
    }
}
