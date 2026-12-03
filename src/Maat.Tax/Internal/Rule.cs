using System;
using MaatLib.Fluent;

namespace MaatLib.Tax.Internal
{
    /// <summary>Aplica uma regra de tipo de valor a um campo <c>Nullable&lt;T&gt;</c>: nulo é válido.</summary>
    internal sealed class NullableRule<T, TValue> : IFieldRule<T, TValue?>
        where TValue : struct
    {
        private readonly IFieldRule<T, TValue> inner;

        internal NullableRule(IFieldRule<T, TValue> inner) => this.inner = inner;

        public string Code => inner.Code;

        public string DefaultMessage => inner.DefaultMessage;

        public RuleOutcome Evaluate(T instance, TValue? value) =>
            value.HasValue ? inner.Evaluate(instance, value.Value) : RuleOutcome.Valid;
    }

    /// <summary>Acrescenta uma regra ao construtor, validando o construtor recebido pela extensão.</summary>
    internal static class Apply
    {
        internal static IRuleBuilder<T, TField> Rule<T, TField>(IRuleBuilder<T, TField> builder, IFieldRule<T, TField> rule, string? message, string? code) =>
            NotNull(builder).AddRule(rule, message, code);

        internal static IRuleBuilder<T, TField> Rule<T, TField>(IRuleBuilder<T, TField> builder, IFieldRule<T, TField> rule, Func<T, string> message, string? code) =>
            NotNull(builder).AddRule(rule, message, code);

        internal static IRuleBuilder<T, TValue?> Nullable<T, TValue>(IRuleBuilder<T, TValue?> builder, IFieldRule<T, TValue> rule, string? message, string? code)
            where TValue : struct =>
            NotNull(builder).AddRule(new NullableRule<T, TValue>(rule), message, code);

        internal static IRuleBuilder<T, TValue?> Nullable<T, TValue>(IRuleBuilder<T, TValue?> builder, IFieldRule<T, TValue> rule, Func<T, string> message, string? code)
            where TValue : struct =>
            NotNull(builder).AddRule(new NullableRule<T, TValue>(rule), message, code);

        internal static IRuleBuilder<T, TField> AsyncRule<T, TField>(IRuleBuilder<T, TField> builder, IAsyncFieldRule<T, TField> rule, string? message, string? code) =>
            NotNull(builder).AddAsyncRule(rule, message, code);

        internal static IRuleBuilder<T, TField> AsyncRule<T, TField>(IRuleBuilder<T, TField> builder, IAsyncFieldRule<T, TField> rule, Func<T, string> message, string? code) =>
            NotNull(builder).AddAsyncRule(rule, message, code);

        internal static TBuilder NotNull<TBuilder>(TBuilder builder)
            where TBuilder : class =>
            builder ?? throw new ArgumentNullException(nameof(builder));
    }

    /// <summary>Validação dos argumentos de configuração (erro de programação).</summary>
    internal static class Guard
    {
        internal static TValue NotNull<TValue>(TValue? value, string parameterName)
            where TValue : class =>
            value ?? throw new ArgumentNullException(parameterName);
    }
}
