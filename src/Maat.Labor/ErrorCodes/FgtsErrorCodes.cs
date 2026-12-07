namespace MaatLib.Labor
{
    /// <summary>Códigos de erro estáveis da área FGTS (<c>MAAT.FGTS.*</c>).</summary>
    public static class FgtsErrorCodes
    {
        /// <summary><c>MAAT.FGTS.AMOUNT</c>: Valor fora do intervalo aceito por um cálculo do FGTS.</summary>
        public const string Amount = "MAAT.FGTS.AMOUNT";

        /// <summary><c>MAAT.FGTS.DEPOSIT</c>: Depósito do FGTS diferente do calculado.</summary>
        public const string Deposit = "MAAT.FGTS.DEPOSIT";

        /// <summary><c>MAAT.FGTS.TERMINATION_FINE</c>: Multa rescisória do FGTS diferente da calculada.</summary>
        public const string TerminationFine = "MAAT.FGTS.TERMINATION_FINE";

        /// <summary><c>MAAT.FGTS.DUE_DATE</c>: Guia do FGTS Digital (GFD) paga depois do vencimento.</summary>
        public const string DueDate = "MAAT.FGTS.DUE_DATE";

        /// <summary><c>MAAT.FGTS.PAYMENT_METHOD</c>: Guia do FGTS Digital (GFD) paga por meio diferente de Pix.</summary>
        public const string PaymentMethod = "MAAT.FGTS.PAYMENT_METHOD";

        /// <summary><c>MAAT.FGTS.INCIDENCE</c>: Código de incidência do FGTS inválido ou incompatível com a natureza da rubrica.</summary>
        public const string Incidence = "MAAT.FGTS.INCIDENCE";
    }
}
