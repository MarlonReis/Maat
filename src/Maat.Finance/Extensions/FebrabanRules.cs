using System;
using MaatLib.Finance;
using MaatLib.Finance.Internal;

namespace MaatLib
{
    /// <summary>Regras FEBRABAN: boleto (código de barras e linha digitável), arrecadação e ocorrências CNAB.</summary>
    /// <remarks>Módulo Maat.Finance. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são registradas pela API pública <c>AddRule</c> do Core.</remarks>
    public static class FebrabanRules
    {
        /// <summary>Exige código de barras de boleto com 44 dígitos e DV geral em módulo 11.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BoletoErrorCodes.Barcode"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BoletoErrorCodes.Barcode"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>FEBRABAN, Especificações Técnicas do Boleto de Pagamento. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(bill).Field(x =&gt; x.Barcode).BoletoBarcode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> BoletoBarcode<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.BoletoBarcode<T>(), message, code);

        /// <summary>Exige código de barras de boleto com 44 dígitos e DV geral em módulo 11.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BoletoErrorCodes.Barcode"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BoletoErrorCodes.Barcode"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>FEBRABAN, Especificações Técnicas do Boleto de Pagamento. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(bill).Field(x =&gt; x.Barcode).BoletoBarcode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> BoletoBarcode<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.BoletoBarcode<T>(), message, code);

        /// <summary>Exige linha digitável com 47 dígitos, DV dos campos em módulo 10 e DV geral em módulo 11.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BoletoErrorCodes.Line"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BoletoErrorCodes.Line"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>FEBRABAN, Especificações Técnicas do Boleto de Pagamento. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(bill).Field(x =&gt; x.Line).When(x =&gt; x.PaymentType == PaymentType.Boleto).BoletoLine().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> BoletoLine<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.BoletoLine<T>(), message, code);

        /// <summary>Exige linha digitável com 47 dígitos, DV dos campos em módulo 10 e DV geral em módulo 11.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BoletoErrorCodes.Line"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BoletoErrorCodes.Line"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>FEBRABAN, Especificações Técnicas do Boleto de Pagamento. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(bill).Field(x =&gt; x.Line).When(x =&gt; x.PaymentType == PaymentType.Boleto).BoletoLine().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> BoletoLine<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.BoletoLine<T>(), message, code);

        /// <summary>Exige código de arrecadação de 44 ou 48 dígitos com os DV em módulo 10 ou 11.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BoletoErrorCodes.Collection"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BoletoErrorCodes.Collection"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>FEBRABAN, Layout Padrão de Arrecadação. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(bill).Field(x =&gt; x.UtilityCode).CollectionCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> CollectionCode<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.CollectionCode<T>(), message, code);

        /// <summary>Exige código de arrecadação de 44 ou 48 dígitos com os DV em módulo 10 ou 11.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="BoletoErrorCodes.Collection"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="BoletoErrorCodes.Collection"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>FEBRABAN, Layout Padrão de Arrecadação. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(bill).Field(x =&gt; x.UtilityCode).CollectionCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> CollectionCode<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.CollectionCode<T>(), message, code);

        /// <summary>Exige código de ocorrência do retorno CNAB existente para o banco ou no padrão FEBRABAN.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="bankCode">Código COMPE do banco; <c>{compare}</c> recebe esse código.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnabErrorCodes.Occurrence"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnabErrorCodes.Occurrence"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="bankCode"/> é nulo.</exception>
        /// <remarks>FEBRABAN, Layout Padrão CNAB 240, Nota 6. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Occurrence).CnabOccurrence(x =&gt; x.BankCode).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> CnabOccurrence<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> bankCode, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.CnabOccurrence<T>(bankCode), message, code);

        /// <summary>Exige código de ocorrência do retorno CNAB existente para o banco ou no padrão FEBRABAN.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="bankCode">Código COMPE do banco; <c>{compare}</c> recebe esse código.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnabErrorCodes.Occurrence"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnabErrorCodes.Occurrence"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="bankCode"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>FEBRABAN, Layout Padrão CNAB 240, Nota 6. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Occurrence).CnabOccurrence(x =&gt; x.BankCode).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> CnabOccurrence<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> bankCode, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.CnabOccurrence<T>(bankCode), message, code);
    }
}
