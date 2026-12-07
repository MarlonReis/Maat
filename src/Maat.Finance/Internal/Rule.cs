using System;
using MaatLib.Fluent;

namespace MaatLib.Finance.Internal
{
    /// <summary>Acrescenta uma regra ao construtor, validando o construtor recebido pela extensão.</summary>
    internal static class Apply
    {
        internal static IRuleBuilder<T, TField> Rule<T, TField>(IRuleBuilder<T, TField> builder, IFieldRule<T, TField> rule, string? message, string? code) =>
            NotNull(builder).AddRule(rule, message, code);

        internal static IRuleBuilder<T, TField> Rule<T, TField>(IRuleBuilder<T, TField> builder, IFieldRule<T, TField> rule, Func<T, string> message, string? code) =>
            NotNull(builder).AddRule(rule, message, code);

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
