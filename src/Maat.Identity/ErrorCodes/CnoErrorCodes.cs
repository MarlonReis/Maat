namespace MaatLib.Identity
{
    /// <summary>Códigos de erro estáveis da área CNO, antigo CEI (<c>MAAT.CNO.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class CnoErrorCodes
    {
        /// <summary><c>MAAT.CNO.INVALID</c>: CNO inválido na regra fluente.</summary>
        public const string Invalid = "MAAT.CNO.INVALID";

        /// <summary><c>MAAT.CNO.FORMAT</c>: CNO sem 12 dígitos.</summary>
        public const string Format = "MAAT.CNO.FORMAT";

        /// <summary><c>MAAT.CNO.REPEATED_DIGITS</c>: CNO com todos os dígitos iguais.</summary>
        public const string RepeatedDigits = "MAAT.CNO.REPEATED_DIGITS";

        /// <summary><c>MAAT.CNO.CHECK_DIGIT</c>: Dígito verificador do CNO não confere.</summary>
        public const string CheckDigit = "MAAT.CNO.CHECK_DIGIT";
    }
}
