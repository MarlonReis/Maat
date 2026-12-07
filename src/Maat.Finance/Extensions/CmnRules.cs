using System;
using System.Collections.Generic;
using MaatLib.Finance;
using MaatLib.Finance.Cmn;
using MaatLib.Finance.Internal;

namespace MaatLib
{
    /// <summary>Regras do Conselho Monetário Nacional: CET, tetos de juros, estágios de risco, margem consignável e correspondentes.</summary>
    /// <remarks>Módulo Maat.Finance. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são registradas pela API pública <c>AddRule</c> do Core.</remarks>
    public static class CmnRules
    {
        /// <summary>Exige CET anual positivo e coerente com o valor liberado e as parcelas, com tolerância de meio centésimo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="financedAmount">Valor liberado ao cliente.</param>
        /// <param name="releaseDate">Data da liberação.</param>
        /// <param name="flows">Parcelas do contrato.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.Cet"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.Cet"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="financedAmount"/>, <paramref name="releaseDate"/> ou <paramref name="flows"/> é nulo.</exception>
        /// <remarks>Resolução CMN 4.881/2020. Sem parcelas (nulo), a regra falha.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(loan).Field(x =&gt; x.Cet).ConsistentCet(x =&gt; x.Amount, x =&gt; x.ReleaseDate, x =&gt; x.Installments).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> ConsistentCet<T>(this IRuleBuilder<T, decimal> builder, Func<T, decimal> financedAmount, Func<T, DateTime> releaseDate, Func<T, IEnumerable<CashFlow>?> flows, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.ConsistentCet<T>(financedAmount, releaseDate, flows), message, code);

        /// <summary>Exige CET anual positivo e coerente com o valor liberado e as parcelas, com tolerância de meio centésimo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="financedAmount">Valor liberado ao cliente.</param>
        /// <param name="releaseDate">Data da liberação.</param>
        /// <param name="flows">Parcelas do contrato.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.Cet"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.Cet"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="financedAmount"/>, <paramref name="releaseDate"/>, <paramref name="flows"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Resolução CMN 4.881/2020. Sem parcelas (nulo), a regra falha.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(loan).Field(x =&gt; x.Cet).ConsistentCet(x =&gt; x.Amount, x =&gt; x.ReleaseDate, x =&gt; x.Installments).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> ConsistentCet<T>(this IRuleBuilder<T, decimal> builder, Func<T, decimal> financedAmount, Func<T, DateTime> releaseDate, Func<T, IEnumerable<CashFlow>?> flows, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.ConsistentCet<T>(financedAmount, releaseDate, flows), message, code);

        /// <summary>Exige juros do cheque especial entre 0% e 8% ao mês.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.OverdraftRate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.OverdraftRate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Resolução CMN 4.765/2019.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(account).Field(x =&gt; x.OverdraftMonthlyRate).OverdraftRate().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> OverdraftRate<T>(this IRuleBuilder<T, decimal> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.OverdraftRate<T>(), message, code);

        /// <summary>Exige juros do cheque especial entre 0% e 8% ao mês.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.OverdraftRate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.OverdraftRate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Resolução CMN 4.765/2019.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(account).Field(x =&gt; x.OverdraftMonthlyRate).OverdraftRate().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> OverdraftRate<T>(this IRuleBuilder<T, decimal> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.OverdraftRate<T>(), message, code);

        /// <summary>Exige encargos do rotativo do cartão entre zero e 100% do valor original da dívida.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="principal">Valor original da dívida; <c>{compare}</c> recebe esse valor.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.RevolvingCharges"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.RevolvingCharges"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="principal"/> é nulo.</exception>
        /// <remarks>Lei 14.690/2023, art. 28, e Resolução CMN 5.112/2023, desde 03/01/2024.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.Charges).RevolvingCharges(x =&gt; x.OriginalDebt).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> RevolvingCharges<T>(this IRuleBuilder<T, decimal> builder, Func<T, decimal> principal, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.RevolvingCharges<T>(principal), message, code);

        /// <summary>Exige encargos do rotativo do cartão entre zero e 100% do valor original da dívida.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="principal">Valor original da dívida; <c>{compare}</c> recebe esse valor.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.RevolvingCharges"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.RevolvingCharges"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="principal"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 14.690/2023, art. 28, e Resolução CMN 5.112/2023, desde 03/01/2024.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.Charges).RevolvingCharges(x =&gt; x.OriginalDebt).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> RevolvingCharges<T>(this IRuleBuilder<T, decimal> builder, Func<T, decimal> principal, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.RevolvingCharges<T>(principal), message, code);

        /// <summary>Exige estágio de risco definido e não melhor que o mínimo do atraso (acima de 30 dias, estágio 2; acima de 90, estágio 3).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="daysOverdue">Dias de atraso; <c>{compare}</c> recebe o estágio mínimo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.CreditStage"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.CreditStage"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="daysOverdue"/> é nulo.</exception>
        /// <remarks>Resolução CMN 4.966/2021 e Resolução BCB 352/2023.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(asset).Field(x =&gt; x.Stage).CreditStage(x =&gt; x.DaysOverdue).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, CreditStage> CreditStage<T>(this IRuleBuilder<T, CreditStage> builder, Func<T, int> daysOverdue, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.CreditStage<T>(daysOverdue), message, code);

        /// <summary>Exige estágio de risco definido e não melhor que o mínimo do atraso (acima de 30 dias, estágio 2; acima de 90, estágio 3).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="daysOverdue">Dias de atraso; <c>{compare}</c> recebe o estágio mínimo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.CreditStage"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.CreditStage"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="daysOverdue"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Resolução CMN 4.966/2021 e Resolução BCB 352/2023.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(asset).Field(x =&gt; x.Stage).CreditStage(x =&gt; x.DaysOverdue).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, CreditStage> CreditStage<T>(this IRuleBuilder<T, CreditStage> builder, Func<T, int> daysOverdue, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.CreditStage<T>(daysOverdue), message, code);

        /// <summary>Exige perda esperada entre zero e a exposição.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="exposure">Valor contábil bruto da exposição; <c>{compare}</c> recebe esse valor.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.ExpectedLoss"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.ExpectedLoss"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="exposure"/> é nulo.</exception>
        /// <remarks>Resolução CMN 4.966/2021.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(asset).Field(x =&gt; x.ExpectedLoss).ExpectedLoss(x =&gt; x.Exposure).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> ExpectedLoss<T>(this IRuleBuilder<T, decimal> builder, Func<T, decimal> exposure, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.ExpectedLoss<T>(exposure), message, code);

        /// <summary>Exige perda esperada entre zero e a exposição.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="exposure">Valor contábil bruto da exposição; <c>{compare}</c> recebe esse valor.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.ExpectedLoss"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.ExpectedLoss"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="exposure"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Resolução CMN 4.966/2021.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(asset).Field(x =&gt; x.ExpectedLoss).ExpectedLoss(x =&gt; x.Exposure).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> ExpectedLoss<T>(this IRuleBuilder<T, decimal> builder, Func<T, decimal> exposure, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.ExpectedLoss<T>(exposure), message, code);

        /// <summary>Exige parcela até a margem consignável do produto no regime; <c>{compare}</c> recebe a margem.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="netIncome">Remuneração ou benefício líquido.</param>
        /// <param name="regime">Regime da folha.</param>
        /// <param name="product">Produto que consome a margem.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.ConsignedMargin"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.ConsignedMargin"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="netIncome"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Regime ou produto não definidos.</exception>
        /// <remarks>Lei 10.820/2003 (arts. 1º e 6º) e Lei 14.509/2022. Renda negativa faz a regra falhar.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(loan).Field(x =&gt; x.Installment).WithinConsignedMargin(x =&gt; x.NetBenefit, ConsignedRegime.Inss, ConsignedProduct.Loan).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinConsignedMargin<T>(this IRuleBuilder<T, decimal> builder, Func<T, decimal> netIncome, ConsignedRegime regime, ConsignedProduct product, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.ConsignedMargin<T>(netIncome, regime, product), message, code);

        /// <summary>Exige parcela até a margem consignável do produto no regime; <c>{compare}</c> recebe a margem.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="netIncome">Remuneração ou benefício líquido.</param>
        /// <param name="regime">Regime da folha.</param>
        /// <param name="product">Produto que consome a margem.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.ConsignedMargin"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.ConsignedMargin"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="netIncome"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Regime ou produto não definidos.</exception>
        /// <remarks>Lei 10.820/2003 (arts. 1º e 6º) e Lei 14.509/2022. Renda negativa faz a regra falhar.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(loan).Field(x =&gt; x.Installment).WithinConsignedMargin(x =&gt; x.NetBenefit, ConsignedRegime.Inss, ConsignedProduct.Loan).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinConsignedMargin<T>(this IRuleBuilder<T, decimal> builder, Func<T, decimal> netIncome, ConsignedRegime regime, ConsignedProduct product, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.ConsignedMargin<T>(netIncome, regime, product), message, code);

        /// <summary>Exige tarifa zero cobrada pelo correspondente no País por conta própria.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.CorrespondentFee"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.CorrespondentFee"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Resolução CMN 4.935/2021.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(service).Field(x =&gt; x.CorrespondentFee).CorrespondentFee().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> CorrespondentFee<T>(this IRuleBuilder<T, decimal> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.CorrespondentFee<T>(), message, code);

        /// <summary>Exige tarifa zero cobrada pelo correspondente no País por conta própria.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BankErrorCodes.CorrespondentFee"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BankErrorCodes.CorrespondentFee"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Resolução CMN 4.935/2021.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(service).Field(x =&gt; x.CorrespondentFee).CorrespondentFee().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> CorrespondentFee<T>(this IRuleBuilder<T, decimal> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.CorrespondentFee<T>(), message, code);
    }
}
