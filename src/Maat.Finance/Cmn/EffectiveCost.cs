using System;
using System.Collections.Generic;
using System.Linq;
using MaatLib.Finance.Internal;

namespace MaatLib.Finance.Cmn
{
    /// <summary>Custo Efetivo Total (CET) de operações de crédito: valor presente dos fluxos e conferência do CET informado.</summary>
    /// <remarks>
    /// Resolução CMN 4.881/2020: o CET é a taxa anual que iguala o valor liberado ao valor presente das parcelas, descontadas por
    /// <c>(1 + CET)^(dias/365)</c>, e precisa constar do contrato e ser informado antes da contratação. O CET informado com duas casas é aceito
    /// quando a taxa exata está a meio centésimo dele (<c>CET ± 0,005</c> ponto percentual), o arredondamento do próprio contrato.
    /// </remarks>
    /// <example>
    /// <code>
    /// var flows = new[] { new CashFlow(new DateTime(2027, 1, 1), 1100m) };
    /// Result&lt;decimal&gt; cet = EffectiveCost.Check(10m, 1000m, new DateTime(2026, 1, 1), flows); // 10% a.a.
    /// </code>
    /// </example>
    public static class EffectiveCost
    {
        /// <summary>Meia unidade da última casa do CET informado (em pontos percentuais).</summary>
        public static decimal RoundingTolerance => 0.005m;

        private const double DaysPerYear = 365d;

        /// <summary>Calcula o valor presente das parcelas a uma taxa anual.</summary>
        /// <param name="annualRatePercent">Taxa anual, em percentual (12,5 = 12,5% a.a.), maior que -100.</param>
        /// <param name="releaseDate">Data da liberação do crédito.</param>
        /// <param name="flows">Parcelas.</param>
        /// <returns>O valor presente, sem arredondamento.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="flows"/> é nulo.</exception>
        public static decimal PresentValue(decimal annualRatePercent, DateTime releaseDate, IEnumerable<CashFlow> flows)
        {
            Guard.NotNull(flows, nameof(flows));
            var factor = 1d + ((double)annualRatePercent / 100d);
            return flows.Sum(flow => flow.Amount / (decimal)Math.Pow(factor, (flow.Date - releaseDate.Date).TotalDays / DaysPerYear));
        }

        /// <summary>Confere o CET informado contra o valor liberado e as parcelas.</summary>
        /// <param name="cetPercent">CET anual informado no contrato, em percentual.</param>
        /// <param name="financedAmount">Valor liberado ao cliente.</param>
        /// <param name="releaseDate">Data da liberação.</param>
        /// <param name="flows">Parcelas, todas com valor positivo e data depois da liberação.</param>
        /// <returns>
        /// Sucesso com o CET; ou falha <see cref="BankErrorCodes.CetMissing"/> (CET não positivo), <see cref="BankErrorCodes.CetFlows"/>
        /// (sem parcelas, valor liberado não positivo, parcela sem valor ou antes da liberação) ou <see cref="BankErrorCodes.CetMismatch"/>.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="flows"/> é nulo.</exception>
        /// <remarks>Resolução CMN 4.881/2020, arts. 1º a 3º.</remarks>
        public static Result<decimal> Check(decimal cetPercent, decimal financedAmount, DateTime releaseDate, IEnumerable<CashFlow> flows)
        {
            Guard.NotNull(flows, nameof(flows));
            var list = flows.ToList();
            if (cetPercent <= 0m)
            {
                return Fail.With<decimal>(BankErrorCodes.CetMissing, FinanceMessages.CetMissingCreate, cetPercent);
            }

            if (financedAmount <= 0m || list.Count == 0 || list.Any(flow => flow.Amount <= 0m || flow.Date <= releaseDate.Date))
            {
                return Fail.With<decimal>(BankErrorCodes.CetFlows, FinanceMessages.CetFlowsCreate);
            }

            var atHigher = PresentValue(cetPercent + RoundingTolerance, releaseDate, list);
            var atLower = PresentValue(cetPercent - RoundingTolerance, releaseDate, list);
            return financedAmount >= atHigher && financedAmount <= atLower
                ? Result.Success(cetPercent)
                : Fail.With<decimal>(BankErrorCodes.CetMismatch, FinanceMessages.CetMismatchCreate, cetPercent);
        }
    }
}
