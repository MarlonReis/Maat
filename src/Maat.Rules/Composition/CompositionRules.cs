using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Fluent;
using MaatLib.Rules.Internal;

namespace MaatLib.Rules.Composition
{
    /// <summary>Cadeia de regras capturada para <c>Or</c> e <c>Not</c>: válida quando todas as regras aceitam o valor.</summary>
    internal sealed class RuleChain<T, TField>
    {
        private readonly IFieldRule<T, TField>[] rules;

        private RuleChain(IFieldRule<T, TField>[] rules) => this.rules = rules;

        internal string Codes
        {
            get
            {
                var codes = new string[rules.Length];
                for (var index = 0; index < rules.Length; index++)
                {
                    codes[index] = rules[index].Code;
                }

                return string.Join(", ", codes);
            }
        }

        internal static RuleChain<T, TField> Capture(Func<IRuleBuilder<T, TField>, IRuleBuilder<T, TField>> rules, string parameterName)
        {
            var capture = new CaptureRuleBuilder<T, TField>();
            Guard.NotNull(rules, parameterName)(capture);
            if (capture.Rules.Count == 0)
            {
                throw new ArgumentException(RuleMessages.EmptyList, parameterName);
            }

            return new RuleChain<T, TField>(capture.Rules.ToArray());
        }

        internal bool Accepts(T instance, TField value)
        {
            foreach (var rule in rules)
            {
                if (!rule.Evaluate(instance, value).IsValid)
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>Exige que o valor não atenda à cadeia de regras. Os códigos negados vão para <c>{compare}</c>.</summary>
    internal sealed class NotRule<T, TField> : Rule<T, TField>
    {
        private readonly RuleChain<T, TField> chain;

        internal NotRule(RuleChain<T, TField> chain) => this.chain = chain;

        public override string Code => CompositionErrorCodes.Not;

        public override string DefaultMessage => RuleMessages.CompositionNot;

        protected override bool IsValid(T instance, TField value) => !chain.Accepts(instance, value);

        protected override RuleOutcome Describe(T instance, TField value) => RuleOutcome.Invalid().WithArgument("compare", chain.Codes);
    }

    /// <summary>Exige que o valor atenda a pelo menos uma das cadeias de regras.</summary>
    internal sealed class OrRule<T, TField> : Rule<T, TField>
    {
        private readonly RuleChain<T, TField> first;
        private readonly RuleChain<T, TField> second;

        internal OrRule(RuleChain<T, TField> first, RuleChain<T, TField> second)
        {
            this.first = first;
            this.second = second;
        }

        public override string Code => CompositionErrorCodes.Or;

        public override string DefaultMessage => RuleMessages.CompositionOr;

        protected override bool IsValid(T instance, TField value) => first.Accepts(instance, value) || second.Accepts(instance, value);

        protected override RuleOutcome Describe(T instance, TField value) =>
            RuleOutcome.Invalid().WithArgument("compare", first.Codes + " | " + second.Codes);
    }

    /// <summary>Regra assíncrona baseada em predicado, usada por <c>MustAsync</c>. Recebe também o valor nulo, como <c>Must</c>.</summary>
    internal sealed class PredicateAsyncRule<T, TField> : IAsyncFieldRule<T, TField>
    {
        private readonly Func<T, TField, CancellationToken, Task<bool>> predicate;

        internal PredicateAsyncRule(Func<T, TField, CancellationToken, Task<bool>> predicate) => this.predicate = predicate;

        public string Code => CoreErrorCodes.PredicateInvalid;

        public string DefaultMessage => RuleMessages.CorePredicate;

        public async Task<RuleOutcome> EvaluateAsync(T instance, TField value, CancellationToken cancellationToken) =>
            await predicate(instance, value, cancellationToken).ConfigureAwait(false) ? RuleOutcome.Valid : RuleOutcome.Invalid();
    }

    /// <summary>Construtor que só captura regras síncronas, para <c>Or</c> e <c>Not</c>. Qualquer outra operação é erro de programação.</summary>
    internal sealed class CaptureRuleBuilder<T, TField> : IRuleBuilder<T, TField>
    {
        internal List<IFieldRule<T, TField>> Rules { get; } = new List<IFieldRule<T, TField>>();

        public IRuleBuilder<T, TField> AddRule(IFieldRule<T, TField> rule, string? message = null, string? code = null)
        {
            Rules.Add(Guard.NotNull(rule, nameof(rule)));
            return this;
        }

        public IRuleBuilder<T, TField> AddRule(IFieldRule<T, TField> rule, Func<T, string> message, string? code = null) => AddRule(rule);

        public IRuleBuilder<T, TField> AddAsyncRule(IAsyncFieldRule<T, TField> rule, string? message = null, string? code = null) => throw Unsupported(nameof(AddAsyncRule));

        public IRuleBuilder<T, TField> AddAsyncRule(IAsyncFieldRule<T, TField> rule, Func<T, string> message, string? code = null) => throw Unsupported(nameof(AddAsyncRule));

        public IRuleBuilder<T, TField> When(Func<T, bool> condition) => throw Unsupported(nameof(When));

        public IRuleBuilder<T, TField> WithMessage(string message) => throw Unsupported(nameof(WithMessage));

        public IRuleBuilder<T, TField> WithMessage(Func<T, string> message) => throw Unsupported(nameof(WithMessage));

        public IRuleBuilder<T, TField> WithCode(string code) => throw Unsupported(nameof(WithCode));

        public IRuleBuilder<T, TField> WithSeverity(Severity severity) => throw Unsupported(nameof(WithSeverity));

        public IRuleBuilder<T, TField> WithName(string displayName) => throw Unsupported(nameof(WithName));

        public IRuleBuilder<T, TField> AddContract<TOutput>(IValidator<TField, TOutput> contract) => throw Unsupported(nameof(AddContract));

        public IRuleBuilder<T, TNew> Field<TNew>(Expression<Func<T, TNew>> selector) => throw Unsupported(nameof(Field));

        public Result<T> Validate() => throw Unsupported(nameof(Validate));

        public Result<T> Validate(ValidationMode mode) => throw Unsupported(nameof(Validate));

        public Task<Result<T>> ValidateAsync(CancellationToken cancellationToken = default) => throw Unsupported(nameof(ValidateAsync));

        public Task<Result<T>> ValidateAsync(ValidationMode mode, CancellationToken cancellationToken = default) => throw Unsupported(nameof(ValidateAsync));

        public IContractBuilder<T> Include(IValidator<T, T> contract) => throw Unsupported(nameof(Include));

        private static InvalidOperationException Unsupported(string method) =>
            new InvalidOperationException(RuleMessages.Format(RuleMessages.UnsupportedInComposition, method));
    }
}

namespace MaatLib.Rules.Composition
{
    /// <summary>Adapta predicados assíncronos sobre o valor para a forma que recebe também o objeto.</summary>
    internal static class Lift
    {
        internal static Func<T, TField, CancellationToken, Task<bool>> Value<T, TField>(Func<TField, CancellationToken, Task<bool>> predicate)
        {
            var checkedPredicate = Guard.NotNull(predicate, nameof(predicate));
            return (_, value, token) => checkedPredicate(value, token);
        }
    }
}
