using MaatLib.Tax;
using MaatLib.Tax.Internal;
using MaatLib.Tax.SimplesNacional;
using MaatLib.Time;
using System;

namespace MaatLib
{
    /// <summary>Regras do Simples Nacional: limites de receita, atividades impeditivas, crédito de ICMS por CSOSN, Fator R e prazo do PGDAS-D.</summary>
    /// <remarks>Módulo Maat.Tax. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado.</remarks>
    public static class SimplesNacionalRules
    {
        /// <summary>Exige receita bruta anual até o limite do Simples Nacional vigente (R$ 4.800.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Limit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Limit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 3º, II. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.AnnualRevenue).WithinSimplesNacionalLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinSimplesNacionalLimit<T>(this IRuleBuilder<T, decimal> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.SimplesLimit<T>(SystemClock.Instance, limits => limits.GrossRevenue, SimplesNacionalErrorCodes.Limit, () => TaxMessages.SimplesLimit), message, code);

        /// <summary>Exige receita bruta anual até o limite do Simples Nacional vigente (R$ 4.800.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Limit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Limit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 3º, II. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.AnnualRevenue).WithinSimplesNacionalLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinSimplesNacionalLimit<T>(this IRuleBuilder<T, decimal> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.SimplesLimit<T>(SystemClock.Instance, limits => limits.GrossRevenue, SimplesNacionalErrorCodes.Limit, () => TaxMessages.SimplesLimit), message, code);

        /// <summary>Exige receita bruta anual até o limite do Simples Nacional vigente (R$ 4.800.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Limit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Limit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 3º, II. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.AnnualRevenue).WithinSimplesNacionalLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinSimplesNacionalLimit<T>(this IRuleBuilder<T, decimal> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.SimplesLimit<T>(clock, limits => limits.GrossRevenue, SimplesNacionalErrorCodes.Limit, () => TaxMessages.SimplesLimit), message, code);

        /// <summary>Exige receita bruta anual até o limite do Simples Nacional vigente (R$ 4.800.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Limit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Limit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 3º, II. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.AnnualRevenue).WithinSimplesNacionalLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinSimplesNacionalLimit<T>(this IRuleBuilder<T, decimal> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.SimplesLimit<T>(clock, limits => limits.GrossRevenue, SimplesNacionalErrorCodes.Limit, () => TaxMessages.SimplesLimit), message, code);

        /// <summary>Exige receita bruta anual até o limite do Simples Nacional vigente (R$ 4.800.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Limit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Limit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 3º, II. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.AnnualRevenue).WithinSimplesNacionalLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> WithinSimplesNacionalLimit<T>(this IRuleBuilder<T, decimal?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.SimplesLimit<T>(SystemClock.Instance, limits => limits.GrossRevenue, SimplesNacionalErrorCodes.Limit, () => TaxMessages.SimplesLimit), message, code);

        /// <summary>Exige receita bruta anual até o limite do Simples Nacional vigente (R$ 4.800.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Limit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Limit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 3º, II. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.AnnualRevenue).WithinSimplesNacionalLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> WithinSimplesNacionalLimit<T>(this IRuleBuilder<T, decimal?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.SimplesLimit<T>(SystemClock.Instance, limits => limits.GrossRevenue, SimplesNacionalErrorCodes.Limit, () => TaxMessages.SimplesLimit), message, code);

        /// <summary>Exige receita bruta anual até o limite do Simples Nacional vigente (R$ 4.800.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Limit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Limit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 3º, II. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.AnnualRevenue).WithinSimplesNacionalLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> WithinSimplesNacionalLimit<T>(this IRuleBuilder<T, decimal?> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.SimplesLimit<T>(clock, limits => limits.GrossRevenue, SimplesNacionalErrorCodes.Limit, () => TaxMessages.SimplesLimit), message, code);

        /// <summary>Exige receita bruta anual até o limite do Simples Nacional vigente (R$ 4.800.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Limit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Limit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 3º, II. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.AnnualRevenue).WithinSimplesNacionalLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> WithinSimplesNacionalLimit<T>(this IRuleBuilder<T, decimal?> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.SimplesLimit<T>(clock, limits => limits.GrossRevenue, SimplesNacionalErrorCodes.Limit, () => TaxMessages.SimplesLimit), message, code);

        /// <summary>Exige receita bruta anual até o sublimite estadual e municipal vigente (R$ 3.600.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Sublimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Sublimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>LC 123/2006, arts. 19 e 20. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.AnnualRevenue).WithinStateSublimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinStateSublimit<T>(this IRuleBuilder<T, decimal> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.SimplesLimit<T>(SystemClock.Instance, limits => limits.StateSublimit, SimplesNacionalErrorCodes.Sublimit, () => TaxMessages.SimplesSublimit), message, code);

        /// <summary>Exige receita bruta anual até o sublimite estadual e municipal vigente (R$ 3.600.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Sublimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Sublimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, arts. 19 e 20. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.AnnualRevenue).WithinStateSublimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinStateSublimit<T>(this IRuleBuilder<T, decimal> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.SimplesLimit<T>(SystemClock.Instance, limits => limits.StateSublimit, SimplesNacionalErrorCodes.Sublimit, () => TaxMessages.SimplesSublimit), message, code);

        /// <summary>Exige receita bruta anual até o sublimite estadual e municipal vigente (R$ 3.600.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Sublimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Sublimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>LC 123/2006, arts. 19 e 20. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.AnnualRevenue).WithinStateSublimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinStateSublimit<T>(this IRuleBuilder<T, decimal> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.SimplesLimit<T>(clock, limits => limits.StateSublimit, SimplesNacionalErrorCodes.Sublimit, () => TaxMessages.SimplesSublimit), message, code);

        /// <summary>Exige receita bruta anual até o sublimite estadual e municipal vigente (R$ 3.600.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Sublimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Sublimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, arts. 19 e 20. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.AnnualRevenue).WithinStateSublimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinStateSublimit<T>(this IRuleBuilder<T, decimal> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.SimplesLimit<T>(clock, limits => limits.StateSublimit, SimplesNacionalErrorCodes.Sublimit, () => TaxMessages.SimplesSublimit), message, code);

        /// <summary>Exige receita bruta anual até o sublimite estadual e municipal vigente (R$ 3.600.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Sublimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Sublimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>LC 123/2006, arts. 19 e 20. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.AnnualRevenue).WithinStateSublimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> WithinStateSublimit<T>(this IRuleBuilder<T, decimal?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.SimplesLimit<T>(SystemClock.Instance, limits => limits.StateSublimit, SimplesNacionalErrorCodes.Sublimit, () => TaxMessages.SimplesSublimit), message, code);

        /// <summary>Exige receita bruta anual até o sublimite estadual e municipal vigente (R$ 3.600.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Sublimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Sublimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, arts. 19 e 20. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.AnnualRevenue).WithinStateSublimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> WithinStateSublimit<T>(this IRuleBuilder<T, decimal?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.SimplesLimit<T>(SystemClock.Instance, limits => limits.StateSublimit, SimplesNacionalErrorCodes.Sublimit, () => TaxMessages.SimplesSublimit), message, code);

        /// <summary>Exige receita bruta anual até o sublimite estadual e municipal vigente (R$ 3.600.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Sublimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Sublimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>LC 123/2006, arts. 19 e 20. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.AnnualRevenue).WithinStateSublimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> WithinStateSublimit<T>(this IRuleBuilder<T, decimal?> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.SimplesLimit<T>(clock, limits => limits.StateSublimit, SimplesNacionalErrorCodes.Sublimit, () => TaxMessages.SimplesSublimit), message, code);

        /// <summary>Exige receita bruta anual até o sublimite estadual e municipal vigente (R$ 3.600.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Sublimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Sublimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, arts. 19 e 20. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.AnnualRevenue).WithinStateSublimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> WithinStateSublimit<T>(this IRuleBuilder<T, decimal?> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.SimplesLimit<T>(clock, limits => limits.StateSublimit, SimplesNacionalErrorCodes.Sublimit, () => TaxMessages.SimplesSublimit), message, code);

        /// <summary>Exige receita bruta anual até o limite do MEI vigente (R$ 81.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.MeiLimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.MeiLimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 18-A, §1º. No ano de início, use <see cref="SimplesNacionalLimits.Proportional"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(mei).Field(x =&gt; x.AnnualRevenue).WithinMeiLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinMeiLimit<T>(this IRuleBuilder<T, decimal> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.SimplesLimit<T>(SystemClock.Instance, limits => limits.Mei, SimplesNacionalErrorCodes.MeiLimit, () => TaxMessages.MeiLimit), message, code);

        /// <summary>Exige receita bruta anual até o limite do MEI vigente (R$ 81.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.MeiLimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.MeiLimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 18-A, §1º. No ano de início, use <see cref="SimplesNacionalLimits.Proportional"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(mei).Field(x =&gt; x.AnnualRevenue).WithinMeiLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinMeiLimit<T>(this IRuleBuilder<T, decimal> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.SimplesLimit<T>(SystemClock.Instance, limits => limits.Mei, SimplesNacionalErrorCodes.MeiLimit, () => TaxMessages.MeiLimit), message, code);

        /// <summary>Exige receita bruta anual até o limite do MEI vigente (R$ 81.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.MeiLimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.MeiLimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 18-A, §1º. No ano de início, use <see cref="SimplesNacionalLimits.Proportional"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(mei).Field(x =&gt; x.AnnualRevenue).WithinMeiLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinMeiLimit<T>(this IRuleBuilder<T, decimal> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.SimplesLimit<T>(clock, limits => limits.Mei, SimplesNacionalErrorCodes.MeiLimit, () => TaxMessages.MeiLimit), message, code);

        /// <summary>Exige receita bruta anual até o limite do MEI vigente (R$ 81.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.MeiLimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.MeiLimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 18-A, §1º. No ano de início, use <see cref="SimplesNacionalLimits.Proportional"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(mei).Field(x =&gt; x.AnnualRevenue).WithinMeiLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinMeiLimit<T>(this IRuleBuilder<T, decimal> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.SimplesLimit<T>(clock, limits => limits.Mei, SimplesNacionalErrorCodes.MeiLimit, () => TaxMessages.MeiLimit), message, code);

        /// <summary>Exige receita bruta anual até o limite do MEI vigente (R$ 81.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.MeiLimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.MeiLimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 18-A, §1º. No ano de início, use <see cref="SimplesNacionalLimits.Proportional"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(mei).Field(x =&gt; x.AnnualRevenue).WithinMeiLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> WithinMeiLimit<T>(this IRuleBuilder<T, decimal?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.SimplesLimit<T>(SystemClock.Instance, limits => limits.Mei, SimplesNacionalErrorCodes.MeiLimit, () => TaxMessages.MeiLimit), message, code);

        /// <summary>Exige receita bruta anual até o limite do MEI vigente (R$ 81.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.MeiLimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.MeiLimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 18-A, §1º. No ano de início, use <see cref="SimplesNacionalLimits.Proportional"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(mei).Field(x =&gt; x.AnnualRevenue).WithinMeiLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> WithinMeiLimit<T>(this IRuleBuilder<T, decimal?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.SimplesLimit<T>(SystemClock.Instance, limits => limits.Mei, SimplesNacionalErrorCodes.MeiLimit, () => TaxMessages.MeiLimit), message, code);

        /// <summary>Exige receita bruta anual até o limite do MEI vigente (R$ 81.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.MeiLimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.MeiLimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 18-A, §1º. No ano de início, use <see cref="SimplesNacionalLimits.Proportional"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(mei).Field(x =&gt; x.AnnualRevenue).WithinMeiLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> WithinMeiLimit<T>(this IRuleBuilder<T, decimal?> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.SimplesLimit<T>(clock, limits => limits.Mei, SimplesNacionalErrorCodes.MeiLimit, () => TaxMessages.MeiLimit), message, code);

        /// <summary>Exige receita bruta anual até o limite do MEI vigente (R$ 81.000,00).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.MeiLimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.MeiLimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 18-A, §1º. No ano de início, use <see cref="SimplesNacionalLimits.Proportional"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(mei).Field(x =&gt; x.AnnualRevenue).WithinMeiLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> WithinMeiLimit<T>(this IRuleBuilder<T, decimal?> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.SimplesLimit<T>(clock, limits => limits.Mei, SimplesNacionalErrorCodes.MeiLimit, () => TaxMessages.MeiLimit), message, code);

        /// <summary>Exige subclasse CNAE que não seja impeditiva ao Simples Nacional (ambíguas são aceitas).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.ImpedingActivity"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.ImpedingActivity"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Resolução CGSN 140/2018, Anexos VI e VII. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.MainActivity).Cnae().AllowedInSimplesNacional().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> AllowedInSimplesNacional<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.AllowedInSimplesNacional<T>(), message, code);

        /// <summary>Exige subclasse CNAE que não seja impeditiva ao Simples Nacional (ambíguas são aceitas).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.ImpedingActivity"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.ImpedingActivity"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Resolução CGSN 140/2018, Anexos VI e VII. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.MainActivity).Cnae().AllowedInSimplesNacional().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> AllowedInSimplesNacional<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.AllowedInSimplesNacional<T>(), message, code);

        /// <summary>Exige crédito de ICMS zerado quando o CSOSN não permite crédito (só 101, 201 e 900 permitem).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="csosn">Função que devolve o CSOSN do item; quando ele é nulo ou inexistente, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CsosnErrorCodes.Credit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CsosnErrorCodes.Credit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="csosn"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 23, e Ajuste SINIEF 07/2005. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IcmsCredit).AllowsIcmsCredit(x =&gt; x.Csosn).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> AllowsIcmsCredit<T>(this IRuleBuilder<T, decimal> builder, Func<T, string?> csosn, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.AllowsIcmsCredit<T>(csosn), message, code);

        /// <summary>Exige crédito de ICMS zerado quando o CSOSN não permite crédito (só 101, 201 e 900 permitem).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="csosn">Função que devolve o CSOSN do item; quando ele é nulo ou inexistente, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CsosnErrorCodes.Credit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CsosnErrorCodes.Credit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="csosn"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 23, e Ajuste SINIEF 07/2005. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IcmsCredit).AllowsIcmsCredit(x =&gt; x.Csosn).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> AllowsIcmsCredit<T>(this IRuleBuilder<T, decimal> builder, Func<T, string?> csosn, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.AllowsIcmsCredit<T>(csosn), message, code);

        /// <summary>Exige crédito de ICMS zerado quando o CSOSN não permite crédito (só 101, 201 e 900 permitem).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="csosn">Função que devolve o CSOSN do item; quando ele é nulo ou inexistente, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CsosnErrorCodes.Credit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CsosnErrorCodes.Credit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="csosn"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 23, e Ajuste SINIEF 07/2005. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IcmsCredit).AllowsIcmsCredit(x =&gt; x.Csosn).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> AllowsIcmsCredit<T>(this IRuleBuilder<T, decimal?> builder, Func<T, string?> csosn, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.AllowsIcmsCredit<T>(csosn), message, code);

        /// <summary>Exige crédito de ICMS zerado quando o CSOSN não permite crédito (só 101, 201 e 900 permitem).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="csosn">Função que devolve o CSOSN do item; quando ele é nulo ou inexistente, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CsosnErrorCodes.Credit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CsosnErrorCodes.Credit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="csosn"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 23, e Ajuste SINIEF 07/2005. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IcmsCredit).AllowsIcmsCredit(x =&gt; x.Csosn).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> AllowsIcmsCredit<T>(this IRuleBuilder<T, decimal?> builder, Func<T, string?> csosn, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.AllowsIcmsCredit<T>(csosn), message, code);

        /// <summary>Exige, nas atividades sujeitas ao Fator R, o Anexo III com folha de pelo menos 28% da receita e o Anexo V abaixo disso. Os demais anexos não são conferidos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="payroll">Função que devolve a folha dos 12 meses anteriores.</param>
        /// <param name="rbt12">Função que devolve a receita bruta dos 12 meses anteriores.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.FactorR"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.FactorR"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="payroll"/> ou <paramref name="rbt12"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 18, §5º-J e §5º-M. Quando a folha ou a receita é nula (ou a receita é zero), a regra não se aplica. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Annex).MatchesFactorR(x =&gt; x.Payroll12, x =&gt; x.Rbt12).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, SimplesNacionalAnnex> MatchesFactorR<T>(this IRuleBuilder<T, SimplesNacionalAnnex> builder, Func<T, decimal?> payroll, Func<T, decimal?> rbt12, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.MatchesFactorR<T>(payroll, rbt12, SystemClock.Instance), message, code);

        /// <summary>Exige, nas atividades sujeitas ao Fator R, o Anexo III com folha de pelo menos 28% da receita e o Anexo V abaixo disso. Os demais anexos não são conferidos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="payroll">Função que devolve a folha dos 12 meses anteriores.</param>
        /// <param name="rbt12">Função que devolve a receita bruta dos 12 meses anteriores.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.FactorR"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.FactorR"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="payroll"/>, <paramref name="rbt12"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 18, §5º-J e §5º-M. Quando a folha ou a receita é nula (ou a receita é zero), a regra não se aplica. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Annex).MatchesFactorR(x =&gt; x.Payroll12, x =&gt; x.Rbt12).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, SimplesNacionalAnnex> MatchesFactorR<T>(this IRuleBuilder<T, SimplesNacionalAnnex> builder, Func<T, decimal?> payroll, Func<T, decimal?> rbt12, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.MatchesFactorR<T>(payroll, rbt12, SystemClock.Instance), message, code);

        /// <summary>Exige, nas atividades sujeitas ao Fator R, o Anexo III com folha de pelo menos 28% da receita e o Anexo V abaixo disso. Os demais anexos não são conferidos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="payroll">Função que devolve a folha dos 12 meses anteriores.</param>
        /// <param name="rbt12">Função que devolve a receita bruta dos 12 meses anteriores.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.FactorR"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.FactorR"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="payroll"/>, <paramref name="rbt12"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 18, §5º-J e §5º-M. Quando a folha ou a receita é nula (ou a receita é zero), a regra não se aplica. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Annex).MatchesFactorR(x =&gt; x.Payroll12, x =&gt; x.Rbt12).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, SimplesNacionalAnnex> MatchesFactorR<T>(this IRuleBuilder<T, SimplesNacionalAnnex> builder, Func<T, decimal?> payroll, Func<T, decimal?> rbt12, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.MatchesFactorR<T>(payroll, rbt12, clock), message, code);

        /// <summary>Exige, nas atividades sujeitas ao Fator R, o Anexo III com folha de pelo menos 28% da receita e o Anexo V abaixo disso. Os demais anexos não são conferidos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="payroll">Função que devolve a folha dos 12 meses anteriores.</param>
        /// <param name="rbt12">Função que devolve a receita bruta dos 12 meses anteriores.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.FactorR"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.FactorR"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="payroll"/>, <paramref name="rbt12"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 18, §5º-J e §5º-M. Quando a folha ou a receita é nula (ou a receita é zero), a regra não se aplica. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Annex).MatchesFactorR(x =&gt; x.Payroll12, x =&gt; x.Rbt12).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, SimplesNacionalAnnex> MatchesFactorR<T>(this IRuleBuilder<T, SimplesNacionalAnnex> builder, Func<T, decimal?> payroll, Func<T, decimal?> rbt12, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.MatchesFactorR<T>(payroll, rbt12, clock), message, code);

        /// <summary>Exige, nas atividades sujeitas ao Fator R, o Anexo III com folha de pelo menos 28% da receita e o Anexo V abaixo disso. Os demais anexos não são conferidos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="payroll">Função que devolve a folha dos 12 meses anteriores.</param>
        /// <param name="rbt12">Função que devolve a receita bruta dos 12 meses anteriores.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.FactorR"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.FactorR"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="payroll"/> ou <paramref name="rbt12"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 18, §5º-J e §5º-M. Quando a folha ou a receita é nula (ou a receita é zero), a regra não se aplica. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Annex).MatchesFactorR(x =&gt; x.Payroll12, x =&gt; x.Rbt12).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, SimplesNacionalAnnex?> MatchesFactorR<T>(this IRuleBuilder<T, SimplesNacionalAnnex?> builder, Func<T, decimal?> payroll, Func<T, decimal?> rbt12, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.MatchesFactorR<T>(payroll, rbt12, SystemClock.Instance), message, code);

        /// <summary>Exige, nas atividades sujeitas ao Fator R, o Anexo III com folha de pelo menos 28% da receita e o Anexo V abaixo disso. Os demais anexos não são conferidos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="payroll">Função que devolve a folha dos 12 meses anteriores.</param>
        /// <param name="rbt12">Função que devolve a receita bruta dos 12 meses anteriores.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.FactorR"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.FactorR"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="payroll"/>, <paramref name="rbt12"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 18, §5º-J e §5º-M. Quando a folha ou a receita é nula (ou a receita é zero), a regra não se aplica. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Annex).MatchesFactorR(x =&gt; x.Payroll12, x =&gt; x.Rbt12).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, SimplesNacionalAnnex?> MatchesFactorR<T>(this IRuleBuilder<T, SimplesNacionalAnnex?> builder, Func<T, decimal?> payroll, Func<T, decimal?> rbt12, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.MatchesFactorR<T>(payroll, rbt12, SystemClock.Instance), message, code);

        /// <summary>Exige, nas atividades sujeitas ao Fator R, o Anexo III com folha de pelo menos 28% da receita e o Anexo V abaixo disso. Os demais anexos não são conferidos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="payroll">Função que devolve a folha dos 12 meses anteriores.</param>
        /// <param name="rbt12">Função que devolve a receita bruta dos 12 meses anteriores.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.FactorR"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.FactorR"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="payroll"/>, <paramref name="rbt12"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 18, §5º-J e §5º-M. Quando a folha ou a receita é nula (ou a receita é zero), a regra não se aplica. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Annex).MatchesFactorR(x =&gt; x.Payroll12, x =&gt; x.Rbt12).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, SimplesNacionalAnnex?> MatchesFactorR<T>(this IRuleBuilder<T, SimplesNacionalAnnex?> builder, Func<T, decimal?> payroll, Func<T, decimal?> rbt12, IClock clock, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.MatchesFactorR<T>(payroll, rbt12, clock), message, code);

        /// <summary>Exige, nas atividades sujeitas ao Fator R, o Anexo III com folha de pelo menos 28% da receita e o Anexo V abaixo disso. Os demais anexos não são conferidos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="payroll">Função que devolve a folha dos 12 meses anteriores.</param>
        /// <param name="rbt12">Função que devolve a receita bruta dos 12 meses anteriores.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.FactorR"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.FactorR"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="payroll"/>, <paramref name="rbt12"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 18, §5º-J e §5º-M. Quando a folha ou a receita é nula (ou a receita é zero), a regra não se aplica. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Annex).MatchesFactorR(x =&gt; x.Payroll12, x =&gt; x.Rbt12).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, SimplesNacionalAnnex?> MatchesFactorR<T>(this IRuleBuilder<T, SimplesNacionalAnnex?> builder, Func<T, decimal?> payroll, Func<T, decimal?> rbt12, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.MatchesFactorR<T>(payroll, rbt12, clock), message, code);

        /// <summary>Exige data de entrega do PGDAS-D até o prazo do período (dia 20 do mês seguinte, prorrogado para o próximo dia útil).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="period">Função que devolve o período de apuração; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Deadline"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Deadline"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="period"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 21, III, e Resolução CGSN 140/2018, art. 38. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(declaration).Field(x =&gt; x.SubmittedAt).OnOrBeforePgdasDeadline(x =&gt; x.Period).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> OnOrBeforePgdasDeadline<T>(this IRuleBuilder<T, DateTime> builder, Func<T, DateTime?> period, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.PgdasDeadline<T>(period), message, code);

        /// <summary>Exige data de entrega do PGDAS-D até o prazo do período (dia 20 do mês seguinte, prorrogado para o próximo dia útil).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="period">Função que devolve o período de apuração; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Deadline"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Deadline"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="period"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 21, III, e Resolução CGSN 140/2018, art. 38. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(declaration).Field(x =&gt; x.SubmittedAt).OnOrBeforePgdasDeadline(x =&gt; x.Period).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> OnOrBeforePgdasDeadline<T>(this IRuleBuilder<T, DateTime> builder, Func<T, DateTime?> period, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.PgdasDeadline<T>(period), message, code);

        /// <summary>Exige data de entrega do PGDAS-D até o prazo do período (dia 20 do mês seguinte, prorrogado para o próximo dia útil).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="period">Função que devolve o período de apuração; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Deadline"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Deadline"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="period"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 21, III, e Resolução CGSN 140/2018, art. 38. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(declaration).Field(x =&gt; x.SubmittedAt).OnOrBeforePgdasDeadline(x =&gt; x.Period).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> OnOrBeforePgdasDeadline<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime?> period, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.PgdasDeadline<T>(period), message, code);

        /// <summary>Exige data de entrega do PGDAS-D até o prazo do período (dia 20 do mês seguinte, prorrogado para o próximo dia útil).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="period">Função que devolve o período de apuração; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SimplesNacionalErrorCodes.Deadline"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SimplesNacionalErrorCodes.Deadline"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="period"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 123/2006, art. 21, III, e Resolução CGSN 140/2018, art. 38. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(declaration).Field(x =&gt; x.SubmittedAt).OnOrBeforePgdasDeadline(x =&gt; x.Period).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> OnOrBeforePgdasDeadline<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime?> period, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.PgdasDeadline<T>(period), message, code);
    }
}
