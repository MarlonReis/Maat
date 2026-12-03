using System;
using System.Collections.Generic;
using System.Linq;
using MaatLib.Tax.Internal;

namespace MaatLib.Tax.Pgfn
{
    /// <summary>Perfil do devedor para os limites de parcelamento e transação.</summary>
    /// <remarks>Portaria PGFN 448/2019 (parcela mínima) e Lei 13.988/2020, art. 11, §3º (prazo maior para pessoa física, ME e EPP).</remarks>
    /// <example>
    /// <code>
    /// Result&lt;decimal&gt; installment = Installments.Ordinary(30000m, 60, DebtorProfile.Company);
    /// </code>
    /// </example>
    public enum DebtorProfile
    {
        /// <summary>Pessoa física.</summary>
        Individual = 0,

        /// <summary>Microempresa ou empresa de pequeno porte (inclusive MEI).</summary>
        SmallBusiness = 1,

        /// <summary>Demais pessoas jurídicas.</summary>
        Company = 2,
    }

    /// <summary>Regras de parcelamento de débitos inscritos em dívida ativa da União e cálculo dos juros pela SELIC.</summary>
    /// <remarks>
    /// Lei 10.522/2002, arts. 10 a 14-F, e Portaria PGFN 448/2019: parcelamento ordinário em até 60 parcelas, sem garantia até R$ 15 milhões,
    /// com parcela mínima de R$ 200,00 (pessoa física) ou R$ 500,00 (pessoa jurídica). Lei 13.988/2020, art. 11, §2º, III, e §3º (na redação da
    /// Lei 14.375/2022): transação em até 120 meses, ou 145 para pessoa física, ME e EPP; débitos previdenciários em até 60 meses (CF, art. 195, §11).
    /// Juros: SELIC acumulada mensalmente do mês seguinte ao vencimento (ou à consolidação) até o mês anterior ao pagamento, mais 1% no mês do pagamento
    /// (Lei 9.430/1996, art. 61, §3º). Valores em 2 casas, com <see cref="MidpointRounding.AwayFromZero"/>.
    /// </remarks>
    /// <example>
    /// <code>
    /// decimal installment = Installments.Ordinary(30000m, 60, DebtorProfile.Company).Value; // 500,00
    /// decimal interest = Installments.SelicInterest(1000m, new[] { 1.0m, 1.1m }).Value;   // 31,00
    /// </code>
    /// </example>
    public static class Installments
    {
        /// <summary>Número máximo de parcelas do parcelamento ordinário.</summary>
        public const int OrdinaryMaximum = 60;

        /// <summary>Saldo máximo do parcelamento ordinário sem garantia, em reais.</summary>
        public static decimal OrdinaryWithoutGuaranteeLimit { get; } = 15000000m;

        /// <summary>Valida um parcelamento ordinário e devolve o valor da parcela.</summary>
        /// <param name="debt">Saldo consolidado, maior que zero e até R$ 15 milhões.</param>
        /// <param name="count">Número de parcelas, de 1 a 60.</param>
        /// <param name="profile">Perfil do devedor.</param>
        /// <returns>
        /// A parcela (saldo ÷ parcelas, 2 casas); ou a falha <see cref="PgfnErrorCodes.Amount"/> (saldo fora do limite),
        /// <see cref="PgfnErrorCodes.Installments"/> (número de parcelas) ou <see cref="PgfnErrorCodes.MinimumInstallment"/>.
        /// </returns>
        public static Result<decimal> Ordinary(decimal debt, int count, DebtorProfile profile)
        {
            if (debt <= 0m || debt > OrdinaryWithoutGuaranteeLimit)
            {
                return Fail.Amount<decimal>(PgfnErrorCodes.Amount, nameof(debt), debt);
            }

            if (count < 1 || count > OrdinaryMaximum)
            {
                return Fail.With<decimal>(PgfnErrorCodes.Installments, TaxMessages.InstallmentsCountCreate, count, OrdinaryMaximum);
            }

            var installment = Money.Round(debt / count);
            var minimum = profile == DebtorProfile.Individual ? 200m : 500m;
            return installment < minimum
                ? Fail.With<decimal>(PgfnErrorCodes.MinimumInstallment, TaxMessages.InstallmentsMinimumCreate, installment, minimum)
                : Result.Success(installment);
        }

        /// <summary>Devolve o prazo máximo, em meses, de uma transação na cobrança da dívida ativa.</summary>
        /// <param name="profile">Perfil do devedor.</param>
        /// <param name="socialSecurity">Indica débito de contribuição previdenciária (limite constitucional de 60 meses).</param>
        /// <returns>60, 120 ou 145 meses.</returns>
        public static int SettlementMaximum(DebtorProfile profile, bool socialSecurity)
        {
            if (socialSecurity)
            {
                return OrdinaryMaximum;
            }

            return profile == DebtorProfile.Company ? 120 : 145;
        }

        /// <summary>Calcula os juros de mora pela SELIC acumulada, mais 1% no mês do pagamento.</summary>
        /// <param name="principal">Valor principal (ou a parcela), maior ou igual a zero.</param>
        /// <param name="monthlySelic">Taxas SELIC mensais, em percentual, do mês seguinte ao vencimento até o mês anterior ao pagamento.</param>
        /// <returns>Os juros em 2 casas; ou a falha <see cref="PgfnErrorCodes.Amount"/> quando o principal ou alguma taxa é negativa.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="monthlySelic"/> é nulo.</exception>
        public static Result<decimal> SelicInterest(decimal principal, IEnumerable<decimal> monthlySelic)
        {
            var rates = Guard.NotNull(monthlySelic, nameof(monthlySelic)).ToList();
            if (principal < 0m)
            {
                return Fail.Amount<decimal>(PgfnErrorCodes.Amount, nameof(principal), principal);
            }

            foreach (var rate in rates)
            {
                if (rate < 0m)
                {
                    return Fail.Amount<decimal>(PgfnErrorCodes.Amount, nameof(monthlySelic), rate);
                }
            }

            return Result.Success(Money.Percent(principal, rates.Sum() + 1m));
        }
    }
}
