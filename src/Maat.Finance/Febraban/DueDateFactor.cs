using System;
using MaatLib.Finance.Internal;

namespace MaatLib.Finance.Febraban
{
    /// <summary>Fator de vencimento do boleto: dias desde a data-base, com o reinício em 22/02/2025.</summary>
    /// <remarks>
    /// FEBRABAN, Especificações Técnicas do Boleto de Pagamento: o fator é o número de dias desde 07/10/1997, de 1000 (03/07/2000) a 9999
    /// (21/02/2025). Em 22/02/2025 o fator voltou a 1000 e passou a contar a partir dessa data. Fator 0000 indica boleto sem vencimento. Como cada
    /// fator corresponde a duas datas (uma por ciclo), a conversão para data usa uma data de referência e escolhe a mais próxima.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;int&gt; factor = DueDateFactor.FromDate(new DateTime(2025, 2, 22)); // 1000
    /// Result&lt;DateTime&gt; date = DueDateFactor.ToDate(1001, new DateTime(2025, 3, 1)); // 23/02/2025
    /// </code>
    /// </example>
    public static class DueDateFactor
    {
        /// <summary>Menor fator de data.</summary>
        public const int Minimum = 1000;

        /// <summary>Maior fator de data.</summary>
        public const int Maximum = 9999;

        /// <summary>Data-base do primeiro ciclo (fator 0).</summary>
        public static readonly DateTime BaseDate = new DateTime(1997, 10, 7);

        /// <summary>Data do reinício (fator 1000 do segundo ciclo).</summary>
        public static readonly DateTime ResetDate = new DateTime(2025, 2, 22);

        /// <summary>Calcula o fator de uma data de vencimento.</summary>
        /// <param name="dueDate">Data de vencimento.</param>
        /// <returns>Sucesso com o fator; ou falha <see cref="BoletoErrorCodes.DueDateFactor"/> quando a data fica fora dos dois ciclos.</returns>
        public static Result<int> FromDate(DateTime dueDate)
        {
            var date = dueDate.Date;
            var factor = date < ResetDate ? (date - BaseDate).Days : Minimum + (date - ResetDate).Days;
            return factor >= Minimum && factor <= Maximum
                ? Result.Success(factor)
                : Fail.With<int>(BoletoErrorCodes.DueDateFactor, FinanceMessages.DueDateFactorCreate, factor);
        }

        /// <summary>Converte o fator em data, escolhendo o ciclo mais próximo da data de referência.</summary>
        /// <param name="factor">Fator, de 1000 a 9999.</param>
        /// <param name="referenceDate">Data de referência, normalmente a data de hoje ou de emissão.</param>
        /// <returns>Sucesso com a data; ou falha <see cref="BoletoErrorCodes.DueDateFactor"/> fora de 1000 a 9999, inclusive para o fator 0 (boleto sem vencimento, que não tem data).</returns>
        public static Result<DateTime> ToDate(int factor, DateTime referenceDate)
        {
            if (factor < Minimum || factor > Maximum)
            {
                return Fail.With<DateTime>(BoletoErrorCodes.DueDateFactor, FinanceMessages.DueDateFactorCreate, factor);
            }

            var first = BaseDate.AddDays(factor);
            var second = ResetDate.AddDays(factor - Minimum);
            var reference = referenceDate.Date;
            return Result.Success(Math.Abs((second - reference).Days) < Math.Abs((first - reference).Days) ? second : first);
        }
    }
}
