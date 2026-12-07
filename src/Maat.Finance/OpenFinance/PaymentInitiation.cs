using System;
using System.Collections.Generic;
using MaatLib.Finance.Internal;
using MaatLib.Finance.Pix;

namespace MaatLib.Finance.OpenFinance
{
    /// <summary>Forma de iniciação do Pix no Open Finance (<c>localInstrument</c>).</summary>
    /// <remarks>Especificação da API de pagamentos (v4): MANU, DICT, QRDN, QRES e INIC.</remarks>
    public enum LocalInstrument
    {
        /// <summary><c>MANU</c>: inserção manual dos dados da conta do recebedor.</summary>
        Manual = 0,

        /// <summary><c>DICT</c>: chave Pix.</summary>
        Dict = 1,

        /// <summary><c>QRDN</c>: QR Code dinâmico.</summary>
        DynamicQrCode = 2,

        /// <summary><c>QRES</c>: QR Code estático.</summary>
        StaticQrCode = 3,

        /// <summary><c>INIC</c>: iniciado pelo recebedor, com chave.</summary>
        ReceiverInitiated = 4,
    }

    /// <summary>Pedido de iniciação de pagamento Pix pelo Open Finance, inclusive Pix Automático e jornada sem redirecionamento.</summary>
    /// <remarks>
    /// Resolução Conjunta 1/2020 e especificação da API de pagamentos v4: MANU não leva chave nem QR Code; DICT e INIC levam chave (<c>proxy</c>)
    /// válida e nenhum QR Code; QRES e QRDN levam chave e QR Code, e no QRES a chave é a do QR Code. O Pix Automático exige o consentimento
    /// recorrente (<c>recurringConsentId</c>) e a jornada sem redirecionamento exige o vínculo de dispositivo (<c>enrollmentId</c>).
    /// </remarks>
    /// <example>
    /// <code>
    /// var payment = new PaymentInitiation(LocalInstrument.Dict, proxy: "+5511912345678");
    /// Result&lt;PaymentInitiation&gt; checkedPayment = payment.Validate();
    /// </code>
    /// </example>
    public sealed class PaymentInitiation
    {
        /// <summary>Cria o pedido.</summary>
        /// <param name="instrument">Forma de iniciação.</param>
        /// <param name="proxy">Chave Pix do recebedor.</param>
        /// <param name="qrCode">Payload do QR Code.</param>
        /// <param name="enrollmentId">Vínculo de dispositivo, na jornada sem redirecionamento.</param>
        /// <param name="recurringConsentId">Consentimento recorrente, no Pix Automático.</param>
        /// <param name="withoutRedirect">Indica a jornada sem redirecionamento.</param>
        /// <param name="automatic">Indica Pix Automático.</param>
        public PaymentInitiation(
            LocalInstrument instrument,
            string? proxy = null,
            string? qrCode = null,
            string? enrollmentId = null,
            string? recurringConsentId = null,
            bool withoutRedirect = false,
            bool automatic = false)
        {
            Instrument = instrument;
            Proxy = proxy;
            QrCode = qrCode;
            EnrollmentId = enrollmentId;
            RecurringConsentId = recurringConsentId;
            WithoutRedirect = withoutRedirect;
            Automatic = automatic;
        }

        /// <summary>Forma de iniciação.</summary>
        public LocalInstrument Instrument { get; }

        /// <summary>Chave Pix do recebedor.</summary>
        public string? Proxy { get; }

        /// <summary>Payload do QR Code.</summary>
        public string? QrCode { get; }

        /// <summary>Vínculo de dispositivo.</summary>
        public string? EnrollmentId { get; }

        /// <summary>Consentimento recorrente.</summary>
        public string? RecurringConsentId { get; }

        /// <summary>Indica a jornada sem redirecionamento.</summary>
        public bool WithoutRedirect { get; }

        /// <summary>Indica Pix Automático.</summary>
        public bool Automatic { get; }

        /// <summary>Valida o pedido, acumulando os erros.</summary>
        /// <returns>
        /// Sucesso com o pedido; ou falhas <see cref="OpenFinanceErrorCodes.PaymentInstrument"/>, <see cref="OpenFinanceErrorCodes.PaymentProxy"/>,
        /// <see cref="OpenFinanceErrorCodes.PaymentQrCode"/>, <see cref="OpenFinanceErrorCodes.PaymentEnrollment"/> e <see cref="OpenFinanceErrorCodes.PaymentRecurring"/>.
        /// </returns>
        /// <remarks>Especificação da API de pagamentos v4, regras de <c>localInstrument</c>.</remarks>
        public Result<PaymentInitiation> Validate()
        {
            var errors = new List<Error>();
            if (Instrument < LocalInstrument.Manual || Instrument > LocalInstrument.ReceiverInitiated)
            {
                errors.Add(new Error(OpenFinanceErrorCodes.PaymentInstrument, FinanceMessages.PaymentInstrumentCreate));
            }
            else
            {
                CheckProxyAndQrCode(errors);
            }

            if (WithoutRedirect && string.IsNullOrEmpty(EnrollmentId))
            {
                errors.Add(new Error(OpenFinanceErrorCodes.PaymentEnrollment, FinanceMessages.PaymentEnrollmentCreate));
            }

            if (Automatic && string.IsNullOrEmpty(RecurringConsentId))
            {
                errors.Add(new Error(OpenFinanceErrorCodes.PaymentRecurring, FinanceMessages.PaymentRecurringCreate));
            }

            return errors.Count == 0 ? Result.Success(this) : Result.Failure<PaymentInitiation>(new ErrorCollection(errors));
        }

        private void CheckProxyAndQrCode(List<Error> errors)
        {
            var manual = Instrument == LocalInstrument.Manual;
            var needsQrCode = Instrument == LocalInstrument.DynamicQrCode || Instrument == LocalInstrument.StaticQrCode;
            if (manual ? Proxy is object : !PixKey.IsValid(Proxy))
            {
                errors.Add(new Error(OpenFinanceErrorCodes.PaymentProxy, FinanceMessages.PaymentProxyCreate));
            }

            if (needsQrCode ? !IsQrCodeConsistent() : QrCode is object)
            {
                errors.Add(new Error(OpenFinanceErrorCodes.PaymentQrCode, FinanceMessages.PaymentQrCodeCreate));
            }
        }

        private bool IsQrCodeConsistent() =>
            BrCode.Parse(QrCode).Match(
                code => Instrument == LocalInstrument.DynamicQrCode ? code.IsDynamic : !code.IsDynamic && string.Equals(Normalize(code.Key), Normalize(Proxy), StringComparison.Ordinal),
                _ => false);

        private static string? Normalize(string? key) => PixKey.Create(key).Match<string?>(found => found.Value, _ => null);
    }
}
