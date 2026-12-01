namespace VeritasLib
{
    /// <summary>Gravidade de um <see cref="Error"/>.</summary>
    /// <remarks>
    /// A gravidade é informativa: qualquer erro reportado torna o <see cref="Result{T}"/> uma falha.
    /// O ERP pode usar a gravidade para decidir como exibir ou registrar cada erro.
    /// </remarks>
    public enum Severity
    {
        /// <summary>Erro que impede a operação. É o valor padrão.</summary>
        Error = 0,

        /// <summary>Alerta que merece atenção, mas pode ser aceito pelo usuário.</summary>
        Warning = 1,

        /// <summary>Informação complementar.</summary>
        Information = 2,
    }
}
