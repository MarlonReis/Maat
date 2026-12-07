using System;
using MaatLib.Finance;
using MaatLib.Finance.Internal;
using MaatLib.Finance.Pix;
using MaatLib.Time;

namespace MaatLib
{
    /// <summary>Regras do Pix: chaves, BR Code, EndToEndId, txid, limite noturno, MED, Pix Automático, Pix Agendado e cobrança com vencimento.</summary>
    /// <remarks>Módulo Maat.Finance. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são registradas pela API pública <c>AddRule</c> do Core.</remarks>
    public static class PixRules
    {
        /// <summary>Exige chave Pix válida de qualquer tipo (CPF, CNPJ, e-mail, celular ou aleatória).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.Key"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.Key"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Manual do DICT. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.PixKey).Required().PixKey("A chave Pix {value} não é válida.").Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> PixKey<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.PixKey<T>(), message, code);

        /// <summary>Exige chave Pix válida de qualquer tipo (CPF, CNPJ, e-mail, celular ou aleatória).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.Key"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.Key"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Manual do DICT. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.PixKey).Required().PixKey("A chave Pix {value} não é válida.").Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> PixKey<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.PixKey<T>(), message, code);

        /// <summary>Exige chave Pix válida do tipo informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="type">Tipo exigido; <c>{compare}</c> recebe o nome do tipo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.KeyOfType"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.KeyOfType"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="type"/> não é um valor definido.</exception>
        /// <remarks>Manual do DICT. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.PixKey).PixKey(PixKeyType.Email).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> PixKey<T>(this IRuleBuilder<T, string?> builder, PixKeyType type, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.PixKey<T>(type), message, code);

        /// <summary>Exige chave Pix válida do tipo informado.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="type">Tipo exigido; <c>{compare}</c> recebe o nome do tipo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.KeyOfType"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.KeyOfType"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="type"/> não é um valor definido.</exception>
        /// <remarks>Manual do DICT. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.PixKey).PixKey(PixKeyType.Email).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> PixKey<T>(this IRuleBuilder<T, string?> builder, PixKeyType type, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.PixKey<T>(type), message, code);

        /// <summary>Exige BR Code do Pix válido (TLV EMV, GUI br.gov.bcb.pix, campos obrigatórios e CRC16).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.BrCode"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.BrCode"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Manual de Padrões para Iniciação do Pix. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.QrCode).BrCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> BrCode<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.BrCode<T>(), message, code);

        /// <summary>Exige BR Code do Pix válido (TLV EMV, GUI br.gov.bcb.pix, campos obrigatórios e CRC16).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.BrCode"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.BrCode"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Manual de Padrões para Iniciação do Pix. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.QrCode).BrCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> BrCode<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.BrCode<T>(), message, code);

        /// <summary>Exige EndToEndId de 32 caracteres (E ou D, ISPB, data e hora UTC e 11 caracteres).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.EndToEndId"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.EndToEndId"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Manual de Padrões para Iniciação do Pix. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.EndToEndId).EndToEndId().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> EndToEndId<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.EndToEndId<T>(), message, code);

        /// <summary>Exige EndToEndId de 32 caracteres (E ou D, ISPB, data e hora UTC e 11 caracteres).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.EndToEndId"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.EndToEndId"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Manual de Padrões para Iniciação do Pix. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(payment).Field(x =&gt; x.EndToEndId).EndToEndId().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> EndToEndId<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.EndToEndId<T>(), message, code);

        /// <summary>Exige txid de QR Code estático: 1 a 25 letras ou dígitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.StaticTxId"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.StaticTxId"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Manual de Padrões para Iniciação do Pix. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(charge).Field(x =&gt; x.TxId).StaticTxId().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> StaticTxId<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.StaticTxId<T>(), message, code);

        /// <summary>Exige txid de QR Code estático: 1 a 25 letras ou dígitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.StaticTxId"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.StaticTxId"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Manual de Padrões para Iniciação do Pix. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(charge).Field(x =&gt; x.TxId).StaticTxId().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> StaticTxId<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.StaticTxId<T>(), message, code);

        /// <summary>Exige txid de cobrança dinâmica: 26 a 35 letras ou dígitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.DynamicTxId"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.DynamicTxId"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>API Pix (cob e cobv). Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(charge).Field(x =&gt; x.TxId).DynamicTxId().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> DynamicTxId<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.DynamicTxId<T>(), message, code);

        /// <summary>Exige txid de cobrança dinâmica: 26 a 35 letras ou dígitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.DynamicTxId"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.DynamicTxId"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>API Pix (cob e cobv). Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(charge).Field(x =&gt; x.TxId).DynamicTxId().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> DynamicTxId<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.DynamicTxId<T>(), message, code);

        /// <summary>Exige valor até o limite noturno quando a transação ocorre das 20h às 6h.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="moment">Data e hora local da transação.</param>
        /// <param name="limit">Limite noturno do cliente (padrão do regulamento: R$ 1.000); <c>{compare}</c> recebe o limite.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.NightLimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.NightLimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="moment"/> ou <paramref name="limit"/> é nulo.</exception>
        /// <remarks>Resolução BCB 1/2020, com a Resolução BCB 142/2021. Para o período das 22h às 6h, use <c>PixNightLimit.IsWithinLimit</c> com a hora de início.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(pix).Field(x =&gt; x.Amount).WithinNightLimit(x =&gt; x.At, _ =&gt; 1000m).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinNightLimit<T>(this IRuleBuilder<T, decimal> builder, Func<T, DateTime> moment, Func<T, decimal> limit, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.NightLimit<T>(moment, limit), message, code);

        /// <summary>Exige valor até o limite noturno quando a transação ocorre das 20h às 6h.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="moment">Data e hora local da transação.</param>
        /// <param name="limit">Limite noturno do cliente (padrão do regulamento: R$ 1.000); <c>{compare}</c> recebe o limite.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.NightLimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.NightLimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="moment"/>, <paramref name="limit"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Resolução BCB 1/2020, com a Resolução BCB 142/2021. Para o período das 22h às 6h, use <c>PixNightLimit.IsWithinLimit</c> com a hora de início.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(pix).Field(x =&gt; x.Amount).WithinNightLimit(x =&gt; x.At, _ =&gt; 1000m).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> WithinNightLimit<T>(this IRuleBuilder<T, decimal> builder, Func<T, DateTime> moment, Func<T, decimal> limit, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.NightLimit<T>(moment, limit), message, code);

        /// <summary>Exige pedido de devolução pelo MED em até 80 dias da transação.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="transactionDate">Data do Pix contestado; <c>{compare}</c> recebe o último dia do prazo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.MedDeadline"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.MedDeadline"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="transactionDate"/> é nulo.</exception>
        /// <remarks>Regulamento do Pix e Manual Operacional do DICT. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(claim).Field(x =&gt; x.RequestedAt).MedRequestInTime(x =&gt; x.TransactionDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> MedRequestInTime<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime> transactionDate, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.MedRequest<T>(transactionDate), message, code);

        /// <summary>Exige pedido de devolução pelo MED em até 80 dias da transação.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="transactionDate">Data do Pix contestado; <c>{compare}</c> recebe o último dia do prazo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.MedDeadline"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.MedDeadline"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="transactionDate"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Regulamento do Pix e Manual Operacional do DICT. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(claim).Field(x =&gt; x.RequestedAt).MedRequestInTime(x =&gt; x.TransactionDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> MedRequestInTime<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime> transactionDate, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.MedRequest<T>(transactionDate), message, code);

        /// <summary>Exige contestação da devolução em até 30 dias (devoluções até 31/08/2026) ou 80 dias (a partir de 01/09/2026).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="returnDate">Data da devolução; <c>{compare}</c> recebe o último dia do prazo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.MedContestation"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.MedContestation"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="returnDate"/> é nulo.</exception>
        /// <remarks>Instrução Normativa BCB 766 (Manual Operacional do DICT). Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(dispute).Field(x =&gt; x.ContestedAt).MedContestationInTime(x =&gt; x.ReturnDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> MedContestationInTime<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime> returnDate, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.MedContestation<T>(returnDate), message, code);

        /// <summary>Exige contestação da devolução em até 30 dias (devoluções até 31/08/2026) ou 80 dias (a partir de 01/09/2026).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="returnDate">Data da devolução; <c>{compare}</c> recebe o último dia do prazo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.MedContestation"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.MedContestation"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="returnDate"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Instrução Normativa BCB 766 (Manual Operacional do DICT). Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(dispute).Field(x =&gt; x.ContestedAt).MedContestationInTime(x =&gt; x.ReturnDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> MedContestationInTime<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime> returnDate, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.MedContestation<T>(returnDate), message, code);

        /// <summary>Exige envio da cobrança do Pix Automático entre 10 e 2 dias antes do pagamento.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="dueDate">Data do pagamento.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.AutomaticWindow"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.AutomaticWindow"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="dueDate"/> é nulo.</exception>
        /// <remarks>Resolução BCB 402/2024. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(instruction).Field(x =&gt; x.SentAt).AutomaticPixWindow(x =&gt; x.DueDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> AutomaticPixWindow<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime> dueDate, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.AutomaticWindow<T>(dueDate), message, code);

        /// <summary>Exige envio da cobrança do Pix Automático entre 10 e 2 dias antes do pagamento.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="dueDate">Data do pagamento.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.AutomaticWindow"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.AutomaticWindow"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="dueDate"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Resolução BCB 402/2024. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(instruction).Field(x =&gt; x.SentAt).AutomaticPixWindow(x =&gt; x.DueDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> AutomaticPixWindow<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime> dueDate, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.AutomaticWindow<T>(dueDate), message, code);

        /// <summary>Exige data de agendamento futura.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio que informa a data de hoje.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.Schedule"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.Schedule"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>Regulamento do Pix, Pix Agendado e Pix Agendado recorrente. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(pix).Field(x =&gt; x.ScheduledFor).ScheduledPix(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> ScheduledPix<T>(this IRuleBuilder<T, DateTime?> builder, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.ScheduledPix<T>(clock), message, code);

        /// <summary>Exige data de agendamento futura.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="clock">Relógio que informa a data de hoje.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.Schedule"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.Schedule"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Regulamento do Pix, Pix Agendado e Pix Agendado recorrente. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(pix).Field(x =&gt; x.ScheduledFor).ScheduledPix(SystemClock.Instance).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> ScheduledPix<T>(this IRuleBuilder<T, DateTime?> builder, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.ScheduledPix<T>(clock), message, code);

        /// <summary>Exige periodicidade do Pix Automático: SEMANAL, MENSAL, TRIMESTRAL, SEMESTRAL ou ANUAL.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.Recurrence"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.Recurrence"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>API Pix, recurso rec. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(recurrence).Field(x =&gt; x.Periodicity).PixRecurrence().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> PixRecurrence<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.PixRecurrence<T>(), message, code);

        /// <summary>Exige periodicidade do Pix Automático: SEMANAL, MENSAL, TRIMESTRAL, SEMESTRAL ou ANUAL.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.Recurrence"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.Recurrence"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>API Pix, recurso rec. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(recurrence).Field(x =&gt; x.Periodicity).PixRecurrence().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> PixRecurrence<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.PixRecurrence<T>(), message, code);

        /// <summary>Exige condições válidas de cobrança com vencimento (cobv); os erros detalhados vêm de <c>DueChargeTerms.Validate</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.DueCharge"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.DueCharge"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>API Pix, recurso cobv. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(charge).Field(x =&gt; x.Terms).ValidDueCharge().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DueChargeTerms?> ValidDueCharge<T>(this IRuleBuilder<T, DueChargeTerms?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, FinanceRules.DueCharge<T>(), message, code);

        /// <summary>Exige condições válidas de cobrança com vencimento (cobv); os erros detalhados vêm de <c>DueChargeTerms.Validate</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="PixErrorCodes.DueCharge"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="PixErrorCodes.DueCharge"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>API Pix, recurso cobv. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(charge).Field(x =&gt; x.Terms).ValidDueCharge().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DueChargeTerms?> ValidDueCharge<T>(this IRuleBuilder<T, DueChargeTerms?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, FinanceRules.DueCharge<T>(), message, code);
    }
}
