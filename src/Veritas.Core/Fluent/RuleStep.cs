using System;
using System.Collections.Generic;

namespace VeritasLib.Fluent
{
    /// <summary>Passo que executa uma <see cref="IFieldRule{T, TField}"/> e monta a mensagem do erro.</summary>
    internal sealed class RuleStep<T, TField> : FieldStep<T, TField>
    {
        private readonly IFieldRule<T, TField> rule;

        internal RuleStep(IFieldRule<T, TField> rule, Func<T, bool> condition, Func<T, string?> message, string? code)
            : base(condition)
        {
            this.rule = rule;
            Message = message;
            Code = code;
        }

        internal Func<T, string?> Message { get; set; }

        internal string? Code { get; set; }

        internal Severity Severity { get; set; }

        internal override bool Check(T instance, TField value, FieldContext context)
        {
            var outcome = rule.Evaluate(instance, value);
            if (outcome.IsValid)
            {
                return true;
            }

            var template = Message(instance) ?? context.MessageProvider.GetMessage(rule.Code) ?? rule.DefaultMessage;
            var arguments = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["field"] = context.DisplayName,
                ["value"] = value,
            };
            foreach (var argument in outcome.Arguments)
            {
                arguments[argument.Key] = argument.Value;
            }

            context.Errors.Add(new Error(Code ?? rule.Code, MessageFormatter.Format(template, arguments), context.Path, Severity));
            return false;
        }
    }
}
