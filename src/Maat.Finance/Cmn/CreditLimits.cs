namespace MaatLib.Finance.Cmn
{
    /// <summary>Tetos de encargos do cheque especial e do rotativo do cartão de crédito.</summary>
    /// <remarks>
    /// Cheque especial: juros de no máximo 8% ao mês (Resolução CMN 4.765/2019, em vigor desde 06/01/2020). Cartão de crédito: juros e encargos
    /// do rotativo e do parcelamento da fatura limitados a 100% do valor original da dívida (Lei 14.690/2023, art. 28, e Resolução CMN 5.112/2023,
    /// em vigor desde 03/01/2024).
    /// </remarks>
    /// <example>
    /// <code>
    /// bool allowed = CreditLimits.IsOverdraftRateAllowed(7.99m); // true
    /// bool revolving = CreditLimits.IsRevolvingChargeAllowed(1200m, 1000m); // false
    /// </code>
    /// </example>
    public static class CreditLimits
    {
        /// <summary>Teto mensal dos juros do cheque especial, em percentual.</summary>
        public static decimal OverdraftMonthlyCapPercent => 8m;

        /// <summary>Teto dos encargos do rotativo, em percentual do valor original da dívida.</summary>
        public static decimal RevolvingCapPercent => 100m;

        /// <summary>Indica se a taxa mensal do cheque especial está dentro do teto.</summary>
        /// <param name="monthlyRatePercent">Taxa de juros ao mês, em percentual.</param>
        /// <returns><see langword="true"/> quando a taxa não é negativa nem passa de 8% a.m.</returns>
        public static bool IsOverdraftRateAllowed(decimal monthlyRatePercent) => monthlyRatePercent >= 0m && monthlyRatePercent <= OverdraftMonthlyCapPercent;

        /// <summary>Indica se os encargos acumulados do rotativo estão dentro do teto.</summary>
        /// <param name="charges">Juros e encargos cobrados sobre a dívida.</param>
        /// <param name="principal">Valor original da dívida.</param>
        /// <returns><see langword="true"/> quando os encargos não são negativos nem passam do valor original.</returns>
        public static bool IsRevolvingChargeAllowed(decimal charges, decimal principal) => charges >= 0m && charges * 100m <= principal * RevolvingCapPercent;
    }
}
