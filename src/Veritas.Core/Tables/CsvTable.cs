using System;
using System.Collections.Generic;

namespace VeritasLib.Tables
{
    /// <summary>Conteúdo de um CSV lido por <see cref="EmbeddedCsvReader"/>: metadados, colunas e linhas.</summary>
    /// <remarks>Imutável. Todas as linhas têm a mesma quantidade de colunas do cabeçalho.</remarks>
    public sealed class CsvTable
    {
        internal CsvTable(IReadOnlyDictionary<string, string> metadata, IReadOnlyList<string> columns, IReadOnlyList<IReadOnlyList<string>> rows)
        {
            Metadata = metadata;
            Columns = columns;
            Rows = rows;
        }

        /// <summary>Metadados das linhas iniciadas por <c>#</c>, no formato <c># chave: valor</c>, como a fonte e a data da tabela.</summary>
        public IReadOnlyDictionary<string, string> Metadata { get; }

        /// <summary>Nomes das colunas, na ordem do cabeçalho.</summary>
        public IReadOnlyList<string> Columns { get; }

        /// <summary>Linhas de dados, sem o cabeçalho.</summary>
        public IReadOnlyList<IReadOnlyList<string>> Rows { get; }

        /// <summary>Obtém a posição de uma coluna pelo nome, com comparação ordinal.</summary>
        /// <param name="column">Nome da coluna.</param>
        /// <returns>A posição, a partir de zero, ou -1 quando a coluna não existe.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="column"/> é nulo.</exception>
        public int IndexOf(string column)
        {
            if (column is null)
            {
                throw new ArgumentNullException(nameof(column));
            }

            for (var index = 0; index < Columns.Count; index++)
            {
                if (string.Equals(Columns[index], column, StringComparison.Ordinal))
                {
                    return index;
                }
            }

            return -1;
        }
    }
}
