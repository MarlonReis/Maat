namespace MaatLib.Rules
{
    /// <summary>Códigos de erro estáveis da área Tipos e conversão (<c>MAAT.CONVERT.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class ConversionErrorCodes
    {
        /// <summary><c>MAAT.CONVERT.BOOLEAN</c>: Texto que não é valor lógico reconhecido.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um valor lógico, como sim ou não.</c></remarks>
        public const string Boolean = "MAAT.CONVERT.BOOLEAN";

        /// <summary><c>MAAT.CONVERT.INVALID</c>: Texto que não converte para o tipo de destino.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não pode ser convertido para {compare}.</c></remarks>
        public const string Invalid = "MAAT.CONVERT.INVALID";
    }
}
