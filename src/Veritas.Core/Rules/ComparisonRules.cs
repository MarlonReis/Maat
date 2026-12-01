using System;
using System.Collections.Generic;
using VeritasLib.Fluent;
using VeritasLib.Internal;

namespace VeritasLib.Rules
{
    /// <summary>Base das regras que comparam o valor com outro valor do mesmo tipo.</summary>
    internal abstract class ComparisonRule<T, TField> : IFieldRule<T, TField>
        where TField : struct, IComparable<TField>
    {
        private readonly Func<T, TField> other;

        protected ComparisonRule(Func<T, TField> other) => this.other = other ?? throw new ArgumentNullException(nameof(other));

        public abstract string Code { get; }

        public abstract string DefaultMessage { get; }

        public RuleOutcome Evaluate(T instance, TField value)
        {
            var compare = other(instance);
            return Accepts(value.CompareTo(compare)) ? RuleOutcome.Valid : RuleOutcome.Invalid().WithArgument("compare", compare);
        }

        protected abstract bool Accepts(int comparison);
    }

    /// <summary>Exige valor maior que o de comparação.</summary>
    internal sealed class GreaterThanRule<T, TField> : ComparisonRule<T, TField>
        where TField : struct, IComparable<TField>
    {
        internal GreaterThanRule(Func<T, TField> other)
            : base(other)
        {
        }

        public override string Code => CoreErrorCodes.GreaterThan;

        public override string DefaultMessage => CoreMessages.GreaterThan;

        protected override bool Accepts(int comparison) => comparison > 0;
    }

    /// <summary>Exige valor maior ou igual ao de comparação.</summary>
    internal sealed class GreaterThanOrEqualRule<T, TField> : ComparisonRule<T, TField>
        where TField : struct, IComparable<TField>
    {
        internal GreaterThanOrEqualRule(Func<T, TField> other)
            : base(other)
        {
        }

        public override string Code => CoreErrorCodes.GreaterThanOrEqual;

        public override string DefaultMessage => CoreMessages.GreaterThanOrEqual;

        protected override bool Accepts(int comparison) => comparison >= 0;
    }

    /// <summary>Exige valor menor que o de comparação.</summary>
    internal sealed class LessThanRule<T, TField> : ComparisonRule<T, TField>
        where TField : struct, IComparable<TField>
    {
        internal LessThanRule(Func<T, TField> other)
            : base(other)
        {
        }

        public override string Code => CoreErrorCodes.LessThan;

        public override string DefaultMessage => CoreMessages.LessThan;

        protected override bool Accepts(int comparison) => comparison < 0;
    }

    /// <summary>Exige valor menor ou igual ao de comparação.</summary>
    internal sealed class LessThanOrEqualRule<T, TField> : ComparisonRule<T, TField>
        where TField : struct, IComparable<TField>
    {
        internal LessThanOrEqualRule(Func<T, TField> other)
            : base(other)
        {
        }

        public override string Code => CoreErrorCodes.LessThanOrEqual;

        public override string DefaultMessage => CoreMessages.LessThanOrEqual;

        protected override bool Accepts(int comparison) => comparison <= 0;
    }

    /// <summary>Exige valor maior que zero (o valor padrão do tipo).</summary>
    internal sealed class PositiveRule<T, TField> : ComparisonRule<T, TField>
        where TField : struct, IComparable<TField>
    {
        private PositiveRule()
            : base(_ => default)
        {
        }

        internal static PositiveRule<T, TField> Instance { get; } = new PositiveRule<T, TField>();

        public override string Code => CoreErrorCodes.Positive;

        public override string DefaultMessage => CoreMessages.Positive;

        protected override bool Accepts(int comparison) => comparison > 0;
    }

    /// <summary>Exige valor maior ou igual a zero.</summary>
    internal sealed class PositiveOrZeroRule<T, TField> : ComparisonRule<T, TField>
        where TField : struct, IComparable<TField>
    {
        private PositiveOrZeroRule()
            : base(_ => default)
        {
        }

        internal static PositiveOrZeroRule<T, TField> Instance { get; } = new PositiveOrZeroRule<T, TField>();

        public override string Code => CoreErrorCodes.PositiveOrZero;

        public override string DefaultMessage => CoreMessages.PositiveOrZero;

        protected override bool Accepts(int comparison) => comparison >= 0;
    }

    /// <summary>Exige valor menor que zero.</summary>
    internal sealed class NegativeRule<T, TField> : ComparisonRule<T, TField>
        where TField : struct, IComparable<TField>
    {
        private NegativeRule()
            : base(_ => default)
        {
        }

        internal static NegativeRule<T, TField> Instance { get; } = new NegativeRule<T, TField>();

        public override string Code => CoreErrorCodes.Negative;

        public override string DefaultMessage => CoreMessages.Negative;

        protected override bool Accepts(int comparison) => comparison < 0;
    }

    /// <summary>Exige valor entre um mínimo e um máximo, inclusive.</summary>
    internal sealed class BetweenRule<T, TField> : IFieldRule<T, TField>
        where TField : struct, IComparable<TField>
    {
        private readonly TField min;
        private readonly TField max;

        internal BetweenRule(TField min, TField max)
        {
            if (max.CompareTo(min) < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(max), max, CoreMessages.MaxBelowMin);
            }

            this.min = min;
            this.max = max;
        }

        public string Code => CoreErrorCodes.Between;

        public string DefaultMessage => CoreMessages.Between;

        public RuleOutcome Evaluate(T instance, TField value) =>
            value.CompareTo(min) >= 0 && value.CompareTo(max) <= 0
                ? RuleOutcome.Valid
                : RuleOutcome.Invalid().WithArgument("min", min).WithArgument("max", max);
    }

    /// <summary>Exige valor igual ao de comparação. Nulo é válido.</summary>
    internal sealed class EqualRule<T, TField> : IFieldRule<T, TField>
    {
        private readonly Func<T, TField> other;

        internal EqualRule(Func<T, TField> other) => this.other = other ?? throw new ArgumentNullException(nameof(other));

        public string Code => CoreErrorCodes.Equal;

        public string DefaultMessage => CoreMessages.Equal;

        public RuleOutcome Evaluate(T instance, TField value)
        {
            var compare = other(instance);
            return value is null || EqualityComparer<TField>.Default.Equals(value, compare)
                ? RuleOutcome.Valid
                : RuleOutcome.Invalid().WithArgument("compare", compare);
        }
    }

    /// <summary>Exige valor diferente do de comparação. Nulo é válido.</summary>
    internal sealed class NotEqualRule<T, TField> : IFieldRule<T, TField>
    {
        private readonly Func<T, TField> other;

        internal NotEqualRule(Func<T, TField> other) => this.other = other ?? throw new ArgumentNullException(nameof(other));

        public string Code => CoreErrorCodes.NotEqual;

        public string DefaultMessage => CoreMessages.NotEqual;

        public RuleOutcome Evaluate(T instance, TField value)
        {
            var compare = other(instance);
            return value is null || !EqualityComparer<TField>.Default.Equals(value, compare)
                ? RuleOutcome.Valid
                : RuleOutcome.Invalid().WithArgument("compare", compare);
        }
    }

    /// <summary>Aplica uma regra de tipo de valor a um campo anulável. Nulo é válido.</summary>
    internal sealed class NullableRule<T, TField> : IFieldRule<T, TField?>
        where TField : struct
    {
        private readonly IFieldRule<T, TField> inner;

        internal NullableRule(IFieldRule<T, TField> inner) => this.inner = inner;

        public string Code => inner.Code;

        public string DefaultMessage => inner.DefaultMessage;

        public RuleOutcome Evaluate(T instance, TField? value) => value.HasValue ? inner.Evaluate(instance, value.Value) : RuleOutcome.Valid;
    }
}
