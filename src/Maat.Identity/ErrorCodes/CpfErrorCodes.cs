namespace MaatLib.Identity
{
    /// <summary>Códigos de erro estáveis da área CPF (<c>MAAT.CPF.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class CpfErrorCodes
    {
        /// <summary><c>MAAT.CPF.INVALID</c>: CPF inválido na regra fluente <c>Cpf()</c> (mesmo código de <see cref="CoreErrorCodes.Cpf"/>).</summary>
        public const string Invalid = "MAAT.CPF.INVALID";

        /// <summary><c>MAAT.CPF.FORMAT</c>: CPF sem 11 dígitos.</summary>
        public const string Format = "MAAT.CPF.FORMAT";

        /// <summary><c>MAAT.CPF.REPEATED_DIGITS</c>: CPF com todos os dígitos iguais.</summary>
        public const string RepeatedDigits = "MAAT.CPF.REPEATED_DIGITS";

        /// <summary><c>MAAT.CPF.CHECK_DIGIT</c>: Dígitos verificadores do CPF não conferem.</summary>
        public const string CheckDigit = "MAAT.CPF.CHECK_DIGIT";

        /// <summary><c>MAAT.CPF.STATUS</c>: Situação cadastral do CPF diferente de regular.</summary>
        public const string Status = "MAAT.CPF.STATUS";
    }
}
