using System.Collections;
using VeritasLib.Fluent;
using VeritasLib.Internal;

namespace VeritasLib.Rules
{
    /// <summary>Exige texto não nulo e não vazio.</summary>
    internal sealed class NotEmptyTextRule<T> : IFieldRule<T, string?>
    {
        internal static NotEmptyTextRule<T> Instance { get; } = new NotEmptyTextRule<T>();

        public string Code => CoreErrorCodes.NotEmpty;

        public string DefaultMessage => CoreMessages.NotEmpty;

        public RuleOutcome Evaluate(T instance, string? value) => string.IsNullOrEmpty(value) ? RuleOutcome.Invalid() : RuleOutcome.Valid;
    }

    /// <summary>Exige coleção não nula e com ao menos um item.</summary>
    internal sealed class NotEmptyCollectionRule<T> : IFieldRule<T, IEnumerable?>
    {
        internal static NotEmptyCollectionRule<T> Instance { get; } = new NotEmptyCollectionRule<T>();

        public string Code => CoreErrorCodes.NotEmpty;

        public string DefaultMessage => CoreMessages.NotEmpty;

        public RuleOutcome Evaluate(T instance, IEnumerable? value) =>
            value is object && Collections.HasItems(value) ? RuleOutcome.Valid : RuleOutcome.Invalid();
    }

    /// <summary>Exige texto nulo ou vazio.</summary>
    internal sealed class EmptyTextRule<T> : IFieldRule<T, string?>
    {
        internal static EmptyTextRule<T> Instance { get; } = new EmptyTextRule<T>();

        public string Code => CoreErrorCodes.Empty;

        public string DefaultMessage => CoreMessages.Empty;

        public RuleOutcome Evaluate(T instance, string? value) => string.IsNullOrEmpty(value) ? RuleOutcome.Valid : RuleOutcome.Invalid();
    }

    /// <summary>Exige coleção nula ou sem itens.</summary>
    internal sealed class EmptyCollectionRule<T> : IFieldRule<T, IEnumerable?>
    {
        internal static EmptyCollectionRule<T> Instance { get; } = new EmptyCollectionRule<T>();

        public string Code => CoreErrorCodes.Empty;

        public string DefaultMessage => CoreMessages.Empty;

        public RuleOutcome Evaluate(T instance, IEnumerable? value) =>
            value is object && Collections.HasItems(value) ? RuleOutcome.Invalid() : RuleOutcome.Valid;
    }

    /// <summary>Utilitários de coleções não genéricas.</summary>
    internal static class Collections
    {
        internal static bool HasItems(IEnumerable values)
        {
            foreach (var unused in values)
            {
                return true;
            }

            return false;
        }
    }
}
