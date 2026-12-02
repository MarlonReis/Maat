using System.Globalization;
using System.Resources;

namespace MaatLib.Identity.Internal
{
    /// <summary>Acesso tipado às mensagens em pt-BR do arquivo <c>IdentityMessages.resx</c>.</summary>
    internal static class IdentityMessages
    {
        private static readonly ResourceManager Manager =
            new ResourceManager("MaatLib.Identity.Resources.IdentityMessages", typeof(IdentityMessages).Assembly);

        internal static string BrazilState => Get(nameof(BrazilState));

        internal static string BrazilStateIbgeCode => Get(nameof(BrazilStateIbgeCode));

        internal static string BrazilPhone => Get(nameof(BrazilPhone));

        internal static string BrazilMobilePhone => Get(nameof(BrazilMobilePhone));

        internal static string BrazilAreaCode => Get(nameof(BrazilAreaCode));

        internal static string BrazilCurrency => Get(nameof(BrazilCurrency));

        internal static string BrazilBusinessDay => Get(nameof(BrazilBusinessDay));

        internal static string BrazilTimeZone => Get(nameof(BrazilTimeZone));

        internal static string CpfStatus => Get(nameof(CpfStatus));

        internal static string CnpjInvalid => Get(nameof(CnpjInvalid));

        internal static string CnpjNumericOnly => Get(nameof(CnpjNumericOnly));

        internal static string CnpjStatus => Get(nameof(CnpjStatus));

        internal static string CnpjLegalNature => Get(nameof(CnpjLegalNature));

        internal static string CaepfInvalid => Get(nameof(CaepfInvalid));

        internal static string CnoInvalid => Get(nameof(CnoInvalid));

        internal static string CibInvalid => Get(nameof(CibInvalid));

        internal static string CnaeInvalid => Get(nameof(CnaeInvalid));

        internal static string VoterIdInvalid => Get(nameof(VoterIdInvalid));

        internal static string VoterIdZone => Get(nameof(VoterIdZone));

        internal static string VoterIdSection => Get(nameof(VoterIdSection));

        internal static string VoterIdStatus => Get(nameof(VoterIdStatus));

        internal static string VoterIdClearance => Get(nameof(VoterIdClearance));

        internal static string CepInvalid => Get(nameof(CepInvalid));

        internal static string CepStateMismatch => Get(nameof(CepStateMismatch));

        internal static string CepCityMismatch => Get(nameof(CepCityMismatch));

        internal static string IbgeCity => Get(nameof(IbgeCity));

        internal static string IbgeCityStateMismatch => Get(nameof(IbgeCityStateMismatch));

        internal static string IbgeCountry => Get(nameof(IbgeCountry));

        internal static string CnsInvalid => Get(nameof(CnsInvalid));

        internal static string GtinInvalid => Get(nameof(GtinInvalid));

        internal static string GtinNfe => Get(nameof(GtinNfe));

        internal static string GtinTaxableMismatch => Get(nameof(GtinTaxableMismatch));

        internal static string DocumentFormat => Get(nameof(DocumentFormat));

        internal static string DocumentRepeated => Get(nameof(DocumentRepeated));

        internal static string DocumentCheckDigit => Get(nameof(DocumentCheckDigit));

        internal static string CnpjNumericOnlyCreate => Get(nameof(CnpjNumericOnlyCreate));

        internal static string VoterIdStateCreate => Get(nameof(VoterIdStateCreate));

        internal static string CepRangeCreate => Get(nameof(CepRangeCreate));

        internal static string IbgeStateCreate => Get(nameof(IbgeStateCreate));

        internal static string IbgeNotFoundCreate => Get(nameof(IbgeNotFoundCreate));

        internal static string CnsTypeCreate => Get(nameof(CnsTypeCreate));

        internal static string CnsCpfMismatchCreate => Get(nameof(CnsCpfMismatchCreate));

        internal static string CnaeNotFoundCreate => Get(nameof(CnaeNotFoundCreate));

        internal static string LegalNatureNotFoundCreate => Get(nameof(LegalNatureNotFoundCreate));

        internal static string CountryNotFoundCreate => Get(nameof(CountryNotFoundCreate));

        internal static string StateNotFoundCreate => Get(nameof(StateNotFoundCreate));

        internal static string StateIbgeNotFoundCreate => Get(nameof(StateIbgeNotFoundCreate));

        internal static string PhoneCreate => Get(nameof(PhoneCreate));

        internal static string AreaCodeCreate => Get(nameof(AreaCodeCreate));

        internal static string CurrencyCreate => Get(nameof(CurrencyCreate));

        internal static string CurrencyRangeCreate => Get(nameof(CurrencyRangeCreate));

        internal static string CepStateMismatchCreate => Get(nameof(CepStateMismatchCreate));

        internal static string IbgeCityStateMismatchCreate => Get(nameof(IbgeCityStateMismatchCreate));

        internal static string TimeZoneCreate => Get(nameof(TimeZoneCreate));

        internal static string Format(string template, params object?[] arguments) =>
            string.Format(CultureInfo.InvariantCulture, template, arguments);

        private static string Get(string name) => Manager.GetString(name, CultureInfo.CurrentUICulture)!;
    }
}
