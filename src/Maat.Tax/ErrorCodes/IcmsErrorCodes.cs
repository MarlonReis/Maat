namespace MaatLib.Tax
{
    /// <summary>Códigos de erro estáveis da área ICMS (<c>MAAT.ICMS.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class IcmsErrorCodes
    {
        /// <summary><c>MAAT.ICMS.INTERNAL_RATE</c>: Não há alíquota interna vigente para a UF na data.</summary>
        public const string InternalRate = "MAAT.ICMS.INTERNAL_RATE";

        /// <summary><c>MAAT.ICMS.INTERSTATE_RATE</c>: Alíquota interestadual diferente da devida, ou operação sem UFs distintas e válidas.</summary>
        public const string InterstateRate = "MAAT.ICMS.INTERSTATE_RATE";

        /// <summary><c>MAAT.ICMS.AMOUNT</c>: Valor ou alíquota fora do intervalo em um cálculo de DIFAL, FCP ou ST.</summary>
        public const string Amount = "MAAT.ICMS.AMOUNT";

        /// <summary><c>MAAT.ICMS.BENEFIT_CODE</c>: Código de benefício fiscal (<c>cBenef</c>) malformado ou de outra UF.</summary>
        public const string BenefitCode = "MAAT.ICMS.BENEFIT_CODE";

        /// <summary><c>MAAT.ICMS.ADJUSTMENT_CODE</c>: Código de ajuste da apuração do ICMS malformado ou de outra UF.</summary>
        public const string AdjustmentCode = "MAAT.ICMS.ADJUSTMENT_CODE";

        /// <summary><c>MAAT.ICMS.FCI</c>: Número da FCI malformado.</summary>
        public const string ImportContentSheet = "MAAT.ICMS.FCI";

        /// <summary><c>MAAT.ICMS.FCI_REQUIRED</c>: FCI ausente para mercadoria de origem 3, 5 ou 8.</summary>
        public const string ImportContentSheetRequired = "MAAT.ICMS.FCI_REQUIRED";

        /// <summary><c>MAAT.ICMS.AGREEMENT</c>: UF sem adesão vigente ao convênio, protocolo ou ajuste.</summary>
        public const string Agreement = "MAAT.ICMS.AGREEMENT";
    }
}
