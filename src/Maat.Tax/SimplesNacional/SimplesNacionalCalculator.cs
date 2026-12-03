using System;
using System.Collections.Generic;
using MaatLib.Brazil;
using MaatLib.Tax.Internal;

namespace MaatLib.Tax.SimplesNacional
{
    /// <summary>Cálculos do Simples Nacional: alíquota efetiva, valor do DAS, Fator R e prazos das declarações.</summary>
    /// <remarks>
    /// LC 123/2006, art. 18, §1º e §1º-A (alíquota efetiva = (RBT12 × alíquota nominal − parcela a deduzir) ÷ RBT12), §5º-J e §5º-M (Fator R),
    /// art. 21, III (DAS até o dia 20 do mês seguinte), art. 25 (DEFIS) e Resolução CGSN 140/2018, arts. 38, 40, 72 e 109 (PGDAS-D, DEFIS e DASN-SIMEI).
    /// A alíquota efetiva sai em percentual com 4 casas e os valores em reais com 2 casas, sempre com <see cref="MidpointRounding.AwayFromZero"/>.
    /// </remarks>
    /// <example>
    /// <code>
    /// var simples = new SimplesNacionalCalculator();
    /// decimal rate = simples.EffectiveRate(SimplesNacionalAnnex.I, 500000m, new DateTime(2026, 5, 1)).Value; // 6,7280
    /// decimal das = simples.Tax(SimplesNacionalAnnex.I, 500000m, 40000m, new DateTime(2026, 5, 1)).Value;  // 2.691,20
    /// </code>
    /// </example>
    public sealed class SimplesNacionalCalculator
    {
        private readonly TaxTables tables;
        private readonly BusinessCalendar calendar;

        /// <summary>Cria o calculador com as tabelas embutidas e o calendário nacional de feriados.</summary>
        public SimplesNacionalCalculator()
            : this(TaxTables.Embedded, BusinessCalendar.National)
        {
        }

        /// <summary>Cria o calculador com as tabelas e o calendário informados.</summary>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <param name="calendar">Calendário de dias úteis, usado nos prazos.</param>
        /// <exception cref="ArgumentNullException">Algum argumento é nulo.</exception>
        public SimplesNacionalCalculator(TaxTables tables, BusinessCalendar calendar)
        {
            this.tables = Guard.NotNull(tables, nameof(tables));
            this.calendar = Guard.NotNull(calendar, nameof(calendar));
        }

        /// <summary>Calcula a alíquota efetiva do anexo para a RBT12.</summary>
        /// <param name="annex">Anexo da atividade.</param>
        /// <param name="rbt12">Receita bruta dos 12 meses anteriores ao período de apuração; zero no primeiro mês de atividade.</param>
        /// <param name="period">Período de apuração, que escolhe a tabela.</param>
        /// <returns>
        /// A alíquota efetiva em percentual (4 casas), ou a nominal da 1ª faixa quando a RBT12 é zero; ou a falha <see cref="SimplesNacionalErrorCodes.Revenue"/>
        /// (RBT12 negativa), <see cref="SimplesNacionalErrorCodes.Limit"/> (acima da última faixa) ou <see cref="SimplesNacionalErrorCodes.Table"/>.
        /// </returns>
        public Result<decimal> EffectiveRate(SimplesNacionalAnnex annex, decimal rbt12, DateTime period)
        {
            if (rbt12 < 0m)
            {
                return Fail.Amount<decimal>(SimplesNacionalErrorCodes.Revenue, nameof(rbt12), rbt12);
            }

            return tables.FindSimplesNacionalBrackets(annex, period).Bind(brackets => Rate(brackets, rbt12));
        }

        private static Result<decimal> Rate(IReadOnlyList<SimplesNacionalBracket> brackets, decimal rbt12)
        {
            foreach (var bracket in brackets)
            {
                if (rbt12 <= bracket.UpperLimit)
                {
                    return rbt12 == 0m
                        ? Result.Success(bracket.Rate)
                        : Result.Success(Math.Round(((rbt12 * bracket.Rate / 100m) - bracket.Deduction) / rbt12 * 100m, 4, MidpointRounding.AwayFromZero));
                }
            }

            return Fail.With<decimal>(SimplesNacionalErrorCodes.Limit, TaxMessages.SimplesNacionalLimitCreate, rbt12);
        }

        /// <summary>Calcula o valor devido no DAS: receita do mês × alíquota efetiva.</summary>
        /// <param name="annex">Anexo da atividade.</param>
        /// <param name="rbt12">Receita bruta dos 12 meses anteriores.</param>
        /// <param name="monthlyRevenue">Receita bruta do mês no anexo, maior ou igual a zero.</param>
        /// <param name="period">Período de apuração.</param>
        /// <returns>O valor em 2 casas; ou as falhas de <see cref="EffectiveRate"/> e <see cref="SimplesNacionalErrorCodes.Revenue"/>.</returns>
        public Result<decimal> Tax(SimplesNacionalAnnex annex, decimal rbt12, decimal monthlyRevenue, DateTime period) =>
            monthlyRevenue < 0m
                ? Fail.Amount<decimal>(SimplesNacionalErrorCodes.Revenue, nameof(monthlyRevenue), monthlyRevenue)
                : EffectiveRate(annex, rbt12, period).Map(rate => Money.Percent(monthlyRevenue, rate));

        /// <summary>Calcula o Fator R: folha de salários dos 12 meses (com encargos e pró-labore) ÷ RBT12.</summary>
        /// <param name="payroll12">Folha dos 12 meses anteriores, maior ou igual a zero.</param>
        /// <param name="rbt12">Receita bruta dos 12 meses anteriores, maior que zero.</param>
        /// <returns>O Fator R em percentual (4 casas); ou a falha <see cref="SimplesNacionalErrorCodes.Revenue"/>.</returns>
        public static Result<decimal> FactorR(decimal payroll12, decimal rbt12)
        {
            if (payroll12 < 0m)
            {
                return Fail.Amount<decimal>(SimplesNacionalErrorCodes.Revenue, nameof(payroll12), payroll12);
            }

            return rbt12 <= 0m
                ? Fail.Amount<decimal>(SimplesNacionalErrorCodes.Revenue, nameof(rbt12), rbt12)
                : Result.Success(Math.Round(payroll12 / rbt12 * 100m, 4, MidpointRounding.AwayFromZero));
        }

        /// <summary>Escolhe o anexo das atividades sujeitas ao Fator R: III quando o fator é de pelo menos 28%, V nos demais casos.</summary>
        /// <param name="payroll12">Folha dos 12 meses anteriores.</param>
        /// <param name="rbt12">Receita bruta dos 12 meses anteriores.</param>
        /// <param name="period">Período de apuração, que escolhe o percentual mínimo.</param>
        /// <returns>O anexo; ou as falhas de <see cref="FactorR"/> e <see cref="SimplesNacionalErrorCodes.Table"/>.</returns>
        public Result<SimplesNacionalAnnex> AnnexByFactorR(decimal payroll12, decimal rbt12, DateTime period) =>
            FactorR(payroll12, rbt12).Bind(factor => tables.FindSimplesNacionalLimits(period)
                .Map(limits => factor >= limits.FactorR ? SimplesNacionalAnnex.III : SimplesNacionalAnnex.V));

        /// <summary>Prazo do PGDAS-D e do DAS do período: dia 20 do mês seguinte, prorrogado para o próximo dia útil.</summary>
        /// <param name="period">Qualquer data do período de apuração (mês).</param>
        /// <returns>A data de vencimento.</returns>
        public DateTime PgdasDeadline(DateTime period) =>
            calendar.AdjustToBusinessDay(new DateTime(period.Year, period.Month, 20).AddMonths(1));

        /// <summary>Prazo da DEFIS do ano-calendário: 31 de março do ano seguinte, prorrogado para o próximo dia útil.</summary>
        /// <param name="year">Ano-calendário.</param>
        /// <returns>A data-limite.</returns>
        public DateTime DefisDeadline(int year) => calendar.AdjustToBusinessDay(new DateTime(year + 1, 3, 31));

        /// <summary>Prazo da DASN-SIMEI do ano-calendário: 31 de maio do ano seguinte, prorrogado para o próximo dia útil.</summary>
        /// <param name="year">Ano-calendário.</param>
        /// <returns>A data-limite.</returns>
        public DateTime DasnSimeiDeadline(int year) => calendar.AdjustToBusinessDay(new DateTime(year + 1, 5, 31));
    }
}
