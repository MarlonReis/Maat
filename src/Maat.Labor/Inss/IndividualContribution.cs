using System;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.Inss
{
    /// <summary>Contribuição do contribuinte individual ao INSS (20%, 11% ou 5%) e retenção de 11% pela empresa tomadora.</summary>
    /// <remarks>
    /// Lei 8.212/1991, art. 21, e Lei 10.666/2003, art. 4º. O salário de contribuição do plano normal fica entre o salário mínimo e o teto; os planos
    /// simplificado e MEI incidem sobre o salário mínimo; a retenção da tomadora incide sobre a remuneração até o teto. Arredondamento para 2 casas
    /// (<see cref="MidpointRounding.AwayFromZero"/>).
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;decimal&gt; c = IndividualContribution.Calculate(5000m, IndividualPlan.ServiceToCompany, new DateTime(2026, 3, 1)); // 550.00
    /// </code>
    /// </example>
    public static class IndividualContribution
    {
        /// <summary>Calcula a contribuição com as tabelas embutidas.</summary>
        /// <param name="remuneration">Remuneração do mês, em reais.</param>
        /// <param name="plan">Forma de contribuição.</param>
        /// <param name="competence">Data dentro da competência.</param>
        /// <returns>Sucesso com o valor; falha <see cref="InssErrorCodes.Amount"/> (remuneração negativa ou plano desconhecido) ou <see cref="InssErrorCodes.TableNotFound"/>.</returns>
        public static Result<decimal> Calculate(decimal remuneration, IndividualPlan plan, DateTime competence) =>
            Calculate(remuneration, plan, competence, LaborTables.Embedded);

        /// <summary>Calcula a contribuição com as tabelas informadas.</summary>
        /// <param name="remuneration">Remuneração do mês, em reais.</param>
        /// <param name="plan">Forma de contribuição.</param>
        /// <param name="competence">Data dentro da competência.</param>
        /// <param name="tables">Tabelas do módulo.</param>
        /// <returns>Sucesso com o valor; falha <see cref="InssErrorCodes.Amount"/>, <see cref="InssErrorCodes.TableNotFound"/>, <see cref="CltErrorCodes.WageTableNotFound"/> ou a falha do provedor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<decimal> Calculate(decimal remuneration, IndividualPlan plan, DateTime competence, LaborTables tables)
        {
            Guard.NotNull(tables, nameof(tables));
            if (remuneration < 0m)
            {
                return Fail.Amount<decimal>(InssErrorCodes.Amount, "remuneração", remuneration);
            }

            switch (plan)
            {
                case IndividualPlan.Normal:
                    return tables.FindMinimumWage(competence).Bind(minimum => EmployeeContribution.Ceiling(competence, tables)
                        .Map(ceiling => Money.Percent(Math.Min(Math.Max(remuneration, minimum), ceiling), 20m)));
                case IndividualPlan.Simplified:
                    return tables.FindMinimumWage(competence).Map(minimum => Money.Percent(minimum, 11m));
                case IndividualPlan.Mei:
                    return tables.FindMinimumWage(competence).Map(minimum => Money.Percent(minimum, 5m));
                case IndividualPlan.ServiceToCompany:
                    return EmployeeContribution.Ceiling(competence, tables).Map(ceiling => Money.Percent(Math.Min(remuneration, ceiling), 11m));
                default:
                    return Fail.Amount<decimal>(InssErrorCodes.Amount, "forma de contribuição", (int)plan);
            }
        }
    }
}
