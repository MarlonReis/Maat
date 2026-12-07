using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using MaatLib.Finance.Internal;

namespace MaatLib.Finance.Febraban
{
    /// <summary>Registro lido de um arquivo CNAB: número da linha, leiaute reconhecido e valores dos campos.</summary>
    /// <remarks>Os valores são o texto bruto de cada posição, sem remover zeros nem espaços, para não perder informação do leiaute.</remarks>
    public sealed class CnabRecord
    {
        internal CnabRecord(int lineNumber, CnabRecordLayout layout, IReadOnlyDictionary<string, string> fields)
        {
            LineNumber = lineNumber;
            Layout = layout;
            Fields = fields;
        }

        /// <summary>Número da linha no arquivo, a partir de 1.</summary>
        public int LineNumber { get; }

        /// <summary>Leiaute do registro.</summary>
        public CnabRecordLayout Layout { get; }

        /// <summary>Valores dos campos, pelo nome.</summary>
        public IReadOnlyDictionary<string, string> Fields { get; }
    }

    /// <summary>Totais de um arquivo CNAB conferido.</summary>
    public sealed class CnabSummary
    {
        internal CnabSummary(int records, int batches, int details)
        {
            Records = records;
            Batches = batches;
            Details = details;
        }

        /// <summary>Quantidade de registros (linhas).</summary>
        public int Records { get; }

        /// <summary>Quantidade de lotes.</summary>
        public int Batches { get; }

        /// <summary>Quantidade de registros de detalhe.</summary>
        public int Details { get; }
    }

    /// <summary>Leitor de arquivos CNAB 240 e 400 em streaming, guiado por um <see cref="CnabLayout"/> declarado em dados.</summary>
    /// <remarks>
    /// FEBRABAN, Layout Padrão CNAB 240 versão 10.11, e manuais CNAB 400 dos bancos. <see cref="ReadRecords"/> lê uma linha por vez do
    /// <see cref="TextReader"/>, sem carregar o arquivo; <see cref="Validate"/> confere também a estrutura: header de arquivo na primeira linha,
    /// trailer na última, lotes abertos e fechados em ordem, totais dos trailers e sequenciais.
    /// </remarks>
    /// <example>
    /// <code>
    /// using var reader = new StreamReader(path, Encoding.GetEncoding("ISO-8859-1"));
    /// Result&lt;CnabSummary&gt; summary = CnabReader.Validate(reader, CnabLayouts.Febraban240);
    /// </code>
    /// </example>
    public static class CnabReader
    {
        /// <summary>Lê os registros, um por linha, devolvendo para cada linha o registro ou o erro de tamanho, de tipo ou de campo numérico.</summary>
        /// <param name="reader">Leitor do arquivo.</param>
        /// <param name="layout">Leiaute.</param>
        /// <returns>
        /// Um resultado por linha: o registro; ou falha <see cref="CnabErrorCodes.Length"/>, <see cref="CnabErrorCodes.Record"/> (nenhum registro do
        /// leiaute reconhece a linha) ou <see cref="CnabErrorCodes.Numeric"/> (campo numérico com outro caractere), com a linha na mensagem.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="reader"/> ou <paramref name="layout"/> é nulo.</exception>
        public static IEnumerable<Result<CnabRecord>> ReadRecords(TextReader reader, CnabLayout layout)
        {
            Guard.NotNull(reader, nameof(reader));
            Guard.NotNull(layout, nameof(layout));
            return Read(reader, layout);
        }

        /// <summary>Lê o arquivo inteiro em streaming e confere registros e estrutura, acumulando os erros.</summary>
        /// <param name="reader">Leitor do arquivo.</param>
        /// <param name="layout">Leiaute.</param>
        /// <returns>
        /// Sucesso com os totais; ou as falhas de <see cref="ReadRecords"/> e as falhas <see cref="CnabErrorCodes.Empty"/>, <see cref="CnabErrorCodes.Order"/>,
        /// <see cref="CnabErrorCodes.Count"/> e <see cref="CnabErrorCodes.Sequence"/>.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="reader"/> ou <paramref name="layout"/> é nulo.</exception>
        public static Result<CnabSummary> Validate(TextReader reader, CnabLayout layout)
        {
            var state = new State(layout);
            foreach (var result in ReadRecords(reader, layout))
            {
                state.Add(result);
            }

            return state.Finish();
        }

        private static IEnumerable<Result<CnabRecord>> Read(TextReader reader, CnabLayout layout)
        {
            var lineNumber = 0;
            for (var line = reader.ReadLine(); line is object; line = reader.ReadLine())
            {
                lineNumber++;
                yield return Parse(line, lineNumber, layout);
            }
        }

        private static Result<CnabRecord> Parse(string line, int lineNumber, CnabLayout layout)
        {
            if (line.Length != layout.RecordLength)
            {
                return Fail.With<CnabRecord>(CnabErrorCodes.Length, FinanceMessages.CnabLengthCreate, lineNumber, line.Length, layout.RecordLength);
            }

            var record = layout.Records.FirstOrDefault(candidate => candidate.Matches(line));
            if (record is null)
            {
                return Fail.With<CnabRecord>(CnabErrorCodes.Record, FinanceMessages.CnabRecordCreate, lineNumber);
            }

            var fields = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var field in record.Fields)
            {
                var value = line.Substring(field.Start - 1, field.Length);
                if (field.Type == CnabFieldType.Numeric && !Chars.AreDigits(value, field.Length))
                {
                    return Fail.With<CnabRecord>(CnabErrorCodes.Numeric, FinanceMessages.CnabNumericCreate, lineNumber, field.Name);
                }

                fields[field.Name] = value;
            }

            return Result.Success(new CnabRecord(lineNumber, record, fields));
        }

        /// <summary>Estado da conferência da estrutura, atualizado registro a registro.</summary>
        private sealed class State
        {
            private readonly CnabLayout layout;
            private readonly List<Error> errors = new List<Error>();
            private int lines;
            private int batches;
            private int details;
            private int batchLines;
            private int batchDetails;
            private bool inBatch;
            private CnabRecordRole? lastRole;

            internal State(CnabLayout layout) => this.layout = layout;

            internal void Add(Result<CnabRecord> result)
            {
                lines++;
                if (!result.TryGetValue(out var record))
                {
                    errors.AddRange(result.Errors);
                    lastRole = null;
                    return;
                }

                var role = record.Layout.Role;
                CheckOrder(role, record.LineNumber);
                CheckNumber(record, "Sequencial", lines);
                if (role == CnabRecordRole.BatchHeader)
                {
                    inBatch = true;
                    batches++;
                    batchLines = 0;
                    batchDetails = 0;
                }

                batchLines++;
                if (role == CnabRecordRole.Detail)
                {
                    details++;
                    batchDetails++;
                    CheckNumber(record, "SequencialLote", batchDetails);
                }

                if (role == CnabRecordRole.BatchTrailer)
                {
                    inBatch = false;
                    CheckCount(record, "QuantidadeRegistros", batchLines);
                }

                if (role == CnabRecordRole.FileTrailer)
                {
                    CheckCount(record, "QuantidadeRegistros", lines);
                    CheckCount(record, "QuantidadeLotes", batches);
                }

                lastRole = role;
            }

            internal Result<CnabSummary> Finish()
            {
                if (lines == 0)
                {
                    errors.Add(new Error(CnabErrorCodes.Empty, FinanceMessages.CnabEmptyCreate));
                }
                else if (lastRole != CnabRecordRole.FileTrailer || inBatch)
                {
                    errors.Add(new Error(CnabErrorCodes.Order, FinanceMessages.Format(FinanceMessages.CnabOrderCreate, lines)));
                }

                return errors.Count == 0 ? Result.Success(new CnabSummary(lines, batches, details)) : Result.Failure<CnabSummary>(new ErrorCollection(errors));
            }

            private void CheckOrder(CnabRecordRole role, int lineNumber)
            {
                var first = lineNumber == 1;
                var valid = role switch
                {
                    CnabRecordRole.FileHeader => first,
                    CnabRecordRole.BatchHeader => !first && !inBatch,
                    CnabRecordRole.FileTrailer => !first && !inBatch,
                    CnabRecordRole.BatchTrailer => inBatch,
                    _ => !first && inBatch == layout.UsesBatches,
                };
                if (!valid || lastRole == CnabRecordRole.FileTrailer)
                {
                    errors.Add(new Error(CnabErrorCodes.Order, FinanceMessages.Format(FinanceMessages.CnabOrderCreate, lineNumber)));
                }
            }

            private void CheckNumber(CnabRecord record, string field, int expected)
            {
                if (record.Fields.TryGetValue(field, out var value) && Number(value) != expected)
                {
                    errors.Add(new Error(CnabErrorCodes.Sequence, FinanceMessages.Format(FinanceMessages.CnabSequenceCreate, record.LineNumber, field, expected)));
                }
            }

            private void CheckCount(CnabRecord record, string field, int expected)
            {
                if (record.Fields.TryGetValue(field, out var value) && Number(value) != expected)
                {
                    errors.Add(new Error(CnabErrorCodes.Count, FinanceMessages.Format(FinanceMessages.CnabCountCreate, record.LineNumber, field, expected)));
                }
            }

            private static int Number(string digits) => int.Parse(digits, NumberStyles.None, CultureInfo.InvariantCulture);
        }
    }

    /// <summary>Ocorrência (código de movimento) do retorno CNAB.</summary>
    /// <remarks>FEBRABAN, Layout Padrão CNAB 240, Nota 6; códigos próprios de cada banco vêm da tabela <c>cnab-ocorrencias</c>.</remarks>
    public sealed class CnabOccurrence
    {
        internal CnabOccurrence(string bankCode, string code, string description)
        {
            BankCode = bankCode;
            Code = code;
            Description = description;
        }

        /// <summary>Banco dono do código, ou <c>000</c> para o padrão FEBRABAN.</summary>
        public string BankCode { get; }

        /// <summary>Código da ocorrência.</summary>
        public string Code { get; }

        /// <summary>Descrição.</summary>
        public string Description { get; }
    }
}
