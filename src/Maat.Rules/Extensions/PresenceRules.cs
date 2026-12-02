using System;
using MaatLib.Rules;
using MaatLib.Rules.Internal;
using MaatLib.Rules.Presence;

namespace MaatLib
{
    /// <summary>Regras de presença: valor padrão, <c>Nullable&lt;T&gt;</c>, <see cref="Guid"/> vazio e campos opcionais.</summary>
    /// <remarks>
    /// Complementam <c>Required</c>, <c>NotNull</c>, <c>Null</c>, <c>NotEmpty</c> e <c>Empty</c> do Core.
    /// <para>Toda regra tem duas sobrecargas: mensagem opcional com marcadores (<c>{field}</c>, <c>{value}</c>, <c>{compare}</c>, <c>{min}</c>,
    /// <c>{max}</c>) e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são métodos de extensão
    /// tipados pelo campo: o compilador impede combinações erradas.</para>
    /// </remarks>
    public static class PresenceRules
    {
        /// <summary>Exige valor diferente de <c>default(TField)</c>, como 0, <see cref="Guid.Empty"/> ou <see cref="DateTime.MinValue"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PresenceErrorCodes.NotDefault"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PresenceErrorCodes.NotDefault"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Útil para chaves e datas que não podem ficar no valor padrão do tipo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Id).NotDefault().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> NotDefault<T, TField>(this IRuleBuilder<T, TField> builder, string? message = null, string? code = null)
            where TField : struct
            => Apply.Rule(builder, NotDefaultRule<T, TField>.Instance, message, code);

        /// <summary>Exige valor diferente de <c>default(TField)</c>, como 0, <see cref="Guid.Empty"/> ou <see cref="DateTime.MinValue"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PresenceErrorCodes.NotDefault"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PresenceErrorCodes.NotDefault"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Útil para chaves e datas que não podem ficar no valor padrão do tipo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Id).NotDefault().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> NotDefault<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, string> message, string? code = null)
            where TField : struct
            => Apply.Rule(builder, NotDefaultRule<T, TField>.Instance, message, code);

        /// <summary>Exige que o valor, quando informado, seja diferente de <c>default(TField)</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PresenceErrorCodes.NotDefault"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PresenceErrorCodes.NotDefault"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.ParentId).NotDefault().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> NotDefault<T, TField>(this IRuleBuilder<T, TField?> builder, string? message = null, string? code = null)
            where TField : struct
            => Apply.Nullable(builder, NotDefaultRule<T, TField>.Instance, message, code);

        /// <summary>Exige que o valor, quando informado, seja diferente de <c>default(TField)</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PresenceErrorCodes.NotDefault"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PresenceErrorCodes.NotDefault"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.ParentId).NotDefault().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> NotDefault<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, string> message, string? code = null)
            where TField : struct
            => Apply.Nullable(builder, NotDefaultRule<T, TField>.Instance, message, code);

        /// <summary>Exige que o <c>Nullable&lt;TField&gt;</c> tenha valor.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PresenceErrorCodes.HasValue"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PresenceErrorCodes.HasValue"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Equivale a <c>NotNull</c>, com código próprio para campos anuláveis de tipo de valor.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.DeliveryDate).HasValue().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> HasValue<T, TField>(this IRuleBuilder<T, TField?> builder, string? message = null, string? code = null)
            where TField : struct
            => Apply.Rule(builder, HasValueRule<T, TField>.Instance, message, code);

        /// <summary>Exige que o <c>Nullable&lt;TField&gt;</c> tenha valor.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PresenceErrorCodes.HasValue"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PresenceErrorCodes.HasValue"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Equivale a <c>NotNull</c>, com código próprio para campos anuláveis de tipo de valor.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.DeliveryDate).HasValue().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> HasValue<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, string> message, string? code = null)
            where TField : struct
            => Apply.Rule(builder, HasValueRule<T, TField>.Instance, message, code);

        /// <summary>Exige <see cref="Guid"/> diferente de <see cref="Guid.Empty"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotEmpty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.NotEmpty"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks></remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Id).NotEmpty().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, Guid> NotEmpty<T>(this IRuleBuilder<T, Guid> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, NotEmptyGuidRule<T>.Instance, message, code);

        /// <summary>Exige <see cref="Guid"/> diferente de <see cref="Guid.Empty"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotEmpty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.NotEmpty"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks></remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Id).NotEmpty().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, Guid> NotEmpty<T>(this IRuleBuilder<T, Guid> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, NotEmptyGuidRule<T>.Instance, message, code);

        /// <summary>Exige <see cref="Guid"/> informado e diferente de <see cref="Guid.Empty"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotEmpty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.NotEmpty"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é inválido, como no <c>NotEmpty</c> de texto do Core.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.CustomerId).NotEmpty().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, Guid?> NotEmpty<T>(this IRuleBuilder<T, Guid?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, NotEmptyNullableGuidRule<T>.Instance, message, code);

        /// <summary>Exige <see cref="Guid"/> informado e diferente de <see cref="Guid.Empty"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.NotEmpty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.NotEmpty"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é inválido, como no <c>NotEmpty</c> de texto do Core.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.CustomerId).NotEmpty().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, Guid?> NotEmpty<T>(this IRuleBuilder<T, Guid?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, NotEmptyNullableGuidRule<T>.Instance, message, code);

        /// <summary>Exige <see cref="Guid.Empty"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Empty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.Empty"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks></remarks>
        /// <example>
        /// <code>
        /// Maat.For(draft).Field(x =&gt; x.Id).Empty().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, Guid> Empty<T>(this IRuleBuilder<T, Guid> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, EmptyGuidRule<T>.Instance, message, code);

        /// <summary>Exige <see cref="Guid.Empty"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Empty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.Empty"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks></remarks>
        /// <example>
        /// <code>
        /// Maat.For(draft).Field(x =&gt; x.Id).Empty().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, Guid> Empty<T>(this IRuleBuilder<T, Guid> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, EmptyGuidRule<T>.Instance, message, code);

        /// <summary>Exige <see cref="Guid"/> nulo ou igual a <see cref="Guid.Empty"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Empty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.Empty"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks></remarks>
        /// <example>
        /// <code>
        /// Maat.For(draft).Field(x =&gt; x.ParentId).Empty().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, Guid?> Empty<T>(this IRuleBuilder<T, Guid?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, EmptyGuidRule<T>.Instance, message, code);

        /// <summary>Exige <see cref="Guid"/> nulo ou igual a <see cref="Guid.Empty"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Empty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.Empty"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks></remarks>
        /// <example>
        /// <code>
        /// Maat.For(draft).Field(x =&gt; x.ParentId).Empty().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, Guid?> Empty<T>(this IRuleBuilder<T, Guid?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, EmptyGuidRule<T>.Instance, message, code);

        /// <summary>Aplica as regras seguintes deste campo só quando o valor estiver presente.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <returns>Um construtor que envolve as regras seguintes do campo na verificação de presença.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Presente: não nulo, texto com algum caractere que não seja espaço e coleção com ao menos um item. Vale até o próximo <c>Field</c>. Útil para campos opcionais em que o texto vazio também significa "não informado".</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.Email).Optional().Email().Validate(); // "" e null passam
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> Optional<T, TField>(this IRuleBuilder<T, TField> builder)
            => new OptionalRuleBuilder<T, TField>(Apply.NotNull(builder));
    }
}
