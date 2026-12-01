using VeritasLib.Fluent;
using VeritasLib.Internal;

namespace VeritasLib.Rules
{
    /// <summary>Exige valor não nulo. Base de <c>Required</c> para objetos e tipos anuláveis.</summary>
    internal sealed class RequiredRule<T, TField> : IFieldRule<T, TField>
    {
        internal static RequiredRule<T, TField> Instance { get; } = new RequiredRule<T, TField>();

        public string Code => CoreErrorCodes.Required;

        public string DefaultMessage => CoreMessages.Required;

        public RuleOutcome Evaluate(T instance, TField value) => value is null ? RuleOutcome.Invalid() : RuleOutcome.Valid;
    }

    /// <summary>Exige texto não nulo, não vazio e não formado só por espaços.</summary>
    internal sealed class RequiredTextRule<T> : IFieldRule<T, string?>
    {
        internal static RequiredTextRule<T> Instance { get; } = new RequiredTextRule<T>();

        public string Code => CoreErrorCodes.Required;

        public string DefaultMessage => CoreMessages.Required;

        public RuleOutcome Evaluate(T instance, string? value) =>
            string.IsNullOrWhiteSpace(value) ? RuleOutcome.Invalid() : RuleOutcome.Valid;
    }

    /// <summary>Exige valor não nulo.</summary>
    internal sealed class NotNullRule<T, TField> : IFieldRule<T, TField>
    {
        internal static NotNullRule<T, TField> Instance { get; } = new NotNullRule<T, TField>();

        public string Code => CoreErrorCodes.NotNull;

        public string DefaultMessage => CoreMessages.NotNull;

        public RuleOutcome Evaluate(T instance, TField value) => value is null ? RuleOutcome.Invalid() : RuleOutcome.Valid;
    }

    /// <summary>Exige valor nulo.</summary>
    internal sealed class NullRule<T, TField> : IFieldRule<T, TField>
    {
        internal static NullRule<T, TField> Instance { get; } = new NullRule<T, TField>();

        public string Code => CoreErrorCodes.Null;

        public string DefaultMessage => CoreMessages.Null;

        public RuleOutcome Evaluate(T instance, TField value) => value is null ? RuleOutcome.Valid : RuleOutcome.Invalid();
    }
}
