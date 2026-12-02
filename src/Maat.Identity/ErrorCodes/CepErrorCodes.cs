namespace MaatLib.Identity
{
    /// <summary>Códigos de erro estáveis da área CEP (<c>MAAT.CEP.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class CepErrorCodes
    {
        /// <summary><c>MAAT.CEP.INVALID</c>: CEP inválido na regra fluente.</summary>
        public const string Invalid = "MAAT.CEP.INVALID";

        /// <summary><c>MAAT.CEP.FORMAT</c>: CEP sem 8 dígitos.</summary>
        public const string Format = "MAAT.CEP.FORMAT";

        /// <summary><c>MAAT.CEP.RANGE</c>: CEP fora das faixas das UFs.</summary>
        public const string Range = "MAAT.CEP.RANGE";

        /// <summary><c>MAAT.CEP.STATE_MISMATCH</c>: CEP de outra UF.</summary>
        public const string StateMismatch = "MAAT.CEP.STATE_MISMATCH";

        /// <summary><c>MAAT.CEP.CITY_MISMATCH</c>: CEP de UF diferente da UF do município.</summary>
        public const string CityMismatch = "MAAT.CEP.CITY_MISMATCH";
    }
}
