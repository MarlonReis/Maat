using System;
using MaatLib.Identity;
using MaatLib.Identity.Internal;
using MaatLib.Identity.ReceitaFederal;

namespace MaatLib
{
    /// <summary>Regras de CPF e CNPJ que complementam <c>Cpf()</c> e <c>Cnpj()</c> do Core: formato do CNPJ, situação cadastral e natureza jurídica.</summary>
    /// <remarks>Namespace <c>MaatLib.Identity.ReceitaFederal</c>. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado.</remarks>
    public static class ReceitaFederalRules
    {
        /// <summary>Exige situação cadastral do CPF regular.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CpfErrorCodes.Status"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CpfErrorCodes.Status"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>IN RFB 1.548/2015. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(person).Field(x => x.CpfStatus).Regular().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, CpfStatus> Regular<T>(this IRuleBuilder<T, CpfStatus> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, RegularRule<T>(), message, code);

        /// <summary>Exige situação cadastral do CPF regular.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CpfErrorCodes.Status"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CpfErrorCodes.Status"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>IN RFB 1.548/2015. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(person).Field(x => x.CpfStatus).Regular().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, CpfStatus> Regular<T>(this IRuleBuilder<T, CpfStatus> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, RegularRule<T>(), message, code);

        /// <summary>Exige situação cadastral do CPF regular.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CpfErrorCodes.Status"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CpfErrorCodes.Status"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>IN RFB 1.548/2015. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(person).Field(x => x.CpfStatus).Regular().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, CpfStatus?> Regular<T>(this IRuleBuilder<T, CpfStatus?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, RegularRule<T>(), message, code);

        /// <summary>Exige situação cadastral do CPF regular.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CpfErrorCodes.Status"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CpfErrorCodes.Status"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>IN RFB 1.548/2015. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(person).Field(x => x.CpfStatus).Regular().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, CpfStatus?> Regular<T>(this IRuleBuilder<T, CpfStatus?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, RegularRule<T>(), message, code);

        /// <summary>Consulta a situação do CPF pela porta e exige situação regular. Falha na consulta também conta como erro.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="query">Porta de consulta da situação cadastral.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CpfErrorCodes.Status"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CpfErrorCodes.Status"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="query"/> é nulo.</exception>
        /// <remarks>IN RFB 1.548/2015. A regra é assíncrona: só roda em <c>ValidateAsync</c>. Nulo e identificador inválido são considerados válidos (a regra do formato acusa o erro).</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(person).Field(x => x.Cpf).Cpf().RegularCpf(cpfQuery).ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> RegularCpf<T>(this IRuleBuilder<T, string?> builder, ICpfStatusQuery query, string? message = null, string? code = null)
            => Apply.AsyncRule(builder, RegularCpfRule<T>(query), message, code);

        /// <summary>Consulta a situação do CPF pela porta e exige situação regular. Falha na consulta também conta como erro.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="query">Porta de consulta da situação cadastral.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CpfErrorCodes.Status"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CpfErrorCodes.Status"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="query"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>IN RFB 1.548/2015. A regra é assíncrona: só roda em <c>ValidateAsync</c>. Nulo e identificador inválido são considerados válidos (a regra do formato acusa o erro).</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(person).Field(x => x.Cpf).Cpf().RegularCpf(cpfQuery).ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> RegularCpf<T>(this IRuleBuilder<T, string?> builder, ICpfStatusQuery query, Func<T, string> message, string? code = null)
            => Apply.AsyncRule(builder, RegularCpfRule<T>(query), message, code);

        /// <summary>Exige CNPJ válido no formato informado; com <see cref="CnpjFormat.NumericOnly"/>, recusa o alfanumérico.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="format">Formatos aceitos; <see cref="CnpjFormat.NumericOnly"/> recusa letras.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnpjErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnpjErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>IN RFB 2.229/2024. Sem o formato, use <c>Cnpj()</c> do Core, que aceita os dois. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x => x.Cnpj).Required().Cnpj(CnpjFormat.NumericOnly).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cnpj<T>(this IRuleBuilder<T, string?> builder, CnpjFormat format, string? message = null, string? code = null)
            => Apply.Rule(builder, CnpjRule<T>(format), message, code);

        /// <summary>Exige CNPJ válido no formato informado; com <see cref="CnpjFormat.NumericOnly"/>, recusa o alfanumérico.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="format">Formatos aceitos; <see cref="CnpjFormat.NumericOnly"/> recusa letras.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnpjErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnpjErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>IN RFB 2.229/2024. Sem o formato, use <c>Cnpj()</c> do Core, que aceita os dois. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x => x.Cnpj).Required().Cnpj(CnpjFormat.NumericOnly).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cnpj<T>(this IRuleBuilder<T, string?> builder, CnpjFormat format, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, CnpjRule<T>(format), message, code);

        /// <summary>Exige situação cadastral do CNPJ ativa.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnpjErrorCodes.Status"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnpjErrorCodes.Status"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>IN RFB 2.119/2022. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x => x.Status).Active().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, CnpjStatus> Active<T>(this IRuleBuilder<T, CnpjStatus> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, ActiveRule<T>(), message, code);

        /// <summary>Exige situação cadastral do CNPJ ativa.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnpjErrorCodes.Status"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnpjErrorCodes.Status"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>IN RFB 2.119/2022. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x => x.Status).Active().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, CnpjStatus> Active<T>(this IRuleBuilder<T, CnpjStatus> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, ActiveRule<T>(), message, code);

        /// <summary>Exige situação cadastral do CNPJ ativa.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnpjErrorCodes.Status"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnpjErrorCodes.Status"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>IN RFB 2.119/2022. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x => x.Status).Active().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, CnpjStatus?> Active<T>(this IRuleBuilder<T, CnpjStatus?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, ActiveRule<T>(), message, code);

        /// <summary>Exige situação cadastral do CNPJ ativa.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnpjErrorCodes.Status"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnpjErrorCodes.Status"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>IN RFB 2.119/2022. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x => x.Status).Active().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, CnpjStatus?> Active<T>(this IRuleBuilder<T, CnpjStatus?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, ActiveRule<T>(), message, code);

        /// <summary>Consulta a situação do CNPJ pela porta e exige situação ativa. Falha na consulta também conta como erro.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="query">Porta de consulta da situação cadastral.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnpjErrorCodes.Status"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnpjErrorCodes.Status"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="query"/> é nulo.</exception>
        /// <remarks>IN RFB 2.119/2022. A regra é assíncrona: só roda em <c>ValidateAsync</c>. Nulo e identificador inválido são considerados válidos (a regra do formato acusa o erro).</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(company).Field(x => x.Cnpj).Cnpj().ActiveCnpj(cnpjQuery).ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ActiveCnpj<T>(this IRuleBuilder<T, string?> builder, ICnpjStatusQuery query, string? message = null, string? code = null)
            => Apply.AsyncRule(builder, ActiveCnpjRule<T>(query), message, code);

        /// <summary>Consulta a situação do CNPJ pela porta e exige situação ativa. Falha na consulta também conta como erro.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="query">Porta de consulta da situação cadastral.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnpjErrorCodes.Status"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnpjErrorCodes.Status"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="query"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>IN RFB 2.119/2022. A regra é assíncrona: só roda em <c>ValidateAsync</c>. Nulo e identificador inválido são considerados válidos (a regra do formato acusa o erro).</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(company).Field(x => x.Cnpj).Cnpj().ActiveCnpj(cnpjQuery).ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ActiveCnpj<T>(this IRuleBuilder<T, string?> builder, ICnpjStatusQuery query, Func<T, string> message, string? code = null)
            => Apply.AsyncRule(builder, ActiveCnpjRule<T>(query), message, code);

        /// <summary>Exige código de natureza jurídica da tabela da Receita Federal, com ou sem máscara (<c>206-2</c> ou <c>2062</c>).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnpjErrorCodes.LegalNature"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnpjErrorCodes.LegalNature"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Tabela de Natureza Jurídica 2021 (CONCLA). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x => x.LegalNature).LegalNature().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> LegalNature<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LegalNatureRule<T>(), message, code);

        /// <summary>Exige código de natureza jurídica da tabela da Receita Federal, com ou sem máscara (<c>206-2</c> ou <c>2062</c>).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnpjErrorCodes.LegalNature"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnpjErrorCodes.LegalNature"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Tabela de Natureza Jurídica 2021 (CONCLA). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x => x.LegalNature).LegalNature().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> LegalNature<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LegalNatureRule<T>(), message, code);

        private static ValueRule<T, CpfStatus> RegularRule<T>()
            => new ValueRule<T, CpfStatus>(CpfErrorCodes.Status, () => IdentityMessages.CpfStatus, status => status == CpfStatus.Regular);

        private static StatusQueryRule<T, Cpf, CpfStatus> RegularCpfRule<T>(ICpfStatusQuery query)
            => new StatusQueryRule<T, Cpf, CpfStatus>(CpfErrorCodes.Status, () => IdentityMessages.CpfStatus, Identity.ReceitaFederal.Cpf.Create, Guard.NotNull(query, nameof(query)).QueryStatusAsync, status => status == CpfStatus.Regular);

        private static TextRule<T> CnpjRule<T>(CnpjFormat format)
            => new TextRule<T>(CnpjErrorCodes.Invalid, () => format == CnpjFormat.NumericOnly ? IdentityMessages.CnpjNumericOnly : IdentityMessages.CnpjInvalid, value => Identity.ReceitaFederal.Cnpj.IsValid(value, format));

        private static ValueRule<T, CnpjStatus> ActiveRule<T>()
            => new ValueRule<T, CnpjStatus>(CnpjErrorCodes.Status, () => IdentityMessages.CnpjStatus, status => status == CnpjStatus.Active);

        private static StatusQueryRule<T, Cnpj, CnpjStatus> ActiveCnpjRule<T>(ICnpjStatusQuery query)
            => new StatusQueryRule<T, Cnpj, CnpjStatus>(CnpjErrorCodes.Status, () => IdentityMessages.CnpjStatus, Identity.ReceitaFederal.Cnpj.Create, Guard.NotNull(query, nameof(query)).QueryStatusAsync, status => status == CnpjStatus.Active);

        private static TextRule<T> LegalNatureRule<T>()
            => new TextRule<T>(CnpjErrorCodes.LegalNature, () => IdentityMessages.CnpjLegalNature, value => IdentityTables.Embedded.FindLegalNature(Chars.Clean(value)).IsSuccess);
    }
}
