using MaatLib.Labor.Internal;

namespace MaatLib.Labor.Inss
{
    /// <summary>Contribuição patronal sobre a folha: 20% da empresa, RAT ajustado pelo FAP e terceiros.</summary>
    /// <remarks>
    /// Lei 8.212/1991, art. 22, I (20%) e II (RAT de 1%, 2% ou 3% conforme o risco da atividade preponderante, Anexo V do Decreto 3.048/1999);
    /// Lei 10.666/2003, art. 10, e Decreto 3.048/1999, art. 202-A (FAP de 0,5000 a 2,0000); terceiros conforme o FPAS (Tabela 04 do eSocial).
    /// O RAT ajustado é RAT × FAP com 4 casas. Cada parcela é arredondada para 2 casas (<see cref="System.MidpointRounding.AwayFromZero"/>).
    /// </remarks>
    /// <example>
    /// <code>
    /// EmployerContribution c = EmployerContribution.Calculate(100000m, 2m, 1.25m, 5.8m).Value;
    /// // c.Company = 20000.00; c.Rat = 2500.00; c.ThirdParties = 5800.00; c.Total = 28300.00
    /// </code>
    /// </example>
    public sealed class EmployerContribution
    {
        /// <summary>Alíquota da contribuição da empresa (art. 22, I), em percentual.</summary>
        public static readonly decimal CompanyRate = 20m;

        /// <summary>Menor FAP admitido.</summary>
        public static readonly decimal MinimumFap = 0.5m;

        /// <summary>Maior FAP admitido.</summary>
        public static readonly decimal MaximumFap = 2m;

        private EmployerContribution(decimal company, decimal adjustedRat, decimal rat, decimal thirdParties)
        {
            Company = company;
            AdjustedRat = adjustedRat;
            Rat = rat;
            ThirdParties = thirdParties;
        }

        /// <summary>Contribuição da empresa (20%).</summary>
        public decimal Company { get; }

        /// <summary>RAT ajustado (RAT × FAP), em percentual, com 4 casas.</summary>
        public decimal AdjustedRat { get; }

        /// <summary>Contribuição do RAT ajustado.</summary>
        public decimal Rat { get; }

        /// <summary>Contribuição a terceiros.</summary>
        public decimal ThirdParties { get; }

        /// <summary>Soma das três parcelas.</summary>
        public decimal Total => Company + Rat + ThirdParties;

        /// <summary>Calcula a contribuição patronal da folha.</summary>
        /// <param name="payroll">Remuneração total da folha, em reais.</param>
        /// <param name="ratRate">Alíquota RAT: 1, 2 ou 3.</param>
        /// <param name="fap">Fator Acidentário de Prevenção, de 0,5000 a 2,0000.</param>
        /// <param name="thirdPartyRate">Alíquota de terceiros, em percentual (ex.: <see cref="ThirdPartyCode.Rate"/>).</param>
        /// <returns>
        /// Sucesso com as parcelas; ou falha <see cref="InssErrorCodes.Amount"/> (folha ou terceiros negativos, terceiros acima de 100%),
        /// <see cref="InssErrorCodes.RatRate"/> ou <see cref="InssErrorCodes.Fap"/>.
        /// </returns>
        public static Result<EmployerContribution> Calculate(decimal payroll, decimal ratRate, decimal fap, decimal thirdPartyRate)
        {
            if (payroll < 0m)
            {
                return Fail.Amount<EmployerContribution>(InssErrorCodes.Amount, "folha", payroll);
            }

            if (!IsRatRate(ratRate))
            {
                return Fail.Amount<EmployerContribution>(InssErrorCodes.RatRate, "RAT", ratRate);
            }

            if (!IsFap(fap))
            {
                return Fail.Amount<EmployerContribution>(InssErrorCodes.Fap, "FAP", fap);
            }

            if (thirdPartyRate < 0m || thirdPartyRate > 100m)
            {
                return Fail.Amount<EmployerContribution>(InssErrorCodes.Amount, "alíquota de terceiros", thirdPartyRate);
            }

            var adjusted = decimal.Round(ratRate * fap, 4, System.MidpointRounding.AwayFromZero);
            return Result.Success(new EmployerContribution(Money.Percent(payroll, CompanyRate), adjusted, Money.Percent(payroll, adjusted), Money.Percent(payroll, thirdPartyRate)));
        }

        /// <summary>Indica se a alíquota RAT é 1, 2 ou 3.</summary>
        /// <param name="rate">Alíquota em percentual.</param>
        /// <returns><see langword="true"/> para 1, 2 ou 3.</returns>
        public static bool IsRatRate(decimal rate) => rate == 1m || rate == 2m || rate == 3m;

        /// <summary>Indica se o FAP está entre 0,5000 e 2,0000, com até 4 casas.</summary>
        /// <param name="fap">Fator.</param>
        /// <returns><see langword="true"/> quando o fator é aceito.</returns>
        public static bool IsFap(decimal fap) => fap >= MinimumFap && fap <= MaximumFap && decimal.Round(fap, 4) == fap;
    }
}
