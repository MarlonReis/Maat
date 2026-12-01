using System;
using System.Reflection;

namespace VeritasLib.Tables
{
    /// <summary><see cref="ITableProvider"/> que lê tabelas CSV embutidas em um assembly, no recurso <c>{prefixo}.{nome}.csv</c>.</summary>
    public sealed class EmbeddedTableProvider : ITableProvider
    {
        private readonly Assembly assembly;
        private readonly string resourcePrefix;

        /// <summary>Cria o provedor.</summary>
        /// <param name="assembly">Assembly com os recursos.</param>
        /// <param name="resourcePrefix">Prefixo dos recursos, como <c>Veritas.Fiscal.Tabelas</c>.</param>
        /// <exception cref="ArgumentNullException"><paramref name="assembly"/> ou <paramref name="resourcePrefix"/> é nulo.</exception>
        public EmbeddedTableProvider(Assembly assembly, string resourcePrefix)
        {
            this.assembly = assembly ?? throw new ArgumentNullException(nameof(assembly));
            this.resourcePrefix = resourcePrefix ?? throw new ArgumentNullException(nameof(resourcePrefix));
        }

        /// <summary>Lê a tabela embutida.</summary>
        /// <param name="name">Nome lógico da tabela, como <c>cfop</c>.</param>
        /// <returns>A tabela, ou as falhas de <see cref="EmbeddedCsvReader.Read"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="name"/> é nulo.</exception>
        public Result<CsvTable> GetTable(string name)
        {
            if (name is null)
            {
                throw new ArgumentNullException(nameof(name));
            }

            return EmbeddedCsvReader.Read(assembly, resourcePrefix + "." + name + ".csv");
        }
    }
}
