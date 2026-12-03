namespace MaatLib.Tax
{
    /// <summary>Códigos de erro estáveis da área CSOSN (<c>MAAT.CSOSN.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class CsosnErrorCodes
    {
        /// <summary><c>MAAT.CSOSN.INVALID</c>: CSOSN inexistente.</summary>
        public const string Invalid = "MAAT.CSOSN.INVALID";

        /// <summary><c>MAAT.CSOSN.CREDIT</c>: Crédito de ICMS informado com CSOSN que não o permite (art. 23 da LC 123/2006).</summary>
        public const string Credit = "MAAT.CSOSN.CREDIT";
    }
}
