namespace MaatLib.Identity
{
    /// <summary>Códigos de erro estáveis da área Cartão Nacional de Saúde (<c>MAAT.CNS.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class CnsErrorCodes
    {
        /// <summary><c>MAAT.CNS.INVALID</c>: CNS inválido na regra fluente.</summary>
        public const string Invalid = "MAAT.CNS.INVALID";

        /// <summary><c>MAAT.CNS.FORMAT</c>: CNS sem 15 dígitos.</summary>
        public const string Format = "MAAT.CNS.FORMAT";

        /// <summary><c>MAAT.CNS.TYPE</c>: CNS que não começa por 1, 2, 7, 8 ou 9.</summary>
        public const string Type = "MAAT.CNS.TYPE";

        /// <summary><c>MAAT.CNS.CHECK_DIGIT</c>: Soma ponderada do CNS não é múltipla de 11.</summary>
        public const string CheckDigit = "MAAT.CNS.CHECK_DIGIT";

        /// <summary><c>MAAT.CNS.CPF_MISMATCH</c>: CNS vinculado a outro CPF.</summary>
        public const string CpfMismatch = "MAAT.CNS.CPF_MISMATCH";
    }
}
