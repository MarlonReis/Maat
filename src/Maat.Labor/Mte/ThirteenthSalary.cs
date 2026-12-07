using System;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.Mte
{
    /// <summary>13º salário: avos do ano, valor proporcional e prazos das parcelas.</summary>
    /// <remarks>
    /// Lei 4.090/1962, art. 1º, § 2º (a fração de 15 dias ou mais de trabalho no mês conta como mês inteiro); Lei 4.749/1965, arts. 1º e 2º (primeira
    /// parcela até 30 de novembro e segunda até 20 de dezembro). Arredondamento para 2 casas.
    /// </remarks>
    /// <example>
    /// <code>
    /// int months = ThirteenthSalary.Months(2026, new DateTime(2026, 3, 17), null); // 10
    /// decimal amount = ThirteenthSalary.Amount(3000m, months).Value; // 2500.00
    /// </code>
    /// </example>
    public static class ThirteenthSalary
    {
        // 15 dias de trabalho: do primeiro ao último dia há 14 dias de distância.
        private const long FifteenDays = 14 * TimeSpan.TicksPerDay;

        /// <summary>Conta os avos do 13º no ano: meses com 15 dias ou mais de contrato.</summary>
        /// <param name="year">Ano.</param>
        /// <param name="admission">Data de admissão.</param>
        /// <param name="termination">Data de término, ou <see langword="null"/> para contrato ativo no fim do ano.</param>
        /// <returns>De 0 a 12.</returns>
        public static int Months(int year, DateTime admission, DateTime? termination)
        {
            var months = 0;
            for (var month = 1; month <= 12; month++)
            {
                var first = new DateTime(year, month, 1);
                var start = Math.Max(admission.Date.Ticks, first.Ticks);
                var end = Math.Min(termination?.Date.Ticks ?? long.MaxValue, first.AddMonths(1).AddDays(-1).Ticks);
                months += end - start >= FifteenDays ? 1 : 0;
            }

            return months;
        }

        /// <summary>Calcula o 13º proporcional.</summary>
        /// <param name="monthlySalary">Remuneração de dezembro, ou a do mês do término.</param>
        /// <param name="months">Avos (0 a 12).</param>
        /// <returns>Sucesso com remuneração / 12 × avos; ou falha <see cref="CltErrorCodes.Amount"/> com valor negativo ou avos fora de 0 a 12.</returns>
        public static Result<decimal> Amount(decimal monthlySalary, int months)
        {
            if (monthlySalary < 0m)
            {
                return Fail.Amount<decimal>(CltErrorCodes.Amount, "remuneração", monthlySalary);
            }

            return months < 0 || months > 12
                ? Fail.Amount<decimal>(CltErrorCodes.Amount, "avos do 13º", months)
                : Result.Success(Money.Round(monthlySalary * months / 12m));
        }

        /// <summary>Prazo da primeira parcela: 30 de novembro.</summary>
        /// <param name="year">Ano.</param>
        /// <returns>30/11 do ano.</returns>
        public static DateTime FirstInstallmentDue(int year) => new DateTime(year, 11, 30);

        /// <summary>Prazo da segunda parcela: 20 de dezembro.</summary>
        /// <param name="year">Ano.</param>
        /// <returns>20/12 do ano.</returns>
        public static DateTime SecondInstallmentDue(int year) => new DateTime(year, 12, 20);
    }
}
