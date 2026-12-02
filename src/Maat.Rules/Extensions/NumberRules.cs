using System;
using System.Globalization;
using MaatLib.Rules;
using MaatLib.Rules.Internal;
using MaatLib.Rules.Numbers;

namespace MaatLib
{
    /// <summary>Regras numéricas: texto numérico com cultura explícita, zero, múltiplos, paridade, casas decimais, precisão, finitude, percentual e estouro.</summary>
    /// <remarks>
    /// Complementam <c>Positive</c>, <c>PositiveOrZero</c>, <c>Negative</c>, <c>GreaterThan</c>, <c>LessThan</c> e <c>Between</c> do Core. C# 8 não tem matemática genérica, por isso há sobrecargas explícitas por tipo.
    /// <para>Toda regra tem duas sobrecargas: mensagem opcional com marcadores (<c>{field}</c>, <c>{value}</c>, <c>{compare}</c>, <c>{min}</c>,
    /// <c>{max}</c>) e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são métodos de extensão
    /// tipados pelo campo: o compilador impede combinações erradas.</para>
    /// </remarks>
    public static class NumberRules
    {
        /// <summary>Exige texto com número inteiro: sinal opcional e dígitos de 0 a 9, sem separadores. Usa a cultura invariante (ponto decimal).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.IsInteger"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.IsInteger"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Amount).IsInteger().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IsInteger<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, new IsIntegerRule<T>(CultureInfo.InvariantCulture), message, code);

        /// <summary>Exige texto com número inteiro: sinal opcional e dígitos de 0 a 9, sem separadores. Usa a cultura invariante (ponto decimal).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.IsInteger"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.IsInteger"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Amount).IsInteger().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IsInteger<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new IsIntegerRule<T>(CultureInfo.InvariantCulture), message, code);

        /// <summary>Exige texto com número inteiro: sinal opcional e dígitos de 0 a 9, sem separadores. Usa a cultura informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="culture">Cultura dos sinais e separadores, como <c>CultureInfo.GetCultureInfo("pt-BR")</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.IsInteger"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.IsInteger"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="culture"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Amount).IsInteger(CultureInfo.GetCultureInfo("pt-BR")).Validate(); // "1.234,56"
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IsInteger<T>(this IRuleBuilder<T, string?> builder, CultureInfo culture, string? message = null, string? code = null)
            => Apply.Rule(builder, new IsIntegerRule<T>(culture), message, code);

        /// <summary>Exige texto com número inteiro: sinal opcional e dígitos de 0 a 9, sem separadores. Usa a cultura informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="culture">Cultura dos sinais e separadores, como <c>CultureInfo.GetCultureInfo("pt-BR")</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.IsInteger"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.IsInteger"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="culture"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Amount).IsInteger(CultureInfo.GetCultureInfo("pt-BR")).Validate(); // "1.234,56"
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IsInteger<T>(this IRuleBuilder<T, string?> builder, CultureInfo culture, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new IsIntegerRule<T>(culture), message, code);

        /// <summary>Exige texto com número decimal, com sinal, separador decimal e separador de milhar opcionais. Usa a cultura invariante (ponto decimal).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.IsDecimal"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.IsDecimal"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Amount).IsDecimal().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IsDecimal<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, new IsDecimalRule<T>(CultureInfo.InvariantCulture), message, code);

        /// <summary>Exige texto com número decimal, com sinal, separador decimal e separador de milhar opcionais. Usa a cultura invariante (ponto decimal).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.IsDecimal"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.IsDecimal"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Amount).IsDecimal().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IsDecimal<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new IsDecimalRule<T>(CultureInfo.InvariantCulture), message, code);

        /// <summary>Exige texto com número decimal, com sinal, separador decimal e separador de milhar opcionais. Usa a cultura informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="culture">Cultura dos sinais e separadores, como <c>CultureInfo.GetCultureInfo("pt-BR")</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.IsDecimal"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.IsDecimal"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="culture"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Amount).IsDecimal(CultureInfo.GetCultureInfo("pt-BR")).Validate(); // "1.234,56"
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IsDecimal<T>(this IRuleBuilder<T, string?> builder, CultureInfo culture, string? message = null, string? code = null)
            => Apply.Rule(builder, new IsDecimalRule<T>(culture), message, code);

        /// <summary>Exige texto com número decimal, com sinal, separador decimal e separador de milhar opcionais. Usa a cultura informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="culture">Cultura dos sinais e separadores, como <c>CultureInfo.GetCultureInfo("pt-BR")</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.IsDecimal"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.IsDecimal"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="culture"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Amount).IsDecimal(CultureInfo.GetCultureInfo("pt-BR")).Validate(); // "1.234,56"
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IsDecimal<T>(this IRuleBuilder<T, string?> builder, CultureInfo culture, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new IsDecimalRule<T>(culture), message, code);

        /// <summary>Exige valor igual a zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Zero"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Zero"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Zero é o <c>default</c> do tipo numérico. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Discount).Zero().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> Zero<T, TField>(this IRuleBuilder<T, TField> builder, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule(builder, ZeroRule<T, TField>.Instance, message, code);

        /// <summary>Exige valor igual a zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Zero"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Zero"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Zero é o <c>default</c> do tipo numérico. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Discount).Zero().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> Zero<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule(builder, ZeroRule<T, TField>.Instance, message, code);

        /// <summary>Exige valor igual a zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Zero"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Zero"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Discount).Zero().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> Zero<T, TField>(this IRuleBuilder<T, TField?> builder, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Nullable(builder, ZeroRule<T, TField>.Instance, message, code);

        /// <summary>Exige valor igual a zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Zero"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Zero"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Discount).Zero().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> Zero<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Nullable(builder, ZeroRule<T, TField>.Instance, message, code);

        /// <summary>Exige valor diferente de zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.NotZero"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.NotZero"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Zero é o <c>default</c> do tipo numérico. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Discount).NotZero().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> NotZero<T, TField>(this IRuleBuilder<T, TField> builder, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule(builder, NotZeroRule<T, TField>.Instance, message, code);

        /// <summary>Exige valor diferente de zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.NotZero"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.NotZero"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Zero é o <c>default</c> do tipo numérico. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Discount).NotZero().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> NotZero<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Rule(builder, NotZeroRule<T, TField>.Instance, message, code);

        /// <summary>Exige valor diferente de zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.NotZero"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.NotZero"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Discount).NotZero().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> NotZero<T, TField>(this IRuleBuilder<T, TField?> builder, string? message = null, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Nullable(builder, NotZeroRule<T, TField>.Instance, message, code);

        /// <summary>Exige valor diferente de zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo; as regras seguintes continuam com esse tipo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.NotZero"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.NotZero"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Discount).NotZero().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField?> NotZero<T, TField>(this IRuleBuilder<T, TField?> builder, Func<T, string> message, string? code = null)
            where TField : struct, IComparable<TField>
            => Apply.Nullable(builder, NotZeroRule<T, TField>.Instance, message, code);

        /// <summary>Exige valor múltiplo de <paramref name="divisor"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="divisor">Divisor, diferente de zero, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.MultipleOf"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.MultipleOf"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="divisor"/> é zero.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Quantity).MultipleOf(6).Validate(); // caixas com 6 unidades
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> MultipleOf<T>(this IRuleBuilder<T, int> builder, int divisor, string? message = null, string? code = null)
            => Apply.Rule(builder, new MultipleOfRule<T, int>(divisor), message, code);

        /// <summary>Exige valor múltiplo de <paramref name="divisor"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="divisor">Divisor, diferente de zero, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.MultipleOf"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.MultipleOf"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="divisor"/> é zero.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Quantity).MultipleOf(6).Validate(); // caixas com 6 unidades
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> MultipleOf<T>(this IRuleBuilder<T, int> builder, int divisor, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new MultipleOfRule<T, int>(divisor), message, code);

        /// <summary>Exige valor múltiplo de <paramref name="divisor"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="divisor">Divisor, diferente de zero, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.MultipleOf"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.MultipleOf"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="divisor"/> é zero.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Quantity).MultipleOf(6).Validate(); // caixas com 6 unidades
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int?> MultipleOf<T>(this IRuleBuilder<T, int?> builder, int divisor, string? message = null, string? code = null)
            => Apply.Nullable(builder, new MultipleOfRule<T, int>(divisor), message, code);

        /// <summary>Exige valor múltiplo de <paramref name="divisor"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="divisor">Divisor, diferente de zero, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.MultipleOf"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.MultipleOf"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="divisor"/> é zero.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Quantity).MultipleOf(6).Validate(); // caixas com 6 unidades
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int?> MultipleOf<T>(this IRuleBuilder<T, int?> builder, int divisor, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new MultipleOfRule<T, int>(divisor), message, code);

        /// <summary>Exige valor múltiplo de <paramref name="divisor"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="divisor">Divisor, diferente de zero, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.MultipleOf"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.MultipleOf"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="divisor"/> é zero.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Quantity).MultipleOf(6).Validate(); // caixas com 6 unidades
        /// </code>
        /// </example>
        public static IRuleBuilder<T, long> MultipleOf<T>(this IRuleBuilder<T, long> builder, long divisor, string? message = null, string? code = null)
            => Apply.Rule(builder, new MultipleOfRule<T, long>(divisor), message, code);

        /// <summary>Exige valor múltiplo de <paramref name="divisor"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="divisor">Divisor, diferente de zero, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.MultipleOf"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.MultipleOf"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="divisor"/> é zero.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Quantity).MultipleOf(6).Validate(); // caixas com 6 unidades
        /// </code>
        /// </example>
        public static IRuleBuilder<T, long> MultipleOf<T>(this IRuleBuilder<T, long> builder, long divisor, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new MultipleOfRule<T, long>(divisor), message, code);

        /// <summary>Exige valor múltiplo de <paramref name="divisor"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="divisor">Divisor, diferente de zero, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.MultipleOf"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.MultipleOf"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="divisor"/> é zero.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Quantity).MultipleOf(6).Validate(); // caixas com 6 unidades
        /// </code>
        /// </example>
        public static IRuleBuilder<T, long?> MultipleOf<T>(this IRuleBuilder<T, long?> builder, long divisor, string? message = null, string? code = null)
            => Apply.Nullable(builder, new MultipleOfRule<T, long>(divisor), message, code);

        /// <summary>Exige valor múltiplo de <paramref name="divisor"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="divisor">Divisor, diferente de zero, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.MultipleOf"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.MultipleOf"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="divisor"/> é zero.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Quantity).MultipleOf(6).Validate(); // caixas com 6 unidades
        /// </code>
        /// </example>
        public static IRuleBuilder<T, long?> MultipleOf<T>(this IRuleBuilder<T, long?> builder, long divisor, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new MultipleOfRule<T, long>(divisor), message, code);

        /// <summary>Exige valor múltiplo de <paramref name="divisor"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="divisor">Divisor, diferente de zero, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.MultipleOf"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.MultipleOf"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="divisor"/> é zero.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Quantity).MultipleOf(6).Validate(); // caixas com 6 unidades
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> MultipleOf<T>(this IRuleBuilder<T, decimal> builder, decimal divisor, string? message = null, string? code = null)
            => Apply.Rule(builder, new MultipleOfRule<T, decimal>(divisor), message, code);

        /// <summary>Exige valor múltiplo de <paramref name="divisor"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="divisor">Divisor, diferente de zero, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.MultipleOf"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.MultipleOf"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="divisor"/> é zero.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Quantity).MultipleOf(6).Validate(); // caixas com 6 unidades
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> MultipleOf<T>(this IRuleBuilder<T, decimal> builder, decimal divisor, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new MultipleOfRule<T, decimal>(divisor), message, code);

        /// <summary>Exige valor múltiplo de <paramref name="divisor"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="divisor">Divisor, diferente de zero, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.MultipleOf"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.MultipleOf"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="divisor"/> é zero.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Quantity).MultipleOf(6).Validate(); // caixas com 6 unidades
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> MultipleOf<T>(this IRuleBuilder<T, decimal?> builder, decimal divisor, string? message = null, string? code = null)
            => Apply.Nullable(builder, new MultipleOfRule<T, decimal>(divisor), message, code);

        /// <summary>Exige valor múltiplo de <paramref name="divisor"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="divisor">Divisor, diferente de zero, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.MultipleOf"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.MultipleOf"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="divisor"/> é zero.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Quantity).MultipleOf(6).Validate(); // caixas com 6 unidades
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> MultipleOf<T>(this IRuleBuilder<T, decimal?> builder, decimal divisor, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new MultipleOfRule<T, decimal>(divisor), message, code);

        /// <summary>Exige número par.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Even"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Even"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Sequence).Even().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> Even<T>(this IRuleBuilder<T, int> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, new MappedRule<T, int, long>(ParityRule<T>.Even, value => value), message, code);

        /// <summary>Exige número par.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Even"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Even"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Sequence).Even().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> Even<T>(this IRuleBuilder<T, int> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new MappedRule<T, int, long>(ParityRule<T>.Even, value => value), message, code);

        /// <summary>Exige número par.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Even"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Even"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Sequence).Even().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int?> Even<T>(this IRuleBuilder<T, int?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, new MappedRule<T, int, long>(ParityRule<T>.Even, value => value), message, code);

        /// <summary>Exige número par.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Even"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Even"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Sequence).Even().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int?> Even<T>(this IRuleBuilder<T, int?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new MappedRule<T, int, long>(ParityRule<T>.Even, value => value), message, code);

        /// <summary>Exige número par.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Even"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Even"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Sequence).Even().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, long> Even<T>(this IRuleBuilder<T, long> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, ParityRule<T>.Even, message, code);

        /// <summary>Exige número par.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Even"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Even"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Sequence).Even().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, long> Even<T>(this IRuleBuilder<T, long> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, ParityRule<T>.Even, message, code);

        /// <summary>Exige número par.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Even"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Even"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Sequence).Even().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, long?> Even<T>(this IRuleBuilder<T, long?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, ParityRule<T>.Even, message, code);

        /// <summary>Exige número par.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Even"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Even"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Sequence).Even().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, long?> Even<T>(this IRuleBuilder<T, long?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, ParityRule<T>.Even, message, code);

        /// <summary>Exige número ímpar.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Odd"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Odd"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Sequence).Odd().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> Odd<T>(this IRuleBuilder<T, int> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, new MappedRule<T, int, long>(ParityRule<T>.Odd, value => value), message, code);

        /// <summary>Exige número ímpar.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Odd"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Odd"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Sequence).Odd().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> Odd<T>(this IRuleBuilder<T, int> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new MappedRule<T, int, long>(ParityRule<T>.Odd, value => value), message, code);

        /// <summary>Exige número ímpar.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Odd"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Odd"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Sequence).Odd().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int?> Odd<T>(this IRuleBuilder<T, int?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, new MappedRule<T, int, long>(ParityRule<T>.Odd, value => value), message, code);

        /// <summary>Exige número ímpar.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Odd"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Odd"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Sequence).Odd().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int?> Odd<T>(this IRuleBuilder<T, int?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new MappedRule<T, int, long>(ParityRule<T>.Odd, value => value), message, code);

        /// <summary>Exige número ímpar.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Odd"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Odd"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Sequence).Odd().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, long> Odd<T>(this IRuleBuilder<T, long> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, ParityRule<T>.Odd, message, code);

        /// <summary>Exige número ímpar.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Odd"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Odd"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Sequence).Odd().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, long> Odd<T>(this IRuleBuilder<T, long> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, ParityRule<T>.Odd, message, code);

        /// <summary>Exige número ímpar.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Odd"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Odd"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Sequence).Odd().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, long?> Odd<T>(this IRuleBuilder<T, long?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, ParityRule<T>.Odd, message, code);

        /// <summary>Exige número ímpar.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Odd"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Odd"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Sequence).Odd().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, long?> Odd<T>(this IRuleBuilder<T, long?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, ParityRule<T>.Odd, message, code);

        /// <summary>Exige no máximo <paramref name="max"/> casas decimais significativas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="max">Máximo de casas decimais, no marcador <c>{max}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.MaxDecimalPlaces"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.MaxDecimalPlaces"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é negativo.</exception>
        /// <remarks>Zeros à direita não contam: 1,50 tem uma casa decimal. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.UnitPrice).MaxDecimalPlaces(2).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> MaxDecimalPlaces<T>(this IRuleBuilder<T, decimal> builder, int max, string? message = null, string? code = null)
            => Apply.Rule(builder, new MaxDecimalPlacesRule<T>(max), message, code);

        /// <summary>Exige no máximo <paramref name="max"/> casas decimais significativas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="max">Máximo de casas decimais, no marcador <c>{max}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.MaxDecimalPlaces"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.MaxDecimalPlaces"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é negativo.</exception>
        /// <remarks>Zeros à direita não contam: 1,50 tem uma casa decimal. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.UnitPrice).MaxDecimalPlaces(2).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> MaxDecimalPlaces<T>(this IRuleBuilder<T, decimal> builder, int max, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new MaxDecimalPlacesRule<T>(max), message, code);

        /// <summary>Exige no máximo <paramref name="max"/> casas decimais significativas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="max">Máximo de casas decimais, no marcador <c>{max}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.MaxDecimalPlaces"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.MaxDecimalPlaces"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é negativo.</exception>
        /// <remarks>Zeros à direita não contam: 1,50 tem uma casa decimal. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.UnitPrice).MaxDecimalPlaces(2).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> MaxDecimalPlaces<T>(this IRuleBuilder<T, decimal?> builder, int max, string? message = null, string? code = null)
            => Apply.Nullable(builder, new MaxDecimalPlacesRule<T>(max), message, code);

        /// <summary>Exige no máximo <paramref name="max"/> casas decimais significativas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="max">Máximo de casas decimais, no marcador <c>{max}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.MaxDecimalPlaces"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.MaxDecimalPlaces"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é negativo.</exception>
        /// <remarks>Zeros à direita não contam: 1,50 tem uma casa decimal. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.UnitPrice).MaxDecimalPlaces(2).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> MaxDecimalPlaces<T>(this IRuleBuilder<T, decimal?> builder, int max, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new MaxDecimalPlacesRule<T>(max), message, code);

        /// <summary>Exige valor que caiba em <c>decimal(precision, scale)</c> do banco de dados.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="precision">Total de dígitos, como o <c>p</c> de <c>decimal(p, s)</c>, no marcador <c>{precision}</c>.</param>
        /// <param name="scale">Casas decimais, como o <c>s</c> de <c>decimal(p, s)</c>, no marcador <c>{scale}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.PrecisionScale"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.PrecisionScale"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="precision"/> não é positivo, ou <paramref name="scale"/> é negativo ou maior que <paramref name="precision"/>.</exception>
        /// <remarks>A parte inteira pode ter até <c>precision - scale</c> dígitos; zeros à direita das casas decimais não contam. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Amount).PrecisionScale(15, 2).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> PrecisionScale<T>(this IRuleBuilder<T, decimal> builder, int precision, int scale, string? message = null, string? code = null)
            => Apply.Rule(builder, new PrecisionScaleRule<T>(precision, scale), message, code);

        /// <summary>Exige valor que caiba em <c>decimal(precision, scale)</c> do banco de dados.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="precision">Total de dígitos, como o <c>p</c> de <c>decimal(p, s)</c>, no marcador <c>{precision}</c>.</param>
        /// <param name="scale">Casas decimais, como o <c>s</c> de <c>decimal(p, s)</c>, no marcador <c>{scale}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.PrecisionScale"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.PrecisionScale"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="precision"/> não é positivo, ou <paramref name="scale"/> é negativo ou maior que <paramref name="precision"/>.</exception>
        /// <remarks>A parte inteira pode ter até <c>precision - scale</c> dígitos; zeros à direita das casas decimais não contam. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Amount).PrecisionScale(15, 2).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> PrecisionScale<T>(this IRuleBuilder<T, decimal> builder, int precision, int scale, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new PrecisionScaleRule<T>(precision, scale), message, code);

        /// <summary>Exige valor que caiba em <c>decimal(precision, scale)</c> do banco de dados.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="precision">Total de dígitos, como o <c>p</c> de <c>decimal(p, s)</c>, no marcador <c>{precision}</c>.</param>
        /// <param name="scale">Casas decimais, como o <c>s</c> de <c>decimal(p, s)</c>, no marcador <c>{scale}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.PrecisionScale"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.PrecisionScale"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="precision"/> não é positivo, ou <paramref name="scale"/> é negativo ou maior que <paramref name="precision"/>.</exception>
        /// <remarks>A parte inteira pode ter até <c>precision - scale</c> dígitos; zeros à direita das casas decimais não contam. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Amount).PrecisionScale(15, 2).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> PrecisionScale<T>(this IRuleBuilder<T, decimal?> builder, int precision, int scale, string? message = null, string? code = null)
            => Apply.Nullable(builder, new PrecisionScaleRule<T>(precision, scale), message, code);

        /// <summary>Exige valor que caiba em <c>decimal(precision, scale)</c> do banco de dados.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="precision">Total de dígitos, como o <c>p</c> de <c>decimal(p, s)</c>, no marcador <c>{precision}</c>.</param>
        /// <param name="scale">Casas decimais, como o <c>s</c> de <c>decimal(p, s)</c>, no marcador <c>{scale}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.PrecisionScale"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.PrecisionScale"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="precision"/> não é positivo, ou <paramref name="scale"/> é negativo ou maior que <paramref name="precision"/>.</exception>
        /// <remarks>A parte inteira pode ter até <c>precision - scale</c> dígitos; zeros à direita das casas decimais não contam. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Amount).PrecisionScale(15, 2).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> PrecisionScale<T>(this IRuleBuilder<T, decimal?> builder, int precision, int scale, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new PrecisionScaleRule<T>(precision, scale), message, code);

        /// <summary>Exige número finito: rejeita <c>NaN</c> e infinitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Finite"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Finite"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(reading).Field(x =&gt; x.Value).Finite().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, double> Finite<T>(this IRuleBuilder<T, double> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FiniteRule<T>.Instance, message, code);

        /// <summary>Exige número finito: rejeita <c>NaN</c> e infinitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Finite"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Finite"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(reading).Field(x =&gt; x.Value).Finite().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, double> Finite<T>(this IRuleBuilder<T, double> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FiniteRule<T>.Instance, message, code);

        /// <summary>Exige número finito: rejeita <c>NaN</c> e infinitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Finite"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Finite"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(reading).Field(x =&gt; x.Value).Finite().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, double?> Finite<T>(this IRuleBuilder<T, double?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, FiniteRule<T>.Instance, message, code);

        /// <summary>Exige número finito: rejeita <c>NaN</c> e infinitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Finite"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Finite"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(reading).Field(x =&gt; x.Value).Finite().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, double?> Finite<T>(this IRuleBuilder<T, double?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, FiniteRule<T>.Instance, message, code);

        /// <summary>Exige número finito: rejeita <c>NaN</c> e infinitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Finite"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Finite"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(reading).Field(x =&gt; x.Value).Finite().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, float> Finite<T>(this IRuleBuilder<T, float> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, new MappedRule<T, float, double>(FiniteRule<T>.Instance, value => value), message, code);

        /// <summary>Exige número finito: rejeita <c>NaN</c> e infinitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Finite"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Finite"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(reading).Field(x =&gt; x.Value).Finite().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, float> Finite<T>(this IRuleBuilder<T, float> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new MappedRule<T, float, double>(FiniteRule<T>.Instance, value => value), message, code);

        /// <summary>Exige número finito: rejeita <c>NaN</c> e infinitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Finite"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Finite"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(reading).Field(x =&gt; x.Value).Finite().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, float?> Finite<T>(this IRuleBuilder<T, float?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, new MappedRule<T, float, double>(FiniteRule<T>.Instance, value => value), message, code);

        /// <summary>Exige número finito: rejeita <c>NaN</c> e infinitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Finite"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Finite"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(reading).Field(x =&gt; x.Value).Finite().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, float?> Finite<T>(this IRuleBuilder<T, float?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new MappedRule<T, float, double>(FiniteRule<T>.Instance, value => value), message, code);

        /// <summary>Exige percentual de 0 a 100, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Percentage"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Percentage"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.DiscountRate).Percentage().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> Percentage<T>(this IRuleBuilder<T, decimal> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, PercentageRule<T>.Instance, message, code);

        /// <summary>Exige percentual de 0 a 100, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Percentage"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Percentage"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.DiscountRate).Percentage().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> Percentage<T>(this IRuleBuilder<T, decimal> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, PercentageRule<T>.Instance, message, code);

        /// <summary>Exige percentual de 0 a 100, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Percentage"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Percentage"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.DiscountRate).Percentage().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> Percentage<T>(this IRuleBuilder<T, decimal?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, PercentageRule<T>.Instance, message, code);

        /// <summary>Exige percentual de 0 a 100, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Percentage"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Percentage"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.DiscountRate).Percentage().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> Percentage<T>(this IRuleBuilder<T, decimal?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, PercentageRule<T>.Instance, message, code);

        /// <summary>Exige percentual de 0 a 100, inclusive. <c>NaN</c> é inválido.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Percentage"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Percentage"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.DiscountRate).Percentage().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, double> Percentage<T>(this IRuleBuilder<T, double> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, DoublePercentageRule<T>.Instance, message, code);

        /// <summary>Exige percentual de 0 a 100, inclusive. <c>NaN</c> é inválido.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Percentage"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Percentage"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.DiscountRate).Percentage().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, double> Percentage<T>(this IRuleBuilder<T, double> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, DoublePercentageRule<T>.Instance, message, code);

        /// <summary>Exige percentual de 0 a 100, inclusive. <c>NaN</c> é inválido.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Percentage"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Percentage"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.DiscountRate).Percentage().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, double?> Percentage<T>(this IRuleBuilder<T, double?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, DoublePercentageRule<T>.Instance, message, code);

        /// <summary>Exige percentual de 0 a 100, inclusive. <c>NaN</c> é inválido.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Percentage"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Percentage"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.DiscountRate).Percentage().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, double?> Percentage<T>(this IRuleBuilder<T, double?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, DoublePercentageRule<T>.Instance, message, code);

        /// <summary>Exige percentual de 0 a 100, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Percentage"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Percentage"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.DiscountRate).Percentage().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> Percentage<T>(this IRuleBuilder<T, int> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, new MappedRule<T, int, decimal>(PercentageRule<T>.Instance, value => value), message, code);

        /// <summary>Exige percentual de 0 a 100, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Percentage"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Percentage"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.DiscountRate).Percentage().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> Percentage<T>(this IRuleBuilder<T, int> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new MappedRule<T, int, decimal>(PercentageRule<T>.Instance, value => value), message, code);

        /// <summary>Exige percentual de 0 a 100, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Percentage"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Percentage"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.DiscountRate).Percentage().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int?> Percentage<T>(this IRuleBuilder<T, int?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, new MappedRule<T, int, decimal>(PercentageRule<T>.Instance, value => value), message, code);

        /// <summary>Exige percentual de 0 a 100, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.Percentage"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.Percentage"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.DiscountRate).Percentage().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int?> Percentage<T>(this IRuleBuilder<T, int?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new MappedRule<T, int, decimal>(PercentageRule<T>.Instance, value => value), message, code);

        /// <summary>Exige valor inteiro dentro dos limites do tipo de destino, sem estouro na conversão.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="type">Tipo inteiro de destino, como <see cref="IntegerType.Int32"/>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.FitsIn"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.FitsIn"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="type"/> é nulo.</exception>
        /// <remarks>O nome do tipo fica em <c>{compare}</c> e os limites em <c>{min}</c> e <c>{max}</c>. Valores com casas decimais não cabem. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Quantity).FitsIn(IntegerType.Int32).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> FitsIn<T>(this IRuleBuilder<T, decimal> builder, IntegerType type, string? message = null, string? code = null)
            => Apply.Rule(builder, new FitsInRule<T>(Guard.NotNull(type, nameof(type))), message, code);

        /// <summary>Exige valor inteiro dentro dos limites do tipo de destino, sem estouro na conversão.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="type">Tipo inteiro de destino, como <see cref="IntegerType.Int32"/>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.FitsIn"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.FitsIn"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="type"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>O nome do tipo fica em <c>{compare}</c> e os limites em <c>{min}</c> e <c>{max}</c>. Valores com casas decimais não cabem. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Quantity).FitsIn(IntegerType.Int32).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> FitsIn<T>(this IRuleBuilder<T, decimal> builder, IntegerType type, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new FitsInRule<T>(Guard.NotNull(type, nameof(type))), message, code);

        /// <summary>Exige valor inteiro dentro dos limites do tipo de destino, sem estouro na conversão.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="type">Tipo inteiro de destino, como <see cref="IntegerType.Int32"/>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.FitsIn"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.FitsIn"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="type"/> é nulo.</exception>
        /// <remarks>O nome do tipo fica em <c>{compare}</c> e os limites em <c>{min}</c> e <c>{max}</c>. Valores com casas decimais não cabem. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Quantity).FitsIn(IntegerType.Int32).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> FitsIn<T>(this IRuleBuilder<T, decimal?> builder, IntegerType type, string? message = null, string? code = null)
            => Apply.Nullable(builder, new FitsInRule<T>(Guard.NotNull(type, nameof(type))), message, code);

        /// <summary>Exige valor inteiro dentro dos limites do tipo de destino, sem estouro na conversão.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="type">Tipo inteiro de destino, como <see cref="IntegerType.Int32"/>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.FitsIn"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.FitsIn"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="type"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>O nome do tipo fica em <c>{compare}</c> e os limites em <c>{min}</c> e <c>{max}</c>. Valores com casas decimais não cabem. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Quantity).FitsIn(IntegerType.Int32).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> FitsIn<T>(this IRuleBuilder<T, decimal?> builder, IntegerType type, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new FitsInRule<T>(Guard.NotNull(type, nameof(type))), message, code);

        /// <summary>Exige valor dentro dos limites do tipo inteiro de destino, sem estouro na conversão.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="type">Tipo inteiro de destino, como <see cref="IntegerType.Int32"/>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.FitsIn"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.FitsIn"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="type"/> é nulo.</exception>
        /// <remarks>O nome do tipo fica em <c>{compare}</c> e os limites em <c>{min}</c> e <c>{max}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Quantity).FitsIn(IntegerType.Int16).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, long> FitsIn<T>(this IRuleBuilder<T, long> builder, IntegerType type, string? message = null, string? code = null)
            => Apply.Rule(builder, new MappedRule<T, long, decimal>(new FitsInRule<T>(Guard.NotNull(type, nameof(type))), value => value), message, code);

        /// <summary>Exige valor dentro dos limites do tipo inteiro de destino, sem estouro na conversão.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="type">Tipo inteiro de destino, como <see cref="IntegerType.Int32"/>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.FitsIn"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.FitsIn"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="type"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>O nome do tipo fica em <c>{compare}</c> e os limites em <c>{min}</c> e <c>{max}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Quantity).FitsIn(IntegerType.Int16).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, long> FitsIn<T>(this IRuleBuilder<T, long> builder, IntegerType type, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new MappedRule<T, long, decimal>(new FitsInRule<T>(Guard.NotNull(type, nameof(type))), value => value), message, code);

        /// <summary>Exige valor dentro dos limites do tipo inteiro de destino, sem estouro na conversão.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="type">Tipo inteiro de destino, como <see cref="IntegerType.Int32"/>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.FitsIn"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.FitsIn"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="type"/> é nulo.</exception>
        /// <remarks>O nome do tipo fica em <c>{compare}</c> e os limites em <c>{min}</c> e <c>{max}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Quantity).FitsIn(IntegerType.Int16).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, long?> FitsIn<T>(this IRuleBuilder<T, long?> builder, IntegerType type, string? message = null, string? code = null)
            => Apply.Nullable(builder, new MappedRule<T, long, decimal>(new FitsInRule<T>(Guard.NotNull(type, nameof(type))), value => value), message, code);

        /// <summary>Exige valor dentro dos limites do tipo inteiro de destino, sem estouro na conversão.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="type">Tipo inteiro de destino, como <see cref="IntegerType.Int32"/>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NumberErrorCodes.FitsIn"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NumberErrorCodes.FitsIn"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="type"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>O nome do tipo fica em <c>{compare}</c> e os limites em <c>{min}</c> e <c>{max}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Quantity).FitsIn(IntegerType.Int16).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, long?> FitsIn<T>(this IRuleBuilder<T, long?> builder, IntegerType type, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new MappedRule<T, long, decimal>(new FitsInRule<T>(Guard.NotNull(type, nameof(type))), value => value), message, code);
    }
}
