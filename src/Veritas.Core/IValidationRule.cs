namespace VeritasLib
{
    /// <summary>Regra de validação isolada sobre um alvo, sem saída.</summary>
    /// <typeparam name="T">Tipo do alvo.</typeparam>
    /// <remarks>Cada regra deve ter uma única responsabilidade (SRP). Combine regras com <see cref="CompositeValidator{T}"/>.</remarks>
    public interface IValidationRule<in T>
    {
        /// <summary>Verifica o alvo.</summary>
        /// <param name="target">Alvo a verificar.</param>
        /// <returns>Um sucesso, ou a falha com os erros da regra.</returns>
        Result<Unit> Check(T target);
    }
}
