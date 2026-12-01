using System;

namespace VeritasLib.Fluent
{
    /// <summary>Passo de validação de um campo: uma regra ou um contrato aninhado.</summary>
    internal abstract class FieldStep<T, TField>
    {
        protected FieldStep(Func<T, bool> condition) => Condition = condition;

        internal Func<T, bool> Condition { get; }

        /// <summary>Executa o passo. Devolve <see langword="false"/> quando acrescentou erros.</summary>
        internal abstract bool Check(T instance, TField value, FieldContext context);
    }
}
