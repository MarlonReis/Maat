namespace MaatLib.Tax
{
    /// <summary>Sentido da operação de um código fiscal (CFOP, CST do IPI, CST do PIS/COFINS).</summary>
    /// <remarks>Ajuste SINIEF 07/2001 (CFOP) e IN RFB 1.009/2010 (CST de entrada e de saída).</remarks>
    /// <example>
    /// <code>
    /// bool exit = Cfop.Create("5102").Value.Direction == OperationDirection.Exit; // true
    /// </code>
    /// </example>
    public enum OperationDirection
    {
        /// <summary>Entrada (aquisição, retorno ou devolução recebida).</summary>
        Entry = 0,

        /// <summary>Saída (venda, remessa ou prestação).</summary>
        Exit = 1,
    }
}
