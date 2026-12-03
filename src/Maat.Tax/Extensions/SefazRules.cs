using MaatLib.Tax;
using MaatLib.Tax.Internal;
using MaatLib.Tax.Sefaz;
using System;

namespace MaatLib
{
    /// <summary>Regras da SEFAZ: Inscrição Estadual das 27 UFs, indicador da IE, CST do ICMS, CSOSN, origem, CRT, alíquota interestadual, cBenef e consulta cadastral.</summary>
    /// <remarks>Módulo Maat.Tax. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado.</remarks>
    public static class SefazRules
    {
        /// <summary>Exige Inscrição Estadual válida para a UF devolvida por <paramref name="state"/> (tamanho, prefixo e dígitos verificadores da UF).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="state">Função que devolve a sigla da UF; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StateRegistrationErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StateRegistrationErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="state"/> é nulo.</exception>
        /// <remarks>Convênio ICMS 57/1995 (SINTEGRA) e normas de cada UF; uma estratégia por UF em <see cref="StateRegistrationValidators"/>. A mensagem recebe a UF em <c>{compare}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.StateRegistration).StateRegistration(x =&gt; x.State).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> StateRegistration<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> state, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.StateRegistration<T>(state, StateRegistrationValidators.Default), message, code);

        /// <summary>Exige Inscrição Estadual válida para a UF devolvida por <paramref name="state"/> (tamanho, prefixo e dígitos verificadores da UF).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="state">Função que devolve a sigla da UF; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StateRegistrationErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StateRegistrationErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="state"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Convênio ICMS 57/1995 (SINTEGRA) e normas de cada UF; uma estratégia por UF em <see cref="StateRegistrationValidators"/>. A mensagem recebe a UF em <c>{compare}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.StateRegistration).StateRegistration(x =&gt; x.State).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> StateRegistration<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> state, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.StateRegistration<T>(state, StateRegistrationValidators.Default), message, code);

        /// <summary>Exige Inscrição Estadual válida para a UF devolvida por <paramref name="state"/>, com o registro de estratégias informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="state">Função que devolve a sigla da UF; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="validators">Registro de estratégias por UF (para trocar ou acrescentar regras).</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StateRegistrationErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StateRegistrationErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="state"/> ou <paramref name="validators"/> é nulo.</exception>
        /// <remarks>Convênio ICMS 57/1995 (SINTEGRA). Use para substituir a regra de uma UF sem editar as existentes (aberto para extensão). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.StateRegistration).StateRegistration(x =&gt; x.State, StateRegistrationValidators.Default.With(new MyRule())).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> StateRegistration<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> state, StateRegistrationValidators validators, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.StateRegistration<T>(state, validators), message, code);

        /// <summary>Exige Inscrição Estadual válida para a UF devolvida por <paramref name="state"/>, com o registro de estratégias informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="state">Função que devolve a sigla da UF; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="validators">Registro de estratégias por UF (para trocar ou acrescentar regras).</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StateRegistrationErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StateRegistrationErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="state"/>, <paramref name="validators"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Convênio ICMS 57/1995 (SINTEGRA). Use para substituir a regra de uma UF sem editar as existentes (aberto para extensão). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.StateRegistration).StateRegistration(x =&gt; x.State, StateRegistrationValidators.Default.With(new MyRule())).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> StateRegistration<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> state, StateRegistrationValidators validators, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.StateRegistration<T>(state, validators), message, code);

        /// <summary>Exige Inscrição Estadual válida para a UF ou o literal <c>ISENTO</c> (cadastros e SINTEGRA).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="state">Função que devolve a sigla da UF; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StateRegistrationErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StateRegistrationErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="state"/> é nulo.</exception>
        /// <remarks>Convênio ICMS 57/1995. Na NF-e 4.00 o literal ISENTO não é aceito: use <see cref="TaxpayerIndicator"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.StateRegistration).StateRegistrationOrExempt(x =&gt; x.State).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> StateRegistrationOrExempt<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> state, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.StateRegistrationOrExempt<T>(state), message, code);

        /// <summary>Exige Inscrição Estadual válida para a UF ou o literal <c>ISENTO</c> (cadastros e SINTEGRA).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="state">Função que devolve a sigla da UF; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StateRegistrationErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StateRegistrationErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="state"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Convênio ICMS 57/1995. Na NF-e 4.00 o literal ISENTO não é aceito: use <see cref="TaxpayerIndicator"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.StateRegistration).StateRegistrationOrExempt(x =&gt; x.State).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> StateRegistrationOrExempt<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> state, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.StateRegistrationOrExempt<T>(state), message, code);

        /// <summary>Exige indicador da IE do destinatário coerente com a inscrição: contribuinte (1) com IE informada; contribuinte isento (2) sem IE; não contribuinte (9) com ou sem IE.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="registration">Função que devolve a Inscrição Estadual informada.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StateRegistrationErrorCodes.Indicator"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StateRegistrationErrorCodes.Indicator"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="registration"/> é nulo.</exception>
        /// <remarks>MOC da NF-e 4.00, campo <c>indIEDest</c>. O literal ISENTO conta como inscrição não informada. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(recipient).Field(x =&gt; x.Indicator).MatchesStateRegistration(x =&gt; x.StateRegistration).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TaxpayerIndicator> MatchesStateRegistration<T>(this IRuleBuilder<T, TaxpayerIndicator> builder, Func<T, string?> registration, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.TaxpayerIndicator<T>(registration), message, code);

        /// <summary>Exige indicador da IE do destinatário coerente com a inscrição: contribuinte (1) com IE informada; contribuinte isento (2) sem IE; não contribuinte (9) com ou sem IE.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="registration">Função que devolve a Inscrição Estadual informada.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StateRegistrationErrorCodes.Indicator"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StateRegistrationErrorCodes.Indicator"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="registration"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>MOC da NF-e 4.00, campo <c>indIEDest</c>. O literal ISENTO conta como inscrição não informada. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(recipient).Field(x =&gt; x.Indicator).MatchesStateRegistration(x =&gt; x.StateRegistration).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TaxpayerIndicator> MatchesStateRegistration<T>(this IRuleBuilder<T, TaxpayerIndicator> builder, Func<T, string?> registration, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.TaxpayerIndicator<T>(registration), message, code);

        /// <summary>Exige indicador da IE do destinatário coerente com a inscrição: contribuinte (1) com IE informada; contribuinte isento (2) sem IE; não contribuinte (9) com ou sem IE.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="registration">Função que devolve a Inscrição Estadual informada.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StateRegistrationErrorCodes.Indicator"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StateRegistrationErrorCodes.Indicator"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="registration"/> é nulo.</exception>
        /// <remarks>MOC da NF-e 4.00, campo <c>indIEDest</c>. O literal ISENTO conta como inscrição não informada. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(recipient).Field(x =&gt; x.Indicator).MatchesStateRegistration(x =&gt; x.StateRegistration).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TaxpayerIndicator?> MatchesStateRegistration<T>(this IRuleBuilder<T, TaxpayerIndicator?> builder, Func<T, string?> registration, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.TaxpayerIndicator<T>(registration), message, code);

        /// <summary>Exige indicador da IE do destinatário coerente com a inscrição: contribuinte (1) com IE informada; contribuinte isento (2) sem IE; não contribuinte (9) com ou sem IE.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="registration">Função que devolve a Inscrição Estadual informada.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StateRegistrationErrorCodes.Indicator"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StateRegistrationErrorCodes.Indicator"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="registration"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>MOC da NF-e 4.00, campo <c>indIEDest</c>. O literal ISENTO conta como inscrição não informada. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(recipient).Field(x =&gt; x.Indicator).MatchesStateRegistration(x =&gt; x.StateRegistration).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TaxpayerIndicator?> MatchesStateRegistration<T>(this IRuleBuilder<T, TaxpayerIndicator?> builder, Func<T, string?> registration, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.TaxpayerIndicator<T>(registration), message, code);

        /// <summary>Exige código de tributação do ICMS existente na Tabela B (2 dígitos, como 00, 10, 60 ou 90).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.Icms"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.Icms"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Convênio s/nº de 1970, Tabela B, e NT 2023.001 (CST 02, 15, 53 e 61). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IcmsCst).IcmsCst().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IcmsCst<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.IcmsCst<T>(), message, code);

        /// <summary>Exige código de tributação do ICMS existente na Tabela B (2 dígitos, como 00, 10, 60 ou 90).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.Icms"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.Icms"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Convênio s/nº de 1970, Tabela B, e NT 2023.001 (CST 02, 15, 53 e 61). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IcmsCst).IcmsCst().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IcmsCst<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.IcmsCst<T>(), message, code);

        /// <summary>Exige CSOSN existente (101, 102, 103, 201, 202, 203, 300, 400, 500 ou 900).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CsosnErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CsosnErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Ajuste SINIEF 07/2005, Tabela B-SN. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Csosn).Csosn().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Csosn<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.Csosn<T>(), message, code);

        /// <summary>Exige CSOSN existente (101, 102, 103, 201, 202, 203, 300, 400, 500 ou 900).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CsosnErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CsosnErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Ajuste SINIEF 07/2005, Tabela B-SN. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Csosn).Csosn().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Csosn<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.Csosn<T>(), message, code);

        /// <summary>Exige origem da mercadoria de 0 a 8 (Tabela A da CST do ICMS).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.Origin"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.Origin"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Convênio s/nº de 1970, Tabela A, na redação do Ajuste SINIEF 15/2013. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Origin).IcmsOrigin().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> IcmsOrigin<T>(this IRuleBuilder<T, int> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.IcmsOrigin<T>(), message, code);

        /// <summary>Exige origem da mercadoria de 0 a 8 (Tabela A da CST do ICMS).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.Origin"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.Origin"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Convênio s/nº de 1970, Tabela A, na redação do Ajuste SINIEF 15/2013. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Origin).IcmsOrigin().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> IcmsOrigin<T>(this IRuleBuilder<T, int> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.IcmsOrigin<T>(), message, code);

        /// <summary>Exige origem da mercadoria de 0 a 8 (Tabela A da CST do ICMS).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.Origin"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.Origin"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Convênio s/nº de 1970, Tabela A, na redação do Ajuste SINIEF 15/2013. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Origin).IcmsOrigin().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int?> IcmsOrigin<T>(this IRuleBuilder<T, int?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.IcmsOrigin<T>(), message, code);

        /// <summary>Exige origem da mercadoria de 0 a 8 (Tabela A da CST do ICMS).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.Origin"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.Origin"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Convênio s/nº de 1970, Tabela A, na redação do Ajuste SINIEF 15/2013. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Origin).IcmsOrigin().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int?> IcmsOrigin<T>(this IRuleBuilder<T, int?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.IcmsOrigin<T>(), message, code);

        /// <summary>Exige CSOSN quando o CRT é 1 (Simples Nacional) ou 4 (MEI), e código de tributação do ICMS quando o CRT é 2 ou 3.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="crt">Função que devolve o CRT do emitente; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.Regime"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.Regime"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="crt"/> é nulo.</exception>
        /// <remarks>MOC da NF-e 4.00 (grupos ICMSSN e ICMS) e NT 2021.004 (CRT 4). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IcmsSituation).MatchesTaxRegime(x =&gt; x.Crt).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MatchesTaxRegime<T>(this IRuleBuilder<T, string?> builder, Func<T, TaxRegimeCode?> crt, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.MatchesTaxRegime<T>(crt), message, code);

        /// <summary>Exige CSOSN quando o CRT é 1 (Simples Nacional) ou 4 (MEI), e código de tributação do ICMS quando o CRT é 2 ou 3.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="crt">Função que devolve o CRT do emitente; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.Regime"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.Regime"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="crt"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>MOC da NF-e 4.00 (grupos ICMSSN e ICMS) e NT 2021.004 (CRT 4). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IcmsSituation).MatchesTaxRegime(x =&gt; x.Crt).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MatchesTaxRegime<T>(this IRuleBuilder<T, string?> builder, Func<T, TaxRegimeCode?> crt, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.MatchesTaxRegime<T>(crt), message, code);

        /// <summary>Exige a alíquota interestadual devida na operação: 4% para importados (origens 1, 2, 3 e 8), 7% do Sul e Sudeste (exceto ES) para as demais regiões e o ES, 12% nos demais casos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="origin">Função que devolve a UF de origem.</param>
        /// <param name="destination">Função que devolve a UF de destino.</param>
        /// <param name="productOrigin">Função que devolve a origem da mercadoria; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IcmsErrorCodes.InterstateRate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IcmsErrorCodes.InterstateRate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="origin"/>, <paramref name="destination"/> ou <paramref name="productOrigin"/> é nulo.</exception>
        /// <remarks>Resoluções do Senado 22/1989 e 13/2012. Operação interna ou com UF inválida não é conferida por esta regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IcmsRate).InterstateIcmsRate(x =&gt; x.IssuerState, x =&gt; x.RecipientState, x =&gt; x.Origin).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> InterstateIcmsRate<T>(this IRuleBuilder<T, decimal> builder, Func<T, string?> origin, Func<T, string?> destination, Func<T, IcmsOrigin?> productOrigin, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.InterstateRate<T>(origin, destination, productOrigin), message, code);

        /// <summary>Exige a alíquota interestadual devida na operação: 4% para importados (origens 1, 2, 3 e 8), 7% do Sul e Sudeste (exceto ES) para as demais regiões e o ES, 12% nos demais casos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="origin">Função que devolve a UF de origem.</param>
        /// <param name="destination">Função que devolve a UF de destino.</param>
        /// <param name="productOrigin">Função que devolve a origem da mercadoria; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IcmsErrorCodes.InterstateRate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IcmsErrorCodes.InterstateRate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="origin"/>, <paramref name="destination"/>, <paramref name="productOrigin"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Resoluções do Senado 22/1989 e 13/2012. Operação interna ou com UF inválida não é conferida por esta regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IcmsRate).InterstateIcmsRate(x =&gt; x.IssuerState, x =&gt; x.RecipientState, x =&gt; x.Origin).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> InterstateIcmsRate<T>(this IRuleBuilder<T, decimal> builder, Func<T, string?> origin, Func<T, string?> destination, Func<T, IcmsOrigin?> productOrigin, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.InterstateRate<T>(origin, destination, productOrigin), message, code);

        /// <summary>Exige a alíquota interestadual devida na operação: 4% para importados (origens 1, 2, 3 e 8), 7% do Sul e Sudeste (exceto ES) para as demais regiões e o ES, 12% nos demais casos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="origin">Função que devolve a UF de origem.</param>
        /// <param name="destination">Função que devolve a UF de destino.</param>
        /// <param name="productOrigin">Função que devolve a origem da mercadoria; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IcmsErrorCodes.InterstateRate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IcmsErrorCodes.InterstateRate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="origin"/>, <paramref name="destination"/> ou <paramref name="productOrigin"/> é nulo.</exception>
        /// <remarks>Resoluções do Senado 22/1989 e 13/2012. Operação interna ou com UF inválida não é conferida por esta regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IcmsRate).InterstateIcmsRate(x =&gt; x.IssuerState, x =&gt; x.RecipientState, x =&gt; x.Origin).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> InterstateIcmsRate<T>(this IRuleBuilder<T, decimal?> builder, Func<T, string?> origin, Func<T, string?> destination, Func<T, IcmsOrigin?> productOrigin, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.InterstateRate<T>(origin, destination, productOrigin), message, code);

        /// <summary>Exige a alíquota interestadual devida na operação: 4% para importados (origens 1, 2, 3 e 8), 7% do Sul e Sudeste (exceto ES) para as demais regiões e o ES, 12% nos demais casos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="origin">Função que devolve a UF de origem.</param>
        /// <param name="destination">Função que devolve a UF de destino.</param>
        /// <param name="productOrigin">Função que devolve a origem da mercadoria; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IcmsErrorCodes.InterstateRate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IcmsErrorCodes.InterstateRate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="origin"/>, <paramref name="destination"/>, <paramref name="productOrigin"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Resoluções do Senado 22/1989 e 13/2012. Operação interna ou com UF inválida não é conferida por esta regra. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IcmsRate).InterstateIcmsRate(x =&gt; x.IssuerState, x =&gt; x.RecipientState, x =&gt; x.Origin).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> InterstateIcmsRate<T>(this IRuleBuilder<T, decimal?> builder, Func<T, string?> origin, Func<T, string?> destination, Func<T, IcmsOrigin?> productOrigin, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.InterstateRate<T>(origin, destination, productOrigin), message, code);

        /// <summary>Exige código de benefício fiscal (cBenef) bem formado e da UF informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="state">Função que devolve a sigla da UF; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IcmsErrorCodes.BenefitCode"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IcmsErrorCodes.BenefitCode"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="state"/> é nulo.</exception>
        /// <remarks>NT 2019.001 da NF-e e Ajuste SINIEF 01/2019. A existência na tabela da UF é responsabilidade do ERP. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.BenefitCode).TaxBenefitCode(x =&gt; x.IssuerState).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> TaxBenefitCode<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> state, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.TaxBenefitCode<T>(state), message, code);

        /// <summary>Exige código de benefício fiscal (cBenef) bem formado e da UF informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="state">Função que devolve a sigla da UF; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IcmsErrorCodes.BenefitCode"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IcmsErrorCodes.BenefitCode"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="state"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>NT 2019.001 da NF-e e Ajuste SINIEF 01/2019. A existência na tabela da UF é responsabilidade do ERP. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.BenefitCode).TaxBenefitCode(x =&gt; x.IssuerState).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> TaxBenefitCode<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> state, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.TaxBenefitCode<T>(state), message, code);

        /// <summary>Exige, de forma assíncrona, Inscrição Estadual habilitada no cadastro de contribuintes da UF.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="query">Porta de consulta ao cadastro da SEFAZ.</param>
        /// <param name="state">Função que devolve a sigla da UF; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StateRegistrationErrorCodes.NotEnabled"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StateRegistrationErrorCodes.NotEnabled"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="query"/> ou <paramref name="state"/> é nulo.</exception>
        /// <remarks>Web service <c>CadConsultaCadastro4</c>. Inscrição inválida não é consultada (combine com <c>StateRegistration</c>); falha da consulta conta como não habilitada. Use <c>ValidateAsync</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(customer).Field(x =&gt; x.StateRegistration).EnabledTaxpayer(sefaz, x =&gt; x.State).ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> EnabledTaxpayer<T>(this IRuleBuilder<T, string?> builder, ITaxpayerRegistryQuery query, Func<T, string?> state, string? message = null, string? code = null)
            => Apply.AsyncRule(builder, TaxRules.EnabledTaxpayer<T>(query, state), message, code);

        /// <summary>Exige, de forma assíncrona, Inscrição Estadual habilitada no cadastro de contribuintes da UF.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="query">Porta de consulta ao cadastro da SEFAZ.</param>
        /// <param name="state">Função que devolve a sigla da UF; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StateRegistrationErrorCodes.NotEnabled"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StateRegistrationErrorCodes.NotEnabled"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="query"/>, <paramref name="state"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Web service <c>CadConsultaCadastro4</c>. Inscrição inválida não é consultada (combine com <c>StateRegistration</c>); falha da consulta conta como não habilitada. Use <c>ValidateAsync</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(customer).Field(x =&gt; x.StateRegistration).EnabledTaxpayer(sefaz, x =&gt; x.State).ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> EnabledTaxpayer<T>(this IRuleBuilder<T, string?> builder, ITaxpayerRegistryQuery query, Func<T, string?> state, Func<T, string> message, string? code = null)
            => Apply.AsyncRule(builder, TaxRules.EnabledTaxpayer<T>(query, state), message, code);
    }
}
