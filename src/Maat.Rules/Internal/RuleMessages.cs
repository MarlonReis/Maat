using System.Globalization;
using System.Resources;

namespace MaatLib.Rules.Internal
{
    /// <summary>Acesso tipado às mensagens em pt-BR do arquivo <c>RuleMessages.resx</c>.</summary>
    internal static class RuleMessages
    {
        private static readonly ResourceManager Manager =
            new ResourceManager("MaatLib.Rules.Resources.RuleMessages", typeof(RuleMessages).Assembly);

        internal static string PresenceNotDefault => Get(nameof(PresenceNotDefault));

        internal static string PresenceHasValue => Get(nameof(PresenceHasValue));

        internal static string StringByteLength => Get(nameof(StringByteLength));

        internal static string StringStartsWith => Get(nameof(StringStartsWith));

        internal static string StringEndsWith => Get(nameof(StringEndsWith));

        internal static string StringContains => Get(nameof(StringContains));

        internal static string StringNotContains => Get(nameof(StringNotContains));

        internal static string StringDigits => Get(nameof(StringDigits));

        internal static string StringLetters => Get(nameof(StringLetters));

        internal static string StringAlphanumeric => Get(nameof(StringAlphanumeric));

        internal static string StringAscii => Get(nameof(StringAscii));

        internal static string StringNoAccents => Get(nameof(StringNoAccents));

        internal static string StringUpperCase => Get(nameof(StringUpperCase));

        internal static string StringLowerCase => Get(nameof(StringLowerCase));

        internal static string StringTrimmed => Get(nameof(StringTrimmed));

        internal static string StringNoControlChars => Get(nameof(StringNoControlChars));

        internal static string StringAllowedChars => Get(nameof(StringAllowedChars));

        internal static string StringEqualIgnoringCaseAndAccents => Get(nameof(StringEqualIgnoringCaseAndAccents));

        internal static string NumberIsInteger => Get(nameof(NumberIsInteger));

        internal static string NumberIsDecimal => Get(nameof(NumberIsDecimal));

        internal static string NumberZero => Get(nameof(NumberZero));

        internal static string NumberNotZero => Get(nameof(NumberNotZero));

        internal static string NumberMultipleOf => Get(nameof(NumberMultipleOf));

        internal static string NumberEven => Get(nameof(NumberEven));

        internal static string NumberOdd => Get(nameof(NumberOdd));

        internal static string NumberMaxDecimalPlaces => Get(nameof(NumberMaxDecimalPlaces));

        internal static string NumberPrecisionScale => Get(nameof(NumberPrecisionScale));

        internal static string NumberFinite => Get(nameof(NumberFinite));

        internal static string NumberPercentage => Get(nameof(NumberPercentage));

        internal static string NumberFitsIn => Get(nameof(NumberFitsIn));

        internal static string ComparisonExclusiveBetween => Get(nameof(ComparisonExclusiveBetween));

        internal static string ComparisonIn => Get(nameof(ComparisonIn));

        internal static string ComparisonNotIn => Get(nameof(ComparisonNotIn));

        internal static string ComparisonEqualTo => Get(nameof(ComparisonEqualTo));

        internal static string DateDate => Get(nameof(DateDate));

        internal static string DateInPast => Get(nameof(DateInPast));

        internal static string DateInFuture => Get(nameof(DateInFuture));

        internal static string DateToday => Get(nameof(DateToday));

        internal static string DateNotInFuture => Get(nameof(DateNotInFuture));

        internal static string DateAfter => Get(nameof(DateAfter));

        internal static string DateBefore => Get(nameof(DateBefore));

        internal static string DateBetween => Get(nameof(DateBetween));

        internal static string DateMinAge => Get(nameof(DateMinAge));

        internal static string DateMaxAge => Get(nameof(DateMaxAge));

        internal static string DateYearMonth => Get(nameof(DateYearMonth));

        internal static string DateTime => Get(nameof(DateTime));

        internal static string DateDayOfWeek => Get(nameof(DateDayOfWeek));

        internal static string DateNotWeekend => Get(nameof(DateNotWeekend));

        internal static string DateSqlDateTimeRange => Get(nameof(DateSqlDateTimeRange));

        internal static string CollectionCount => Get(nameof(CollectionCount));

        internal static string CollectionMinCount => Get(nameof(CollectionMinCount));

        internal static string CollectionMaxCount => Get(nameof(CollectionMaxCount));

        internal static string CollectionNoNullItems => Get(nameof(CollectionNoNullItems));

        internal static string CollectionUnique => Get(nameof(CollectionUnique));

        internal static string CollectionContainsItem => Get(nameof(CollectionContainsItem));

        internal static string CollectionNotContainsItem => Get(nameof(CollectionNotContainsItem));

        internal static string CollectionAll => Get(nameof(CollectionAll));

        internal static string CollectionAny => Get(nameof(CollectionAny));

        internal static string CollectionNone => Get(nameof(CollectionNone));

        internal static string CollectionOrdered => Get(nameof(CollectionOrdered));

        internal static string FormatUrl => Get(nameof(FormatUrl));

        internal static string FormatIsGuid => Get(nameof(FormatIsGuid));

        internal static string FormatIpAddress => Get(nameof(FormatIpAddress));

        internal static string FormatIpV4 => Get(nameof(FormatIpV4));

        internal static string FormatIpV6 => Get(nameof(FormatIpV6));

        internal static string FormatCidr => Get(nameof(FormatCidr));

        internal static string FormatHex => Get(nameof(FormatHex));

        internal static string FormatBase64 => Get(nameof(FormatBase64));

        internal static string FormatBase64Url => Get(nameof(FormatBase64Url));

        internal static string FormatPhoneE164 => Get(nameof(FormatPhoneE164));

        internal static string FormatSlug => Get(nameof(FormatSlug));

        internal static string FormatHexColor => Get(nameof(FormatHexColor));

        internal static string FormatMacAddress => Get(nameof(FormatMacAddress));

        internal static string FormatSemVer => Get(nameof(FormatSemVer));

        internal static string FormatWellFormedXml => Get(nameof(FormatWellFormedXml));

        internal static string EnumInEnum => Get(nameof(EnumInEnum));

        internal static string EnumValidFlags => Get(nameof(EnumValidFlags));

        internal static string EnumEnumName => Get(nameof(EnumEnumName));

        internal static string EnumInTable => Get(nameof(EnumInTable));

        internal static string ConversionBoolean => Get(nameof(ConversionBoolean));

        internal static string ConversionInvalid => Get(nameof(ConversionInvalid));

        internal static string SecurityStrongPassword => Get(nameof(SecurityStrongPassword));

        internal static string SecurityNoHtml => Get(nameof(SecurityNoHtml));

        internal static string SecurityNoScript => Get(nameof(SecurityNoScript));

        internal static string SecurityNoInvisibleChars => Get(nameof(SecurityNoInvisibleChars));

        internal static string SecuritySafeFileName => Get(nameof(SecuritySafeFileName));

        internal static string SecurityFileSignature => Get(nameof(SecurityFileSignature));

        internal static string SecurityMaxSize => Get(nameof(SecurityMaxSize));

        internal static string CompositionNot => Get(nameof(CompositionNot));

        internal static string CompositionOr => Get(nameof(CompositionOr));

        internal static string CoreNotEmpty => Get(nameof(CoreNotEmpty));

        internal static string CoreEmpty => Get(nameof(CoreEmpty));

        internal static string CoreEqual => Get(nameof(CoreEqual));

        internal static string CoreNotEqual => Get(nameof(CoreNotEqual));

        internal static string CoreGreaterThan => Get(nameof(CoreGreaterThan));

        internal static string CoreGreaterThanOrEqual => Get(nameof(CoreGreaterThanOrEqual));

        internal static string CoreLessThan => Get(nameof(CoreLessThan));

        internal static string CoreLessThanOrEqual => Get(nameof(CoreLessThanOrEqual));

        internal static string CoreMatches => Get(nameof(CoreMatches));

        internal static string CorePredicate => Get(nameof(CorePredicate));

        internal static string PasswordTooShort => Get(nameof(PasswordTooShort));

        internal static string PasswordMissingUpper => Get(nameof(PasswordMissingUpper));

        internal static string PasswordMissingLower => Get(nameof(PasswordMissingLower));

        internal static string PasswordMissingDigit => Get(nameof(PasswordMissingDigit));

        internal static string PasswordMissingSymbol => Get(nameof(PasswordMissingSymbol));

        internal static string PasswordSequence => Get(nameof(PasswordSequence));

        internal static string PasswordContainsUser => Get(nameof(PasswordContainsUser));

        internal static string Ascending => Get(nameof(Ascending));

        internal static string Descending => Get(nameof(Descending));

        internal static string NegativeArgument => Get(nameof(NegativeArgument));

        internal static string MaxBelowMin => Get(nameof(MaxBelowMin));

        internal static string EmptyList => Get(nameof(EmptyList));

        internal static string NullItem => Get(nameof(NullItem));

        internal static string PositiveArgument => Get(nameof(PositiveArgument));

        internal static string RegexWithoutTimeout => Get(nameof(RegexWithoutTimeout));

        internal static string ConversionTarget => Get(nameof(ConversionTarget));

        internal static string InvalidMemberSelector => Get(nameof(InvalidMemberSelector));

        internal static string UndefinedEnumValue => Get(nameof(UndefinedEnumValue));

        internal static string UnsupportedInComposition => Get(nameof(UnsupportedInComposition));

        internal static string ScaleAbovePrecision => Get(nameof(ScaleAbovePrecision));

        internal static string Format(string template, object? argument) =>
            string.Format(CultureInfo.InvariantCulture, template, argument);

        private static string Get(string name) => Manager.GetString(name, CultureInfo.CurrentUICulture)!;
    }
}
