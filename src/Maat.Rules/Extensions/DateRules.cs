using System;
using System.Collections.Generic;
using MaatLib.Rules;
using MaatLib.Rules.Dates;
using MaatLib.Rules.Internal;
using MaatLib.Time;

namespace MaatLib
{
    /// <summary>Regras de datas e horas: texto de data, datas relativas a hoje pelo <see cref="IClock"/>, ordem entre datas, idade, competência, horário, dia da semana e limites do SQL Server.</summary>
    /// <remarks>
    /// Datas relativas sempre usam o <see cref="IClock"/> recebido, nunca <see cref="DateTime.Now"/>, para que os testes sejam determinísticos.
    /// <para>Toda regra tem duas sobrecargas: mensagem opcional com marcadores (<c>{field}</c>, <c>{value}</c>, <c>{compare}</c>, <c>{min}</c>,
    /// <c>{max}</c>) e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são métodos de extensão
    /// tipados pelo campo: o compilador impede combinações erradas.</para>
    /// </remarks>
    public static class DateRules
    {
        /// <summary>Exige texto com data válida em um dos formatos exatos, lida com cultura invariante.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="formats">Formatos exatos aceitos, ao menos um, como os de <see cref="DateFormats"/>; vão para <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Date"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Date"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="formats"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="formats"/> está vazio ou tem item nulo.</exception>
        /// <remarks>Datas inexistentes, como 31/02/2025, são inválidas. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.IssueDate).IsDate(new[] { DateFormats.DayMonthYear }).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IsDate<T>(this IRuleBuilder<T, string?> builder, IEnumerable<string> formats, string? message = null, string? code = null)
            => Apply.Rule(builder, new IsDateRule<T>(formats), message, code);

        /// <summary>Exige texto com data válida em um dos formatos exatos, lida com cultura invariante.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="formats">Formatos exatos aceitos, ao menos um, como os de <see cref="DateFormats"/>; vão para <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Date"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Date"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="formats"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="formats"/> está vazio ou tem item nulo.</exception>
        /// <remarks>Datas inexistentes, como 31/02/2025, são inválidas. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.IssueDate).IsDate(new[] { DateFormats.DayMonthYear }).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IsDate<T>(this IRuleBuilder<T, string?> builder, IEnumerable<string> formats, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new IsDateRule<T>(formats), message, code);

        /// <summary>Exige data no passado (antes de hoje), pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.InPast"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.InPast"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Compara só a data com <see cref="IClock.Today"/>. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).InPast(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> InPast<T>(this IRuleBuilder<T, DateTime> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, new RelativeDateRule<T>(clock, RelativeDay.Past), message, code);

        /// <summary>Exige data no passado (antes de hoje), pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.InPast"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.InPast"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Compara só a data com <see cref="IClock.Today"/>. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).InPast(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> InPast<T>(this IRuleBuilder<T, DateTime> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new RelativeDateRule<T>(clock, RelativeDay.Past), message, code);

        /// <summary>Exige data no passado (antes de hoje), pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.InPast"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.InPast"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Compara só a data com <see cref="IClock.Today"/>. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).InPast(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> InPast<T>(this IRuleBuilder<T, DateTime?> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Nullable(builder, new RelativeDateRule<T>(clock, RelativeDay.Past), message, code);

        /// <summary>Exige data no passado (antes de hoje), pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.InPast"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.InPast"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Compara só a data com <see cref="IClock.Today"/>. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).InPast(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> InPast<T>(this IRuleBuilder<T, DateTime?> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new RelativeDateRule<T>(clock, RelativeDay.Past), message, code);

        /// <summary>Exige data no passado (antes de hoje), pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.InPast"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.InPast"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Compara o instante com <see cref="IClock.Now"/>; <c>Today</c> compara a data no fuso do relógio. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).InPast(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> InPast<T>(this IRuleBuilder<T, DateTimeOffset> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, new RelativeInstantRule<T>(clock, RelativeDay.Past), message, code);

        /// <summary>Exige data no passado (antes de hoje), pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.InPast"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.InPast"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Compara o instante com <see cref="IClock.Now"/>; <c>Today</c> compara a data no fuso do relógio. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).InPast(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> InPast<T>(this IRuleBuilder<T, DateTimeOffset> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new RelativeInstantRule<T>(clock, RelativeDay.Past), message, code);

        /// <summary>Exige data no passado (antes de hoje), pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.InPast"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.InPast"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Compara o instante com <see cref="IClock.Now"/>; <c>Today</c> compara a data no fuso do relógio. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).InPast(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> InPast<T>(this IRuleBuilder<T, DateTimeOffset?> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Nullable(builder, new RelativeInstantRule<T>(clock, RelativeDay.Past), message, code);

        /// <summary>Exige data no passado (antes de hoje), pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.InPast"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.InPast"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Compara o instante com <see cref="IClock.Now"/>; <c>Today</c> compara a data no fuso do relógio. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).InPast(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> InPast<T>(this IRuleBuilder<T, DateTimeOffset?> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new RelativeInstantRule<T>(clock, RelativeDay.Past), message, code);

        /// <summary>Exige data no futuro (depois de hoje), pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.InFuture"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.InFuture"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Compara só a data com <see cref="IClock.Today"/>. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).InFuture(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> InFuture<T>(this IRuleBuilder<T, DateTime> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, new RelativeDateRule<T>(clock, RelativeDay.Future), message, code);

        /// <summary>Exige data no futuro (depois de hoje), pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.InFuture"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.InFuture"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Compara só a data com <see cref="IClock.Today"/>. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).InFuture(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> InFuture<T>(this IRuleBuilder<T, DateTime> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new RelativeDateRule<T>(clock, RelativeDay.Future), message, code);

        /// <summary>Exige data no futuro (depois de hoje), pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.InFuture"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.InFuture"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Compara só a data com <see cref="IClock.Today"/>. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).InFuture(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> InFuture<T>(this IRuleBuilder<T, DateTime?> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Nullable(builder, new RelativeDateRule<T>(clock, RelativeDay.Future), message, code);

        /// <summary>Exige data no futuro (depois de hoje), pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.InFuture"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.InFuture"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Compara só a data com <see cref="IClock.Today"/>. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).InFuture(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> InFuture<T>(this IRuleBuilder<T, DateTime?> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new RelativeDateRule<T>(clock, RelativeDay.Future), message, code);

        /// <summary>Exige data no futuro (depois de hoje), pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.InFuture"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.InFuture"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Compara o instante com <see cref="IClock.Now"/>; <c>Today</c> compara a data no fuso do relógio. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).InFuture(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> InFuture<T>(this IRuleBuilder<T, DateTimeOffset> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, new RelativeInstantRule<T>(clock, RelativeDay.Future), message, code);

        /// <summary>Exige data no futuro (depois de hoje), pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.InFuture"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.InFuture"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Compara o instante com <see cref="IClock.Now"/>; <c>Today</c> compara a data no fuso do relógio. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).InFuture(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> InFuture<T>(this IRuleBuilder<T, DateTimeOffset> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new RelativeInstantRule<T>(clock, RelativeDay.Future), message, code);

        /// <summary>Exige data no futuro (depois de hoje), pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.InFuture"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.InFuture"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Compara o instante com <see cref="IClock.Now"/>; <c>Today</c> compara a data no fuso do relógio. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).InFuture(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> InFuture<T>(this IRuleBuilder<T, DateTimeOffset?> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Nullable(builder, new RelativeInstantRule<T>(clock, RelativeDay.Future), message, code);

        /// <summary>Exige data no futuro (depois de hoje), pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.InFuture"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.InFuture"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Compara o instante com <see cref="IClock.Now"/>; <c>Today</c> compara a data no fuso do relógio. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).InFuture(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> InFuture<T>(this IRuleBuilder<T, DateTimeOffset?> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new RelativeInstantRule<T>(clock, RelativeDay.Future), message, code);

        /// <summary>Exige data igual à data de hoje, pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Today"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Today"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Compara só a data com <see cref="IClock.Today"/>. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).Today(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> Today<T>(this IRuleBuilder<T, DateTime> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, new RelativeDateRule<T>(clock, RelativeDay.Today), message, code);

        /// <summary>Exige data igual à data de hoje, pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Today"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Today"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Compara só a data com <see cref="IClock.Today"/>. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).Today(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> Today<T>(this IRuleBuilder<T, DateTime> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new RelativeDateRule<T>(clock, RelativeDay.Today), message, code);

        /// <summary>Exige data igual à data de hoje, pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Today"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Today"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Compara só a data com <see cref="IClock.Today"/>. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).Today(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> Today<T>(this IRuleBuilder<T, DateTime?> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Nullable(builder, new RelativeDateRule<T>(clock, RelativeDay.Today), message, code);

        /// <summary>Exige data igual à data de hoje, pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Today"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Today"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Compara só a data com <see cref="IClock.Today"/>. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).Today(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> Today<T>(this IRuleBuilder<T, DateTime?> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new RelativeDateRule<T>(clock, RelativeDay.Today), message, code);

        /// <summary>Exige data igual à data de hoje, pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Today"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Today"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Compara o instante com <see cref="IClock.Now"/>; <c>Today</c> compara a data no fuso do relógio. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).Today(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> Today<T>(this IRuleBuilder<T, DateTimeOffset> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, new RelativeInstantRule<T>(clock, RelativeDay.Today), message, code);

        /// <summary>Exige data igual à data de hoje, pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Today"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Today"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Compara o instante com <see cref="IClock.Now"/>; <c>Today</c> compara a data no fuso do relógio. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).Today(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> Today<T>(this IRuleBuilder<T, DateTimeOffset> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new RelativeInstantRule<T>(clock, RelativeDay.Today), message, code);

        /// <summary>Exige data igual à data de hoje, pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Today"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Today"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Compara o instante com <see cref="IClock.Now"/>; <c>Today</c> compara a data no fuso do relógio. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).Today(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> Today<T>(this IRuleBuilder<T, DateTimeOffset?> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Nullable(builder, new RelativeInstantRule<T>(clock, RelativeDay.Today), message, code);

        /// <summary>Exige data igual à data de hoje, pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Today"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Today"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Compara o instante com <see cref="IClock.Now"/>; <c>Today</c> compara a data no fuso do relógio. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).Today(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> Today<T>(this IRuleBuilder<T, DateTimeOffset?> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new RelativeInstantRule<T>(clock, RelativeDay.Today), message, code);

        /// <summary>Exige data hoje ou antes, pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.NotInFuture"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.NotInFuture"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Compara só a data com <see cref="IClock.Today"/>. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).NotInFuture(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> NotInFuture<T>(this IRuleBuilder<T, DateTime> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, new RelativeDateRule<T>(clock, RelativeDay.NotFuture), message, code);

        /// <summary>Exige data hoje ou antes, pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.NotInFuture"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.NotInFuture"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Compara só a data com <see cref="IClock.Today"/>. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).NotInFuture(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> NotInFuture<T>(this IRuleBuilder<T, DateTime> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new RelativeDateRule<T>(clock, RelativeDay.NotFuture), message, code);

        /// <summary>Exige data hoje ou antes, pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.NotInFuture"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.NotInFuture"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Compara só a data com <see cref="IClock.Today"/>. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).NotInFuture(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> NotInFuture<T>(this IRuleBuilder<T, DateTime?> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Nullable(builder, new RelativeDateRule<T>(clock, RelativeDay.NotFuture), message, code);

        /// <summary>Exige data hoje ou antes, pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.NotInFuture"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.NotInFuture"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Compara só a data com <see cref="IClock.Today"/>. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).NotInFuture(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> NotInFuture<T>(this IRuleBuilder<T, DateTime?> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new RelativeDateRule<T>(clock, RelativeDay.NotFuture), message, code);

        /// <summary>Exige data hoje ou antes, pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.NotInFuture"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.NotInFuture"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Compara o instante com <see cref="IClock.Now"/>; <c>Today</c> compara a data no fuso do relógio. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).NotInFuture(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> NotInFuture<T>(this IRuleBuilder<T, DateTimeOffset> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, new RelativeInstantRule<T>(clock, RelativeDay.NotFuture), message, code);

        /// <summary>Exige data hoje ou antes, pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.NotInFuture"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.NotInFuture"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Compara o instante com <see cref="IClock.Now"/>; <c>Today</c> compara a data no fuso do relógio. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).NotInFuture(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> NotInFuture<T>(this IRuleBuilder<T, DateTimeOffset> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new RelativeInstantRule<T>(clock, RelativeDay.NotFuture), message, code);

        /// <summary>Exige data hoje ou antes, pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.NotInFuture"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.NotInFuture"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Compara o instante com <see cref="IClock.Now"/>; <c>Today</c> compara a data no fuso do relógio. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).NotInFuture(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> NotInFuture<T>(this IRuleBuilder<T, DateTimeOffset?> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Nullable(builder, new RelativeInstantRule<T>(clock, RelativeDay.NotFuture), message, code);

        /// <summary>Exige data hoje ou antes, pelo relógio informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio, como <see cref="SystemClock.Instance"/> em produção ou um relógio fixo nos testes.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.NotInFuture"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.NotInFuture"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Compara o instante com <see cref="IClock.Now"/>; <c>Today</c> compara a data no fuso do relógio. Nunca usa <see cref="DateTime.Now"/> diretamente. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.IssueDate).NotInFuture(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> NotInFuture<T>(this IRuleBuilder<T, DateTimeOffset?> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new RelativeInstantRule<T>(clock, RelativeDay.NotFuture), message, code);

        /// <summary>Exige data posterior a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Data de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.After"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.After"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).After(new DateTime(2025, 1, 1)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> After<T>(this IRuleBuilder<T, DateTime> builder, DateTime value, string? message = null, string? code = null)
            => Apply.Rule(builder, new DateOrderRule<T, DateTime>(_ => value, true), message, code);

        /// <summary>Exige data posterior a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Data de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.After"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.After"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).After(new DateTime(2025, 1, 1)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> After<T>(this IRuleBuilder<T, DateTime> builder, DateTime value, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new DateOrderRule<T, DateTime>(_ => value, true), message, code);

        /// <summary>Exige data posterior a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Data de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.After"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.After"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).After(new DateTime(2025, 1, 1)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> After<T>(this IRuleBuilder<T, DateTime?> builder, DateTime value, string? message = null, string? code = null)
            => Apply.Nullable(builder, new DateOrderRule<T, DateTime>(_ => value, true), message, code);

        /// <summary>Exige data posterior a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Data de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.After"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.After"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).After(new DateTime(2025, 1, 1)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> After<T>(this IRuleBuilder<T, DateTime?> builder, DateTime value, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new DateOrderRule<T, DateTime>(_ => value, true), message, code);

        /// <summary>Exige data posterior à de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê a data de comparação de outro campo, como <c>x =&gt; x.StartDate</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.After"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.After"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).After(x =&gt; x.StartDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> After<T>(this IRuleBuilder<T, DateTime> builder, Func<T, DateTime> other, string? message = null, string? code = null)
            => Apply.Rule(builder, new DateOrderRule<T, DateTime>(other, true), message, code);

        /// <summary>Exige data posterior à de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê a data de comparação de outro campo, como <c>x =&gt; x.StartDate</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.After"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.After"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).After(x =&gt; x.StartDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> After<T>(this IRuleBuilder<T, DateTime> builder, Func<T, DateTime> other, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new DateOrderRule<T, DateTime>(other, true), message, code);

        /// <summary>Exige data posterior à de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê a data de comparação de outro campo, como <c>x =&gt; x.StartDate</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.After"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.After"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).After(x =&gt; x.StartDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> After<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime> other, string? message = null, string? code = null)
            => Apply.Nullable(builder, new DateOrderRule<T, DateTime>(other, true), message, code);

        /// <summary>Exige data posterior à de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê a data de comparação de outro campo, como <c>x =&gt; x.StartDate</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.After"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.After"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).After(x =&gt; x.StartDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> After<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime> other, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new DateOrderRule<T, DateTime>(other, true), message, code);

        /// <summary>Exige data posterior a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Data de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.After"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.After"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).After(new DateTime(2025, 1, 1)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> After<T>(this IRuleBuilder<T, DateTimeOffset> builder, DateTimeOffset value, string? message = null, string? code = null)
            => Apply.Rule(builder, new DateOrderRule<T, DateTimeOffset>(_ => value, true), message, code);

        /// <summary>Exige data posterior a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Data de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.After"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.After"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).After(new DateTime(2025, 1, 1)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> After<T>(this IRuleBuilder<T, DateTimeOffset> builder, DateTimeOffset value, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new DateOrderRule<T, DateTimeOffset>(_ => value, true), message, code);

        /// <summary>Exige data posterior a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Data de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.After"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.After"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).After(new DateTime(2025, 1, 1)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> After<T>(this IRuleBuilder<T, DateTimeOffset?> builder, DateTimeOffset value, string? message = null, string? code = null)
            => Apply.Nullable(builder, new DateOrderRule<T, DateTimeOffset>(_ => value, true), message, code);

        /// <summary>Exige data posterior a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Data de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.After"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.After"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).After(new DateTime(2025, 1, 1)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> After<T>(this IRuleBuilder<T, DateTimeOffset?> builder, DateTimeOffset value, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new DateOrderRule<T, DateTimeOffset>(_ => value, true), message, code);

        /// <summary>Exige data posterior à de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê a data de comparação de outro campo, como <c>x =&gt; x.StartDate</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.After"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.After"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).After(x =&gt; x.StartDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> After<T>(this IRuleBuilder<T, DateTimeOffset> builder, Func<T, DateTimeOffset> other, string? message = null, string? code = null)
            => Apply.Rule(builder, new DateOrderRule<T, DateTimeOffset>(other, true), message, code);

        /// <summary>Exige data posterior à de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê a data de comparação de outro campo, como <c>x =&gt; x.StartDate</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.After"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.After"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).After(x =&gt; x.StartDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> After<T>(this IRuleBuilder<T, DateTimeOffset> builder, Func<T, DateTimeOffset> other, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new DateOrderRule<T, DateTimeOffset>(other, true), message, code);

        /// <summary>Exige data posterior à de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê a data de comparação de outro campo, como <c>x =&gt; x.StartDate</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.After"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.After"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).After(x =&gt; x.StartDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> After<T>(this IRuleBuilder<T, DateTimeOffset?> builder, Func<T, DateTimeOffset> other, string? message = null, string? code = null)
            => Apply.Nullable(builder, new DateOrderRule<T, DateTimeOffset>(other, true), message, code);

        /// <summary>Exige data posterior à de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê a data de comparação de outro campo, como <c>x =&gt; x.StartDate</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.After"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.After"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).After(x =&gt; x.StartDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> After<T>(this IRuleBuilder<T, DateTimeOffset?> builder, Func<T, DateTimeOffset> other, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new DateOrderRule<T, DateTimeOffset>(other, true), message, code);

        /// <summary>Exige data anterior a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Data de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Before"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Before"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).Before(new DateTime(2025, 1, 1)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> Before<T>(this IRuleBuilder<T, DateTime> builder, DateTime value, string? message = null, string? code = null)
            => Apply.Rule(builder, new DateOrderRule<T, DateTime>(_ => value, false), message, code);

        /// <summary>Exige data anterior a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Data de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Before"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Before"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).Before(new DateTime(2025, 1, 1)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> Before<T>(this IRuleBuilder<T, DateTime> builder, DateTime value, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new DateOrderRule<T, DateTime>(_ => value, false), message, code);

        /// <summary>Exige data anterior a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Data de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Before"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Before"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).Before(new DateTime(2025, 1, 1)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> Before<T>(this IRuleBuilder<T, DateTime?> builder, DateTime value, string? message = null, string? code = null)
            => Apply.Nullable(builder, new DateOrderRule<T, DateTime>(_ => value, false), message, code);

        /// <summary>Exige data anterior a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Data de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Before"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Before"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).Before(new DateTime(2025, 1, 1)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> Before<T>(this IRuleBuilder<T, DateTime?> builder, DateTime value, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new DateOrderRule<T, DateTime>(_ => value, false), message, code);

        /// <summary>Exige data anterior à de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê a data de comparação de outro campo, como <c>x =&gt; x.StartDate</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Before"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Before"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).Before(x =&gt; x.StartDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> Before<T>(this IRuleBuilder<T, DateTime> builder, Func<T, DateTime> other, string? message = null, string? code = null)
            => Apply.Rule(builder, new DateOrderRule<T, DateTime>(other, false), message, code);

        /// <summary>Exige data anterior à de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê a data de comparação de outro campo, como <c>x =&gt; x.StartDate</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Before"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Before"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).Before(x =&gt; x.StartDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> Before<T>(this IRuleBuilder<T, DateTime> builder, Func<T, DateTime> other, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new DateOrderRule<T, DateTime>(other, false), message, code);

        /// <summary>Exige data anterior à de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê a data de comparação de outro campo, como <c>x =&gt; x.StartDate</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Before"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Before"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).Before(x =&gt; x.StartDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> Before<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime> other, string? message = null, string? code = null)
            => Apply.Nullable(builder, new DateOrderRule<T, DateTime>(other, false), message, code);

        /// <summary>Exige data anterior à de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê a data de comparação de outro campo, como <c>x =&gt; x.StartDate</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Before"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Before"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).Before(x =&gt; x.StartDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> Before<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime> other, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new DateOrderRule<T, DateTime>(other, false), message, code);

        /// <summary>Exige data anterior a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Data de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Before"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Before"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).Before(new DateTime(2025, 1, 1)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> Before<T>(this IRuleBuilder<T, DateTimeOffset> builder, DateTimeOffset value, string? message = null, string? code = null)
            => Apply.Rule(builder, new DateOrderRule<T, DateTimeOffset>(_ => value, false), message, code);

        /// <summary>Exige data anterior a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Data de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Before"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Before"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).Before(new DateTime(2025, 1, 1)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> Before<T>(this IRuleBuilder<T, DateTimeOffset> builder, DateTimeOffset value, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new DateOrderRule<T, DateTimeOffset>(_ => value, false), message, code);

        /// <summary>Exige data anterior a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Data de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Before"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Before"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).Before(new DateTime(2025, 1, 1)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> Before<T>(this IRuleBuilder<T, DateTimeOffset?> builder, DateTimeOffset value, string? message = null, string? code = null)
            => Apply.Nullable(builder, new DateOrderRule<T, DateTimeOffset>(_ => value, false), message, code);

        /// <summary>Exige data anterior a <paramref name="value"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Data de comparação, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Before"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Before"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).Before(new DateTime(2025, 1, 1)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> Before<T>(this IRuleBuilder<T, DateTimeOffset?> builder, DateTimeOffset value, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new DateOrderRule<T, DateTimeOffset>(_ => value, false), message, code);

        /// <summary>Exige data anterior à de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê a data de comparação de outro campo, como <c>x =&gt; x.StartDate</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Before"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Before"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).Before(x =&gt; x.StartDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> Before<T>(this IRuleBuilder<T, DateTimeOffset> builder, Func<T, DateTimeOffset> other, string? message = null, string? code = null)
            => Apply.Rule(builder, new DateOrderRule<T, DateTimeOffset>(other, false), message, code);

        /// <summary>Exige data anterior à de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê a data de comparação de outro campo, como <c>x =&gt; x.StartDate</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Before"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Before"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).Before(x =&gt; x.StartDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> Before<T>(this IRuleBuilder<T, DateTimeOffset> builder, Func<T, DateTimeOffset> other, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new DateOrderRule<T, DateTimeOffset>(other, false), message, code);

        /// <summary>Exige data anterior à de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê a data de comparação de outro campo, como <c>x =&gt; x.StartDate</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Before"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Before"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).Before(x =&gt; x.StartDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> Before<T>(this IRuleBuilder<T, DateTimeOffset?> builder, Func<T, DateTimeOffset> other, string? message = null, string? code = null)
            => Apply.Nullable(builder, new DateOrderRule<T, DateTimeOffset>(other, false), message, code);

        /// <summary>Exige data anterior à de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê a data de comparação de outro campo, como <c>x =&gt; x.StartDate</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Before"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Before"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.EndDate).Before(x =&gt; x.StartDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> Before<T>(this IRuleBuilder<T, DateTimeOffset?> builder, Func<T, DateTimeOffset> other, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new DateOrderRule<T, DateTimeOffset>(other, false), message, code);

        /// <summary>Exige data entre as de outros dois campos, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Função que lê a data mínima, inclusive, no marcador <c>{min}</c>.</param>
        /// <param name="max">Função que lê a data máxima, inclusive, no marcador <c>{max}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Between"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Between"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="min"/> ou <paramref name="max"/> é nulo.</exception>
        /// <remarks>Para limites fixos, use <c>Between</c> do Core. As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(leave).Field(x =&gt; x.Date).Between(x =&gt; x.PeriodStart, x =&gt; x.PeriodEnd).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> Between<T>(this IRuleBuilder<T, DateTime> builder, Func<T, DateTime> min, Func<T, DateTime> max, string? message = null, string? code = null)
            => Apply.Rule(builder, new DateBetweenRule<T, DateTime>(min, max), message, code);

        /// <summary>Exige data entre as de outros dois campos, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Função que lê a data mínima, inclusive, no marcador <c>{min}</c>.</param>
        /// <param name="max">Função que lê a data máxima, inclusive, no marcador <c>{max}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Between"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Between"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="min"/>, <paramref name="max"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Para limites fixos, use <c>Between</c> do Core. As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(leave).Field(x =&gt; x.Date).Between(x =&gt; x.PeriodStart, x =&gt; x.PeriodEnd).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> Between<T>(this IRuleBuilder<T, DateTime> builder, Func<T, DateTime> min, Func<T, DateTime> max, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new DateBetweenRule<T, DateTime>(min, max), message, code);

        /// <summary>Exige data entre as de outros dois campos, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Função que lê a data mínima, inclusive, no marcador <c>{min}</c>.</param>
        /// <param name="max">Função que lê a data máxima, inclusive, no marcador <c>{max}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Between"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Between"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="min"/> ou <paramref name="max"/> é nulo.</exception>
        /// <remarks>Para limites fixos, use <c>Between</c> do Core. As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(leave).Field(x =&gt; x.Date).Between(x =&gt; x.PeriodStart, x =&gt; x.PeriodEnd).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> Between<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime> min, Func<T, DateTime> max, string? message = null, string? code = null)
            => Apply.Nullable(builder, new DateBetweenRule<T, DateTime>(min, max), message, code);

        /// <summary>Exige data entre as de outros dois campos, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Função que lê a data mínima, inclusive, no marcador <c>{min}</c>.</param>
        /// <param name="max">Função que lê a data máxima, inclusive, no marcador <c>{max}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Between"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Between"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="min"/>, <paramref name="max"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Para limites fixos, use <c>Between</c> do Core. As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(leave).Field(x =&gt; x.Date).Between(x =&gt; x.PeriodStart, x =&gt; x.PeriodEnd).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> Between<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime> min, Func<T, DateTime> max, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new DateBetweenRule<T, DateTime>(min, max), message, code);

        /// <summary>Exige data entre as de outros dois campos, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Função que lê a data mínima, inclusive, no marcador <c>{min}</c>.</param>
        /// <param name="max">Função que lê a data máxima, inclusive, no marcador <c>{max}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Between"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Between"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="min"/> ou <paramref name="max"/> é nulo.</exception>
        /// <remarks>Para limites fixos, use <c>Between</c> do Core. As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(leave).Field(x =&gt; x.Date).Between(x =&gt; x.PeriodStart, x =&gt; x.PeriodEnd).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> Between<T>(this IRuleBuilder<T, DateTimeOffset> builder, Func<T, DateTimeOffset> min, Func<T, DateTimeOffset> max, string? message = null, string? code = null)
            => Apply.Rule(builder, new DateBetweenRule<T, DateTimeOffset>(min, max), message, code);

        /// <summary>Exige data entre as de outros dois campos, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Função que lê a data mínima, inclusive, no marcador <c>{min}</c>.</param>
        /// <param name="max">Função que lê a data máxima, inclusive, no marcador <c>{max}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Between"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Between"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="min"/>, <paramref name="max"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Para limites fixos, use <c>Between</c> do Core. As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(leave).Field(x =&gt; x.Date).Between(x =&gt; x.PeriodStart, x =&gt; x.PeriodEnd).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> Between<T>(this IRuleBuilder<T, DateTimeOffset> builder, Func<T, DateTimeOffset> min, Func<T, DateTimeOffset> max, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new DateBetweenRule<T, DateTimeOffset>(min, max), message, code);

        /// <summary>Exige data entre as de outros dois campos, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Função que lê a data mínima, inclusive, no marcador <c>{min}</c>.</param>
        /// <param name="max">Função que lê a data máxima, inclusive, no marcador <c>{max}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Between"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Between"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="min"/> ou <paramref name="max"/> é nulo.</exception>
        /// <remarks>Para limites fixos, use <c>Between</c> do Core. As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(leave).Field(x =&gt; x.Date).Between(x =&gt; x.PeriodStart, x =&gt; x.PeriodEnd).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> Between<T>(this IRuleBuilder<T, DateTimeOffset?> builder, Func<T, DateTimeOffset> min, Func<T, DateTimeOffset> max, string? message = null, string? code = null)
            => Apply.Nullable(builder, new DateBetweenRule<T, DateTimeOffset>(min, max), message, code);

        /// <summary>Exige data entre as de outros dois campos, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Função que lê a data mínima, inclusive, no marcador <c>{min}</c>.</param>
        /// <param name="max">Função que lê a data máxima, inclusive, no marcador <c>{max}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Between"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Between"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="min"/>, <paramref name="max"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Para limites fixos, use <c>Between</c> do Core. As datas das mensagens saem no formato dd/MM/yyyy. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(leave).Field(x =&gt; x.Date).Between(x =&gt; x.PeriodStart, x =&gt; x.PeriodEnd).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> Between<T>(this IRuleBuilder<T, DateTimeOffset?> builder, Func<T, DateTimeOffset> min, Func<T, DateTimeOffset> max, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new DateBetweenRule<T, DateTimeOffset>(min, max), message, code);

        /// <summary>Exige, a partir da data de nascimento, idade de pelo menos <paramref name="years"/> anos completos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="years">Idade em anos completos, no marcador <c>{min}</c>.</param>
        /// <param name="clock">Relógio que dá a data de hoje.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.MinAge"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.MinAge"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="years"/> é negativo.</exception>
        /// <remarks>Quem nasceu em 29 de fevereiro completa anos em 1º de março nos anos não bissextos (Código Civil, art. 132, § 3º). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(employee).Field(x =&gt; x.BirthDate).MinAge(18, SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> MinAge<T>(this IRuleBuilder<T, DateTime> builder, int years, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, new AgeRule<T>(years, clock, true), message, code);

        /// <summary>Exige, a partir da data de nascimento, idade de pelo menos <paramref name="years"/> anos completos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="years">Idade em anos completos, no marcador <c>{min}</c>.</param>
        /// <param name="clock">Relógio que dá a data de hoje.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.MinAge"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.MinAge"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="years"/> é negativo.</exception>
        /// <remarks>Quem nasceu em 29 de fevereiro completa anos em 1º de março nos anos não bissextos (Código Civil, art. 132, § 3º). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(employee).Field(x =&gt; x.BirthDate).MinAge(18, SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> MinAge<T>(this IRuleBuilder<T, DateTime> builder, int years, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new AgeRule<T>(years, clock, true), message, code);

        /// <summary>Exige, a partir da data de nascimento, idade de pelo menos <paramref name="years"/> anos completos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="years">Idade em anos completos, no marcador <c>{min}</c>.</param>
        /// <param name="clock">Relógio que dá a data de hoje.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.MinAge"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.MinAge"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="years"/> é negativo.</exception>
        /// <remarks>Quem nasceu em 29 de fevereiro completa anos em 1º de março nos anos não bissextos (Código Civil, art. 132, § 3º). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(employee).Field(x =&gt; x.BirthDate).MinAge(18, SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> MinAge<T>(this IRuleBuilder<T, DateTime?> builder, int years, IClock clock, string? message = null, string? code = null)
            => Apply.Nullable(builder, new AgeRule<T>(years, clock, true), message, code);

        /// <summary>Exige, a partir da data de nascimento, idade de pelo menos <paramref name="years"/> anos completos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="years">Idade em anos completos, no marcador <c>{min}</c>.</param>
        /// <param name="clock">Relógio que dá a data de hoje.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.MinAge"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.MinAge"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="years"/> é negativo.</exception>
        /// <remarks>Quem nasceu em 29 de fevereiro completa anos em 1º de março nos anos não bissextos (Código Civil, art. 132, § 3º). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(employee).Field(x =&gt; x.BirthDate).MinAge(18, SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> MinAge<T>(this IRuleBuilder<T, DateTime?> builder, int years, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new AgeRule<T>(years, clock, true), message, code);

        /// <summary>Exige, a partir da data de nascimento, idade de no máximo <paramref name="years"/> anos completos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="years">Idade em anos completos, no marcador <c>{max}</c>.</param>
        /// <param name="clock">Relógio que dá a data de hoje.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.MaxAge"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.MaxAge"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="years"/> é negativo.</exception>
        /// <remarks>Quem nasceu em 29 de fevereiro completa anos em 1º de março nos anos não bissextos (Código Civil, art. 132, § 3º). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(employee).Field(x =&gt; x.BirthDate).MaxAge(75, SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> MaxAge<T>(this IRuleBuilder<T, DateTime> builder, int years, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, new AgeRule<T>(years, clock, false), message, code);

        /// <summary>Exige, a partir da data de nascimento, idade de no máximo <paramref name="years"/> anos completos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="years">Idade em anos completos, no marcador <c>{max}</c>.</param>
        /// <param name="clock">Relógio que dá a data de hoje.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.MaxAge"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.MaxAge"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="years"/> é negativo.</exception>
        /// <remarks>Quem nasceu em 29 de fevereiro completa anos em 1º de março nos anos não bissextos (Código Civil, art. 132, § 3º). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(employee).Field(x =&gt; x.BirthDate).MaxAge(75, SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> MaxAge<T>(this IRuleBuilder<T, DateTime> builder, int years, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new AgeRule<T>(years, clock, false), message, code);

        /// <summary>Exige, a partir da data de nascimento, idade de no máximo <paramref name="years"/> anos completos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="years">Idade em anos completos, no marcador <c>{max}</c>.</param>
        /// <param name="clock">Relógio que dá a data de hoje.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.MaxAge"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.MaxAge"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="years"/> é negativo.</exception>
        /// <remarks>Quem nasceu em 29 de fevereiro completa anos em 1º de março nos anos não bissextos (Código Civil, art. 132, § 3º). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(employee).Field(x =&gt; x.BirthDate).MaxAge(75, SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> MaxAge<T>(this IRuleBuilder<T, DateTime?> builder, int years, IClock clock, string? message = null, string? code = null)
            => Apply.Nullable(builder, new AgeRule<T>(years, clock, false), message, code);

        /// <summary>Exige, a partir da data de nascimento, idade de no máximo <paramref name="years"/> anos completos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="years">Idade em anos completos, no marcador <c>{max}</c>.</param>
        /// <param name="clock">Relógio que dá a data de hoje.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.MaxAge"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.MaxAge"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="years"/> é negativo.</exception>
        /// <remarks>Quem nasceu em 29 de fevereiro completa anos em 1º de março nos anos não bissextos (Código Civil, art. 132, § 3º). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(employee).Field(x =&gt; x.BirthDate).MaxAge(75, SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> MaxAge<T>(this IRuleBuilder<T, DateTime?> builder, int years, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new AgeRule<T>(years, clock, false), message, code);

        /// <summary>Exige competência no formato <c>MM/AAAA</c>, com mês de 01 a 12.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.YearMonth"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.YearMonth"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payroll).Field(x =&gt; x.Period).YearMonth().Validate(); // "01/2025"
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> YearMonth<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, YearMonthRule<T>.Instance, message, code);

        /// <summary>Exige competência no formato <c>MM/AAAA</c>, com mês de 01 a 12.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.YearMonth"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.YearMonth"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payroll).Field(x =&gt; x.Period).YearMonth().Validate(); // "01/2025"
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> YearMonth<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, YearMonthRule<T>.Instance, message, code);

        /// <summary>Exige horário <c>HH:mm</c> ou <c>HH:mm:ss</c>, de 00:00 a 23:59:59.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Time"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Time"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(shift).Field(x =&gt; x.Start).Time().Validate(); // "08:30"
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Time<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TimeRule<T>.Instance, message, code);

        /// <summary>Exige horário <c>HH:mm</c> ou <c>HH:mm:ss</c>, de 00:00 a 23:59:59.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.Time"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.Time"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(shift).Field(x =&gt; x.Start).Time().Validate(); // "08:30"
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Time<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TimeRule<T>.Instance, message, code);

        /// <summary>Exige data em um dos dias da semana permitidos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="days">Dias permitidos, ao menos um; vão para <c>{compare}</c> em português.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.DayOfWeek"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.DayOfWeek"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="days"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="days"/> está vazio.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="days"/> tem valor fora de <see cref="DayOfWeek"/>.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(delivery).Field(x =&gt; x.Date).DayOfWeekIn(new[] { DayOfWeek.Monday, DayOfWeek.Wednesday }).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> DayOfWeekIn<T>(this IRuleBuilder<T, DateTime> builder, IEnumerable<DayOfWeek> days, string? message = null, string? code = null)
            => Apply.Rule(builder, new DayOfWeekRule<T>(days), message, code);

        /// <summary>Exige data em um dos dias da semana permitidos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="days">Dias permitidos, ao menos um; vão para <c>{compare}</c> em português.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.DayOfWeek"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.DayOfWeek"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="days"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="days"/> está vazio.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="days"/> tem valor fora de <see cref="DayOfWeek"/>.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(delivery).Field(x =&gt; x.Date).DayOfWeekIn(new[] { DayOfWeek.Monday, DayOfWeek.Wednesday }).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> DayOfWeekIn<T>(this IRuleBuilder<T, DateTime> builder, IEnumerable<DayOfWeek> days, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new DayOfWeekRule<T>(days), message, code);

        /// <summary>Exige data em um dos dias da semana permitidos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="days">Dias permitidos, ao menos um; vão para <c>{compare}</c> em português.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.DayOfWeek"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.DayOfWeek"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="days"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="days"/> está vazio.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="days"/> tem valor fora de <see cref="DayOfWeek"/>.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(delivery).Field(x =&gt; x.Date).DayOfWeekIn(new[] { DayOfWeek.Monday, DayOfWeek.Wednesday }).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> DayOfWeekIn<T>(this IRuleBuilder<T, DateTime?> builder, IEnumerable<DayOfWeek> days, string? message = null, string? code = null)
            => Apply.Nullable(builder, new DayOfWeekRule<T>(days), message, code);

        /// <summary>Exige data em um dos dias da semana permitidos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="days">Dias permitidos, ao menos um; vão para <c>{compare}</c> em português.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.DayOfWeek"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.DayOfWeek"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="days"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="days"/> está vazio.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="days"/> tem valor fora de <see cref="DayOfWeek"/>.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(delivery).Field(x =&gt; x.Date).DayOfWeekIn(new[] { DayOfWeek.Monday, DayOfWeek.Wednesday }).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> DayOfWeekIn<T>(this IRuleBuilder<T, DateTime?> builder, IEnumerable<DayOfWeek> days, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, new DayOfWeekRule<T>(days), message, code);

        /// <summary>Exige data de segunda a sexta-feira.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.NotWeekend"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.NotWeekend"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Feriados não são verificados aqui; o calendário de dias úteis fica no módulo de identificação (MaatLib.Brazil). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.DueDate).NotWeekend().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> NotWeekend<T>(this IRuleBuilder<T, DateTime> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, NotWeekendRule<T>.Instance, message, code);

        /// <summary>Exige data de segunda a sexta-feira.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.NotWeekend"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.NotWeekend"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Feriados não são verificados aqui; o calendário de dias úteis fica no módulo de identificação (MaatLib.Brazil). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.DueDate).NotWeekend().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> NotWeekend<T>(this IRuleBuilder<T, DateTime> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, NotWeekendRule<T>.Instance, message, code);

        /// <summary>Exige data de segunda a sexta-feira.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.NotWeekend"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.NotWeekend"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Feriados não são verificados aqui; o calendário de dias úteis fica no módulo de identificação (MaatLib.Brazil). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.DueDate).NotWeekend().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> NotWeekend<T>(this IRuleBuilder<T, DateTime?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, NotWeekendRule<T>.Instance, message, code);

        /// <summary>Exige data de segunda a sexta-feira.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.NotWeekend"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.NotWeekend"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Feriados não são verificados aqui; o calendário de dias úteis fica no módulo de identificação (MaatLib.Brazil). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.DueDate).NotWeekend().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> NotWeekend<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, NotWeekendRule<T>.Instance, message, code);

        /// <summary>Exige data no intervalo do tipo <c>datetime</c> do SQL Server: de 01/01/1753 a 31/12/9999.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.SqlDateTimeRange"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.SqlDateTimeRange"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Evita o erro de estouro ao gravar <see cref="DateTime.MinValue"/> em colunas <c>datetime</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(entity).Field(x =&gt; x.CreatedAt).SqlDateTimeRange().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> SqlDateTimeRange<T>(this IRuleBuilder<T, DateTime> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, SqlDateTimeRangeRule<T>.Instance, message, code);

        /// <summary>Exige data no intervalo do tipo <c>datetime</c> do SQL Server: de 01/01/1753 a 31/12/9999.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.SqlDateTimeRange"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.SqlDateTimeRange"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Evita o erro de estouro ao gravar <see cref="DateTime.MinValue"/> em colunas <c>datetime</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(entity).Field(x =&gt; x.CreatedAt).SqlDateTimeRange().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> SqlDateTimeRange<T>(this IRuleBuilder<T, DateTime> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, SqlDateTimeRangeRule<T>.Instance, message, code);

        /// <summary>Exige data no intervalo do tipo <c>datetime</c> do SQL Server: de 01/01/1753 a 31/12/9999.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.SqlDateTimeRange"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.SqlDateTimeRange"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Evita o erro de estouro ao gravar <see cref="DateTime.MinValue"/> em colunas <c>datetime</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(entity).Field(x =&gt; x.CreatedAt).SqlDateTimeRange().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> SqlDateTimeRange<T>(this IRuleBuilder<T, DateTime?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, SqlDateTimeRangeRule<T>.Instance, message, code);

        /// <summary>Exige data no intervalo do tipo <c>datetime</c> do SQL Server: de 01/01/1753 a 31/12/9999.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="DateErrorCodes.SqlDateTimeRange"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="DateErrorCodes.SqlDateTimeRange"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Evita o erro de estouro ao gravar <see cref="DateTime.MinValue"/> em colunas <c>datetime</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(entity).Field(x =&gt; x.CreatedAt).SqlDateTimeRange().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> SqlDateTimeRange<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, SqlDateTimeRangeRule<T>.Instance, message, code);
    }
}
