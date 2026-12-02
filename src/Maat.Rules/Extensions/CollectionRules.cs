using System;
using System.Collections;
using System.Collections.Generic;
using MaatLib.Rules;
using MaatLib.Rules.Collections;
using MaatLib.Rules.Internal;

namespace MaatLib
{
    /// <summary>Regras de coleções: quantidade, nulos, unicidade, pertinência, quantificadores, ordem e validação de cada item.</summary>
    /// <remarks>
    /// Regras de quantidade e nulos aceitam qualquer <see cref="IEnumerable"/>; as demais usam o tipo dos itens, inferido do campo.
    /// <para>Toda regra tem duas sobrecargas: mensagem opcional com marcadores (<c>{field}</c>, <c>{value}</c>, <c>{compare}</c>, <c>{min}</c>,
    /// <c>{max}</c>) e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são métodos de extensão
    /// tipados pelo campo: o compilador impede combinações erradas.</para>
    /// </remarks>
    public static class CollectionRules
    {
        /// <summary>Exige quantidade de itens entre <paramref name="min"/> e <paramref name="max"/>, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Mínimo de itens, no marcador <c>{min}</c>.</param>
        /// <param name="max">Máximo de itens, no marcador <c>{max}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.Count"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.Count"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="min"/> é negativo ou <paramref name="max"/> é menor que <paramref name="min"/>.</exception>
        /// <remarks>A quantidade atual fica no marcador <c>{count}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Items).Count(1, 990).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> Count<T, TField>(this IRuleBuilder<T, TField> builder, int min, int max, string? message = null, string? code = null)
            where TField : class?, IEnumerable?
            => Apply.Rule<T, TField>(builder, CountRule<T>.Between(min, max), message, code);

        /// <summary>Exige quantidade de itens entre <paramref name="min"/> e <paramref name="max"/>, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Mínimo de itens, no marcador <c>{min}</c>.</param>
        /// <param name="max">Máximo de itens, no marcador <c>{max}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.Count"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.Count"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="min"/> é negativo ou <paramref name="max"/> é menor que <paramref name="min"/>.</exception>
        /// <remarks>A quantidade atual fica no marcador <c>{count}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Items).Count(1, 990).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> Count<T, TField>(this IRuleBuilder<T, TField> builder, int min, int max, Func<T, string> message, string? code = null)
            where TField : class?, IEnumerable?
            => Apply.Rule<T, TField>(builder, CountRule<T>.Between(min, max), message, code);

        /// <summary>Exige ao menos <paramref name="min"/> itens.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Mínimo de itens, no marcador <c>{min}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.MinCount"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.MinCount"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="min"/> é negativo.</exception>
        /// <remarks>A quantidade atual fica no marcador <c>{count}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Items).MinCount(1).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> MinCount<T, TField>(this IRuleBuilder<T, TField> builder, int min, string? message = null, string? code = null)
            where TField : class?, IEnumerable?
            => Apply.Rule<T, TField>(builder, CountRule<T>.AtLeast(min), message, code);

        /// <summary>Exige ao menos <paramref name="min"/> itens.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Mínimo de itens, no marcador <c>{min}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.MinCount"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.MinCount"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="min"/> é negativo.</exception>
        /// <remarks>A quantidade atual fica no marcador <c>{count}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Items).MinCount(1).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> MinCount<T, TField>(this IRuleBuilder<T, TField> builder, int min, Func<T, string> message, string? code = null)
            where TField : class?, IEnumerable?
            => Apply.Rule<T, TField>(builder, CountRule<T>.AtLeast(min), message, code);

        /// <summary>Exige no máximo <paramref name="max"/> itens.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="max">Máximo de itens, no marcador <c>{max}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.MaxCount"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.MaxCount"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é negativo.</exception>
        /// <remarks>A quantidade atual fica no marcador <c>{count}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Items).MaxCount(990).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> MaxCount<T, TField>(this IRuleBuilder<T, TField> builder, int max, string? message = null, string? code = null)
            where TField : class?, IEnumerable?
            => Apply.Rule<T, TField>(builder, CountRule<T>.AtMost(max), message, code);

        /// <summary>Exige no máximo <paramref name="max"/> itens.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="max">Máximo de itens, no marcador <c>{max}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.MaxCount"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.MaxCount"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é negativo.</exception>
        /// <remarks>A quantidade atual fica no marcador <c>{count}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Items).MaxCount(990).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> MaxCount<T, TField>(this IRuleBuilder<T, TField> builder, int max, Func<T, string> message, string? code = null)
            where TField : class?, IEnumerable?
            => Apply.Rule<T, TField>(builder, CountRule<T>.AtMost(max), message, code);

        /// <summary>Exige coleção sem itens nulos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.NoNullItems"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.NoNullItems"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Items).NoNullItems().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> NoNullItems<T, TField>(this IRuleBuilder<T, TField> builder, string? message = null, string? code = null)
            where TField : class?, IEnumerable?
            => Apply.Rule<T, TField>(builder, NoNullItemsRule<T>.Instance, message, code);

        /// <summary>Exige coleção sem itens nulos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.NoNullItems"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.NoNullItems"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Items).NoNullItems().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> NoNullItems<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, string> message, string? code = null)
            where TField : class?, IEnumerable?
            => Apply.Rule<T, TField>(builder, NoNullItemsRule<T>.Instance, message, code);

        /// <summary>Exige chaves únicas entre os itens.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <typeparam name="TKey">Tipo da chave.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="key">Função que lê a chave de cada item, como <c>i =&gt; i.Sku</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.Unique"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.Unique"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="key"/> é nulo.</exception>
        /// <remarks>A primeira chave repetida fica no marcador <c>{compare}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Items).Unique(i =&gt; i.Sku).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> Unique<T, TItem, TKey>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, Func<TItem, TKey> key, string? message = null, string? code = null)
            => Apply.Rule(builder, new UniqueRule<T, TItem, TKey>(key), message, code);

        /// <summary>Exige chaves únicas entre os itens.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <typeparam name="TKey">Tipo da chave.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="key">Função que lê a chave de cada item, como <c>i =&gt; i.Sku</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.Unique"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.Unique"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="key"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>A primeira chave repetida fica no marcador <c>{compare}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Items).Unique(i =&gt; i.Sku).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> Unique<T, TItem, TKey>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, Func<TItem, TKey> key, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new UniqueRule<T, TItem, TKey>(key), message, code);

        /// <summary>Exige itens únicos, pela igualdade padrão do tipo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.Unique"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.Unique"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>O primeiro item repetido fica no marcador <c>{compare}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Roles).Unique().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> Unique<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, new UniqueRule<T, TItem, TItem>(item => item), message, code);

        /// <summary>Exige itens únicos, pela igualdade padrão do tipo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.Unique"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.Unique"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>O primeiro item repetido fica no marcador <c>{compare}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Roles).Unique().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> Unique<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new UniqueRule<T, TItem, TItem>(item => item), message, code);

        /// <summary>Exige que a coleção contenha <paramref name="item"/>, pela igualdade padrão do tipo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="item">Item procurado, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.ContainsItem"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.ContainsItem"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Roles).ContainsItem("admin").Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> ContainsItem<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, TItem item, string? message = null, string? code = null)
            => Apply.Rule(builder, new ContainsItemRule<T, TItem>(item, true), message, code);

        /// <summary>Exige que a coleção contenha <paramref name="item"/>, pela igualdade padrão do tipo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="item">Item procurado, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.ContainsItem"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.ContainsItem"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Roles).ContainsItem("admin").Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> ContainsItem<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, TItem item, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new ContainsItemRule<T, TItem>(item, true), message, code);

        /// <summary>Exige que a coleção não contenha <paramref name="item"/>, pela igualdade padrão do tipo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="item">Item procurado, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.NotContainsItem"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.NotContainsItem"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Roles).NotContainsItem("admin").Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> NotContainsItem<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, TItem item, string? message = null, string? code = null)
            => Apply.Rule(builder, new ContainsItemRule<T, TItem>(item, false), message, code);

        /// <summary>Exige que a coleção não contenha <paramref name="item"/>, pela igualdade padrão do tipo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="item">Item procurado, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.NotContainsItem"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.NotContainsItem"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Roles).NotContainsItem("admin").Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> NotContainsItem<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, TItem item, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new ContainsItemRule<T, TItem>(item, false), message, code);

        /// <summary>Exige que todos os itens atendam ao predicado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="predicate">Condição sobre cada item.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.All"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.All"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="predicate"/> é nulo.</exception>
        /// <remarks>Coleção vazia é válida. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Items).All(i =&gt; i.Quantity &gt; 0).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> All<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, Func<TItem, bool> predicate, string? message = null, string? code = null)
            => Apply.Rule(builder, new QuantifierRule<T, TItem>(predicate, Quantifier.All), message, code);

        /// <summary>Exige que todos os itens atendam ao predicado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="predicate">Condição sobre cada item.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.All"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.All"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="predicate"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Coleção vazia é válida. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Items).All(i =&gt; i.Quantity &gt; 0).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> All<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, Func<TItem, bool> predicate, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new QuantifierRule<T, TItem>(predicate, Quantifier.All), message, code);

        /// <summary>Exige que pelo menos um item atenda ao predicado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="predicate">Condição sobre cada item.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.Any"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.Any"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="predicate"/> é nulo.</exception>
        /// <remarks>Coleção vazia é inválida. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Items).Any(i =&gt; i.Quantity &gt; 0).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> Any<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, Func<TItem, bool> predicate, string? message = null, string? code = null)
            => Apply.Rule(builder, new QuantifierRule<T, TItem>(predicate, Quantifier.Any), message, code);

        /// <summary>Exige que pelo menos um item atenda ao predicado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="predicate">Condição sobre cada item.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.Any"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.Any"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="predicate"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Coleção vazia é inválida. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Items).Any(i =&gt; i.Quantity &gt; 0).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> Any<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, Func<TItem, bool> predicate, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new QuantifierRule<T, TItem>(predicate, Quantifier.Any), message, code);

        /// <summary>Exige que nenhum item atenda ao predicado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="predicate">Condição sobre cada item.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.None"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.None"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="predicate"/> é nulo.</exception>
        /// <remarks>Coleção vazia é válida. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Items).None(i =&gt; i.Quantity &gt; 0).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> None<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, Func<TItem, bool> predicate, string? message = null, string? code = null)
            => Apply.Rule(builder, new QuantifierRule<T, TItem>(predicate, Quantifier.None), message, code);

        /// <summary>Exige que nenhum item atenda ao predicado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="predicate">Condição sobre cada item.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.None"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.None"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="predicate"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Coleção vazia é válida. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Items).None(i =&gt; i.Quantity &gt; 0).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> None<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, Func<TItem, bool> predicate, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new QuantifierRule<T, TItem>(predicate, Quantifier.None), message, code);

        /// <summary>Exige itens em ordem, pela comparação padrão do tipo. Itens iguais vizinhos são aceitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="direction">Direção exigida; vai para <c>{compare}</c> como "crescente" ou "decrescente".</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.Ordered"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.Ordered"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(plan).Field(x =&gt; x.DueDates).Ordered(SortDirection.Ascending).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> Ordered<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, SortDirection direction, string? message = null, string? code = null)
            => Apply.Rule(builder, new OrderedRule<T, TItem>(null, direction), message, code);

        /// <summary>Exige itens em ordem, pela comparação padrão do tipo. Itens iguais vizinhos são aceitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="direction">Direção exigida; vai para <c>{compare}</c> como "crescente" ou "decrescente".</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.Ordered"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.Ordered"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(plan).Field(x =&gt; x.DueDates).Ordered(SortDirection.Ascending).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> Ordered<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, SortDirection direction, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new OrderedRule<T, TItem>(null, direction), message, code);

        /// <summary>Exige itens em ordem, segundo o comparador informado. Itens iguais vizinhos são aceitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="comparer">Comparador dos itens.</param>
        /// <param name="direction">Direção exigida; vai para <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.Ordered"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.Ordered"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="comparer"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(plan).Field(x =&gt; x.Names).Ordered(StringComparer.Ordinal, SortDirection.Ascending).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> Ordered<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, IComparer<TItem> comparer, SortDirection direction, string? message = null, string? code = null)
            => Apply.Rule(builder, new OrderedRule<T, TItem>(Guard.NotNull(comparer, nameof(comparer)), direction), message, code);

        /// <summary>Exige itens em ordem, segundo o comparador informado. Itens iguais vizinhos são aceitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="comparer">Comparador dos itens.</param>
        /// <param name="direction">Direção exigida; vai para <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CollectionErrorCodes.Ordered"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CollectionErrorCodes.Ordered"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="comparer"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(plan).Field(x =&gt; x.Names).Ordered(StringComparer.Ordinal, SortDirection.Ascending).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> Ordered<T, TItem>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, IComparer<TItem> comparer, SortDirection direction, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new OrderedRule<T, TItem>(Guard.NotNull(comparer, nameof(comparer)), direction), message, code);

        /// <summary>Valida cada item com um contrato. Os erros saem com o índice no campo, como <c>Items[3].Price</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <typeparam name="TOutput">Tipo da saída do contrato.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="contract">Contrato de cada item, como um <c>Contract&lt;TItem&gt;</c>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Os erros são os do contrato de cada item.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="contract"/> é nulo.</exception>
        /// <remarks>Coleção nula e itens nulos não são validados; combine com <c>Required</c> e <c>NoNullItems</c>. Os erros mantêm os códigos e mensagens do contrato do item.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Items).NotEmpty().ForEach(new ItemContract()).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<TItem>?> ForEach<T, TItem, TOutput>(this IRuleBuilder<T, IEnumerable<TItem>?> builder, IValidator<TItem, TOutput> contract)
            => Apply.NotNull(builder).AddContract(new EachItemValidator<TItem, TOutput>(contract));
    }
}
