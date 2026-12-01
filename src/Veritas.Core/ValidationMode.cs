namespace VeritasLib
{
    /// <summary>Modo de execução de uma validação fluente.</summary>
    public enum ValidationMode
    {
        /// <summary>Avalia todos os campos e acumula todos os erros. Indicado para formulários. É o padrão.</summary>
        Accumulate = 0,

        /// <summary>Para no primeiro campo com erro. Indicado para processamento em lote.</summary>
        FailFast = 1,
    }
}
