using System;
using System.Collections.Generic;
using MaatLib.Fluent;
using MaatLib.Rules.Internal;

namespace MaatLib.Rules.Presence
{
    /// <summary>Exige valor diferente de <c>default(T)</c>, como 0, <see cref="Guid.Empty"/> e <see cref="DateTime.MinValue"/>.</summary>
    internal sealed class NotDefaultRule<T, TField> : Rule<T, TField>
        where TField : struct
    {
        internal static NotDefaultRule<T, TField> Instance { get; } = new NotDefaultRule<T, TField>();

        public override string Code => PresenceErrorCodes.NotDefault;

        public override string DefaultMessage => RuleMessages.PresenceNotDefault;

        protected override bool IsValid(T instance, TField value) => !EqualityComparer<TField>.Default.Equals(value, default);
    }

    /// <summary>Exige <c>Nullable&lt;T&gt;</c> com valor.</summary>
    internal sealed class HasValueRule<T, TField> : IFieldRule<T, TField?>
        where TField : struct
    {
        internal static HasValueRule<T, TField> Instance { get; } = new HasValueRule<T, TField>();

        public string Code => PresenceErrorCodes.HasValue;

        public string DefaultMessage => RuleMessages.PresenceHasValue;

        public RuleOutcome Evaluate(T instance, TField? value) => value.HasValue ? RuleOutcome.Valid : RuleOutcome.Invalid();
    }

    /// <summary>Exige <see cref="Guid"/> diferente de <see cref="Guid.Empty"/>.</summary>
    internal sealed class NotEmptyGuidRule<T> : Rule<T, Guid>
    {
        internal static NotEmptyGuidRule<T> Instance { get; } = new NotEmptyGuidRule<T>();

        public override string Code => CoreErrorCodes.NotEmpty;

        public override string DefaultMessage => RuleMessages.CoreNotEmpty;

        protected override bool IsValid(T instance, Guid value) => value != Guid.Empty;
    }

    /// <summary>Exige <see cref="Guid.Empty"/>.</summary>
    internal sealed class EmptyGuidRule<T> : Rule<T, Guid>
    {
        internal static EmptyGuidRule<T> Instance { get; } = new EmptyGuidRule<T>();

        public override string Code => CoreErrorCodes.Empty;

        public override string DefaultMessage => RuleMessages.CoreEmpty;

        protected override bool IsValid(T instance, Guid value) => value == Guid.Empty;
    }

    /// <summary>Exige <see cref="Guid"/> informado e diferente de <see cref="Guid.Empty"/>.</summary>
    internal sealed class NotEmptyNullableGuidRule<T> : IFieldRule<T, Guid?>
    {
        internal static NotEmptyNullableGuidRule<T> Instance { get; } = new NotEmptyNullableGuidRule<T>();

        public string Code => CoreErrorCodes.NotEmpty;

        public string DefaultMessage => RuleMessages.CoreNotEmpty;

        public RuleOutcome Evaluate(T instance, Guid? value) => value.HasValue && value.Value != Guid.Empty ? RuleOutcome.Valid : RuleOutcome.Invalid();
    }
}
