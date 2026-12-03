using MaatLib.Tax.Internal;

namespace MaatLib.Tax.Sefaz
{
    /// <summary>Cálculos da substituição tributária do ICMS: MVA ajustada, base por MVA ou por pauta e imposto retido.</summary>
    /// <remarks>
    /// Convênio ICMS 142/2018, cláusulas décima terceira e seguintes: MVA ajustada = [(1 + MVA-ST original) × (1 − ALQ interestadual) ÷ (1 − ALQ interna)] − 1.
    /// A MVA e a pauta (preço médio ponderado a consumidor final) de cada produto vêm dos protocolos e convênios da UF de destino, informados pelo ERP.
    /// Valores em 2 casas, com <see cref="System.MidpointRounding.AwayFromZero"/>; a MVA ajustada sai em percentual com 2 casas.
    /// </remarks>
    /// <example>
    /// <code>
    /// decimal mva = SubstitutionTax.AdjustedMva(40m, 12m, 18m).Value;           // 50,24
    /// decimal stBase = SubstitutionTax.BaseByMva(1000m, mva).Value;            // 1.502,40
    /// decimal st = SubstitutionTax.Tax(stBase, 18m, 120m).Value;               // 150,43
    /// </code>
    /// </example>
    public static class SubstitutionTax
    {
        /// <summary>Calcula a MVA ajustada para operação interestadual.</summary>
        /// <param name="originalMva">MVA-ST original, em percentual, maior ou igual a zero.</param>
        /// <param name="interstateRate">Alíquota interestadual, em percentual.</param>
        /// <param name="internalRate">Alíquota interna do destino, em percentual, menor que 100.</param>
        /// <returns>A MVA ajustada em percentual (2 casas); ou a falha <see cref="IcmsErrorCodes.Amount"/>.</returns>
        public static Result<decimal> AdjustedMva(decimal originalMva, decimal interstateRate, decimal internalRate)
        {
            if (originalMva < 0m)
            {
                return Fail.Amount<decimal>(IcmsErrorCodes.Amount, nameof(originalMva), originalMva);
            }

            if (interstateRate < 0m || interstateRate >= 100m)
            {
                return Fail.Amount<decimal>(IcmsErrorCodes.Amount, nameof(interstateRate), interstateRate);
            }

            if (internalRate < 0m || internalRate >= 100m)
            {
                return Fail.Amount<decimal>(IcmsErrorCodes.Amount, nameof(internalRate), internalRate);
            }

            var adjusted = ((1m + (originalMva / 100m)) * (1m - (interstateRate / 100m)) / (1m - (internalRate / 100m))) - 1m;
            return Result.Success(Money.Round(adjusted * 100m));
        }

        /// <summary>Calcula a base da ST pela MVA.</summary>
        /// <param name="operationValue">Valor da operação com IPI, frete, seguro e outras despesas, maior ou igual a zero.</param>
        /// <param name="mva">MVA (original ou ajustada), em percentual, maior ou igual a zero.</param>
        /// <returns>A base; ou a falha <see cref="IcmsErrorCodes.Amount"/>.</returns>
        public static Result<decimal> BaseByMva(decimal operationValue, decimal mva)
        {
            if (operationValue < 0m)
            {
                return Fail.Amount<decimal>(IcmsErrorCodes.Amount, nameof(operationValue), operationValue);
            }

            return mva < 0m ? Fail.Amount<decimal>(IcmsErrorCodes.Amount, nameof(mva), mva) : Result.Success(Money.Round(operationValue * (1m + (mva / 100m))));
        }

        /// <summary>Calcula a base da ST pela pauta fiscal (preço por unidade fixado pela UF).</summary>
        /// <param name="quantity">Quantidade na unidade da pauta, maior ou igual a zero.</param>
        /// <param name="unitValue">Valor da pauta por unidade, maior ou igual a zero.</param>
        /// <returns>A base; ou a falha <see cref="IcmsErrorCodes.Amount"/>.</returns>
        public static Result<decimal> BaseByPauta(decimal quantity, decimal unitValue)
        {
            if (quantity < 0m)
            {
                return Fail.Amount<decimal>(IcmsErrorCodes.Amount, nameof(quantity), quantity);
            }

            return unitValue < 0m ? Fail.Amount<decimal>(IcmsErrorCodes.Amount, nameof(unitValue), unitValue) : Result.Success(Money.Round(quantity * unitValue));
        }

        /// <summary>Calcula o ICMS retido por ST: base da ST × alíquota interna − ICMS próprio, nunca negativo.</summary>
        /// <param name="substitutionBase">Base da ST, maior ou igual a zero.</param>
        /// <param name="internalRate">Alíquota interna do destino, em percentual, de 0 a 100.</param>
        /// <param name="ownIcms">ICMS da operação própria, maior ou igual a zero.</param>
        /// <returns>O ICMS-ST; ou a falha <see cref="IcmsErrorCodes.Amount"/>.</returns>
        public static Result<decimal> Tax(decimal substitutionBase, decimal internalRate, decimal ownIcms)
        {
            if (substitutionBase < 0m)
            {
                return Fail.Amount<decimal>(IcmsErrorCodes.Amount, nameof(substitutionBase), substitutionBase);
            }

            if (internalRate < 0m || internalRate > 100m)
            {
                return Fail.Amount<decimal>(IcmsErrorCodes.Amount, nameof(internalRate), internalRate);
            }

            return ownIcms < 0m
                ? Fail.Amount<decimal>(IcmsErrorCodes.Amount, nameof(ownIcms), ownIcms)
                : Result.Success(System.Math.Max(0m, Money.Percent(substitutionBase, internalRate) - ownIcms));
        }
    }
}
