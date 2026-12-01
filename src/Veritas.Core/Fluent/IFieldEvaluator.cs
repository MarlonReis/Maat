using System.Collections.Generic;

namespace VeritasLib.Fluent
{
    /// <summary>Avalia as regras de um campo e acrescenta os erros encontrados.</summary>
    internal interface IFieldEvaluator<in T>
    {
        void Evaluate(T instance, IMessageProvider messageProvider, List<Error> errors);
    }
}
