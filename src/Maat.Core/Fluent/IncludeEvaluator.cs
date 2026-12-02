using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MaatLib.Fluent
{
    /// <summary>Executa outro contrato do mesmo tipo e acrescenta os erros dele, com os caminhos originais.</summary>
    internal sealed class IncludeEvaluator<T> : IFieldEvaluator<T>
    {
        private readonly IValidator<T, T> contract;

        internal IncludeEvaluator(IValidator<T, T> contract) => this.contract = contract;

        public void Evaluate(T instance, IMessageProvider messageProvider, List<Error> errors)
        {
            var result = contract.Validate(instance);
            if (result.IsFailure)
            {
                errors.AddRange(result.Errors);
            }
        }

        public Task EvaluateAsync(T instance, IMessageProvider messageProvider, List<Error> errors, CancellationToken cancellationToken)
        {
            Evaluate(instance, messageProvider, errors);
            return Task.CompletedTask;
        }
    }
}
