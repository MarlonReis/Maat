using MaatLib.Labor.Internal;

namespace MaatLib.Labor.Inss
{
    /// <summary>Retenção de 11% (ou 3,5% para empresa na CPRB) sobre a nota de serviço com cessão de mão de obra ou empreitada.</summary>
    /// <remarks>
    /// Lei 8.212/1991, art. 31, e IN RFB 2.110/2022, arts. 108 a 141 (11%); Lei 12.546/2011, art. 7º, § 6º (3,5% quando a prestadora contribui
    /// sobre a receita bruta). A base é o valor bruto da nota menos as deduções legais (material e equipamentos discriminados e o vale-transporte
    /// e alimentação fornecidos), sem ficar negativa. Arredondamento para 2 casas.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;decimal&gt; retention = ServiceWithholding.Calculate(10000m, 2000m, false); // 880.00
    /// </code>
    /// </example>
    public static class ServiceWithholding
    {
        /// <summary>Alíquota geral, em percentual.</summary>
        public static readonly decimal Rate = 11m;

        /// <summary>Alíquota da prestadora que contribui sobre a receita bruta (CPRB), em percentual.</summary>
        public static readonly decimal PayrollReliefRate = 3.5m;

        /// <summary>Calcula a retenção.</summary>
        /// <param name="invoiceAmount">Valor bruto da nota fiscal de serviço.</param>
        /// <param name="deductions">Deduções legais discriminadas na nota.</param>
        /// <param name="payrollRelief">Indica prestadora sujeita à CPRB (alíquota de 3,5%).</param>
        /// <returns>Sucesso com a retenção; falha <see cref="InssErrorCodes.Amount"/> quando a nota é negativa ou as deduções são negativas ou maiores que a nota.</returns>
        public static Result<decimal> Calculate(decimal invoiceAmount, decimal deductions, bool payrollRelief)
        {
            if (invoiceAmount < 0m)
            {
                return Fail.Amount<decimal>(InssErrorCodes.Amount, "valor da nota", invoiceAmount);
            }

            if (deductions < 0m || deductions > invoiceAmount)
            {
                return Fail.Amount<decimal>(InssErrorCodes.Amount, "deduções", deductions);
            }

            return Result.Success(Money.Percent(invoiceAmount - deductions, payrollRelief ? PayrollReliefRate : Rate));
        }
    }
}
