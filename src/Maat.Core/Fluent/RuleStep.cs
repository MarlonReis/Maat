using System;
using System.Collections.Generic;

namespace MaatLib.Fluent
{
    /// <summary>Passo de regra configurável por <c>WithMessage</c>, <c>WithCode</c> e <c>WithSeverity</c>; monta a mensagem do erro.</summary>
    internal abstract class RuleStep<T, TField> : FieldStep<T, TField>
    {
        private readonly string ruleCode;
        private readonly string defaultMessage;

        protected RuleStep(string ruleCode, string defaultMessage, Func<T, bool> condition, Func<T, string?> message, string? code)
            : base(condition)
        {
            this.ruleCode = ruleCode;
            this.defaultMessage = defaultMessage;
            Message = message;
            Code = code;
        }

        internal Func<T, string?> Message { get; set; }

        internal string? Code { get; set; }

        internal Severity Severity { get; set; }

        /// <summary>Acrescenta o erro quando o resultado é inválido. Devolve <see langword="false"/> quando acrescentou.</summary>
        protected bool Report(T instance, TField value, RuleOutcome outcome, FieldContext context)
        {
            if (outcome.IsValid)
            {
                return true;
            }

            var template = Message(instance) ?? context.MessageProvider.GetMessage(ruleCode) ?? defaultMessage;
            var arguments = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["field"] = context.DisplayName,
                ["value"] = value,
            };
            foreach (var argument in outcome.Arguments)
            {
                arguments[argument.Key] = argument.Value;
            }

            context.Errors.Add(new Error(Code ?? ruleCode, MessageFormatter.Format(template, arguments), context.Path, Severity));
            return false;
        }
    }

    /// <summary>Passo que executa uma <see cref="IFieldRule{T, TField}"/>.</summary>
    internal sealed class SyncRuleStep<T, TField> : RuleStep<T, TField>
    {
        private readonly IFieldRule<T, TField> rule;

        internal SyncRuleStep(IFieldRule<T, TField> rule, Func<T, bool> condition, Func<T, string?> message, string? code)
            : base(rule.Code, rule.DefaultMessage, condition, message, code) => this.rule = rule;

        internal override bool Check(T instance, TField value, FieldContext context) =>
            Report(instance, value, rule.Evaluate(instance, value), context);
    }
}
