using System;
using System.Text.RegularExpressions;
using MaatLib.Fluent;
using MaatLib.Internal;

namespace MaatLib.Rules
{
    /// <summary>Exige texto numérico: sinal opcional, dígitos e parte decimal opcional com ponto.</summary>
    internal sealed class IsNumberRule<T> : IFieldRule<T, string?>
    {
        internal static IsNumberRule<T> Instance { get; } = new IsNumberRule<T>();

        public string Code => CoreErrorCodes.Number;

        public string DefaultMessage => CoreMessages.Number;

        public RuleOutcome Evaluate(T instance, string? value) =>
            value is null || TextChecks.IsNumber(value) ? RuleOutcome.Valid : RuleOutcome.Invalid();
    }

    /// <summary>Exige e-mail com formato válido: parte local, arroba e domínio com ao menos um ponto, sem espaços.</summary>
    internal sealed class EmailRule<T> : IFieldRule<T, string?>
    {
        internal static EmailRule<T> Instance { get; } = new EmailRule<T>();

        public string Code => CoreErrorCodes.Email;

        public string DefaultMessage => CoreMessages.Email;

        public RuleOutcome Evaluate(T instance, string? value) =>
            value is null || TextChecks.IsEmail(value) ? RuleOutcome.Valid : RuleOutcome.Invalid();
    }

    /// <summary>Exige texto que corresponda a uma expressão regular.</summary>
    internal sealed class MatchesRule<T> : IFieldRule<T, string?>
    {
        private readonly Regex pattern;

        internal MatchesRule(string pattern) =>
            this.pattern = new Regex(pattern ?? throw new ArgumentNullException(nameof(pattern)), RegexOptions.None, TimeSpan.FromSeconds(1));

        public string Code => CoreErrorCodes.Matches;

        public string DefaultMessage => CoreMessages.Matches;

        public RuleOutcome Evaluate(T instance, string? value) =>
            value is null || pattern.IsMatch(value) ? RuleOutcome.Valid : RuleOutcome.Invalid();
    }

    /// <summary>Exige quantidade de caracteres entre um mínimo e um máximo.</summary>
    internal sealed class LengthRule<T> : IFieldRule<T, string?>
    {
        private readonly int min;
        private readonly int max;

        internal LengthRule(int min, int max)
        {
            LengthGuard.NotNegative(min, nameof(min));
            if (max < min)
            {
                throw new ArgumentOutOfRangeException(nameof(max), max, CoreMessages.MaxBelowMin);
            }

            this.min = min;
            this.max = max;
        }

        public string Code => CoreErrorCodes.Length;

        public string DefaultMessage => CoreMessages.Length;

        public RuleOutcome Evaluate(T instance, string? value) =>
            value is null || (value.Length >= min && value.Length <= max)
                ? RuleOutcome.Valid
                : RuleOutcome.Invalid().WithArgument("min", min).WithArgument("max", max).WithArgument("length", value.Length);
    }

    /// <summary>Exige quantidade exata de caracteres.</summary>
    internal sealed class ExactLengthRule<T> : IFieldRule<T, string?>
    {
        private readonly int length;

        internal ExactLengthRule(int length)
        {
            LengthGuard.NotNegative(length, nameof(length));
            this.length = length;
        }

        public string Code => CoreErrorCodes.ExactLength;

        public string DefaultMessage => CoreMessages.ExactLength;

        public RuleOutcome Evaluate(T instance, string? value) =>
            value is null || value.Length == length ? RuleOutcome.Valid : RuleOutcome.Invalid().WithArgument("length", length);
    }

    /// <summary>Exige quantidade mínima de caracteres.</summary>
    internal sealed class MinLengthRule<T> : IFieldRule<T, string?>
    {
        private readonly int min;

        internal MinLengthRule(int min)
        {
            LengthGuard.NotNegative(min, nameof(min));
            this.min = min;
        }

        public string Code => CoreErrorCodes.MinLength;

        public string DefaultMessage => CoreMessages.MinLength;

        public RuleOutcome Evaluate(T instance, string? value) =>
            value is null || value.Length >= min ? RuleOutcome.Valid : RuleOutcome.Invalid().WithArgument("min", min);
    }

    /// <summary>Exige quantidade máxima de caracteres.</summary>
    internal sealed class MaxLengthRule<T> : IFieldRule<T, string?>
    {
        private readonly int max;

        internal MaxLengthRule(int max)
        {
            LengthGuard.NotNegative(max, nameof(max));
            this.max = max;
        }

        public string Code => CoreErrorCodes.MaxLength;

        public string DefaultMessage => CoreMessages.MaxLength;

        public RuleOutcome Evaluate(T instance, string? value) =>
            value is null || value.Length <= max ? RuleOutcome.Valid : RuleOutcome.Invalid().WithArgument("max", max);
    }

    /// <summary>Verificações de formato escritas à mão, sem expressões regulares e independentes da cultura.</summary>
    internal static class TextChecks
    {
        /// <summary>Tamanho máximo de um endereço de e-mail (RFC 5321, seção 4.5.3.1.3).</summary>
        internal const int MaxEmailLength = 254;

        /// <summary>Tamanho máximo da parte local de um e-mail (RFC 5321, seção 4.5.3.1.1).</summary>
        internal const int MaxLocalPartLength = 64;

        internal static bool IsNumber(string value)
        {
            var index = value.Length > 0 && (value[0] == '+' || value[0] == '-') ? 1 : 0;
            var digits = CountDigits(value, index);
            if (digits == 0)
            {
                return false;
            }

            index += digits;
            if (index == value.Length)
            {
                return true;
            }

            if (value[index] != '.')
            {
                return false;
            }

            var decimals = CountDigits(value, index + 1);
            return decimals != 0 && index + 1 + decimals == value.Length;
        }

        internal static bool IsEmail(string value)
        {
            var parts = value.Split('@');
            if (value.Length > MaxEmailLength || parts.Length != 2 || parts[0].Length > MaxLocalPartLength || !IsAtom(parts[0]))
            {
                return false;
            }

            var labels = parts[1].Split('.');
            if (labels.Length < 2)
            {
                return false;
            }

            foreach (var label in labels)
            {
                if (!IsAtom(label))
                {
                    return false;
                }
            }

            return true;
        }

        private static int CountDigits(string value, int start)
        {
            var end = start;
            while (end < value.Length && AsciiChar.IsDigit(value[end]))
            {
                end++;
            }

            return end - start;
        }

        private static bool IsAtom(string text)
        {
            if (text.Length == 0)
            {
                return false;
            }

            foreach (var character in text)
            {
                if (char.IsWhiteSpace(character))
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>Validação dos limites de tamanho.</summary>
    internal static class LengthGuard
    {
        internal static void NotNegative(int value, string parameterName)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(parameterName, value, CoreMessages.LengthNegative);
            }
        }
    }
}
