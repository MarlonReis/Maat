using System;
using MaatLib.Finance.Internal;

namespace MaatLib.Finance.Cmn
{
    /// <summary>Regime da folha que paga o crédito consignado.</summary>
    public enum ConsignedRegime
    {
        /// <summary>Aposentados e pensionistas do INSS (Lei 10.820/2003, art. 6º).</summary>
        Inss = 0,

        /// <summary>Empregados com carteira assinada (Lei 10.820/2003, art. 1º, e Lei 15.179/2025, crédito do trabalhador).</summary>
        PrivateEmployee = 1,

        /// <summary>Servidores públicos federais (Lei 14.509/2022).</summary>
        FederalServant = 2,
    }

    /// <summary>Produto que consome a margem consignável.</summary>
    public enum ConsignedProduct
    {
        /// <summary>Empréstimo, financiamento ou arrendamento.</summary>
        Loan = 0,

        /// <summary>Cartão de crédito consignado.</summary>
        CreditCard = 1,

        /// <summary>Cartão consignado de benefício.</summary>
        BenefitCard = 2,
    }

    /// <summary>Margem consignável por regime e produto.</summary>
    /// <remarks>
    /// INSS: 35% para empréstimos, 5% para cartão de crédito consignado e 5% para cartão consignado de benefício (Lei 10.820/2003, art. 6º, § 5º,
    /// com as Leis 14.431/2022 e 14.601/2023). Empregados: 35% para empréstimos e 5% para cartão de crédito (Lei 10.820/2003, art. 1º, § 1º), sem
    /// cartão de benefício. Servidores federais: 35% + 5% + 5% (Lei 14.509/2022). A margem incide sobre a remuneração ou o benefício líquido.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;decimal&gt; margin = ConsignedMargin.Available(3000m, ConsignedRegime.Inss, ConsignedProduct.Loan); // 1050.00
    /// </code>
    /// </example>
    public static class ConsignedMargin
    {
        private static readonly decimal[] InssPercents = { 35m, 5m, 5m };
        private static readonly decimal[] EmployeePercents = { 35m, 5m, 0m };
        private static readonly decimal[] ServantPercents = { 35m, 5m, 5m };

        /// <summary>Devolve o percentual da margem do produto no regime.</summary>
        /// <param name="regime">Regime da folha.</param>
        /// <param name="product">Produto.</param>
        /// <returns>O percentual; zero quando o produto não é previsto no regime.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Regime ou produto não definidos.</exception>
        public static decimal Percent(ConsignedRegime regime, ConsignedProduct product)
        {
            var table = regime switch
            {
                ConsignedRegime.Inss => InssPercents,
                ConsignedRegime.PrivateEmployee => EmployeePercents,
                ConsignedRegime.FederalServant => ServantPercents,
                _ => throw new ArgumentOutOfRangeException(nameof(regime)),
            };
            return product >= ConsignedProduct.Loan && product <= ConsignedProduct.BenefitCard ? table[(int)product] : throw new ArgumentOutOfRangeException(nameof(product));
        }

        /// <summary>Calcula a margem disponível para o produto, arredondada a centavos.</summary>
        /// <param name="netIncome">Remuneração ou benefício líquido.</param>
        /// <param name="regime">Regime da folha.</param>
        /// <param name="product">Produto.</param>
        /// <returns>Sucesso com a margem; ou falha <see cref="BankErrorCodes.ConsignedIncome"/> quando a renda é negativa.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Regime ou produto não definidos.</exception>
        public static Result<decimal> Available(decimal netIncome, ConsignedRegime regime, ConsignedProduct product)
        {
            var percent = Percent(regime, product);
            return netIncome < 0m
                ? Fail.Amount<decimal>(BankErrorCodes.ConsignedIncome, "renda líquida", netIncome)
                : Result.Success(Money.Percent(netIncome, percent));
        }
    }
}
