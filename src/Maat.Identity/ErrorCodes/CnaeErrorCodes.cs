namespace MaatLib.Identity
{
    /// <summary>Códigos de erro estáveis da área CNAE 2.3 (<c>MAAT.CNAE.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class CnaeErrorCodes
    {
        /// <summary><c>MAAT.CNAE.INVALID</c>: Subclasse CNAE inválida na regra fluente.</summary>
        public const string Invalid = "MAAT.CNAE.INVALID";

        /// <summary><c>MAAT.CNAE.FORMAT</c>: Subclasse CNAE sem 7 dígitos.</summary>
        public const string Format = "MAAT.CNAE.FORMAT";

        /// <summary><c>MAAT.CNAE.NOT_FOUND</c>: Subclasse CNAE fora da tabela CNAE 2.3.</summary>
        public const string NotFound = "MAAT.CNAE.NOT_FOUND";
    }
}
