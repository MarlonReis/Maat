namespace MaatLib.Tax
{
    /// <summary>Códigos de erro estáveis da área CFOP (<c>MAAT.CFOP.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class CfopErrorCodes
    {
        /// <summary><c>MAAT.CFOP.INVALID</c>: CFOP inválido na regra fluente <c>Cfop()</c>.</summary>
        public const string Invalid = "MAAT.CFOP.INVALID";

        /// <summary><c>MAAT.CFOP.FORMAT</c>: CFOP sem 4 dígitos.</summary>
        public const string Format = "MAAT.CFOP.FORMAT";

        /// <summary><c>MAAT.CFOP.NOT_FOUND</c>: CFOP inexistente na tabela do Ajuste SINIEF 07/2001.</summary>
        public const string NotFound = "MAAT.CFOP.NOT_FOUND";

        /// <summary><c>MAAT.CFOP.DESTINATION</c>: CFOP incompatível com o destino da operação (interna, interestadual ou exterior).</summary>
        public const string Destination = "MAAT.CFOP.DESTINATION";
    }
}
