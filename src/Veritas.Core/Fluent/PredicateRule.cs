using System;
using VeritasLib.Internal;

namespace VeritasLib.Fluent
{
    /// <summary>Regra baseada em um predicado, usada por <c>Must</c>.</summary>
    internal sealed class PredicateRule<T, TField> : IFieldRule<T, TField>
    {
        private readonly Func<T, TField, bool> predicate;

        private PredicateRule(Func<T, TField, bool> predicate) => this.predicate = predicate;

        public string Code => CoreErrorCodes.PredicateInvalid;

        public string DefaultMessage => CoreMessages.PredicateFailed;

        public RuleOutcome Evaluate(T instance, TField value) =>
            predicate(instance, value) ? RuleOutcome.Valid : RuleOutcome.Invalid();

        internal static PredicateRule<T, TField> Create(Func<TField, bool> predicate)
        {
            if (predicate is null)
            {
                throw new ArgumentNullException(nameof(predicate));
            }

            return new PredicateRule<T, TField>((_, value) => predicate(value));
        }

        internal static PredicateRule<T, TField> Create(Func<T, TField, bool> predicate)
        {
            if (predicate is null)
            {
                throw new ArgumentNullException(nameof(predicate));
            }

            return new PredicateRule<T, TField>(predicate);
        }
    }
}
