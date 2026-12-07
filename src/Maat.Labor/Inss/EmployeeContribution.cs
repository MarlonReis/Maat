using System;
using System.Collections.Generic;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.Inss
{
    /// <summary>Contribuição progressiva do empregado, do empregado doméstico e do trabalhador avulso ao INSS (7,5% a 14%, até o teto).</summary>
    /// <remarks>
    /// Lei 8.212/1991, art. 20, na redação da EC 103/2019, art. 28; tabelas das Portarias Interministeriais MPS/MF 2/2024, 6/2025 e 13/2026.
    /// Cada faixa incide só sobre a parcela do salário de contribuição dentro dela; a soma é arredondada uma vez, no fim, para 2 casas
    /// (<see cref="MidpointRounding.AwayFromZero"/>). O salário acima do teto contribui só até o teto.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;decimal&gt; inss = EmployeeContribution.Calculate(3000m, new DateTime(2026, 1, 1)); // 248.60
    /// </code>
    /// </example>
    public static class EmployeeContribution
    {
        /// <summary>Calcula a contribuição do empregado com a tabela embutida vigente na competência.</summary>
        /// <param name="salary">Salário de contribuição do mês, em reais.</param>
        /// <param name="competence">Data dentro da competência.</param>
        /// <returns>Sucesso com o valor; falha <see cref="InssErrorCodes.Amount"/> (salário negativo) ou <see cref="InssErrorCodes.TableNotFound"/> (sem tabela vigente).</returns>
        public static Result<decimal> Calculate(decimal salary, DateTime competence) => Calculate(salary, competence, LaborTables.Embedded);

        /// <summary>Calcula a contribuição do empregado com as tabelas informadas.</summary>
        /// <param name="salary">Salário de contribuição do mês, em reais.</param>
        /// <param name="competence">Data dentro da competência.</param>
        /// <param name="tables">Tabelas do módulo.</param>
        /// <returns>Sucesso com o valor; falha <see cref="InssErrorCodes.Amount"/>, <see cref="InssErrorCodes.TableNotFound"/> ou a falha do provedor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<decimal> Calculate(decimal salary, DateTime competence, LaborTables tables)
        {
            Guard.NotNull(tables, nameof(tables));
            return salary < 0m
                ? Fail.Amount<decimal>(InssErrorCodes.Amount, "salário de contribuição", salary)
                : tables.FindInssBrackets(competence).Map(brackets => Progressive(salary, brackets));
        }

        /// <summary>Devolve o teto do salário de contribuição vigente na competência.</summary>
        /// <param name="competence">Data dentro da competência.</param>
        /// <returns>Sucesso com o teto, ou falha <see cref="InssErrorCodes.TableNotFound"/>.</returns>
        public static Result<decimal> Ceiling(DateTime competence) => Ceiling(competence, LaborTables.Embedded);

        /// <summary>Devolve o teto do salário de contribuição vigente na competência, com as tabelas informadas.</summary>
        /// <param name="competence">Data dentro da competência.</param>
        /// <param name="tables">Tabelas do módulo.</param>
        /// <returns>Sucesso com o teto; falha <see cref="InssErrorCodes.TableNotFound"/>; ou a falha do provedor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<decimal> Ceiling(DateTime competence, LaborTables tables) =>
            Guard.NotNull(tables, nameof(tables)).FindInssBrackets(competence).Map(brackets => brackets[brackets.Count - 1].Limit);

        private static decimal Progressive(decimal salary, IReadOnlyList<InssBracket> brackets)
        {
            var total = 0m;
            var floor = 0m;
            foreach (var bracket in brackets)
            {
                total += Math.Max(0m, Math.Min(salary, bracket.Limit) - floor) * bracket.Rate / 100m;
                floor = bracket.Limit;
            }

            return Money.Round(total);
        }
    }
}
