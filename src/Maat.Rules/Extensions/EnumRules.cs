using System;
using MaatLib.Rules;
using MaatLib.Rules.Enums;
using MaatLib.Rules.Internal;
using MaatLib.Tables;

namespace MaatLib
{
    /// <summary>Regras de enumerações e conjuntos: valor definido, flags, nome do enum em texto e tabela de domínio.</summary>
    /// <remarks>
    /// Rejeitam valores numéricos que o C# aceita em enums mas que não têm significado, como <c>(Status)99</c>.
    /// <para>Toda regra tem duas sobrecargas: mensagem opcional com marcadores (<c>{field}</c>, <c>{value}</c>, <c>{compare}</c>, <c>{min}</c>,
    /// <c>{max}</c>) e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são métodos de extensão
    /// tipados pelo campo: o compilador impede combinações erradas.</para>
    /// </remarks>
    public static class EnumRules
    {
        /// <summary>Exige valor definido no enum, rejeitando números fora dele, como <c>(Status)99</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TEnum">Tipo do enum.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="EnumErrorCodes.InEnum"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="EnumErrorCodes.InEnum"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>O nome do enum fica em <c>{compare}</c>. Para combinações de flags, use <c>ValidFlags</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Status).IsInEnum().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TEnum> IsInEnum<T, TEnum>(this IRuleBuilder<T, TEnum> builder, string? message = null, string? code = null)
            where TEnum : struct, Enum
            => Apply.Rule(builder, IsInEnumRule<T, TEnum>.Instance, message, code);

        /// <summary>Exige valor definido no enum, rejeitando números fora dele, como <c>(Status)99</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TEnum">Tipo do enum.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="EnumErrorCodes.InEnum"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="EnumErrorCodes.InEnum"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>O nome do enum fica em <c>{compare}</c>. Para combinações de flags, use <c>ValidFlags</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Status).IsInEnum().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TEnum> IsInEnum<T, TEnum>(this IRuleBuilder<T, TEnum> builder, Func<T, string> message, string? code = null)
            where TEnum : struct, Enum
            => Apply.Rule(builder, IsInEnumRule<T, TEnum>.Instance, message, code);

        /// <summary>Exige, quando informado, valor definido no enum.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TEnum">Tipo do enum.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="EnumErrorCodes.InEnum"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="EnumErrorCodes.InEnum"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Status).IsInEnum().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TEnum?> IsInEnum<T, TEnum>(this IRuleBuilder<T, TEnum?> builder, string? message = null, string? code = null)
            where TEnum : struct, Enum
            => Apply.Nullable(builder, IsInEnumRule<T, TEnum>.Instance, message, code);

        /// <summary>Exige, quando informado, valor definido no enum.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TEnum">Tipo do enum.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="EnumErrorCodes.InEnum"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="EnumErrorCodes.InEnum"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(order).Field(x =&gt; x.Status).IsInEnum().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TEnum?> IsInEnum<T, TEnum>(this IRuleBuilder<T, TEnum?> builder, Func<T, string> message, string? code = null)
            where TEnum : struct, Enum
            => Apply.Nullable(builder, IsInEnumRule<T, TEnum>.Instance, message, code);

        /// <summary>Exige combinação de flags só com bits definidos no enum.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TEnum">Tipo do enum.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="EnumErrorCodes.ValidFlags"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="EnumErrorCodes.ValidFlags"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>O nome do enum fica em <c>{compare}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Permissions).ValidFlags().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TEnum> ValidFlags<T, TEnum>(this IRuleBuilder<T, TEnum> builder, string? message = null, string? code = null)
            where TEnum : struct, Enum
            => Apply.Rule(builder, ValidFlagsRule<T, TEnum>.Instance, message, code);

        /// <summary>Exige combinação de flags só com bits definidos no enum.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TEnum">Tipo do enum.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="EnumErrorCodes.ValidFlags"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="EnumErrorCodes.ValidFlags"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>O nome do enum fica em <c>{compare}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Permissions).ValidFlags().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TEnum> ValidFlags<T, TEnum>(this IRuleBuilder<T, TEnum> builder, Func<T, string> message, string? code = null)
            where TEnum : struct, Enum
            => Apply.Rule(builder, ValidFlagsRule<T, TEnum>.Instance, message, code);

        /// <summary>Exige, quando informada, combinação de flags só com bits definidos no enum.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TEnum">Tipo do enum.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="EnumErrorCodes.ValidFlags"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="EnumErrorCodes.ValidFlags"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Permissions).ValidFlags().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TEnum?> ValidFlags<T, TEnum>(this IRuleBuilder<T, TEnum?> builder, string? message = null, string? code = null)
            where TEnum : struct, Enum
            => Apply.Nullable(builder, ValidFlagsRule<T, TEnum>.Instance, message, code);

        /// <summary>Exige, quando informada, combinação de flags só com bits definidos no enum.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TEnum">Tipo do enum.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="EnumErrorCodes.ValidFlags"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="EnumErrorCodes.ValidFlags"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Permissions).ValidFlags().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TEnum?> ValidFlags<T, TEnum>(this IRuleBuilder<T, TEnum?> builder, Func<T, string> message, string? code = null)
            where TEnum : struct, Enum
            => Apply.Nullable(builder, ValidFlagsRule<T, TEnum>.Instance, message, code);

        /// <summary>Exige texto com o nome de um membro do enum, sem diferenciar maiúsculas e acentos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="enumType">Tipo do enum, como <c>typeof(PaymentType)</c>; o nome dele vai para <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="EnumErrorCodes.EnumName"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="EnumErrorCodes.EnumName"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="enumType"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="enumType"/> não é enum.</exception>
        /// <remarks>Números não são aceitos, só nomes: <c>"Credito"</c> e <c>"crédito"</c> casam com <c>Credito</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(form).Field(x =&gt; x.PaymentType).IsEnumName(typeof(PaymentType)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IsEnumName<T>(this IRuleBuilder<T, string?> builder, Type enumType, string? message = null, string? code = null)
            => Apply.Rule(builder, new IsEnumNameRule<T>(Guard.NotNull(enumType, nameof(enumType))), message, code);

        /// <summary>Exige texto com o nome de um membro do enum, sem diferenciar maiúsculas e acentos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="enumType">Tipo do enum, como <c>typeof(PaymentType)</c>; o nome dele vai para <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="EnumErrorCodes.EnumName"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="EnumErrorCodes.EnumName"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="enumType"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="enumType"/> não é enum.</exception>
        /// <remarks>Números não são aceitos, só nomes: <c>"Credito"</c> e <c>"crédito"</c> casam com <c>Credito</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(form).Field(x =&gt; x.PaymentType).IsEnumName(typeof(PaymentType)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IsEnumName<T>(this IRuleBuilder<T, string?> builder, Type enumType, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new IsEnumNameRule<T>(Guard.NotNull(enumType, nameof(enumType))), message, code);

        /// <summary>Exige valor presente na tabela de domínio (chave de tipo referência, como <c>string</c>).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TKey">Tipo da chave.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="table">Tabela de domínio do Core, como uma <c>CsvTable</c> ou <c>InMemoryTable</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="EnumErrorCodes.InTable"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="EnumErrorCodes.InTable"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="table"/> é nulo.</exception>
        /// <remarks>A tabela é consultada por <see cref="IDomainTable{TKey, TItem}.Contains"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.Cfop).InTable(cfopTable).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TKey?> InTable<T, TKey, TItem>(this IRuleBuilder<T, TKey?> builder, IDomainTable<TKey, TItem> table, string? message = null, string? code = null)
            where TKey : class
            => Apply.Rule(builder, new InTableRule<T, TKey?, TItem>(table!), message, code);

        /// <summary>Exige valor presente na tabela de domínio (chave de tipo referência, como <c>string</c>).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TKey">Tipo da chave.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="table">Tabela de domínio do Core, como uma <c>CsvTable</c> ou <c>InMemoryTable</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="EnumErrorCodes.InTable"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="EnumErrorCodes.InTable"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="table"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>A tabela é consultada por <see cref="IDomainTable{TKey, TItem}.Contains"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.Cfop).InTable(cfopTable).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TKey?> InTable<T, TKey, TItem>(this IRuleBuilder<T, TKey?> builder, IDomainTable<TKey, TItem> table, Func<T, string> message, string? code = null)
            where TKey : class
            => Apply.Rule(builder, new InTableRule<T, TKey?, TItem>(table!), message, code);

        /// <summary>Exige valor presente na tabela de domínio (campo anulável de tipo valor, como <c>int?</c>).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TKey">Tipo da chave.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="table">Tabela de domínio do Core, como uma <c>CsvTable</c> ou <c>InMemoryTable</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="EnumErrorCodes.InTable"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="EnumErrorCodes.InTable"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="table"/> é nulo.</exception>
        /// <remarks>A tabela é consultada por <see cref="IDomainTable{TKey, TItem}.Contains"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.Cfop).InTable(cfopTable).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TKey?> InTable<T, TKey, TItem>(this IRuleBuilder<T, TKey?> builder, IDomainTable<TKey, TItem> table, string? message = null, string? code = null)
            where TKey : struct
            => Apply.Nullable(builder, new InTableRule<T, TKey, TItem>(table), message, code);

        /// <summary>Exige valor presente na tabela de domínio (campo anulável de tipo valor, como <c>int?</c>).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TKey">Tipo da chave.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="table">Tabela de domínio do Core, como uma <c>CsvTable</c> ou <c>InMemoryTable</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="EnumErrorCodes.InTable"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="EnumErrorCodes.InTable"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="table"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>A tabela é consultada por <see cref="IDomainTable{TKey, TItem}.Contains"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.Cfop).InTable(cfopTable).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TKey?> InTable<T, TKey, TItem>(this IRuleBuilder<T, TKey?> builder, IDomainTable<TKey, TItem> table, Func<T, string> message, string? code = null)
            where TKey : struct
            => Apply.Nullable(builder, new InTableRule<T, TKey, TItem>(table), message, code);
    }
}
