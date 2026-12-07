using MaatLib.Algorithms;
using MaatLib.Finance.Internal;

namespace MaatLib.Finance.Febraban
{
    /// <summary>Código de arrecadação (contas de consumo, tributos e convênios): código de barras de 44 dígitos começando por 8, ou a linha de 48.</summary>
    /// <remarks>
    /// FEBRABAN, Layout Padrão de Arrecadação/Recebimento com Utilização do Código de Barras: posição 1 = 8 (arrecadação), 2 = segmento, 3 =
    /// identificador de valor (6 ou 7: DV em módulo 10; 8 ou 9: DV em módulo 11), 4 = DV geral. A linha digitável tem 4 blocos de 11 dígitos,
    /// cada um com o próprio DV no mesmo módulo. No módulo 11 os pesos vão de 2 a 9 e os restos 0 e 1 dão DV 0.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;CollectionCode&gt; code = CollectionCode.Create(line48);
    /// string barcode = code.Value.Value; // 44 dígitos
    /// </code>
    /// </example>
    public sealed class CollectionCode : FinanceCode<CollectionCode>
    {
        /// <summary>Dígitos do código de barras.</summary>
        public const int BarcodeLength = 44;

        /// <summary>Dígitos da linha digitável.</summary>
        public const int LineLength = 48;

        private static readonly WeightSequence Weights = WeightSequence.Cyclic(2, 9);
        private static readonly Modulo11Policy Policy = Modulo11Policy.Complement('0', '0');

        private CollectionCode(string value)
            : base(value)
        {
        }

        /// <summary>Segmento (1 = prefeituras, 2 = saneamento, 3 = energia e gás, 4 = telecomunicações, 5 = órgãos governamentais, 6 = carnês, 7 = multas de trânsito, 9 = uso exclusivo do banco).</summary>
        public char Segment => Value[1];

        /// <summary>Indica se os DV usam módulo 10 (identificador de valor 6 ou 7).</summary>
        public bool UsesModulo10 => Value[2] <= '7';

        /// <summary>Cria o código a partir do código de barras (44 dígitos) ou da linha digitável (48 dígitos).</summary>
        /// <param name="text">Texto; pontos, hífens e espaços são ignorados.</param>
        /// <returns>
        /// Sucesso com o código (sempre guardado como código de barras); ou falha <see cref="BoletoErrorCodes.CollectionFormat"/>,
        /// <see cref="BoletoErrorCodes.FieldCheckDigit"/> (DV de bloco da linha) ou <see cref="BoletoErrorCodes.CollectionCheckDigit"/>.
        /// </returns>
        public static Result<CollectionCode> Create(string? text)
        {
            var value = Chars.Clean(text);
            var isLine = Chars.AreDigits(value, LineLength);
            if (!(isLine || Chars.AreDigits(value, BarcodeLength)) || value[0] != '8' || value[2] < '6')
            {
                return Fail.Format<CollectionCode>(BoletoErrorCodes.CollectionFormat, "código de arrecadação", text, "44 ou 48 dígitos começando por 8, com identificador de valor de 6 a 9");
            }

            if (isLine)
            {
                var barcode = string.Empty;
                for (var block = 0; block < 4; block++)
                {
                    var digits = value.Substring(block * 12, 11);
                    if (Digit(digits, value[2]) != value[(block * 12) + 11])
                    {
                        return Fail.CheckDigit<CollectionCode>(BoletoErrorCodes.FieldCheckDigit, "bloco da linha de arrecadação", text);
                    }

                    barcode += digits;
                }

                value = barcode;
            }

            return Digit(value.Remove(3, 1), value[2]) == value[3]
                ? Result.Success(new CollectionCode(value))
                : Fail.CheckDigit<CollectionCode>(BoletoErrorCodes.CollectionCheckDigit, "código de arrecadação", text);
        }

        /// <summary>Indica se o texto é um código de arrecadação válido.</summary>
        /// <param name="text">Texto.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Converte para a linha digitável de 48 dígitos.</summary>
        /// <returns>Os 4 blocos de 11 dígitos, cada um com o DV.</returns>
        public string ToLine()
        {
            var line = string.Empty;
            for (var block = 0; block < 4; block++)
            {
                var digits = Value.Substring(block * 11, 11);
                line += digits + Digit(digits, Value[2]);
            }

            return line;
        }

        private static char Digit(string digits, char valueId) =>
            valueId <= '7' ? Modulo10.ComputeDigit(digits).Value : Modulo11.ComputeDigit(digits, Weights, Policy).Value;
    }
}
