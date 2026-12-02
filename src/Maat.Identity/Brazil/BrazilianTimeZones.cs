using System;
using MaatLib.Identity;
using MaatLib.Identity.Internal;

namespace MaatLib.Brazil
{
    /// <summary>Deslocamentos, identificadores IANA e conversão para os fusos oficiais do Brasil.</summary>
    /// <remarks>Decreto 9.772/2019: sem horário de verão desde 2019, por isso o deslocamento de cada fuso é fixo e não depende do banco de fusos do sistema operacional.</remarks>
    /// <example>
    /// <code>
    /// DateTimeOffset local = BrazilianTimeZones.ToLocal(DateTimeOffset.UtcNow, BrazilianTimeZone.Manaus); // UTC-4
    /// </code>
    /// </example>
    public static class BrazilianTimeZones
    {
        /// <summary>Deslocamento em relação ao UTC.</summary>
        /// <param name="zone">Fuso oficial.</param>
        /// <returns>O deslocamento, de −2 h (Noronha) a −5 h (Rio Branco).</returns>
        public static TimeSpan OffsetOf(BrazilianTimeZone zone) => TimeSpan.FromHours(-(int)zone);

        /// <summary>Identificador IANA do fuso.</summary>
        /// <param name="zone">Fuso oficial.</param>
        /// <returns><c>America/Noronha</c>, <c>America/Sao_Paulo</c>, <c>America/Manaus</c> ou <c>America/Rio_Branco</c>.</returns>
        public static string IanaId(BrazilianTimeZone zone)
        {
            switch (zone)
            {
                case BrazilianTimeZone.Noronha:
                    return "America/Noronha";
                case BrazilianTimeZone.Manaus:
                    return "America/Manaus";
                case BrazilianTimeZone.RioBranco:
                    return "America/Rio_Branco";
                default:
                    return "America/Sao_Paulo";
            }
        }

        /// <summary>Converte um instante para a hora local do fuso.</summary>
        /// <param name="instant">Instante em qualquer deslocamento.</param>
        /// <param name="zone">Fuso de destino.</param>
        /// <returns>O mesmo instante, com o deslocamento do fuso.</returns>
        public static DateTimeOffset ToLocal(DateTimeOffset instant, BrazilianTimeZone zone) => instant.ToOffset(OffsetOf(zone));

        /// <summary>Encontra o fuso oficial que tem o deslocamento informado.</summary>
        /// <param name="offset">Deslocamento em relação ao UTC.</param>
        /// <returns>O fuso; ou a falha <see cref="BrazilErrorCodes.TimeZone"/> quando o deslocamento não é de −2 h, −3 h, −4 h ou −5 h exatas.</returns>
        public static Result<BrazilianTimeZone> FromOffset(TimeSpan offset)
        {
            foreach (BrazilianTimeZone zone in new[] { BrazilianTimeZone.Noronha, BrazilianTimeZone.Brasilia, BrazilianTimeZone.Manaus, BrazilianTimeZone.RioBranco })
            {
                if (OffsetOf(zone) == offset)
                {
                    return Result.Success(zone);
                }
            }

            return Fail.With<BrazilianTimeZone>(BrazilErrorCodes.TimeZone, IdentityMessages.TimeZoneCreate, offset);
        }
    }
}
