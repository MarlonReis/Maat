using System;

namespace MaatLib.Fluent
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
                context.Errors.Add(error.WithField(Join(context.Path, error.Field)));
            }

            return false;
        }

        /// <summary>Junta o caminho do campo ao do erro. Índices de coleção (<c>[2].Price</c>) entram sem ponto.</summary>
        private static string Join(string path, string? field) =>
            field is null ? path : field.Length != 0 && field[0] == '[' ? path + field : path + "." + field;
    }
}
