using System;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.Fgts
{
    /// <summary>Código de incidência do FGTS da rubrica (<c>codIncFGTS</c> do S-1010) e a sua compatibilidade com a natureza da rubrica (Tabela 03).</summary>
    /// <remarks>
    /// eSocial S-1.3, S-1010, campo <c>codIncFGTS</c>: 00 (não é base), 11 (base mensal), 12 (base do 13º), 21 (base do aviso prévio indenizado),
    /// 31 (desconto eConsignado), 91, 92 e 93 (incidência suspensa por decisão judicial: mensal, 13º e aviso prévio). Compatibilidade aplicada:
    /// o código 31 é obrigatório e exclusivo da natureza 9253 (validação do XSD); as naturezas do grupo 5000 (13º salário) só admitem 00, 12 e 92;
    /// e os códigos 12 e 92 só cabem nas naturezas do 13º (grupo 5000 e 6001, 13º do aviso prévio indenizado).
    /// </remarks>
    /// <example>
    /// <code>
    /// bool ok = FgtsIncidence.IsCompatible("12", "5001"); // true
    /// </code>
    /// </example>
    public static class FgtsIncidence
    {
        private static readonly string[] Codes = { "00", "11", "12", "21", "31", "91", "92", "93" };

        /// <summary>Indica se o código de incidência existe.</summary>
        /// <param name="code">Código de 2 dígitos.</param>
        /// <returns><see langword="true"/> para 00, 11, 12, 21, 31, 91, 92 ou 93.</returns>
        public static bool IsValid(string? code) => Array.IndexOf(Codes, code) >= 0;

        /// <summary>Indica se o código de incidência é compatível com a natureza da rubrica.</summary>
        /// <param name="code">Código de incidência do FGTS.</param>
        /// <param name="nature">Natureza da rubrica (Tabela 03), com 4 dígitos.</param>
        /// <returns><see langword="true"/> quando o código existe, a natureza tem 4 dígitos e os dois são compatíveis.</returns>
        public static bool IsCompatible(string? code, string? nature)
        {
            if (!IsValid(code) || !(nature is string text) || !Chars.AreDigits(text, 4))
            {
                return false;
            }

            var consigned = text == "9253";
            if (consigned || code == "31")
            {
                return consigned && code == "31";
            }

            var thirteenthGroup = text[0] == '5';
            var thirteenthCode = code == "12" || code == "92";
            return thirteenthCode ? thirteenthGroup || text == "6001" : !thirteenthGroup || code == "00";
        }
    }
}
