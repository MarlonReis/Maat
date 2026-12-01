using System;
using System.Collections.Generic;
using System.Linq;
using VeritasLib.Internal;

namespace VeritasLib
{
    /// <summary>Validador que executa várias <see cref="IValidationRule{T}"/> e acumula todos os erros, na ordem das regras.</summary>
    /// <typeparam name="T">Tipo do alvo.</typeparam>
    /// <remarks>Permite estender a validação com novas regras sem alterar as existentes (princípio aberto/fechado).</remarks>
    public sealed class CompositeValidator<T> : IValidator<T, T>
    {
        private readonly IValidationRule<T>[] rules;

        /// <summary>Cria o validador com as regras informadas.</summary>
        /// <param name="rules">Regras a executar, sem itens nulos.</param>
        /// <exception cref="ArgumentNullException"><paramref name="rules"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="rules"/> contém nulo.</exception>
        public CompositeValidator(IEnumerable<IValidationRule<T>> rules)
        {
            if (rules is null)
            {
                throw new ArgumentNullException(nameof(rules));
            }

            this.rules = rules.ToArray();
            if (Array.IndexOf(this.rules, null) != -1)
            {
                throw new ArgumentException(CoreMessages.CollectionNullItem, nameof(rules));
            }
        }

        /// <summary>Executa todas as regras sobre a entrada.</summary>
        /// <param name="input">Alvo a validar.</param>
        /// <returns>O sucesso com o próprio alvo, ou a falha com os erros de todas as regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="input"/> é nulo.</exception>
        public Result<T> Validate(T input)
        {
            if (input is null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            return Result.Combine(rules.Select(rule => rule.Check(input)).ToArray()).Map(_ => input);
        }
    }
}
