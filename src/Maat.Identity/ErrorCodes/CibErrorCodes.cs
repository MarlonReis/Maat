namespace MaatLib.Identity
{
    /// <summary>Códigos de erro estáveis da área CIB/NIRF do imóvel rural (<c>MAAT.CIB.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class CibErrorCodes
    {
        /// <summary><c>MAAT.CIB.INVALID</c>: CIB inválido na regra fluente.</summary>
        public const string Invalid = "MAAT.CIB.INVALID";

        /// <summary><c>MAAT.CIB.FORMAT</c>: CIB sem 8 dígitos.</summary>
        public const string Format = "MAAT.CIB.FORMAT";

        /// <summary><c>MAAT.CIB.REPEATED_DIGITS</c>: CIB com todos os dígitos iguais.</summary>
        public const string RepeatedDigits = "MAAT.CIB.REPEATED_DIGITS";

        /// <summary><c>MAAT.CIB.CHECK_DIGIT</c>: Dígito verificador do CIB não confere.</summary>
        public const string CheckDigit = "MAAT.CIB.CHECK_DIGIT";
    }
}
