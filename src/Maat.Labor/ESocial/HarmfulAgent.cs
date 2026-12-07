using System;
using System.Collections.Generic;
using System.Linq;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial
{
    /// <summary>Agente nocivo do S-2240 (Tabela 24): código <c>00.00.000</c> nos grupos 01 a 05, ou 09.01.001 para ausência de agente nocivo.</summary>
    /// <remarks>
    /// Leiaute S-1.3, S-2240, campo <c>codAgNoc</c>, e Tabela 24 (agentes do Anexo IV do Decreto 3.048/1999): grupo 01 químicos, 02 físicos,
    /// 03 biológicos, 04 associação de agentes e 05 outros; 09.01.001 indica ausência de agente nocivo e não pode ser informado com nenhum outro.
    /// A existência do código na tabela é conferida pelo ambiente nacional; aqui se confere formato e grupo.
    /// </remarks>
    /// <example>
    /// <code>
    /// bool ok = HarmfulAgent.IsValid("02.01.001"); // ruído
    /// </code>
    /// </example>
    public sealed class HarmfulAgent : LaborCode<HarmfulAgent>
    {
        /// <summary>Código de ausência de agente nocivo.</summary>
        public const string Absence = "09.01.001";

        private HarmfulAgent(string value)
            : base(value)
        {
        }

        /// <summary>Grupo do agente: 1 químicos, 2 físicos, 3 biológicos, 4 associação, 5 outros, 9 ausência.</summary>
        public int Group => Value[1] - '0';

        /// <summary>Cria o agente a partir do código.</summary>
        /// <param name="text">Código no formato <c>00.00.000</c>.</param>
        /// <returns>Sucesso com o agente; falha <see cref="ESocialErrorCodes.HarmfulAgent"/> fora do formato, com grupo inexistente ou grupo 09 diferente de 09.01.001.</returns>
        /// <remarks>Leiaute S-1.3, Tabela 24.</remarks>
        public static Result<HarmfulAgent> Create(string? text)
        {
            var value = string.Concat(text, null).Trim();
            var valid = value.Length == 9 && value[2] == '.' && value[5] == '.'
                && Chars.AreDigits(value.Substring(0, 2) + value.Substring(3, 2) + value.Substring(6), 7)
                && (value == Absence || (value[0] == '0' && value[1] >= '1' && value[1] <= '5'));
            return valid ? Result.Success(new HarmfulAgent(value)) : Fail.Format<HarmfulAgent>(ESocialErrorCodes.HarmfulAgent, "código de agente nocivo", text, "00.00.000 da Tabela 24");
        }

        /// <summary>Indica se o texto é um código de agente nocivo válido.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Indica se a lista respeita a exclusividade do código 09.01.001.</summary>
        /// <param name="codes">Códigos informados no S-2240.</param>
        /// <returns><see langword="true"/> quando não há 09.01.001 ou ele é o único código.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="codes"/> é nulo.</exception>
        public static bool IsAbsenceExclusive(IEnumerable<string?> codes)
        {
            var list = Guard.NotNull(codes, nameof(codes)).ToList();
            return !list.Contains(Absence) || list.Count == 1;
        }
    }
}
