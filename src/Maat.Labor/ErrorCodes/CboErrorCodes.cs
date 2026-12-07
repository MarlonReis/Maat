namespace MaatLib.Labor
{
    /// <summary>Códigos de erro estáveis da CBO 2002 (<c>MAAT.CBO.*</c>).</summary>
    public static class CboErrorCodes
    {
        /// <summary><c>MAAT.CBO.INVALID</c>: CBO inválida (regra fluente).</summary>
        public const string Invalid = "MAAT.CBO.INVALID";

        /// <summary><c>MAAT.CBO.FORMAT</c>: CBO sem 6 dígitos.</summary>
        public const string Format = "MAAT.CBO.FORMAT";

        /// <summary><c>MAAT.CBO.NOT_FOUND</c>: CBO inexistente na tabela da CBO 2002.</summary>
        public const string NotFound = "MAAT.CBO.NOT_FOUND";

        /// <summary><c>MAAT.CBO.INCOMPATIBLE</c>: CBO incompatível com o cargo.</summary>
        public const string Incompatible = "MAAT.CBO.INCOMPATIBLE";
    }
}
