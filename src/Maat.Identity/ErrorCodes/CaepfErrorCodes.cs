namespace MaatLib.Identity
{
    /// <summary>Códigos de erro estáveis da área CAEPF (<c>MAAT.CAEPF.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class CaepfErrorCodes
    {
        /// <summary><c>MAAT.CAEPF.INVALID</c>: CAEPF inválido na regra fluente.</summary>
        public const string Invalid = "MAAT.CAEPF.INVALID";

        /// <summary><c>MAAT.CAEPF.FORMAT</c>: CAEPF sem 14 dígitos.</summary>
        public const string Format = "MAAT.CAEPF.FORMAT";

        /// <summary><c>MAAT.CAEPF.REPEATED_DIGITS</c>: CAEPF com todos os dígitos iguais.</summary>
        public const string RepeatedDigits = "MAAT.CAEPF.REPEATED_DIGITS";

        /// <summary><c>MAAT.CAEPF.CHECK_DIGIT</c>: Dígitos verificadores do CAEPF não conferem.</summary>
        public const string CheckDigit = "MAAT.CAEPF.CHECK_DIGIT";
    }
}
