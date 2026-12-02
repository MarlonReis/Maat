using System.Globalization;
using System.Resources;

namespace MaatLib.Internal
{
    /// <summary>Acesso tipado às mensagens em pt-BR do arquivo <c>CoreMessages.resx</c>.</summary>
    internal static class CoreMessages
    {
        private static readonly ResourceManager Manager =
            new ResourceManager("MaatLib.Resources.CoreMessages", typeof(CoreMessages).Assembly);

        internal static string ResultUninitialized => Get(nameof(ResultUninitialized));

        internal static string ResultHasNoValue => Get(nameof(ResultHasNoValue));

        internal static string ResultHasNoErrors => Get(nameof(ResultHasNoErrors));

        internal static string ErrorCollectionEmpty => Get(nameof(ErrorCollectionEmpty));

        internal static string CollectionNullItem => Get(nameof(CollectionNullItem));

        internal static string ErrorCodeRequired => Get(nameof(ErrorCodeRequired));

        internal static string InvalidFieldSelector => Get(nameof(InvalidFieldSelector));

        internal static string NoRuleToConfigure => Get(nameof(NoRuleToConfigure));

        internal static string AsyncRuleRequiresValidateAsync => Get(nameof(AsyncRuleRequiresValidateAsync));

        internal static string PredicateFailed => Get(nameof(PredicateFailed));

        internal static string AlgorithmEmptyInput => Get(nameof(AlgorithmEmptyInput));

        internal static string AlgorithmNonDigit => Get(nameof(AlgorithmNonDigit));

        internal static string WeightMustBePositive => Get(nameof(WeightMustBePositive));

        internal static string WeightRangeInvalid => Get(nameof(WeightRangeInvalid));

        internal static string WeightsEmpty => Get(nameof(WeightsEmpty));

        internal static string MaskMismatch => Get(nameof(MaskMismatch));

        internal static string KeepCountNegative => Get(nameof(KeepCountNegative));

        internal static string ValidityEndBeforeStart => Get(nameof(ValidityEndBeforeStart));

        internal static string ValidityOverlap => Get(nameof(ValidityOverlap));

        internal static string ValidityNotFound => Get(nameof(ValidityNotFound));

        internal static string TableKeyNotFound => Get(nameof(TableKeyNotFound));

        internal static string CsvResourceNotFound => Get(nameof(CsvResourceNotFound));

        internal static string CsvMissingHeader => Get(nameof(CsvMissingHeader));

        internal static string CsvColumnCount => Get(nameof(CsvColumnCount));

        internal static string CsvUnterminatedQuote => Get(nameof(CsvUnterminatedQuote));

        internal static string XmlSchemaResourceNotFound => Get(nameof(XmlSchemaResourceNotFound));

        internal static string XmlSchemaViolation => Get(nameof(XmlSchemaViolation));

        internal static string XmlMalformed => Get(nameof(XmlMalformed));

        internal static string ResourceNamesEmpty => Get(nameof(ResourceNamesEmpty));

        internal static string Required => Get(nameof(Required));

        internal static string NotNull => Get(nameof(NotNull));

        internal static string Null => Get(nameof(Null));

        internal static string NotEmpty => Get(nameof(NotEmpty));

        internal static string Empty => Get(nameof(Empty));

        internal static string Number => Get(nameof(Number));

        internal static string GreaterThan => Get(nameof(GreaterThan));

        internal static string GreaterThanOrEqual => Get(nameof(GreaterThanOrEqual));

        internal static string LessThan => Get(nameof(LessThan));

        internal static string LessThanOrEqual => Get(nameof(LessThanOrEqual));

        internal static string Equal => Get(nameof(Equal));

        internal static string NotEqual => Get(nameof(NotEqual));

        internal static string Between => Get(nameof(Between));

        internal static string Positive => Get(nameof(Positive));

        internal static string PositiveOrZero => Get(nameof(PositiveOrZero));

        internal static string Negative => Get(nameof(Negative));

        internal static string Length => Get(nameof(Length));

        internal static string ExactLength => Get(nameof(ExactLength));

        internal static string MinLength => Get(nameof(MinLength));

        internal static string MaxLength => Get(nameof(MaxLength));

        internal static string Email => Get(nameof(Email));

        internal static string Matches => Get(nameof(Matches));

        internal static string Cpf => Get(nameof(Cpf));

        internal static string Cnpj => Get(nameof(Cnpj));

        internal static string MaxBelowMin => Get(nameof(MaxBelowMin));

        internal static string LengthNegative => Get(nameof(LengthNegative));

        internal static string Format(string template, params object?[] arguments) =>
            string.Format(CultureInfo.InvariantCulture, template, arguments);

        private static string Get(string name) => Manager.GetString(name, CultureInfo.CurrentUICulture)!;
    }
}
