namespace MaatLib.Labor.Inss
{
    /// <summary>Forma de contribuição do contribuinte individual ao INSS.</summary>
    /// <remarks>Lei 8.212/1991, art. 21 (20%, plano simplificado de 11% e MEI de 5%), e Lei 10.666/2003, art. 4º (11% retidos pela empresa tomadora).</remarks>
    /// <example>
    /// <code>
    /// Result&lt;decimal&gt; c = IndividualContribution.Calculate(5000m, IndividualPlan.ServiceToCompany, new DateTime(2026, 3, 1));
    /// </code>
    /// </example>
    public enum IndividualPlan
    {
        /// <summary>Plano normal: 20% do salário de contribuição, entre o salário mínimo e o teto (art. 21, caput).</summary>
        Normal = 0,

        /// <summary>Plano simplificado: 11% do salário mínimo, sem aposentadoria por tempo de contribuição (art. 21, § 2º, I).</summary>
        Simplified = 1,

        /// <summary>Microempreendedor individual: 5% do salário mínimo (art. 21, § 2º, II, a).</summary>
        Mei = 2,

        /// <summary>Serviço prestado a empresa: 11% da remuneração, até o teto, retidos pela tomadora (Lei 10.666/2003, art. 4º).</summary>
        ServiceToCompany = 3,
    }
}
