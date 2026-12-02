namespace MaatLib.Rules
{
    /// <summary>Códigos de erro estáveis da área Texto (<c>MAAT.STRING.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class StringErrorCodes
    {
        /// <summary><c>MAAT.STRING.BYTE_LENGTH</c>: Texto que passa do limite de bytes na codificação informada.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ter no máximo {max} bytes; tem {length}.</c></remarks>
        public const string ByteLength = "MAAT.STRING.BYTE_LENGTH";

        /// <summary><c>MAAT.STRING.STARTS_WITH</c>: Texto que não começa com o prefixo.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve começar com {compare}.</c></remarks>
        public const string StartsWith = "MAAT.STRING.STARTS_WITH";

        /// <summary><c>MAAT.STRING.ENDS_WITH</c>: Texto que não termina com o sufixo.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve terminar com {compare}.</c></remarks>
        public const string EndsWith = "MAAT.STRING.ENDS_WITH";

        /// <summary><c>MAAT.STRING.CONTAINS</c>: Texto que não contém o trecho.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve conter {compare}.</c></remarks>
        public const string Contains = "MAAT.STRING.CONTAINS";

        /// <summary><c>MAAT.STRING.NOT_CONTAINS</c>: Texto que contém o trecho proibido.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não pode conter {compare}.</c></remarks>
        public const string NotContains = "MAAT.STRING.NOT_CONTAINS";

        /// <summary><c>MAAT.STRING.DIGITS</c>: Texto com caractere que não é dígito de 0 a 9.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve conter apenas dígitos.</c></remarks>
        public const string Digits = "MAAT.STRING.DIGITS";

        /// <summary><c>MAAT.STRING.LETTERS</c>: Texto com caractere que não é letra.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve conter apenas letras.</c></remarks>
        public const string Letters = "MAAT.STRING.LETTERS";

        /// <summary><c>MAAT.STRING.ALPHANUMERIC</c>: Texto com caractere que não é letra nem dígito.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve conter apenas letras e dígitos.</c></remarks>
        public const string Alphanumeric = "MAAT.STRING.ALPHANUMERIC";

        /// <summary><c>MAAT.STRING.ASCII</c>: Texto com caractere fora da tabela ASCII.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve conter apenas caracteres ASCII.</c></remarks>
        public const string Ascii = "MAAT.STRING.ASCII";

        /// <summary><c>MAAT.STRING.NO_ACCENTS</c>: Texto com acento ou outro sinal diacrítico.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não pode ter acentos.</c></remarks>
        public const string NoAccents = "MAAT.STRING.NO_ACCENTS";

        /// <summary><c>MAAT.STRING.UPPER_CASE</c>: Texto com letra minúscula.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve estar em letras maiúsculas.</c></remarks>
        public const string UpperCase = "MAAT.STRING.UPPER_CASE";

        /// <summary><c>MAAT.STRING.LOWER_CASE</c>: Texto com letra maiúscula.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve estar em letras minúsculas.</c></remarks>
        public const string LowerCase = "MAAT.STRING.LOWER_CASE";

        /// <summary><c>MAAT.STRING.TRIMMED</c>: Texto com espaço no início ou no fim.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não pode começar nem terminar com espaços.</c></remarks>
        public const string Trimmed = "MAAT.STRING.TRIMMED";

        /// <summary><c>MAAT.STRING.NO_CONTROL_CHARS</c>: Texto com caractere de controle, como tabulação ou quebra de linha.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não pode ter caracteres de controle.</c></remarks>
        public const string NoControlChars = "MAAT.STRING.NO_CONTROL_CHARS";

        /// <summary><c>MAAT.STRING.ALLOWED_CHARS</c>: Texto com caractere fora do conjunto permitido.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} só pode conter os caracteres {compare}.</c></remarks>
        public const string AllowedChars = "MAAT.STRING.ALLOWED_CHARS";

        /// <summary><c>MAAT.STRING.EQUAL_IGNORING_CASE_AND_ACCENTS</c>: Texto diferente do esperado mesmo ignorando maiúsculas e acentos.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser igual a {compare}.</c></remarks>
        public const string EqualIgnoringCaseAndAccents = "MAAT.STRING.EQUAL_IGNORING_CASE_AND_ACCENTS";
    }
}
