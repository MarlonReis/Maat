using System;

namespace MaatLib.Brazil
{
    /// <summary>Data da Páscoa no calendário gregoriano, base dos feriados móveis.</summary>
    /// <remarks>Algoritmo de Meeus/Jones/Butcher, válido para os anos 1583 a 9999 do calendário gregoriano.</remarks>
    /// <example>
    /// <code>
    /// DateTime easter = Easter.Sunday(2026); // 2026-04-05
    /// </code>
    /// </example>
    public static class Easter
    {
        /// <summary>Domingo de Páscoa do ano.</summary>
        /// <param name="year">Ano, de 1583 a 9999.</param>
        /// <returns>A data do domingo de Páscoa.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="year"/> fora de 1583 a 9999.</exception>
        public static DateTime Sunday(int year)
        {
            if (year < 1583 || year > 9999)
            {
                throw new ArgumentOutOfRangeException(nameof(year), year, null);
            }

            var a = year % 19;
            var b = year / 100;
            var c = year % 100;
            var d = b / 4;
            var e = b % 4;
            var f = (b + 8) / 25;
            var g = (b - f + 1) / 3;
            var h = ((19 * a) + b - d - g + 15) % 30;
            var i = c / 4;
            var k = c % 4;
            var l = (32 + (2 * e) + (2 * i) - h - k) % 7;
            var m = (a + (11 * h) + (22 * l)) / 451;
            var month = (h + l - (7 * m) + 114) / 31;
            var day = ((h + l - (7 * m) + 114) % 31) + 1;
            return new DateTime(year, month, day);
        }
    }
}
