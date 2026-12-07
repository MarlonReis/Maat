namespace MaatLib.Labor
{
    /// <summary>Códigos de erro estáveis da área CLT e das normas do MTE (<c>MAAT.CLT.*</c>).</summary>
    public static class CltErrorCodes
    {
        /// <summary><c>MAAT.CLT.AMOUNT</c>: Valor fora do intervalo aceito por um cálculo trabalhista.</summary>
        public const string Amount = "MAAT.CLT.AMOUNT";

        /// <summary><c>MAAT.CLT.SHIFT</c>: Turno de trabalho inválido (fim antes do início, mais de 24 horas ou sobreposto a outro).</summary>
        public const string Shift = "MAAT.CLT.SHIFT";

        /// <summary><c>MAAT.CLT.DAILY_LIMIT</c>: Jornada diária acima de 8 horas mais 2 horas extras.</summary>
        public const string DailyLimit = "MAAT.CLT.DAILY_LIMIT";

        /// <summary><c>MAAT.CLT.WEEKLY_LIMIT</c>: Jornada semanal normal acima de 44 horas.</summary>
        public const string WeeklyLimit = "MAAT.CLT.WEEKLY_LIMIT";

        /// <summary><c>MAAT.CLT.REST_BETWEEN_SHIFTS</c>: Intervalo entre jornadas menor que 11 horas.</summary>
        public const string RestBetweenShifts = "MAAT.CLT.REST_BETWEEN_SHIFTS";

        /// <summary><c>MAAT.CLT.TIME_CLOCK_FILE</c>: Arquivo AFD fora do leiaute da Portaria MTP 671/2021.</summary>
        public const string TimeClockFile = "MAAT.CLT.TIME_CLOCK_FILE";

        /// <summary><c>MAAT.CLT.JOURNEY_FILE</c>: Arquivo AEJ fora do leiaute da Portaria MTP 671/2021.</summary>
        public const string JourneyFile = "MAAT.CLT.JOURNEY_FILE";

        /// <summary><c>MAAT.CLT.MEDICAL_EXAM</c>: Exame médico ocupacional (ASO) vencido ou fora do prazo da NR-7.</summary>
        public const string MedicalExam = "MAAT.CLT.MEDICAL_EXAM";

        /// <summary><c>MAAT.CLT.RISK_PROGRAM</c>: PGR sem revisão no prazo da NR-1.</summary>
        public const string RiskProgram = "MAAT.CLT.RISK_PROGRAM";

        /// <summary><c>MAAT.CLT.APPRENTICE_QUOTA</c>: Número de aprendizes fora da cota de 5% a 15%.</summary>
        public const string ApprenticeQuota = "MAAT.CLT.APPRENTICE_QUOTA";

        /// <summary><c>MAAT.CLT.DISABILITY_QUOTA</c>: Número de pessoas com deficiência abaixo da cota de 2% a 5%.</summary>
        public const string DisabilityQuota = "MAAT.CLT.DISABILITY_QUOTA";

        /// <summary><c>MAAT.CLT.MINIMUM_WAGE</c>: Salário abaixo do salário mínimo nacional.</summary>
        public const string MinimumWage = "MAAT.CLT.MINIMUM_WAGE";

        /// <summary><c>MAAT.CLT.STATE_WAGE_FLOOR</c>: Salário abaixo do piso salarial estadual.</summary>
        public const string StateWageFloor = "MAAT.CLT.STATE_WAGE_FLOOR";

        /// <summary><c>MAAT.CLT.WAGE_TABLE_NOT_FOUND</c>: Não há salário mínimo ou piso vigente na data.</summary>
        public const string WageTableNotFound = "MAAT.CLT.WAGE_TABLE_NOT_FOUND";

        /// <summary><c>MAAT.CLT.VACATION</c>: Férias acima dos dias a que o empregado tem direito.</summary>
        public const string Vacation = "MAAT.CLT.VACATION";

        /// <summary><c>MAAT.CLT.VACATION_SPLIT</c>: Fracionamento de férias fora do art. 134 da CLT.</summary>
        public const string VacationSplit = "MAAT.CLT.VACATION_SPLIT";
    }
}
