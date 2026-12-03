namespace MaatLib.Tax
{
    /// <summary>Códigos de erro estáveis da área PGFN (<c>MAAT.PGFN.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class PgfnErrorCodes
    {
        /// <summary><c>MAAT.PGFN.INSCRIPTION</c>: Número de inscrição em dívida ativa malformado.</summary>
        public const string Inscription = "MAAT.PGFN.INSCRIPTION";

        /// <summary><c>MAAT.PGFN.CERTIFICATE</c>: Certidão RFB/PGFN positiva, vencida ou inválida.</summary>
        public const string Certificate = "MAAT.PGFN.CERTIFICATE";

        /// <summary><c>MAAT.PGFN.DEBTS</c>: Há débitos inscritos em dívida ativa ou protesto.</summary>
        public const string Debts = "MAAT.PGFN.DEBTS";

        /// <summary><c>MAAT.PGFN.INSTALLMENTS</c>: Número de parcelas fora do permitido.</summary>
        public const string Installments = "MAAT.PGFN.INSTALLMENTS";

        /// <summary><c>MAAT.PGFN.MINIMUM_INSTALLMENT</c>: Parcela abaixo do valor mínimo.</summary>
        public const string MinimumInstallment = "MAAT.PGFN.MINIMUM_INSTALLMENT";

        /// <summary><c>MAAT.PGFN.AMOUNT</c>: Valor fora do intervalo em um cálculo de parcelamento ou de juros.</summary>
        public const string Amount = "MAAT.PGFN.AMOUNT";
    }
}
