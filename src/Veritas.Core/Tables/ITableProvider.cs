namespace VeritasLib.Tables
{
    /// <summary>Porta para fornecer tabelas de domínio, permitindo usar versões mais novas sem atualizar a biblioteca.</summary>
    /// <remarks>
    /// Os módulos consultam primeiro o provedor do usuário e, em caso de falha, a tabela embutida
    /// (veja <see cref="FallbackTableProvider"/> e <see cref="EmbeddedTableProvider"/>).
    /// </remarks>
    public interface ITableProvider
    {
        /// <summary>Obtém uma tabela pelo nome lógico, como <c>cfop</c> ou <c>ncm</c>.</summary>
        /// <param name="name">Nome lógico da tabela.</param>
        /// <returns>A tabela, ou a falha com o motivo de ela não estar disponível.</returns>
        Result<CsvTable> GetTable(string name);
    }
}
