using VeritasLib.Internal;

namespace VeritasLib.Algorithms
{
    /// <summary>Validação e soma ponderada de sequências de dígitos.</summary>
    internal static class DigitString
    {
        internal static Result<Unit> Validate(string digits)
        {
            if (digits.Length == 0)
            {
                return Result.Failure<Unit>(CoreErrorCodes.AlgorithmEmptyInput, CoreMessages.AlgorithmEmptyInput);
            }

            for (var index = 0; index < digits.Length; index++)
            {
                if (!AsciiChar.IsDigit(digits[index]))
                {
                    return Result.Failure<Unit>(
                        CoreErrorCodes.AlgorithmNonDigit,
                        CoreMessages.Format(CoreMessages.AlgorithmNonDigit, digits[index], index));
                }
            }

            return Result.Success();
        }

        internal static int WeightedSum(string digits, WeightSequence weights)
        {
            var sum = 0;
            for (var index = 0; index < digits.Length; index++)
            {
                sum += (digits[index] - '0') * weights.WeightAt(index, digits.Length);
            }

            return sum;
        }
    }
}
