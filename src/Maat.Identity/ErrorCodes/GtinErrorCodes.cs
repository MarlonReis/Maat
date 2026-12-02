namespace MaatLib.Identity
{
    /// <summary>Códigos de erro estáveis da área GTIN (<c>MAAT.GTIN.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class GtinErrorCodes
    {
        /// <summary><c>MAAT.GTIN.INVALID</c>: GTIN inválido na regra fluente.</summary>
        public const string Invalid = "MAAT.GTIN.INVALID";

        /// <summary><c>MAAT.GTIN.FORMAT</c>: GTIN sem 8, 12, 13 ou 14 dígitos.</summary>
        public const string Format = "MAAT.GTIN.FORMAT";

        /// <summary><c>MAAT.GTIN.CHECK_DIGIT</c>: Dígito verificador do GTIN não confere.</summary>
        public const string CheckDigit = "MAAT.GTIN.CHECK_DIGIT";

        /// <summary><c>MAAT.GTIN.NFE</c>: cEAN que não é GTIN válido nem SEM GTIN.</summary>
        public const string Nfe = "MAAT.GTIN.NFE";

        /// <summary><c>MAAT.GTIN.TAXABLE_MISMATCH</c>: cEANTrib incoerente com o cEAN.</summary>
        public const string TaxableMismatch = "MAAT.GTIN.TAXABLE_MISMATCH";
    }
}
