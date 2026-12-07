namespace MaatLib.Labor
{
    /// <summary>Códigos de erro estáveis da área INSS (<c>MAAT.INSS.*</c>).</summary>
    public static class InssErrorCodes
    {
        /// <summary><c>MAAT.INSS.AMOUNT</c>: Valor fora do intervalo aceito por um cálculo do INSS.</summary>
        public const string Amount = "MAAT.INSS.AMOUNT";

        /// <summary><c>MAAT.INSS.TABLE_NOT_FOUND</c>: Não há tabela do INSS vigente na data.</summary>
        public const string TableNotFound = "MAAT.INSS.TABLE_NOT_FOUND";

        /// <summary><c>MAAT.INSS.CONTRIBUTION</c>: Contribuição do empregado diferente da calculada pela tabela progressiva.</summary>
        public const string Contribution = "MAAT.INSS.CONTRIBUTION";

        /// <summary><c>MAAT.INSS.CEILING</c>: Salário de contribuição acima do teto.</summary>
        public const string Ceiling = "MAAT.INSS.CEILING";

        /// <summary><c>MAAT.INSS.RAT_RATE</c>: Alíquota RAT diferente de 1%, 2% ou 3%.</summary>
        public const string RatRate = "MAAT.INSS.RAT_RATE";

        /// <summary><c>MAAT.INSS.FAP</c>: FAP fora do intervalo de 0,5000 a 2,0000.</summary>
        public const string Fap = "MAAT.INSS.FAP";

        /// <summary><c>MAAT.INSS.FPAS</c>: Código FPAS inválido ou inexistente.</summary>
        public const string Fpas = "MAAT.INSS.FPAS";

        /// <summary><c>MAAT.INSS.THIRD_PARTY</c>: Código de terceiros inválido.</summary>
        public const string ThirdParty = "MAAT.INSS.THIRD_PARTY";
    }
}
