using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using MaatLib.Rules;
using MaatLib.Rules.Comparison;
using MaatLib.Rules.Internal;

namespace MaatLib
{
    /// <summary>Regras de comparação: intervalo aberto, igualdade com comparador, tipos de referência comparáveis, listas e confirmação de campo.</summary>
    /// <remarks>
    /// Complementam <c>Equal</c>, <c>NotEqual</c>, <c>GreaterThan</c>, <c>GreaterThanOrEqual</c>, <c>LessThan</c>, <c>LessThanOrEqual</c> e <c>Between</c> do Core.
    /// <para>Toda regra tem duas sobrecargas: mensagem opcional com marcadores (<c>{field}</c>, <c>{value}</c>, <c>{compare}</c>, <c>{min}</c>,
    /// <c>{max}</c>) e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são métodos de extensão
    /// tipados pelo campo: o compilador impede combinações erradas.</para>
    /// </remarks>
    public static class ComparisonRules
    {
        /// <summary>Exige valor entre <paramref name="min"/> e <paramref name="max"/>, sem incluir os limites.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Limite inferior, excluído, no marcador <c>{min}</c>.</param>
        /// <param name="max">Limite superior, excluído, no marcador <c>{max}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ComparisonErrorCodes.ExclusiveBetween"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ComparisonErrorCodes.ExclusiveBetween"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é menor que <paramref name="min"/>.</exception>
        /// <remarks>Para incluir os limites, use <c>Between</c> do Core. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Rate).ExclusiveBetween(0m, 1m).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> ExclusiveBetween<T, TField>(this IRuleBuilder<T, TField> builder, TField min, TField max, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule(builder, new ExclusiveBetweenRule<T, TField>(min, max), message, code);

        /// <summary>Exige valor entre <paramref name="min"/> e <paramref name="max"/>, sem incluir os limites.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Limite inferior, excluído, no marcador <c>{min}</c>.</param>
        /// <param name="max">Limite superior, excluído, no marcador <c>{max}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ComparisonErrorCodes.ExclusiveBetween"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ComparisonErrorCodes.ExclusiveBetween"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é menor que <paramref name="min"/>.</exception>
        /// <remarks>Para incluir os limites, use <c>Between</c> do Core. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Rate).ExclusiveBetween(0m, 1m).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> ExclusiveBetween<T, TField>(this IRuleBuilder<T, TField> builder, TField min, TField max, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule(builder, new ExclusiveBetweenRule<T, TField>(min, max), message, code);

        /// <summary>Exige valor entre <paramref name="min"/> e <paramref name="max"/>, sem incluir os limites.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Limite inferior, excluído, no marcador <c>{min}</c>.</param>
        /// <param name="max">Limite superior, excluído, no marcador <c>{max}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ComparisonErrorCodes.ExclusiveBetween"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ComparisonErrorCodes.ExclusiveBetween"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é menor que <paramref name="min"/>.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Rate).ExclusiveBetween(0m, 1m).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> ExclusiveBetween<T, TField>(this IRuleBuilder<T, TField?> builder, TField min, TField max, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Nullable(builder, new ExclusiveBetweenRule<T, TField>(min, max), message, code);

        /// <summary>Exige valor entre <paramref name="min"/> e <paramref name="max"/>, sem incluir os limites.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Limite inferior, excluído, no marcador <c>{min}</c>.</param>
        /// <param name="max">Limite superior, excluído, no marcador <c>{max}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ComparisonErrorCodes.ExclusiveBetween"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ComparisonErrorCodes.ExclusiveBetween"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é menor que <paramref name="min"/>.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Rate).ExclusiveBetween(0m, 1m).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> ExclusiveBetween<T, TField>(this IRuleBuilder<T, TField?> builder, TField min, TField max, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Nullable(builder, new ExclusiveBetweenRule<T, TField>(min, max), message, code);

        /// <summary>Exige valor igual de <paramref name="value"/>, segundo o comparador informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="comparer">Comparador de igualdade, como <see cref="StringComparer.OrdinalIgnoreCase"/>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Equal"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.Equal"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="comparer"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Login).Equal("admin", StringComparer.OrdinalIgnoreCase).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> Equal<T, TField>(this IRuleBuilder<T, TField> builder, TField value, IEqualityComparer<TField> comparer, string? message = null, string? code = null)
            => Apply.Rule(builder, new ComparerEqualityRule<T, TField>(_ => value, comparer, true), message, code);

        /// <summary>Exige valor igual de <paramref name="value"/>, segundo o comparador informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="comparer">Comparador de igualdade, como <see cref="StringComparer.OrdinalIgnoreCase"/>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Equal"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.Equal"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="comparer"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Login).Equal("admin", StringComparer.OrdinalIgnoreCase).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> Equal<T, TField>(this IRuleBuilder<T, TField> builder, TField value, IEqualityComparer<TField> comparer, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new ComparerEqualityRule<T, TField>(_ => value, comparer, true), message, code);

        /// <summary>Exige valor igual do de outro campo, segundo o comparador informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação de outro campo.</param>
        /// <param name="comparer">Comparador de igualdade.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Equal"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.Equal"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/> ou <paramref name="comparer"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Email).Equal(x =&gt; x.BackupEmail, StringComparer.OrdinalIgnoreCase).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> Equal<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField> other, IEqualityComparer<TField> comparer, string? message = null, string? code = null)
            => Apply.Rule(builder, new ComparerEqualityRule<T, TField>(other, comparer, true), message, code);

        /// <summary>Exige valor igual do de outro campo, segundo o comparador informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação de outro campo.</param>
        /// <param name="comparer">Comparador de igualdade.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Equal"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.Equal"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/>, <paramref name="comparer"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Email).Equal(x =&gt; x.BackupEmail, StringComparer.OrdinalIgnoreCase).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> Equal<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField> other, IEqualityComparer<TField> comparer, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new ComparerEqualityRule<T, TField>(other, comparer, true), message, code);

        /// <summary>Exige valor diferente de <paramref name="value"/>, segundo o comparador informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="comparer">Comparador de igualdade, como <see cref="StringComparer.OrdinalIgnoreCase"/>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.NotEqual"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="comparer"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Login).NotEqual("admin", StringComparer.OrdinalIgnoreCase).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> NotEqual<T, TField>(this IRuleBuilder<T, TField> builder, TField value, IEqualityComparer<TField> comparer, string? message = null, string? code = null)
            => Apply.Rule(builder, new ComparerEqualityRule<T, TField>(_ => value, comparer, false), message, code);

        /// <summary>Exige valor diferente de <paramref name="value"/>, segundo o comparador informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="comparer">Comparador de igualdade, como <see cref="StringComparer.OrdinalIgnoreCase"/>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.NotEqual"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="comparer"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Login).NotEqual("admin", StringComparer.OrdinalIgnoreCase).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> NotEqual<T, TField>(this IRuleBuilder<T, TField> builder, TField value, IEqualityComparer<TField> comparer, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new ComparerEqualityRule<T, TField>(_ => value, comparer, false), message, code);

        /// <summary>Exige valor diferente do de outro campo, segundo o comparador informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação de outro campo.</param>
        /// <param name="comparer">Comparador de igualdade.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.NotEqual"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/> ou <paramref name="comparer"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Email).NotEqual(x =&gt; x.BackupEmail, StringComparer.OrdinalIgnoreCase).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> NotEqual<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField> other, IEqualityComparer<TField> comparer, string? message = null, string? code = null)
            => Apply.Rule(builder, new ComparerEqualityRule<T, TField>(other, comparer, false), message, code);

        /// <summary>Exige valor diferente do de outro campo, segundo o comparador informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação de outro campo.</param>
        /// <param name="comparer">Comparador de igualdade.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.NotEqual"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/>, <paramref name="comparer"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Email).NotEqual(x =&gt; x.BackupEmail, StringComparer.OrdinalIgnoreCase).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> NotEqual<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField> other, IEqualityComparer<TField> comparer, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new ComparerEqualityRule<T, TField>(other, comparer, false), message, code);

        /// <summary>Exige valor maior que <paramref name="value"/>, para tipos de referência comparáveis, como <see cref="string"/> e <see cref="Version"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.GreaterThan"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Amplia a regra do Core, que atende tipos de valor. Valor de comparação nulo desliga a regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(package).Field(x =&gt; x.Version).GreaterThan(new Version(1, 0)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> GreaterThan<T, TField>(this IRuleBuilder<T, TField?> builder, TField value, string? message = null, string? code = null)
            where TField : class, IComparable<TField>
            => Apply.Rule(builder, new ReferenceComparisonRule<T, TField>(_ => value, Relation.GreaterThan), message, code);

        /// <summary>Exige valor maior que <paramref name="value"/>, para tipos de referência comparáveis, como <see cref="string"/> e <see cref="Version"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.GreaterThan"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Amplia a regra do Core, que atende tipos de valor. Valor de comparação nulo desliga a regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(package).Field(x =&gt; x.Version).GreaterThan(new Version(1, 0)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> GreaterThan<T, TField>(this IRuleBuilder<T, TField?> builder, TField value, Func<T, string> message, string? code = null)
            where TField : class, IComparable<TField>
            => Apply.Rule(builder, new ReferenceComparisonRule<T, TField>(_ => value, Relation.GreaterThan), message, code);

        /// <summary>Exige valor maior que o de outro campo, para tipos de referência comparáveis.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação de outro campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.GreaterThan"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>Amplia a regra do Core, que atende tipos de valor. Valor de comparação nulo desliga a regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(package).Field(x =&gt; x.Version).GreaterThan(x =&gt; x.MinimumVersion).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> GreaterThan<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, TField?> other, string? message = null, string? code = null)
            where TField : class, IComparable<TField>
            => Apply.Rule(builder, new ReferenceComparisonRule<T, TField>(other, Relation.GreaterThan), message, code);

        /// <summary>Exige valor maior que o de outro campo, para tipos de referência comparáveis.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação de outro campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.GreaterThan"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Amplia a regra do Core, que atende tipos de valor. Valor de comparação nulo desliga a regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(package).Field(x =&gt; x.Version).GreaterThan(x =&gt; x.MinimumVersion).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> GreaterThan<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, TField?> other, Func<T, string> message, string? code = null)
            where TField : class, IComparable<TField>
            => Apply.Rule(builder, new ReferenceComparisonRule<T, TField>(other, Relation.GreaterThan), message, code);

        /// <summary>Exige valor maior ou igual a <paramref name="value"/>, para tipos de referência comparáveis, como <see cref="string"/> e <see cref="Version"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.GreaterThanOrEqual"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Amplia a regra do Core, que atende tipos de valor. Valor de comparação nulo desliga a regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(package).Field(x =&gt; x.Version).GreaterThanOrEqual(new Version(1, 0)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> GreaterThanOrEqual<T, TField>(this IRuleBuilder<T, TField?> builder, TField value, string? message = null, string? code = null)
            where TField : class, IComparable<TField>
            => Apply.Rule(builder, new ReferenceComparisonRule<T, TField>(_ => value, Relation.GreaterThanOrEqual), message, code);

        /// <summary>Exige valor maior ou igual a <paramref name="value"/>, para tipos de referência comparáveis, como <see cref="string"/> e <see cref="Version"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.GreaterThanOrEqual"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Amplia a regra do Core, que atende tipos de valor. Valor de comparação nulo desliga a regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(package).Field(x =&gt; x.Version).GreaterThanOrEqual(new Version(1, 0)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> GreaterThanOrEqual<T, TField>(this IRuleBuilder<T, TField?> builder, TField value, Func<T, string> message, string? code = null)
            where TField : class, IComparable<TField>
            => Apply.Rule(builder, new ReferenceComparisonRule<T, TField>(_ => value, Relation.GreaterThanOrEqual), message, code);

        /// <summary>Exige valor maior ou igual a o de outro campo, para tipos de referência comparáveis.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação de outro campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.GreaterThanOrEqual"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>Amplia a regra do Core, que atende tipos de valor. Valor de comparação nulo desliga a regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(package).Field(x =&gt; x.Version).GreaterThanOrEqual(x =&gt; x.MinimumVersion).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> GreaterThanOrEqual<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, TField?> other, string? message = null, string? code = null)
            where TField : class, IComparable<TField>
            => Apply.Rule(builder, new ReferenceComparisonRule<T, TField>(other, Relation.GreaterThanOrEqual), message, code);

        /// <summary>Exige valor maior ou igual a o de outro campo, para tipos de referência comparáveis.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação de outro campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.GreaterThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.GreaterThanOrEqual"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Amplia a regra do Core, que atende tipos de valor. Valor de comparação nulo desliga a regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(package).Field(x =&gt; x.Version).GreaterThanOrEqual(x =&gt; x.MinimumVersion).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> GreaterThanOrEqual<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, TField?> other, Func<T, string> message, string? code = null)
            where TField : class, IComparable<TField>
            => Apply.Rule(builder, new ReferenceComparisonRule<T, TField>(other, Relation.GreaterThanOrEqual), message, code);

        /// <summary>Exige valor menor que <paramref name="value"/>, para tipos de referência comparáveis, como <see cref="string"/> e <see cref="Version"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.LessThan"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Amplia a regra do Core, que atende tipos de valor. Valor de comparação nulo desliga a regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(package).Field(x =&gt; x.Version).LessThan(new Version(1, 0)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> LessThan<T, TField>(this IRuleBuilder<T, TField?> builder, TField value, string? message = null, string? code = null)
            where TField : class, IComparable<TField>
            => Apply.Rule(builder, new ReferenceComparisonRule<T, TField>(_ => value, Relation.LessThan), message, code);

        /// <summary>Exige valor menor que <paramref name="value"/>, para tipos de referência comparáveis, como <see cref="string"/> e <see cref="Version"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.LessThan"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Amplia a regra do Core, que atende tipos de valor. Valor de comparação nulo desliga a regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(package).Field(x =&gt; x.Version).LessThan(new Version(1, 0)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> LessThan<T, TField>(this IRuleBuilder<T, TField?> builder, TField value, Func<T, string> message, string? code = null)
            where TField : class, IComparable<TField>
            => Apply.Rule(builder, new ReferenceComparisonRule<T, TField>(_ => value, Relation.LessThan), message, code);

        /// <summary>Exige valor menor que o de outro campo, para tipos de referência comparáveis.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação de outro campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.LessThan"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>Amplia a regra do Core, que atende tipos de valor. Valor de comparação nulo desliga a regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(package).Field(x =&gt; x.Version).LessThan(x =&gt; x.MinimumVersion).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> LessThan<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, TField?> other, string? message = null, string? code = null)
            where TField : class, IComparable<TField>
            => Apply.Rule(builder, new ReferenceComparisonRule<T, TField>(other, Relation.LessThan), message, code);

        /// <summary>Exige valor menor que o de outro campo, para tipos de referência comparáveis.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação de outro campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThan"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.LessThan"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Amplia a regra do Core, que atende tipos de valor. Valor de comparação nulo desliga a regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(package).Field(x =&gt; x.Version).LessThan(x =&gt; x.MinimumVersion).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> LessThan<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, TField?> other, Func<T, string> message, string? code = null)
            where TField : class, IComparable<TField>
            => Apply.Rule(builder, new ReferenceComparisonRule<T, TField>(other, Relation.LessThan), message, code);

        /// <summary>Exige valor menor ou igual a <paramref name="value"/>, para tipos de referência comparáveis, como <see cref="string"/> e <see cref="Version"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.LessThanOrEqual"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Amplia a regra do Core, que atende tipos de valor. Valor de comparação nulo desliga a regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(package).Field(x =&gt; x.Version).LessThanOrEqual(new Version(1, 0)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> LessThanOrEqual<T, TField>(this IRuleBuilder<T, TField?> builder, TField value, string? message = null, string? code = null)
            where TField : class, IComparable<TField>
            => Apply.Rule(builder, new ReferenceComparisonRule<T, TField>(_ => value, Relation.LessThanOrEqual), message, code);

        /// <summary>Exige valor menor ou igual a <paramref name="value"/>, para tipos de referência comparáveis, como <see cref="string"/> e <see cref="Version"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Valor de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.LessThanOrEqual"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Amplia a regra do Core, que atende tipos de valor. Valor de comparação nulo desliga a regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(package).Field(x =&gt; x.Version).LessThanOrEqual(new Version(1, 0)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> LessThanOrEqual<T, TField>(this IRuleBuilder<T, TField?> builder, TField value, Func<T, string> message, string? code = null)
            where TField : class, IComparable<TField>
            => Apply.Rule(builder, new ReferenceComparisonRule<T, TField>(_ => value, Relation.LessThanOrEqual), message, code);

        /// <summary>Exige valor menor ou igual a o de outro campo, para tipos de referência comparáveis.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação de outro campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.LessThanOrEqual"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>Amplia a regra do Core, que atende tipos de valor. Valor de comparação nulo desliga a regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(package).Field(x =&gt; x.Version).LessThanOrEqual(x =&gt; x.MinimumVersion).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> LessThanOrEqual<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, TField?> other, string? message = null, string? code = null)
            where TField : class, IComparable<TField>
            => Apply.Rule(builder, new ReferenceComparisonRule<T, TField>(other, Relation.LessThanOrEqual), message, code);

        /// <summary>Exige valor menor ou igual a o de outro campo, para tipos de referência comparáveis.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o valor de comparação de outro campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.LessThanOrEqual"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.LessThanOrEqual"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Amplia a regra do Core, que atende tipos de valor. Valor de comparação nulo desliga a regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(package).Field(x =&gt; x.Version).LessThanOrEqual(x =&gt; x.MinimumVersion).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> LessThanOrEqual<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, TField?> other, Func<T, string> message, string? code = null)
            where TField : class, IComparable<TField>
            => Apply.Rule(builder, new ReferenceComparisonRule<T, TField>(other, Relation.LessThanOrEqual), message, code);

        /// <summary>Exige valor presente na lista. Usa a igualdade padrão do tipo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="values">Valores da lista, ao menos um, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ComparisonErrorCodes.In"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ComparisonErrorCodes.In"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="values"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="values"/> está vazio.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.State).In(new[] { "SP", "RJ" }).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> In<T, TField>(this IRuleBuilder<T, TField> builder, IEnumerable<TField> values, string? message = null, string? code = null)
            => Apply.Rule(builder, new InRule<T, TField>(values, null, true), message, code);

        /// <summary>Exige valor presente na lista. Usa a igualdade padrão do tipo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="values">Valores da lista, ao menos um, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ComparisonErrorCodes.In"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ComparisonErrorCodes.In"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="values"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="values"/> está vazio.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.State).In(new[] { "SP", "RJ" }).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> In<T, TField>(this IRuleBuilder<T, TField> builder, IEnumerable<TField> values, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new InRule<T, TField>(values, null, true), message, code);

        /// <summary>Exige valor presente na lista. Usa o comparador informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="values">Valores da lista, ao menos um, no marcador <c>{compare}</c>.</param>
        /// <param name="comparer">Comparador de igualdade.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ComparisonErrorCodes.In"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ComparisonErrorCodes.In"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="values"/> ou <paramref name="comparer"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="values"/> está vazio.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.State).In(new[] { "SP", "RJ" }, StringComparer.OrdinalIgnoreCase).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> In<T, TField>(this IRuleBuilder<T, TField> builder, IEnumerable<TField> values, IEqualityComparer<TField> comparer, string? message = null, string? code = null)
            => Apply.Rule(builder, new InRule<T, TField>(values, Guard.NotNull(comparer, nameof(comparer)), true), message, code);

        /// <summary>Exige valor presente na lista. Usa o comparador informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="values">Valores da lista, ao menos um, no marcador <c>{compare}</c>.</param>
        /// <param name="comparer">Comparador de igualdade.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ComparisonErrorCodes.In"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ComparisonErrorCodes.In"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="values"/>, <paramref name="comparer"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="values"/> está vazio.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.State).In(new[] { "SP", "RJ" }, StringComparer.OrdinalIgnoreCase).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> In<T, TField>(this IRuleBuilder<T, TField> builder, IEnumerable<TField> values, IEqualityComparer<TField> comparer, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new InRule<T, TField>(values, Guard.NotNull(comparer, nameof(comparer)), true), message, code);

        /// <summary>Exige valor fora da lista. Usa a igualdade padrão do tipo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="values">Valores da lista, ao menos um, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ComparisonErrorCodes.NotIn"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ComparisonErrorCodes.NotIn"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="values"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="values"/> está vazio.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.State).NotIn(new[] { "SP", "RJ" }).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> NotIn<T, TField>(this IRuleBuilder<T, TField> builder, IEnumerable<TField> values, string? message = null, string? code = null)
            => Apply.Rule(builder, new InRule<T, TField>(values, null, false), message, code);

        /// <summary>Exige valor fora da lista. Usa a igualdade padrão do tipo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="values">Valores da lista, ao menos um, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ComparisonErrorCodes.NotIn"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ComparisonErrorCodes.NotIn"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="values"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="values"/> está vazio.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.State).NotIn(new[] { "SP", "RJ" }).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> NotIn<T, TField>(this IRuleBuilder<T, TField> builder, IEnumerable<TField> values, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new InRule<T, TField>(values, null, false), message, code);

        /// <summary>Exige valor fora da lista. Usa o comparador informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="values">Valores da lista, ao menos um, no marcador <c>{compare}</c>.</param>
        /// <param name="comparer">Comparador de igualdade.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ComparisonErrorCodes.NotIn"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ComparisonErrorCodes.NotIn"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="values"/> ou <paramref name="comparer"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="values"/> está vazio.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.State).NotIn(new[] { "SP", "RJ" }, StringComparer.OrdinalIgnoreCase).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> NotIn<T, TField>(this IRuleBuilder<T, TField> builder, IEnumerable<TField> values, IEqualityComparer<TField> comparer, string? message = null, string? code = null)
            => Apply.Rule(builder, new InRule<T, TField>(values, Guard.NotNull(comparer, nameof(comparer)), false), message, code);

        /// <summary>Exige valor fora da lista. Usa o comparador informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="values">Valores da lista, ao menos um, no marcador <c>{compare}</c>.</param>
        /// <param name="comparer">Comparador de igualdade.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ComparisonErrorCodes.NotIn"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ComparisonErrorCodes.NotIn"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="values"/>, <paramref name="comparer"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="values"/> está vazio.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.State).NotIn(new[] { "SP", "RJ" }, StringComparer.OrdinalIgnoreCase).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> NotIn<T, TField>(this IRuleBuilder<T, TField> builder, IEnumerable<TField> values, IEqualityComparer<TField> comparer, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new InRule<T, TField>(values, Guard.NotNull(comparer, nameof(comparer)), false), message, code);

        /// <summary>Exige valor igual ao de outro campo, como na confirmação de senha ou de e-mail.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Acesso direto ao outro campo, como <c>x =&gt; x.ConfirmPassword</c>. O nome dele vai para <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ComparisonErrorCodes.EqualTo"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ComparisonErrorCodes.EqualTo"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="other"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="other"/> não é acesso direto a membro.</exception>
        /// <remarks>A expressão é compilada uma vez e guardada em cache. O valor do outro campo nunca entra na mensagem, para não expor senhas. Dois nulos são iguais.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(signUp).Field(x =&gt; x.Password).EqualTo(x =&gt; x.ConfirmPassword).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> EqualTo<T, TField>(this IRuleBuilder<T, TField> builder, Expression<Func<T, TField>> other, string? message = null, string? code = null)
            => Apply.Rule(builder, new EqualToRule<T, TField>(other), message, code);

        /// <summary>Exige valor igual ao de outro campo, como na confirmação de senha ou de e-mail.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Acesso direto ao outro campo, como <c>x =&gt; x.ConfirmPassword</c>. O nome dele vai para <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ComparisonErrorCodes.EqualTo"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ComparisonErrorCodes.EqualTo"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="other"/> não é acesso direto a membro.</exception>
        /// <remarks>A expressão é compilada uma vez e guardada em cache. O valor do outro campo nunca entra na mensagem, para não expor senhas. Dois nulos são iguais.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(signUp).Field(x =&gt; x.Password).EqualTo(x =&gt; x.ConfirmPassword).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> EqualTo<T, TField>(this IRuleBuilder<T, TField> builder, Expression<Func<T, TField>> other, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new EqualToRule<T, TField>(other), message, code);
    }
}
