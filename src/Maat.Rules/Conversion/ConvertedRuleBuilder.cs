using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Fluent;
using MaatLib.Rules.Internal;

namespace MaatLib.Rules.Conversion
{
    /// <summary>Construtor que aplica as regras seguintes ao valor convertido de um campo de texto.</summary>
    /// <remarks>As regras continuam registradas no campo de texto original: o caminho, o nome e o <c>{value}</c> do erro são os do texto.</remarks>
    internal sealed class ConvertedRuleBuilder<T, TTarget> : IRuleBuilder<T, TTarget>
    {
        private readonly IRuleBuilder<T, string?> inner;
        private readonly IValueConverter<TTarget> converter;

        internal ConvertedRuleBuilder(IRuleBuilder<T, string?> inner, IValueConverter<TTarget> converter)
        {
            this.inner = inner;
            this.converter = converter;
        }

        public IRuleBuilder<T, TNew> Field<TNew>(Expression<Func<T, TNew>> selector) => inner.Field(selector);

        public Result<T> Validate() => inner.Validate();

        public Result<T> Validate(ValidationMode mode) => inner.Validate(mode);

        public Task<Result<T>> ValidateAsync(CancellationToken cancellationToken = default) => inner.ValidateAsync(cancellationToken);

        public Task<Result<T>> ValidateAsync(ValidationMode mode, CancellationToken cancellationToken = default) => inner.ValidateAsync(mode, cancellationToken);

        public IContractBuilder<T> Include(IValidator<T, T> contract) => inner.Include(contract);

        public IRuleBuilder<T, TTarget> AddRule(IFieldRule<T, TTarget> rule, string? message = null, string? code = null)
        {
            inner.AddRule(new ConvertedRule<T, TTarget>(converter, rule), message, code);
            return this;
        }

        public IRuleBuilder<T, TTarget> AddRule(IFieldRule<T, TTarget> rule, Func<T, string> message, string? code = null)
        {
            inner.AddRule(new ConvertedRule<T, TTarget>(converter, rule), message, code);
            return this;
        }

        public IRuleBuilder<T, TTarget> AddAsyncRule(IAsyncFieldRule<T, TTarget> rule, string? message = null, string? code = null)
        {
            inner.AddAsyncRule(new ConvertedAsyncRule<T, TTarget>(converter, rule), message, code);
            return this;
        }

        public IRuleBuilder<T, TTarget> AddAsyncRule(IAsyncFieldRule<T, TTarget> rule, Func<T, string> message, string? code = null)
        {
            inner.AddAsyncRule(new ConvertedAsyncRule<T, TTarget>(converter, rule), message, code);
            return this;
        }

        public IRuleBuilder<T, TTarget> When(Func<T, bool> condition)
        {
            inner.When(condition);
            return this;
        }

        public IRuleBuilder<T, TTarget> WithMessage(string message)
        {
            inner.WithMessage(message);
            return this;
        }

        public IRuleBuilder<T, TTarget> WithMessage(Func<T, string> message)
        {
            inner.WithMessage(message);
            return this;
        }

        public IRuleBuilder<T, TTarget> WithCode(string code)
        {
            inner.WithCode(code);
            return this;
        }

        public IRuleBuilder<T, TTarget> WithSeverity(Severity severity)
        {
            inner.WithSeverity(severity);
            return this;
        }

        public IRuleBuilder<T, TTarget> WithName(string displayName)
        {
            inner.WithName(displayName);
            return this;
        }

        public IRuleBuilder<T, TTarget> AddContract<TOutput>(IValidator<TTarget, TOutput> contract)
        {
            inner.AddContract(new ConvertedValidator<TTarget, TOutput>(converter, Guard.NotNull(contract, nameof(contract))));
            return this;
        }
    }

    /// <summary>Aplica uma regra assíncrona do tipo de destino ao valor convertido. Texto nulo é válido aqui; texto não conversível não chega aqui.</summary>
    internal sealed class ConvertedAsyncRule<T, TTarget> : IAsyncFieldRule<T, string?>
    {
        private readonly IValueConverter<TTarget> converter;
        private readonly IAsyncFieldRule<T, TTarget> inner;

        internal ConvertedAsyncRule(IValueConverter<TTarget> converter, IAsyncFieldRule<T, TTarget> inner)
        {
            this.converter = converter;
            this.inner = Guard.NotNull(inner, "rule");
        }

        public string Code => inner.Code;

        public string DefaultMessage => inner.DefaultMessage;

        public Task<RuleOutcome> EvaluateAsync(T instance, string? value, CancellationToken cancellationToken) =>
            value is null ? Task.FromResult(RuleOutcome.Valid) : inner.EvaluateAsync(instance, converter.Convert(value).Value, cancellationToken);
    }

    /// <summary>
    /// Valida o valor convertido com um contrato do tipo de destino. O passo de contrato do Core não chama o validador com texto nulo,
    /// e texto não conversível não chega aqui, porque a conversão falhou antes no mesmo campo.
    /// </summary>
    internal sealed class ConvertedValidator<TTarget, TOutput> : IValidator<string?, string?>
    {
        private readonly IValueConverter<TTarget> converter;
        private readonly IValidator<TTarget, TOutput> contract;

        internal ConvertedValidator(IValueConverter<TTarget> converter, IValidator<TTarget, TOutput> contract)
        {
            this.converter = converter;
            this.contract = contract;
        }

        public Result<string?> Validate(string? input)
        {
            var result = contract.Validate(converter.Convert(input!).Value);
            return result.IsFailure ? Result.Failure<string?>(result.Errors) : Result.Success(input);
        }
    }
}
