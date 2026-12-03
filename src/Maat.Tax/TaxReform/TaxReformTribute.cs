namespace MaatLib.Tax.TaxReform
{
    /// <summary>Tributo da reforma tributária do consumo, para as regras que conferem alíquota e redução.</summary>
    /// <remarks>LC 214/2025: a CBS é federal; o IBS tem parcela estadual e parcela municipal, com alíquotas próprias.</remarks>
    /// <example>
    /// <code>
    /// Maat.For(item).Field(x =&gt; x.CbsRate).LegalRate(TaxReformTribute.Cbs, x =&gt; x.IssueDate).Validate();
    /// </code>
    /// </example>
    public enum TaxReformTribute
    {
        /// <summary>Contribuição sobre Bens e Serviços (CBS).</summary>
        Cbs = 0,

        /// <summary>Imposto sobre Bens e Serviços, parcela estadual (IBS UF).</summary>
        IbsState = 1,

        /// <summary>Imposto sobre Bens e Serviços, parcela municipal (IBS Mun).</summary>
        IbsCity = 2,
    }

    /// <summary>Grupo opcional do leiaute IBS/CBS cuja presença depende do CST.</summary>
    /// <remarks>Informe Técnico 2025.002, tabela de CST: grupos <c>gRed</c>, <c>gDif</c>, <c>gIBSCBSMono</c> e <c>gTransfCred</c>.</remarks>
    /// <example>
    /// <code>
    /// Maat.For(item).Field(x =&gt; x.ReductionPercent).GroupRequiredByCst(x =&gt; x.Cst, IbsCbsGroup.Reduction).Validate();
    /// </code>
    /// </example>
    public enum IbsCbsGroup
    {
        /// <summary>Redução de alíquota (<c>gRed</c>).</summary>
        Reduction = 0,

        /// <summary>Diferimento (<c>gDif</c>).</summary>
        Deferral = 1,

        /// <summary>Tributação monofásica (<c>gIBSCBSMono</c>).</summary>
        Monophasic = 2,

        /// <summary>Transferência de crédito (<c>gTransfCred</c>).</summary>
        CreditTransfer = 3,
    }
}
