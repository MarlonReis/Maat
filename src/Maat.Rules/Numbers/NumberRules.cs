using System;
using System.Globalization;
using MaatLib.Fluent;
using MaatLib.Rules.Internal;
using MaatLib.Rules.Strings;

namespace MaatLib.Rules.Numbers
{
    /// <summary>Exige texto com número inteiro na cultura informada: sinal opcional e dígitos, sem separadores.</summary>
    internal sealed class IsIntegerRule<T> : Rule<T, string?>
    {
        private readonly NumberFormatInfo format;

        internal IsIntegerRule(CultureInfo culture) => format = Guard.NotNull(culture, nameof(culture)).NumberFormat;

        public override string Code => NumberErrorCodes.IsInteger;

        public override string DefaultMessage => RuleMessages.NumberIsInteger;

        protected override bool IsValid(T instance, string? value) => NumberText.IsDigits(NumberText.WithoutSign(value!, format));
    }

    /// <summary>Exige texto com número decimal na cultura informada: sinal opcional, milhares agrupados de três em três e casas decimais opcionais.</summary>
    /// <remarks>
    /// O agrupamento é conferido: em pt-BR, <c>1.234,56</c> vale e <c>1234.56</c> não, ao contrário do <c>decimal.TryParse</c>, que aceitaria
    /// o ponto em qualquer posição e leria 123456.
    /// </remarks>
    internal sealed class IsDecimalRule<T> : Rule<T, string?>
    {
        private readonly NumberFormatInfo format;

        internal IsDecimalRule(CultureInfo culture) => format = Guard.NotNull(culture, nameof(culture)).NumberFormat;

        public override string Code => NumberErrorCodes.IsDecimal;

        public override string DefaultMessage => RuleMessages.NumberIsDecimal;

        protected override bool IsValid(T instance, string? value) => NumberText.IsDecimal(value!, format);
    }

    /// <summary>Leitura de texto numérico com a cultura informada.</summary>
    internal static class NumberText
    {
        internal static string WithoutSign(string text, NumberFormatInfo format) =>
            text.StartsWith(format.NegativeSign, StringComparison.Ordinal) ? text.Substring(format.NegativeSign.Length)
            : text.StartsWith(format.PositiveSign, StringComparison.Ordinal) ? text.Substring(format.PositiveSign.Length)
            : text;

        /// <summary>Sinal opcional, milhares agrupados de três em três e casas decimais opcionais.</summary>
        internal static bool IsDecimal(string text, NumberFormatInfo format)
        {
            var parts = WithoutSign(text, format).Split(new[] { format.NumberDecimalSeparator }, StringSplitOptions.None);
            return parts.Length <= 2 && IsGrouped(parts[0], format.NumberGroupSeparator) && (parts.Length == 1 || IsDigits(parts[1]));
        }

        /// <summary>Ao menos um dígito, só dígitos de 0 a 9.</summary>
        internal static bool IsDigits(string text)
        {
            foreach (var character in text)
            {
                if (!Chars.IsDigit(character))
                {
                    return false;
                }
            }

            return text.Length > 0;
        }

        /// <summary>Dígitos sem separador, ou grupos com separador: o primeiro de 1 a 3 dígitos e os demais com 3.</summary>
        internal static bool IsGrouped(string text, string separator)
        {
            var groups = text.Split(new[] { separator }, StringSplitOptions.None);
            if (!IsDigits(groups[0]) || (groups.Length > 1 && groups[0].Length > 3))
            {
                return false;
            }

            for (var index = 1; index < groups.Length; index++)
            {
                if (groups[index].Length != 3 || !IsDigits(groups[index]))
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>Exige valor igual a zero (<c>default</c> do tipo).</summary>
    internal sealed class ZeroRule<T, TField> : Rule<T, TField>
        where TField : struct, IComparable<TField>
    {
        internal static ZeroRule<T, TField> Instance { get; } = new ZeroRule<T, TField>();

        public override string Code => NumberErrorCodes.Zero;

        public override string DefaultMessage => RuleMessages.NumberZero;

        protected override bool IsValid(T instance, TField value) => value.CompareTo(default) == 0;
    }

    /// <summary>Exige valor diferente de zero (<c>default</c> do tipo).</summary>
    internal sealed class NotZeroRule<T, TField> : Rule<T, TField>
        where TField : struct, IComparable<TField>
    {
        internal static NotZeroRule<T, TField> Instance { get; } = new NotZeroRule<T, TField>();

        public override string Code => NumberErrorCodes.NotZero;

        public override string DefaultMessage => RuleMessages.NumberNotZero;

        protected override bool IsValid(T instance, TField value) => value.CompareTo(default) != 0;
    }

    /// <summary>Exige valor múltiplo do divisor (resto zero).</summary>
    internal sealed class MultipleOfRule<T, TField> : Rule<T, TField>
        where TField : struct, IConvertible
    {
        private readonly TField divisor;
        private readonly decimal step;

        internal MultipleOfRule(TField divisor)
        {
            step = divisor.ToDecimal(CultureInfo.InvariantCulture);
            if (step == 0m)
            {
                throw new ArgumentOutOfRangeException(nameof(divisor), divisor, RuleMessages.PositiveArgument);
            }

            this.divisor = divisor;
        }

        public override string Code => NumberErrorCodes.MultipleOf;

        public override string DefaultMessage => RuleMessages.NumberMultipleOf;

        /// <remarks><c>int</c>, <c>long</c> e <c>decimal</c> cabem em <see cref="decimal"/> sem perda, e o resto é exato.</remarks>
        protected override bool IsValid(T instance, TField value) => value.ToDecimal(CultureInfo.InvariantCulture) % step == 0m;

        protected override RuleOutcome Describe(T instance, TField value) => RuleOutcome.Invalid().WithArgument("compare", divisor);
    }

    /// <summary>Exige valor par ou ímpar, conforme a paridade esperada.</summary>
    internal sealed class ParityRule<T> : Rule<T, long>
    {
        private readonly bool even;

        private ParityRule(bool even) => this.even = even;

        internal static ParityRule<T> Even { get; } = new ParityRule<T>(true);

        internal static ParityRule<T> Odd { get; } = new ParityRule<T>(false);

        public override string Code => even ? NumberErrorCodes.Even : NumberErrorCodes.Odd;

        public override string DefaultMessage => even ? RuleMessages.NumberEven : RuleMessages.NumberOdd;

        protected override bool IsValid(T instance, long value) => (value % 2 == 0) == even;
    }

    /// <summary>Exige no máximo <c>max</c> casas decimais significativas (zeros à direita não contam).</summary>
    internal sealed class MaxDecimalPlacesRule<T> : Rule<T, decimal>
    {
        private readonly int max;

        internal MaxDecimalPlacesRule(int max) => this.max = Guard.NotNegative(max, nameof(max));

        public override string Code => NumberErrorCodes.MaxDecimalPlaces;

        public override string DefaultMessage => RuleMessages.NumberMaxDecimalPlaces;

        protected override bool IsValid(T instance, decimal value) => DecimalDigits.Scale(value) <= max;

        protected override RuleOutcome Describe(T instance, decimal value) => RuleOutcome.Invalid().WithArgument("max", max);
    }

    /// <summary>Exige valor que caiba em <c>decimal(precision, scale)</c> do banco de dados.</summary>
    internal sealed class PrecisionScaleRule<T> : Rule<T, decimal>
    {
        private readonly int precision;
        private readonly int scale;

        internal PrecisionScaleRule(int precision, int scale)
        {
            if (precision < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(precision), precision, RuleMessages.PositiveArgument);
            }

            if (scale < 0 || scale > precision)
            {
                throw new ArgumentOutOfRangeException(nameof(scale), scale, RuleMessages.ScaleAbovePrecision);
            }

            this.precision = precision;
            this.scale = scale;
        }

        public override string Code => NumberErrorCodes.PrecisionScale;

        public override string DefaultMessage => RuleMessages.NumberPrecisionScale;

        protected override bool IsValid(T instance, decimal value) =>
            DecimalDigits.Scale(value) <= scale && DecimalDigits.IntegerDigits(value) <= precision - scale;

        protected override RuleOutcome Describe(T instance, decimal value) =>
            RuleOutcome.Invalid().WithArgument("precision", precision).WithArgument("scale", scale);
    }

    /// <summary>Exige número finito: rejeita <c>NaN</c> e infinitos.</summary>
    internal sealed class FiniteRule<T> : Rule<T, double>
    {
        internal static FiniteRule<T> Instance { get; } = new FiniteRule<T>();

        public override string Code => NumberErrorCodes.Finite;

        public override string DefaultMessage => RuleMessages.NumberFinite;

        protected override bool IsValid(T instance, double value) => !double.IsNaN(value) && !double.IsInfinity(value);
    }

    /// <summary>Exige percentual de 0 a 100, inclusive.</summary>
    internal sealed class PercentageRule<T> : Rule<T, decimal>
    {
        internal static PercentageRule<T> Instance { get; } = new PercentageRule<T>();

        public override string Code => NumberErrorCodes.Percentage;

        public override string DefaultMessage => RuleMessages.NumberPercentage;

        protected override bool IsValid(T instance, decimal value) => value >= 0m && value <= 100m;
    }

    /// <summary>Exige percentual de 0 a 100, inclusive, em <see cref="double"/>. <c>NaN</c> é inválido.</summary>
    internal sealed class DoublePercentageRule<T> : Rule<T, double>
    {
        internal static DoublePercentageRule<T> Instance { get; } = new DoublePercentageRule<T>();

        public override string Code => NumberErrorCodes.Percentage;

        public override string DefaultMessage => RuleMessages.NumberPercentage;

        protected override bool IsValid(T instance, double value) => value >= 0d && value <= 100d;
    }

    /// <summary>Exige valor dentro dos limites de um tipo inteiro, sem casas decimais.</summary>
    internal sealed class FitsInRule<T> : Rule<T, decimal>
    {
        private readonly IntegerType type;

        internal FitsInRule(IntegerType type) => this.type = type;

        public override string Code => NumberErrorCodes.FitsIn;

        public override string DefaultMessage => RuleMessages.NumberFitsIn;

        protected override bool IsValid(T instance, decimal value) =>
            value >= type.MinValue && value <= type.MaxValue && decimal.Truncate(value) == value;

        protected override RuleOutcome Describe(T instance, decimal value) =>
            RuleOutcome.Invalid().WithArgument("compare", type.Name).WithArgument("min", type.MinValue).WithArgument("max", type.MaxValue);
    }

    /// <summary>Contagem de dígitos de um <see cref="decimal"/>.</summary>
    internal static class DecimalDigits
    {
        /// <summary>Casas decimais significativas, sem os zeros à direita (1,50 tem uma casa).</summary>
        internal static int Scale(decimal value)
        {
            var scale = 0;
            var shifted = value;
            while (decimal.Truncate(shifted) != shifted)
            {
                shifted *= 10m;
                scale++;
            }

            return scale;
        }

        /// <summary>Dígitos da parte inteira, sem sinal (0,5 tem zero dígitos inteiros).</summary>
        internal static int IntegerDigits(decimal value)
        {
            var digits = 0;
            for (var integer = Math.Abs(decimal.Truncate(value)); integer >= 1m; integer = decimal.Truncate(integer / 10m))
            {
                digits++;
            }

            return digits;
        }
    }
}
