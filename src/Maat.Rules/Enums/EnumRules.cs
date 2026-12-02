using System;
using MaatLib.Fluent;
using MaatLib.Rules.Internal;
using MaatLib.Tables;
using MaatLib.Text;

namespace MaatLib.Rules.Enums
{
    /// <summary>Exige valor definido no enum: rejeita números fora dele, como <c>(Status)99</c>.</summary>
    internal sealed class IsInEnumRule<T, TEnum> : Rule<T, TEnum>
        where TEnum : struct, Enum
    {
        internal static IsInEnumRule<T, TEnum> Instance { get; } = new IsInEnumRule<T, TEnum>();

        public override string Code => EnumErrorCodes.InEnum;

        public override string DefaultMessage => RuleMessages.EnumInEnum;

        protected override bool IsValid(T instance, TEnum value) => EnumValues<TEnum>.IsDefined(value);

        protected override RuleOutcome Describe(T instance, TEnum value) => RuleOutcome.Invalid().WithArgument("compare", typeof(TEnum).Name);
    }

    /// <summary>Exige combinação de flags só com bits definidos no enum.</summary>
    internal sealed class ValidFlagsRule<T, TEnum> : Rule<T, TEnum>
        where TEnum : struct, Enum
    {
        internal static ValidFlagsRule<T, TEnum> Instance { get; } = new ValidFlagsRule<T, TEnum>();

        public override string Code => EnumErrorCodes.ValidFlags;

        public override string DefaultMessage => RuleMessages.EnumValidFlags;

        protected override bool IsValid(T instance, TEnum value) => (EnumBits<TEnum>.Of(value) & ~EnumBits<TEnum>.Defined) == 0;

        protected override RuleOutcome Describe(T instance, TEnum value) => RuleOutcome.Invalid().WithArgument("compare", typeof(TEnum).Name);
    }

    /// <summary>Bits de um enum como <see cref="ulong"/>, independentemente do tipo subjacente.</summary>
    internal static class EnumBits<TEnum>
        where TEnum : struct, Enum
    {
        private static readonly bool Unsigned = Type.GetTypeCode(typeof(TEnum)) == TypeCode.UInt64;

        internal static ulong Of(TEnum value) =>
            Unsigned
                ? Convert.ToUInt64(value, System.Globalization.CultureInfo.InvariantCulture)
                : unchecked((ulong)Convert.ToInt64(value, System.Globalization.CultureInfo.InvariantCulture));

        internal static ulong Defined { get; } = Combine();

        private static ulong Combine()
        {
            var bits = 0UL;
            foreach (var value in EnumValues<TEnum>.All)
            {
                bits |= Of(value);
            }

            return bits;
        }
    }

    /// <summary>Exige texto com o nome de um membro do enum, sem diferenciar maiúsculas e acentos. Números não são aceitos.</summary>
    internal sealed class IsEnumNameRule<T> : Rule<T, string?>
    {
        private readonly Type enumType;
        private readonly string[] names;

        internal IsEnumNameRule(Type enumType)
        {
            this.enumType = Guard.NotNull(enumType, nameof(enumType));

            // Enum.GetNames lança ArgumentException (parâmetro enumType) quando o tipo não é enum.
            names = Array.ConvertAll(Enum.GetNames(enumType), Normalizer.RemoveAccents);
        }

        public override string Code => EnumErrorCodes.EnumName;

        public override string DefaultMessage => RuleMessages.EnumEnumName;

        protected override bool IsValid(T instance, string? value)
        {
            var text = Normalizer.RemoveAccents(value!);
            foreach (var name in names)
            {
                if (string.Equals(text, name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        protected override RuleOutcome Describe(T instance, string? value) => RuleOutcome.Invalid().WithArgument("compare", enumType.Name);
    }

    /// <summary>Exige valor presente em uma tabela de domínio do Core.</summary>
    internal sealed class InTableRule<T, TField, TItem> : Rule<T, TField>
    {
        private readonly IDomainTable<TField, TItem> table;

        internal InTableRule(IDomainTable<TField, TItem> table) => this.table = Guard.NotNull(table, nameof(table));

        public override string Code => EnumErrorCodes.InTable;

        public override string DefaultMessage => RuleMessages.EnumInTable;

        protected override bool IsValid(T instance, TField value) => table.Contains(value);
    }
}
