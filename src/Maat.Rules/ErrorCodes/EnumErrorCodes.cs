namespace MaatLib.Rules
{
    /// <summary>Códigos de erro estáveis da área Enumerações e conjuntos (<c>MAAT.ENUM.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class EnumErrorCodes
    {
        /// <summary><c>MAAT.ENUM.IN_ENUM</c>: Valor numérico não definido no enum.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um valor de {compare}.</c></remarks>
        public const string InEnum = "MAAT.ENUM.IN_ENUM";

        /// <summary><c>MAAT.ENUM.VALID_FLAGS</c>: Combinação com bit não definido no enum.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} tem bits não definidos em {compare}.</c></remarks>
        public const string ValidFlags = "MAAT.ENUM.VALID_FLAGS";

        /// <summary><c>MAAT.ENUM.ENUM_NAME</c>: Texto que não é nome do enum.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um nome de {compare}.</c></remarks>
        public const string EnumName = "MAAT.ENUM.ENUM_NAME";

        /// <summary><c>MAAT.ENUM.IN_TABLE</c>: Chave ausente da tabela.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não existe na tabela de domínio.</c></remarks>
        public const string InTable = "MAAT.ENUM.IN_TABLE";
    }
}
