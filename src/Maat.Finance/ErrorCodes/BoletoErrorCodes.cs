namespace MaatLib.Finance
{
    /// <summary>Códigos de erro estáveis de boleto de cobrança e arrecadação (FEBRABAN) (<c>MAAT.BOLETO.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class BoletoErrorCodes
    {
        /// <summary><c>MAAT.BOLETO.BARCODE</c>: Código de barras do boleto inválido (regra fluente).</summary>
        public const string Barcode = "MAAT.BOLETO.BARCODE";

        /// <summary><c>MAAT.BOLETO.LINE</c>: Linha digitável inválida (regra fluente).</summary>
        public const string Line = "MAAT.BOLETO.LINE";

        /// <summary><c>MAAT.BOLETO.COLLECTION</c>: Código de arrecadação inválido (regra fluente).</summary>
        public const string Collection = "MAAT.BOLETO.COLLECTION";

        /// <summary><c>MAAT.BOLETO.FORMAT</c>: Código de barras sem 44 dígitos ou linha sem 47.</summary>
        public const string Format = "MAAT.BOLETO.FORMAT";

        /// <summary><c>MAAT.BOLETO.CHECK_DIGIT</c>: DV geral do boleto não confere.</summary>
        public const string CheckDigit = "MAAT.BOLETO.CHECK_DIGIT";

        /// <summary><c>MAAT.BOLETO.FIELD_CHECK_DIGIT</c>: DV de um campo ou bloco da linha digitável não confere.</summary>
        public const string FieldCheckDigit = "MAAT.BOLETO.FIELD_CHECK_DIGIT";

        /// <summary><c>MAAT.BOLETO.DUE_DATE_FACTOR</c>: Fator de vencimento fora de 1000 a 9999.</summary>
        public const string DueDateFactor = "MAAT.BOLETO.DUE_DATE_FACTOR";

        /// <summary><c>MAAT.BOLETO.COLLECTION_FORMAT</c>: Código de arrecadação fora do formato.</summary>
        public const string CollectionFormat = "MAAT.BOLETO.COLLECTION_FORMAT";

        /// <summary><c>MAAT.BOLETO.COLLECTION_CHECK_DIGIT</c>: DV geral do código de arrecadação não confere.</summary>
        public const string CollectionCheckDigit = "MAAT.BOLETO.COLLECTION_CHECK_DIGIT";
    }
}
