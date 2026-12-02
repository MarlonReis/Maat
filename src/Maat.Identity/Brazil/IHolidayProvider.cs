using System.Collections.Generic;

namespace MaatLib.Brazil
{
    /// <summary>Porta que fornece os feriados de um ano. O ERP implementa provedores estaduais e municipais (OCP).</summary>
    /// <remarks>A biblioteca traz só os feriados nacionais (<see cref="NationalHolidayProvider"/>). Feriados estaduais e municipais variam por lei local e são responsabilidade do ERP.</remarks>
    /// <example>
    /// <code>
    /// public sealed class SaoPauloCityHolidays : IHolidayProvider
    /// {
    ///     public IEnumerable&lt;Holiday&gt; GetHolidays(int year) =&gt;
    ///         new[] { new Holiday(new DateTime(year, 1, 25), "Aniversário de São Paulo", HolidayKind.Municipal) };
    /// }
    ///
    /// var calendar = new BusinessCalendar(NationalHolidayProvider.Instance, new SaoPauloCityHolidays());
    /// </code>
    /// </example>
    public interface IHolidayProvider
    {
        /// <summary>Feriados do ano.</summary>
        /// <param name="year">Ano.</param>
        /// <returns>Os feriados do ano, em qualquer ordem.</returns>
        IEnumerable<Holiday> GetHolidays(int year);
    }
}
