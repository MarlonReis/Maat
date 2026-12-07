namespace MaatLib.Labor
{
    /// <summary>Códigos de erro estáveis do NIT/PIS/PASEP/NIS (<c>MAAT.NIS.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class NisErrorCodes
    {
        /// <summary><c>MAAT.NIS.INVALID</c>: NIS inválido (regra fluente).</summary>
        public const string Invalid = "MAAT.NIS.INVALID";

        /// <summary><c>MAAT.NIS.FORMAT</c>: NIS sem 11 dígitos.</summary>
        public const string Format = "MAAT.NIS.FORMAT";

        /// <summary><c>MAAT.NIS.REPEATED_DIGITS</c>: NIS com todos os dígitos iguais.</summary>
        public const string RepeatedDigits = "MAAT.NIS.REPEATED_DIGITS";

        /// <summary><c>MAAT.NIS.CHECK_DIGIT</c>: Dígito verificador do NIS não confere.</summary>
        public const string CheckDigit = "MAAT.NIS.CHECK_DIGIT";
    }
}
