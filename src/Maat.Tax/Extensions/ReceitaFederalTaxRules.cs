using MaatLib.Tax;
using MaatLib.Tax.Internal;
using MaatLib.Tax.ReceitaFederal;
using MaatLib.Time;
using System;

namespace MaatLib
{
    /// <summary>Regras fiscais da Receita Federal: NCM e Ex-TIPI, CST e enquadramento do IPI, CST do PIS/COFINS e natureza da receita, DARF e regime de apuração.</summary>
    /// <remarks>Módulo Maat.Tax. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado.</remarks>
    public static class ReceitaFederalTaxRules
    {
        /// <summary>Exige NCM de 8 dígitos existente na TIPI, com ou sem máscara.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NcmErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NcmErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>NCM/SH 2022 e TIPI (Decreto 11.158/2022). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(product).Field(x =&gt; x.Ncm).Required().Ncm().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Ncm<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.Ncm<T>(), message, code);

        /// <summary>Exige NCM de 8 dígitos existente na TIPI, com ou sem máscara.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NcmErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NcmErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>NCM/SH 2022 e TIPI (Decreto 11.158/2022). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(product).Field(x =&gt; x.Ncm).Required().Ncm().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Ncm<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.Ncm<T>(), message, code);

        /// <summary>Exige Ex-TIPI existente para a NCM do produto (campo <c>EXTIPI</c> da NF-e).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="ncm">Função que devolve a NCM do produto; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NcmErrorCodes.ExTipi"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NcmErrorCodes.ExTipi"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="ncm"/> é nulo.</exception>
        /// <remarks>Exceções da TIPI (Decreto 11.158/2022 e alterações). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(product).Field(x =&gt; x.ExTipi).ExTipi(x =&gt; x.Ncm).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ExTipi<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> ncm, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.ExTipi<T>(ncm), message, code);

        /// <summary>Exige Ex-TIPI existente para a NCM do produto (campo <c>EXTIPI</c> da NF-e).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="ncm">Função que devolve a NCM do produto; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NcmErrorCodes.ExTipi"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NcmErrorCodes.ExTipi"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="ncm"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Exceções da TIPI (Decreto 11.158/2022 e alterações). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(product).Field(x =&gt; x.ExTipi).ExTipi(x =&gt; x.Ncm).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ExTipi<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> ncm, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.ExTipi<T>(ncm), message, code);

        /// <summary>Exige CST do IPI existente (00 a 05 e 49 nas entradas; 50 a 55 e 99 nas saídas).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.Ipi"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.Ipi"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>IN RFB 1.009/2010. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IpiCst).IpiCst().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IpiCst<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.IpiCst<T>(), message, code);

        /// <summary>Exige CST do IPI existente (00 a 05 e 49 nas entradas; 50 a 55 e 99 nas saídas).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.Ipi"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.Ipi"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>IN RFB 1.009/2010. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IpiCst).IpiCst().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IpiCst<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.IpiCst<T>(), message, code);

        /// <summary>Exige código de enquadramento legal do IPI (<c>cEnq</c>) existente.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.IpiLegalFramework"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.IpiLegalFramework"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>IN RFB 1.443/2014 e NT 2015.002. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IpiFramework).IpiLegalFramework().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IpiLegalFramework<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.IpiLegalFramework<T>(), message, code);

        /// <summary>Exige código de enquadramento legal do IPI (<c>cEnq</c>) existente.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.IpiLegalFramework"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.IpiLegalFramework"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>IN RFB 1.443/2014 e NT 2015.002. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IpiFramework).IpiLegalFramework().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IpiLegalFramework<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.IpiLegalFramework<T>(), message, code);

        /// <summary>Exige enquadramento legal compatível com o CST do IPI (imunidade com 04/54, suspensão com 05/55, isenção com 02/52...).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="cst">Função que devolve o CST do IPI; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.IpiFrameworkMismatch"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.IpiFrameworkMismatch"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="cst"/> é nulo.</exception>
        /// <remarks>NT 2015.002 da NF-e. Enquadramento inexistente não é conferido aqui (combine com <c>IpiLegalFramework</c>). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IpiFramework).MatchesIpiCst(x =&gt; x.IpiCst).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MatchesIpiCst<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> cst, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.IpiFrameworkMatchesCst<T>(cst), message, code);

        /// <summary>Exige enquadramento legal compatível com o CST do IPI (imunidade com 04/54, suspensão com 05/55, isenção com 02/52...).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="cst">Função que devolve o CST do IPI; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.IpiFrameworkMismatch"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.IpiFrameworkMismatch"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="cst"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>NT 2015.002 da NF-e. Enquadramento inexistente não é conferido aqui (combine com <c>IpiLegalFramework</c>). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IpiFramework).MatchesIpiCst(x =&gt; x.IpiCst).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MatchesIpiCst<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> cst, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.IpiFrameworkMatchesCst<T>(cst), message, code);

        /// <summary>Exige CST do PIS/COFINS existente (01 a 99).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.PisCofins"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.PisCofins"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>IN RFB 1.009/2010 e Tabela 4.3.3 da EFD-Contribuições. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.PisCst).PisCofinsCst().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> PisCofinsCst<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.PisCofinsCst<T>(), message, code);

        /// <summary>Exige CST do PIS/COFINS existente (01 a 99).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.PisCofins"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.PisCofins"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>IN RFB 1.009/2010 e Tabela 4.3.3 da EFD-Contribuições. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.PisCst).PisCofinsCst().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> PisCofinsCst<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.PisCofinsCst<T>(), message, code);

        /// <summary>Exige natureza da receita existente nas tabelas da EFD-Contribuições exigidas pelo CST (4.3.10 a 4.3.17).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="cst">Função que devolve o CST do PIS/COFINS; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.NatureOfRevenue"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.NatureOfRevenue"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="cst"/> é nulo.</exception>
        /// <remarks>Guia Prático da EFD-Contribuições. CST que não exige natureza (como 01) aceita qualquer código; CST inexistente não é conferido aqui. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.NatureOfRevenue).NatureOfRevenue(x =&gt; x.PisCst).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NatureOfRevenue<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> cst, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.NatureOfRevenue<T>(cst), message, code);

        /// <summary>Exige natureza da receita existente nas tabelas da EFD-Contribuições exigidas pelo CST (4.3.10 a 4.3.17).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="cst">Função que devolve o CST do PIS/COFINS; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CstErrorCodes.NatureOfRevenue"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CstErrorCodes.NatureOfRevenue"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="cst"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Guia Prático da EFD-Contribuições. CST que não exige natureza (como 01) aceita qualquer código; CST inexistente não é conferido aqui. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.NatureOfRevenue).NatureOfRevenue(x =&gt; x.PisCst).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NatureOfRevenue<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> cst, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.NatureOfRevenue<T>(cst), message, code);

        /// <summary>Exige código de receita do DARF conhecido.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ReceitaFederalErrorCodes.DarfCode"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ReceitaFederalErrorCodes.DarfCode"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Tabela do Sicalc (códigos mais usados embutidos). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.RevenueCode).DarfRevenueCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> DarfRevenueCode<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.DarfRevenueCode<T>(), message, code);

        /// <summary>Exige código de receita do DARF conhecido.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ReceitaFederalErrorCodes.DarfCode"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ReceitaFederalErrorCodes.DarfCode"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Tabela do Sicalc (códigos mais usados embutidos). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.RevenueCode).DarfRevenueCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> DarfRevenueCode<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.DarfRevenueCode<T>(), message, code);

        /// <summary>Exige total de DARF de pelo menos R$ 10,00; abaixo disso, o valor deve ser acumulado ao período seguinte.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ReceitaFederalErrorCodes.DarfMinimum"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ReceitaFederalErrorCodes.DarfMinimum"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Lei 9.430/1996, art. 68, e Lei 10.833/2003, art. 35. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.Total).DarfPayable().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> DarfPayable<T>(this IRuleBuilder<T, decimal> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.DarfPayable<T>(), message, code);

        /// <summary>Exige total de DARF de pelo menos R$ 10,00; abaixo disso, o valor deve ser acumulado ao período seguinte.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ReceitaFederalErrorCodes.DarfMinimum"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ReceitaFederalErrorCodes.DarfMinimum"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 9.430/1996, art. 68, e Lei 10.833/2003, art. 35. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.Total).DarfPayable().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> DarfPayable<T>(this IRuleBuilder<T, decimal> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.DarfPayable<T>(), message, code);

        /// <summary>Exige total de DARF de pelo menos R$ 10,00; abaixo disso, o valor deve ser acumulado ao período seguinte.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ReceitaFederalErrorCodes.DarfMinimum"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ReceitaFederalErrorCodes.DarfMinimum"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Lei 9.430/1996, art. 68, e Lei 10.833/2003, art. 35. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.Total).DarfPayable().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> DarfPayable<T>(this IRuleBuilder<T, decimal?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.DarfPayable<T>(), message, code);

        /// <summary>Exige total de DARF de pelo menos R$ 10,00; abaixo disso, o valor deve ser acumulado ao período seguinte.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ReceitaFederalErrorCodes.DarfMinimum"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ReceitaFederalErrorCodes.DarfMinimum"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 9.430/1996, art. 68, e Lei 10.833/2003, art. 35. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.Total).DarfPayable().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> DarfPayable<T>(this IRuleBuilder<T, decimal?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.DarfPayable<T>(), message, code);

        /// <summary>Exige regime de apuração que admite a receita bruta anual: lucro presumido até R$ 78 milhões e Simples Nacional até o limite vigente.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="revenue">Função que devolve a receita bruta do ano anterior; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ReceitaFederalErrorCodes.Regime"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ReceitaFederalErrorCodes.Regime"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="revenue"/> é nulo.</exception>
        /// <remarks>Lei 9.718/1998, art. 13 (Lei 12.814/2013), e LC 123/2006, art. 3º. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Regime).AdmitsRevenue(x =&gt; x.PriorYearRevenue).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TaxRegime> AdmitsRevenue<T>(this IRuleBuilder<T, TaxRegime> builder, Func<T, decimal?> revenue, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.AdmitsRevenue<T>(revenue, SystemClock.Instance), message, code);

        /// <summary>Exige regime de apuração que admite a receita bruta anual: lucro presumido até R$ 78 milhões e Simples Nacional até o limite vigente.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="revenue">Função que devolve a receita bruta do ano anterior; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ReceitaFederalErrorCodes.Regime"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ReceitaFederalErrorCodes.Regime"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="revenue"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 9.718/1998, art. 13 (Lei 12.814/2013), e LC 123/2006, art. 3º. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Regime).AdmitsRevenue(x =&gt; x.PriorYearRevenue).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TaxRegime> AdmitsRevenue<T>(this IRuleBuilder<T, TaxRegime> builder, Func<T, decimal?> revenue, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.AdmitsRevenue<T>(revenue, SystemClock.Instance), message, code);

        /// <summary>Exige regime de apuração que admite a receita bruta anual: lucro presumido até R$ 78 milhões e Simples Nacional até o limite vigente.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="revenue">Função que devolve a receita bruta do ano anterior; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ReceitaFederalErrorCodes.Regime"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ReceitaFederalErrorCodes.Regime"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="revenue"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Lei 9.718/1998, art. 13 (Lei 12.814/2013), e LC 123/2006, art. 3º. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Regime).AdmitsRevenue(x =&gt; x.PriorYearRevenue).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TaxRegime> AdmitsRevenue<T>(this IRuleBuilder<T, TaxRegime> builder, Func<T, decimal?> revenue, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.AdmitsRevenue<T>(revenue, clock), message, code);

        /// <summary>Exige regime de apuração que admite a receita bruta anual: lucro presumido até R$ 78 milhões e Simples Nacional até o limite vigente.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="revenue">Função que devolve a receita bruta do ano anterior; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ReceitaFederalErrorCodes.Regime"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ReceitaFederalErrorCodes.Regime"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="revenue"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 9.718/1998, art. 13 (Lei 12.814/2013), e LC 123/2006, art. 3º. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Regime).AdmitsRevenue(x =&gt; x.PriorYearRevenue).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TaxRegime> AdmitsRevenue<T>(this IRuleBuilder<T, TaxRegime> builder, Func<T, decimal?> revenue, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.AdmitsRevenue<T>(revenue, clock), message, code);

        /// <summary>Exige regime de apuração que admite a receita bruta anual: lucro presumido até R$ 78 milhões e Simples Nacional até o limite vigente.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="revenue">Função que devolve a receita bruta do ano anterior; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ReceitaFederalErrorCodes.Regime"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ReceitaFederalErrorCodes.Regime"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="revenue"/> é nulo.</exception>
        /// <remarks>Lei 9.718/1998, art. 13 (Lei 12.814/2013), e LC 123/2006, art. 3º. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Regime).AdmitsRevenue(x =&gt; x.PriorYearRevenue).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TaxRegime?> AdmitsRevenue<T>(this IRuleBuilder<T, TaxRegime?> builder, Func<T, decimal?> revenue, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.AdmitsRevenue<T>(revenue, SystemClock.Instance), message, code);

        /// <summary>Exige regime de apuração que admite a receita bruta anual: lucro presumido até R$ 78 milhões e Simples Nacional até o limite vigente.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="revenue">Função que devolve a receita bruta do ano anterior; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ReceitaFederalErrorCodes.Regime"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ReceitaFederalErrorCodes.Regime"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="revenue"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 9.718/1998, art. 13 (Lei 12.814/2013), e LC 123/2006, art. 3º. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo. A data de referência é a de hoje (<see cref="SystemClock"/>).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Regime).AdmitsRevenue(x =&gt; x.PriorYearRevenue).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TaxRegime?> AdmitsRevenue<T>(this IRuleBuilder<T, TaxRegime?> builder, Func<T, decimal?> revenue, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.AdmitsRevenue<T>(revenue, SystemClock.Instance), message, code);

        /// <summary>Exige regime de apuração que admite a receita bruta anual: lucro presumido até R$ 78 milhões e Simples Nacional até o limite vigente.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="revenue">Função que devolve a receita bruta do ano anterior; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ReceitaFederalErrorCodes.Regime"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ReceitaFederalErrorCodes.Regime"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="revenue"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Lei 9.718/1998, art. 13 (Lei 12.814/2013), e LC 123/2006, art. 3º. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Regime).AdmitsRevenue(x =&gt; x.PriorYearRevenue).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TaxRegime?> AdmitsRevenue<T>(this IRuleBuilder<T, TaxRegime?> builder, Func<T, decimal?> revenue, IClock clock, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.AdmitsRevenue<T>(revenue, clock), message, code);

        /// <summary>Exige regime de apuração que admite a receita bruta anual: lucro presumido até R$ 78 milhões e Simples Nacional até o limite vigente.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="revenue">Função que devolve a receita bruta do ano anterior; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="clock">Relógio que dá a data de referência das tabelas com vigência.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ReceitaFederalErrorCodes.Regime"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ReceitaFederalErrorCodes.Regime"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="revenue"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 9.718/1998, art. 13 (Lei 12.814/2013), e LC 123/2006, art. 3º. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Regime).AdmitsRevenue(x =&gt; x.PriorYearRevenue).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TaxRegime?> AdmitsRevenue<T>(this IRuleBuilder<T, TaxRegime?> builder, Func<T, decimal?> revenue, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.AdmitsRevenue<T>(revenue, clock), message, code);
    }
}
