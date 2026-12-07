using System;
using System.Collections.Generic;
using System.Globalization;
using MaatLib.Algorithms;
using MaatLib.Identity.ReceitaFederal;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.Mte
{
    /// <summary>Conferência estrutural do Arquivo-Fonte de Dados (AFD) do ponto eletrônico.</summary>
    /// <remarks>
    /// Portaria MTP 671/2021, Anexo V (leiaute 003). Conferido: cabeçalho (NSR 000000000, tipo 1) na primeira linha e trailer (NSR 999999999) na
    /// última; NSR dos demais registros com 9 dígitos, em sequência a partir de 1; tipo de registro de 2 a 7; marcações do tipo 3 (REP-C e REP-A) com
    /// 50 posições, data e hora <c>AAAA-MM-ddThh:mm:00-0300</c>, CPF válido e, no REP-C, CRC-16 (CCITT) das 46 primeiras posições; marcações do tipo 7
    /// (REP-P) com 137 posições, data e hora, CPF e hash SHA-256 em hexadecimal. A assinatura digital do arquivo (CAdES) fica fora da biblioteca.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;int&gt; markings = AfdFile.Validate(File.ReadAllText("AFD.txt"), RepType.RepC);
    /// </code>
    /// </example>
    public static class AfdFile
    {
        private const int MarkingLength = 50;
        private const int RepPMarkingLength = 137;

        /// <summary>Confere o arquivo e conta as marcações.</summary>
        /// <param name="content">Conteúdo do arquivo, com quebras de linha CRLF ou LF.</param>
        /// <param name="rep">Tipo do registrador que gerou o arquivo.</param>
        /// <returns>Sucesso com o número de marcações; ou falha <see cref="CltErrorCodes.TimeClockFile"/> com um erro por problema, citando a linha.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="content"/> é nulo.</exception>
        public static Result<int> Validate(string content, RepType rep)
        {
            var lines = Lines.Split(Guard.NotNull(content, nameof(content)));
            var errors = new List<Error>();
            if (lines.Count < 2 || !lines[0].StartsWith("0000000001", StringComparison.Ordinal) || !lines[lines.Count - 1].StartsWith("999999999", StringComparison.Ordinal))
            {
                return Invalid(LaborMessages.AfdFrame, 1);
            }

            var markings = 0;
            for (var index = 1; index < lines.Count - 1; index++)
            {
                var line = lines[index];
                var number = index + 1;
                if (line.Length < 10 || line.Substring(0, 9) != index.ToString("D9", CultureInfo.InvariantCulture))
                {
                    errors.Add(Error(LaborMessages.AfdSequence, number));
                    continue;
                }

                var type = line[9];
                if (type == '3' || type == '7')
                {
                    markings++;
                    if (!IsMarking(line, type, rep))
                    {
                        errors.Add(Error(LaborMessages.AfdMarking, number));
                    }
                }
                else if (type < '2' || type > '6')
                {
                    errors.Add(Error(LaborMessages.AfdType, number));
                }
            }

            return errors.Count == 0 ? Result.Success(markings) : Result.Failure<int>(new ErrorCollection(errors));
        }

        private static bool IsMarking(string line, char type, RepType rep)
        {
            if (type == '7')
            {
                return rep == RepType.RepP && line.Length == RepPMarkingLength && IsTimestamp(line.Substring(10, 24)) && IsCpf(line.Substring(34, 12))
                    && IsTimestamp(line.Substring(46, 24)) && IsHex(line.Substring(73, 64));
            }

            return rep != RepType.RepP && line.Length == MarkingLength && IsTimestamp(line.Substring(10, 24)) && IsCpf(line.Substring(34, 12))
                && (rep == RepType.RepA || Crc16Ccitt.ComputeHex(line.Substring(0, 46)) == line.Substring(46, 4));
        }

        // Data e hora no formato da portaria, com o fuso sem dois-pontos: 2026-03-02T08:00:00-0300.
        private static bool IsTimestamp(string text) =>
            DateTime.TryParseExact(text.Substring(0, 19), "yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out _)
            && (text[19] == '-' || text[19] == '+') && Chars.AreDigits(text.Substring(20), 4);

        // O CPF ocupa 12 posições, com zero à esquerda.
        private static bool IsCpf(string text) => text[0] == '0' && Cpf.IsValid(text.Substring(1));

        private static bool IsHex(string text)
        {
            foreach (var character in text)
            {
                if (!Chars.IsDigit(character) && (character < 'a' || character > 'f') && (character < 'A' || character > 'F'))
                {
                    return false;
                }
            }

            return true;
        }

        private static Error Error(string template, int line) => new Error(CltErrorCodes.TimeClockFile, LaborMessages.Format(template, line));

        private static Result<int> Invalid(string template, int line) => Result.Failure<int>(Error(template, line));
    }
}
