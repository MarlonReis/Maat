using System;

namespace VeritasLib.Fluent
{
    /// <summary>Passo que valida o valor do campo com outro contrato e prefixa o caminho dos erros.</summary>
    internal sealed class ContractStep<T, TField, TOutput> : FieldStep<T, TField>
    {
        private readonly IValidator<TField, TOutput> contract;

        internal ContractStep(IValidator<TField, TOutput> contract, Func<T, bool> condition)
            : base(condition) => this.contract = contract;

        internal override bool Check(T instance, TField value, FieldContext context)
        {
            if (value is null)
            {
                return true;
            }

            var result = contract.Validate(value);
            if (result.IsSuccess)
            {
                return true;
            }

            foreach (var error in result.Errors)
            {
                context.Errors.Add(error.WithField(error.Field is null ? context.Path : context.Path + "." + error.Field));
            }

            return false;
        }
    }
}
