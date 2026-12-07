namespace MaatLib.Finance.Cmn
{
    /// <summary>Estágio de risco de crédito de um instrumento financeiro, para a perda esperada.</summary>
    /// <remarks>Resolução CMN 4.966/2021, em vigor desde 01/01/2025, e Resolução BCB 352/2023.</remarks>
    public enum CreditStage
    {
        /// <summary>Estágio 1: sem aumento significativo do risco desde o reconhecimento; perda esperada de 12 meses.</summary>
        Stage1 = 0,

        /// <summary>Estágio 2: aumento significativo do risco; perda esperada para a vida do instrumento.</summary>
        Stage2 = 1,

        /// <summary>Estágio 3: ativo com problema de recuperação de crédito.</summary>
        Stage3 = 2,
    }

    /// <summary>Classificação mínima de estágio pelo atraso e conferência da perda esperada.</summary>
    /// <remarks>
    /// Resolução CMN 4.966/2021: o ativo com atraso superior a 90 dias é ativo com problema de recuperação de crédito (estágio 3), e o atraso
    /// superior a 30 dias presume aumento significativo do risco (estágio 2). A instituição pode classificar em estágio pior, nunca melhor.
    /// </remarks>
    /// <example>
    /// <code>
    /// CreditStage minimum = CreditStages.MinimumFor(45); // Stage2
    /// </code>
    /// </example>
    public static class CreditStages
    {
        /// <summary>Dias de atraso acima dos quais o risco aumentou significativamente.</summary>
        public const int SignificantIncreaseDays = 30;

        /// <summary>Dias de atraso acima dos quais o ativo tem problema de recuperação de crédito.</summary>
        public const int ProblemAssetDays = 90;

        /// <summary>Devolve o estágio mínimo para o atraso.</summary>
        /// <param name="daysOverdue">Dias de atraso; zero ou negativo significa em dia.</param>
        /// <returns>O estágio mínimo.</returns>
        public static CreditStage MinimumFor(int daysOverdue)
        {
            if (daysOverdue > ProblemAssetDays)
            {
                return CreditStage.Stage3;
            }

            return daysOverdue > SignificantIncreaseDays ? CreditStage.Stage2 : CreditStage.Stage1;
        }

        /// <summary>Indica se o estágio informado respeita o mínimo do atraso.</summary>
        /// <param name="stage">Estágio informado.</param>
        /// <param name="daysOverdue">Dias de atraso.</param>
        /// <returns><see langword="true"/> quando o estágio é definido e não é melhor que o mínimo.</returns>
        public static bool IsAdequate(CreditStage stage, int daysOverdue) => stage <= CreditStage.Stage3 && stage >= MinimumFor(daysOverdue);

        /// <summary>Indica se a perda esperada está entre zero e a exposição.</summary>
        /// <param name="expectedLoss">Perda esperada provisionada.</param>
        /// <param name="exposure">Valor contábil bruto da exposição.</param>
        /// <returns><see langword="true"/> quando a perda não é negativa nem passa da exposição.</returns>
        public static bool IsExpectedLossValid(decimal expectedLoss, decimal exposure) => expectedLoss >= 0m && expectedLoss <= exposure;
    }
}
