using System;
using MaatLib.Labor;
using MaatLib.Labor.Fgts;
using MaatLib.Labor.Internal;

namespace MaatLib
{
    /// <summary>Regras do FGTS: incidência por natureza de rubrica, depósito, multa rescisória e guia do FGTS Digital.</summary>
    /// <remarks>Módulo Maat.Labor. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são registradas pela API pública <c>AddRule</c> do Core.</remarks>
    public static class FgtsRules
    {
        /// <summary>Exige código de incidência do FGTS válido e compatível com a natureza da rubrica; <c>{compare}</c> recebe a natureza.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="nature">Natureza da rubrica (Tabela 03), ou nulo para conferir só o código.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FgtsErrorCodes.Incidence"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FgtsErrorCodes.Incidence"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="nature"/> é nulo.</exception>
        /// <remarks>eSocial S-1.3, S-1010, campo <c>codIncFGTS</c>. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(rubric).Field(x =&gt; x.FgtsIncidence).FgtsIncidence(x =&gt; x.Nature).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> FgtsIncidence<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> nature, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.FgtsIncidence<T>(nature), message, code);

        /// <summary>Exige código de incidência do FGTS válido e compatível com a natureza da rubrica; <c>{compare}</c> recebe a natureza.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="nature">Natureza da rubrica (Tabela 03), ou nulo para conferir só o código.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FgtsErrorCodes.Incidence"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FgtsErrorCodes.Incidence"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="nature"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>eSocial S-1.3, S-1010, campo <c>codIncFGTS</c>. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(rubric).Field(x =&gt; x.FgtsIncidence).FgtsIncidence(x =&gt; x.Nature).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> FgtsIncidence<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> nature, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.FgtsIncidence<T>(nature), message, code);

        /// <summary>Exige depósito do FGTS igual ao calculado (8%, 2% para aprendiz e 11,2% para doméstico); <c>{compare}</c> recebe o valor calculado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="fgtsBase">Base de cálculo do FGTS do mês.</param>
        /// <param name="category">Categoria do trabalhador (Tabela 01).</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FgtsErrorCodes.Deposit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FgtsErrorCodes.Deposit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="fgtsBase"/> ou <paramref name="category"/> é nulo.</exception>
        /// <remarks>Lei 8.036/1990, art. 15; LC 150/2015, art. 22. Com categoria inválida, a regra não se aplica.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payslip).Field(x =&gt; x.Fgts).FgtsDeposit(x =&gt; x.FgtsBase, x =&gt; x.Category).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> FgtsDeposit<T>(this IRuleBuilder<T, decimal> builder, Func<T, decimal> fgtsBase, Func<T, string?> category, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.FgtsDeposit<T>(fgtsBase, category), message, code);

        /// <summary>Exige depósito do FGTS igual ao calculado (8%, 2% para aprendiz e 11,2% para doméstico); <c>{compare}</c> recebe o valor calculado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="fgtsBase">Base de cálculo do FGTS do mês.</param>
        /// <param name="category">Categoria do trabalhador (Tabela 01).</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FgtsErrorCodes.Deposit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FgtsErrorCodes.Deposit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="fgtsBase"/>, <paramref name="category"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 8.036/1990, art. 15; LC 150/2015, art. 22. Com categoria inválida, a regra não se aplica.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payslip).Field(x =&gt; x.Fgts).FgtsDeposit(x =&gt; x.FgtsBase, x =&gt; x.Category).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> FgtsDeposit<T>(this IRuleBuilder<T, decimal> builder, Func<T, decimal> fgtsBase, Func<T, string?> category, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.FgtsDeposit<T>(fgtsBase, category), message, code);

        /// <summary>Exige multa rescisória do FGTS igual à calculada (40% ou 20%); <c>{compare}</c> recebe o valor calculado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="balance">Saldo dos depósitos do contrato.</param>
        /// <param name="type">Tipo de término.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FgtsErrorCodes.TerminationFine"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FgtsErrorCodes.TerminationFine"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="balance"/> ou <paramref name="type"/> é nulo.</exception>
        /// <remarks>Lei 8.036/1990, art. 18, §§ 1º e 2º; CLT, art. 484-A.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(termination).Field(x =&gt; x.FgtsFine).TerminationFine(x =&gt; x.FgtsBalance, x =&gt; x.Type).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> TerminationFine<T>(this IRuleBuilder<T, decimal> builder, Func<T, decimal> balance, Func<T, FgtsTerminationType> type, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.TerminationFine<T>(balance, type), message, code);

        /// <summary>Exige multa rescisória do FGTS igual à calculada (40% ou 20%); <c>{compare}</c> recebe o valor calculado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="balance">Saldo dos depósitos do contrato.</param>
        /// <param name="type">Tipo de término.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FgtsErrorCodes.TerminationFine"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FgtsErrorCodes.TerminationFine"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="balance"/>, <paramref name="type"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 8.036/1990, art. 18, §§ 1º e 2º; CLT, art. 484-A.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(termination).Field(x =&gt; x.FgtsFine).TerminationFine(x =&gt; x.FgtsBalance, x =&gt; x.Type).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> TerminationFine<T>(this IRuleBuilder<T, decimal> builder, Func<T, decimal> balance, Func<T, FgtsTerminationType> type, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.TerminationFine<T>(balance, type), message, code);

        /// <summary>Exige pagamento da guia do FGTS Digital até o vencimento (dia 20 do mês seguinte, antecipado para o dia útil anterior); <c>{compare}</c> recebe o vencimento.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="competence">Data dentro da competência.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FgtsErrorCodes.DueDate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FgtsErrorCodes.DueDate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="competence"/> é nulo.</exception>
        /// <remarks>Lei 8.036/1990, art. 15, na redação da Lei 14.438/2022; Portaria MTE 240/2024. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(guide).Field(x =&gt; x.PaidOn).GfdPaidInTime(x =&gt; x.Competence).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> GfdPaidInTime<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime> competence, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.GfdPaidInTime<T>(competence), message, code);

        /// <summary>Exige pagamento da guia do FGTS Digital até o vencimento (dia 20 do mês seguinte, antecipado para o dia útil anterior); <c>{compare}</c> recebe o vencimento.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="competence">Data dentro da competência.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FgtsErrorCodes.DueDate"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FgtsErrorCodes.DueDate"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="competence"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 8.036/1990, art. 15, na redação da Lei 14.438/2022; Portaria MTE 240/2024. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(guide).Field(x =&gt; x.PaidOn).GfdPaidInTime(x =&gt; x.Competence).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> GfdPaidInTime<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime> competence, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.GfdPaidInTime<T>(competence), message, code);

        /// <summary>Exige pagamento da guia do FGTS Digital por Pix.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FgtsErrorCodes.PaymentMethod"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FgtsErrorCodes.PaymentMethod"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Portaria MTE 240/2024.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(guide).Field(x =&gt; x.Method).GfdPaidByPix().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, GfdPaymentMethod> GfdPaidByPix<T>(this IRuleBuilder<T, GfdPaymentMethod> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.GfdPaidByPix<T>(), message, code);

        /// <summary>Exige pagamento da guia do FGTS Digital por Pix.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FgtsErrorCodes.PaymentMethod"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FgtsErrorCodes.PaymentMethod"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Portaria MTE 240/2024.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(guide).Field(x =&gt; x.Method).GfdPaidByPix().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, GfdPaymentMethod> GfdPaidByPix<T>(this IRuleBuilder<T, GfdPaymentMethod> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.GfdPaidByPix<T>(), message, code);
    }
}
