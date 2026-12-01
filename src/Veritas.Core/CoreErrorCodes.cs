namespace VeritasLib
{
    /// <summary>Códigos de erro estáveis emitidos pelo Núcleo da Veritas.</summary>
    /// <remarks>Os códigos seguem o formato <c>VER.DOMINIO.MOTIVO</c> e não mudam entre versões compatíveis.</remarks>
    public static class CoreErrorCodes
    {
        /// <summary>Regra personalizada (<c>Must</c>) não satisfeita.</summary>
        public const string PredicateInvalid = "VER.PREDICATE.INVALID";

        /// <summary>Sequência de dígitos vazia em um algoritmo de dígito verificador.</summary>
        public const string AlgorithmEmptyInput = "VER.ALGORITHM.EMPTY_INPUT";

        /// <summary>Caractere que não é dígito em um algoritmo de dígito verificador.</summary>
        public const string AlgorithmNonDigit = "VER.ALGORITHM.NON_DIGIT";

        /// <summary>Valor incompatível com a máscara informada.</summary>
        public const string MaskMismatch = "VER.MASK.MISMATCH";

        /// <summary>Não há valor vigente para a chave na data informada.</summary>
        public const string ValidityNotFound = "VER.VALIDITY.NOT_FOUND";

        /// <summary>Chave inexistente em uma tabela de domínio.</summary>
        public const string TableKeyNotFound = "VER.TABLE.KEY_NOT_FOUND";

        /// <summary>Recurso CSV embutido não encontrado.</summary>
        public const string CsvResourceNotFound = "VER.CSV.RESOURCE_NOT_FOUND";

        /// <summary>CSV sem linha de cabeçalho.</summary>
        public const string CsvMissingHeader = "VER.CSV.MISSING_HEADER";

        /// <summary>Linha do CSV com quantidade de colunas diferente do cabeçalho.</summary>
        public const string CsvColumnCountMismatch = "VER.CSV.COLUMN_COUNT_MISMATCH";

        /// <summary>Campo do CSV com aspas abertas e não fechadas.</summary>
        public const string CsvUnterminatedQuote = "VER.CSV.UNTERMINATED_QUOTE";

        /// <summary>XML malformado, que não pôde ser lido.</summary>
        public const string XmlMalformed = "VER.XML.MALFORMED";

        /// <summary>XML que não respeita o esquema XSD.</summary>
        public const string XmlSchemaViolation = "VER.XML.SCHEMA_VIOLATION";

        /// <summary>Campo obrigatório não informado.</summary>
        public const string Required = "VER.REQUIRED";

        /// <summary>Valor nulo onde não é permitido.</summary>
        public const string NotNull = "VER.NOT_NULL";

        /// <summary>Valor informado onde deveria ser nulo.</summary>
        public const string Null = "VER.NULL";

        /// <summary>Texto ou coleção vazio.</summary>
        public const string NotEmpty = "VER.NOT_EMPTY";

        /// <summary>Texto ou coleção preenchido onde deveria ser vazio.</summary>
        public const string Empty = "VER.EMPTY";

        /// <summary>Texto que não é um número.</summary>
        public const string Number = "VER.NUMBER";

        /// <summary>Valor menor ou igual ao limite.</summary>
        public const string GreaterThan = "VER.GREATER_THAN";

        /// <summary>Valor menor que o limite.</summary>
        public const string GreaterThanOrEqual = "VER.GREATER_THAN_OR_EQUAL";

        /// <summary>Valor maior ou igual ao limite.</summary>
        public const string LessThan = "VER.LESS_THAN";

        /// <summary>Valor maior que o limite.</summary>
        public const string LessThanOrEqual = "VER.LESS_THAN_OR_EQUAL";

        /// <summary>Valor diferente do esperado.</summary>
        public const string Equal = "VER.EQUAL";

        /// <summary>Valor igual ao proibido.</summary>
        public const string NotEqual = "VER.NOT_EQUAL";

        /// <summary>Valor fora da faixa.</summary>
        public const string Between = "VER.BETWEEN";

        /// <summary>Valor menor ou igual a zero.</summary>
        public const string Positive = "VER.POSITIVE";

        /// <summary>Valor negativo.</summary>
        public const string PositiveOrZero = "VER.POSITIVE_OR_ZERO";

        /// <summary>Valor maior ou igual a zero.</summary>
        public const string Negative = "VER.NEGATIVE";

        /// <summary>Quantidade de caracteres fora da faixa.</summary>
        public const string Length = "VER.LENGTH";

        /// <summary>Quantidade de caracteres diferente da exigida.</summary>
        public const string ExactLength = "VER.EXACT_LENGTH";

        /// <summary>Menos caracteres que o mínimo.</summary>
        public const string MinLength = "VER.MIN_LENGTH";

        /// <summary>Mais caracteres que o máximo.</summary>
        public const string MaxLength = "VER.MAX_LENGTH";

        /// <summary>E-mail com formato inválido.</summary>
        public const string Email = "VER.EMAIL";

        /// <summary>Texto fora do formato exigido.</summary>
        public const string Matches = "VER.MATCHES";

        /// <summary>CPF inválido.</summary>
        public const string Cpf = "VER.CPF.INVALID";

        /// <summary>CNPJ inválido.</summary>
        public const string Cnpj = "VER.CNPJ.INVALID";
    }
}
