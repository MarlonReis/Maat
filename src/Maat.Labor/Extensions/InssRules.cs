using System;
using MaatLib.Labor;
using MaatLib.Labor.Internal;

namespace MaatLib
{
    /// <summary>Regras do INSS: NIT/PIS/PASEP/NIS, FPAS, terceiros, RAT, FAP, teto e contribuição progressiva do empregado.</summary>
    /// <remarks>Módulo Maat.Labor. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são registradas pela API pública <c>AddRule</c> do Core.</remarks>
    public static class InssRules
    {
        /// <summary>Exige NIT/PIS/PASEP/NIS com 11 dígitos e DV módulo 11 (pesos 3, 2, 9, 8, 7, 6, 5, 4, 3, 2).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NisErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NisErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Decreto 3.048/1999, art. 18; eSocial S-1.3, campo <c>nisTrab</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(worker).Field(x =&gt; x.Nis).Required().Nis("O NIS {value} não é válido.").Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Nis<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.Nis<T>(), message, code);

        /// <summary>Exige NIT/PIS/PASEP/NIS com 11 dígitos e DV módulo 11 (pesos 3, 2, 9, 8, 7, 6, 5, 4, 3, 2).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="NisErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="NisErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Decreto 3.048/1999, art. 18; eSocial S-1.3, campo <c>nisTrab</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(worker).Field(x =&gt; x.Nis).Required().Nis("O NIS {value} não é válido.").Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Nis<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.Nis<T>(), message, code);

        /// <summary>Exige código FPAS com DV válido e existente na tabela.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="InssErrorCodes.Fpas"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="InssErrorCodes.Fpas"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>IN RFB 2.110/2022; eSocial S-1.3, Tabela 04 (S-1020). Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(lotacao).Field(x =&gt; x.Fpas).Fpas().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Fpas<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.Fpas<T>(), message, code);

        /// <summary>Exige código FPAS com DV válido e existente na tabela.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="InssErrorCodes.Fpas"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="InssErrorCodes.Fpas"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>IN RFB 2.110/2022; eSocial S-1.3, Tabela 04 (S-1020). Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(lotacao).Field(x =&gt; x.Fpas).Fpas().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Fpas<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.Fpas<T>(), message, code);

        /// <summary>Exige código de terceiros de 4 dígitos formado por entidades existentes.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="InssErrorCodes.ThirdParty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="InssErrorCodes.ThirdParty"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>eSocial S-1.3, Tabela 04, campo <c>codTercs</c> do S-1020. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(lotacao).Field(x =&gt; x.ThirdParties).ThirdPartyCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ThirdPartyCode<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.ThirdPartyCode<T>(), message, code);

        /// <summary>Exige código de terceiros de 4 dígitos formado por entidades existentes.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="InssErrorCodes.ThirdParty"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="InssErrorCodes.ThirdParty"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>eSocial S-1.3, Tabela 04, campo <c>codTercs</c> do S-1020. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(lotacao).Field(x =&gt; x.ThirdParties).ThirdPartyCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ThirdPartyCode<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.ThirdPartyCode<T>(), message, code);

        /// <summary>Exige alíquota RAT de 1%, 2% ou 3%.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="InssErrorCodes.RatRate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="InssErrorCodes.RatRate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Lei 8.212/1991, art. 22, II; Decreto 3.048/1999, Anexo V.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Rat).RatRate().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> RatRate<T>(this IRuleBuilder<T, decimal> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.RatRate<T>(), message, code);

        /// <summary>Exige alíquota RAT de 1%, 2% ou 3%.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="InssErrorCodes.RatRate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="InssErrorCodes.RatRate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 8.212/1991, art. 22, II; Decreto 3.048/1999, Anexo V.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Rat).RatRate().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> RatRate<T>(this IRuleBuilder<T, decimal> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.RatRate<T>(), message, code);

        /// <summary>Exige FAP entre 0,5000 e 2,0000, com até 4 casas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="InssErrorCodes.Fap"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="InssErrorCodes.Fap"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Lei 10.666/2003, art. 10; Decreto 3.048/1999, art. 202-A.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Fap).Fap().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> Fap<T>(this IRuleBuilder<T, decimal> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.Fap<T>(), message, code);

        /// <summary>Exige FAP entre 0,5000 e 2,0000, com até 4 casas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="InssErrorCodes.Fap"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="InssErrorCodes.Fap"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 10.666/2003, art. 10; Decreto 3.048/1999, art. 202-A.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Fap).Fap().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> Fap<T>(this IRuleBuilder<T, decimal> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.Fap<T>(), message, code);

        /// <summary>Exige salário de contribuição até o teto do INSS vigente na competência; <c>{compare}</c> recebe o teto.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="competence">Data dentro da competência.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="InssErrorCodes.Ceiling"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="InssErrorCodes.Ceiling"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="competence"/> é nulo.</exception>
        /// <remarks>Lei 8.212/1991, art. 28, § 5º; Portaria Interministerial MPS/MF 13/2026. Sem tabela vigente na competência, a regra não se aplica.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payslip).Field(x =&gt; x.ContributionBase).WithinInssCeiling(x =&gt; x.Competence).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinInssCeiling<T>(this IRuleBuilder<T, decimal> builder, Func<T, DateTime> competence, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.WithinInssCeiling<T>(competence), message, code);

        /// <summary>Exige salário de contribuição até o teto do INSS vigente na competência; <c>{compare}</c> recebe o teto.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="competence">Data dentro da competência.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="InssErrorCodes.Ceiling"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="InssErrorCodes.Ceiling"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="competence"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 8.212/1991, art. 28, § 5º; Portaria Interministerial MPS/MF 13/2026. Sem tabela vigente na competência, a regra não se aplica.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payslip).Field(x =&gt; x.ContributionBase).WithinInssCeiling(x =&gt; x.Competence).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinInssCeiling<T>(this IRuleBuilder<T, decimal> builder, Func<T, DateTime> competence, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.WithinInssCeiling<T>(competence), message, code);

        /// <summary>Exige que o desconto do INSS seja o da tabela progressiva (7,5% a 14%) vigente na competência; <c>{compare}</c> recebe o valor calculado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="salary">Salário de contribuição do mês.</param>
        /// <param name="competence">Data dentro da competência.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="InssErrorCodes.Contribution"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="InssErrorCodes.Contribution"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="salary"/> ou <paramref name="competence"/> é nulo.</exception>
        /// <remarks>Lei 8.212/1991, art. 20, na redação da EC 103/2019; arredondamento de 2 casas no total. Sem tabela vigente, a regra não se aplica.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payslip).Field(x =&gt; x.Inss).InssContribution(x =&gt; x.Salary, x =&gt; x.Competence).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> InssContribution<T>(this IRuleBuilder<T, decimal> builder, Func<T, decimal> salary, Func<T, DateTime> competence, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.InssContribution<T>(salary, competence), message, code);

        /// <summary>Exige que o desconto do INSS seja o da tabela progressiva (7,5% a 14%) vigente na competência; <c>{compare}</c> recebe o valor calculado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="salary">Salário de contribuição do mês.</param>
        /// <param name="competence">Data dentro da competência.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="InssErrorCodes.Contribution"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="InssErrorCodes.Contribution"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="salary"/>, <paramref name="competence"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 8.212/1991, art. 20, na redação da EC 103/2019; arredondamento de 2 casas no total. Sem tabela vigente, a regra não se aplica.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payslip).Field(x =&gt; x.Inss).InssContribution(x =&gt; x.Salary, x =&gt; x.Competence).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> InssContribution<T>(this IRuleBuilder<T, decimal> builder, Func<T, decimal> salary, Func<T, DateTime> competence, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.InssContribution<T>(salary, competence), message, code);
    }
}
