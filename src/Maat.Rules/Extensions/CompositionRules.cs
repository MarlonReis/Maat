using System;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Rules;
using MaatLib.Rules.Composition;
using MaatLib.Rules.Internal;

namespace MaatLib
{
    /// <summary>Regras de composição: negação, alternativa e predicado assíncrono.</summary>
    /// <remarks>
    /// São válvulas de escape: prefira sempre as regras nomeadas, que têm código e mensagem próprios. <c>Include</c>, para reaproveitar outro contrato do mesmo tipo, fica no Core (<c>IContractBuilder&lt;T&gt;.Include</c>).
    /// <para>Toda regra tem duas sobrecargas: mensagem opcional com marcadores (<c>{field}</c>, <c>{value}</c>, <c>{compare}</c>, <c>{min}</c>,
    /// <c>{max}</c>) e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são métodos de extensão
    /// tipados pelo campo: o compilador impede combinações erradas.</para>
    /// </remarks>
    public static class CompositionRules
    {
        /// <summary>Exige que o valor <b>não</b> atenda a todas as regras informadas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="rules">Regras a negar, como <c>b =&gt; b.Contains("teste", StringComparison.OrdinalIgnoreCase)</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CompositionErrorCodes.Not"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CompositionErrorCodes.Not"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="rules"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="rules"/> não acrescenta nenhuma regra.</exception>
        /// <exception cref="InvalidOperationException"><paramref name="rules"/> usa algo além de regras síncronas, como <c>When</c> ou <c>MustAsync</c>.</exception>
        /// <remarks>Os códigos das regras negadas ficam em <c>{compare}</c>. Prefira uma regra nomeada quando ela existir (por exemplo, <c>NotContains</c>). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Name).Not(b =&gt; b.Contains("teste", StringComparison.OrdinalIgnoreCase)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> Not<T, TField>(this IRuleBuilder<T, TField> builder, Func<IRuleBuilder<T, TField>, IRuleBuilder<T, TField>> rules, string? message = null, string? code = null)
            => Apply.Rule(builder, new NotRule<T, TField>(RuleChain<T, TField>.Capture(rules, nameof(rules))), message, code);

        /// <summary>Exige que o valor <b>não</b> atenda a todas as regras informadas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="rules">Regras a negar, como <c>b =&gt; b.Contains("teste", StringComparison.OrdinalIgnoreCase)</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CompositionErrorCodes.Not"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CompositionErrorCodes.Not"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="rules"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="rules"/> não acrescenta nenhuma regra.</exception>
        /// <exception cref="InvalidOperationException"><paramref name="rules"/> usa algo além de regras síncronas, como <c>When</c> ou <c>MustAsync</c>.</exception>
        /// <remarks>Os códigos das regras negadas ficam em <c>{compare}</c>. Prefira uma regra nomeada quando ela existir (por exemplo, <c>NotContains</c>). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Name).Not(b =&gt; b.Contains("teste", StringComparison.OrdinalIgnoreCase)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> Not<T, TField>(this IRuleBuilder<T, TField> builder, Func<IRuleBuilder<T, TField>, IRuleBuilder<T, TField>> rules, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new NotRule<T, TField>(RuleChain<T, TField>.Capture(rules, nameof(rules))), message, code);

        /// <summary>Exige que o valor atenda a pelo menos uma das duas cadeias de regras.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="first">Primeira alternativa: uma cadeia de regras que precisam passar juntas.</param>
        /// <param name="second">Segunda alternativa.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CompositionErrorCodes.Or"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CompositionErrorCodes.Or"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="first"/> ou <paramref name="second"/> é nulo.</exception>
        /// <exception cref="ArgumentException">Alguma alternativa não acrescenta nenhuma regra.</exception>
        /// <exception cref="InvalidOperationException">Alguma alternativa usa algo além de regras síncronas, como <c>When</c> ou <c>MustAsync</c>.</exception>
        /// <remarks>Os códigos das alternativas ficam em <c>{compare}</c>, separados por <c>|</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(person).Field(x =&gt; x.Document).Or(b =&gt; b.Cpf(), b =&gt; b.Cnpj()).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> Or<T, TField>(this IRuleBuilder<T, TField> builder, Func<IRuleBuilder<T, TField>, IRuleBuilder<T, TField>> first, Func<IRuleBuilder<T, TField>, IRuleBuilder<T, TField>> second, string? message = null, string? code = null)
            => Apply.Rule(builder, new OrRule<T, TField>(RuleChain<T, TField>.Capture(first, nameof(first)), RuleChain<T, TField>.Capture(second, nameof(second))), message, code);

        /// <summary>Exige que o valor atenda a pelo menos uma das duas cadeias de regras.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="first">Primeira alternativa: uma cadeia de regras que precisam passar juntas.</param>
        /// <param name="second">Segunda alternativa.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CompositionErrorCodes.Or"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CompositionErrorCodes.Or"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="first"/>, <paramref name="second"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentException">Alguma alternativa não acrescenta nenhuma regra.</exception>
        /// <exception cref="InvalidOperationException">Alguma alternativa usa algo além de regras síncronas, como <c>When</c> ou <c>MustAsync</c>.</exception>
        /// <remarks>Os códigos das alternativas ficam em <c>{compare}</c>, separados por <c>|</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(person).Field(x =&gt; x.Document).Or(b =&gt; b.Cpf(), b =&gt; b.Cnpj()).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> Or<T, TField>(this IRuleBuilder<T, TField> builder, Func<IRuleBuilder<T, TField>, IRuleBuilder<T, TField>> first, Func<IRuleBuilder<T, TField>, IRuleBuilder<T, TField>> second, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new OrRule<T, TField>(RuleChain<T, TField>.Capture(first, nameof(first)), RuleChain<T, TField>.Capture(second, nameof(second))), message, code);

        /// <summary>Exige que o predicado assíncrono devolva <see langword="true"/>. Executado só por <c>ValidateAsync</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="predicate">Predicado assíncrono sobre o valor, que recebe o token de cancelamento.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.PredicateInvalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.PredicateInvalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="predicate"/> é nulo.</exception>
        /// <remarks>Válvula de escape para consultas de E/S (banco, cache, serviço) feitas pela aplicação; se a condição se repete, crie uma regra nomeada. O predicado recebe também o valor nulo. <c>Validate()</c> em um contrato com <c>MustAsync</c> lança <see cref="InvalidOperationException"/>.</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(user).Field(x =&gt; x.Login).MustAsync((login, token) =&gt; repository.IsFreeAsync(login, token)).ValidateAsync(token);
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> MustAsync<T, TField>(this IRuleBuilder<T, TField> builder, Func<TField, CancellationToken, Task<bool>> predicate, string? message = null, string? code = null)
            => Apply.NotNull(builder).AddAsyncRule(new PredicateAsyncRule<T, TField>(Lift.Value<T, TField>(predicate)), message, code);

        /// <summary>Exige que o predicado assíncrono devolva <see langword="true"/>. Executado só por <c>ValidateAsync</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="predicate">Predicado assíncrono sobre o valor, que recebe o token de cancelamento.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.PredicateInvalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.PredicateInvalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="predicate"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Válvula de escape para consultas de E/S (banco, cache, serviço) feitas pela aplicação; se a condição se repete, crie uma regra nomeada. O predicado recebe também o valor nulo. <c>Validate()</c> em um contrato com <c>MustAsync</c> lança <see cref="InvalidOperationException"/>.</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(user).Field(x =&gt; x.Login).MustAsync((login, token) =&gt; repository.IsFreeAsync(login, token)).ValidateAsync(token);
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> MustAsync<T, TField>(this IRuleBuilder<T, TField> builder, Func<TField, CancellationToken, Task<bool>> predicate, Func<T, string> message, string? code = null)
            => Apply.NotNull(builder).AddAsyncRule(new PredicateAsyncRule<T, TField>(Lift.Value<T, TField>(predicate)), message, code);

        /// <summary>Exige que o predicado assíncrono devolva <see langword="true"/>. Executado só por <c>ValidateAsync</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="predicate">Predicado assíncrono sobre o objeto e o valor, que recebe o token de cancelamento.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.PredicateInvalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.PredicateInvalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="predicate"/> é nulo.</exception>
        /// <remarks>Válvula de escape para consultas de E/S (banco, cache, serviço) feitas pela aplicação; se a condição se repete, crie uma regra nomeada. O predicado recebe também o valor nulo. <c>Validate()</c> em um contrato com <c>MustAsync</c> lança <see cref="InvalidOperationException"/>.</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(user).Field(x =&gt; x.Login).MustAsync((u, login, token) =&gt; repository.IsFreeAsync(u.TenantId, login, token)).ValidateAsync(token);
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> MustAsync<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField, CancellationToken, Task<bool>> predicate, string? message = null, string? code = null)
            => Apply.NotNull(builder).AddAsyncRule(new PredicateAsyncRule<T, TField>(Guard.NotNull(predicate, nameof(predicate))), message, code);

        /// <summary>Exige que o predicado assíncrono devolva <see langword="true"/>. Executado só por <c>ValidateAsync</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="predicate">Predicado assíncrono sobre o objeto e o valor, que recebe o token de cancelamento.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.PredicateInvalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.PredicateInvalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="predicate"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Válvula de escape para consultas de E/S (banco, cache, serviço) feitas pela aplicação; se a condição se repete, crie uma regra nomeada. O predicado recebe também o valor nulo. <c>Validate()</c> em um contrato com <c>MustAsync</c> lança <see cref="InvalidOperationException"/>.</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(user).Field(x =&gt; x.Login).MustAsync((u, login, token) =&gt; repository.IsFreeAsync(u.TenantId, login, token)).ValidateAsync(token);
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> MustAsync<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, TField, CancellationToken, Task<bool>> predicate, Func<T, string> message, string? code = null)
            => Apply.NotNull(builder).AddAsyncRule(new PredicateAsyncRule<T, TField>(Guard.NotNull(predicate, nameof(predicate))), message, code);
    }
}
