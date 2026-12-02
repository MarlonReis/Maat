using System;
using System.Collections.Generic;

namespace MaatLib.Brazil
{
    /// <summary>Feriados nacionais fixos e móveis e pontos facultativos nacionais.</summary>
    /// <remarks>
    /// Fixos: Lei 662/1949 e Lei 10.607/2002 (1º/1, 21/4, 1º/5, 7/9, 2/11, 15/11 e 25/12), Lei 6.802/1980 (12/10) e Lei 14.759/2023
    /// (20/11, Dia Nacional de Zumbi e da Consciência Negra, a partir de 2024). Móveis: Sexta-feira Santa (Lei 9.093/1995, Páscoa − 2),
    /// e os pontos facultativos de Carnaval (segunda e terça, Páscoa − 48 e − 47) e Corpus Christi (Páscoa + 60), publicados anualmente
    /// em portaria do Ministério da Gestão e tratados como dias não úteis pelo calendário bancário.
    /// </remarks>
    /// <example>
    /// <code>
    /// IEnumerable&lt;Holiday&gt; holidays = NationalHolidayProvider.Instance.GetHolidays(2026);
    /// </code>
    /// </example>
    public sealed class NationalHolidayProvider : IHolidayProvider
    {
        private const int BlackConsciousnessFirstYear = 2024;

        private NationalHolidayProvider()
        {
        }

        /// <summary>Instância única, sem estado.</summary>
        public static NationalHolidayProvider Instance { get; } = new NationalHolidayProvider();

        /// <summary>Feriados nacionais e pontos facultativos do ano.</summary>
        /// <param name="year">Ano, de 1583 a 9999.</param>
        /// <returns>Os feriados do ano, em ordem de data.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="year"/> fora de 1583 a 9999.</exception>
        public IEnumerable<Holiday> GetHolidays(int year)
        {
            var easter = Easter.Sunday(year);
            var holidays = new List<Holiday>
            {
                National(year, 1, 1, "Confraternização Universal"),
                new Holiday(easter.AddDays(-48), "Carnaval", HolidayKind.Optional),
                new Holiday(easter.AddDays(-47), "Carnaval", HolidayKind.Optional),
                new Holiday(easter.AddDays(-2), "Sexta-feira Santa", HolidayKind.National),
                National(year, 4, 21, "Tiradentes"),
                National(year, 5, 1, "Dia do Trabalho"),
                new Holiday(easter.AddDays(60), "Corpus Christi", HolidayKind.Optional),
                National(year, 9, 7, "Independência do Brasil"),
                National(year, 10, 12, "Nossa Senhora Aparecida"),
                National(year, 11, 2, "Finados"),
                National(year, 11, 15, "Proclamação da República"),
            };

            if (year >= BlackConsciousnessFirstYear)
            {
                holidays.Add(National(year, 11, 20, "Dia Nacional de Zumbi e da Consciência Negra"));
            }

            holidays.Add(National(year, 12, 25, "Natal"));
            return holidays;
        }

        private static Holiday National(int year, int month, int day, string name) =>
            new Holiday(new DateTime(year, month, day), name, HolidayKind.National);
    }
}
