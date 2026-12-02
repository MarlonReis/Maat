using System;
using System.Collections;
using System.Collections.Generic;
using MaatLib.Fluent;
using MaatLib.Rules.Internal;

namespace MaatLib.Rules.Collections
{
    /// <summary>Exige quantidade de itens entre um mínimo e um máximo, inclusive.</summary>
    internal sealed class CountRule<T> : Rule<T, IEnumerable?>
    {
        private readonly int min;
        private readonly int max;
        private readonly string code;
        private readonly string message;

        private CountRule(int min, int max, string code, string message)
        {
            this.min = min;
            this.max = max;
            this.code = code;
            this.message = message;
        }

        public override string Code => code;

        public override string DefaultMessage => message;

        internal static CountRule<T> Between(int min, int max)
        {
            Guard.NotNegative(min, nameof(min));
            if (max < min)
            {
                throw new ArgumentOutOfRangeException(nameof(max), max, RuleMessages.MaxBelowMin);
            }

            return new CountRule<T>(min, max, CollectionErrorCodes.Count, RuleMessages.CollectionCount);
        }

        internal static CountRule<T> AtLeast(int min) =>
            new CountRule<T>(Guard.NotNegative(min, nameof(min)), int.MaxValue, CollectionErrorCodes.MinCount, RuleMessages.CollectionMinCount);

        internal static CountRule<T> AtMost(int max) =>
            new CountRule<T>(0, Guard.NotNegative(max, nameof(max)), CollectionErrorCodes.MaxCount, RuleMessages.CollectionMaxCount);

        protected override bool IsValid(T instance, IEnumerable? value)
        {
            var count = Items.Count(value!);
            return count >= min && count <= max;
        }

        protected override RuleOutcome Describe(T instance, IEnumerable? value) =>
            RuleOutcome.Invalid().WithArgument("min", min).WithArgument("max", max).WithArgument("count", Items.Count(value!));
    }

    /// <summary>Exige coleção sem itens nulos.</summary>
    internal sealed class NoNullItemsRule<T> : Rule<T, IEnumerable?>
    {
        internal static NoNullItemsRule<T> Instance { get; } = new NoNullItemsRule<T>();

        public override string Code => CollectionErrorCodes.NoNullItems;

        public override string DefaultMessage => RuleMessages.CollectionNoNullItems;

        protected override bool IsValid(T instance, IEnumerable? value)
        {
            foreach (var item in value!)
            {
                if (item is null)
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>Exige chaves únicas entre os itens. A primeira chave repetida vai para <c>{compare}</c>.</summary>
    internal sealed class UniqueRule<T, TItem, TKey> : Rule<T, IEnumerable<TItem>?>
    {
        private readonly Func<TItem, TKey> key;

        internal UniqueRule(Func<TItem, TKey> key) => this.key = Guard.NotNull(key, nameof(key));

        public override string Code => CollectionErrorCodes.Unique;

        public override string DefaultMessage => RuleMessages.CollectionUnique;

        protected override bool IsValid(T instance, IEnumerable<TItem>? value) => !FirstDuplicate(value!, out _);

        protected override RuleOutcome Describe(T instance, IEnumerable<TItem>? value)
        {
            FirstDuplicate(value!, out var duplicate);
            return RuleOutcome.Invalid().WithArgument("compare", duplicate);
        }

        private bool FirstDuplicate(IEnumerable<TItem> items, out TKey duplicate)
        {
            var seen = new HashSet<TKey>();
            foreach (var item in items)
            {
                duplicate = key(item);
                if (!seen.Add(duplicate))
                {
                    return true;
                }
            }

            duplicate = default!;
            return false;
        }
    }

    /// <summary>Exige que a coleção contenha (ou não contenha) o item.</summary>
    internal sealed class ContainsItemRule<T, TItem> : Rule<T, IEnumerable<TItem>?>
    {
        private readonly TItem item;
        private readonly bool expected;

        internal ContainsItemRule(TItem item, bool expected)
        {
            this.item = item;
            this.expected = expected;
        }

        public override string Code => expected ? CollectionErrorCodes.ContainsItem : CollectionErrorCodes.NotContainsItem;

        public override string DefaultMessage => expected ? RuleMessages.CollectionContainsItem : RuleMessages.CollectionNotContainsItem;

        protected override bool IsValid(T instance, IEnumerable<TItem>? value)
        {
            foreach (var candidate in value!)
            {
                if (EqualityComparer<TItem>.Default.Equals(candidate, item))
                {
                    return expected;
                }
            }

            return !expected;
        }

        protected override RuleOutcome Describe(T instance, IEnumerable<TItem>? value) => RuleOutcome.Invalid().WithArgument("compare", item);
    }

    /// <summary>Quantificador aplicado ao predicado dos itens.</summary>
    internal enum Quantifier
    {
        /// <summary>Todos os itens atendem.</summary>
        All,

        /// <summary>Pelo menos um item atende.</summary>
        Any,

        /// <summary>Nenhum item atende.</summary>
        None,
    }

    /// <summary>Exige que todos, algum ou nenhum item atenda ao predicado. Coleção vazia: <c>All</c> e <c>None</c> valem, <c>Any</c> não.</summary>
    internal sealed class QuantifierRule<T, TItem> : Rule<T, IEnumerable<TItem>?>
    {
        private readonly Func<TItem, bool> predicate;
        private readonly Quantifier quantifier;

        internal QuantifierRule(Func<TItem, bool> predicate, Quantifier quantifier)
        {
            this.predicate = Guard.NotNull(predicate, nameof(predicate));
            this.quantifier = quantifier;
        }

        public override string Code =>
            quantifier == Quantifier.All ? CollectionErrorCodes.All : quantifier == Quantifier.Any ? CollectionErrorCodes.Any : CollectionErrorCodes.None;

        public override string DefaultMessage =>
            quantifier == Quantifier.All ? RuleMessages.CollectionAll : quantifier == Quantifier.Any ? RuleMessages.CollectionAny : RuleMessages.CollectionNone;

        protected override bool IsValid(T instance, IEnumerable<TItem>? value)
        {
            var any = false;
            var all = true;
            foreach (var item in value!)
            {
                var matches = predicate(item);
                any |= matches;
                all &= matches;
            }

            return quantifier == Quantifier.All ? all : quantifier == Quantifier.Any ? any : !any;
        }
    }

    /// <summary>Exige itens em ordem crescente ou decrescente (itens iguais vizinhos são aceitos).</summary>
    internal sealed class OrderedRule<T, TItem> : Rule<T, IEnumerable<TItem>?>
    {
        private readonly IComparer<TItem> comparer;
        private readonly SortDirection direction;

        internal OrderedRule(IComparer<TItem>? comparer, SortDirection direction)
        {
            this.comparer = comparer ?? Comparer<TItem>.Default;
            this.direction = direction;
        }

        public override string Code => CollectionErrorCodes.Ordered;

        public override string DefaultMessage => RuleMessages.CollectionOrdered;

        protected override bool IsValid(T instance, IEnumerable<TItem>? value)
        {
            var sign = direction == SortDirection.Descending ? -1 : 1;
            var first = true;
            TItem previous = default!;
            foreach (var item in value!)
            {
                if (!first && sign * comparer.Compare(previous, item) > 0)
                {
                    return false;
                }

                first = false;
                previous = item;
            }

            return true;
        }

        protected override RuleOutcome Describe(T instance, IEnumerable<TItem>? value) =>
            RuleOutcome.Invalid().WithArgument("compare", direction == SortDirection.Descending ? RuleMessages.Descending : RuleMessages.Ascending);
    }

    /// <summary>Valida cada item com um contrato e devolve os erros com o índice no campo, como <c>[3].Price</c>.</summary>
    internal sealed class EachItemValidator<TItem, TOutput> : IValidator<IEnumerable<TItem>?, IEnumerable<TItem>?>
    {
        private readonly IValidator<TItem, TOutput> contract;

        internal EachItemValidator(IValidator<TItem, TOutput> contract) => this.contract = Guard.NotNull(contract, nameof(contract));

        public Result<IEnumerable<TItem>?> Validate(IEnumerable<TItem>? input)
        {
            var errors = new List<Error>();
            var index = 0;
            foreach (var item in input!)
            {
                if (item is object)
                {
                    var result = contract.Validate(item);
                    if (result.IsFailure)
                    {
                        foreach (var error in result.Errors)
                        {
                            var prefix = "[" + index.ToString(System.Globalization.CultureInfo.InvariantCulture) + "]";
                            errors.Add(error.WithField(error.Field is null ? prefix : prefix + "." + error.Field));
                        }
                    }
                }

                index++;
            }

            return errors.Count == 0 ? Result.Success<IEnumerable<TItem>?>(input) : Result.Failure<IEnumerable<TItem>?>(new ErrorCollection(errors));
        }
    }

    /// <summary>Contagem de itens de coleções não genéricas.</summary>
    internal static class Items
    {
        internal static int Count(IEnumerable values)
        {
            var count = 0;
            foreach (var unused in values)
            {
                count++;
            }

            return count;
        }
    }
}
