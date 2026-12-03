namespace MaatLib.Tax.ReceitaFederal
{
    /// <summary>Regime de apuração do IRPJ e da CSLL.</summary>
    /// <remarks>
    /// Lei 9.430/1996 (lucro real e arbitrado), Lei 9.718/1998, art. 13, na redação da Lei 12.814/2013 (lucro presumido até R$ 78 milhões
    /// de receita no ano anterior) e LC 123/2006 (Simples Nacional, até R$ 4,8 milhões).
    /// </remarks>
    /// <example>
    /// <code>
    /// Maat.For(company).Field(x =&gt; x.Regime).AdmitsRevenue(x =&gt; x.PriorYearRevenue).Validate();
    /// </code>
    /// </example>
    public enum TaxRegime
    {
        /// <summary>Lucro real.</summary>
        RealProfit = 0,

        /// <summary>Lucro presumido.</summary>
        PresumedProfit = 1,

        /// <summary>Lucro arbitrado.</summary>
        ArbitratedProfit = 2,

        /// <summary>Simples Nacional.</summary>
        SimplesNacional = 3,
    }
}
