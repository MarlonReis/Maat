using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using VeritasLib.Internal;

namespace VeritasLib.Tables
{
    /// <summary>Leitor de CSV próprio, sem pacotes externos, para tabelas embutidas como recurso.</summary>
    /// <remarks>
    /// <para>Formato: UTF-8, separador <c>;</c>, primeira linha de dados como cabeçalho, campos entre aspas duplas quando
    /// contêm <c>;</c>, aspas ou quebras de linha (aspas internas duplicadas, como no RFC 4180).</para>
    /// <para>Linhas iniciadas por <c>#</c> são metadados no formato <c># chave: valor</c>, usados para registrar a fonte e a data
    /// da tabela, como <c># fonte: Receita Federal</c> e <c># data: 2026-01-01</c>. Linhas vazias são ignoradas.</para>
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;CsvTable&gt; tabela = EmbeddedCsvReader.Read(typeof(MeuModulo).Assembly, "Veritas.Fiscal.Tabelas.cfop.csv");
    /// </code>
    /// </example>
    public static class EmbeddedCsvReader
    {
        private const char Separator = ';';
        private const char Quote = '"';
        private const char Comment = '#';
        private const char NewLine = '\n';
        private const char CarriageReturn = '\r';

        private static readonly char[] MetadataSeparator = { ':' };

        /// <summary>Lê um CSV de um recurso embutido.</summary>
        /// <param name="assembly">Assembly que contém o recurso.</param>
        /// <param name="resourceName">Nome completo do recurso.</param>
        /// <returns>
        /// A tabela; ou a falha <see cref="CoreErrorCodes.CsvResourceNotFound"/> quando o recurso não existe, ou as falhas de <see cref="Parse"/>.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="assembly"/> ou <paramref name="resourceName"/> é nulo.</exception>
        public static Result<CsvTable> Read(Assembly assembly, string resourceName)
        {
            if (assembly is null)
            {
                throw new ArgumentNullException(nameof(assembly));
            }

            if (resourceName is null)
            {
                throw new ArgumentNullException(nameof(resourceName));
            }

            using (var stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream is null)
                {
                    return Result.Failure<CsvTable>(
                        CoreErrorCodes.CsvResourceNotFound,
                        CoreMessages.Format(CoreMessages.CsvResourceNotFound, resourceName));
                }

                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    return Parse(reader.ReadToEnd());
                }
            }
        }

        /// <summary>Interpreta o conteúdo de um CSV.</summary>
        /// <param name="content">Conteúdo do CSV.</param>
        /// <returns>
        /// A tabela; ou a falha <see cref="CoreErrorCodes.CsvMissingHeader"/> quando não há cabeçalho,
        /// <see cref="CoreErrorCodes.CsvUnterminatedQuote"/> quando há aspas sem fechamento, ou
        /// <see cref="CoreErrorCodes.CsvColumnCountMismatch"/> para cada linha com quantidade de colunas diferente do cabeçalho.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="content"/> é nulo.</exception>
        public static Result<CsvTable> Parse(string content)
        {
            if (content is null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            var metadata = new Dictionary<string, string>(StringComparer.Ordinal);
            var records = new List<KeyValuePair<int, List<string>>>();
            var cursor = new Cursor(content);
            while (!cursor.AtEnd)
            {
                var line = cursor.Line;
                if (cursor.Current == Comment)
                {
                    ReadMetadata(cursor, metadata);
                }
                else if (cursor.Current == NewLine || cursor.Current == CarriageReturn)
                {
                    cursor.Advance();
                }
                else
                {
                    var fields = ReadRecord(cursor);
                    if (fields is null)
                    {
                        return Result.Failure<CsvTable>(
                            CoreErrorCodes.CsvUnterminatedQuote,
                            CoreMessages.Format(CoreMessages.CsvUnterminatedQuote, line));
                    }

                    records.Add(new KeyValuePair<int, List<string>>(line, fields));
                }
            }

            return Build(metadata, records);
        }

        private static Result<CsvTable> Build(Dictionary<string, string> metadata, List<KeyValuePair<int, List<string>>> records)
        {
            if (records.Count == 0)
            {
                return Result.Failure<CsvTable>(CoreErrorCodes.CsvMissingHeader, CoreMessages.CsvMissingHeader);
            }

            var columns = records[0].Value;
            var rows = new List<IReadOnlyList<string>>();
            var errors = new List<Error>();
            foreach (var record in records.GetRange(1, records.Count - 1))
            {
                if (record.Value.Count != columns.Count)
                {
                    errors.Add(new Error(
                        CoreErrorCodes.CsvColumnCountMismatch,
                        CoreMessages.Format(CoreMessages.CsvColumnCount, record.Key, columns.Count, record.Value.Count)));
                }

                rows.Add(record.Value.AsReadOnly());
            }

            return errors.Count == 0
                ? Result.Success(new CsvTable(metadata, columns.AsReadOnly(), rows.AsReadOnly()))
                : Result.Failure<CsvTable>(new ErrorCollection(errors));
        }

        private static void ReadMetadata(Cursor cursor, Dictionary<string, string> metadata)
        {
            cursor.Advance();
            var text = new StringBuilder();
            while (!cursor.AtEnd && cursor.Current != NewLine)
            {
                text.Append(cursor.Current);
                cursor.Advance();
            }

            var parts = text.ToString().Split(MetadataSeparator, 2);
            var key = parts[0].Trim();
            if (parts.Length == 2 && key.Length != 0)
            {
                metadata[key] = parts[1].Trim();
            }
        }

        private static List<string>? ReadRecord(Cursor cursor)
        {
            var fields = new List<string>();
            var field = new StringBuilder();
            var quoted = false;
            while (!cursor.AtEnd && (quoted || cursor.Current != NewLine))
            {
                var character = cursor.Current;
                cursor.Advance();
                if (character == Quote)
                {
                    if (quoted && !cursor.AtEnd && cursor.Current == Quote)
                    {
                        field.Append(Quote);
                        cursor.Advance();
                    }
                    else
                    {
                        quoted = !quoted;
                    }
                }
                else if (!quoted && character == Separator)
                {
                    fields.Add(field.ToString());
                    field.Clear();
                }
                else if (quoted || character != CarriageReturn)
                {
                    field.Append(character);
                }
            }

            fields.Add(field.ToString());
            return quoted ? null : fields;
        }

        /// <summary>Posição de leitura no conteúdo, com a contagem de linhas.</summary>
        private sealed class Cursor
        {
            private readonly string content;
            private int position;

            internal Cursor(string content) => this.content = content;

            internal bool AtEnd => position == content.Length;

            internal char Current => content[position];

            internal int Line { get; private set; } = 1;

            internal void Advance()
            {
                Line += Current == NewLine ? 1 : 0;
                position++;
            }
        }
    }
}
