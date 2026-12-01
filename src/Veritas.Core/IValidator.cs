namespace VeritasLib
{
    /// <summary>Valida uma entrada e devolve uma saída tipada no padrão Either.</summary>
    /// <typeparam name="TInput">Tipo da entrada.</typeparam>
    /// <typeparam name="TOutput">Tipo da saída em caso de sucesso.</typeparam>
    /// <remarks>Implementações devem ser imutáveis, thread-safe e intercambiáveis (princípio de Liskov).</remarks>
    public interface IValidator<in TInput, TOutput>
    {
        /// <summary>Valida a entrada.</summary>
        /// <param name="input">Entrada a validar.</param>
        /// <returns>O sucesso com a saída, ou a falha com os erros encontrados.</returns>
        Result<TOutput> Validate(TInput input);
    }
}
