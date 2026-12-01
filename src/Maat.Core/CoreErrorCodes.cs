namespace MaatLib
{
    /// <summary>Códigos de erro estáveis emitidos pelo Núcleo da Maat.</summary>
    /// <remarks>Os códigos seguem o formato <c>MAAT.DOMINIO.MOTIVO</c> e não mudam entre versões compatíveis.</remarks>
    public static class CoreErrorCodes
    {
        /// <summary>Regra personalizada (<c>Must</c>) não satisfeita.</summary>
        public const string PredicateInvalid = "MAAT.PREDICATE.INVALID";

        /// <summary>Sequência de dígitos vazia em um algoritmo de dígito verificador.</summary>
        public const string AlgorithmEmptyInput = "MAAT.ALGORITHM.EMPTY_INPUT";

        /// <summary>Caractere que não é dígito em um algoritmo de dígito verificador.</summary>
        public const string AlgorithmNonDigit = "MAAT.ALGORITHM.NON_DIGIT";

        /// <summary>Valor incompatível com a máscara informada.</summary>
        public const string MaskMismatch = "MAAT.MASK.MISMATCH";

        /// <summary>Não há valor vigente para a chave na data informada.</summary>
        public const string ValidityNotFound = "MAAT.VALIDITY.NOT_FOUND";

        /// <summary>Chave inexistente em uma tabela de domínio.</summary>
        public const string TableKeyNotFound = "MAAT.TABLE.KEY_NOT_FOUND";

        /// <summary>Recurso CSV embutido não encontrado.</summary>
        public const string CsvResourceNotFound = "MAAT.CSV.RESOURCE_NOT_FOUND";

        /// <summary>CSV sem linha de cabeçalho.</summary>
        public const string CsvMissingHeader = "MAAT.CSV.MISSING_HEADER";

        /// <summary>Linha do CSV com quantidade de colunas diferente do cabeçalho.</summary>
        public const string CsvColumnCountMismatch = "MAAT.CSV.COLUMN_COUNT_MISMATCH";

        /// <summary>Campo do CSV com aspas abertas e não fechadas.</summary>
        public const string CsvUnterminatedQuote = "MAAT.CSV.UNTERMINATED_QUOTE";

        /// <summary>XML malformado, que não pôde ser lido.</summary>
        public const string XmlMalformed = "MAAT.XML.MALFORMED";

        /// <summary>XML que não respeita o esquema XSD.</summary>
        public const string XmlSchemaViolation = "MAAT.XML.SCHEMA_VIOLATION";

        /// <summary>Campo obrigatório não informado.</summary>
        public const string Required = "MAAT.REQUIRED";

        /// <summary>Valor nulo onde não é permitido.</summary>
        public const string NotNull = "MAAT.NOT_NULL";

        /// <summary>Valor informado onde deveria ser nulo.</summary>
        public const string Null = "MAAT.NULL";

        /// <summary>Texto ou coleção vazio.</summary>
        public const string NotEmpty = "MAAT.NOT_EMPTY";

        /// <summary>Texto ou coleção preenchido onde deveria ser vazio.</summary>
        public const string Empty = "MAAT.EMPTY";

        /// <summary>Texto que não é um número.</summary>
        public const string Number = "MAAT.NUMBER";

        /// <summary>Valor menor ou igual ao limite.</summary>
        public const string GreaterThan = "MAAT.GREATER_THAN";

        /// <summary>Valor menor que o limite.</summary>
        public const string GreaterThanOrEqual = "MAAT.GREATER_THAN_OR_EQUAL";

        /// <summary>Valor maior ou igual ao limite.</summary>
        public const string LessThan = "MAAT.LESS_THAN";

        /// <summary>Valor maior que o limite.</summary>
        public const string LessThanOrEqual = "MAAT.LESS_THAN_OR_EQUAL";

        /// <summary>Valor diferente do esperado.</summary>
        public const string Equal = "MAAT.EQUAL";

        /// <summary>Valor igual ao proibido.</summary>
        public const string NotEqual = "MAAT.NOT_EQUAL";

        /// <summary>Valor fora da faixa.</summary>
        public const string Between = "MAAT.BETWEEN";

        /// <summary>Valor menor ou igual a zero.</summary>
        public const string Positive = "MAAT.POSITIVE";

        /// <summary>Valor negativo.</summary>
        public const string PositiveOrZero = "MAAT.POSITIVE_OR_ZERO";

        /// <summary>Valor maior ou igual a zero.</summary>
        public const string Negative = "MAAT.NEGATIVE";

        /// <summary>Quantidade de caracteres fora da faixa.</summary>
        public const string Length = "MAAT.LENGTH";

        /// <summary>Quantidade de caracteres diferente da exigida.</summary>
        public const string ExactLength = "MAAT.EXACT_LENGTH";

        /// <summary>Menos caracteres que o mínimo.</summary>
        public const string MinLength = "MAAT.MIN_LENGTH";

        /// <summary>Mais caracteres que o máximo.</summary>
        public const string MaxLength = "MAAT.MAX_LENGTH";

        /// <summary>E-mail com formato inválido.</summary>
        public const string Email = "MAAT.EMAIL";

        /// <summary>Texto fora do formato exigido.</summary>
        public const string Matches = "MAAT.MATCHES";

        /// <summary>CPF inválido.</summary>
        public const string Cpf = "MAAT.CPF.INVALID";

        /// <summary>CNPJ inválido.</summary>
        public const string Cnpj = "MAAT.CNPJ.INVALID";
    }
}
