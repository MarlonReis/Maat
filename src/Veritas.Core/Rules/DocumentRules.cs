using VeritasLib.Algorithms;
using VeritasLib.Fluent;
using VeritasLib.Internal;
using VeritasLib.Text;

namespace VeritasLib.Rules
{
    /// <summary>Exige CPF válido, com ou sem máscara (IN RFB 2.172/2024).</summary>
    internal sealed class CpfRule<T> : IFieldRule<T, string?>
    {
        internal static CpfRule<T> Instance { get; } = new CpfRule<T>();

        public string Code => CoreErrorCodes.Cpf;

        public string DefaultMessage => CoreMessages.Cpf;

        public RuleOutcome Evaluate(T instance, string? value) =>
            value is null || IsValid(Normalizer.RemoveMask(value)) ? RuleOutcome.Valid : RuleOutcome.Invalid();

        private static bool IsValid(string digits) =>
            digits.Length == 11
            && !Normalizer.IsRepeatedSequence(digits)
            && CheckDigits.Matches(digits, 9, CheckDigits.Cpf)
            && CheckDigits.Matches(digits, 10, CheckDigits.Cpf);
    }

    /// <summary>Exige CNPJ válido, numérico ou alfanumérico, com ou sem máscara (IN RFB 2.119/2022 e IN RFB 2.229/2024).</summary>
    internal sealed class CnpjRule<T> : IFieldRule<T, string?>
    {
        internal static CnpjRule<T> Instance { get; } = new CnpjRule<T>();

        public string Code => CoreErrorCodes.Cnpj;

        public string DefaultMessage => CoreMessages.Cnpj;

        public RuleOutcome Evaluate(T instance, string? value) =>
            value is null || IsValid(Normalizer.RemoveMask(value).ToUpperInvariant()) ? RuleOutcome.Valid : RuleOutcome.Invalid();

        private static bool IsValid(string text)
        {
            if (text.Length != 14 || Normalizer.IsRepeatedSequence(text))
            {
                return false;
            }

            foreach (var character in text)
            {
                if (!AsciiChar.IsDigit(character) && !AsciiChar.IsUpperLetter(character))
                {
                    return false;
                }
            }

            return CheckDigits.Matches(text, 12, CheckDigits.Cnpj) && CheckDigits.Matches(text, 13, CheckDigits.Cnpj);
        }
    }

    /// <summary>Confere um dígito verificador de módulo 11 (resto 0 ou 1 vira 0), aceitando letras com valor ASCII menos 48.</summary>
    internal static class CheckDigits
    {
        internal static readonly WeightSequence Cpf = WeightSequence.Descending(2);

        internal static readonly WeightSequence Cnpj = WeightSequence.Cyclic(2, 9);

        internal static bool Matches(string text, int position, WeightSequence weights)
        {
            var sum = 0;
            for (var index = 0; index < position; index++)
            {
                sum += (text[index] - '0') * weights.WeightAt(index, position);
            }

            var remainder = sum % 11;
            var digit = remainder < 2 ? 0 : 11 - remainder;
            return text[position] - '0' == digit;
        }
    }
}
