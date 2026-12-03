using MaatLib.Tax;
using MaatLib.Tax.Internal;
using MaatLib.Tax.TaxReform;
using System;

namespace MaatLib
{
    /// <summary>Regras da reforma tributária do consumo: CST e cClassTrib do IBS e da CBS, alíquotas do ano-teste, reduções, valores, grupos do leiaute e Imposto Seletivo.</summary>
    /// <remarks>Módulo Maat.Tax. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado.</remarks>
    public static class TaxReformRules
    {
        /// <summary>Exige CST do IBS e da CBS existente (3 dígitos).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Cst"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Cst"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Informe Técnico 2025.002. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IbsCbsCst).IbsCbsCst().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IbsCbsCst<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.IbsCbsCst<T>(), message, code);

        /// <summary>Exige CST do IBS e da CBS existente (3 dígitos).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Cst"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Cst"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Informe Técnico 2025.002. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.IbsCbsCst).IbsCbsCst().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IbsCbsCst<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.IbsCbsCst<T>(), message, code);

        /// <summary>Exige código de classificação tributária (<c>cClassTrib</c>) existente (6 dígitos).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.ClassTrib"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.ClassTrib"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Informe Técnico 2025.002. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.ClassTrib).ClassTrib().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ClassTrib<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.ClassTrib<T>(), message, code);

        /// <summary>Exige código de classificação tributária (<c>cClassTrib</c>) existente (6 dígitos).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.ClassTrib"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.ClassTrib"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Informe Técnico 2025.002. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.ClassTrib).ClassTrib().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ClassTrib<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.ClassTrib<T>(), message, code);

        /// <summary>Exige <c>cClassTrib</c> que começa pelo CST de 3 dígitos informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="cst">Função que devolve o CST do IBS e da CBS; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.ClassTribMismatch"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.ClassTribMismatch"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="cst"/> é nulo.</exception>
        /// <remarks>Informe Técnico 2025.002: os 3 primeiros dígitos do cClassTrib são o CST. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.ClassTrib).MatchesCst(x =&gt; x.Cst).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MatchesCst<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> cst, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.ClassTribMatchesCst<T>(cst), message, code);

        /// <summary>Exige <c>cClassTrib</c> que começa pelo CST de 3 dígitos informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="cst">Função que devolve o CST do IBS e da CBS; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.ClassTribMismatch"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.ClassTribMismatch"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="cst"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Informe Técnico 2025.002: os 3 primeiros dígitos do cClassTrib são o CST. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.ClassTrib).MatchesCst(x =&gt; x.Cst).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MatchesCst<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> cst, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.ClassTribMatchesCst<T>(cst), message, code);

        /// <summary>Exige <c>cClassTrib</c> aceito no modelo de documento. Código inexistente não é conferido aqui (combine com <c>ClassTrib</c>).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="model">Modelo do documento (55 NF-e, 65 NFC-e, 57 CT-e, 91 NFS-e...).</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Document"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Document"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Informe Técnico 2025.002 (documentos por classificação). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.ClassTrib).ClassTrib().AllowedInDocument(55).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> AllowedInDocument<T>(this IRuleBuilder<T, string?> builder, int model, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.ClassTribDocument<T>(model), message, code);

        /// <summary>Exige <c>cClassTrib</c> aceito no modelo de documento. Código inexistente não é conferido aqui (combine com <c>ClassTrib</c>).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="model">Modelo do documento (55 NF-e, 65 NFC-e, 57 CT-e, 91 NFS-e...).</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Document"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Document"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Informe Técnico 2025.002 (documentos por classificação). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.ClassTrib).ClassTrib().AllowedInDocument(55).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> AllowedInDocument<T>(this IRuleBuilder<T, string?> builder, int model, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.ClassTribDocument<T>(model), message, code);

        /// <summary>Exige a alíquota fixada em lei para a data (em 2026, CBS 0,9% e IBS estadual 0,1%). Datas sem alíquota fixada em lei não são conferidas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="tribute">Tributo cuja alíquota é conferida.</param>
        /// <param name="date">Função que devolve a data do fato gerador; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Rate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Rate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="date"/> é nulo.</exception>
        /// <remarks>LC 214/2025, arts. 343 a 346. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.CbsRate).LegalRate(TaxReformTribute.Cbs, x =&gt; x.IssueDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> LegalRate<T>(this IRuleBuilder<T, decimal> builder, TaxReformTribute tribute, Func<T, DateTime?> date, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.LegalRate<T>(tribute, date), message, code);

        /// <summary>Exige a alíquota fixada em lei para a data (em 2026, CBS 0,9% e IBS estadual 0,1%). Datas sem alíquota fixada em lei não são conferidas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="tribute">Tributo cuja alíquota é conferida.</param>
        /// <param name="date">Função que devolve a data do fato gerador; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Rate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Rate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="date"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 214/2025, arts. 343 a 346. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.CbsRate).LegalRate(TaxReformTribute.Cbs, x =&gt; x.IssueDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> LegalRate<T>(this IRuleBuilder<T, decimal> builder, TaxReformTribute tribute, Func<T, DateTime?> date, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.LegalRate<T>(tribute, date), message, code);

        /// <summary>Exige a alíquota fixada em lei para a data (em 2026, CBS 0,9% e IBS estadual 0,1%). Datas sem alíquota fixada em lei não são conferidas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="tribute">Tributo cuja alíquota é conferida.</param>
        /// <param name="date">Função que devolve a data do fato gerador; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Rate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Rate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="date"/> é nulo.</exception>
        /// <remarks>LC 214/2025, arts. 343 a 346. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.CbsRate).LegalRate(TaxReformTribute.Cbs, x =&gt; x.IssueDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> LegalRate<T>(this IRuleBuilder<T, decimal?> builder, TaxReformTribute tribute, Func<T, DateTime?> date, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.LegalRate<T>(tribute, date), message, code);

        /// <summary>Exige a alíquota fixada em lei para a data (em 2026, CBS 0,9% e IBS estadual 0,1%). Datas sem alíquota fixada em lei não são conferidas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="tribute">Tributo cuja alíquota é conferida.</param>
        /// <param name="date">Função que devolve a data do fato gerador; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Rate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Rate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="date"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 214/2025, arts. 343 a 346. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.CbsRate).LegalRate(TaxReformTribute.Cbs, x =&gt; x.IssueDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> LegalRate<T>(this IRuleBuilder<T, decimal?> builder, TaxReformTribute tribute, Func<T, DateTime?> date, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.LegalRate<T>(tribute, date), message, code);

        /// <summary>Exige o percentual de redução da alíquota previsto para o <c>cClassTrib</c> (30%, 40%, 50%, 60%, 70%, 80% ou 100%).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="classTrib">Função que devolve o cClassTrib; quando ele é nulo ou inexistente, a regra não se aplica.</param>
        /// <param name="tribute">Tributo cuja redução é conferida.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Reduction"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Reduction"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="classTrib"/> é nulo.</exception>
        /// <remarks>LC 214/2025 e Informe Técnico 2025.002. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.CbsReduction).MatchesClassTribReduction(x =&gt; x.ClassTrib, TaxReformTribute.Cbs).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> MatchesClassTribReduction<T>(this IRuleBuilder<T, decimal> builder, Func<T, string?> classTrib, TaxReformTribute tribute, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.ReductionMatchesClassTrib<T>(classTrib, tribute), message, code);

        /// <summary>Exige o percentual de redução da alíquota previsto para o <c>cClassTrib</c> (30%, 40%, 50%, 60%, 70%, 80% ou 100%).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="classTrib">Função que devolve o cClassTrib; quando ele é nulo ou inexistente, a regra não se aplica.</param>
        /// <param name="tribute">Tributo cuja redução é conferida.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Reduction"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Reduction"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="classTrib"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 214/2025 e Informe Técnico 2025.002. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.CbsReduction).MatchesClassTribReduction(x =&gt; x.ClassTrib, TaxReformTribute.Cbs).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> MatchesClassTribReduction<T>(this IRuleBuilder<T, decimal> builder, Func<T, string?> classTrib, TaxReformTribute tribute, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.ReductionMatchesClassTrib<T>(classTrib, tribute), message, code);

        /// <summary>Exige o percentual de redução da alíquota previsto para o <c>cClassTrib</c> (30%, 40%, 50%, 60%, 70%, 80% ou 100%).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="classTrib">Função que devolve o cClassTrib; quando ele é nulo ou inexistente, a regra não se aplica.</param>
        /// <param name="tribute">Tributo cuja redução é conferida.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Reduction"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Reduction"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="classTrib"/> é nulo.</exception>
        /// <remarks>LC 214/2025 e Informe Técnico 2025.002. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.CbsReduction).MatchesClassTribReduction(x =&gt; x.ClassTrib, TaxReformTribute.Cbs).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> MatchesClassTribReduction<T>(this IRuleBuilder<T, decimal?> builder, Func<T, string?> classTrib, TaxReformTribute tribute, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.ReductionMatchesClassTrib<T>(classTrib, tribute), message, code);

        /// <summary>Exige o percentual de redução da alíquota previsto para o <c>cClassTrib</c> (30%, 40%, 50%, 60%, 70%, 80% ou 100%).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="classTrib">Função que devolve o cClassTrib; quando ele é nulo ou inexistente, a regra não se aplica.</param>
        /// <param name="tribute">Tributo cuja redução é conferida.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Reduction"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Reduction"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="classTrib"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 214/2025 e Informe Técnico 2025.002. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.CbsReduction).MatchesClassTribReduction(x =&gt; x.ClassTrib, TaxReformTribute.Cbs).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> MatchesClassTribReduction<T>(this IRuleBuilder<T, decimal?> builder, Func<T, string?> classTrib, TaxReformTribute tribute, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.ReductionMatchesClassTrib<T>(classTrib, tribute), message, code);

        /// <summary>Exige valor do tributo igual a base × alíquota × (1 − redução), arredondado em 2 casas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="taxBase">Função que devolve a base de cálculo.</param>
        /// <param name="rate">Função que devolve a alíquota em percentual.</param>
        /// <param name="reduction">Função que devolve o percentual de redução (nulo vale zero).</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Amount"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Amount"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="taxBase"/>, <paramref name="rate"/> ou <paramref name="reduction"/> é nulo.</exception>
        /// <remarks>LC 214/2025 e leiaute do grupo IBSCBS. Quando a base ou a alíquota é nula, a regra não se aplica. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.CbsAmount).MatchesComputedAmount(x =&gt; x.Base, x =&gt; x.CbsRate, x =&gt; x.CbsReduction).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> MatchesComputedAmount<T>(this IRuleBuilder<T, decimal> builder, Func<T, decimal?> taxBase, Func<T, decimal?> rate, Func<T, decimal?> reduction, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.MatchesComputedAmount<T>(taxBase, rate, reduction), message, code);

        /// <summary>Exige valor do tributo igual a base × alíquota × (1 − redução), arredondado em 2 casas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="taxBase">Função que devolve a base de cálculo.</param>
        /// <param name="rate">Função que devolve a alíquota em percentual.</param>
        /// <param name="reduction">Função que devolve o percentual de redução (nulo vale zero).</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Amount"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Amount"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="taxBase"/>, <paramref name="rate"/>, <paramref name="reduction"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 214/2025 e leiaute do grupo IBSCBS. Quando a base ou a alíquota é nula, a regra não se aplica. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.CbsAmount).MatchesComputedAmount(x =&gt; x.Base, x =&gt; x.CbsRate, x =&gt; x.CbsReduction).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> MatchesComputedAmount<T>(this IRuleBuilder<T, decimal> builder, Func<T, decimal?> taxBase, Func<T, decimal?> rate, Func<T, decimal?> reduction, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.MatchesComputedAmount<T>(taxBase, rate, reduction), message, code);

        /// <summary>Exige valor do tributo igual a base × alíquota × (1 − redução), arredondado em 2 casas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="taxBase">Função que devolve a base de cálculo.</param>
        /// <param name="rate">Função que devolve a alíquota em percentual.</param>
        /// <param name="reduction">Função que devolve o percentual de redução (nulo vale zero).</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Amount"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Amount"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="taxBase"/>, <paramref name="rate"/> ou <paramref name="reduction"/> é nulo.</exception>
        /// <remarks>LC 214/2025 e leiaute do grupo IBSCBS. Quando a base ou a alíquota é nula, a regra não se aplica. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.CbsAmount).MatchesComputedAmount(x =&gt; x.Base, x =&gt; x.CbsRate, x =&gt; x.CbsReduction).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> MatchesComputedAmount<T>(this IRuleBuilder<T, decimal?> builder, Func<T, decimal?> taxBase, Func<T, decimal?> rate, Func<T, decimal?> reduction, string? message = null, string? code = null)
            => Apply.Nullable(builder, TaxRules.MatchesComputedAmount<T>(taxBase, rate, reduction), message, code);

        /// <summary>Exige valor do tributo igual a base × alíquota × (1 − redução), arredondado em 2 casas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="taxBase">Função que devolve a base de cálculo.</param>
        /// <param name="rate">Função que devolve a alíquota em percentual.</param>
        /// <param name="reduction">Função que devolve o percentual de redução (nulo vale zero).</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Amount"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Amount"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="taxBase"/>, <paramref name="rate"/>, <paramref name="reduction"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 214/2025 e leiaute do grupo IBSCBS. Quando a base ou a alíquota é nula, a regra não se aplica. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.CbsAmount).MatchesComputedAmount(x =&gt; x.Base, x =&gt; x.CbsRate, x =&gt; x.CbsReduction).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal?> MatchesComputedAmount<T>(this IRuleBuilder<T, decimal?> builder, Func<T, decimal?> taxBase, Func<T, decimal?> rate, Func<T, decimal?> reduction, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, TaxRules.MatchesComputedAmount<T>(taxBase, rate, reduction), message, code);

        /// <summary>Exige o campo do grupo informado quando o CST o torna obrigatório, e ausente quando o CST o veda.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="cst">Função que devolve o CST do IBS e da CBS; quando ele é nulo ou inexistente, a regra não se aplica.</param>
        /// <param name="group">Grupo do leiaute conferido.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Group"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Group"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="cst"/> é nulo.</exception>
        /// <remarks>Informe Técnico 2025.002 (grupos gRed, gDif, gIBSCBSMono e gTransfCred por CST).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.ReductionPercent).GroupRequiredByCst(x =&gt; x.Cst, IbsCbsGroup.Reduction).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> GroupRequiredByCst<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, string?> cst, IbsCbsGroup group, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.GroupRequiredByCst<T, TField>(cst, group), message, code);

        /// <summary>Exige o campo do grupo informado quando o CST o torna obrigatório, e ausente quando o CST o veda.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="cst">Função que devolve o CST do IBS e da CBS; quando ele é nulo ou inexistente, a regra não se aplica.</param>
        /// <param name="group">Grupo do leiaute conferido.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.Group"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.Group"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="cst"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Informe Técnico 2025.002 (grupos gRed, gDif, gIBSCBSMono e gTransfCred por CST).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.ReductionPercent).GroupRequiredByCst(x =&gt; x.Cst, IbsCbsGroup.Reduction).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> GroupRequiredByCst<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, string?> cst, IbsCbsGroup group, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.GroupRequiredByCst<T, TField>(cst, group), message, code);

        /// <summary>Exige o campo (por exemplo, o grupo do Imposto Seletivo) quando a NCM está sujeita ao IS na data.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="ncm">Função que devolve a NCM do item.</param>
        /// <param name="date">Função que devolve a data do fato gerador; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.SelectiveTax"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.SelectiveTax"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="ncm"/> ou <paramref name="date"/> é nulo.</exception>
        /// <remarks>LC 214/2025, arts. 409 a 434 (IS a partir de 2027).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.SelectiveTax).RequiredForSelectiveTax(x =&gt; x.Ncm, x =&gt; x.IssueDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> RequiredForSelectiveTax<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, string?> ncm, Func<T, DateTime?> date, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.RequiredForSelectiveTax<T, TField>(ncm, date), message, code);

        /// <summary>Exige o campo (por exemplo, o grupo do Imposto Seletivo) quando a NCM está sujeita ao IS na data.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TField">Tipo do campo.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="ncm">Função que devolve a NCM do item.</param>
        /// <param name="date">Função que devolve a data do fato gerador; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbsCbsErrorCodes.SelectiveTax"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbsCbsErrorCodes.SelectiveTax"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="ncm"/>, <paramref name="date"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 214/2025, arts. 409 a 434 (IS a partir de 2027).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.SelectiveTax).RequiredForSelectiveTax(x =&gt; x.Ncm, x =&gt; x.IssueDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TField> RequiredForSelectiveTax<T, TField>(this IRuleBuilder<T, TField> builder, Func<T, string?> ncm, Func<T, DateTime?> date, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.RequiredForSelectiveTax<T, TField>(ncm, date), message, code);
    }
}
