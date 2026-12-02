using System;
using System.Collections.Generic;
using System.Linq;

namespace MaatLib.Brazil
{
    /// <summary>Calendário de dias úteis: sábados, domingos e os feriados dos provedores informados não são úteis.</summary>
    /// <remarks>
    /// Recebe os feriados por <see cref="IHolidayProvider"/> (inversão de dependência): a biblioteca traz os nacionais e o ERP acrescenta
    /// estaduais e municipais. Os pontos facultativos (Carnaval e Corpus Christi) contam como dias não úteis por padrão, como no
    /// calendário bancário (FEBRABAN); passe <c>optionalDaysOff: false</c> para tratá-los como úteis.
    /// Imutável e thread-safe.
    /// </remarks>
    /// <example>
    /// <code>
    /// DateTime due = BusinessCalendar.National.AdjustToBusinessDay(new DateTime(2026, 4, 3)); // Sexta-feira Santa → 2026-04-06
    /// Maat.For(invoice).Field(x =&gt; x.DueDate).BusinessDay().Validate();
    /// </code>
    /// </example>
    public sealed class BusinessCalendar
    {
        private readonly IHolidayProvider[] providers;
        private readonly bool optionalDaysOff;

        /// <summary>Cria um calendário com os provedores informados.</summary>
        /// <param name="providers">Provedores de feriados, como <see cref="NationalHolidayProvider.Instance"/> e os do ERP.</param>
        /// <param name="optionalDaysOff">Indica se os pontos facultativos (<see cref="HolidayKind.Optional"/>) são dias não úteis.</param>
        /// <exception cref="ArgumentNullException"><paramref name="providers"/> é nulo ou contém nulo.</exception>
        public BusinessCalendar(IEnumerable<IHolidayProvider> providers, bool optionalDaysOff = true)
        {
            if (providers is null)
            {
                throw new ArgumentNullException(nameof(providers));
            }

            this.providers = providers.ToArray();
            if (this.providers.Contains(null!))
            {
                throw new ArgumentNullException(nameof(providers));
            }

            this.optionalDaysOff = optionalDaysOff;
        }

        /// <summary>Cria um calendário com os provedores informados, com os pontos facultativos como dias não úteis.</summary>
        /// <param name="providers">Provedores de feriados.</param>
        /// <exception cref="ArgumentNullException"><paramref name="providers"/> é nulo ou contém nulo.</exception>
        public BusinessCalendar(params IHolidayProvider[] providers)
            : this((IEnumerable<IHolidayProvider>)providers)
        {
        }

        /// <summary>Calendário só com os feriados e pontos facultativos nacionais.</summary>
        public static BusinessCalendar National { get; } = new BusinessCalendar(NationalHolidayProvider.Instance);

        /// <summary>Feriados do ano considerados por este calendário, em ordem de data.</summary>
        /// <param name="year">Ano.</param>
        /// <returns>Os feriados de todos os provedores; sem os pontos facultativos quando eles contam como dias úteis.</returns>
        public IReadOnlyList<Holiday> HolidaysOf(int year) =>
            providers
                .SelectMany(provider => provider.GetHolidays(year))
                .Where(holiday => optionalDaysOff || holiday.Kind != HolidayKind.Optional)
                .OrderBy(holiday => holiday.Date)
                .ToArray();

        /// <summary>Indica se a data é feriado neste calendário.</summary>
        /// <param name="date">Data (a hora é ignorada).</param>
        /// <returns><see langword="true"/> quando algum provedor informa feriado na data.</returns>
        public bool IsHoliday(DateTime date) => HolidaysOf(date.Year).Any(holiday => holiday.Date == date.Date);

        /// <summary>Indica se a data é dia útil: de segunda a sexta e sem feriado.</summary>
        /// <param name="date">Data (a hora é ignorada).</param>
        /// <returns><see langword="true"/> para dia útil.</returns>
        public bool IsBusinessDay(DateTime date) =>
            date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday && !IsHoliday(date);

        /// <summary>Devolve a própria data, se for útil, ou o próximo dia útil (regra usual de vencimento).</summary>
        /// <param name="date">Data.</param>
        /// <returns>A data, sem hora, ajustada para o dia útil seguinte quando necessário.</returns>
        public DateTime AdjustToBusinessDay(DateTime date)
        {
            var day = date.Date;
            while (!IsBusinessDay(day))
            {
                day = day.AddDays(1);
            }

            return day;
        }

        /// <summary>Soma (ou subtrai, se negativo) dias úteis à data.</summary>
        /// <param name="date">Data de partida.</param>
        /// <param name="days">Quantidade de dias úteis; negativa para voltar no tempo.</param>
        /// <returns>A data, sem hora, depois de andar <paramref name="days"/> dias úteis. Com zero, devolve a própria data.</returns>
        public DateTime AddBusinessDays(DateTime date, int days)
        {
            var step = Math.Sign(days);
            var day = date.Date;
            for (var remaining = Math.Abs(days); remaining > 0;)
            {
                day = day.AddDays(step);
                if (IsBusinessDay(day))
                {
                    remaining--;
                }
            }

            return day;
        }
    }
}
