namespace MaatLib.Identity
{
    /// <summary>Códigos de erro estáveis da área Base comum do Brasil (<c>MAAT.BRAZIL.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class BrazilErrorCodes
    {
        /// <summary><c>MAAT.BRAZIL.STATE</c>: Sigla de UF inexistente.</summary>
        public const string State = "MAAT.BRAZIL.STATE";

        /// <summary><c>MAAT.BRAZIL.STATE_IBGE_CODE</c>: Código IBGE de UF inexistente.</summary>
        public const string StateIbgeCode = "MAAT.BRAZIL.STATE_IBGE_CODE";

        /// <summary><c>MAAT.BRAZIL.PHONE</c>: Telefone fora do plano de numeração brasileiro.</summary>
        public const string Phone = "MAAT.BRAZIL.PHONE";

        /// <summary><c>MAAT.BRAZIL.MOBILE_PHONE</c>: Telefone que não é celular (9 dígitos começando por 9).</summary>
        public const string MobilePhone = "MAAT.BRAZIL.MOBILE_PHONE";

        /// <summary><c>MAAT.BRAZIL.AREA_CODE</c>: DDD inexistente.</summary>
        public const string AreaCode = "MAAT.BRAZIL.AREA_CODE";

        /// <summary><c>MAAT.BRAZIL.CURRENCY</c>: Texto que não é valor em reais.</summary>
        public const string Currency = "MAAT.BRAZIL.CURRENCY";

        /// <summary><c>MAAT.BRAZIL.CURRENCY_RANGE</c>: Valor fora do intervalo aceito para escrever por extenso.</summary>
        public const string CurrencyRange = "MAAT.BRAZIL.CURRENCY_RANGE";

        /// <summary><c>MAAT.BRAZIL.BUSINESS_DAY</c>: Data em fim de semana ou feriado.</summary>
        public const string BusinessDay = "MAAT.BRAZIL.BUSINESS_DAY";

        /// <summary><c>MAAT.BRAZIL.TIME_ZONE</c>: Deslocamento que não é de um fuso oficial do Brasil.</summary>
        public const string TimeZone = "MAAT.BRAZIL.TIME_ZONE";
    }
}
