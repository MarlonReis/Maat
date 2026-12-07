using System.Collections.Generic;

namespace MaatLib.Labor.Internal
{
    /// <summary>Divide o conteúdo de um arquivo texto em linhas, aceitando CRLF e LF e descartando linhas vazias no fim.</summary>
    internal static class Lines
    {
        private static readonly char[] Separators = { '\n' };

        internal static IReadOnlyList<string> Split(string content)
        {
            var lines = new List<string>();
            foreach (var line in content.Split(Separators))
            {
                lines.Add(line.TrimEnd('\r'));
            }

            while (lines.Count > 0 && lines[lines.Count - 1].Length == 0)
            {
                lines.RemoveAt(lines.Count - 1);
            }

            return lines;
        }
    }
}
