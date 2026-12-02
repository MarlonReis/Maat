using System;
using System.Threading;
using System.Threading.Tasks;

namespace MaatLib.Fluent
{
    /// <summary>Passo de validação de um campo: uma regra ou um contrato aninhado.</summary>
    internal abstract class FieldStep<T, TField>
    {
        protected FieldStep(Func<T, bool> condition) => Condition = condition;

        internal Func<T, bool> Condition { get; }

        /// <summary>Executa o passo. Devolve <see langword="false"/> quando acrescentou erros.</summary>
        internal abstract bool Check(T instance, TField value, FieldContext context);

        /// <summary>Executa o passo de forma assíncrona. Por padrão, executa <see cref="Check"/>.</summary>
        internal virtual Task<bool> CheckAsync(T instance, TField value, FieldContext context, CancellationToken cancellationToken) =>
            Task.FromResult(Check(instance, value, context));
    }
}
