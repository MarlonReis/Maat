using System;
using System.Globalization;
using MaatLib.Algorithms;
using MaatLib.Finance.Internal;

namespace MaatLib.Finance.Febraban
{
    /// <summary>Código de barras do boleto de cobrança, com 44 dígitos e DV geral em módulo 11.</summary>
    /// <remarks>
    /// FEBRABAN, Especificações Técnicas do Boleto de Pagamento (Carta-Circular BCB 3.598/2013 e Circular BCB 3.656/2013): banco (1-3), moeda
    /// (4, 9 = real), DV geral (5), fator de vencimento (6-9), valor com 10 dígitos em centavos (10-19) e campo livre do banco (20-44). O DV usa
    /// pesos 2 a 9 da direita para a esquerda sobre os outros 43 dígitos; o resultado 0, 10 ou 11 vira 1.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;BoletoBarcode&gt; barcode = BoletoBarcode.Create(text);
    /// string line = barcode.Value.ToLine().Format();
    /// </code>
    /// </example>
    public sealed class BoletoBarcode : FinanceCode<BoletoBarcode>
    {
        /// <summary>Quantidade de dígitos do código de barras.</summary>
        public const int Length = 44;

        private static readonly WeightSequence Weights = WeightSequence.Cyclic(2, 9);
        private static readonly Modulo11Policy Policy = Modulo11Policy.Complement('1', '1');

        private BoletoBarcode(string value)
            : base(value)
        {
        }

        /// <summary>Código COMPE do banco emissor.</summary>
        public string BankCode => Value.Substring(0, 3);

        /// <summary>Código da moeda (9 = real).</summary>
        public char CurrencyCode => Value[3];

        /// <summary>Dígito verificador geral.</summary>
        public char CheckDigit => Value[4];

        /// <summary>Fator de vencimento (0 = sem vencimento).</summary>
        public int DueDateFactor => int.Parse(Value.Substring(5, 4), NumberStyles.None, CultureInfo.InvariantCulture);

        /// <summary>Valor do documento, em reais (zero quando o valor é informado no pagamento).</summary>
        public decimal Amount => decimal.Parse(Value.Substring(9, 10), NumberStyles.None, CultureInfo.InvariantCulture) / 100m;

        /// <summary>Campo livre, de uso do banco (25 dígitos).</summary>
        public string FreeField => Value.Substring(19);

        /// <summary>Cria o código de barras a partir do texto.</summary>
        /// <param name="text">Texto com 44 dígitos; espaços e pontos são ignorados.</param>
        /// <returns>Sucesso com o código; ou falha <see cref="BoletoErrorCodes.Format"/> ou <see cref="BoletoErrorCodes.CheckDigit"/>.</returns>
        public static Result<BoletoBarcode> Create(string? text)
        {
            var value = Chars.Clean(text);
            if (!Chars.AreDigits(value, Length))
            {
                return Fail.Format<BoletoBarcode>(BoletoErrorCodes.Format, "código de barras do boleto", text, "44 dígitos");
            }

            return ComputeCheckDigit(value) == value[4]
                ? Result.Success(new BoletoBarcode(value))
                : Fail.CheckDigit<BoletoBarcode>(BoletoErrorCodes.CheckDigit, "código de barras do boleto", text);
        }

        /// <summary>Indica se o texto é um código de barras de boleto válido.</summary>
        /// <param name="text">Texto.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Indica se o boleto tem vencimento (fator diferente de 0000).</summary>
        public bool HasDueDate => DueDateFactor != 0;

        /// <summary>Devolve a data de vencimento, escolhendo o ciclo do fator mais próximo da referência.</summary>
        /// <param name="referenceDate">Data de referência.</param>
        /// <returns>Sucesso com a data; ou a falha de <see cref="Febraban.DueDateFactor.ToDate"/>, inclusive para boleto sem vencimento.</returns>
        public Result<DateTime> DueDate(DateTime referenceDate) => Febraban.DueDateFactor.ToDate(DueDateFactor, referenceDate);

        /// <summary>Converte para a linha digitável de 47 dígitos.</summary>
        /// <returns>A linha digitável.</returns>
        public BoletoLine ToLine()
        {
            var free = FreeField;
            var field1 = Value.Substring(0, 4) + free.Substring(0, 5);
            var field2 = free.Substring(5, 10);
            var field3 = free.Substring(15, 10);
            var line = WithDigit(field1) + WithDigit(field2) + WithDigit(field3) + CheckDigit + Value.Substring(5, 14);
            return BoletoLine.FromValid(line);
        }

        internal static char ComputeCheckDigit(string barcode) => Modulo11.ComputeDigit(barcode.Remove(4, 1), Weights, Policy).Value;

        internal static string WithDigit(string field) => field + Modulo10.ComputeDigit(field).Value;
    }

    /// <summary>Linha digitável do boleto de cobrança, com 47 dígitos em cinco campos.</summary>
    /// <remarks>
    /// FEBRABAN, Especificações Técnicas do Boleto de Pagamento: campo 1 (banco, moeda e 5 primeiros dígitos do campo livre, com DV módulo 10),
    /// campo 2 e campo 3 (10 dígitos do campo livre cada, com DV módulo 10), campo 4 (DV geral do código de barras) e campo 5 (fator de vencimento
    /// e valor).
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;BoletoLine&gt; line = BoletoLine.Create(text);
    /// BoletoBarcode barcode = line.Value.ToBarcode();
    /// </code>
    /// </example>
    public sealed class BoletoLine : FinanceCode<BoletoLine>
    {
        /// <summary>Quantidade de dígitos da linha digitável.</summary>
        public const int Length = 47;

        private BoletoLine(string value)
            : base(value)
        {
        }

        /// <summary>Cria a linha digitável a partir do texto, conferindo os DV dos campos e o DV geral.</summary>
        /// <param name="text">Texto com 47 dígitos; pontos e espaços são ignorados.</param>
        /// <returns>Sucesso com a linha; ou falha <see cref="BoletoErrorCodes.Format"/>, <see cref="BoletoErrorCodes.FieldCheckDigit"/> ou <see cref="BoletoErrorCodes.CheckDigit"/>.</returns>
        public static Result<BoletoLine> Create(string? text)
        {
            var value = Chars.Clean(text);
            if (!Chars.AreDigits(value, Length))
            {
                return Fail.Format<BoletoLine>(BoletoErrorCodes.Format, "linha digitável do boleto", text, "47 dígitos");
            }

            if (BoletoBarcode.WithDigit(value.Substring(0, 9)) != value.Substring(0, 10)
                || BoletoBarcode.WithDigit(value.Substring(10, 10)) != value.Substring(10, 11)
                || BoletoBarcode.WithDigit(value.Substring(21, 10)) != value.Substring(21, 11))
            {
                return Fail.CheckDigit<BoletoLine>(BoletoErrorCodes.FieldCheckDigit, "campo da linha digitável", text);
            }

            return BoletoBarcode.Create(Barcode(value)).Map(_ => new BoletoLine(value));
        }

        /// <summary>Indica se o texto é uma linha digitável válida.</summary>
        /// <param name="text">Texto.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Converte para o código de barras de 44 dígitos.</summary>
        /// <returns>O código de barras.</returns>
        public BoletoBarcode ToBarcode() => BoletoBarcode.Create(Barcode(Value)).Value;

        /// <summary>Formata como <c>AAAAA.AAAAA BBBBB.BBBBBB CCCCC.CCCCCC D EEEEEEEEEEEEEE</c>.</summary>
        /// <returns>A linha formatada.</returns>
        public string Format() =>
            Value.Substring(0, 5) + "." + Value.Substring(5, 5) + " " + Value.Substring(10, 5) + "." + Value.Substring(15, 6) + " "
            + Value.Substring(21, 5) + "." + Value.Substring(26, 6) + " " + Value[32] + " " + Value.Substring(33);

        internal static BoletoLine FromValid(string value) => new BoletoLine(value);

        private static string Barcode(string line) =>
            line.Substring(0, 4) + line[32] + line.Substring(33, 14) + line.Substring(4, 5) + line.Substring(10, 10) + line.Substring(21, 10);
    }
}
