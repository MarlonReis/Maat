namespace MaatLib.Tax
{
    /// <summary>Códigos de erro estáveis da área Inscrição Estadual (<c>MAAT.IE.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class StateRegistrationErrorCodes
    {
        /// <summary><c>MAAT.IE.INVALID</c>: Inscrição Estadual inválida para a UF na regra fluente <c>StateRegistration()</c>.</summary>
        public const string Invalid = "MAAT.IE.INVALID";

        /// <summary><c>MAAT.IE.FORMAT</c>: Inscrição Estadual com tamanho ou caracteres fora do leiaute da UF.</summary>
        public const string Format = "MAAT.IE.FORMAT";

        /// <summary><c>MAAT.IE.PREFIX</c>: Inscrição Estadual sem um prefixo aceito pela UF.</summary>
        public const string Prefix = "MAAT.IE.PREFIX";

        /// <summary><c>MAAT.IE.CHECK_DIGIT</c>: Dígitos verificadores da Inscrição Estadual não conferem.</summary>
        public const string CheckDigit = "MAAT.IE.CHECK_DIGIT";

        /// <summary><c>MAAT.IE.STATE</c>: UF sem estratégia de Inscrição Estadual registrada.</summary>
        public const string State = "MAAT.IE.STATE";

        /// <summary><c>MAAT.IE.INDICATOR</c>: Indicador da IE do destinatário (<c>indIEDest</c>) incompatível com a inscrição informada.</summary>
        public const string Indicator = "MAAT.IE.INDICATOR";

        /// <summary><c>MAAT.IE.NOT_ENABLED</c>: Inscrição Estadual não habilitada no cadastro da SEFAZ.</summary>
        public const string NotEnabled = "MAAT.IE.NOT_ENABLED";
    }
}
