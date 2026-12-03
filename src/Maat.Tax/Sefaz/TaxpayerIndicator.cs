namespace MaatLib.Tax.Sefaz
{
    /// <summary>Indicador da IE do destinatário na NF-e (<c>indIEDest</c>).</summary>
    /// <remarks>
    /// Manual de Orientação do Contribuinte da NF-e 4.00: 1 = contribuinte do ICMS (informar a IE); 2 = contribuinte isento de inscrição
    /// (não informar a IE); 9 = não contribuinte, que pode ou não ter IE.
    /// </remarks>
    /// <example>
    /// <code>
    /// Maat.For(recipient).Field(x =&gt; x.Indicator).MatchesStateRegistration(x =&gt; x.StateRegistration).Validate();
    /// </code>
    /// </example>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1008:Enums should have zero value", Justification = "Os valores são os do leiaute da NF-e (1, 2 e 9); não há indicador zero.")]
    public enum TaxpayerIndicator
    {
        /// <summary>1: contribuinte do ICMS, com IE.</summary>
        Contributor = 1,

        /// <summary>2: contribuinte isento de inscrição no cadastro de contribuintes.</summary>
        ExemptContributor = 2,

        /// <summary>9: não contribuinte.</summary>
        NonContributor = 9,
    }

    /// <summary>Origem da mercadoria (<c>orig</c>, de 0 a 8), primeiro dígito da CST do ICMS.</summary>
    /// <remarks>
    /// Tabela A do Convênio s/nº de 1970, na redação do Ajuste SINIEF 20/2012 e do Ajuste SINIEF 15/2013. As origens 1, 2, 3 e 8 recebem a alíquota
    /// interestadual de 4% (Resolução do Senado 13/2012); as origens 3, 5 e 8 exigem a Ficha de Conteúdo de Importação (Ajuste SINIEF 19/2012).
    /// </remarks>
    /// <example>
    /// <code>
    /// Maat.For(item).Field(x =&gt; x.Origin).IcmsOrigin().Validate();
    /// </code>
    /// </example>
    public enum IcmsOrigin
    {
        /// <summary>0: nacional, exceto as das origens 3, 4, 5 e 8.</summary>
        National = 0,

        /// <summary>1: estrangeira, importação direta, exceto a da origem 6.</summary>
        ForeignDirectImport = 1,

        /// <summary>2: estrangeira, adquirida no mercado interno, exceto a da origem 7.</summary>
        ForeignDomesticPurchase = 2,

        /// <summary>3: nacional com conteúdo de importação superior a 40% e inferior ou igual a 70%.</summary>
        NationalImportContentAbove40 = 3,

        /// <summary>4: nacional produzida conforme os processos produtivos básicos.</summary>
        NationalBasicProductiveProcess = 4,

        /// <summary>5: nacional com conteúdo de importação inferior ou igual a 40%.</summary>
        NationalImportContentUpTo40 = 5,

        /// <summary>6: estrangeira, importação direta, sem similar nacional, constante em lista da CAMEX, e gás natural.</summary>
        ForeignDirectImportWithoutSimilar = 6,

        /// <summary>7: estrangeira, adquirida no mercado interno, sem similar nacional, constante em lista da CAMEX, e gás natural.</summary>
        ForeignDomesticPurchaseWithoutSimilar = 7,

        /// <summary>8: nacional com conteúdo de importação superior a 70%.</summary>
        NationalImportContentAbove70 = 8,
    }

    /// <summary>Código de Regime Tributário do emitente na NF-e (<c>CRT</c>).</summary>
    /// <remarks>
    /// MOC da NF-e 4.00 e NT 2021.004 (CRT 4, MEI): 1 = Simples Nacional; 2 = Simples Nacional com excesso de sublimite; 3 = regime normal; 4 = MEI.
    /// Os CRT 1 e 4 usam CSOSN; os CRT 2 e 3 usam CST do ICMS.
    /// </remarks>
    /// <example>
    /// <code>
    /// Maat.For(item).Field(x =&gt; x.IcmsSituation).MatchesTaxRegime(x =&gt; x.Crt).Validate();
    /// </code>
    /// </example>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1008:Enums should have zero value", Justification = "Os valores são os do leiaute da NF-e (1 a 4); não há CRT zero.")]
    public enum TaxRegimeCode
    {
        /// <summary>1: Simples Nacional.</summary>
        SimplesNacional = 1,

        /// <summary>2: Simples Nacional com excesso de sublimite de receita bruta.</summary>
        SimplesNacionalExcess = 2,

        /// <summary>3: regime normal.</summary>
        Normal = 3,

        /// <summary>4: Microempreendedor Individual (MEI).</summary>
        Mei = 4,
    }
}
