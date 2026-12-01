using System;

namespace VeritasLib.Tables
{
    /// <summary><see cref="ITableProvider"/> que tenta um provedor principal e, se ele falhar, usa o provedor reserva.</summary>
    /// <example>
    /// <code>
    /// ITableProvider tabelas = new FallbackTableProvider(provedorDoErp, new EmbeddedTableProvider(assembly, "Veritas.Fiscal.Tabelas"));
    /// </code>
    /// </example>
    public sealed class FallbackTableProvider : ITableProvider
    {
        private readonly ITableProvider primary;
        private readonly ITableProvider fallback;

        /// <summary>Cria o provedor.</summary>
        /// <param name="primary">Provedor consultado primeiro, como o do ERP com tabelas atualizadas.</param>
        /// <param name="fallback">Provedor usado quando o principal falha, como as tabelas embutidas.</param>
        /// <exception cref="ArgumentNullException">Algum provedor é nulo.</exception>
        public FallbackTableProvider(ITableProvider primary, ITableProvider fallback)
        {
            this.primary = primary ?? throw new ArgumentNullException(nameof(primary));
            this.fallback = fallback ?? throw new ArgumentNullException(nameof(fallback));
        }

        /// <summary>Obtém a tabela do provedor principal ou, se ele falhar, do reserva.</summary>
        /// <param name="name">Nome lógico da tabela.</param>
        /// <returns>A tabela do principal, ou o resultado do reserva.</returns>
        public Result<CsvTable> GetTable(string name)
        {
            var result = primary.GetTable(name);
            return result.IsSuccess ? result : fallback.GetTable(name);
        }
    }
}
