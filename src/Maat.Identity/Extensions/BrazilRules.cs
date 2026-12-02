using System;
using MaatLib.Identity;
using MaatLib.Identity.Internal;
using MaatLib.Brazil;

namespace MaatLib
{
    /// <summary>Regras da base comum do Brasil: UF, telefone, DDD, valor em reais, dia útil e fuso horário.</summary>
    /// <remarks>Namespace <c>MaatLib.Brazil</c>, no assembly Maat.Identity. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado.</remarks>
    public static class BrazilRules
    {
        /// <summary>Exige a sigla de uma das 27 UFs, ignorando caixa.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.State"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.State"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Siglas da DTB/IBGE. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(address).Field(x => x.State).Required().State().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> State<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, StateRule<T>(), message, code);

        /// <summary>Exige a sigla de uma das 27 UFs, ignorando caixa.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.State"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.State"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Siglas da DTB/IBGE. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(address).Field(x => x.State).Required().State().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> State<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, StateRule<T>(), message, code);

        /// <summary>Exige o código IBGE de uma UF (11 a 53).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.StateIbgeCode"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.StateIbgeCode"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Códigos da DTB/IBGE, os mesmos do cUF da NF-e. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x => x.StateCode).StateIbgeCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> StateIbgeCode<T>(this IRuleBuilder<T, int> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, StateIbgeCodeRule<T>(), message, code);

        /// <summary>Exige o código IBGE de uma UF (11 a 53).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.StateIbgeCode"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.StateIbgeCode"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Códigos da DTB/IBGE, os mesmos do cUF da NF-e. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x => x.StateCode).StateIbgeCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> StateIbgeCode<T>(this IRuleBuilder<T, int> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, StateIbgeCodeRule<T>(), message, code);

        /// <summary>Exige o código IBGE de uma UF (11 a 53).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.StateIbgeCode"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.StateIbgeCode"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Códigos da DTB/IBGE, os mesmos do cUF da NF-e. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x => x.StateCode).StateIbgeCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int?> StateIbgeCode<T>(this IRuleBuilder<T, int?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, StateIbgeCodeRule<T>(), message, code);

        /// <summary>Exige o código IBGE de uma UF (11 a 53).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.StateIbgeCode"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.StateIbgeCode"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Códigos da DTB/IBGE, os mesmos do cUF da NF-e. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x => x.StateCode).StateIbgeCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int?> StateIbgeCode<T>(this IRuleBuilder<T, int?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, StateIbgeCodeRule<T>(), message, code);

        /// <summary>Exige telefone brasileiro com DDD válido, fixo ou celular, com ou sem máscara e +55.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.Phone"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.Phone"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Regulamento Geral de Numeração da Anatel (veja <see cref="BrazilianPhone"/>). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contact).Field(x => x.Phone).Phone().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Phone<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, PhoneRule<T>(), message, code);

        /// <summary>Exige telefone brasileiro com DDD válido, fixo ou celular, com ou sem máscara e +55.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.Phone"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.Phone"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Regulamento Geral de Numeração da Anatel (veja <see cref="BrazilianPhone"/>). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contact).Field(x => x.Phone).Phone().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Phone<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, PhoneRule<T>(), message, code);

        /// <summary>Exige celular brasileiro: DDD válido e 9 dígitos começando por 9.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.MobilePhone"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.MobilePhone"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nono dígito obrigatório em todos os celulares desde 2016 (Anatel). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contact).Field(x => x.Mobile).Required().MobilePhone().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MobilePhone<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, MobilePhoneRule<T>(), message, code);

        /// <summary>Exige celular brasileiro: DDD válido e 9 dígitos começando por 9.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.MobilePhone"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.MobilePhone"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nono dígito obrigatório em todos os celulares desde 2016 (Anatel). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contact).Field(x => x.Mobile).Required().MobilePhone().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MobilePhone<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, MobilePhoneRule<T>(), message, code);

        /// <summary>Exige um DDD existente (67 códigos de área).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.AreaCode"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.AreaCode"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Regulamento Geral de Numeração da Anatel. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contact).Field(x => x.AreaCode).AreaCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> AreaCode<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, AreaCodeRule<T>(), message, code);

        /// <summary>Exige um DDD existente (67 códigos de área).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.AreaCode"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.AreaCode"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Regulamento Geral de Numeração da Anatel. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contact).Field(x => x.AreaCode).AreaCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> AreaCode<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, AreaCodeRule<T>(), message, code);

        /// <summary>Exige valor em reais no formato brasileiro, como <c>1.234,56</c> ou <c>R$ 10,5</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.Currency"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.Currency"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Vírgula decimal, até duas casas e milhares agrupados de três em três (veja <see cref="BrazilianCurrency.Parse"/>). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(form).Field(x => x.AmountText).Currency().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Currency<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, CurrencyRule<T>(), message, code);

        /// <summary>Exige valor em reais no formato brasileiro, como <c>1.234,56</c> ou <c>R$ 10,5</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.Currency"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.Currency"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Vírgula decimal, até duas casas e milhares agrupados de três em três (veja <see cref="BrazilianCurrency.Parse"/>). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(form).Field(x => x.AmountText).Currency().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Currency<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, CurrencyRule<T>(), message, code);

        /// <summary>Exige dia útil no calendário nacional: de segunda a sexta, sem feriado nacional, Carnaval nem Corpus Christi.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.BusinessDay"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.BusinessDay"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Feriados de <see cref="NationalHolidayProvider"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x => x.DueDate).BusinessDay().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> BusinessDay<T>(this IRuleBuilder<T, DateTime> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, BusinessDayRule<T>(), message, code);

        /// <summary>Exige dia útil no calendário nacional: de segunda a sexta, sem feriado nacional, Carnaval nem Corpus Christi.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.BusinessDay"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.BusinessDay"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Feriados de <see cref="NationalHolidayProvider"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x => x.DueDate).BusinessDay().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> BusinessDay<T>(this IRuleBuilder<T, DateTime> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, BusinessDayRule<T>(), message, code);

        /// <summary>Exige dia útil no calendário nacional: de segunda a sexta, sem feriado nacional, Carnaval nem Corpus Christi.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.BusinessDay"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.BusinessDay"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Feriados de <see cref="NationalHolidayProvider"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x => x.DueDate).BusinessDay().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> BusinessDay<T>(this IRuleBuilder<T, DateTime?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, BusinessDayRule<T>(), message, code);

        /// <summary>Exige dia útil no calendário nacional: de segunda a sexta, sem feriado nacional, Carnaval nem Corpus Christi.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.BusinessDay"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.BusinessDay"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Feriados de <see cref="NationalHolidayProvider"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x => x.DueDate).BusinessDay().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> BusinessDay<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, BusinessDayRule<T>(), message, code);

        /// <summary>Exige dia útil no calendário informado, que pode incluir feriados estaduais e municipais.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="calendar">Calendário com os feriados considerados, como <see cref="BusinessCalendar.National"/>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.BusinessDay"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.BusinessDay"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="calendar"/> é nulo.</exception>
        /// <remarks>O calendário recebe os feriados por <see cref="IHolidayProvider"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x => x.DueDate).BusinessDay(new BusinessCalendar(NationalHolidayProvider.Instance, cityHolidays)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> BusinessDay<T>(this IRuleBuilder<T, DateTime> builder, BusinessCalendar calendar, string? message = null, string? code = null)
            => Apply.Rule(builder, BusinessDayRule<T>(calendar), message, code);

        /// <summary>Exige dia útil no calendário informado, que pode incluir feriados estaduais e municipais.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="calendar">Calendário com os feriados considerados, como <see cref="BusinessCalendar.National"/>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.BusinessDay"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.BusinessDay"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="calendar"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>O calendário recebe os feriados por <see cref="IHolidayProvider"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x => x.DueDate).BusinessDay(new BusinessCalendar(NationalHolidayProvider.Instance, cityHolidays)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime> BusinessDay<T>(this IRuleBuilder<T, DateTime> builder, BusinessCalendar calendar, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, BusinessDayRule<T>(calendar), message, code);

        /// <summary>Exige dia útil no calendário informado, que pode incluir feriados estaduais e municipais.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="calendar">Calendário com os feriados considerados, como <see cref="BusinessCalendar.National"/>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.BusinessDay"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.BusinessDay"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="calendar"/> é nulo.</exception>
        /// <remarks>O calendário recebe os feriados por <see cref="IHolidayProvider"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x => x.DueDate).BusinessDay(new BusinessCalendar(NationalHolidayProvider.Instance, cityHolidays)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> BusinessDay<T>(this IRuleBuilder<T, DateTime?> builder, BusinessCalendar calendar, string? message = null, string? code = null)
            => Apply.Nullable(builder, BusinessDayRule<T>(calendar), message, code);

        /// <summary>Exige dia útil no calendário informado, que pode incluir feriados estaduais e municipais.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="calendar">Calendário com os feriados considerados, como <see cref="BusinessCalendar.National"/>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.BusinessDay"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.BusinessDay"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="calendar"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>O calendário recebe os feriados por <see cref="IHolidayProvider"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x => x.DueDate).BusinessDay(new BusinessCalendar(NationalHolidayProvider.Instance, cityHolidays)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> BusinessDay<T>(this IRuleBuilder<T, DateTime?> builder, BusinessCalendar calendar, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, BusinessDayRule<T>(calendar), message, code);

        /// <summary>Exige data e hora com o deslocamento de um fuso oficial do Brasil (UTC-2 a UTC-5).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.TimeZone"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.TimeZone"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Decreto 9.772/2019: sem horário de verão, deslocamentos fixos. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(evt).Field(x => x.OccurredAt).BrazilianOffset().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> BrazilianOffset<T>(this IRuleBuilder<T, DateTimeOffset> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, BrazilianOffsetRule<T>(), message, code);

        /// <summary>Exige data e hora com o deslocamento de um fuso oficial do Brasil (UTC-2 a UTC-5).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.TimeZone"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.TimeZone"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Decreto 9.772/2019: sem horário de verão, deslocamentos fixos. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(evt).Field(x => x.OccurredAt).BrazilianOffset().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset> BrazilianOffset<T>(this IRuleBuilder<T, DateTimeOffset> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, BrazilianOffsetRule<T>(), message, code);

        /// <summary>Exige data e hora com o deslocamento de um fuso oficial do Brasil (UTC-2 a UTC-5).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.TimeZone"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.TimeZone"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Decreto 9.772/2019: sem horário de verão, deslocamentos fixos. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(evt).Field(x => x.OccurredAt).BrazilianOffset().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> BrazilianOffset<T>(this IRuleBuilder<T, DateTimeOffset?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, BrazilianOffsetRule<T>(), message, code);

        /// <summary>Exige data e hora com o deslocamento de um fuso oficial do Brasil (UTC-2 a UTC-5).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BrazilErrorCodes.TimeZone"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BrazilErrorCodes.TimeZone"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Decreto 9.772/2019: sem horário de verão, deslocamentos fixos. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(evt).Field(x => x.OccurredAt).BrazilianOffset().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTimeOffset?> BrazilianOffset<T>(this IRuleBuilder<T, DateTimeOffset?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, BrazilianOffsetRule<T>(), message, code);

        private static TextRule<T> StateRule<T>()
            => new TextRule<T>(BrazilErrorCodes.State, () => IdentityMessages.BrazilState, BrazilianState.IsValid);

        private static ValueRule<T, int> StateIbgeCodeRule<T>()
            => new ValueRule<T, int>(BrazilErrorCodes.StateIbgeCode, () => IdentityMessages.BrazilStateIbgeCode, value => BrazilianState.FromIbgeCode(value).IsSuccess);

        private static TextRule<T> PhoneRule<T>()
            => new TextRule<T>(BrazilErrorCodes.Phone, () => IdentityMessages.BrazilPhone, BrazilianPhone.IsValid);

        private static TextRule<T> MobilePhoneRule<T>()
            => new TextRule<T>(BrazilErrorCodes.MobilePhone, () => IdentityMessages.BrazilMobilePhone, value => BrazilianPhone.Create(value).Map(phone => phone.IsMobile).GetValueOrDefault(false));

        private static TextRule<T> AreaCodeRule<T>()
            => new TextRule<T>(BrazilErrorCodes.AreaCode, () => IdentityMessages.BrazilAreaCode, BrazilianPhone.IsAreaCode);

        private static TextRule<T> CurrencyRule<T>()
            => new TextRule<T>(BrazilErrorCodes.Currency, () => IdentityMessages.BrazilCurrency, BrazilianCurrency.IsValid);

        private static ValueRule<T, DateTime> BusinessDayRule<T>()
            => new ValueRule<T, DateTime>(BrazilErrorCodes.BusinessDay, () => IdentityMessages.BrazilBusinessDay, date => BusinessCalendar.National.IsBusinessDay(date));

        private static ValueRule<T, DateTime> BusinessDayRule<T>(BusinessCalendar calendar)
            => new ValueRule<T, DateTime>(BrazilErrorCodes.BusinessDay, () => IdentityMessages.BrazilBusinessDay, Guard.NotNull(calendar, nameof(calendar)).IsBusinessDay);

        private static ValueRule<T, DateTimeOffset> BrazilianOffsetRule<T>()
            => new ValueRule<T, DateTimeOffset>(BrazilErrorCodes.TimeZone, () => IdentityMessages.BrazilTimeZone, instant => BrazilianTimeZones.FromOffset(instant.Offset).IsSuccess);
    }
}
