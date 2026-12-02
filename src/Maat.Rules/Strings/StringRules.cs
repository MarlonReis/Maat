using System;
using System.Text;
using MaatLib.Fluent;
using MaatLib.Rules.Internal;
using MaatLib.Text;

namespace MaatLib.Rules.Strings
{
    /// <summary>Base das regras de texto sem argumentos: o texto é válido quando <see cref="Accepts(char)"/> aceita todos os caracteres.</summary>
    internal abstract class CharacterRule<T> : Rule<T, string?>
    {
        protected override bool IsValid(T instance, string? value)
        {
            foreach (var character in value!)
            {
                if (!Accepts(character))
                {
                    return false;
                }
            }

            return true;
        }

        protected abstract bool Accepts(char character);
    }

    /// <summary>Exige tamanho máximo em bytes na codificação informada.</summary>
    internal sealed class ByteLengthRule<T> : Rule<T, string?>
    {
        private readonly int max;
        private readonly Encoding encoding;

        internal ByteLengthRule(int max, Encoding encoding)
        {
            this.max = Guard.NotNegative(max, nameof(max));
            this.encoding = Guard.NotNull(encoding, nameof(encoding));
        }

        public override string Code => StringErrorCodes.ByteLength;

        public override string DefaultMessage => RuleMessages.StringByteLength;

        protected override bool IsValid(T instance, string? value) => encoding.GetByteCount(value!) <= max;

        protected override RuleOutcome Describe(T instance, string? value) =>
            RuleOutcome.Invalid().WithArgument("max", max).WithArgument("length", encoding.GetByteCount(value!));
    }

    /// <summary>Base das regras que procuram um trecho no texto com <see cref="StringComparison"/> explícito.</summary>
    internal abstract class FragmentRule<T> : Rule<T, string?>
    {
        protected FragmentRule(string fragment, StringComparison comparison)
        {
            Fragment = Guard.NotNull(fragment, nameof(fragment));
            Comparison = comparison;
        }

        protected string Fragment { get; }

        protected StringComparison Comparison { get; }

        protected override RuleOutcome Describe(T instance, string? value) => RuleOutcome.Invalid().WithArgument("compare", Fragment);
    }

    /// <summary>Exige que o texto comece com o prefixo.</summary>
    internal sealed class StartsWithRule<T> : FragmentRule<T>
    {
        internal StartsWithRule(string fragment, StringComparison comparison)
            : base(fragment, comparison)
        {
        }

        public override string Code => StringErrorCodes.StartsWith;

        public override string DefaultMessage => RuleMessages.StringStartsWith;

        protected override bool IsValid(T instance, string? value) => value!.StartsWith(Fragment, Comparison);
    }

    /// <summary>Exige que o texto termine com o sufixo.</summary>
    internal sealed class EndsWithRule<T> : FragmentRule<T>
    {
        internal EndsWithRule(string fragment, StringComparison comparison)
            : base(fragment, comparison)
        {
        }

        public override string Code => StringErrorCodes.EndsWith;

        public override string DefaultMessage => RuleMessages.StringEndsWith;

        protected override bool IsValid(T instance, string? value) => value!.EndsWith(Fragment, Comparison);
    }

    /// <summary>Exige que o texto contenha o trecho.</summary>
    internal sealed class ContainsRule<T> : FragmentRule<T>
    {
        internal ContainsRule(string fragment, StringComparison comparison)
            : base(fragment, comparison)
        {
        }

        public override string Code => StringErrorCodes.Contains;

        public override string DefaultMessage => RuleMessages.StringContains;

        protected override bool IsValid(T instance, string? value) => TextSearch.Contains(value!, Fragment, Comparison);
    }

    /// <summary>Exige que o texto não contenha o trecho.</summary>
    internal sealed class NotContainsRule<T> : FragmentRule<T>
    {
        internal NotContainsRule(string fragment, StringComparison comparison)
            : base(fragment, comparison)
        {
        }

        public override string Code => StringErrorCodes.NotContains;

        public override string DefaultMessage => RuleMessages.StringNotContains;

        protected override bool IsValid(T instance, string? value) => !TextSearch.Contains(value!, Fragment, Comparison);
    }

    /// <summary>Exige apenas dígitos ASCII de 0 a 9.</summary>
    internal sealed class DigitsRule<T> : CharacterRule<T>
    {
        internal static DigitsRule<T> Instance { get; } = new DigitsRule<T>();

        public override string Code => StringErrorCodes.Digits;

        public override string DefaultMessage => RuleMessages.StringDigits;

        protected override bool Accepts(char character) => Chars.IsDigit(character);
    }

    /// <summary>Exige apenas letras (Unicode, inclusive acentuadas).</summary>
    internal sealed class LettersRule<T> : CharacterRule<T>
    {
        internal static LettersRule<T> Instance { get; } = new LettersRule<T>();

        public override string Code => StringErrorCodes.Letters;

        public override string DefaultMessage => RuleMessages.StringLetters;

        protected override bool Accepts(char character) => char.IsLetter(character);
    }

    /// <summary>Exige apenas letras (Unicode) e dígitos ASCII.</summary>
    internal sealed class AlphanumericRule<T> : CharacterRule<T>
    {
        internal static AlphanumericRule<T> Instance { get; } = new AlphanumericRule<T>();

        public override string Code => StringErrorCodes.Alphanumeric;

        public override string DefaultMessage => RuleMessages.StringAlphanumeric;

        protected override bool Accepts(char character) => char.IsLetter(character) || Chars.IsDigit(character);
    }

    /// <summary>Exige apenas caracteres ASCII (U+0000 a U+007F).</summary>
    internal sealed class AsciiRule<T> : CharacterRule<T>
    {
        internal static AsciiRule<T> Instance { get; } = new AsciiRule<T>();

        public override string Code => StringErrorCodes.Ascii;

        public override string DefaultMessage => RuleMessages.StringAscii;

        protected override bool Accepts(char character) => character <= Chars.MaxAscii;
    }

    /// <summary>Exige texto sem acentos nem outros sinais diacríticos.</summary>
    internal sealed class NoAccentsRule<T> : Rule<T, string?>
    {
        internal static NoAccentsRule<T> Instance { get; } = new NoAccentsRule<T>();

        public override string Code => StringErrorCodes.NoAccents;

        public override string DefaultMessage => RuleMessages.StringNoAccents;

        protected override bool IsValid(T instance, string? value) => string.Equals(Normalizer.RemoveAccents(value!), value, StringComparison.Ordinal);
    }

    /// <summary>Exige texto sem letras minúsculas.</summary>
    internal sealed class UpperCaseRule<T> : CharacterRule<T>
    {
        internal static UpperCaseRule<T> Instance { get; } = new UpperCaseRule<T>();

        public override string Code => StringErrorCodes.UpperCase;

        public override string DefaultMessage => RuleMessages.StringUpperCase;

        protected override bool Accepts(char character) => !char.IsLower(character);
    }

    /// <summary>Exige texto sem letras maiúsculas.</summary>
    internal sealed class LowerCaseRule<T> : CharacterRule<T>
    {
        internal static LowerCaseRule<T> Instance { get; } = new LowerCaseRule<T>();

        public override string Code => StringErrorCodes.LowerCase;

        public override string DefaultMessage => RuleMessages.StringLowerCase;

        protected override bool Accepts(char character) => !char.IsUpper(character);
    }

    /// <summary>Exige texto sem espaços no início e no fim.</summary>
    internal sealed class TrimmedRule<T> : Rule<T, string?>
    {
        internal static TrimmedRule<T> Instance { get; } = new TrimmedRule<T>();

        public override string Code => StringErrorCodes.Trimmed;

        public override string DefaultMessage => RuleMessages.StringTrimmed;

        protected override bool IsValid(T instance, string? value) => string.Equals(value!.Trim(), value, StringComparison.Ordinal);
    }

    /// <summary>Exige texto sem caracteres de controle (categoria Unicode Cc).</summary>
    internal sealed class NoControlCharsRule<T> : CharacterRule<T>
    {
        internal static NoControlCharsRule<T> Instance { get; } = new NoControlCharsRule<T>();

        public override string Code => StringErrorCodes.NoControlChars;

        public override string DefaultMessage => RuleMessages.StringNoControlChars;

        protected override bool Accepts(char character) => !char.IsControl(character);
    }

    /// <summary>Exige que todos os caracteres pertençam ao conjunto permitido.</summary>
    internal sealed class AllowedCharsRule<T> : CharacterRule<T>
    {
        private readonly string allowed;

        internal AllowedCharsRule(string allowed) => this.allowed = Guard.NotNull(allowed, nameof(allowed));

        public override string Code => StringErrorCodes.AllowedChars;

        public override string DefaultMessage => RuleMessages.StringAllowedChars;

        protected override bool Accepts(char character) => TextSearch.Contains(allowed, character);

        protected override RuleOutcome Describe(T instance, string? value) => RuleOutcome.Invalid().WithArgument("compare", allowed);
    }

    /// <summary>Exige texto igual a outro, sem diferenciar maiúsculas e acentos.</summary>
    internal sealed class EqualIgnoringCaseAndAccentsRule<T> : Rule<T, string?>
    {
        private readonly Func<T, string?> other;

        internal EqualIgnoringCaseAndAccentsRule(Func<T, string?> other) => this.other = Guard.NotNull(other, nameof(other));

        public override string Code => StringErrorCodes.EqualIgnoringCaseAndAccents;

        public override string DefaultMessage => RuleMessages.StringEqualIgnoringCaseAndAccents;

        internal static bool Same(string left, string right) =>
            string.Equals(Normalizer.RemoveAccents(left), Normalizer.RemoveAccents(right), StringComparison.OrdinalIgnoreCase);

        protected override bool IsValid(T instance, string? value)
        {
            var compare = other(instance);
            return compare is null || Same(value!, compare);
        }

        protected override RuleOutcome Describe(T instance, string? value) => RuleOutcome.Invalid().WithArgument("compare", other(instance));
    }

    /// <summary>Testes de caracteres independentes da cultura.</summary>
    internal static class Chars
    {
        internal const char MaxAscii = '\u007F';

        internal static bool IsDigit(char value) => value >= '0' && value <= '9';

        internal static bool IsHex(char value) =>
            IsDigit(value) || (value >= 'a' && value <= 'f') || (value >= 'A' && value <= 'F');

        internal static bool IsLowerAsciiLetter(char value) => value >= 'a' && value <= 'z';

        internal static bool IsAsciiLetter(char value) => IsLowerAsciiLetter(value) || (value >= 'A' && value <= 'Z');
    }
}
