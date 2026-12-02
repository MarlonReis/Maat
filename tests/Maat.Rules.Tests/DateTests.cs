using System;
using MaatLib.Rules.Dates;
using MaatLib.Time;
using Xunit;

namespace MaatLib.Rules.Tests
{
    public sealed class FixedClock : IClock
    {
        public FixedClock(DateTimeOffset now) => Now = now;

        public DateTime Today => Now.Date;

        public DateTimeOffset Now { get; }
    }

    public sealed class DateTests
    {
        private static readonly DateTimeOffset Noon = new DateTimeOffset(2025, 6, 15, 12, 0, 0, TimeSpan.FromHours(-3));
        private static readonly FixedClock Clock = new FixedClock(Noon);
        private static readonly DateTime Today = new DateTime(2025, 6, 15);

        [Theory]
        [InlineData("31/01/2025", true)]
        [InlineData("31012025", true)]
        [InlineData("2025-01-31", true)]
        [InlineData("31/02/2025", false)]
        [InlineData("29/02/2024", true)]
        [InlineData("29/02/2025", false)]
        [InlineData("1/1/2025", false)]
        [InlineData("2025-01-31T10:00:00", false)]
        public void IsDate_FormatosExatos(string value, bool valid) =>
            Cultures.Each(() => Assert.Equal(valid, Check.Run<string?>(value, b => b.IsDate(new[] { DateFormats.DayMonthYear, DateFormats.Compact, DateFormats.IsoDate })).IsSuccess));

        [Fact]
        public void IsDate_SobrecargasEArgumentos()
        {
            Check.Valid<string?>("2025-01-31T10:00:00", b => b.IsDate(new[] { DateFormats.IsoDateTime }));
            Check.Valid<string?>("2025-01-31T10:00:00-03:00", b => b.IsDate(new[] { DateFormats.IsoDateTimeOffset }));
            Check.Overloads<string?>("x", DateErrorCodes.Date, "O campo Value deve ser uma data válida no formato dd/MM/yyyy, yyyy-MM-dd.",
                (b, m, c) => b.IsDate(new[] { "dd/MM/yyyy", "yyyy-MM-dd" }, m, c), (b, m, c) => b.IsDate(new[] { "dd/MM/yyyy", "yyyy-MM-dd" }, m, c));
            Check.ThrowsNull("formats", () => Check.Run<string?>("x", b => b.IsDate(null!)));
            Check.ThrowsArgument("formats", () => Check.Run<string?>("x", b => b.IsDate(new string[0])));
            Check.ThrowsArgument("formats", () => Check.Run<string?>("x", b => b.IsDate(new string[] { null! })));
        }

        [Theory]
        [InlineData(-1, true, false, false, true)]
        [InlineData(0, false, false, true, true)]
        [InlineData(1, false, true, false, false)]
        public void Relativas_DateTime_ComparaSoAData(int days, bool past, bool future, bool today, bool notFuture)
        {
            var value = Today.AddDays(days).AddHours(23);
            Assert.Equal(past, Check.Run(value, b => b.InPast(Clock)).IsSuccess);
            Assert.Equal(future, Check.Run(value, b => b.InFuture(Clock)).IsSuccess);
            Assert.Equal(today, Check.Run(value, b => b.Today(Clock)).IsSuccess);
            Assert.Equal(notFuture, Check.Run(value, b => b.NotInFuture(Clock)).IsSuccess);
            Assert.Equal(past, Check.Run<DateTime?>(value, b => b.InPast(Clock)).IsSuccess);
            Assert.Equal(future, Check.Run<DateTime?>(value, b => b.InFuture(Clock)).IsSuccess);
            Assert.Equal(today, Check.Run<DateTime?>(value, b => b.Today(Clock)).IsSuccess);
            Assert.Equal(notFuture, Check.Run<DateTime?>(value, b => b.NotInFuture(Clock)).IsSuccess);
        }

        [Theory]
        [InlineData(-1, true, false, true)]
        [InlineData(0, false, false, true)]
        [InlineData(1, false, true, false)]
        public void Relativas_DateTimeOffset_ComparaOInstante(int seconds, bool past, bool future, bool notFuture)
        {
            var value = Noon.AddSeconds(seconds);
            Assert.Equal(past, Check.Run(value, b => b.InPast(Clock)).IsSuccess);
            Assert.Equal(future, Check.Run(value, b => b.InFuture(Clock)).IsSuccess);
            Assert.Equal(notFuture, Check.Run(value, b => b.NotInFuture(Clock)).IsSuccess);
            Assert.True(Check.Run(value, b => b.Today(Clock)).IsSuccess);
            Assert.Equal(past, Check.Run<DateTimeOffset?>(value, b => b.InPast(Clock)).IsSuccess);
            Assert.Equal(future, Check.Run<DateTimeOffset?>(value, b => b.InFuture(Clock)).IsSuccess);
            Assert.Equal(notFuture, Check.Run<DateTimeOffset?>(value, b => b.NotInFuture(Clock)).IsSuccess);
            Assert.True(Check.Run<DateTimeOffset?>(value, b => b.Today(Clock)).IsSuccess);
        }

        [Fact]
        public void Today_DateTimeOffset_ConverteParaOFusoDoRelogio()
        {
            Check.Valid(new DateTimeOffset(2025, 6, 16, 2, 0, 0, TimeSpan.Zero), b => b.Today(Clock));
            Check.Invalid(new DateTimeOffset(2025, 6, 16, 3, 0, 0, TimeSpan.Zero), b => b.Today(Clock), DateErrorCodes.Today, "O campo Value deve ser a data de hoje.");
            Check.Invalid(new DateTimeOffset(2025, 6, 15, 2, 59, 0, TimeSpan.Zero), b => b.Today(Clock), DateErrorCodes.Today);
        }

        [Fact]
        public void Relativas_Sobrecargas()
        {
            var yesterday = Today.AddDays(-1);
            var tomorrow = Today.AddDays(1);
            Check.Overloads(tomorrow, DateErrorCodes.InPast, "O campo Value deve estar no passado.", (b, m, c) => b.InPast(Clock, m, c), (b, m, c) => b.InPast(Clock, m, c));
            Check.Overloads<DateTime?>(tomorrow, DateErrorCodes.InPast, "O campo Value deve estar no passado.", (b, m, c) => b.InPast(Clock, m, c), (b, m, c) => b.InPast(Clock, m, c));
            Check.Overloads(Noon, DateErrorCodes.InPast, "O campo Value deve estar no passado.", (b, m, c) => b.InPast(Clock, m, c), (b, m, c) => b.InPast(Clock, m, c));
            Check.Overloads<DateTimeOffset?>(Noon, DateErrorCodes.InPast, "O campo Value deve estar no passado.", (b, m, c) => b.InPast(Clock, m, c), (b, m, c) => b.InPast(Clock, m, c));
            Check.Overloads(yesterday, DateErrorCodes.InFuture, "O campo Value deve estar no futuro.", (b, m, c) => b.InFuture(Clock, m, c), (b, m, c) => b.InFuture(Clock, m, c));
            Check.Overloads<DateTime?>(yesterday, DateErrorCodes.InFuture, "O campo Value deve estar no futuro.", (b, m, c) => b.InFuture(Clock, m, c), (b, m, c) => b.InFuture(Clock, m, c));
            Check.Overloads(Noon, DateErrorCodes.InFuture, "O campo Value deve estar no futuro.", (b, m, c) => b.InFuture(Clock, m, c), (b, m, c) => b.InFuture(Clock, m, c));
            Check.Overloads<DateTimeOffset?>(Noon, DateErrorCodes.InFuture, "O campo Value deve estar no futuro.", (b, m, c) => b.InFuture(Clock, m, c), (b, m, c) => b.InFuture(Clock, m, c));
            Check.Overloads(yesterday, DateErrorCodes.Today, "O campo Value deve ser a data de hoje.", (b, m, c) => b.Today(Clock, m, c), (b, m, c) => b.Today(Clock, m, c));
            Check.Overloads<DateTime?>(yesterday, DateErrorCodes.Today, "O campo Value deve ser a data de hoje.", (b, m, c) => b.Today(Clock, m, c), (b, m, c) => b.Today(Clock, m, c));
            Check.Overloads(Noon.AddDays(1), DateErrorCodes.Today, "O campo Value deve ser a data de hoje.", (b, m, c) => b.Today(Clock, m, c), (b, m, c) => b.Today(Clock, m, c));
            Check.Overloads<DateTimeOffset?>(Noon.AddDays(-1), DateErrorCodes.Today, "O campo Value deve ser a data de hoje.", (b, m, c) => b.Today(Clock, m, c), (b, m, c) => b.Today(Clock, m, c));
            Check.Overloads(tomorrow, DateErrorCodes.NotInFuture, "O campo Value não pode estar no futuro.", (b, m, c) => b.NotInFuture(Clock, m, c), (b, m, c) => b.NotInFuture(Clock, m, c));
            Check.Overloads<DateTime?>(tomorrow, DateErrorCodes.NotInFuture, "O campo Value não pode estar no futuro.", (b, m, c) => b.NotInFuture(Clock, m, c), (b, m, c) => b.NotInFuture(Clock, m, c));
            Check.Overloads(Noon.AddTicks(1), DateErrorCodes.NotInFuture, "O campo Value não pode estar no futuro.", (b, m, c) => b.NotInFuture(Clock, m, c), (b, m, c) => b.NotInFuture(Clock, m, c));
            Check.Overloads<DateTimeOffset?>(Noon.AddTicks(1), DateErrorCodes.NotInFuture, "O campo Value não pode estar no futuro.", (b, m, c) => b.NotInFuture(Clock, m, c), (b, m, c) => b.NotInFuture(Clock, m, c));
            Check.ThrowsNull("clock", () => Check.Run(Today, b => b.InPast(null!)));
            Check.ThrowsNull("clock", () => Check.Run(Noon, b => b.InPast(null!)));
            Assert.Equal("15/06/2025", Check.Error(Today, b => b.InPast(Clock, "{value}")).Message);
            Assert.Equal("15/06/2025", Check.Error(Noon, b => b.InPast(Clock, "{value}")).Message);
        }

        [Fact]
        public void AfterBefore_ValorFixoEOutroCampo()
        {
            var start = new DateTime(2025, 1, 10);
            Check.Valid(start.AddDays(1), b => b.After(start));
            Check.Invalid(start, b => b.After(start), DateErrorCodes.After, "O campo Value deve ser posterior a 10/01/2025.");
            Check.Valid(start.AddDays(-1), b => b.Before(start));
            Check.Invalid(start, b => b.Before(start), DateErrorCodes.Before, "O campo Value deve ser anterior a 10/01/2025.");
            Check.Valid(start.AddTicks(1), b => b.After(x => x.Other), start);
            Check.InvalidWithOther(start.AddTicks(-1), b => b.After(x => x.Other), DateErrorCodes.After, start);
            Check.Valid(start.AddTicks(-1), b => b.Before(x => x.Other), start);
            Check.InvalidWithOther(start.AddTicks(1), b => b.Before(x => x.Other), DateErrorCodes.Before, start);
            Assert.Equal("09/01/2025 10/01/2025", Check.Error(start.AddDays(-1), b => b.After(start, "{value} {compare}")).Message);
        }

        [Fact]
        public void AfterBefore_Sobrecargas()
        {
            var d = new DateTime(2025, 1, 10);
            var o = new DateTimeOffset(d, TimeSpan.Zero);
            const string AfterMessage = "O campo Value deve ser posterior a 10/01/2025.";
            const string BeforeMessage = "O campo Value deve ser anterior a 10/01/2025.";
            Check.Overloads(d, DateErrorCodes.After, AfterMessage, (b, m, c) => b.After(d, m, c), (b, m, c) => b.After(d, m, c));
            Check.Overloads<DateTime?>(d, DateErrorCodes.After, AfterMessage, (b, m, c) => b.After(d, m, c), (b, m, c) => b.After(d, m, c));
            Check.Overloads(d, DateErrorCodes.After, AfterMessage, (b, m, c) => b.After(x => x.Other, m, c), (b, m, c) => b.After(x => x.Other, m, c), d);
            Check.Overloads<DateTime?>(d, DateErrorCodes.After, AfterMessage, (b, m, c) => b.After(_ => d, m, c), (b, m, c) => b.After(_ => d, m, c));
            Check.Overloads(o, DateErrorCodes.After, AfterMessage, (b, m, c) => b.After(o, m, c), (b, m, c) => b.After(o, m, c));
            Check.Overloads<DateTimeOffset?>(o, DateErrorCodes.After, AfterMessage, (b, m, c) => b.After(o, m, c), (b, m, c) => b.After(o, m, c));
            Check.Overloads(o, DateErrorCodes.After, AfterMessage, (b, m, c) => b.After(x => x.Other, m, c), (b, m, c) => b.After(x => x.Other, m, c), o);
            Check.Overloads<DateTimeOffset?>(o, DateErrorCodes.After, AfterMessage, (b, m, c) => b.After(_ => o, m, c), (b, m, c) => b.After(_ => o, m, c));
            Check.Overloads(d, DateErrorCodes.Before, BeforeMessage, (b, m, c) => b.Before(d, m, c), (b, m, c) => b.Before(d, m, c));
            Check.Overloads<DateTime?>(d, DateErrorCodes.Before, BeforeMessage, (b, m, c) => b.Before(d, m, c), (b, m, c) => b.Before(d, m, c));
            Check.Overloads(d, DateErrorCodes.Before, BeforeMessage, (b, m, c) => b.Before(x => x.Other, m, c), (b, m, c) => b.Before(x => x.Other, m, c), d);
            Check.Overloads<DateTime?>(d, DateErrorCodes.Before, BeforeMessage, (b, m, c) => b.Before(_ => d, m, c), (b, m, c) => b.Before(_ => d, m, c));
            Check.Overloads(o, DateErrorCodes.Before, BeforeMessage, (b, m, c) => b.Before(o, m, c), (b, m, c) => b.Before(o, m, c));
            Check.Overloads<DateTimeOffset?>(o, DateErrorCodes.Before, BeforeMessage, (b, m, c) => b.Before(o, m, c), (b, m, c) => b.Before(o, m, c));
            Check.Overloads(o, DateErrorCodes.Before, BeforeMessage, (b, m, c) => b.Before(x => x.Other, m, c), (b, m, c) => b.Before(x => x.Other, m, c), o);
            Check.Overloads<DateTimeOffset?>(o, DateErrorCodes.Before, BeforeMessage, (b, m, c) => b.Before(_ => o, m, c), (b, m, c) => b.Before(_ => o, m, c));
            Check.ThrowsNull("other", () => Check.Run(d, b => b.After((Func<Box<DateTime>, DateTime>)null!)));
        }

        [Theory]
        [InlineData(9, false)]
        [InlineData(10, true)]
        [InlineData(15, true)]
        [InlineData(20, true)]
        [InlineData(21, false)]
        public void Between_OutrosCampos_Inclusivo(int day, bool valid)
        {
            var value = new DateTime(2025, 1, day);
            Func<Box<DateTime>, DateTime> min = _ => new DateTime(2025, 1, 10);
            Func<Box<DateTime>, DateTime> max = _ => new DateTime(2025, 1, 20);
            Assert.Equal(valid, Check.Run(value, b => b.Between(min, max)).IsSuccess);
            Assert.Equal(valid, Check.Run<DateTime?>(value, b => b.Between(_ => new DateTime(2025, 1, 10), _ => new DateTime(2025, 1, 20))).IsSuccess);
            var offset = new DateTimeOffset(value, TimeSpan.Zero);
            Assert.Equal(valid, Check.Run(offset, b => b.Between(_ => new DateTimeOffset(2025, 1, 10, 0, 0, 0, TimeSpan.Zero), _ => new DateTimeOffset(2025, 1, 20, 0, 0, 0, TimeSpan.Zero))).IsSuccess);
            Assert.Equal(valid, Check.Run<DateTimeOffset?>(offset, b => b.Between(_ => new DateTimeOffset(2025, 1, 10, 0, 0, 0, TimeSpan.Zero), _ => new DateTimeOffset(2025, 1, 20, 0, 0, 0, TimeSpan.Zero))).IsSuccess);
        }

        [Fact]
        public void Between_Sobrecargas()
        {
            var a = new DateTime(2025, 1, 10);
            var z = new DateTime(2025, 1, 20);
            var oa = new DateTimeOffset(a, TimeSpan.Zero);
            var oz = new DateTimeOffset(z, TimeSpan.Zero);
            const string Message = "O campo Value deve estar entre 10/01/2025 e 20/01/2025.";
            Check.Overloads(z.AddDays(1), DateErrorCodes.Between, Message, (b, m, c) => b.Between(_ => a, _ => z, m, c), (b, m, c) => b.Between(_ => a, _ => z, m, c));
            Check.Overloads<DateTime?>(a.AddDays(-1), DateErrorCodes.Between, Message, (b, m, c) => b.Between(_ => a, _ => z, m, c), (b, m, c) => b.Between(_ => a, _ => z, m, c));
            Check.Overloads(oz.AddDays(1), DateErrorCodes.Between, Message, (b, m, c) => b.Between(_ => oa, _ => oz, m, c), (b, m, c) => b.Between(_ => oa, _ => oz, m, c));
            Check.Overloads<DateTimeOffset?>(oa.AddDays(-1), DateErrorCodes.Between, Message, (b, m, c) => b.Between(_ => oa, _ => oz, m, c), (b, m, c) => b.Between(_ => oa, _ => oz, m, c));
            Check.ThrowsNull("min", () => Check.Run(a, b => b.Between(null!, _ => z)));
            Check.ThrowsNull("max", () => Check.Run(a, b => b.Between(_ => a, null!)));
        }

        [Theory]
        [InlineData("2007-06-15", 18, true)]
        [InlineData("2007-06-16", 18, false)]
        [InlineData("2007-06-14", 18, true)]
        [InlineData("2025-06-15", 0, true)]
        public void MinAge_AniversarioNoDia(string birth, int years, bool valid)
        {
            var date = DateTime.Parse(birth, System.Globalization.CultureInfo.InvariantCulture);
            Assert.Equal(valid, Check.Run(date, b => b.MinAge(years, Clock)).IsSuccess);
            Assert.Equal(valid, Check.Run<DateTime?>(date, b => b.MinAge(years, Clock)).IsSuccess);
        }

        [Theory]
        [InlineData("2025-02-28", false)]
        [InlineData("2025-03-01", true)]
        [InlineData("2028-02-29", true)]
        [InlineData("2028-02-28", false)]
        public void MinAge_NascidoEm29DeFevereiro_CompletaEm1DeMarco(string today, bool adult)
        {
            var clock = new FixedClock(new DateTimeOffset(DateTime.Parse(today, System.Globalization.CultureInfo.InvariantCulture), TimeSpan.Zero));
            var leapBirth = new DateTime(2004, 2, 29);
            var years = clock.Today.Year == 2025 ? 21 : 24;
            Assert.Equal(adult, Check.Run(leapBirth, b => b.MinAge(years, clock)).IsSuccess);
        }

        [Theory]
        [InlineData("2024-02-27", false)]
        [InlineData("2024-02-28", true)]
        public void MinAge_NascidoEm28DeFevereiro_CompletaNoDia(string today, bool adult)
        {
            var clock = new FixedClock(new DateTimeOffset(DateTime.Parse(today, System.Globalization.CultureInfo.InvariantCulture), TimeSpan.Zero));
            Assert.Equal(adult, Check.Run(new DateTime(2006, 2, 28), b => b.MinAge(18, clock)).IsSuccess);
        }

        [Theory]
        [InlineData(2007, 2, 28, "2025-02-27", false)]
        [InlineData(2007, 2, 28, "2025-02-28", true)]
        [InlineData(2007, 1, 29, "2025-01-28", false)]
        [InlineData(2007, 1, 29, "2025-01-29", true)]
        public void MinAge_AnoNaoBissexto_CompletaNoProprioDia(int year, int month, int day, string today, bool adult)
        {
            var clock = new FixedClock(new DateTimeOffset(DateTime.Parse(today, System.Globalization.CultureInfo.InvariantCulture), TimeSpan.Zero));
            Assert.Equal(adult, Check.Run(new DateTime(year, month, day), b => b.MinAge(18, clock)).IsSuccess);
        }

        [Fact]
        public void DayOfWeekIn_NomesDeTodosOsDias()
        {
            var sunday = new DateTime(2025, 6, 15);
            Check.Invalid(sunday, b => b.DayOfWeekIn(new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday }), DateErrorCodes.DayOfWeek,
                "O campo Value deve cair em um destes dias: segunda-feira, terça-feira, quarta-feira, quinta-feira, sexta-feira, sábado.");
            Check.Invalid(sunday.AddDays(1), b => b.DayOfWeekIn(new[] { DayOfWeek.Sunday }), DateErrorCodes.DayOfWeek, "O campo Value deve cair em um destes dias: domingo.");
        }

        [Fact]
        public void Between_MensagemComValorELimites()
        {
            var value = new DateTime(2025, 1, 9);
            Check.Invalid(value, b => b.Between(_ => new DateTime(2025, 1, 10), _ => new DateTime(2025, 1, 20), "{value}|{min}|{max}"), DateErrorCodes.Between, "09/01/2025|10/01/2025|20/01/2025");
        }

        [Theory]
        [InlineData("1950-06-15", 75, true)]
        [InlineData("1950-06-14", 75, true)]
        [InlineData("1950-06-16", 74, true)]
        [InlineData("1950-06-15", 74, false)]
        public void MaxAge_Limites(string birth, int years, bool valid)
        {
            var date = DateTime.Parse(birth, System.Globalization.CultureInfo.InvariantCulture);
            Assert.Equal(valid, Check.Run(date, b => b.MaxAge(years, Clock)).IsSuccess);
            Assert.Equal(valid, Check.Run<DateTime?>(date, b => b.MaxAge(years, Clock)).IsSuccess);
        }

        [Fact]
        public void Idade_Sobrecargas()
        {
            var minor = new DateTime(2010, 1, 1);
            Check.Overloads(minor, DateErrorCodes.MinAge, "A idade em Value deve ser de pelo menos 18 anos.", (b, m, c) => b.MinAge(18, Clock, m, c), (b, m, c) => b.MinAge(18, Clock, m, c));
            Check.Overloads<DateTime?>(minor, DateErrorCodes.MinAge, "A idade em Value deve ser de pelo menos 18 anos.", (b, m, c) => b.MinAge(18, Clock, m, c), (b, m, c) => b.MinAge(18, Clock, m, c));
            Check.Overloads(minor, DateErrorCodes.MaxAge, "A idade em Value deve ser de no máximo 10 anos.", (b, m, c) => b.MaxAge(10, Clock, m, c), (b, m, c) => b.MaxAge(10, Clock, m, c));
            Check.Overloads<DateTime?>(minor, DateErrorCodes.MaxAge, "A idade em Value deve ser de no máximo 10 anos.", (b, m, c) => b.MaxAge(10, Clock, m, c), (b, m, c) => b.MaxAge(10, Clock, m, c));
            Assert.Equal("01/01/2010", Check.Error(minor, b => b.MinAge(18, Clock, "{value}")).Message);
            Check.ThrowsOutOfRange("years", () => Check.Run(minor, b => b.MinAge(-1, Clock)));
            Check.ThrowsNull("clock", () => Check.Run(minor, b => b.MaxAge(1, null!)));
        }

        [Theory]
        [InlineData("01/2025", true)]
        [InlineData("12/2025", true)]
        [InlineData("13/2025", false)]
        [InlineData("00/2025", false)]
        [InlineData("1/2025", false)]
        [InlineData("01-2025", false)]
        [InlineData("01/25", false)]
        public void YearMonth_Competencia(string value, bool valid) =>
            Cultures.Each(() => Assert.Equal(valid, Check.Run<string?>(value, b => b.YearMonth()).IsSuccess));

        [Theory]
        [InlineData("00:00", true)]
        [InlineData("23:59", true)]
        [InlineData("23:59:59", true)]
        [InlineData("24:00", false)]
        [InlineData("12:60", false)]
        [InlineData("8:30", false)]
        [InlineData("08:30:60", false)]
        public void Time_Horario(string value, bool valid) =>
            Cultures.Each(() => Assert.Equal(valid, Check.Run<string?>(value, b => b.Time()).IsSuccess));

        [Fact]
        public void YearMonthTime_Sobrecargas()
        {
            Check.Overloads<string?>("13/2025", DateErrorCodes.YearMonth, "O campo Value deve ser uma competência no formato MM/AAAA.", (b, m, c) => b.YearMonth(m, c), (b, m, c) => b.YearMonth(m, c));
            Check.Overloads<string?>("25:00", DateErrorCodes.Time, "O campo Value deve ser um horário no formato HH:mm ou HH:mm:ss.", (b, m, c) => b.Time(m, c), (b, m, c) => b.Time(m, c));
        }

        [Fact]
        public void DayOfWeekIn_DiasPermitidos()
        {
            var monday = new DateTime(2025, 6, 16);
            var days = new[] { DayOfWeek.Monday, DayOfWeek.Wednesday };
            Check.Valid(monday, b => b.DayOfWeekIn(days));
            Check.Valid<DateTime?>(monday.AddDays(2), b => b.DayOfWeekIn(days));
            Check.Overloads(monday.AddDays(1), DateErrorCodes.DayOfWeek, "O campo Value deve cair em um destes dias: segunda-feira, quarta-feira.", (b, m, c) => b.DayOfWeekIn(days, m, c), (b, m, c) => b.DayOfWeekIn(days, m, c));
            Check.Overloads<DateTime?>(monday.AddDays(1), DateErrorCodes.DayOfWeek, "O campo Value deve cair em um destes dias: domingo, sábado.", (b, m, c) => b.DayOfWeekIn(new[] { DayOfWeek.Sunday, DayOfWeek.Saturday }, m, c), (b, m, c) => b.DayOfWeekIn(new[] { DayOfWeek.Sunday, DayOfWeek.Saturday }, m, c));
            Assert.Equal("17/06/2025", Check.Error(monday.AddDays(1), b => b.DayOfWeekIn(days, "{value}")).Message);
            Check.ThrowsNull("days", () => Check.Run(monday, b => b.DayOfWeekIn(null!)));
            Check.ThrowsArgument("days", () => Check.Run(monday, b => b.DayOfWeekIn(new DayOfWeek[0])));
            Check.ThrowsOutOfRange("days", () => Check.Run(monday, b => b.DayOfWeekIn(new[] { (DayOfWeek)7 })));
            Check.ThrowsOutOfRange("days", () => Check.Run(monday, b => b.DayOfWeekIn(new[] { (DayOfWeek)(-1) })));
        }

        [Theory]
        [InlineData(14, false)]
        [InlineData(15, false)]
        [InlineData(16, true)]
        [InlineData(20, true)]
        [InlineData(21, false)]
        public void NotWeekend_SegundaASexta(int day, bool valid)
        {
            Assert.Equal(valid, Check.Run(new DateTime(2025, 6, day), b => b.NotWeekend()).IsSuccess);
            Assert.Equal(valid, Check.Run<DateTime?>(new DateTime(2025, 6, day), b => b.NotWeekend()).IsSuccess);
        }

        [Fact]
        public void NotWeekendESqlDateTimeRange_Sobrecargas()
        {
            var saturday = new DateTime(2025, 6, 14);
            Check.Overloads(saturday, DateErrorCodes.NotWeekend, "O campo Value não pode cair em sábado ou domingo.", (b, m, c) => b.NotWeekend(m, c), (b, m, c) => b.NotWeekend(m, c));
            Check.Overloads<DateTime?>(saturday, DateErrorCodes.NotWeekend, "O campo Value não pode cair em sábado ou domingo.", (b, m, c) => b.NotWeekend(m, c), (b, m, c) => b.NotWeekend(m, c));
            Assert.Equal("14/06/2025", Check.Error(saturday, b => b.NotWeekend("{value}")).Message);
            const string SqlMessage = "O campo Value deve estar entre 01/01/1753 e 31/12/9999.";
            Check.Overloads(DateTime.MinValue, DateErrorCodes.SqlDateTimeRange, SqlMessage, (b, m, c) => b.SqlDateTimeRange(m, c), (b, m, c) => b.SqlDateTimeRange(m, c));
            Check.Overloads<DateTime?>(new DateTime(1752, 12, 31), DateErrorCodes.SqlDateTimeRange, SqlMessage, (b, m, c) => b.SqlDateTimeRange(m, c), (b, m, c) => b.SqlDateTimeRange(m, c));
            Check.Valid(new DateTime(1753, 1, 1), b => b.SqlDateTimeRange());
            Check.Valid(DateTime.MaxValue, b => b.SqlDateTimeRange());
            Assert.Equal("01/01/0001", Check.Error(DateTime.MinValue, b => b.SqlDateTimeRange("{value}")).Message);
        }

        [Fact]
        public void Datas_ValorNulo_Validas() =>
            Check.Valid<DateTime?>(null, b => b.InPast(Clock).InFuture(Clock).Today(Clock).After(Today).Before(Today).Between(_ => Today, _ => Today)
                .MinAge(1, Clock).MaxAge(0, Clock).DayOfWeekIn(new[] { DayOfWeek.Monday }).NotWeekend().SqlDateTimeRange());
    }
}
