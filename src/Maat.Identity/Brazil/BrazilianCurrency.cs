using System;
using System.Globalization;
using MaatLib.Identity;
using MaatLib.Identity.Internal;

namespace MaatLib.Brazil
{
    /// <summary>Real brasileiro (BRL): formatação, leitura, arredondamento e valor por extenso.</summary>
    /// <remarks>
    /// Formato da ABNT e do Banco Central: símbolo <c>R$</c>, ponto como separador de milhar, vírgula decimal e duas casas.
    /// O arredondamento segue a ABNT NBR 5891 (metade para o par). Tudo com cultura invariante, sem depender da cultura da thread.
    /// </remarks>
    /// <example>
    /// <code>
    /// string text = BrazilianCurrency.Format(1234.5m);                 // "R$ 1.234,50"
    /// Result&lt;decimal&gt; value = BrazilianCurrency.Parse("R$ 1.234,56"); // 1234.56
    /// Result&lt;string&gt; words = BrazilianCurrency.ToWords(1001.01m);     // "mil e um reais e um centavo"
    /// </code>
    /// </example>
    public static class BrazilianCurrency
    {
        private const string Symbol = "R$";

        private static readonly NumberFormatInfo Brl = new NumberFormatInfo
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = ".",
            NumberGroupSizes = new[] { 3 },
        };

        /// <summary>Arredonda para duas casas decimais.</summary>
        /// <param name="value">Valor.</param>
        /// <returns>O valor com duas casas, metade para o par (2,345 → 2,34; 2,355 → 2,36).</returns>
        /// <remarks>ABNT NBR 5891:2014, regras de arredondamento na numeração decimal.</remarks>
        public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.ToEven);

        /// <summary>Formata o valor em reais.</summary>
        /// <param name="value">Valor; é arredondado com <see cref="Round"/>.</param>
        /// <returns>Texto como <c>R$ 1.234,56</c> ou <c>-R$ 10,00</c>.</returns>
        public static string Format(decimal value)
        {
            var rounded = Round(value);
            var text = Symbol + " " + Math.Abs(rounded).ToString("#,0.00", Brl);
            return rounded < 0 ? "-" + text : text;
        }

        /// <summary>Lê um valor em reais.</summary>
        /// <param name="text">Texto como <c>1.234,56</c>, <c>R$ 1.234,56</c>, <c>1234,5</c> ou <c>-10</c>.</param>
        /// <returns>O valor; ou a falha <see cref="BrazilErrorCodes.Currency"/> quando o texto não segue o formato (vírgula decimal, até duas casas e milhares agrupados de três em três).</returns>
        public static Result<decimal> Parse(string? text)
        {
            if (text is null)
            {
                return Fail.With<decimal>(BrazilErrorCodes.Currency, IdentityMessages.CurrencyCreate, text);
            }

            var value = text.Trim();
            var negative = value.Length > 0 && value[0] == '-';
            value = negative ? value.Substring(1).TrimStart() : value;
            if (value.StartsWith(Symbol, StringComparison.Ordinal))
            {
                value = value.Substring(Symbol.Length).TrimStart();
            }

            return IsWellFormed(value) && decimal.TryParse(value, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint, Brl, out var amount)
                ? Result.Success(negative ? -amount : amount)
                : Fail.With<decimal>(BrazilErrorCodes.Currency, IdentityMessages.CurrencyCreate, text);
        }

        /// <summary>Indica se o texto é um valor em reais bem formado.</summary>
        /// <param name="text">Texto.</param>
        /// <returns><see langword="true"/> quando <see cref="Parse"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Parse(text).IsSuccess;

        /// <summary>Escreve o valor por extenso, em reais e centavos.</summary>
        /// <param name="value">Valor com até duas casas decimais, em módulo menor que um quatrilhão.</param>
        /// <returns>
        /// O texto, como <c>mil duzentos e trinta e quatro reais e cinquenta e seis centavos</c>, <c>um milhão de reais</c> ou
        /// <c>menos dez reais</c>; ou a falha <see cref="BrazilErrorCodes.CurrencyRange"/> com mais de duas casas ou fora do intervalo.
        /// </returns>
        /// <remarks>Regras de escrita de numerais do Formulário Ortográfico (Acordo Ortográfico de 1990), usadas em cheques, recibos e boletos.</remarks>
        public static Result<string> ToWords(decimal value)
        {
            var absolute = Math.Abs(value);
            if (absolute != Math.Round(absolute, 2) || absolute >= NumberWords.Limit)
            {
                return Fail.With<string>(BrazilErrorCodes.CurrencyRange, IdentityMessages.CurrencyRangeCreate, value.ToString(CultureInfo.InvariantCulture));
            }

            var text = NumberWords.Currency(absolute);
            return Result.Success(value < 0 ? "menos " + text : text);
        }

        private static bool IsWellFormed(string value)
        {
            var parts = value.Split(',');
            var integer = parts[0];
            var fraction = parts.Length == 2 ? parts[1] : "00";
            return parts.Length <= 2 && integer.Length > 0
                && fraction.Length >= 1 && fraction.Length <= 2 && Chars.AreDigits(fraction, fraction.Length)
                && IsGrouped(integer);
        }

        private static bool IsGrouped(string integer)
        {
            var groups = integer.Split('.');
            if (groups.Length == 1)
            {
                return Chars.AreDigits(integer, integer.Length);
            }

            for (var index = 0; index < groups.Length; index++)
            {
                var size = groups[index].Length;
                if (!Chars.AreDigits(groups[index], size) || size > 3 || (index > 0 && size != 3) || size == 0)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
