using System;
using VeritasLib.Rules;

namespace VeritasLib
{
    /// <summary>Regras de comparação com um valor fixo ou com outro campo do objeto.</summary>
    /// <remarks>
    /// Toda regra aceita a mensagem como parâmetro opcional, com os marcadores <c>{field}</c>, <c>{value}</c>, <c>{compare}</c>,
    /// <c>{min}</c> e <c>{max}</c>, ou uma função que monta a mensagem a partir do objeto, e um código opcional que substitui o padrão.
    /// </remarks>
    public static class ComparisonRuleExtensions
    {
        /// <summary>Exige valor maior que <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Para números, datas e outros tipos de valor comparáveis.</remarks>
        public static IRuleBuilder<T, TField> GreaterThan<T, TField>(this IRuleBuilder<T, TField> builder, TField value, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new GreaterThanRule<T, TField>(_ => value), message, code);

        /// <summary>Exige valor maior que <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Para números, datas e outros tipos de valor comparáveis.</remarks>
        public static IRuleBuilder<T, TField> GreaterThan<T, TField>(this IRuleBuilder<T, TField> builder, TField value, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new GreaterThanRule<T, TField>(_ => value), message, code);

        /// <summary>Exige valor maior que <paramref name="value"/>, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> GreaterThan<T, TField>(this IRuleBuilder<T, TField?> builder, TField value, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new GreaterThanRule<T, TField>(_ => value)), message, code);

        /// <summary>Exige valor maior que <paramref name="value"/>, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> GreaterThan<T, TField>(this IRuleBuilder<T, TField?> builder, TField value, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new GreaterThanRule<T, TField>(_ => value)), message, code);

        /// <summary>Exige valor maior que o de outro campo do objeto, como <c>x =&gt; x.SalaryCap</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>A comparação é feita no momento da validação.</remarks>
        public static IRuleBuilder<T, TField> GreaterThan<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField> other, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new GreaterThanRule<T, TField>(other), message, code);

        /// <summary>Exige valor maior que o de outro campo do objeto, como <c>x =&gt; x.SalaryCap</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>A comparação é feita no momento da validação.</remarks>
        public static IRuleBuilder<T, TField> GreaterThan<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField> other, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new GreaterThanRule<T, TField>(other), message, code);

        /// <summary>Exige valor maior que o de outro campo do objeto, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> GreaterThan<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, TField> other, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new GreaterThanRule<T, TField>(other)), message, code);

        /// <summary>Exige valor maior que o de outro campo do objeto, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> GreaterThan<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, TField> other, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new GreaterThanRule<T, TField>(other)), message, code);

        /// <summary>Exige valor maior ou igual a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Para números, datas e outros tipos de valor comparáveis.</remarks>
        public static IRuleBuilder<T, TField> GreaterThanOrEqual<T, TField>(this IRuleBuilder<T, TField> builder, TField value, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new GreaterThanOrEqualRule<T, TField>(_ => value), message, code);

        /// <summary>Exige valor maior ou igual a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Para números, datas e outros tipos de valor comparáveis.</remarks>
        public static IRuleBuilder<T, TField> GreaterThanOrEqual<T, TField>(this IRuleBuilder<T, TField> builder, TField value, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new GreaterThanOrEqualRule<T, TField>(_ => value), message, code);

        /// <summary>Exige valor maior ou igual a <paramref name="value"/>, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> GreaterThanOrEqual<T, TField>(this IRuleBuilder<T, TField?> builder, TField value, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new GreaterThanOrEqualRule<T, TField>(_ => value)), message, code);

        /// <summary>Exige valor maior ou igual a <paramref name="value"/>, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> GreaterThanOrEqual<T, TField>(this IRuleBuilder<T, TField?> builder, TField value, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new GreaterThanOrEqualRule<T, TField>(_ => value)), message, code);

        /// <summary>Exige valor maior ou igual a o de outro campo do objeto, como <c>x =&gt; x.SalaryCap</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>A comparação é feita no momento da validação.</remarks>
        public static IRuleBuilder<T, TField> GreaterThanOrEqual<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField> other, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new GreaterThanOrEqualRule<T, TField>(other), message, code);

        /// <summary>Exige valor maior ou igual a o de outro campo do objeto, como <c>x =&gt; x.SalaryCap</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>A comparação é feita no momento da validação.</remarks>
        public static IRuleBuilder<T, TField> GreaterThanOrEqual<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField> other, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new GreaterThanOrEqualRule<T, TField>(other), message, code);

        /// <summary>Exige valor maior ou igual a o de outro campo do objeto, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> GreaterThanOrEqual<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, TField> other, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new GreaterThanOrEqualRule<T, TField>(other)), message, code);

        /// <summary>Exige valor maior ou igual a o de outro campo do objeto, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> GreaterThanOrEqual<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, TField> other, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new GreaterThanOrEqualRule<T, TField>(other)), message, code);

        /// <summary>Exige valor menor que <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Para números, datas e outros tipos de valor comparáveis.</remarks>
        public static IRuleBuilder<T, TField> LessThan<T, TField>(this IRuleBuilder<T, TField> builder, TField value, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new LessThanRule<T, TField>(_ => value), message, code);

        /// <summary>Exige valor menor que <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Para números, datas e outros tipos de valor comparáveis.</remarks>
        public static IRuleBuilder<T, TField> LessThan<T, TField>(this IRuleBuilder<T, TField> builder, TField value, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new LessThanRule<T, TField>(_ => value), message, code);

        /// <summary>Exige valor menor que <paramref name="value"/>, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> LessThan<T, TField>(this IRuleBuilder<T, TField?> builder, TField value, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new LessThanRule<T, TField>(_ => value)), message, code);

        /// <summary>Exige valor menor que <paramref name="value"/>, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> LessThan<T, TField>(this IRuleBuilder<T, TField?> builder, TField value, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new LessThanRule<T, TField>(_ => value)), message, code);

        /// <summary>Exige valor menor que o de outro campo do objeto, como <c>x =&gt; x.SalaryCap</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>A comparação é feita no momento da validação.</remarks>
        public static IRuleBuilder<T, TField> LessThan<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField> other, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new LessThanRule<T, TField>(other), message, code);

        /// <summary>Exige valor menor que o de outro campo do objeto, como <c>x =&gt; x.SalaryCap</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>A comparação é feita no momento da validação.</remarks>
        public static IRuleBuilder<T, TField> LessThan<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField> other, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new LessThanRule<T, TField>(other), message, code);

        /// <summary>Exige valor menor que o de outro campo do objeto, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> LessThan<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, TField> other, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new LessThanRule<T, TField>(other)), message, code);

        /// <summary>Exige valor menor que o de outro campo do objeto, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> LessThan<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, TField> other, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new LessThanRule<T, TField>(other)), message, code);

        /// <summary>Exige valor menor ou igual a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Para números, datas e outros tipos de valor comparáveis.</remarks>
        public static IRuleBuilder<T, TField> LessThanOrEqual<T, TField>(this IRuleBuilder<T, TField> builder, TField value, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new LessThanOrEqualRule<T, TField>(_ => value), message, code);

        /// <summary>Exige valor menor ou igual a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Para números, datas e outros tipos de valor comparáveis.</remarks>
        public static IRuleBuilder<T, TField> LessThanOrEqual<T, TField>(this IRuleBuilder<T, TField> builder, TField value, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new LessThanOrEqualRule<T, TField>(_ => value), message, code);

        /// <summary>Exige valor menor ou igual a <paramref name="value"/>, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> LessThanOrEqual<T, TField>(this IRuleBuilder<T, TField?> builder, TField value, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new LessThanOrEqualRule<T, TField>(_ => value)), message, code);

        /// <summary>Exige valor menor ou igual a <paramref name="value"/>, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> LessThanOrEqual<T, TField>(this IRuleBuilder<T, TField?> builder, TField value, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new LessThanOrEqualRule<T, TField>(_ => value)), message, code);

        /// <summary>Exige valor menor ou igual a o de outro campo do objeto, como <c>x =&gt; x.SalaryCap</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>A comparação é feita no momento da validação.</remarks>
        public static IRuleBuilder<T, TField> LessThanOrEqual<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField> other, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new LessThanOrEqualRule<T, TField>(other), message, code);

        /// <summary>Exige valor menor ou igual a o de outro campo do objeto, como <c>x =&gt; x.SalaryCap</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>A comparação é feita no momento da validação.</remarks>
        public static IRuleBuilder<T, TField> LessThanOrEqual<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField> other, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new LessThanOrEqualRule<T, TField>(other), message, code);

        /// <summary>Exige valor menor ou igual a o de outro campo do objeto, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> LessThanOrEqual<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, TField> other, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new LessThanOrEqualRule<T, TField>(other)), message, code);

        /// <summary>Exige valor menor ou igual a o de outro campo do objeto, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> LessThanOrEqual<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, TField> other, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new LessThanOrEqualRule<T, TField>(other)), message, code);

        /// <summary>Exige valor igual a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Equal"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Usa o comparador de igualdade padrão do tipo (ordinal para textos). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField> Equal<T, TField>(this IRuleBuilder<T, TField> builder, TField value, string? message = null, string? code = null)
            => Apply.Rule<T, TField>(builder, new EqualRule<T, TField>(_ => value), message, code);

        /// <summary>Exige valor igual a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Equal"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Usa o comparador de igualdade padrão do tipo (ordinal para textos). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField> Equal<T, TField>(this IRuleBuilder<T, TField> builder, TField value, Func<T, string> message, string? code = null)
            => Apply.Rule<T, TField>(builder, new EqualRule<T, TField>(_ => value), message, code);

        /// <summary>Exige valor igual a o de outro campo do objeto, como <c>x =&gt; x.PasswordConfirmation</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Equal"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>Usa o comparador de igualdade padrão do tipo (ordinal para textos). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField> Equal<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField> other, string? message = null, string? code = null)
            => Apply.Rule<T, TField>(builder, new EqualRule<T, TField>(other), message, code);

        /// <summary>Exige valor igual a o de outro campo do objeto, como <c>x =&gt; x.PasswordConfirmation</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Equal"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>Usa o comparador de igualdade padrão do tipo (ordinal para textos). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField> Equal<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField> other, Func<T, string> message, string? code = null)
            => Apply.Rule<T, TField>(builder, new EqualRule<T, TField>(other), message, code);

        /// <summary>Exige valor diferente de <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Usa o comparador de igualdade padrão do tipo (ordinal para textos). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField> NotEqual<T, TField>(this IRuleBuilder<T, TField> builder, TField value, string? message = null, string? code = null)
            => Apply.Rule<T, TField>(builder, new NotEqualRule<T, TField>(_ => value), message, code);

        /// <summary>Exige valor diferente de <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Usa o comparador de igualdade padrão do tipo (ordinal para textos). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField> NotEqual<T, TField>(this IRuleBuilder<T, TField> builder, TField value, Func<T, string> message, string? code = null)
            => Apply.Rule<T, TField>(builder, new NotEqualRule<T, TField>(_ => value), message, code);

        /// <summary>Exige valor diferente de o de outro campo do objeto, como <c>x =&gt; x.PasswordConfirmation</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>Usa o comparador de igualdade padrão do tipo (ordinal para textos). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField> NotEqual<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField> other, string? message = null, string? code = null)
            => Apply.Rule<T, TField>(builder, new NotEqualRule<T, TField>(other), message, code);

        /// <summary>Exige valor diferente de o de outro campo do objeto, como <c>x =&gt; x.PasswordConfirmation</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação do objeto, disponível no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>Usa o comparador de igualdade padrão do tipo (ordinal para textos). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField> NotEqual<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField> other, Func<T, string> message, string? code = null)
            => Apply.Rule<T, TField>(builder, new NotEqualRule<T, TField>(other), message, code);

        /// <summary>Exige valor entre <paramref name="min"/> e <paramref name="max"/>, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Menor valor aceito, no marcador <c>{min}</c>.</param>
        /// <param name="max">Maior valor aceito, no marcador <c>{max}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Between"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é menor que <paramref name="min"/>.</exception>
        /// <remarks>Os limites são inclusivos.</remarks>
        public static IRuleBuilder<T, TField> Between<T, TField>(this IRuleBuilder<T, TField> builder, TField min, TField max, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new BetweenRule<T, TField>(min, max), message, code);

        /// <summary>Exige valor entre <paramref name="min"/> e <paramref name="max"/>, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Menor valor aceito, no marcador <c>{min}</c>.</param>
        /// <param name="max">Maior valor aceito, no marcador <c>{max}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Between"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é menor que <paramref name="min"/>.</exception>
        /// <remarks>Os limites são inclusivos.</remarks>
        public static IRuleBuilder<T, TField> Between<T, TField>(this IRuleBuilder<T, TField> builder, TField min, TField max, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, new BetweenRule<T, TField>(min, max), message, code);

        /// <summary>Exige valor entre <paramref name="min"/> e <paramref name="max"/>, inclusive, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Menor valor aceito, no marcador <c>{min}</c>.</param>
        /// <param name="max">Maior valor aceito, no marcador <c>{max}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Between"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é menor que <paramref name="min"/>.</exception>
        /// <remarks>Os limites são inclusivos. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> Between<T, TField>(this IRuleBuilder<T, TField?> builder, TField min, TField max, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new BetweenRule<T, TField>(min, max)), message, code);

        /// <summary>Exige valor entre <paramref name="min"/> e <paramref name="max"/>, inclusive, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Menor valor aceito, no marcador <c>{min}</c>.</param>
        /// <param name="max">Maior valor aceito, no marcador <c>{max}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Between"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é menor que <paramref name="min"/>.</exception>
        /// <remarks>Os limites são inclusivos. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> Between<T, TField>(this IRuleBuilder<T, TField?> builder, TField min, TField max, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(new BetweenRule<T, TField>(min, max)), message, code);

        /// <summary>Exige valor maior que zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Positive"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Zero é o valor padrão do tipo numérico.</remarks>
        public static IRuleBuilder<T, TField> Positive<T, TField>(this IRuleBuilder<T, TField> builder, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, PositiveRule<T, TField>.Instance, message, code);

        /// <summary>Exige valor maior que zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Positive"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Zero é o valor padrão do tipo numérico.</remarks>
        public static IRuleBuilder<T, TField> Positive<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, PositiveRule<T, TField>.Instance, message, code);

        /// <summary>Exige valor maior que zero, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Positive"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Zero é o valor padrão do tipo numérico. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> Positive<T, TField>(this IRuleBuilder<T, TField?> builder, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(PositiveRule<T, TField>.Instance), message, code);

        /// <summary>Exige valor maior que zero, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Positive"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Zero é o valor padrão do tipo numérico. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> Positive<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(PositiveRule<T, TField>.Instance), message, code);

        /// <summary>Exige valor maior ou igual a zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.PositiveOrZero"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Zero é o valor padrão do tipo numérico.</remarks>
        public static IRuleBuilder<T, TField> PositiveOrZero<T, TField>(this IRuleBuilder<T, TField> builder, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, PositiveOrZeroRule<T, TField>.Instance, message, code);

        /// <summary>Exige valor maior ou igual a zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.PositiveOrZero"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Zero é o valor padrão do tipo numérico.</remarks>
        public static IRuleBuilder<T, TField> PositiveOrZero<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, PositiveOrZeroRule<T, TField>.Instance, message, code);

        /// <summary>Exige valor maior ou igual a zero, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.PositiveOrZero"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Zero é o valor padrão do tipo numérico. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> PositiveOrZero<T, TField>(this IRuleBuilder<T, TField?> builder, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(PositiveOrZeroRule<T, TField>.Instance), message, code);

        /// <summary>Exige valor maior ou igual a zero, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.PositiveOrZero"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Zero é o valor padrão do tipo numérico. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> PositiveOrZero<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(PositiveOrZeroRule<T, TField>.Instance), message, code);

        /// <summary>Exige valor menor que zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Negative"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Zero é o valor padrão do tipo numérico.</remarks>
        public static IRuleBuilder<T, TField> Negative<T, TField>(this IRuleBuilder<T, TField> builder, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, NegativeRule<T, TField>.Instance, message, code);

        /// <summary>Exige valor menor que zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Negative"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Zero é o valor padrão do tipo numérico.</remarks>
        public static IRuleBuilder<T, TField> Negative<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField>(builder, NegativeRule<T, TField>.Instance, message, code);

        /// <summary>Exige valor menor que zero, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Negative"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Zero é o valor padrão do tipo numérico. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> Negative<T, TField>(this IRuleBuilder<T, TField?> builder, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(NegativeRule<T, TField>.Instance), message, code);

        /// <summary>Exige valor menor que zero, em campo anulável.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Negative"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Zero é o valor padrão do tipo numérico. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, TField?> Negative<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule<T, TField?>(builder, new NullableRule<T, TField>(NegativeRule<T, TField>.Instance), message, code);
    }
}
