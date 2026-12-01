using System;
using System.Collections.Generic;

namespace VeritasLib.Fluent
{
    /// <summary>Resultado da avaliação de uma <see cref="IFieldRule{T, TField}"/>, com os argumentos usados na mensagem.</summary>
    /// <remarks>Imutável. <see cref="Valid"/> não aloca memória.</remarks>
    /// <example>
    /// <code>
    /// return value &lt;= limite ? RuleOutcome.Valid : RuleOutcome.Invalid().WithArgument("compare", limite);
    /// </code>
    /// </example>
    public sealed class RuleOutcome
    {
        private static readonly Dictionary<string, object?> NoArguments = new Dictionary<string, object?>(StringComparer.Ordinal);

        private readonly Dictionary<string, object?> arguments;

        private RuleOutcome(bool isValid, Dictionary<string, object?> arguments)
        {
            IsValid = isValid;
            this.arguments = arguments;
        }

        /// <summary>Resultado válido.</summary>
        public static RuleOutcome Valid { get; } = new RuleOutcome(true, NoArguments);

        /// <summary>Indica se o valor é válido.</summary>
        public bool IsValid { get; }

        /// <summary>Argumentos da mensagem, como <c>compare</c>, <c>min</c> e <c>max</c>.</summary>
        public IReadOnlyDictionary<string, object?> Arguments => arguments;

        /// <summary>Cria um resultado inválido, sem argumentos.</summary>
        /// <returns>O resultado inválido.</returns>
        public static RuleOutcome Invalid() => new RuleOutcome(false, NoArguments);

        /// <summary>Cria uma cópia com mais um argumento de mensagem. Um nome repetido substitui o valor anterior.</summary>
        /// <param name="name">Nome do marcador, sem chaves, como <c>compare</c>.</param>
        /// <param name="value">Valor do marcador.</param>
        /// <returns>Um novo resultado com o argumento.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="name"/> é nulo.</exception>
        public RuleOutcome WithArgument(string name, object? value)
        {
            if (name is null)
            {
                throw new ArgumentNullException(nameof(name));
            }

            var copy = new Dictionary<string, object?>(arguments, StringComparer.Ordinal)
            {
                [name] = value,
            };
            return new RuleOutcome(IsValid, copy);
        }
    }
}
