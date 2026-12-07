using System;
using System.Collections.Generic;
using MaatLib.Finance;
using MaatLib.Finance.Internal;
using MaatLib.Finance.OpenFinance;

namespace MaatLib
{
    /// <summary>Regras do Open Finance Brasil: consentimento, segurança FAPI, diretório de participantes, esquemas e iniciação de pagamento.</summary>
    /// <remarks>Módulo Maat.Finance. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são registradas pela API pública <c>AddRule</c> do Core.</remarks>
    public static class OpenFinanceRules
    {
        /// <summary>Exige expiração depois da criação e em até 12 meses.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="createdAt">Criação do consentimento.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.ConsentExpiration"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.ConsentExpiration"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="createdAt"/> é nulo.</exception>
        /// <remarks>Resolução Conjunta 1/2020, art. 10. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(consent).Field(x =&gt; x.ExpiresAt).ConsentExpiration(x =&gt; x.CreatedAt).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> ConsentExpiration<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime> createdAt, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.ConsentExpiration<T>(createdAt), message, code);

        /// <summary>Exige expiração depois da criação e em até 12 meses.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="createdAt">Criação do consentimento.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.ConsentExpiration"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.ConsentExpiration"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="createdAt"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Resolução Conjunta 1/2020, art. 10. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(consent).Field(x =&gt; x.ExpiresAt).ConsentExpiration(x =&gt; x.CreatedAt).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> ConsentExpiration<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime> createdAt, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.ConsentExpiration<T>(createdAt), message, code);

        /// <summary>Exige situação de consentimento da API.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.ConsentStatus"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.ConsentStatus"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>API de consentimentos v3. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(consent).Field(x =&gt; x.Status).ConsentStatus().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ConsentStatus<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.ConsentStatus<T>(), message, code);

        /// <summary>Exige situação de consentimento da API.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.ConsentStatus"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.ConsentStatus"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>API de consentimentos v3. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(consent).Field(x =&gt; x.Status).ConsentStatus().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ConsentStatus<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.ConsentStatus<T>(), message, code);

        /// <summary>Exige transição permitida a partir da situação anterior.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="previous">Situação anterior; <c>{compare}</c> recebe essa situação.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.ConsentTransition"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.ConsentTransition"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="previous"/> é nulo.</exception>
        /// <remarks>API de consentimentos v3.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(change).Field(x =&gt; x.NewStatus).ConsentTransition(x =&gt; x.OldStatus).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, ConsentStatus> ConsentTransition<T>(this IRuleBuilder<T, ConsentStatus> builder, Func<T, ConsentStatus> previous, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.ConsentTransition<T>(previous), message, code);

        /// <summary>Exige transição permitida a partir da situação anterior.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="previous">Situação anterior; <c>{compare}</c> recebe essa situação.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.ConsentTransition"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.ConsentTransition"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="previous"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>API de consentimentos v3.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(change).Field(x =&gt; x.NewStatus).ConsentTransition(x =&gt; x.OldStatus).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, ConsentStatus> ConsentTransition<T>(this IRuleBuilder<T, ConsentStatus> builder, Func<T, ConsentStatus> previous, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.ConsentTransition<T>(previous), message, code);

        /// <summary>Exige permissões conhecidas, sem repetição e com RESOURCES_READ.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.ConsentPermissions"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.ConsentPermissions"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>API de consentimentos v3. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(consent).Field(x =&gt; x.Permissions).ConsentPermissions().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<string>?> ConsentPermissions<T>(this IRuleBuilder<T, IEnumerable<string>?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.ConsentPermissions<T>(), message, code);

        /// <summary>Exige permissões conhecidas, sem repetição e com RESOURCES_READ.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.ConsentPermissions"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.ConsentPermissions"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>API de consentimentos v3. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(consent).Field(x =&gt; x.Permissions).ConsentPermissions().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<string>?> ConsentPermissions<T>(this IRuleBuilder<T, IEnumerable<string>?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.ConsentPermissions<T>(), message, code);

        /// <summary>Exige algoritmo de assinatura PS256.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.SigningAlgorithm"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.SigningAlgorithm"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Perfil de segurança do Open Finance Brasil (FAPI 1.0 Advanced). Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(jwt).Field(x =&gt; x.Algorithm).FapiSigningAlgorithm().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> FapiSigningAlgorithm<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.SigningAlgorithm<T>(), message, code);

        /// <summary>Exige algoritmo de assinatura PS256.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.SigningAlgorithm"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.SigningAlgorithm"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Perfil de segurança do Open Finance Brasil (FAPI 1.0 Advanced). Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(jwt).Field(x =&gt; x.Algorithm).FapiSigningAlgorithm().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> FapiSigningAlgorithm<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.SigningAlgorithm<T>(), message, code);

        /// <summary>Exige TLS 1.2 ou 1.3.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.TlsVersion"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.TlsVersion"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Perfil de segurança do Open Finance Brasil. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(connection).Field(x =&gt; x.TlsVersion).FapiTlsVersion().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> FapiTlsVersion<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.TlsVersion<T>(), message, code);

        /// <summary>Exige TLS 1.2 ou 1.3.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.TlsVersion"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.TlsVersion"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Perfil de segurança do Open Finance Brasil. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(connection).Field(x =&gt; x.TlsVersion).FapiTlsVersion().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> FapiTlsVersion<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.TlsVersion<T>(), message, code);

        /// <summary>Exige que o <c>cnf.x5t#S256</c> do token seja a impressão digital do certificado do cliente.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="certificateThumbprint">Impressão digital SHA-256 do certificado apresentado no mTLS.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.CertificateBinding"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.CertificateBinding"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="certificateThumbprint"/> é nulo.</exception>
        /// <remarks>RFC 8705 e perfil de segurança do Open Finance Brasil. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(request).Field(x =&gt; x.TokenThumbprint).CertificateBound(x =&gt; x.ClientCertificateThumbprint).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> CertificateBound<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> certificateThumbprint, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.CertificateBound<T>(certificateThumbprint), message, code);

        /// <summary>Exige que o <c>cnf.x5t#S256</c> do token seja a impressão digital do certificado do cliente.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="certificateThumbprint">Impressão digital SHA-256 do certificado apresentado no mTLS.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.CertificateBinding"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.CertificateBinding"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="certificateThumbprint"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>RFC 8705 e perfil de segurança do Open Finance Brasil. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(request).Field(x =&gt; x.TokenThumbprint).CertificateBound(x =&gt; x.ClientCertificateThumbprint).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> CertificateBound<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> certificateThumbprint, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.CertificateBound<T>(certificateThumbprint), message, code);

        /// <summary>Exige iniciação de pagamento válida; os erros detalhados vêm de <c>PaymentInitiation.Validate</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.Payment"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.Payment"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>API de pagamentos v4. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(request).Field(x =&gt; x.Payment).ValidPaymentInitiation().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, PaymentInitiation?> ValidPaymentInitiation<T>(this IRuleBuilder<T, PaymentInitiation?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.PaymentInitiation<T>(), message, code);

        /// <summary>Exige iniciação de pagamento válida; os erros detalhados vêm de <c>PaymentInitiation.Validate</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.Payment"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.Payment"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>API de pagamentos v4. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(request).Field(x =&gt; x.Payment).ValidPaymentInitiation().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, PaymentInitiation?> ValidPaymentInitiation<T>(this IRuleBuilder<T, PaymentInitiation?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.PaymentInitiation<T>(), message, code);

        /// <summary>Exige organização ativa no diretório de participantes (regra assíncrona).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="directory">Porta de consulta ao diretório de participantes.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.Participant"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.Participant"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="directory"/> é nulo.</exception>
        /// <remarks>Diretório de participantes do Open Finance Brasil. Falha da consulta conta como inválido. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(client).Field(x =&gt; x.OrganisationId).ActiveParticipant(directory).ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ActiveParticipant<T>(this IRuleBuilder<T, string?> builder, IParticipantDirectory directory, string? message = null, string? code = null)
            => Apply.AsyncRule(builder, FinanceRules.ActiveParticipant<T>(directory), message, code);

        /// <summary>Exige organização ativa no diretório de participantes (regra assíncrona).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="directory">Porta de consulta ao diretório de participantes.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.Participant"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.Participant"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="directory"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Diretório de participantes do Open Finance Brasil. Falha da consulta conta como inválido. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(client).Field(x =&gt; x.OrganisationId).ActiveParticipant(directory).ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ActiveParticipant<T>(this IRuleBuilder<T, string?> builder, IParticipantDirectory directory, Func<T, string> message, string? code = null)
            => Apply.AsyncRule(builder, FinanceRules.ActiveParticipant<T>(directory), message, code);

        /// <summary>Exige payload JSON conforme o esquema OpenAPI da versão (regra assíncrona).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="validator">Porta de validação de JSON Schema.</param>
        /// <param name="schemaId">Identificador do esquema, com a API e a versão.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.Schema"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.Schema"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="validator"/> ou <paramref name="schemaId"/> é nulo.</exception>
        /// <remarks>Especificações OpenAPI do Open Finance Brasil. Falha da validação conta como inválido. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(request).Field(x =&gt; x.Body).MatchesOpenFinanceSchema(validator, "payments/v4/CreatePixPayment").ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MatchesOpenFinanceSchema<T>(this IRuleBuilder<T, string?> builder, IJsonSchemaValidator validator, string schemaId, string? message = null, string? code = null)
            => Apply.AsyncRule(builder, FinanceRules.OpenFinanceSchema<T>(validator, schemaId), message, code);

        /// <summary>Exige payload JSON conforme o esquema OpenAPI da versão (regra assíncrona).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="validator">Porta de validação de JSON Schema.</param>
        /// <param name="schemaId">Identificador do esquema, com a API e a versão.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="OpenFinanceErrorCodes.Schema"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="OpenFinanceErrorCodes.Schema"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="validator"/>, <paramref name="schemaId"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Especificações OpenAPI do Open Finance Brasil. Falha da validação conta como inválido. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(request).Field(x =&gt; x.Body).MatchesOpenFinanceSchema(validator, "payments/v4/CreatePixPayment").ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MatchesOpenFinanceSchema<T>(this IRuleBuilder<T, string?> builder, IJsonSchemaValidator validator, string schemaId, Func<T, string> message, string? code = null)
            => Apply.AsyncRule(builder, FinanceRules.OpenFinanceSchema<T>(validator, schemaId), message, code);
    }
}
