using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MaatLib.Fluent
{
    /// <summary>Avalia as regras de um campo e acrescenta os erros encontrados.</summary>
    internal interface IFieldEvaluator<in T>
    {
        void Evaluate(T instance, IMessageProvider messageProvider, List<Error> errors);

        Task EvaluateAsync(T instance, IMessageProvider messageProvider, List<Error> errors, CancellationToken cancellationToken);
    }
}
