namespace MaatLib.Tax
{
    /// <summary>Códigos de erro estáveis da área Receita Federal (<c>MAAT.RFB.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class ReceitaFederalErrorCodes
    {
        /// <summary><c>MAAT.RFB.DARF_CODE</c>: Código de receita do DARF inexistente.</summary>
        public const string DarfCode = "MAAT.RFB.DARF_CODE";

        /// <summary><c>MAAT.RFB.DARF_MINIMUM</c>: DARF abaixo de R$ 10,00.</summary>
        public const string DarfMinimum = "MAAT.RFB.DARF_MINIMUM";

        /// <summary><c>MAAT.RFB.AMOUNT</c>: Valor ou alíquota fora do intervalo em um cálculo de retenção ou de IRRF.</summary>
        public const string Amount = "MAAT.RFB.AMOUNT";

        /// <summary><c>MAAT.RFB.INCOME_TAX_TABLE</c>: Não há tabela do IRRF vigente na data.</summary>
        public const string IncomeTaxTable = "MAAT.RFB.INCOME_TAX_TABLE";

        /// <summary><c>MAAT.RFB.REGIME</c>: Regime de apuração que não admite a receita bruta informada.</summary>
        public const string Regime = "MAAT.RFB.REGIME";
    }
}
