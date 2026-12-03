namespace MaatLib.Tax
{
    /// <summary>Códigos de erro estáveis da área IBS e CBS (<c>MAAT.IBSCBS.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class IbsCbsErrorCodes
    {
        /// <summary><c>MAAT.IBSCBS.CST</c>: CST do IBS e da CBS inexistente.</summary>
        public const string Cst = "MAAT.IBSCBS.CST";

        /// <summary><c>MAAT.IBSCBS.CLASS_TRIB</c>: Código de classificação tributária (<c>cClassTrib</c>) inexistente.</summary>
        public const string ClassTrib = "MAAT.IBSCBS.CLASS_TRIB";

        /// <summary><c>MAAT.IBSCBS.CLASS_TRIB_MISMATCH</c>: <c>cClassTrib</c> que não começa pelo CST informado.</summary>
        public const string ClassTribMismatch = "MAAT.IBSCBS.CLASS_TRIB_MISMATCH";

        /// <summary><c>MAAT.IBSCBS.DOCUMENT</c>: <c>cClassTrib</c> não aceito no modelo de documento.</summary>
        public const string Document = "MAAT.IBSCBS.DOCUMENT";

        /// <summary><c>MAAT.IBSCBS.RATE</c>: Alíquota diferente da fixada em lei para a data, ou sem alíquota fixada em lei.</summary>
        public const string Rate = "MAAT.IBSCBS.RATE";

        /// <summary><c>MAAT.IBSCBS.REDUCTION</c>: Percentual de redução diferente do previsto para o <c>cClassTrib</c>.</summary>
        public const string Reduction = "MAAT.IBSCBS.REDUCTION";

        /// <summary><c>MAAT.IBSCBS.AMOUNT</c>: Valor fora do intervalo em um cálculo, ou diferente do calculado.</summary>
        public const string Amount = "MAAT.IBSCBS.AMOUNT";

        /// <summary><c>MAAT.IBSCBS.GROUP</c>: Grupo do leiaute informado ou ausente em desacordo com o CST.</summary>
        public const string Group = "MAAT.IBSCBS.GROUP";

        /// <summary><c>MAAT.IBSCBS.SELECTIVE_TAX</c>: Grupo do Imposto Seletivo ausente para NCM sujeita ao IS.</summary>
        public const string SelectiveTax = "MAAT.IBSCBS.SELECTIVE_TAX";
    }
}
