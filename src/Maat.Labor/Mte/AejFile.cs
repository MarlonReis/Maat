using System;
using System.Collections.Generic;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.Mte
{
    /// <summary>Conferência estrutural do Arquivo Eletrônico de Jornada (AEJ) do programa de tratamento de registro de ponto.</summary>
    /// <remarks>
    /// Portaria MTP 671/2021, Anexo VI. O AEJ tem registros separados por <c>|</c>, cada um começando pelo tipo com 2 dígitos. Conferido: o primeiro
    /// registro é o cabeçalho (tipo 01), o último é o trailer (tipo 99), os tipos aparecem em ordem não decrescente e todo registro tem ao menos um
    /// campo além do tipo. O conteúdo de cada campo é responsabilidade do programa que gera o arquivo.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;int&gt; records = AejFile.Validate(File.ReadAllText("AEJ.txt"));
    /// </code>
    /// </example>
    public static class AejFile
    {
        private static readonly char[] Separator = { '|' };

        /// <summary>Confere o arquivo e conta os registros.</summary>
        /// <param name="content">Conteúdo do arquivo, com quebras de linha CRLF ou LF.</param>
        /// <returns>Sucesso com o número de registros; ou falha <see cref="CltErrorCodes.JourneyFile"/> com um erro por problema, citando a linha.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="content"/> é nulo.</exception>
        public static Result<int> Validate(string content)
        {
            var lines = Lines.Split(Guard.NotNull(content, nameof(content)));
            if (lines.Count < 2 || !lines[0].StartsWith("01|", StringComparison.Ordinal) || !lines[lines.Count - 1].StartsWith("99|", StringComparison.Ordinal))
            {
                return Result.Failure<int>(Error(LaborMessages.AejFrame, 1));
            }

            var errors = new List<Error>();
            var previous = "01";
            for (var index = 1; index < lines.Count; index++)
            {
                var fields = lines[index].Split(Separator);
                var type = fields[0];
                if (fields.Length < 2 || !Chars.AreDigits(type, 2) || string.CompareOrdinal(type, previous) < 0)
                {
                    errors.Add(Error(LaborMessages.AejRecord, index + 1));
                    continue;
                }

                previous = type;
            }

            return errors.Count == 0 ? Result.Success(lines.Count) : Result.Failure<int>(new ErrorCollection(errors));
        }

        private static Error Error(string template, int line) => new Error(CltErrorCodes.JourneyFile, LaborMessages.Format(template, line));
    }
}
