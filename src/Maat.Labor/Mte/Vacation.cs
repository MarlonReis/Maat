using System;
using System.Collections.Generic;
using System.Linq;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.Mte
{
    /// <summary>Férias: dias de direito pelas faltas, remuneração com o terço constitucional e regras do fracionamento.</summary>
    /// <remarks>
    /// CLT, art. 130 (30 dias com até 5 faltas injustificadas, 24 com 6 a 14, 18 com 15 a 23, 12 com 24 a 32 e nenhum acima de 32); CF, art. 7º, XVII
    /// (um terço a mais); CLT, art. 134, § 1º, na redação da Lei 13.467/2017 (até três períodos, um com pelo menos 14 dias corridos e os demais com
    /// pelo menos 5). Arredondamento para 2 casas.
    /// </remarks>
    /// <example>
    /// <code>
    /// int days = Vacation.EntitledDays(8); // 24
    /// decimal pay = Vacation.Pay(3000m, 30).Value; // 4000.00
    /// </code>
    /// </example>
    public static class Vacation
    {
        /// <summary>Dias de férias a que o empregado tem direito pelas faltas injustificadas do período aquisitivo.</summary>
        /// <param name="unjustifiedAbsences">Faltas injustificadas.</param>
        /// <returns>30, 24, 18, 12 ou 0.</returns>
        public static int EntitledDays(int unjustifiedAbsences)
        {
            if (unjustifiedAbsences <= 5)
            {
                return 30;
            }

            if (unjustifiedAbsences <= 14)
            {
                return 24;
            }

            if (unjustifiedAbsences <= 23)
            {
                return 18;
            }

            return unjustifiedAbsences <= 32 ? 12 : 0;
        }

        /// <summary>Calcula a remuneração das férias com o terço constitucional.</summary>
        /// <param name="monthlySalary">Salário mensal.</param>
        /// <param name="days">Dias de férias gozados (1 a 30).</param>
        /// <returns>Sucesso com salário / 30 × dias × 4/3; ou falha <see cref="CltErrorCodes.Amount"/> com salário negativo ou dias fora de 1 a 30.</returns>
        public static Result<decimal> Pay(decimal monthlySalary, int days)
        {
            if (monthlySalary < 0m)
            {
                return Fail.Amount<decimal>(CltErrorCodes.Amount, "salário", monthlySalary);
            }

            return days < 1 || days > 30
                ? Fail.Amount<decimal>(CltErrorCodes.Amount, "dias de férias", days)
                : Result.Success(Money.Round(monthlySalary * days * 4m / 90m));
        }

        /// <summary>Indica se o fracionamento respeita o art. 134, § 1º, da CLT.</summary>
        /// <param name="periods">Dias de cada período.</param>
        /// <returns><see langword="true"/> com 1 a 3 períodos, um deles com 14 dias ou mais e todos com 5 dias ou mais.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="periods"/> é nulo.</exception>
        public static bool IsValidSplit(IEnumerable<int> periods)
        {
            var list = Guard.NotNull(periods, nameof(periods)).ToList();
            return list.Count >= 1 && list.Count <= 3 && list.Max() >= 14 && list.Min() >= 5;
        }
    }
}
