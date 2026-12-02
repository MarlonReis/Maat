namespace MaatLib.Rules
{
    /// <summary>Códigos de erro estáveis da área Comparação (<c>MAAT.COMPARE.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class ComparisonErrorCodes
    {
        /// <summary><c>MAAT.COMPARE.EXCLUSIVE_BETWEEN</c>: Valor fora do intervalo aberto.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve estar entre {min} e {max}, sem incluir os limites.</c></remarks>
        public const string ExclusiveBetween = "MAAT.COMPARE.EXCLUSIVE_BETWEEN";

        /// <summary><c>MAAT.COMPARE.IN</c>: Valor fora da lista.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um destes valores: {compare}.</c></remarks>
        public const string In = "MAAT.COMPARE.IN";

        /// <summary><c>MAAT.COMPARE.NOT_IN</c>: Valor presente na lista proibida.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não pode ser um destes valores: {compare}.</c></remarks>
        public const string NotIn = "MAAT.COMPARE.NOT_IN";

        /// <summary><c>MAAT.COMPARE.EQUAL_TO</c>: Valor diferente do outro campo, como na confirmação de senha.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser igual ao campo {compare}.</c></remarks>
        public const string EqualTo = "MAAT.COMPARE.EQUAL_TO";
    }
}
