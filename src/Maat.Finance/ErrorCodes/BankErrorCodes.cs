namespace MaatLib.Finance
{
    /// <summary>Códigos de erro estáveis de instituições, contas, câmbio e crédito (Banco Central e CMN) (<c>MAAT.BANK.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class BankErrorCodes
    {
        /// <summary><c>MAAT.BANK.COMPE</c>: Código COMPE inválido ou inexistente (regra fluente).</summary>
        public const string Compe = "MAAT.BANK.COMPE";

        /// <summary><c>MAAT.BANK.COMPE_FORMAT</c>: Código COMPE sem 3 dígitos.</summary>
        public const string CompeFormat = "MAAT.BANK.COMPE_FORMAT";

        /// <summary><c>MAAT.BANK.COMPE_NOT_FOUND</c>: Código COMPE inexistente na tabela de instituições.</summary>
        public const string CompeNotFound = "MAAT.BANK.COMPE_NOT_FOUND";

        /// <summary><c>MAAT.BANK.ISPB</c>: ISPB inválido (regra fluente).</summary>
        public const string Ispb = "MAAT.BANK.ISPB";

        /// <summary><c>MAAT.BANK.ISPB_FORMAT</c>: ISPB sem 8 dígitos.</summary>
        public const string IspbFormat = "MAAT.BANK.ISPB_FORMAT";

        /// <summary><c>MAAT.BANK.ISPB_NOT_FOUND</c>: ISPB inexistente na tabela de instituições.</summary>
        public const string IspbNotFound = "MAAT.BANK.ISPB_NOT_FOUND";

        /// <summary><c>MAAT.BANK.ACCOUNT</c>: Agência e conta inválidas para o banco (regra fluente).</summary>
        public const string Account = "MAAT.BANK.ACCOUNT";

        /// <summary><c>MAAT.BANK.AGENCY_FORMAT</c>: Agência fora do formato do banco.</summary>
        public const string AgencyFormat = "MAAT.BANK.AGENCY_FORMAT";

        /// <summary><c>MAAT.BANK.AGENCY_CHECK_DIGIT</c>: DV da agência não confere.</summary>
        public const string AgencyCheckDigit = "MAAT.BANK.AGENCY_CHECK_DIGIT";

        /// <summary><c>MAAT.BANK.ACCOUNT_FORMAT</c>: Conta fora do formato do banco ou sem DV.</summary>
        public const string AccountFormat = "MAAT.BANK.ACCOUNT_FORMAT";

        /// <summary><c>MAAT.BANK.ACCOUNT_CHECK_DIGIT</c>: DV da conta não confere.</summary>
        public const string AccountCheckDigit = "MAAT.BANK.ACCOUNT_CHECK_DIGIT";

        /// <summary><c>MAAT.BANK.ACCOUNT_TYPE</c>: Tipo de conta inexistente (CACC, SVGS, TRAN ou SLRY).</summary>
        public const string AccountType = "MAAT.BANK.ACCOUNT_TYPE";

        /// <summary><c>MAAT.BANK.REFERENCE_INDEX</c>: Indicador de referência inexistente.</summary>
        public const string ReferenceIndex = "MAAT.BANK.REFERENCE_INDEX";

        /// <summary><c>MAAT.BANK.FX_PURPOSE</c>: Código de finalidade de câmbio inválido (regra fluente).</summary>
        public const string FxPurpose = "MAAT.BANK.FX_PURPOSE";

        /// <summary><c>MAAT.BANK.FX_PURPOSE_FORMAT</c>: Código de finalidade de câmbio sem 5 dígitos.</summary>
        public const string FxPurposeFormat = "MAAT.BANK.FX_PURPOSE_FORMAT";

        /// <summary><c>MAAT.BANK.FX_PURPOSE_NOT_FOUND</c>: Código de finalidade de câmbio inexistente na tabela.</summary>
        public const string FxPurposeNotFound = "MAAT.BANK.FX_PURPOSE_NOT_FOUND";

        /// <summary><c>MAAT.BANK.INFORMAL_EXCHANGE</c>: Troca de moeda entre pessoas físicas acima de US$ 500.</summary>
        public const string InformalExchange = "MAAT.BANK.INFORMAL_EXCHANGE";

        /// <summary><c>MAAT.BANK.CASH_DECLARATION</c>: Porte de valores acima de US$ 10.000 sem declaração.</summary>
        public const string CashDeclaration = "MAAT.BANK.CASH_DECLARATION";

        /// <summary><c>MAAT.BANK.CET</c>: CET ausente ou incoerente com o contrato (regra fluente).</summary>
        public const string Cet = "MAAT.BANK.CET";

        /// <summary><c>MAAT.BANK.CET_MISSING</c>: CET não informado (zero ou negativo).</summary>
        public const string CetMissing = "MAAT.BANK.CET_MISSING";

        /// <summary><c>MAAT.BANK.CET_FLOWS</c>: Valor liberado ou parcelas inválidos para o cálculo do CET.</summary>
        public const string CetFlows = "MAAT.BANK.CET_FLOWS";

        /// <summary><c>MAAT.BANK.CET_MISMATCH</c>: CET informado diferente do calculado pelos fluxos.</summary>
        public const string CetMismatch = "MAAT.BANK.CET_MISMATCH";

        /// <summary><c>MAAT.BANK.OVERDRAFT_RATE</c>: Juros do cheque especial acima de 8% ao mês.</summary>
        public const string OverdraftRate = "MAAT.BANK.OVERDRAFT_RATE";

        /// <summary><c>MAAT.BANK.REVOLVING_CHARGES</c>: Encargos do rotativo acima de 100% da dívida original.</summary>
        public const string RevolvingCharges = "MAAT.BANK.REVOLVING_CHARGES";

        /// <summary><c>MAAT.BANK.CREDIT_STAGE</c>: Estágio de risco melhor que o mínimo do atraso.</summary>
        public const string CreditStage = "MAAT.BANK.CREDIT_STAGE";

        /// <summary><c>MAAT.BANK.EXPECTED_LOSS</c>: Perda esperada negativa ou acima da exposição.</summary>
        public const string ExpectedLoss = "MAAT.BANK.EXPECTED_LOSS";

        /// <summary><c>MAAT.BANK.CONSIGNED_MARGIN</c>: Parcela acima da margem consignável.</summary>
        public const string ConsignedMargin = "MAAT.BANK.CONSIGNED_MARGIN";

        /// <summary><c>MAAT.BANK.CONSIGNED_INCOME</c>: Renda líquida negativa no cálculo da margem.</summary>
        public const string ConsignedIncome = "MAAT.BANK.CONSIGNED_INCOME";

        /// <summary><c>MAAT.BANK.CORRESPONDENT_FEE</c>: Tarifa cobrada pelo correspondente por conta própria.</summary>
        public const string CorrespondentFee = "MAAT.BANK.CORRESPONDENT_FEE";
    }
}
