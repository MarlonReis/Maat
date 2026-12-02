using System;
using System.Collections;
using MaatLib.Rules;

namespace MaatLib
{
    /// <summary>Regras de presença: obrigatório, nulo e vazio.</summary>
    /// <remarks>
    /// Toda regra aceita a mensagem como parâmetro opcional, com os marcadores <c>{field}</c>, <c>{value}</c>, <c>{compare}</c>,
    /// <c>{min}</c> e <c>{max}</c>, ou uma função que monta a mensagem a partir do objeto, e um código opcional que substitui o padrão.
    /// </remarks>
    public static class PresenceRuleExtensions
    {
        /// <summary>Exige texto preenchido: não nulo, não vazio e não formado só por espaços.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Required"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Regra de obrigatoriedade: nulo é inválido.</remarks>
        public static IRuleBuilder<T, string?> Required<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule<T, string?>(builder, RequiredTextRule<T>.Instance, message, code);

        /// <summary>Exige texto preenchido: não nulo, não vazio e não formado só por espaços.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Required"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Regra de obrigatoriedade: nulo é inválido.</remarks>
        public static IRuleBuilder<T, string?> Required<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule<T, string?>(builder, RequiredTextRule<T>.Instance, message, code);

        /// <summary>Exige objeto informado (não nulo).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Required"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Regra de obrigatoriedade: nulo é inválido.</remarks>
        public static IRuleBuilder<T, TField?> Required<T, TField>(this IRuleBuilder<T, TField?> builder, string? message = null, string? code = null)
            where TField : class
            => Apply.Rule<T, TField?>(builder, RequiredRule<T, TField?>.Instance, message, code);

        /// <summary>Exige objeto informado (não nulo).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Required"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Regra de obrigatoriedade: nulo é inválido.</remarks>
        public static IRuleBuilder<T, TField?> Required<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, string> message, string? code = null)
            where TField : class
            => Apply.Rule<T, TField?>(builder, RequiredRule<T, TField?>.Instance, message, code);

        /// <summary>Exige valor informado em campo anulável (não nulo).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Required"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Regra de obrigatoriedade: nulo é inválido.</remarks>
        public static IRuleBuilder<T, TField?> Required<T, TField>(this IRuleBuilder<T, TField?> builder, string? message = null, string? code = null)
            where TField : struct
            => Apply.Rule<T, TField?>(builder, RequiredRule<T, TField?>.Instance, message, code);

        /// <summary>Exige valor informado em campo anulável (não nulo).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Required"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Regra de obrigatoriedade: nulo é inválido.</remarks>
        public static IRuleBuilder<T, TField?> Required<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, string> message, string? code = null)
            where TField : struct
            => Apply.Rule<T, TField?>(builder, RequiredRule<T, TField?>.Instance, message, code);

        /// <summary>Exige valor não nulo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotNull"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é inválido. Para textos, prefira <c>Required</c>, que também recusa vazio.</remarks>
        public static IRuleBuilder<T, TField?> NotNull<T, TField>(this IRuleBuilder<T, TField?> builder, string? message = null, string? code = null)
            where TField : class
            => Apply.Rule<T, TField?>(builder, NotNullRule<T, TField?>.Instance, message, code);

        /// <summary>Exige valor não nulo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotNull"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é inválido. Para textos, prefira <c>Required</c>, que também recusa vazio.</remarks>
        public static IRuleBuilder<T, TField?> NotNull<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, string> message, string? code = null)
            where TField : class
            => Apply.Rule<T, TField?>(builder, NotNullRule<T, TField?>.Instance, message, code);

        /// <summary>Exige valor não nulo em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotNull"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é inválido.</remarks>
        public static IRuleBuilder<T, TField?> NotNull<T, TField>(this IRuleBuilder<T, TField?> builder, string? message = null, string? code = null)
            where TField : struct
            => Apply.Rule<T, TField?>(builder, NotNullRule<T, TField?>.Instance, message, code);

        /// <summary>Exige valor não nulo em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotNull"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é inválido.</remarks>
        public static IRuleBuilder<T, TField?> NotNull<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, string> message, string? code = null)
            where TField : struct
            => Apply.Rule<T, TField?>(builder, NotNullRule<T, TField?>.Instance, message, code);

        /// <summary>Exige valor nulo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Null"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Útil com <c>When</c>, para campos que não podem ser informados em certas condições.</remarks>
        public static IRuleBuilder<T, TField?> Null<T, TField>(this IRuleBuilder<T, TField?> builder, string? message = null, string? code = null)
            where TField : class
            => Apply.Rule<T, TField?>(builder, NullRule<T, TField?>.Instance, message, code);

        /// <summary>Exige valor nulo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Null"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Útil com <c>When</c>, para campos que não podem ser informados em certas condições.</remarks>
        public static IRuleBuilder<T, TField?> Null<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, string> message, string? code = null)
            where TField : class
            => Apply.Rule<T, TField?>(builder, NullRule<T, TField?>.Instance, message, code);

        /// <summary>Exige valor nulo em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Null"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Útil com <c>When</c>, para campos que não podem ser informados em certas condições.</remarks>
        public static IRuleBuilder<T, TField?> Null<T, TField>(this IRuleBuilder<T, TField?> builder, string? message = null, string? code = null)
            where TField : struct
            => Apply.Rule<T, TField?>(builder, NullRule<T, TField?>.Instance, message, code);

        /// <summary>Exige valor nulo em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Null"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Útil com <c>When</c>, para campos que não podem ser informados em certas condições.</remarks>
        public static IRuleBuilder<T, TField?> Null<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, string> message, string? code = null)
            where TField : struct
            => Apply.Rule<T, TField?>(builder, NullRule<T, TField?>.Instance, message, code);

        /// <summary>Exige texto não nulo e não vazio. Espaços contam como conteúdo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotEmpty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Regra de obrigatoriedade: nulo é inválido.</remarks>
        public static IRuleBuilder<T, string?> NotEmpty<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule<T, string?>(builder, NotEmptyTextRule<T>.Instance, message, code);

        /// <summary>Exige texto não nulo e não vazio. Espaços contam como conteúdo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotEmpty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Regra de obrigatoriedade: nulo é inválido.</remarks>
        public static IRuleBuilder<T, string?> NotEmpty<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule<T, string?>(builder, NotEmptyTextRule<T>.Instance, message, code);

        /// <summary>Exige coleção não nula e com ao menos um item.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo da coleção, como <c>List&lt;Item&gt;</c>; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotEmpty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Regra de obrigatoriedade: nulo é inválido. Vale para listas, arrays e qualquer <see cref="IEnumerable"/> de tipo de referência.</remarks>
        public static IRuleBuilder<T, TField> NotEmpty<T, TField>(this IRuleBuilder<T, TField> builder, string? message = null, string? code = null)
            where TField : class?, IEnumerable?
            => Apply.Rule<T, TField>(builder, NotEmptyCollectionRule<T>.Instance, message, code);

        /// <summary>Exige coleção não nula e com ao menos um item.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo da coleção, como <c>List&lt;Item&gt;</c>; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotEmpty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Regra de obrigatoriedade: nulo é inválido. Vale para listas, arrays e qualquer <see cref="IEnumerable"/> de tipo de referência.</remarks>
        public static IRuleBuilder<T, TField> NotEmpty<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, string> message, string? code = null)
            where TField : class?, IEnumerable?
            => Apply.Rule<T, TField>(builder, NotEmptyCollectionRule<T>.Instance, message, code);

        /// <summary>Exige texto nulo ou vazio.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Empty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado vazio.</remarks>
        public static IRuleBuilder<T, string?> Empty<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule<T, string?>(builder, EmptyTextRule<T>.Instance, message, code);

        /// <summary>Exige texto nulo ou vazio.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Empty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado vazio.</remarks>
        public static IRuleBuilder<T, string?> Empty<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule<T, string?>(builder, EmptyTextRule<T>.Instance, message, code);

        /// <summary>Exige coleção nula ou sem itens.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo da coleção, como <c>List&lt;Item&gt;</c>; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Empty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado vazio.</remarks>
        public static IRuleBuilder<T, TField> Empty<T, TField>(this IRuleBuilder<T, TField> builder, string? message = null, string? code = null)
            where TField : class?, IEnumerable?
            => Apply.Rule<T, TField>(builder, EmptyCollectionRule<T>.Instance, message, code);

        /// <summary>Exige coleção nula ou sem itens.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo da coleção, como <c>List&lt;Item&gt;</c>; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Empty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado vazio.</remarks>
        public static IRuleBuilder<T, TField> Empty<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, string> message, string? code = null)
            where TField : class?, IEnumerable?
            => Apply.Rule<T, TField>(builder, EmptyCollectionRule<T>.Instance, message, code);
    }
}
