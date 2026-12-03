namespace MaatLib.Tax
{
    /// <summary>Códigos de erro estáveis da área NCM (<c>MAAT.NCM.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class NcmErrorCodes
    {
        /// <summary><c>MAAT.NCM.INVALID</c>: NCM inválida na regra fluente <c>Ncm()</c>.</summary>
        public const string Invalid = "MAAT.NCM.INVALID";

        /// <summary><c>MAAT.NCM.FORMAT</c>: NCM sem 8 dígitos.</summary>
        public const string Format = "MAAT.NCM.FORMAT";

        /// <summary><c>MAAT.NCM.NOT_FOUND</c>: NCM inexistente na TIPI.</summary>
        public const string NotFound = "MAAT.NCM.NOT_FOUND";

        /// <summary><c>MAAT.NCM.EX_TIPI</c>: Ex-TIPI inexistente para a NCM.</summary>
        public const string ExTipi = "MAAT.NCM.EX_TIPI";
    }
}
