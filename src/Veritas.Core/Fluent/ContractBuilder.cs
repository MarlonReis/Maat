using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace VeritasLib.Fluent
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

            return errors.Count == 0 ? Result.Success(instance) : Result.Failure<T>(new ErrorCollection(errors));
        }
    }
}
