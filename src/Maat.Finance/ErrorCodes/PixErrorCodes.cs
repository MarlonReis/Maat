namespace MaatLib.Finance
{
    /// <summary>Códigos de erro estáveis de Pix: chaves, BR Code, identificadores, prazos e cobrança com vencimento (<c>MAAT.PIX.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class PixErrorCodes
    {
        /// <summary><c>MAAT.PIX.KEY</c>: Chave Pix inválida (regra fluente).</summary>
        public const string Key = "MAAT.PIX.KEY";

        /// <summary><c>MAAT.PIX.KEY_OF_TYPE</c>: Chave Pix inválida para o tipo exigido (regra fluente).</summary>
        public const string KeyOfType = "MAAT.PIX.KEY_OF_TYPE";

        /// <summary><c>MAAT.PIX.KEY_TYPE</c>: Texto que não tem o formato de nenhum tipo de chave.</summary>
        public const string KeyType = "MAAT.PIX.KEY_TYPE";

        /// <summary><c>MAAT.PIX.KEY_INVALID</c>: Chave inválida para o tipo.</summary>
        public const string KeyInvalid = "MAAT.PIX.KEY_INVALID";

        /// <summary><c>MAAT.PIX.BRCODE</c>: BR Code inválido (regra fluente).</summary>
        public const string BrCode = "MAAT.PIX.BRCODE";

        /// <summary><c>MAAT.PIX.BRCODE_CRC</c>: BR Code sem o campo 63 ou com CRC16 diferente.</summary>
        public const string BrCodeCrc = "MAAT.PIX.BRCODE_CRC";

        /// <summary><c>MAAT.PIX.BRCODE_FORMAT</c>: BR Code com TLV malformado ou sem 000201.</summary>
        public const string BrCodeFormat = "MAAT.PIX.BRCODE_FORMAT";

        /// <summary><c>MAAT.PIX.BRCODE_GUI</c>: BR Code sem conta com o GUI br.gov.bcb.pix.</summary>
        public const string BrCodeGui = "MAAT.PIX.BRCODE_GUI";

        /// <summary><c>MAAT.PIX.BRCODE_KEY</c>: BR Code sem chave e sem URL, ou com chave inválida.</summary>
        public const string BrCodeKey = "MAAT.PIX.BRCODE_KEY";

        /// <summary><c>MAAT.PIX.BRCODE_FIELD</c>: Campo obrigatório do BR Code ausente ou inválido.</summary>
        public const string BrCodeField = "MAAT.PIX.BRCODE_FIELD";

        /// <summary><c>MAAT.PIX.END_TO_END_ID</c>: EndToEndId fora do formato.</summary>
        public const string EndToEndId = "MAAT.PIX.END_TO_END_ID";

        /// <summary><c>MAAT.PIX.TXID</c>: Txid fora do formato.</summary>
        public const string TxId = "MAAT.PIX.TXID";

        /// <summary><c>MAAT.PIX.STATIC_TXID</c>: Txid inválido para QR Code estático (regra fluente).</summary>
        public const string StaticTxId = "MAAT.PIX.STATIC_TXID";

        /// <summary><c>MAAT.PIX.DYNAMIC_TXID</c>: Txid inválido para cobrança dinâmica (regra fluente).</summary>
        public const string DynamicTxId = "MAAT.PIX.DYNAMIC_TXID";

        /// <summary><c>MAAT.PIX.NIGHT_LIMIT</c>: Valor acima do limite noturno.</summary>
        public const string NightLimit = "MAAT.PIX.NIGHT_LIMIT";

        /// <summary><c>MAAT.PIX.MED_DEADLINE</c>: Pedido de devolução pelo MED fora do prazo.</summary>
        public const string MedDeadline = "MAAT.PIX.MED_DEADLINE";

        /// <summary><c>MAAT.PIX.MED_CONTESTATION</c>: Contestação da devolução fora do prazo.</summary>
        public const string MedContestation = "MAAT.PIX.MED_CONTESTATION";

        /// <summary><c>MAAT.PIX.AUTOMATIC_WINDOW</c>: Cobrança do Pix Automático fora da janela de 10 a 2 dias.</summary>
        public const string AutomaticWindow = "MAAT.PIX.AUTOMATIC_WINDOW";

        /// <summary><c>MAAT.PIX.SCHEDULE</c>: Pix Agendado para hoje ou para o passado.</summary>
        public const string Schedule = "MAAT.PIX.SCHEDULE";

        /// <summary><c>MAAT.PIX.RECURRENCE</c>: Periodicidade do Pix Automático inexistente.</summary>
        public const string Recurrence = "MAAT.PIX.RECURRENCE";

        /// <summary><c>MAAT.PIX.DUE_CHARGE</c>: Cobrança com vencimento inválida (regra fluente).</summary>
        public const string DueCharge = "MAAT.PIX.DUE_CHARGE";

        /// <summary><c>MAAT.PIX.DUE_CHARGE_AMOUNT</c>: Valor original da cobv não positivo.</summary>
        public const string DueChargeAmount = "MAAT.PIX.DUE_CHARGE_AMOUNT";

        /// <summary><c>MAAT.PIX.DUE_CHARGE_VALIDITY</c>: Validade após o vencimento negativa.</summary>
        public const string DueChargeValidity = "MAAT.PIX.DUE_CHARGE_VALIDITY";

        /// <summary><c>MAAT.PIX.DUE_CHARGE_PENALTY</c>: Multa com modalidade ou valor inválidos.</summary>
        public const string DueChargePenalty = "MAAT.PIX.DUE_CHARGE_PENALTY";

        /// <summary><c>MAAT.PIX.DUE_CHARGE_INTEREST</c>: Juros com modalidade ou valor inválidos.</summary>
        public const string DueChargeInterest = "MAAT.PIX.DUE_CHARGE_INTEREST";

        /// <summary><c>MAAT.PIX.DUE_CHARGE_ABATEMENT</c>: Abatimento com modalidade ou valor inválidos.</summary>
        public const string DueChargeAbatement = "MAAT.PIX.DUE_CHARGE_ABATEMENT";

        /// <summary><c>MAAT.PIX.DUE_CHARGE_DISCOUNT</c>: Desconto com modalidade, datas ou valores inválidos.</summary>
        public const string DueChargeDiscount = "MAAT.PIX.DUE_CHARGE_DISCOUNT";
    }
}
