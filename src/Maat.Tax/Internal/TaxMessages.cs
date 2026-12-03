using System.Globalization;
using System.Resources;

namespace MaatLib.Tax.Internal
{
    /// <summary>Acesso tipado às mensagens em pt-BR do arquivo <c>TaxMessages.resx</c>.</summary>
    internal static class TaxMessages
    {
        private static readonly ResourceManager Manager =
            new ResourceManager("MaatLib.Tax.Resources.TaxMessages", typeof(TaxMessages).Assembly);

        internal static string StateRegistrationInvalid => Get(nameof(StateRegistrationInvalid));

        internal static string StateRegistrationOrExemptInvalid => Get(nameof(StateRegistrationOrExemptInvalid));

        internal static string StateRegistrationIndicator => Get(nameof(StateRegistrationIndicator));

        internal static string StateRegistrationNotEnabled => Get(nameof(StateRegistrationNotEnabled));

        internal static string IcmsCstInvalid => Get(nameof(IcmsCstInvalid));

        internal static string CsosnInvalid => Get(nameof(CsosnInvalid));

        internal static string IcmsOriginInvalid => Get(nameof(IcmsOriginInvalid));

        internal static string IcmsRegimeMismatch => Get(nameof(IcmsRegimeMismatch));

        internal static string InterstateRateInvalid => Get(nameof(InterstateRateInvalid));

        internal static string BenefitCodeInvalid => Get(nameof(BenefitCodeInvalid));

        internal static string CfopInvalid => Get(nameof(CfopInvalid));

        internal static string CfopDestination => Get(nameof(CfopDestination));

        internal static string CestInvalid => Get(nameof(CestInvalid));

        internal static string CestNcmMismatch => Get(nameof(CestNcmMismatch));

        internal static string FciInvalid => Get(nameof(FciInvalid));

        internal static string FciRequired => Get(nameof(FciRequired));

        internal static string AdjustmentCodeInvalid => Get(nameof(AdjustmentCodeInvalid));

        internal static string NcmInvalid => Get(nameof(NcmInvalid));

        internal static string ExTipiInvalid => Get(nameof(ExTipiInvalid));

        internal static string IpiCstInvalid => Get(nameof(IpiCstInvalid));

        internal static string IpiLegalFrameworkInvalid => Get(nameof(IpiLegalFrameworkInvalid));

        internal static string IpiFrameworkMismatch => Get(nameof(IpiFrameworkMismatch));

        internal static string PisCofinsCstInvalid => Get(nameof(PisCofinsCstInvalid));

        internal static string NatureOfRevenueInvalid => Get(nameof(NatureOfRevenueInvalid));

        internal static string DarfCodeInvalid => Get(nameof(DarfCodeInvalid));

        internal static string DarfMinimum => Get(nameof(DarfMinimum));

        internal static string RegimeRevenue => Get(nameof(RegimeRevenue));

        internal static string SimplesLimit => Get(nameof(SimplesLimit));

        internal static string SimplesSublimit => Get(nameof(SimplesSublimit));

        internal static string MeiLimit => Get(nameof(MeiLimit));

        internal static string SimplesImpedingActivity => Get(nameof(SimplesImpedingActivity));

        internal static string CsosnCredit => Get(nameof(CsosnCredit));

        internal static string FactorRMismatch => Get(nameof(FactorRMismatch));

        internal static string PgdasDeadline => Get(nameof(PgdasDeadline));

        internal static string DebtInscriptionInvalid => Get(nameof(DebtInscriptionInvalid));

        internal static string CertificateInvalid => Get(nameof(CertificateInvalid));

        internal static string TaxStatusIrregular => Get(nameof(TaxStatusIrregular));

        internal static string EnrolledDebts => Get(nameof(EnrolledDebts));

        internal static string IbsCbsCstInvalid => Get(nameof(IbsCbsCstInvalid));

        internal static string ClassTribInvalid => Get(nameof(ClassTribInvalid));

        internal static string ClassTribMismatch => Get(nameof(ClassTribMismatch));

        internal static string ClassTribDocument => Get(nameof(ClassTribDocument));

        internal static string LegalRate => Get(nameof(LegalRate));

        internal static string ReductionMismatch => Get(nameof(ReductionMismatch));

        internal static string SelectiveTaxRequired => Get(nameof(SelectiveTaxRequired));

        internal static string AmountMismatch => Get(nameof(AmountMismatch));

        internal static string GroupMismatch => Get(nameof(GroupMismatch));

        internal static string DocumentFormat => Get(nameof(DocumentFormat));

        internal static string DocumentNotFound => Get(nameof(DocumentNotFound));

        internal static string AmountInvalid => Get(nameof(AmountInvalid));

        internal static string NotInForceCreate => Get(nameof(NotInForceCreate));

        internal static string StateRegistrationFormatCreate => Get(nameof(StateRegistrationFormatCreate));

        internal static string StateRegistrationPrefixCreate => Get(nameof(StateRegistrationPrefixCreate));

        internal static string StateRegistrationCheckDigitCreate => Get(nameof(StateRegistrationCheckDigitCreate));

        internal static string StateRegistrationStateCreate => Get(nameof(StateRegistrationStateCreate));

        internal static string IcmsInterstateCreate => Get(nameof(IcmsInterstateCreate));

        internal static string IcmsInternalOperationCreate => Get(nameof(IcmsInternalOperationCreate));

        internal static string ExTipiNotFoundCreate => Get(nameof(ExTipiNotFoundCreate));

        internal static string NatureOfRevenueNotFoundCreate => Get(nameof(NatureOfRevenueNotFoundCreate));

        internal static string InternalRateNotFoundCreate => Get(nameof(InternalRateNotFoundCreate));

        internal static string AgreementNotFoundCreate => Get(nameof(AgreementNotFoundCreate));

        internal static string SimplesNacionalLimitCreate => Get(nameof(SimplesNacionalLimitCreate));

        internal static string CertificateCreate => Get(nameof(CertificateCreate));

        internal static string InstallmentsCountCreate => Get(nameof(InstallmentsCountCreate));

        internal static string InstallmentsMinimumCreate => Get(nameof(InstallmentsMinimumCreate));

        internal static string MonthsOutOfRange => Get(nameof(MonthsOutOfRange));

        internal static string Format(string template, params object?[] arguments) =>
            string.Format(CultureInfo.InvariantCulture, template, arguments);

        private static string Get(string name) => Manager.GetString(name, CultureInfo.CurrentUICulture)!;
    }
}
