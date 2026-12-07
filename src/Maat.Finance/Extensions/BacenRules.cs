using System;
using MaatLib.Finance;
using MaatLib.Finance.Internal;

namespace MaatLib
{
    /// <summary>Regras do Banco Central: instituições (COMPE e ISPB), agência e conta, tipos de conta, indicadores e câmbio.</summary>
    /// <remarks>Módulo Maat.Finance. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são registradas pela API pública <c>AddRule</c> do Core.</remarks>
    public static class BacenRules
    {
        /// <summary>Exige código COMPE de 3 dígitos existente na tabela de instituições.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.Compe"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.Compe"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Relação de participantes do STR (Banco Central). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.BankCode).Compe().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Compe<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.Compe<T>(), message, code);

        /// <summary>Exige código COMPE de 3 dígitos existente na tabela de instituições.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.Compe"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.Compe"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Relação de participantes do STR (Banco Central). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.BankCode).Compe().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Compe<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.Compe<T>(), message, code);

        /// <summary>Exige ISPB com 8 dígitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.Ispb"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.Ispb"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Regulamento do Pix (Resolução BCB 1/2020) e relação de participantes do SPI. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.Ispb).Ispb().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Ispb<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.Ispb<T>(), message, code);

        /// <summary>Exige ISPB com 8 dígitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.Ispb"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.Ispb"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Regulamento do Pix (Resolução BCB 1/2020) e relação de participantes do SPI. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.Ispb).Ispb().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Ispb<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.Ispb<T>(), message, code);

        /// <summary>Exige agência e conta no formato <c>agência[-dv]/conta-dv</c>, com os DV conferidos pela estratégia do banco.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="bankCode">Código COMPE do banco da conta; <c>{compare}</c> recebe esse código.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.Account"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.Account"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="bankCode"/> é nulo.</exception>
        /// <remarks>Manuais de cobrança dos bancos; estratégias de <c>AccountCheckDigits.Default</c>. Bancos sem estratégia têm só o formato conferido. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.Account).BankAccount(x =&gt; x.BankCode).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> BankAccount<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> bankCode, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.BankAccount<T>(bankCode), message, code);

        /// <summary>Exige agência e conta no formato <c>agência[-dv]/conta-dv</c>, com os DV conferidos pela estratégia do banco.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="bankCode">Código COMPE do banco da conta; <c>{compare}</c> recebe esse código.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.Account"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.Account"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="bankCode"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Manuais de cobrança dos bancos; estratégias de <c>AccountCheckDigits.Default</c>. Bancos sem estratégia têm só o formato conferido. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.Account).BankAccount(x =&gt; x.BankCode).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> BankAccount<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> bankCode, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.BankAccount<T>(bankCode), message, code);

        /// <summary>Exige tipo de conta ISO 20022: CACC, SVGS, TRAN ou SLRY.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.AccountType"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.AccountType"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Manual do DICT e Open Finance Brasil. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.AccountType).AccountType().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> AccountType<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.AccountType<T>(), message, code);

        /// <summary>Exige tipo de conta ISO 20022: CACC, SVGS, TRAN ou SLRY.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.AccountType"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.AccountType"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Manual do DICT e Open Finance Brasil. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.AccountType).AccountType().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> AccountType<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.AccountType<T>(), message, code);

        /// <summary>Exige indicador de referência SELIC, CDI, TR, IPCA ou PTAX, sem diferenciar maiúsculas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.ReferenceIndex"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.ReferenceIndex"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Séries do SGS do Banco Central. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.Index).ReferenceIndex().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ReferenceIndex<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.ReferenceIndex<T>(), message, code);

        /// <summary>Exige indicador de referência SELIC, CDI, TR, IPCA ou PTAX, sem diferenciar maiúsculas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.ReferenceIndex"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.ReferenceIndex"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Séries do SGS do Banco Central. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.Index).ReferenceIndex().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ReferenceIndex<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.ReferenceIndex<T>(), message, code);

        /// <summary>Exige código de finalidade de câmbio de 5 dígitos existente na tabela.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.FxPurpose"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.FxPurpose"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Resolução BCB 277/2022, Anexos III a V. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(exchange).Field(x =&gt; x.Purpose).FxPurpose().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> FxPurpose<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.FxPurpose<T>(), message, code);

        /// <summary>Exige código de finalidade de câmbio de 5 dígitos existente na tabela.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.FxPurpose"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.FxPurpose"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Resolução BCB 277/2022, Anexos III a V. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(exchange).Field(x =&gt; x.Purpose).FxPurpose().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> FxPurpose<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.FxPurpose<T>(), message, code);

        /// <summary>Exige valor positivo e de até US$ 500 na troca eventual de moeda em espécie entre pessoas físicas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.InformalExchange"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.InformalExchange"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Lei 14.286/2021, art. 3º, § 2º.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(trade).Field(x =&gt; x.AmountUsd).InformalExchangeLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> InformalExchangeLimit<T>(this IRuleBuilder<T, decimal> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.InformalExchange<T>(), message, code);

        /// <summary>Exige valor positivo e de até US$ 500 na troca eventual de moeda em espécie entre pessoas físicas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.InformalExchange"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.InformalExchange"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 14.286/2021, art. 3º, § 2º.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(trade).Field(x =&gt; x.AmountUsd).InformalExchangeLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> InformalExchangeLimit<T>(this IRuleBuilder<T, decimal> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.InformalExchange<T>(), message, code);

        /// <summary>Exige a declaração de porte de valores quando o valor passa de US$ 10.000.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="declared">Indica se o porte foi declarado à Receita Federal.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.CashDeclaration"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.CashDeclaration"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="declared"/> é nulo.</exception>
        /// <remarks>Lei 14.286/2021, art. 14; declaração eletrônica de bens do viajante (e-DBV).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(travel).Field(x =&gt; x.CashUsd).CashDeclared(x =&gt; x.Declared).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> CashDeclared<T>(this IRuleBuilder<T, decimal> builder, Func<T, bool> declared, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.CashDeclared<T>(declared), message, code);

        /// <summary>Exige a declaração de porte de valores quando o valor passa de US$ 10.000.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="declared">Indica se o porte foi declarado à Receita Federal.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.CashDeclaration"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.CashDeclaration"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="declared"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 14.286/2021, art. 14; declaração eletrônica de bens do viajante (e-DBV).</remarks>
        /// <example>
        /// <code>
        /// Maat.For(travel).Field(x =&gt; x.CashUsd).CashDeclared(x =&gt; x.Declared).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> CashDeclared<T>(this IRuleBuilder<T, decimal> builder, Func<T, bool> declared, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.CashDeclared<T>(declared), message, code);
    }
}
