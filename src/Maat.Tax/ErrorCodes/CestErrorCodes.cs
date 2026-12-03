namespace MaatLib.Tax
{
    /// <summary>Códigos de erro estáveis da área CEST (<c>MAAT.CEST.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class CestErrorCodes
    {
        /// <summary><c>MAAT.CEST.INVALID</c>: CEST inválido na regra fluente <c>Cest()</c>.</summary>
        public const string Invalid = "MAAT.CEST.INVALID";

        /// <summary><c>MAAT.CEST.FORMAT</c>: CEST sem 7 dígitos.</summary>
        public const string Format = "MAAT.CEST.FORMAT";

        /// <summary><c>MAAT.CEST.NOT_FOUND</c>: CEST inexistente no Convênio ICMS 142/2018.</summary>
        public const string NotFound = "MAAT.CEST.NOT_FOUND";

        /// <summary><c>MAAT.CEST.NCM_MISMATCH</c>: CEST não vinculado à NCM do item.</summary>
        public const string NcmMismatch = "MAAT.CEST.NCM_MISMATCH";
    }
}
