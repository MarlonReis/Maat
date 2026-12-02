using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace MaatLib.Fluent
{
    /// <summary>Implementação de <see cref="IContractBuilder{T}"/>. Guarda os campos na ordem em que foram declarados.</summary>
    internal sealed class ContractBuilder<T> : IContractBuilder<T>
    {
        private readonly T instance;
        private readonly IMessageProvider messageProvider;
        private readonly List<IFieldEvaluator<T>> fields = new List<IFieldEvaluator<T>>();

        internal ContractBuilder(T instance, IMessageProvider messageProvider)
        {
            this.instance = instance;
            this.messageProvider = messageProvider;
        }

        public IRuleBuilder<T, TField> Field<TField>(Expression<Func<T, TField>> selector)
        {
            var builder = new RuleBuilder<T, TField>(this, FieldAccessor<T, TField>.From(selector));
            fields.Add(builder);
            return builder;
        }

        public Result<T> Validate() => Validate(ValidationMode.Accumulate);

        public Result<T> Validate(ValidationMode mode)
        {
            var errors = new List<Error>();
            foreach (var field in fields)
            {
                field.Evaluate(instance, messageProvider, errors);
                if (mode == ValidationMode.FailFast && errors.Count > 0)
                {
                    break;
                }
            }

            return Complete(errors);
        }

        public Task<Result<T>> ValidateAsync(CancellationToken cancellationToken = default) =>
            ValidateAsync(ValidationMode.Accumulate, cancellationToken);

        public async Task<Result<T>> ValidateAsync(ValidationMode mode, CancellationToken cancellationToken = default)
        {
            var errors = new List<Error>();
            foreach (var field in fields)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await field.EvaluateAsync(instance, messageProvider, errors, cancellationToken).ConfigureAwait(false);
                if (mode == ValidationMode.FailFast && errors.Count > 0)
                {
                    break;
                }
            }

            return Complete(errors);
        }

        public IContractBuilder<T> Include(IValidator<T, T> contract)
        {
            if (contract is null)
            {
                throw new ArgumentNullException(nameof(contract));
            }

            fields.Add(new IncludeEvaluator<T>(contract));
            return this;
        }

        private Result<T> Complete(List<Error> errors) =>
            errors.Count == 0 ? Result.Success(instance) : Result.Failure<T>(new ErrorCollection(errors));
    }
}
