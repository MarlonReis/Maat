namespace MaatLib.Identity
{
    /// <summary>Códigos de erro estáveis da área CNPJ (<c>MAAT.CNPJ.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class CnpjErrorCodes
    {
        /// <summary><c>MAAT.CNPJ.INVALID</c>: CNPJ inválido na regra fluente <c>Cnpj()</c> (mesmo código de <see cref="CoreErrorCodes.Cnpj"/>).</summary>
        public const string Invalid = "MAAT.CNPJ.INVALID";

        /// <summary><c>MAAT.CNPJ.FORMAT</c>: CNPJ sem 14 posições (12 alfanuméricas e 2 dígitos).</summary>
        public const string Format = "MAAT.CNPJ.FORMAT";

        /// <summary><c>MAAT.CNPJ.REPEATED_DIGITS</c>: CNPJ com todos os caracteres iguais.</summary>
        public const string RepeatedDigits = "MAAT.CNPJ.REPEATED_DIGITS";

        /// <summary><c>MAAT.CNPJ.CHECK_DIGIT</c>: Dígitos verificadores do CNPJ não conferem.</summary>
        public const string CheckDigit = "MAAT.CNPJ.CHECK_DIGIT";

        /// <summary><c>MAAT.CNPJ.NUMERIC_ONLY</c>: CNPJ alfanumérico onde só o numérico é aceito.</summary>
        public const string NumericOnly = "MAAT.CNPJ.NUMERIC_ONLY";

        /// <summary><c>MAAT.CNPJ.STATUS</c>: Situação cadastral do CNPJ diferente de ativa.</summary>
        public const string Status = "MAAT.CNPJ.STATUS";

        /// <summary><c>MAAT.CNPJ.LEGAL_NATURE</c>: Natureza jurídica fora da tabela da Receita Federal.</summary>
        public const string LegalNature = "MAAT.CNPJ.LEGAL_NATURE";
    }
}
