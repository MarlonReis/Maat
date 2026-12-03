using MaatLib.Tax;
using MaatLib.Tax.Internal;
using MaatLib.Tax.Pgfn;
using MaatLib.Time;
using System;

namespace MaatLib
{
    /// <summary>Regras da PGFN: inscrição em dívida ativa, certidão conjunta RFB/PGFN e consultas de regularidade.</summary>
    /// <remarks>Módulo Maat.Tax. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado.</remarks>
    public static class PgfnRules
    {
        /// <summary>Exige número de inscrição em dívida ativa da União bem formado (13 dígitos começando por 80).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PgfnErrorCodes.Inscription"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PgfnErrorCodes.Inscription"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Lei 6.830/1980. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(debt).Field(x =&gt; x.InscriptionNumber).DebtInscriptionNumber().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> DebtInscriptionNumber<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.DebtInscriptionNumber<T>(), message, code);

        /// <summary>Exige número de inscrição em dívida ativa da União bem formado (13 dígitos começando por 80).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PgfnErrorCodes.Inscription"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PgfnErrorCodes.Inscription"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 6.830/1980. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(debt).Field(x =&gt; x.InscriptionNumber).DebtInscriptionNumber().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> DebtInscriptionNumber<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.DebtInscriptionNumber<T>(), message, code);

        /// <summary>Exige certidão negativa (CND) ou positiva com efeitos de negativa (CPEN) dentro da validade na data de hoje.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PgfnErrorCodes.Certificate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PgfnErrorCodes.Certificate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Portaria Conjunta RFB/PGFN 1.751/2014 e CTN, arts. 205 e 206. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(supplier).Field(x =&gt; x.Certificate).ValidCertificate().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TaxClearanceCertificate?> ValidCertificate<T>(this IRuleBuilder<T, TaxClearanceCertificate?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.ValidCertificate<T>(SystemClock.Instance), message, code);

        /// <summary>Exige certidão negativa (CND) ou positiva com efeitos de negativa (CPEN) dentro da validade na data de hoje.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PgfnErrorCodes.Certificate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PgfnErrorCodes.Certificate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Portaria Conjunta RFB/PGFN 1.751/2014 e CTN, arts. 205 e 206. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(supplier).Field(x =&gt; x.Certificate).ValidCertificate().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TaxClearanceCertificate?> ValidCertificate<T>(this IRuleBuilder<T, TaxClearanceCertificate?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.ValidCertificate<T>(SystemClock.Instance), message, code);

        /// <summary>Exige certidão negativa (CND) ou positiva com efeitos de negativa (CPEN) dentro da validade na data de hoje.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PgfnErrorCodes.Certificate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PgfnErrorCodes.Certificate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Portaria Conjunta RFB/PGFN 1.751/2014 e CTN, arts. 205 e 206. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(supplier).Field(x =&gt; x.Certificate).ValidCertificate().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TaxClearanceCertificate?> ValidCertificate<T>(this IRuleBuilder<T, TaxClearanceCertificate?> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.ValidCertificate<T>(clock), message, code);

        /// <summary>Exige certidão negativa (CND) ou positiva com efeitos de negativa (CPEN) dentro da validade na data de hoje.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PgfnErrorCodes.Certificate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PgfnErrorCodes.Certificate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Portaria Conjunta RFB/PGFN 1.751/2014 e CTN, arts. 205 e 206. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(supplier).Field(x =&gt; x.Certificate).ValidCertificate().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TaxClearanceCertificate?> ValidCertificate<T>(this IRuleBuilder<T, TaxClearanceCertificate?> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.ValidCertificate<T>(clock), message, code);

        /// <summary>Exige, de forma assíncrona, que o CPF ou CNPJ tenha CND ou CPEN válida na consulta.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="query">Porta de consulta da certidão.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PgfnErrorCodes.Certificate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PgfnErrorCodes.Certificate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="query"/> é nulo.</exception>
        /// <remarks>Portaria Conjunta RFB/PGFN 1.751/2014. Falha da consulta conta como irregular. Use <c>ValidateAsync</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(supplier).Field(x =&gt; x.Cnpj).RegularTaxStatus(certificates).ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> RegularTaxStatus<T>(this IRuleBuilder<T, string?> builder, ITaxClearanceQuery query, string? message = null, string? code = null)
            => Apply.AsyncRule(builder, TaxRules.RegularTaxStatus<T>(query, SystemClock.Instance), message, code);

        /// <summary>Exige, de forma assíncrona, que o CPF ou CNPJ tenha CND ou CPEN válida na consulta.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="query">Porta de consulta da certidão.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PgfnErrorCodes.Certificate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PgfnErrorCodes.Certificate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="query"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Portaria Conjunta RFB/PGFN 1.751/2014. Falha da consulta conta como irregular. Use <c>ValidateAsync</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(supplier).Field(x =&gt; x.Cnpj).RegularTaxStatus(certificates).ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> RegularTaxStatus<T>(this IRuleBuilder<T, string?> builder, ITaxClearanceQuery query, Func<T, string> message, string? code = null)
            => Apply.AsyncRule(builder, TaxRules.RegularTaxStatus<T>(query, SystemClock.Instance), message, code);

        /// <summary>Exige, de forma assíncrona, que o CPF ou CNPJ tenha CND ou CPEN válida na consulta.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="query">Porta de consulta da certidão.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PgfnErrorCodes.Certificate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PgfnErrorCodes.Certificate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="query"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Portaria Conjunta RFB/PGFN 1.751/2014. Falha da consulta conta como irregular. Use <c>ValidateAsync</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(supplier).Field(x =&gt; x.Cnpj).RegularTaxStatus(certificates).ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> RegularTaxStatus<T>(this IRuleBuilder<T, string?> builder, ITaxClearanceQuery query, IClock clock, string? message = null, string? code = null)
            => Apply.AsyncRule(builder, TaxRules.RegularTaxStatus<T>(query, clock), message, code);

        /// <summary>Exige, de forma assíncrona, que o CPF ou CNPJ tenha CND ou CPEN válida na consulta.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="query">Porta de consulta da certidão.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PgfnErrorCodes.Certificate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PgfnErrorCodes.Certificate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="query"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Portaria Conjunta RFB/PGFN 1.751/2014. Falha da consulta conta como irregular. Use <c>ValidateAsync</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(supplier).Field(x =&gt; x.Cnpj).RegularTaxStatus(certificates).ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> RegularTaxStatus<T>(this IRuleBuilder<T, string?> builder, ITaxClearanceQuery query, IClock clock, Func<T, string> message, string? code = null)
            => Apply.AsyncRule(builder, TaxRules.RegularTaxStatus<T>(query, clock), message, code);

        /// <summary>Exige, de forma assíncrona, que o CPF ou CNPJ não tenha débitos inscritos em dívida ativa nem protesto.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="query">Porta de consulta da dívida ativa.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PgfnErrorCodes.Debts"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PgfnErrorCodes.Debts"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="query"/> é nulo.</exception>
        /// <remarks>Lei 6.830/1980 e Lei 9.492/1997. Falha da consulta conta como irregular. Use <c>ValidateAsync</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(supplier).Field(x =&gt; x.Cnpj).NoEnrolledDebts(regularize).ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NoEnrolledDebts<T>(this IRuleBuilder<T, string?> builder, IEnrolledDebtQuery query, string? message = null, string? code = null)
            => Apply.AsyncRule(builder, TaxRules.NoEnrolledDebts<T>(query), message, code);

        /// <summary>Exige, de forma assíncrona, que o CPF ou CNPJ não tenha débitos inscritos em dívida ativa nem protesto.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="query">Porta de consulta da dívida ativa.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PgfnErrorCodes.Debts"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PgfnErrorCodes.Debts"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="query"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 6.830/1980 e Lei 9.492/1997. Falha da consulta conta como irregular. Use <c>ValidateAsync</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(supplier).Field(x =&gt; x.Cnpj).NoEnrolledDebts(regularize).ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NoEnrolledDebts<T>(this IRuleBuilder<T, string?> builder, IEnrolledDebtQuery query, Func<T, string> message, string? code = null)
            => Apply.AsyncRule(builder, TaxRules.NoEnrolledDebts<T>(query), message, code);
    }
}
