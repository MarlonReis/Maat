using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using MaatLib.Algorithms;
using MaatLib.Finance.Internal;

namespace MaatLib.Finance.Pix
{
    /// <summary>BR Code do Pix (QR Code estático ou dinâmico): leitor e gerador do payload EMV em TLV, com CRC16-CCITT.</summary>
    /// <remarks>
    /// Manual de Padrões para Iniciação do Pix (Banco Central), baseado no EMV QRCPS-MPM: campos <c>ID</c> (2 dígitos), tamanho (2 dígitos) e valor;
    /// <c>00</c> = <c>01</c>; conta do recebedor em um dos IDs 26 a 51 com o GUI <c>br.gov.bcb.pix</c> e a chave (<c>01</c>) ou a URL do payload
    /// dinâmico (<c>25</c>); <c>52</c> categoria; <c>53</c> = <c>986</c> (real); <c>54</c> valor opcional; <c>58</c> = <c>BR</c>; <c>59</c> nome
    /// (até 25); <c>60</c> cidade (até 15); <c>62</c> com o txid em <c>05</c>; e <c>63</c> com o CRC16-CCITT (polinômio 0x1021, início 0xFFFF)
    /// de todo o payload até <c>6304</c>, inclusive.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;BrCode&gt; code = BrCode.Parse(qrCodeText);
    /// Result&lt;BrCode&gt; created = BrCode.CreateStatic("+5511912345678", "Loja Exemplo", "SAO PAULO", 10.50m, "PEDIDO123");
    /// string payload = created.Value.Payload;
    /// </code>
    /// </example>
    public sealed class BrCode
    {
        /// <summary>Identificador do arranjo Pix no campo da conta do recebedor.</summary>
        public const string Gui = "br.gov.bcb.pix";

        /// <summary>Txid usado quando o QR Code não tem identificador.</summary>
        public const string NoTxId = "***";

        private BrCode(string payload, string? key, string? url, string? description, decimal? amount, string merchantName, string merchantCity, string txId)
        {
            Payload = payload;
            Key = key;
            Location = url;
            Description = description;
            Amount = amount;
            MerchantName = merchantName;
            MerchantCity = merchantCity;
            TxId = txId;
        }

        /// <summary>O payload completo, com o CRC.</summary>
        public string Payload { get; }

        /// <summary>Chave Pix do recebedor (QR Code estático).</summary>
        public string? Key { get; }

        /// <summary>URL do payload da cobrança (QR Code dinâmico).</summary>
        public string? Location { get; }

        /// <summary>Indica se é QR Code dinâmico (tem URL).</summary>
        public bool IsDynamic => Location is object;

        /// <summary>Informação adicional do QR Code estático (subcampo 02).</summary>
        public string? Description { get; }

        /// <summary>Valor, quando informado.</summary>
        public decimal? Amount { get; }

        /// <summary>Nome do recebedor.</summary>
        public string MerchantName { get; }

        /// <summary>Cidade do recebedor.</summary>
        public string MerchantCity { get; }

        /// <summary>Txid do campo 62, ou <c>***</c>.</summary>
        public string TxId { get; }

        /// <summary>Lê e valida o payload de um BR Code.</summary>
        /// <param name="payload">Texto do QR Code.</param>
        /// <returns>
        /// Sucesso com os campos; ou falha <see cref="PixErrorCodes.BrCodeCrc"/> (CRC ausente ou diferente), <see cref="PixErrorCodes.BrCodeFormat"/>
        /// (TLV malformado ou sem <c>000201</c>), <see cref="PixErrorCodes.BrCodeGui"/> (sem conta Pix), <see cref="PixErrorCodes.BrCodeKey"/>
        /// (sem chave e sem URL, ou chave inválida) ou <see cref="PixErrorCodes.BrCodeField"/> (campo obrigatório ausente ou inválido, com o ID na mensagem).
        /// </returns>
        /// <remarks>Manual de Padrões para Iniciação do Pix, seções do QR Code estático e dinâmico.</remarks>
        public static Result<BrCode> Parse(string? payload)
        {
            var text = string.Concat(payload, null);
            if (!HasValidCrc(text))
            {
                return Fail.With<BrCode>(PixErrorCodes.BrCodeCrc, FinanceMessages.BrCodeCrcCreate);
            }

            var fields = Tlv.Read(text);
            if (fields is null || fields[0].Key != "00" || fields[0].Value != "01")
            {
                return Fail.With<BrCode>(PixErrorCodes.BrCodeFormat, FinanceMessages.BrCodeFormatCreate);
            }

            var account = FindAccount(fields);
            if (account is null)
            {
                return Fail.With<BrCode>(PixErrorCodes.BrCodeGui, FinanceMessages.BrCodeGuiCreate);
            }

            var key = Tlv.Find(account, "01");
            var url = Tlv.Find(account, "25");
            if (key is null ? url is null : !PixKey.IsValid(key))
            {
                return Fail.With<BrCode>(PixErrorCodes.BrCodeKey, FinanceMessages.BrCodeKeyCreate);
            }

            return Build(text, fields, key, url, Tlv.Find(account, "02"));
        }

        /// <summary>Indica se o texto é um BR Code válido.</summary>
        /// <param name="payload">Texto do QR Code.</param>
        /// <returns><see langword="true"/> quando <see cref="Parse"/> teria sucesso.</returns>
        public static bool IsValid(string? payload) => Parse(payload).IsSuccess;

        /// <summary>Gera o BR Code de um QR Code estático.</summary>
        /// <param name="key">Chave Pix do recebedor.</param>
        /// <param name="merchantName">Nome do recebedor, até 25 caracteres.</param>
        /// <param name="merchantCity">Cidade do recebedor, até 15 caracteres.</param>
        /// <param name="amount">Valor, ou <see langword="null"/> para o pagador informar.</param>
        /// <param name="txId">Txid de até 25 caracteres, ou <see langword="null"/> para <c>***</c>.</param>
        /// <param name="description">Informação adicional, opcional.</param>
        /// <returns>Sucesso com o BR Code gerado; ou as falhas de <see cref="Parse"/> sobre o payload gerado.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="key"/>, <paramref name="merchantName"/> ou <paramref name="merchantCity"/> é nulo.</exception>
        public static Result<BrCode> CreateStatic(string key, string merchantName, string merchantCity, decimal? amount = null, string? txId = null, string? description = null)
        {
            Guard.NotNull(key, nameof(key));
            Guard.NotNull(merchantName, nameof(merchantName));
            Guard.NotNull(merchantCity, nameof(merchantCity));
            var account = Tlv.Field("00", Gui) + Tlv.Field("01", key) + (description is null ? string.Empty : Tlv.Field("02", description));
            var builder = new StringBuilder()
                .Append(Tlv.Field("00", "01"))
                .Append(Tlv.Field("26", account))
                .Append(Tlv.Field("52", "0000"))
                .Append(Tlv.Field("53", "986"))
                .Append(amount is decimal value ? Tlv.Field("54", value.ToString("0.00", CultureInfo.InvariantCulture)) : string.Empty)
                .Append(Tlv.Field("58", "BR"))
                .Append(Tlv.Field("59", merchantName))
                .Append(Tlv.Field("60", merchantCity))
                .Append(Tlv.Field("62", Tlv.Field("05", txId ?? NoTxId)))
                .Append("6304");
            var body = builder.ToString();
            return Parse(body + Crc16Ccitt.ComputeHex(body));
        }

        private static bool HasValidCrc(string text)
        {
            var start = text.Length - 8;
            return start >= 0 && string.Equals(text.Substring(start, 4), "6304", StringComparison.Ordinal)
                && string.Equals(Crc16Ccitt.ComputeHex(text.Substring(0, start + 4)), text.Substring(start + 4), StringComparison.OrdinalIgnoreCase);
        }

        private static IReadOnlyList<KeyValuePair<string, string>>? FindAccount(IReadOnlyList<KeyValuePair<string, string>> fields)
        {
            foreach (var field in fields)
            {
                var id = int.Parse(field.Key, NumberStyles.None, CultureInfo.InvariantCulture);
                if (id >= 26 && id <= 51 && Tlv.Read(field.Value) is IReadOnlyList<KeyValuePair<string, string>> account
                    && string.Equals(Tlv.Find(account, "00"), Gui, StringComparison.OrdinalIgnoreCase))
                {
                    return account;
                }
            }

            return null;
        }

        private static Result<BrCode> Build(string text, IReadOnlyList<KeyValuePair<string, string>> fields, string? key, string? url, string? description)
        {
            var name = Tlv.Find(fields, "59");
            var city = Tlv.Find(fields, "60");
            var additional = Tlv.Read(string.Concat(Tlv.Find(fields, "62"), null));
            var txId = additional is null ? null : Tlv.Find(additional, "05");
            var amountText = Tlv.Find(fields, "54");
            var amount = ParseAmount(amountText);
            var invalid =
                Tlv.Find(fields, "52") is null ? "52"
                : Tlv.Find(fields, "53") != "986" ? "53"
                : amountText is object && amount is null ? "54"
                : Tlv.Find(fields, "58") != "BR" ? "58"
                : name is null || name.Length > 25 ? "59"
                : city is null || city.Length > 15 ? "60"
                : txId is null || !(txId == NoTxId || Pix.TxId.IsValidStatic(txId)) ? "62"
                : null;
            return invalid is null
                ? Result.Success(new BrCode(text, key, url, description, amount, name!, city!, txId!))
                : Fail.With<BrCode>(PixErrorCodes.BrCodeField, FinanceMessages.BrCodeFieldCreate, invalid);
        }

        private static decimal? ParseAmount(string? text) =>
            text is object && decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value) && value > 0m ? value : (decimal?)null;
    }
}
