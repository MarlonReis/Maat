using System;
using System.Collections.Generic;
using System.Globalization;
using MaatLib.Fluent;
using MaatLib.Rules.Internal;
using MaatLib.Time;

namespace MaatLib.Rules.Dates
{
    /// <summary>Exige texto com data em um dos formatos exatos, com cultura invariante.</summary>
    internal sealed class IsDateRule<T> : Rule<T, string?>
    {
        private readonly string[] formats;

        internal IsDateRule(IEnumerable<string> formats) => this.formats = Lists.NotEmpty(formats, nameof(formats));

        public override string Code => DateErrorCodes.Date;

        public override string DefaultMessage => RuleMessages.DateDate;

        protected override bool IsValid(T instance, string? value) =>
            DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

        protected override RuleOutcome Describe(T instance, string? value) =>
            RuleOutcome.Invalid().WithArgument("compare", string.Join(", ", formats));
    }

    /// <summary>Posição de uma data em relação a hoje.</summary>
    internal enum RelativeDay
    {
        /// <summary>Antes de hoje.</summary>
        Past,

        /// <summary>Depois de hoje.</summary>
        Future,

        /// <summary>Hoje.</summary>
        Today,

        /// <summary>Hoje ou antes.</summary>
        NotFuture,
    }

    /// <summary>Compara uma data com hoje pelo <see cref="IClock"/>. <see cref="DateTime"/> compara só a data.</summary>
    internal sealed class RelativeDateRule<T> : Rule<T, DateTime>
    {
        private readonly IClock clock;
        private readonly RelativeDay expected;

        internal RelativeDateRule(IClock clock, RelativeDay expected)
        {
            this.clock = Guard.NotNull(clock, nameof(clock));
            this.expected = expected;
        }

        public override string Code => Relative.Code(expected);

        public override string DefaultMessage => Relative.Message(expected);

        protected override bool IsValid(T instance, DateTime value) => Relative.Accepts(expected, value.Date.CompareTo(clock.Today));

        protected override RuleOutcome Describe(T instance, DateTime value) => RuleOutcome.Invalid().WithArgument("value", DateText.Of(value));
    }

    /// <summary>Compara um instante com agora pelo <see cref="IClock"/>; <c>Today</c> compara a data no fuso do relógio.</summary>
    internal sealed class RelativeInstantRule<T> : Rule<T, DateTimeOffset>
    {
        private readonly IClock clock;
        private readonly RelativeDay expected;

        internal RelativeInstantRule(IClock clock, RelativeDay expected)
        {
            this.clock = Guard.NotNull(clock, nameof(clock));
            this.expected = expected;
        }

        public override string Code => Relative.Code(expected);

        public override string DefaultMessage => Relative.Message(expected);

        protected override bool IsValid(T instance, DateTimeOffset value)
        {
            var now = clock.Now;
            var comparison = expected == RelativeDay.Today ? value.ToOffset(now.Offset).Date.CompareTo(now.Date) : value.CompareTo(now);
            return Relative.Accepts(expected, comparison);
        }

        protected override RuleOutcome Describe(T instance, DateTimeOffset value) => RuleOutcome.Invalid().WithArgument("value", DateText.Of(value));
    }

    /// <summary>Códigos, mensagens e critério de cada <see cref="RelativeDay"/>.</summary>
    internal static class Relative
    {
        internal static string Code(RelativeDay expected)
        {
            switch (expected)
            {
                case RelativeDay.Past:
                    return DateErrorCodes.InPast;
                case RelativeDay.Future:
                    return DateErrorCodes.InFuture;
                case RelativeDay.Today:
                    return DateErrorCodes.Today;
                default:
                    return DateErrorCodes.NotInFuture;
            }
        }

        internal static string Message(RelativeDay expected)
        {
            switch (expected)
            {
                case RelativeDay.Past:
                    return RuleMessages.DateInPast;
                case RelativeDay.Future:
                    return RuleMessages.DateInFuture;
                case RelativeDay.Today:
                    return RuleMessages.DateToday;
                default:
                    return RuleMessages.DateNotInFuture;
            }
        }

        internal static bool Accepts(RelativeDay expected, int comparison)
        {
            switch (expected)
            {
                case RelativeDay.Past:
                    return comparison < 0;
                case RelativeDay.Future:
                    return comparison > 0;
                case RelativeDay.Today:
                    return comparison == 0;
                default:
                    return comparison <= 0;
            }
        }
    }

    /// <summary>Exige data posterior (<c>After</c>) ou anterior (<c>Before</c>) à de comparação, fixa ou de outro campo.</summary>
    internal sealed class DateOrderRule<T, TField> : Rule<T, TField>
        where TField : struct, IComparable<TField>, IFormattable
    {
        private readonly Func<T, TField> other;
        private readonly bool after;

        internal DateOrderRule(Func<T, TField> other, bool after)
        {
            this.other = Guard.NotNull(other, nameof(other));
            this.after = after;
        }

        public override string Code => after ? DateErrorCodes.After : DateErrorCodes.Before;

        public override string DefaultMessage => after ? RuleMessages.DateAfter : RuleMessages.DateBefore;

        protected override bool IsValid(T instance, TField value) => after ? value.CompareTo(other(instance)) > 0 : value.CompareTo(other(instance)) < 0;

        protected override RuleOutcome Describe(T instance, TField value) =>
            RuleOutcome.Invalid().WithArgument("value", DateText.Of(value)).WithArgument("compare", DateText.Of(other(instance)));
    }

    /// <summary>Exige data entre duas outras, inclusive, vindas de outros campos.</summary>
    internal sealed class DateBetweenRule<T, TField> : Rule<T, TField>
        where TField : struct, IComparable<TField>, IFormattable
    {
        private readonly Func<T, TField> min;
        private readonly Func<T, TField> max;

        internal DateBetweenRule(Func<T, TField> min, Func<T, TField> max)
        {
            this.min = Guard.NotNull(min, nameof(min));
            this.max = Guard.NotNull(max, nameof(max));
        }

        public override string Code => DateErrorCodes.Between;

        public override string DefaultMessage => RuleMessages.DateBetween;

        protected override bool IsValid(T instance, TField value) => value.CompareTo(min(instance)) >= 0 && value.CompareTo(max(instance)) <= 0;

        protected override RuleOutcome Describe(T instance, TField value) =>
            RuleOutcome.Invalid().WithArgument("value", DateText.Of(value))
                .WithArgument("min", DateText.Of(min(instance))).WithArgument("max", DateText.Of(max(instance)));
    }

    /// <summary>Exige idade mínima ou máxima, em anos completos, a partir da data de nascimento.</summary>
    internal sealed class AgeRule<T> : Rule<T, DateTime>
    {
        private readonly int years;
        private readonly IClock clock;
        private readonly bool minimum;

        internal AgeRule(int years, IClock clock, bool minimum)
        {
            this.years = Guard.NotNegative(years, nameof(years));
            this.clock = Guard.NotNull(clock, nameof(clock));
            this.minimum = minimum;
        }

        public override string Code => minimum ? DateErrorCodes.MinAge : DateErrorCodes.MaxAge;

        public override string DefaultMessage => minimum ? RuleMessages.DateMinAge : RuleMessages.DateMaxAge;

        protected override bool IsValid(T instance, DateTime value)
        {
            var age = Age.Of(value, clock.Today);
            return minimum ? age >= years : age <= years;
        }

        protected override RuleOutcome Describe(T instance, DateTime value) =>
            RuleOutcome.Invalid().WithArgument("value", DateText.Of(value)).WithArgument(minimum ? "min" : "max", years);
    }

    /// <summary>Cálculo de idade em anos completos.</summary>
    /// <remarks>
    /// Quem nasceu em 29 de fevereiro completa anos em 1º de março nos anos não bissextos, pela regra do art. 132, § 3º,
    /// do Código Civil (o prazo em anos vence no dia seguinte quando falta o dia correspondente).
    /// </remarks>
    internal static class Age
    {
        internal static int Of(DateTime birthDate, DateTime today)
        {
            var age = today.Year - birthDate.Year;
            return Birthday(birthDate, today.Year) > today.Date ? age - 1 : age;
        }

        internal static DateTime Birthday(DateTime birthDate, int year) =>
            birthDate.Month == 2 && birthDate.Day == 29 && !DateTime.IsLeapYear(year)
                ? new DateTime(year, 3, 1)
                : new DateTime(year, birthDate.Month, birthDate.Day);
    }

    /// <summary>Exige competência no formato <c>MM/AAAA</c>, com mês de 01 a 12 e ano de 0001 a 9999.</summary>
    internal sealed class YearMonthRule<T> : Rule<T, string?>
    {
        internal static YearMonthRule<T> Instance { get; } = new YearMonthRule<T>();

        public override string Code => DateErrorCodes.YearMonth;

        public override string DefaultMessage => RuleMessages.DateYearMonth;

        protected override bool IsValid(T instance, string? value) =>
            DateTime.TryParseExact(value, "MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
    }

    /// <summary>Exige horário <c>HH:mm</c> ou <c>HH:mm:ss</c>, de 00:00 a 23:59:59.</summary>
    internal sealed class TimeRule<T> : Rule<T, string?>
    {
        private static readonly string[] Formats = { "HH:mm", "HH:mm:ss" };

        internal static TimeRule<T> Instance { get; } = new TimeRule<T>();

        public override string Code => DateErrorCodes.Time;

        public override string DefaultMessage => RuleMessages.DateTime;

        protected override bool IsValid(T instance, string? value) =>
            DateTime.TryParseExact(value, Formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
    }

    /// <summary>Exige data em um dos dias da semana permitidos.</summary>
    internal sealed class DayOfWeekRule<T> : Rule<T, DateTime>
    {
        private readonly DayOfWeek[] days;

        internal DayOfWeekRule(IEnumerable<DayOfWeek> days)
        {
            this.days = Lists.NotEmpty(days, nameof(days));
            foreach (var day in this.days)
            {
                if (day < DayOfWeek.Sunday || day > DayOfWeek.Saturday)
                {
                    throw new ArgumentOutOfRangeException(nameof(days), day, RuleMessages.UndefinedEnumValue);
                }
            }
        }

        public override string Code => DateErrorCodes.DayOfWeek;

        public override string DefaultMessage => RuleMessages.DateDayOfWeek;

        protected override bool IsValid(T instance, DateTime value) => Array.IndexOf(days, value.DayOfWeek) != -1;

        protected override RuleOutcome Describe(T instance, DateTime value) =>
            RuleOutcome.Invalid().WithArgument("value", DateText.Of(value)).WithArgument("compare", DateText.Days(days));
    }

    /// <summary>Exige data em dia útil da semana (segunda a sexta).</summary>
    internal sealed class NotWeekendRule<T> : Rule<T, DateTime>
    {
        internal static NotWeekendRule<T> Instance { get; } = new NotWeekendRule<T>();

        public override string Code => DateErrorCodes.NotWeekend;

        public override string DefaultMessage => RuleMessages.DateNotWeekend;

        protected override bool IsValid(T instance, DateTime value) => value.DayOfWeek != DayOfWeek.Saturday && value.DayOfWeek != DayOfWeek.Sunday;

        protected override RuleOutcome Describe(T instance, DateTime value) => RuleOutcome.Invalid().WithArgument("value", DateText.Of(value));
    }

    /// <summary>Exige data no intervalo do tipo <c>datetime</c> do SQL Server: de 01/01/1753 a 31/12/9999.</summary>
    internal sealed class SqlDateTimeRangeRule<T> : Rule<T, DateTime>
    {
        internal static readonly DateTime Min = new DateTime(1753, 1, 1);

        internal static SqlDateTimeRangeRule<T> Instance { get; } = new SqlDateTimeRangeRule<T>();

        public override string Code => DateErrorCodes.SqlDateTimeRange;

        public override string DefaultMessage => RuleMessages.DateSqlDateTimeRange;

        protected override bool IsValid(T instance, DateTime value) => value >= Min;

        protected override RuleOutcome Describe(T instance, DateTime value) => RuleOutcome.Invalid().WithArgument("value", DateText.Of(value));
    }

    /// <summary>Formatação de datas em pt-BR para as mensagens.</summary>
    internal static class DateText
    {
        internal static string Of(IFormattable value) => value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

        internal static string Days(DayOfWeek[] days)
        {
            var names = new string[days.Length];
            for (var index = 0; index < days.Length; index++)
            {
                names[index] = Name(days[index]);
            }

            return string.Join(", ", names);
        }

        /// <summary>Nome do dia em pt-BR. O dia já foi conferido (0 a 6) na criação da regra.</summary>
        private static string Name(DayOfWeek day) =>
            day switch
            {
                DayOfWeek.Sunday => "domingo",
                DayOfWeek.Monday => "segunda-feira",
                DayOfWeek.Tuesday => "terça-feira",
                DayOfWeek.Wednesday => "quarta-feira",
                DayOfWeek.Thursday => "quinta-feira",
                DayOfWeek.Friday => "sexta-feira",
                _ => "sábado",
            };
    }
}
