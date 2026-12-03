namespace MaatLib.Tax
{
    /// <summary>Códigos de erro estáveis da área CST (<c>MAAT.CST.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class CstErrorCodes
    {
        /// <summary><c>MAAT.CST.ICMS</c>: Código de tributação do ICMS inexistente (Tabela B).</summary>
        public const string Icms = "MAAT.CST.ICMS";

        /// <summary><c>MAAT.CST.ORIGIN</c>: Origem da mercadoria fora de 0 a 8 (Tabela A).</summary>
        public const string Origin = "MAAT.CST.ORIGIN";

        /// <summary><c>MAAT.CST.REGIME</c>: CST ou CSOSN incompatível com o CRT do emitente.</summary>
        public const string Regime = "MAAT.CST.REGIME";

        /// <summary><c>MAAT.CST.IPI</c>: CST do IPI inexistente.</summary>
        public const string Ipi = "MAAT.CST.IPI";

        /// <summary><c>MAAT.CST.IPI_FRAMEWORK</c>: Código de enquadramento legal do IPI (<c>cEnq</c>) inexistente.</summary>
        public const string IpiLegalFramework = "MAAT.CST.IPI_FRAMEWORK";

        /// <summary><c>MAAT.CST.IPI_FRAMEWORK_MISMATCH</c>: Enquadramento legal do IPI incompatível com o CST do IPI.</summary>
        public const string IpiFrameworkMismatch = "MAAT.CST.IPI_FRAMEWORK_MISMATCH";

        /// <summary><c>MAAT.CST.PIS_COFINS</c>: CST do PIS/COFINS inexistente.</summary>
        public const string PisCofins = "MAAT.CST.PIS_COFINS";

        /// <summary><c>MAAT.CST.NATURE_OF_REVENUE</c>: Natureza da receita inexistente nas tabelas exigidas pelo CST do PIS/COFINS.</summary>
        public const string NatureOfRevenue = "MAAT.CST.NATURE_OF_REVENUE";
    }
}
