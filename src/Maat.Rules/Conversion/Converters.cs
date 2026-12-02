using System;
using System.Collections.Generic;
using System.Globalization;
using MaatLib.Rules.Internal;
using MaatLib.Rules.Numbers;
using MaatLib.Text;

namespace MaatLib.Rules.Conversion
{
    /// <summary>Conversores de texto prontos, todos com cultura ou formato explícito, para usar em <c>ConvertTo</c>.</summary>
    /// <example>
    /// <code>
    /// Maat.For(form)
    ///     .Field(x =&gt; x.Quantity).Required().ConvertTo(Converters.Int32(CultureInfo.InvariantCulture)).GreaterThan(0)
    ///     .Validate();
    /// </code>
    /// </example>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1720:Identifier contains type name", Justification = "Os nomes seguem os tipos do .NET de propósito (Int32, Guid...).")]
    public static class Converters
    {
        /// <summary>Valor lógico: <c>true</c>/<c>false</c>, <c>sim</c>/<c>não</c>, <c>S</c>/<c>N</c> e <c>1</c>/<c>0</c>, sem diferenciar maiúsculas e acentos.</summary>
        public static IValueConverter<bool> Boolean { get; } = new BooleanConverter();

        /// <summary>GUID nos formatos <c>N</c>, <c>D</c>, <c>B</c> e <c>P</c>.</summary>
        public static IValueConverter<Guid> Guid { get; } = new GuidConverter();

        /// <summary>Inteiro de 32 bits: sinal opcional e dígitos, sem espaços nem separador de milhar.</summary>
        /// <param name="culture">Cultura dos sinais positivo e negativo.</param>
        /// <returns>O conversor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="culture"/> é nulo.</exception>
        public static IValueConverter<int> Int32(CultureInfo culture) =>
            new NumberConverter<int>(culture, NumberStyles.AllowLeadingSign, nameof(System.Int32), (string text, NumberStyles styles, IFormatProvider provider, out int value) => int.TryParse(text, styles, provider, out value));

        /// <summary>Inteiro de 64 bits: sinal opcional e dígitos, sem espaços nem separador de milhar.</summary>
        /// <param name="culture">Cultura dos sinais positivo e negativo.</param>
        /// <returns>O conversor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="culture"/> é nulo.</exception>
        public static IValueConverter<long> Int64(CultureInfo culture) =>
            new NumberConverter<long>(culture, NumberStyles.AllowLeadingSign, nameof(System.Int64), (string text, NumberStyles styles, IFormatProvider provider, out long value) => long.TryParse(text, styles, provider, out value));

        /// <summary>
        /// Decimal com sinal, separador decimal e separador de milhar da cultura, como <c>1.234,56</c> em pt-BR. O agrupamento é conferido,
        /// como em <c>IsDecimal</c>: <c>1234.56</c> não converte em pt-BR.
        /// </summary>
        /// <param name="culture">Cultura dos separadores.</param>
        /// <returns>O conversor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="culture"/> é nulo.</exception>
        public static IValueConverter<decimal> Decimal(CultureInfo culture) =>
            new NumberConverter<decimal>(
                culture,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands,
                nameof(System.Decimal),
                (string text, NumberStyles styles, IFormatProvider provider, out decimal value) =>
                {
                    value = 0m;
                    return NumberText.IsDecimal(text, culture.NumberFormat) && decimal.TryParse(text, styles, provider, out value);
                });

        /// <summary>Data e hora em um dos formatos exatos, com cultura invariante, como <c>dd/MM/yyyy</c>.</summary>
        /// <param name="formats">Formatos aceitos, ao menos um. Veja <see cref="Dates.DateFormats"/>.</param>
        /// <returns>O conversor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="formats"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="formats"/> está vazio ou tem item nulo.</exception>
        public static IValueConverter<DateTime> DateTime(IEnumerable<string> formats) => new DateTimeConverter(formats);

        /// <summary>Nome de membro do enum, sem diferenciar maiúsculas e acentos. Números não são aceitos.</summary>
        /// <typeparam name="TEnum">Tipo do enum.</typeparam>
        /// <returns>O conversor.</returns>
        public static IValueConverter<TEnum> Enum<TEnum>()
            where TEnum : struct, Enum =>
            EnumConverter<TEnum>.Instance;
    }

    /// <summary>Base dos conversores: valida o texto e monta a falha padrão.</summary>
    internal abstract class ConverterBase<TTarget> : IValueConverter<TTarget>
    {
        public abstract string TargetName { get; }

        public Result<TTarget> Convert(string text) =>
            TryConvert(Guard.NotNull(text, nameof(text)), out var value)
                ? Result.Success(value)
                : Result.Failure<TTarget>(ConversionErrorCodes.Invalid, RuleMessages.Format(RuleMessages.ConversionTarget, TargetName));

        protected abstract bool TryConvert(string text, out TTarget value);
    }

    /// <summary>Conversor de valor lógico.</summary>
    internal sealed class BooleanConverter : ConverterBase<bool>
    {
        private static readonly string[] TrueValues = { "true", "sim", "s", "1" };
        private static readonly string[] FalseValues = { "false", "nao", "n", "0" };

        public override string TargetName => nameof(Boolean);

        protected override bool TryConvert(string text, out bool value)
        {
            var normalized = Normalizer.RemoveAccents(text);
            value = Contains(TrueValues, normalized);
            return value || Contains(FalseValues, normalized);
        }

        private static bool Contains(string[] values, string text)
        {
            foreach (var candidate in values)
            {
                if (string.Equals(candidate, text, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>Conversor de GUID.</summary>
    internal sealed class GuidConverter : ConverterBase<Guid>
    {
        public override string TargetName => nameof(Guid);

        protected override bool TryConvert(string text, out Guid value) =>
            Guid.TryParseExact(text, "D", out value) || Guid.TryParseExact(text, "N", out value)
            || Guid.TryParseExact(text, "B", out value) || Guid.TryParseExact(text, "P", out value);
    }

    /// <summary>Assinatura dos métodos <c>TryParse</c> numéricos da BCL.</summary>
    internal delegate bool NumberParser<TNumber>(string text, NumberStyles styles, IFormatProvider provider, out TNumber value);

    /// <summary>Conversor numérico com cultura e estilos explícitos.</summary>
    internal sealed class NumberConverter<TNumber> : ConverterBase<TNumber>
    {
        private readonly CultureInfo culture;
        private readonly NumberStyles styles;
        private readonly string targetName;
        private readonly NumberParser<TNumber> parse;

        internal NumberConverter(CultureInfo culture, NumberStyles styles, string targetName, NumberParser<TNumber> parse)
        {
            this.culture = Guard.NotNull(culture, nameof(culture));
            this.styles = styles;
            this.targetName = targetName;
            this.parse = parse;
        }

        public override string TargetName => targetName;

        protected override bool TryConvert(string text, out TNumber value) => parse(text, styles, culture, out value);
    }

    /// <summary>Conversor de data e hora com formatos exatos.</summary>
    internal sealed class DateTimeConverter : ConverterBase<DateTime>
    {
        private readonly string[] formats;

        internal DateTimeConverter(IEnumerable<string> formats) => this.formats = Lists.NotEmpty(formats, nameof(formats));

        public override string TargetName => nameof(DateTime);

        protected override bool TryConvert(string text, out DateTime value) =>
            DateTime.TryParseExact(text, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out value);
    }

    /// <summary>Conversor de nome de enum.</summary>
    internal sealed class EnumConverter<TEnum> : ConverterBase<TEnum>
        where TEnum : struct, Enum
    {
        internal static EnumConverter<TEnum> Instance { get; } = new EnumConverter<TEnum>();

        public override string TargetName => typeof(TEnum).Name;

        protected override bool TryConvert(string text, out TEnum value)
        {
            var normalized = Normalizer.RemoveAccents(text);
            foreach (var candidate in EnumValues<TEnum>.All)
            {
                if (string.Equals(Normalizer.RemoveAccents(candidate.ToString()), normalized, StringComparison.OrdinalIgnoreCase))
                {
                    value = candidate;
                    return true;
                }
            }

            value = default;
            return false;
        }
    }
}
