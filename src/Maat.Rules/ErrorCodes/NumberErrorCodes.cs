namespace MaatLib.Rules
{
    /// <summary>Códigos de erro estáveis da área Números (<c>MAAT.NUMBER.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class NumberErrorCodes
    {
        /// <summary><c>MAAT.NUMBER.INTEGER</c>: Texto que não é um número inteiro na cultura informada.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um número inteiro.</c></remarks>
        public const string IsInteger = "MAAT.NUMBER.INTEGER";

        /// <summary><c>MAAT.NUMBER.DECIMAL</c>: Texto que não é um número decimal na cultura informada.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um número decimal.</c></remarks>
        public const string IsDecimal = "MAAT.NUMBER.DECIMAL";

        /// <summary><c>MAAT.NUMBER.ZERO</c>: Valor diferente de zero.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser zero.</c></remarks>
        public const string Zero = "MAAT.NUMBER.ZERO";

        /// <summary><c>MAAT.NUMBER.NOT_ZERO</c>: Valor igual a zero.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não pode ser zero.</c></remarks>
        public const string NotZero = "MAAT.NUMBER.NOT_ZERO";

        /// <summary><c>MAAT.NUMBER.MULTIPLE_OF</c>: Valor que não é múltiplo do divisor.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser múltiplo de {compare}.</c></remarks>
        public const string MultipleOf = "MAAT.NUMBER.MULTIPLE_OF";

        /// <summary><c>MAAT.NUMBER.EVEN</c>: Valor ímpar.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um número par.</c></remarks>
        public const string Even = "MAAT.NUMBER.EVEN";

        /// <summary><c>MAAT.NUMBER.ODD</c>: Valor par.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um número ímpar.</c></remarks>
        public const string Odd = "MAAT.NUMBER.ODD";

        /// <summary><c>MAAT.NUMBER.MAX_DECIMAL_PLACES</c>: Valor com mais casas decimais que o permitido.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ter no máximo {max} casas decimais.</c></remarks>
        public const string MaxDecimalPlaces = "MAAT.NUMBER.MAX_DECIMAL_PLACES";

        /// <summary><c>MAAT.NUMBER.PRECISION_SCALE</c>: Valor que não cabe em <c>decimal(p, s)</c>.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ter no máximo {precision} dígitos, com até {scale} casas decimais.</c></remarks>
        public const string PrecisionScale = "MAAT.NUMBER.PRECISION_SCALE";

        /// <summary><c>MAAT.NUMBER.FINITE</c>: <c>NaN</c> ou infinito.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um número finito.</c></remarks>
        public const string Finite = "MAAT.NUMBER.FINITE";

        /// <summary><c>MAAT.NUMBER.PERCENTAGE</c>: Valor fora do intervalo de 0 a 100.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um percentual entre 0 e 100.</c></remarks>
        public const string Percentage = "MAAT.NUMBER.PERCENTAGE";

        /// <summary><c>MAAT.NUMBER.FITS_IN</c>: Valor que estoura o tipo inteiro de destino.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve estar entre {min} e {max} para caber em {compare}.</c></remarks>
        public const string FitsIn = "MAAT.NUMBER.FITS_IN";
    }
}
