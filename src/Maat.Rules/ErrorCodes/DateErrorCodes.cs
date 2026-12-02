namespace MaatLib.Rules
{
    /// <summary>Códigos de erro estáveis da área Datas e horas (<c>MAAT.DATE.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class DateErrorCodes
    {
        /// <summary><c>MAAT.DATE.DATE</c>: Texto que não é data em nenhum dos formatos informados.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser uma data válida no formato {compare}.</c></remarks>
        public const string Date = "MAAT.DATE.DATE";

        /// <summary><c>MAAT.DATE.IN_PAST</c>: Data igual ou posterior a hoje.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve estar no passado.</c></remarks>
        public const string InPast = "MAAT.DATE.IN_PAST";

        /// <summary><c>MAAT.DATE.IN_FUTURE</c>: Data igual ou anterior a hoje.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve estar no futuro.</c></remarks>
        public const string InFuture = "MAAT.DATE.IN_FUTURE";

        /// <summary><c>MAAT.DATE.TODAY</c>: Data diferente de hoje.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser a data de hoje.</c></remarks>
        public const string Today = "MAAT.DATE.TODAY";

        /// <summary><c>MAAT.DATE.NOT_IN_FUTURE</c>: Data posterior a hoje.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não pode estar no futuro.</c></remarks>
        public const string NotInFuture = "MAAT.DATE.NOT_IN_FUTURE";

        /// <summary><c>MAAT.DATE.AFTER</c>: Data igual ou anterior à de comparação.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser posterior a {compare}.</c></remarks>
        public const string After = "MAAT.DATE.AFTER";

        /// <summary><c>MAAT.DATE.BEFORE</c>: Data igual ou posterior à de comparação.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser anterior a {compare}.</c></remarks>
        public const string Before = "MAAT.DATE.BEFORE";

        /// <summary><c>MAAT.DATE.BETWEEN</c>: Data fora do intervalo.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve estar entre {min} e {max}.</c></remarks>
        public const string Between = "MAAT.DATE.BETWEEN";

        /// <summary><c>MAAT.DATE.MIN_AGE</c>: Idade menor que a mínima.</summary>
        /// <remarks>Mensagem padrão: <c>A idade em {field} deve ser de pelo menos {min} anos.</c></remarks>
        public const string MinAge = "MAAT.DATE.MIN_AGE";

        /// <summary><c>MAAT.DATE.MAX_AGE</c>: Idade maior que a máxima.</summary>
        /// <remarks>Mensagem padrão: <c>A idade em {field} deve ser de no máximo {max} anos.</c></remarks>
        public const string MaxAge = "MAAT.DATE.MAX_AGE";

        /// <summary><c>MAAT.DATE.YEAR_MONTH</c>: Texto que não é competência MM/AAAA.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser uma competência no formato MM/AAAA.</c></remarks>
        public const string YearMonth = "MAAT.DATE.YEAR_MONTH";

        /// <summary><c>MAAT.DATE.TIME</c>: Texto que não é horário válido.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um horário no formato HH:mm ou HH:mm:ss.</c></remarks>
        public const string Time = "MAAT.DATE.TIME";

        /// <summary><c>MAAT.DATE.DAY_OF_WEEK</c>: Data em dia da semana não permitido.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve cair em um destes dias: {compare}.</c></remarks>
        public const string DayOfWeek = "MAAT.DATE.DAY_OF_WEEK";

        /// <summary><c>MAAT.DATE.NOT_WEEKEND</c>: Data em fim de semana.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não pode cair em sábado ou domingo.</c></remarks>
        public const string NotWeekend = "MAAT.DATE.NOT_WEEKEND";

        /// <summary><c>MAAT.DATE.SQL_DATE_TIME_RANGE</c>: Data fora do intervalo do tipo <c>datetime</c> do SQL Server.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve estar entre 01/01/1753 e 31/12/9999.</c></remarks>
        public const string SqlDateTimeRange = "MAAT.DATE.SQL_DATE_TIME_RANGE";
    }
}
