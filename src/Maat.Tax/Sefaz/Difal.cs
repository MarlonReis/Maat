using MaatLib.Tax.Internal;

namespace MaatLib.Tax.Sefaz
{
    /// <summary>Forma de cálculo da base do DIFAL.</summary>
    /// <remarks>LC 87/1996, art. 13, §1º, I, e art. 13, X e XI, na redação da LC 190/2022 ("base dupla", com o ICMS do destino por dentro).</remarks>
    /// <example>
    /// <code>
    /// decimal difal = Difal.Compute(1000m, 12m, 18m, DifalBase.DoubleBase).Value;
    /// </code>
    /// </example>
    public enum DifalBase
    {
        /// <summary>Base única: valor da operação × (alíquota interna − interestadual).</summary>
        SingleBase = 0,

        /// <summary>Base dupla: retira o ICMS da origem e inclui o do destino por dentro antes de aplicar a alíquota interna.</summary>
        DoubleBase = 1,
    }

    /// <summary>Cálculo do diferencial de alíquotas (DIFAL) e do fundo de combate à pobreza (FCP) nas operações interestaduais.</summary>
    /// <remarks>
    /// EC 87/2015, LC 190/2022 (DIFAL para não contribuinte, cobrado desde 05/04/2022) e Convênio ICMS 236/2021. FCP: ADCT, art. 82, §1º.
    /// Valores em 2 casas, com <see cref="System.MidpointRounding.AwayFromZero"/>.
    /// </remarks>
    /// <example>
    /// <code>
    /// decimal difal = Difal.Compute(1000m, 7m, 18m, DifalBase.SingleBase).Value; // 110,00
    /// decimal fcp = Difal.PovertyFund(1000m, 2m).Value; // 20,00
    /// </code>
    /// </example>
    public static class Difal
    {
        /// <summary>Calcula o DIFAL devido à UF de destino.</summary>
        /// <param name="value">Valor da operação (base de cálculo na origem), maior ou igual a zero.</param>
        /// <param name="interstateRate">Alíquota interestadual em percentual (4, 7 ou 12).</param>
        /// <param name="internalRate">Alíquota interna da UF de destino em percentual, menor que 100.</param>
        /// <param name="difalBase">Forma de cálculo da base.</param>
        /// <returns>O DIFAL (zero quando a alíquota interna não supera a interestadual); ou a falha <see cref="IcmsErrorCodes.Amount"/>.</returns>
        public static Result<decimal> Compute(decimal value, decimal interstateRate, decimal internalRate, DifalBase difalBase)
        {
            if (value < 0m)
            {
                return Fail.Amount<decimal>(IcmsErrorCodes.Amount, nameof(value), value);
            }

            if (interstateRate < 0m)
            {
                return Fail.Amount<decimal>(IcmsErrorCodes.Amount, nameof(interstateRate), interstateRate);
            }

            if (internalRate < 0m || internalRate >= 100m)
            {
                return Fail.Amount<decimal>(IcmsErrorCodes.Amount, nameof(internalRate), internalRate);
            }

            var origin = Money.Percent(value, interstateRate);
            if (difalBase == DifalBase.SingleBase)
            {
                return Result.Success(System.Math.Max(0m, Money.Round(value * (internalRate - interstateRate) / 100m)));
            }

            var destinationBase = Money.Round((value - origin) / (1m - (internalRate / 100m)));
            return Result.Success(System.Math.Max(0m, Money.Percent(destinationBase, internalRate) - origin));
        }

        /// <summary>Calcula o adicional do fundo de combate à pobreza.</summary>
        /// <param name="taxBase">Base de cálculo, maior ou igual a zero.</param>
        /// <param name="rate">Percentual do FCP, de 0 a 4.</param>
        /// <returns>O FCP; ou a falha <see cref="IcmsErrorCodes.Amount"/>.</returns>
        /// <remarks>ADCT, art. 82, §1º: até 2 pontos percentuais, com os adicionais de até 4 pontos mantidos pela EC 42/2003 em algumas UFs.</remarks>
        public static Result<decimal> PovertyFund(decimal taxBase, decimal rate)
        {
            if (taxBase < 0m)
            {
                return Fail.Amount<decimal>(IcmsErrorCodes.Amount, nameof(taxBase), taxBase);
            }

            return rate < 0m || rate > 4m ? Fail.Amount<decimal>(IcmsErrorCodes.Amount, nameof(rate), rate) : Result.Success(Money.Percent(taxBase, rate));
        }
    }
}
