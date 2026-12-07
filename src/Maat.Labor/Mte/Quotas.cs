using System;

namespace MaatLib.Labor.Mte
{
    /// <summary>Cotas legais de contratação: aprendizes (5% a 15%) e pessoas com deficiência ou reabilitadas (2% a 5%).</summary>
    /// <remarks>
    /// CLT, art. 429 e § 1º: aprendizes entre 5% e 15% dos empregados cujas funções demandam formação profissional, e a fração de unidade dá lugar a
    /// um aprendiz; microempresas e empresas de pequeno porte são dispensadas (LC 123/2006, art. 51, III). Lei 8.213/1991, art. 93: empresas com 100 ou
    /// mais empregados preenchem 2% (até 200), 3% (201 a 500), 4% (501 a 1.000) ou 5% (mais de 1.000) dos cargos com pessoas com deficiência ou
    /// reabilitadas, arredondando a fração para cima.
    /// </remarks>
    /// <example>
    /// <code>
    /// int minimum = Quotas.MinimumApprentices(45); // 3
    /// int pcd = Quotas.RequiredDisabledEmployees(350); // 11
    /// </code>
    /// </example>
    public static class Quotas
    {
        /// <summary>Mínimo de aprendizes.</summary>
        /// <param name="employeesRequiringTraining">Empregados em funções que demandam formação profissional (CBO).</param>
        /// <returns>5% arredondado para cima; zero quando não há empregados.</returns>
        public static int MinimumApprentices(int employeesRequiringTraining) => Percent(employeesRequiringTraining, 5, true);

        /// <summary>Máximo de aprendizes.</summary>
        /// <param name="employeesRequiringTraining">Empregados em funções que demandam formação profissional (CBO).</param>
        /// <returns>15% arredondado para baixo, mas nunca abaixo do mínimo.</returns>
        public static int MaximumApprentices(int employeesRequiringTraining) =>
            Math.Max(Percent(employeesRequiringTraining, 15, false), MinimumApprentices(employeesRequiringTraining));

        /// <summary>Número mínimo de empregados com deficiência ou reabilitados.</summary>
        /// <param name="employees">Total de empregados da empresa.</param>
        /// <returns>Zero abaixo de 100 empregados; senão 2%, 3%, 4% ou 5%, arredondado para cima.</returns>
        public static int RequiredDisabledEmployees(int employees)
        {
            if (employees < 100)
            {
                return 0;
            }

            var rate = employees <= 200 ? 2 : employees <= 500 ? 3 : employees <= 1000 ? 4 : 5;
            return Percent(employees, rate, true);
        }

        private static int Percent(int total, int rate, bool roundUp)
        {
            var product = Math.Max(total, 0) * rate;
            return (product / 100) + (roundUp && product % 100 > 0 ? 1 : 0);
        }
    }
}
