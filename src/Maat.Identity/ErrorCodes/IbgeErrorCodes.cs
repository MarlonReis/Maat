namespace MaatLib.Identity
{
    /// <summary>Códigos de erro estáveis da área IBGE: municípios e países (<c>MAAT.IBGE.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class IbgeErrorCodes
    {
        /// <summary><c>MAAT.IBGE.CITY</c>: Código de município inválido na regra fluente.</summary>
        public const string City = "MAAT.IBGE.CITY";

        /// <summary><c>MAAT.IBGE.CITY_FORMAT</c>: Código de município sem 7 dígitos.</summary>
        public const string CityFormat = "MAAT.IBGE.CITY_FORMAT";

        /// <summary><c>MAAT.IBGE.CITY_STATE</c>: Código de município que não começa por código de UF.</summary>
        public const string CityState = "MAAT.IBGE.CITY_STATE";

        /// <summary><c>MAAT.IBGE.CITY_CHECK_DIGIT</c>: Dígito verificador do código de município não confere.</summary>
        public const string CityCheckDigit = "MAAT.IBGE.CITY_CHECK_DIGIT";

        /// <summary><c>MAAT.IBGE.CITY_NOT_FOUND</c>: Código de município fora da tabela do IBGE.</summary>
        public const string CityNotFound = "MAAT.IBGE.CITY_NOT_FOUND";

        /// <summary><c>MAAT.IBGE.CITY_STATE_MISMATCH</c>: Município de outra UF.</summary>
        public const string CityStateMismatch = "MAAT.IBGE.CITY_STATE_MISMATCH";

        /// <summary><c>MAAT.IBGE.COUNTRY</c>: Código de país fora da tabela do BACEN.</summary>
        public const string Country = "MAAT.IBGE.COUNTRY";
    }
}
