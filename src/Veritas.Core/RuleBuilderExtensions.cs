using System;
using VeritasLib.Fluent;

namespace VeritasLib
{
    /// <summary>Regras de escape para casos sem regra nomeada (<c>Must</c>) e validação de objetos filhos (<c>SetContract</c>).</summary>
    /// <remarks>
    /// Prefira sempre as regras nomeadas, como <c>Required</c>, <c>Cpf</c>, <c>Positive</c> e <c>LessThanOrEqual</c>, que têm
    /// código estável e mensagem padrão. Use <c>Must</c> só para regras específicas do seu negócio.
    /// </remarks>
    public static class RuleBuilderExtensions
    {
        /// <summary>Exige que o valor do campo satisfaça o predicado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="predicate">Predicado que devolve <see langword="true"/> para valores válidos.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.PredicateInvalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="predicate"/> é nulo.</exception>
        public static IRuleBuilder<T, TField> Must<T, TField>(this IRuleBuilder<T, TField> builder, Func<TField, bool> predicate, string? message = null, string? code = null)
        {
            if (builder is null)
            {
                throw new ArgumentNullException(nameof(builder));
            }

            return builder.AddRule(PredicateRule<T, TField>.Create(predicate), message, code);
        }

        /// <summary>Exige que o valor do campo satisfaça o predicado, com mensagem montada a partir do objeto.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="predicate">Predicado que devolve <see langword="true"/> para valores válidos.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.PredicateInvalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException">Algum argumento obrigatório é nulo.</exception>
        public static IRuleBuilder<T, TField> Must<T, TField>(this IRuleBuilder<T, TField> builder, Func<TField, bool> predicate, Func<T, string> message, string? code = null)
        {
            if (builder is null)
            {
                throw new ArgumentNullException(nameof(builder));
            }

            return builder.AddRule(PredicateRule<T, TField>.Create(predicate), message, code);
        }

        /// <summary>Exige que o objeto e o valor do campo satisfaçam o predicado, útil para comparar campos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="predicate">Predicado que recebe o objeto e o valor e devolve <see langword="true"/> para valores válidos.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.PredicateInvalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="predicate"/> é nulo.</exception>
        public static IRuleBuilder<T, TField> Must<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField, bool> predicate, string? message = null, string? code = null)
        {
            if (builder is null)
            {
                throw new ArgumentNullException(nameof(builder));
            }

            return builder.AddRule(PredicateRule<T, TField>.Create(predicate), message, code);
        }

        /// <summary>Exige que o objeto e o valor do campo satisfaçam o predicado, com mensagem montada a partir do objeto.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="predicate">Predicado que recebe o objeto e o valor e devolve <see langword="true"/> para valores válidos.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.PredicateInvalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException">Algum argumento obrigatório é nulo.</exception>
        public static IRuleBuilder<T, TField> Must<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField, bool> predicate, Func<T, string> message, string? code = null)
        {
            if (builder is null)
            {
                throw new ArgumentNullException(nameof(builder));
            }

            return builder.AddRule(PredicateRule<T, TField>.Create(predicate), message, code);
        }

        /// <summary>Valida o objeto do campo com outro contrato. Os erros recebem o prefixo do campo, como <c>Address.ZipCode</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do objeto filho.</typeparam>
        /// <typeparam name="TOutput">Tipo da saída do contrato.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="contract">Contrato do objeto filho, como um <see cref="Contract{T}"/>. Não é executado quando o valor é nulo.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="contract"/> é nulo.</exception>
        /// <example>
        /// <code>
        /// Veritas.For(employee).Field(x =&gt; x.Address).SetContract(new AddressContract()).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> SetContract<T, TField, TOutput>(this IRuleBuilder<T, TField?> builder, IValidator<TField, TOutput> contract)
            where TField : class
        {
            if (builder is null)
            {
                throw new ArgumentNullException(nameof(builder));
            }

            return builder.AddContract(contract!);
        }
    }
}
