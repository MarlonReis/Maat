using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using MaatLib.Fluent;
using MaatLib.Rules.Internal;

namespace MaatLib.Rules.Comparison
{
    /// <summary>Exige valor igual (ou diferente) ao de comparação, segundo um <see cref="IEqualityComparer{T}"/>.</summary>
    internal sealed class ComparerEqualityRule<T, TField> : Rule<T, TField>
    {
        private readonly Func<T, TField> other;
        private readonly IEqualityComparer<TField> comparer;
        private readonly bool equal;

        internal ComparerEqualityRule(Func<T, TField> other, IEqualityComparer<TField> comparer, bool equal)
        {
            this.other = Guard.NotNull(other, nameof(other));
            this.comparer = Guard.NotNull(comparer, nameof(comparer));
            this.equal = equal;
        }

        public override string Code => equal ? CoreErrorCodes.Equal : CoreErrorCodes.NotEqual;

        public override string DefaultMessage => equal ? RuleMessages.CoreEqual : RuleMessages.CoreNotEqual;

        protected override bool IsValid(T instance, TField value) => comparer.Equals(value, other(instance)) == equal;

        protected override RuleOutcome Describe(T instance, TField value) => RuleOutcome.Invalid().WithArgument("compare", other(instance));
    }

    /// <summary>Relação exigida entre o valor e o de comparação.</summary>
    internal enum Relation
    {
        /// <summary>Maior que.</summary>
        GreaterThan,

        /// <summary>Maior ou igual a.</summary>
        GreaterThanOrEqual,

        /// <summary>Menor que.</summary>
        LessThan,

        /// <summary>Menor ou igual a.</summary>
        LessThanOrEqual,
    }

    /// <summary>Compara tipos de referência que implementam <see cref="IComparable{T}"/>, como <see cref="string"/> e <see cref="Version"/>.</summary>
    /// <remarks>Valor nulo ou valor de comparação nulo são válidos.</remarks>
    internal sealed class ReferenceComparisonRule<T, TField> : Rule<T, TField?>
        where TField : class, IComparable<TField>
    {
        private readonly Func<T, TField?> other;
        private readonly Relation relation;

        internal ReferenceComparisonRule(Func<T, TField?> other, Relation relation)
        {
            this.other = Guard.NotNull(other, nameof(other));
            this.relation = relation;
        }

        public override string Code
        {
            get
            {
                switch (relation)
                {
                    case Relation.GreaterThan:
                        return CoreErrorCodes.GreaterThan;
                    case Relation.GreaterThanOrEqual:
                        return CoreErrorCodes.GreaterThanOrEqual;
                    case Relation.LessThan:
                        return CoreErrorCodes.LessThan;
                    default:
                        return CoreErrorCodes.LessThanOrEqual;
                }
            }
        }

        public override string DefaultMessage
        {
            get
            {
                switch (relation)
                {
                    case Relation.GreaterThan:
                        return RuleMessages.CoreGreaterThan;
                    case Relation.GreaterThanOrEqual:
                        return RuleMessages.CoreGreaterThanOrEqual;
                    case Relation.LessThan:
                        return RuleMessages.CoreLessThan;
                    default:
                        return RuleMessages.CoreLessThanOrEqual;
                }
            }
        }

        protected override bool IsValid(T instance, TField? value)
        {
            var compare = other(instance);
            if (compare is null)
            {
                return true;
            }

            var comparison = value!.CompareTo(compare);
            switch (relation)
            {
                case Relation.GreaterThan:
                    return comparison > 0;
                case Relation.GreaterThanOrEqual:
                    return comparison >= 0;
                case Relation.LessThan:
                    return comparison < 0;
                default:
                    return comparison <= 0;
            }
        }

        protected override RuleOutcome Describe(T instance, TField? value) => RuleOutcome.Invalid().WithArgument("compare", other(instance));
    }

    /// <summary>Exige valor entre dois limites, sem incluí-los.</summary>
    internal sealed class ExclusiveBetweenRule<T, TField> : Rule<T, TField>
        where TField : struct, IComparable<TField>
    {
        private readonly TField min;
        private readonly TField max;

        internal ExclusiveBetweenRule(TField min, TField max)
        {
            if (max.CompareTo(min) < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(max), max, RuleMessages.MaxBelowMin);
            }

            this.min = min;
            this.max = max;
        }

        public override string Code => ComparisonErrorCodes.ExclusiveBetween;

        public override string DefaultMessage => RuleMessages.ComparisonExclusiveBetween;

        protected override bool IsValid(T instance, TField value) => value.CompareTo(min) > 0 && value.CompareTo(max) < 0;

        protected override RuleOutcome Describe(T instance, TField value) => RuleOutcome.Invalid().WithArgument("min", min).WithArgument("max", max);
    }

    /// <summary>Exige valor presente (ou ausente) em uma lista.</summary>
    internal sealed class InRule<T, TField> : Rule<T, TField>
    {
        private readonly TField[] values;
        private readonly IEqualityComparer<TField> comparer;
        private readonly bool expected;

        internal InRule(IEnumerable<TField> values, IEqualityComparer<TField>? comparer, bool expected)
        {
            this.values = new List<TField>(Guard.NotNull(values, nameof(values))).ToArray();
            if (this.values.Length == 0)
            {
                throw new ArgumentException(RuleMessages.EmptyList, nameof(values));
            }

            this.comparer = comparer ?? EqualityComparer<TField>.Default;
            this.expected = expected;
        }

        public override string Code => expected ? ComparisonErrorCodes.In : ComparisonErrorCodes.NotIn;

        public override string DefaultMessage => expected ? RuleMessages.ComparisonIn : RuleMessages.ComparisonNotIn;

        protected override bool IsValid(T instance, TField value)
        {
            foreach (var candidate in values)
            {
                if (comparer.Equals(value, candidate))
                {
                    return expected;
                }
            }

            return !expected;
        }

        protected override RuleOutcome Describe(T instance, TField value)
        {
            var texts = new string?[values.Length];
            for (var index = 0; index < values.Length; index++)
            {
                texts[index] = Convert.ToString(values[index], CultureInfo.InvariantCulture);
            }

            return RuleOutcome.Invalid().WithArgument("compare", string.Join(", ", texts));
        }
    }

    /// <summary>Exige valor igual ao de outro campo, como na confirmação de senha. O nome do outro campo vai para <c>{compare}</c>.</summary>
    /// <remarks>O valor do outro campo nunca entra na mensagem, para não expor senhas.</remarks>
    internal sealed class EqualToRule<T, TField> : IFieldRule<T, TField>
    {
        private readonly MemberReader<T, TField> other;

        internal EqualToRule(Expression<Func<T, TField>> other) => this.other = MemberReader<T, TField>.From(other, nameof(other));

        public string Code => ComparisonErrorCodes.EqualTo;

        public string DefaultMessage => RuleMessages.ComparisonEqualTo;

        public RuleOutcome Evaluate(T instance, TField value) =>
            EqualityComparer<TField>.Default.Equals(value, other.Read(instance)) ? RuleOutcome.Valid : RuleOutcome.Invalid().WithArgument("compare", other.Name);
    }

    /// <summary>Nome e leitor compilado de um membro, em cache por membro: a expressão é compilada uma vez por processo.</summary>
    internal sealed class MemberReader<T, TField>
    {
        private static readonly ConcurrentDictionary<MemberInfo, MemberReader<T, TField>> Cache =
            new ConcurrentDictionary<MemberInfo, MemberReader<T, TField>>();

        private MemberReader(string name, Func<T, TField> read)
        {
            Name = name;
            Read = read;
        }

        internal string Name { get; }

        internal Func<T, TField> Read { get; }

        internal static MemberReader<T, TField> From(Expression<Func<T, TField>> selector, string parameterName)
        {
            if (Guard.NotNull(selector, parameterName).Body is MemberExpression member && member.Expression == selector.Parameters[0])
            {
                return Cache.GetOrAdd(member.Member, _ => new MemberReader<T, TField>(member.Member.Name, selector.Compile()));
            }

            throw new ArgumentException(RuleMessages.InvalidMemberSelector, parameterName);
        }
    }
}
