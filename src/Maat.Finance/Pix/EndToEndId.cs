using System;
using System.Globalization;
using MaatLib.Finance.Internal;

namespace MaatLib.Finance.Pix
{
    /// <summary>EndToEndId de um Pix: 32 caracteres com o prefixo, o ISPB do pagador, a data e hora UTC e 11 caracteres sequenciais.</summary>
    /// <remarks>
    /// Manual de Padrões para Iniciação do Pix e catálogo de mensagens do SPI: <c>E</c> (pagamento) ou <c>D</c> (devolução, o <c>rtrId</c>),
    /// seguido do ISPB (8 dígitos), de <c>yyyyMMddHHmm</c> em UTC e de 11 letras ou dígitos.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;EndToEndId&gt; id = EndToEndId.Create("E9040088820260115143012345abcdeF");
    /// DateTime at = id.Value.Timestamp; // 15/01/2026 14:30 UTC
    /// </code>
    /// </example>
    public sealed class EndToEndId : FinanceCode<EndToEndId>
    {
        /// <summary>Tamanho do identificador.</summary>
        public const int Length = 32;

        private EndToEndId(string value, DateTime timestamp)
            : base(value) => Timestamp = timestamp;

        /// <summary>Indica se é o identificador de uma devolução (prefixo <c>D</c>).</summary>
        public bool IsReturn => Value[0] == 'D';

        /// <summary>ISPB da instituição que gerou o identificador.</summary>
        public string Ispb => Value.Substring(1, 8);

        /// <summary>Data e hora UTC, com minutos.</summary>
        public DateTime Timestamp { get; }

        /// <summary>Cria o identificador a partir do texto.</summary>
        /// <param name="text">Texto com 32 caracteres.</param>
        /// <returns>Sucesso com o identificador; ou falha <see cref="PixErrorCodes.EndToEndId"/>.</returns>
        public static Result<EndToEndId> Create(string? text)
        {
            var value = string.Concat(text, null);
            if (value.Length == Length && (value[0] == 'E' || value[0] == 'D') && Bacen.Ispb.IsValid(value.Substring(1, 8))
                && DateTime.TryParseExact(value.Substring(9, 12), "yyyyMMddHHmm", CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var timestamp)
                && Chars.AreAlphanumeric(value.Substring(21).ToUpperInvariant()))
            {
                return Result.Success(new EndToEndId(value, timestamp));
            }

            return Fail.Format<EndToEndId>(PixErrorCodes.EndToEndId, "EndToEndId", text, "E ou D, ISPB, yyyyMMddHHmm e 11 caracteres");
        }

        /// <summary>Indica se o texto é um EndToEndId válido.</summary>
        /// <param name="text">Texto.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;
    }
}
