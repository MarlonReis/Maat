using System.Globalization;
using System.Resources;

namespace MaatLib.Finance.Internal
{
    /// <summary>Acesso tipado às mensagens em pt-BR do arquivo <c>FinanceMessages.resx</c>.</summary>
    internal static class FinanceMessages
    {
        private static readonly ResourceManager Manager =
            new ResourceManager("MaatLib.Finance.Resources.FinanceMessages", typeof(FinanceMessages).Assembly);

        internal static string DocumentFormat => Get(nameof(DocumentFormat));

        internal static string DocumentCheckDigit => Get(nameof(DocumentCheckDigit));

        internal static string DocumentNotFound => Get(nameof(DocumentNotFound));

        internal static string AmountInvalid => Get(nameof(AmountInvalid));

        internal static string CetMissingCreate => Get(nameof(CetMissingCreate));

        internal static string CetFlowsCreate => Get(nameof(CetFlowsCreate));

        internal static string CetMismatchCreate => Get(nameof(CetMismatchCreate));

        internal static string PixKeyTypeCreate => Get(nameof(PixKeyTypeCreate));

        internal static string PixKeyInvalidCreate => Get(nameof(PixKeyInvalidCreate));

        internal static string BrCodeCrcCreate => Get(nameof(BrCodeCrcCreate));

        internal static string BrCodeFormatCreate => Get(nameof(BrCodeFormatCreate));

        internal static string BrCodeGuiCreate => Get(nameof(BrCodeGuiCreate));

        internal static string BrCodeKeyCreate => Get(nameof(BrCodeKeyCreate));

        internal static string BrCodeFieldCreate => Get(nameof(BrCodeFieldCreate));

        internal static string DueChargeAmountCreate => Get(nameof(DueChargeAmountCreate));

        internal static string DueChargeValidityCreate => Get(nameof(DueChargeValidityCreate));

        internal static string DueChargePenaltyCreate => Get(nameof(DueChargePenaltyCreate));

        internal static string DueChargeInterestCreate => Get(nameof(DueChargeInterestCreate));

        internal static string DueChargeAbatementCreate => Get(nameof(DueChargeAbatementCreate));

        internal static string DueChargeDiscountCreate => Get(nameof(DueChargeDiscountCreate));

        internal static string ConsentPermissionsCreate => Get(nameof(ConsentPermissionsCreate));

        internal static string PaymentInstrumentCreate => Get(nameof(PaymentInstrumentCreate));

        internal static string PaymentProxyCreate => Get(nameof(PaymentProxyCreate));

        internal static string PaymentQrCodeCreate => Get(nameof(PaymentQrCodeCreate));

        internal static string PaymentEnrollmentCreate => Get(nameof(PaymentEnrollmentCreate));

        internal static string PaymentRecurringCreate => Get(nameof(PaymentRecurringCreate));

        internal static string DueDateFactorCreate => Get(nameof(DueDateFactorCreate));

        internal static string CnabLengthCreate => Get(nameof(CnabLengthCreate));

        internal static string CnabRecordCreate => Get(nameof(CnabRecordCreate));

        internal static string CnabNumericCreate => Get(nameof(CnabNumericCreate));

        internal static string CnabOrderCreate => Get(nameof(CnabOrderCreate));

        internal static string CnabSequenceCreate => Get(nameof(CnabSequenceCreate));

        internal static string CnabCountCreate => Get(nameof(CnabCountCreate));

        internal static string CnabEmptyCreate => Get(nameof(CnabEmptyCreate));

        internal static string CompeInvalid => Get(nameof(CompeInvalid));

        internal static string IspbInvalid => Get(nameof(IspbInvalid));

        internal static string AccountInvalid => Get(nameof(AccountInvalid));

        internal static string AccountTypeInvalid => Get(nameof(AccountTypeInvalid));

        internal static string ReferenceIndexInvalid => Get(nameof(ReferenceIndexInvalid));

        internal static string FxPurposeInvalid => Get(nameof(FxPurposeInvalid));

        internal static string InformalExchange => Get(nameof(InformalExchange));

        internal static string CashDeclaration => Get(nameof(CashDeclaration));

        internal static string CetInvalid => Get(nameof(CetInvalid));

        internal static string OverdraftRate => Get(nameof(OverdraftRate));

        internal static string RevolvingCharges => Get(nameof(RevolvingCharges));

        internal static string CreditStage => Get(nameof(CreditStage));

        internal static string ExpectedLoss => Get(nameof(ExpectedLoss));

        internal static string ConsignedMargin => Get(nameof(ConsignedMargin));

        internal static string CorrespondentFee => Get(nameof(CorrespondentFee));

        internal static string PixKeyInvalid => Get(nameof(PixKeyInvalid));

        internal static string PixKeyOfType => Get(nameof(PixKeyOfType));

        internal static string BrCodeInvalid => Get(nameof(BrCodeInvalid));

        internal static string EndToEndIdInvalid => Get(nameof(EndToEndIdInvalid));

        internal static string StaticTxId => Get(nameof(StaticTxId));

        internal static string DynamicTxId => Get(nameof(DynamicTxId));

        internal static string NightLimit => Get(nameof(NightLimit));

        internal static string MedDeadline => Get(nameof(MedDeadline));

        internal static string MedContestation => Get(nameof(MedContestation));

        internal static string AutomaticWindow => Get(nameof(AutomaticWindow));

        internal static string Schedule => Get(nameof(Schedule));

        internal static string RecurrenceInvalid => Get(nameof(RecurrenceInvalid));

        internal static string DueChargeInvalid => Get(nameof(DueChargeInvalid));

        internal static string ConsentExpiration => Get(nameof(ConsentExpiration));

        internal static string ConsentStatusInvalid => Get(nameof(ConsentStatusInvalid));

        internal static string ConsentTransition => Get(nameof(ConsentTransition));

        internal static string ConsentPermissionsInvalid => Get(nameof(ConsentPermissionsInvalid));

        internal static string SigningAlgorithm => Get(nameof(SigningAlgorithm));

        internal static string TlsVersion => Get(nameof(TlsVersion));

        internal static string CertificateBinding => Get(nameof(CertificateBinding));

        internal static string PaymentInvalid => Get(nameof(PaymentInvalid));

        internal static string Participant => Get(nameof(Participant));

        internal static string Schema => Get(nameof(Schema));

        internal static string BoletoBarcode => Get(nameof(BoletoBarcode));

        internal static string BoletoLine => Get(nameof(BoletoLine));

        internal static string CollectionCode => Get(nameof(CollectionCode));

        internal static string CnabOccurrence => Get(nameof(CnabOccurrence));

        internal static string Format(string template, params object?[] arguments) =>
            string.Format(CultureInfo.GetCultureInfo("pt-BR"), template, arguments);

        private static string Get(string name) => Manager.GetString(name, CultureInfo.CurrentUICulture)!;
    }
}
