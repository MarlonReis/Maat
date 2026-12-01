using System;
using VeritasLib.Fluent;

namespace VeritasLib.Rules
{
    /// <summary>Acrescenta uma regra ao construtor, validando o construtor recebido pela extensão.</summary>
    internal static class Apply
    {
        internal static IRuleBuilder<T, TField> Rule<T, TField>(IRuleBuilder<T, TField> builder, IFieldRule<T, TField> rule, string? message, string? code)
        {
            if (builder is null)
            {
                throw new ArgumentNullException(nameof(builder));
            }

            return builder.AddRule(rule, message, code);
        }

        internal static IRuleBuilder<T, TField> Rule<T, TField>(IRuleBuilder<T, TField> builder, IFieldRule<T, TField> rule, Func<T, string> message, string? code)
        {
            if (builder is null)
            {
                throw new ArgumentNullException(nameof(builder));
            }

            return builder.AddRule(rule, message, code);
        }
    }
}
