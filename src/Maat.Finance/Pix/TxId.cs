using MaatLib.Finance.Internal;

namespace MaatLib.Finance.Pix
{
    /// <summary>Identificador da transação (txid) de uma cobrança Pix: só letras e dígitos, de 1 a 35 caracteres.</summary>
    /// <remarks>
    /// Manual de Padrões para Iniciação do Pix e API Pix do Banco Central: no QR Code estático o txid tem até 25 caracteres (ou <c>***</c> quando
    /// não há identificador); na cobrança dinâmica (<c>cob</c> e <c>cobv</c>) tem de 26 a 35 caracteres, no padrão <c>[a-zA-Z0-9]{26,35}</c>.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;TxId&gt; txid = TxId.Create("PEDIDO123");
    /// bool dynamic = txid.Value.IsDynamic; // false
    /// </code>
    /// </example>
    public sealed class TxId : FinanceCode<TxId>
    {
        /// <summary>Tamanho máximo do txid no QR Code estático.</summary>
        public const int MaxStaticLength = 25;

        /// <summary>Tamanho mínimo do txid na cobrança dinâmica.</summary>
        public const int MinDynamicLength = 26;

        /// <summary>Tamanho máximo do txid na cobrança dinâmica.</summary>
        public const int MaxDynamicLength = 35;

        private TxId(string value)
            : base(value)
        {
        }

        /// <summary>Indica se o tamanho é o da cobrança dinâmica (26 a 35 caracteres).</summary>
        public bool IsDynamic => Value.Length >= MinDynamicLength;

        /// <summary>Cria o txid a partir do texto.</summary>
        /// <param name="text">Texto com 1 a 35 letras ou dígitos.</param>
        /// <returns>Sucesso com o txid; ou falha <see cref="PixErrorCodes.TxId"/>.</returns>
        public static Result<TxId> Create(string? text)
        {
            var value = string.Concat(text, null);
            return value.Length > 0 && value.Length <= MaxDynamicLength && IsAlphanumeric(value)
                ? Result.Success(new TxId(value))
                : Fail.Format<TxId>(PixErrorCodes.TxId, "txid", text, "1 a 35 letras ou dígitos");
        }

        /// <summary>Indica se o texto é um txid válido para QR Code estático (até 25 caracteres).</summary>
        /// <param name="text">Texto.</param>
        /// <returns><see langword="true"/> quando o txid é válido e tem até 25 caracteres.</returns>
        public static bool IsValidStatic(string? text) => Create(text).Match(found => !found.IsDynamic, _ => false);

        /// <summary>Indica se o texto é um txid válido para cobrança dinâmica (26 a 35 caracteres).</summary>
        /// <param name="text">Texto.</param>
        /// <returns><see langword="true"/> quando o txid é válido e tem de 26 a 35 caracteres.</returns>
        public static bool IsValidDynamic(string? text) => Create(text).Match(found => found.IsDynamic, _ => false);

        private static bool IsAlphanumeric(string value)
        {
            foreach (var character in value)
            {
                if (!Chars.IsDigit(character) && !Chars.IsUpperLetter(char.ToUpperInvariant(character)))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
