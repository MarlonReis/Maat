namespace VeritasLib.Fluent
{
    /// <summary>Regra aplicada ao valor de um campo pela API fluente.</summary>
    /// <typeparam name="T">Tipo do objeto validado.</typeparam>
    /// <typeparam name="TField">Tipo do campo.</typeparam>
    /// <remarks>
    /// Implementações devem ser imutáveis e thread-safe, ter uma única responsabilidade e considerar válido o valor nulo,
    /// exceto regras de obrigatoriedade. Os módulos expõem cada regra por um método de extensão de <see cref="IRuleBuilder{T, TField}"/>.
    /// </remarks>
    public interface IFieldRule<in T, in TField>
    {
        /// <summary>Código estável do erro, como <c>VER.CPF.INVALID</c>.</summary>
        string Code { get; }

        /// <summary>Modelo da mensagem padrão em pt-BR, com marcadores como <c>{field}</c> e <c>{value}</c>.</summary>
        string DefaultMessage { get; }

        /// <summary>Avalia o valor do campo.</summary>
        /// <param name="instance">Objeto validado, útil para comparar com outros campos.</param>
        /// <param name="value">Valor do campo.</param>
        /// <returns><see cref="RuleOutcome.Valid"/>, ou um resultado inválido com os argumentos da mensagem.</returns>
        RuleOutcome Evaluate(T instance, TField value);
    }
}
