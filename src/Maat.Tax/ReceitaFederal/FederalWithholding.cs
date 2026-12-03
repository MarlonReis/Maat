using MaatLib.Tax.Internal;

namespace MaatLib.Tax.ReceitaFederal
{
    /// <summary>Contribuições retidas na fonte (CSRF) sobre um pagamento a pessoa jurídica: PIS/Pasep, COFINS e CSLL.</summary>
    /// <remarks>Lei 10.833/2003, art. 30 e 31, e IN SRF 459/2004: 0,65% de PIS/Pasep, 3% de COFINS e 1% de CSLL, total de 4,65% (DARF 5952).</remarks>
    /// <example>
    /// <code>
    /// Result&lt;CsrfWithholding&gt; csrf = FederalWithholding.Csrf(10000m); // PIS 65,00; COFINS 300,00; CSLL 100,00; total 465,00
    /// </code>
    /// </example>
    public sealed class CsrfWithholding
    {
        internal CsrfWithholding(decimal pis, decimal cofins, decimal csll)
        {
            Pis = pis;
            Cofins = cofins;
            Csll = csll;
        }

        /// <summary>PIS/Pasep retido (0,65%).</summary>
        public decimal Pis { get; }

        /// <summary>COFINS retida (3%).</summary>
        public decimal Cofins { get; }

        /// <summary>CSLL retida (1%).</summary>
        public decimal Csll { get; }

        /// <summary>Total retido (soma das três contribuições já arredondadas).</summary>
        public decimal Total => Pis + Cofins + Csll;
    }

    /// <summary>Cálculo das retenções federais na fonte e da dispensa de DARF de pequeno valor.</summary>
    /// <remarks>
    /// Lei 10.833/2003, arts. 30 a 36 (CSRF de 4,65%); Decreto 9.580/2018 (RIR/2018), arts. 714 e seguintes (IRRF sobre serviços);
    /// Lei 9.430/1996, art. 68, e Lei 10.833/2003, art. 35 (DARF de valor inferior a R$ 10,00 não é recolhido: acumula-se ao período seguinte).
    /// Os valores são arredondados com <see cref="System.MidpointRounding.AwayFromZero"/> em 2 casas, cada contribuição separadamente.
    /// </remarks>
    /// <example>
    /// <code>
    /// decimal irrf = FederalWithholding.IncomeTax(10000m, 1.5m).Value; // 150,00 (código 1708)
    /// bool pay = FederalWithholding.IsPayable(9.99m); // false: acumule para o próximo período
    /// </code>
    /// </example>
    public static class FederalWithholding
    {
        /// <summary>Valor mínimo de um DARF, em reais.</summary>
        public static decimal MinimumDarf { get; } = 10m;

        /// <summary>Calcula a CSRF (PIS/Pasep, COFINS e CSLL) sobre o valor bruto do pagamento.</summary>
        /// <param name="amount">Valor bruto pago, maior ou igual a zero.</param>
        /// <returns>As três contribuições; ou a falha <see cref="ReceitaFederalErrorCodes.Amount"/> quando o valor é negativo.</returns>
        public static Result<CsrfWithholding> Csrf(decimal amount) =>
            amount < 0m
                ? Fail.Amount<CsrfWithholding>(ReceitaFederalErrorCodes.Amount, nameof(amount), amount)
                : Result.Success(new CsrfWithholding(Money.Percent(amount, 0.65m), Money.Percent(amount, 3m), Money.Percent(amount, 1m)));

        /// <summary>Calcula o IRRF sobre um pagamento pela alíquota informada (1,5% para serviços profissionais, 1% para limpeza e conservação...).</summary>
        /// <param name="amount">Valor bruto pago, maior ou igual a zero.</param>
        /// <param name="rate">Alíquota em percentual, de 0 a 100.</param>
        /// <returns>O imposto em 2 casas; ou a falha <see cref="ReceitaFederalErrorCodes.Amount"/> quando o valor ou a alíquota estão fora do intervalo.</returns>
        public static Result<decimal> IncomeTax(decimal amount, decimal rate)
        {
            if (amount < 0m)
            {
                return Fail.Amount<decimal>(ReceitaFederalErrorCodes.Amount, nameof(amount), amount);
            }

            return rate < 0m || rate > 100m
                ? Fail.Amount<decimal>(ReceitaFederalErrorCodes.Amount, nameof(rate), rate)
                : Result.Success(Money.Percent(amount, rate));
        }

        /// <summary>Indica se o total apurado já pode ser recolhido em DARF (igual ou maior que <see cref="MinimumDarf"/>).</summary>
        /// <param name="total">Total a recolher no código de receita.</param>
        /// <returns><see langword="true"/> a partir de R$ 10,00; abaixo disso, o valor é acumulado ao período seguinte.</returns>
        public static bool IsPayable(decimal total) => total >= MinimumDarf;
    }
}
