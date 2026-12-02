namespace MaatLib.Rules
{
    /// <summary>Códigos de erro estáveis da área Padrões e formatos (<c>MAAT.FORMAT.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class FormatErrorCodes
    {
        /// <summary><c>MAAT.FORMAT.URL</c>: Texto que não é URL absoluta com esquema permitido.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser uma URL absoluta com um destes esquemas: {compare}.</c></remarks>
        public const string Url = "MAAT.FORMAT.URL";

        /// <summary><c>MAAT.FORMAT.GUID</c>: Texto que não é GUID nos formatos aceitos.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um GUID válido.</c></remarks>
        public const string IsGuid = "MAAT.FORMAT.GUID";

        /// <summary><c>MAAT.FORMAT.IP_ADDRESS</c>: Texto que não é IPv4 nem IPv6.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um endereço IP válido.</c></remarks>
        public const string IpAddress = "MAAT.FORMAT.IP_ADDRESS";

        /// <summary><c>MAAT.FORMAT.IP_V4</c>: Texto que não é IPv4 com quatro octetos.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um endereço IPv4 válido.</c></remarks>
        public const string IpV4 = "MAAT.FORMAT.IP_V4";

        /// <summary><c>MAAT.FORMAT.IP_V6</c>: Texto que não é IPv6.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um endereço IPv6 válido.</c></remarks>
        public const string IpV6 = "MAAT.FORMAT.IP_V6";

        /// <summary><c>MAAT.FORMAT.CIDR</c>: Texto que não é endereço IP com prefixo válido.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser uma faixa CIDR válida, como 10.0.0.0/8.</c></remarks>
        public const string Cidr = "MAAT.FORMAT.CIDR";

        /// <summary><c>MAAT.FORMAT.HEX</c>: Texto com caractere fora de 0-9 e A-F.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve conter apenas dígitos hexadecimais.</c></remarks>
        public const string Hex = "MAAT.FORMAT.HEX";

        /// <summary><c>MAAT.FORMAT.BASE64</c>: Texto que não é Base64 (RFC 4648, seção 4).</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve estar em Base64.</c></remarks>
        public const string Base64 = "MAAT.FORMAT.BASE64";

        /// <summary><c>MAAT.FORMAT.BASE64_URL</c>: Texto que não é Base64Url (RFC 4648, seção 5).</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve estar em Base64Url.</c></remarks>
        public const string Base64Url = "MAAT.FORMAT.BASE64_URL";

        /// <summary><c>MAAT.FORMAT.PHONE_E164</c>: Texto que não segue a recomendação E.164.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um telefone no formato internacional, como +5511999998888.</c></remarks>
        public const string PhoneE164 = "MAAT.FORMAT.PHONE_E164";

        /// <summary><c>MAAT.FORMAT.SLUG</c>: Texto que não é slug.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve conter apenas letras minúsculas, dígitos e hifens entre palavras.</c></remarks>
        public const string Slug = "MAAT.FORMAT.SLUG";

        /// <summary><c>MAAT.FORMAT.HEX_COLOR</c>: Texto que não é cor #RGB ou #RRGGBB.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser uma cor hexadecimal, como #1A2B3C.</c></remarks>
        public const string HexColor = "MAAT.FORMAT.HEX_COLOR";

        /// <summary><c>MAAT.FORMAT.MAC_ADDRESS</c>: Texto que não é endereço MAC.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um endereço MAC válido.</c></remarks>
        public const string MacAddress = "MAAT.FORMAT.MAC_ADDRESS";

        /// <summary><c>MAAT.FORMAT.SEM_VER</c>: Texto que não é versão semântica 2.0.0.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser uma versão semântica, como 1.2.3.</c></remarks>
        public const string SemVer = "MAAT.FORMAT.SEM_VER";

        /// <summary><c>MAAT.FORMAT.WELL_FORMED_XML</c>: Texto que não é XML bem formado ou que declara DTD.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um XML bem formado.</c></remarks>
        public const string WellFormedXml = "MAAT.FORMAT.WELL_FORMED_XML";
    }
}
