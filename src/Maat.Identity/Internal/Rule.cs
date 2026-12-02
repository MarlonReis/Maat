using System;
using MaatLib.Fluent;

namespace MaatLib.Identity.Internal
{
    /// <summary>Base das regras do módulo: nulo é válido; os demais valores passam por <see cref="IsValid"/>.</summary>
    internal abstract class Rule<T, TField> : IFieldRule<T, TField>
    {
        public abstract string Code { get; }

        public abstract string DefaultMessage { get; }

        public RuleOutcome Evaluate(T instance, TField value) =>
            value is null || IsValid(instance, value) ? RuleOutcome.Valid : Describe(instance, value);

        /// <summary>Indica se o valor, que nunca é nulo aqui, é válido.</summary>
        protected abstract bool IsValid(T instance, TField value);

        /// <summary>Monta o resultado inválido, com os argumentos da mensagem.</summary>
        protected virtual RuleOutcome Describe(T instance, TField value) => RuleOutcome.Invalid();
    }

    /// <summary>Regra de texto definida por um código, uma mensagem padrão e um predicado.</summary>
    internal sealed class TextRule<T> : Rule<T, string?>
    {
        private readonly Func<string> message;
        private readonly Func<string, bool> accepts;

        internal TextRule(string code, Func<string> message, Func<string, bool> accepts)
        {
            Code = code;
            this.message = message;
            this.accepts = accepts;
        }

        public override string Code { get; }

        public override string DefaultMessage => message();

        protected override bool IsValid(T instance, string? value) => accepts(value!);
    }

    /// <summary>Regra de tipo de valor definida por um código, uma mensagem padrão e um predicado.</summary>
    internal sealed class ValueRule<T, TValue> : IFieldRule<T, TValue>
        where TValue : struct
    {
        private readonly Func<string> message;
        private readonly Func<TValue, bool> accepts;

        internal ValueRule(string code, Func<string> message, Func<TValue, bool> accepts)
        {
            Code = code;
            this.message = message;
            this.accepts = accepts;
        }

        public string Code { get; }

        public string DefaultMessage => message();

        public RuleOutcome Evaluate(T instance, TValue value) => accepts(value) ? RuleOutcome.Valid : RuleOutcome.Invalid();
    }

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
