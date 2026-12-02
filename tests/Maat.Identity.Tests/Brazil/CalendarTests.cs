using System;
using System.Collections.Generic;
using System.Linq;
using MaatLib.Brazil;
using Xunit;

namespace MaatLib.Identity.Tests.Brazil
{
    public sealed class CalendarTests
    {
        [Theory]
        [InlineData(1583, 4, 10)]
        [InlineData(1596, 4, 14)]
        [InlineData(1600, 4, 2)]
        [InlineData(1615, 4, 19)]
        [InlineData(1700, 4, 11)]
        [InlineData(1713, 4, 16)]
        [InlineData(1761, 3, 22)]
        [InlineData(1800, 4, 13)]
        [InlineData(1818, 3, 22)]
        [InlineData(1876, 4, 16)]
        [InlineData(1900, 4, 15)]
        [InlineData(1943, 4, 25)]
        [InlineData(1954, 4, 18)]
        [InlineData(1961, 4, 2)]
        [InlineData(1974, 4, 14)]
        [InlineData(1981, 4, 19)]
        [InlineData(2000, 4, 23)]
        [InlineData(2008, 3, 23)]
        [InlineData(2011, 4, 24)]
        [InlineData(2014, 4, 20)]
        [InlineData(2019, 4, 21)]
        [InlineData(2024, 3, 31)]
        [InlineData(2025, 4, 20)]
        [InlineData(2026, 4, 5)]
        [InlineData(2033, 4, 17)]
        [InlineData(2038, 4, 25)]
        [InlineData(2049, 4, 18)]
        [InlineData(2076, 4, 19)]
        [InlineData(2099, 4, 12)]
        [InlineData(2100, 3, 28)]
        [InlineData(2160, 3, 23)]
        [InlineData(2200, 4, 6)]
        [InlineData(2285, 3, 22)]
        [InlineData(2300, 4, 8)]
        [InlineData(2400, 4, 16)]
        [InlineData(2500, 4, 18)]
        [InlineData(3000, 4, 13)]
        [InlineData(4000, 4, 9)]
        [InlineData(4200, 4, 20)]
        [InlineData(5000, 3, 30)]
        [InlineData(6000, 4, 23)]
        [InlineData(7000, 4, 13)]
        [InlineData(8000, 4, 2)]
        [InlineData(9000, 3, 23)]
        [InlineData(9999, 3, 28)]
        public void Sunday_AnosConhecidos(int year, int month, int day) => Assert.Equal(new DateTime(year, month, day), Easter.Sunday(year));

        [Theory]
        [InlineData(1582)]
        [InlineData(10000)]
        public void Sunday_ForaDoGregoriano_Lanca(int year) => Check.ThrowsOutOfRange("year", () => Easter.Sunday(year));

        [Fact]
        public void GetHolidays_2026_FeriadosEPontosFacultativos()
        {
            var expected = new[]
            {
                "2026-01-01 Confraternização Universal", "2026-02-16 Carnaval", "2026-02-17 Carnaval", "2026-04-03 Sexta-feira Santa",
                "2026-04-21 Tiradentes", "2026-05-01 Dia do Trabalho", "2026-06-04 Corpus Christi", "2026-09-07 Independência do Brasil",
                "2026-10-12 Nossa Senhora Aparecida", "2026-11-02 Finados", "2026-11-15 Proclamação da República",
                "2026-11-20 Dia Nacional de Zumbi e da Consciência Negra", "2026-12-25 Natal",
            };
            var holidays = NationalHolidayProvider.Instance.GetHolidays(2026).ToArray();
            Assert.Equal(expected, holidays.Select(h => h.ToString()));
            Assert.Equal(new[] { "Carnaval", "Carnaval", "Corpus Christi" }, holidays.Where(h => h.Kind == HolidayKind.Optional).Select(h => h.Name));
            Assert.All(holidays.Where(h => h.Name != "Carnaval" && h.Name != "Corpus Christi"), h => Assert.Equal(HolidayKind.National, h.Kind));
        }

        [Theory]
        [InlineData(2023, false)]
        [InlineData(2024, true)]
        public void GetHolidays_ConscienciaNegraSoAPartirDe2024(int year, bool expected) =>
            Assert.Equal(expected, NationalHolidayProvider.Instance.GetHolidays(year).Any(h => h.Date == new DateTime(year, 11, 20)));

        [Fact]
        public void Holiday_IgualdadeTextoEArgumentos()
        {
            var holiday = new Holiday(new DateTime(2026, 1, 25, 15, 30, 0), "Aniversário", HolidayKind.Municipal);
            Assert.Equal(new DateTime(2026, 1, 25), holiday.Date);
            Assert.Equal("Aniversário", holiday.Name);
            Assert.Equal(HolidayKind.Municipal, holiday.Kind);
            Assert.True(holiday.Equals(new Holiday(new DateTime(2026, 1, 25), "Aniversário", HolidayKind.Municipal)));
            Assert.False(holiday.Equals(new Holiday(new DateTime(2026, 1, 26), "Aniversário", HolidayKind.Municipal)));
            Assert.False(holiday.Equals(new Holiday(new DateTime(2026, 1, 25), "Outro", HolidayKind.Municipal)));
            Assert.False(holiday.Equals(new Holiday(new DateTime(2026, 1, 25), "Aniversário", HolidayKind.State)));
            Assert.False(holiday.Equals((Holiday?)null));
            Assert.True(holiday.Equals((object)new Holiday(new DateTime(2026, 1, 25), "Aniversário", HolidayKind.Municipal)));
            Assert.False(holiday.Equals((object)"x"));
            Assert.Equal(new DateTime(2026, 1, 25).GetHashCode(), holiday.GetHashCode());
            Check.ThrowsNull("name", () => new Holiday(DateTime.Today, null!, HolidayKind.State));
        }

        [Theory]
        [InlineData("2026-04-03", false)]
        [InlineData("2026-04-02", true)]
        [InlineData("2026-04-04", false)]
        [InlineData("2026-04-05", false)]
        [InlineData("2026-04-06", true)]
        [InlineData("2026-02-16", false)]
        [InlineData("2026-06-04", false)]
        [InlineData("2026-11-20", false)]
        [InlineData("2026-12-24", true)]
        public void IsBusinessDay_CalendarioNacional(string date, bool expected) =>
            Assert.Equal(expected, BusinessCalendar.National.IsBusinessDay(DateTime.Parse(date, System.Globalization.CultureInfo.InvariantCulture).AddHours(10)));

        [Fact]
        public void BusinessCalendar_PontosFacultativosComoUteis()
        {
            var calendar = new BusinessCalendar(new[] { NationalHolidayProvider.Instance }, optionalDaysOff: false);
            Assert.True(calendar.IsBusinessDay(new DateTime(2026, 2, 16)));
            Assert.True(calendar.IsBusinessDay(new DateTime(2026, 6, 4)));
            Assert.False(calendar.IsBusinessDay(new DateTime(2026, 4, 3)));
            Assert.DoesNotContain(calendar.HolidaysOf(2026), h => h.Kind == HolidayKind.Optional);
            Assert.Equal(10, calendar.HolidaysOf(2026).Count);
            Assert.Equal(13, BusinessCalendar.National.HolidaysOf(2026).Count);
        }

        [Fact]
        public void BusinessCalendar_ProvedorDoErp_EntraNoCalendarioEmOrdem()
        {
            var calendar = new BusinessCalendar(new CityHolidays(), NationalHolidayProvider.Instance);
            Assert.False(calendar.IsBusinessDay(new DateTime(2026, 1, 26)));
            Assert.True(calendar.IsHoliday(new DateTime(2026, 1, 26)));
            Assert.False(calendar.IsHoliday(new DateTime(2026, 1, 27)));
            var holidays = calendar.HolidaysOf(2026);
            Assert.Equal(holidays.OrderBy(h => h.Date).Select(h => h.Date), holidays.Select(h => h.Date));
            Assert.Equal("2026-01-26 Aniversário da cidade", holidays[1].ToString());
        }

        [Theory]
        [InlineData("2026-04-02", 1, "2026-04-06")]
        [InlineData("2026-04-02", 2, "2026-04-07")]
        [InlineData("2026-04-06", -1, "2026-04-02")]
        [InlineData("2026-04-06", -2, "2026-04-01")]
        [InlineData("2026-04-04", 0, "2026-04-04")]
        [InlineData("2026-12-31", 1, "2027-01-04")]
        public void AddBusinessDays_PulaFimDeSemanaEFeriado(string start, int days, string expected) =>
            Assert.Equal(Date(expected), BusinessCalendar.National.AddBusinessDays(Date(start).AddHours(9), days));

        [Theory]
        [InlineData("2026-04-03", "2026-04-06")]
        [InlineData("2026-04-06", "2026-04-06")]
        [InlineData("2026-02-14", "2026-02-18")]
        public void AdjustToBusinessDay_VencimentoNoProximoDiaUtil(string date, string expected) =>
            Assert.Equal(Date(expected), BusinessCalendar.National.AdjustToBusinessDay(Date(date).AddHours(23)));

        [Fact]
        public void BusinessCalendar_ArgumentosNulos_Lanca()
        {
            Check.ThrowsNull("providers", () => new BusinessCalendar((IEnumerable<IHolidayProvider>)null!));
            Check.ThrowsNull("providers", () => new BusinessCalendar((IHolidayProvider[])null!));
            Check.ThrowsNull("providers", () => new BusinessCalendar(NationalHolidayProvider.Instance, null!));
        }

        private static DateTime Date(string text) => DateTime.Parse(text, System.Globalization.CultureInfo.InvariantCulture);

        private sealed class CityHolidays : IHolidayProvider
        {
            public IEnumerable<Holiday> GetHolidays(int year) => new[] { new Holiday(new DateTime(year, 1, 26), "Aniversário da cidade", HolidayKind.Municipal) };
        }
    }
}
