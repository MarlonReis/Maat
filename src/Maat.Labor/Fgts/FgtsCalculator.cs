using MaatLib.Labor.ESocial;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.Fgts
{
    /// <summary>Depósito mensal do FGTS (8%, 2% para aprendiz e 11,2% para doméstico) e multa rescisória (40% ou 20%).</summary>
    /// <remarks>
    /// Lei 8.036/1990, art. 15, caput (8%) e § 7º (2% do aprendiz); LC 150/2015, arts. 21 e 22 (doméstico: 8% mais 3,2% de indenização compensatória);
    /// Lei 8.036/1990, art. 18, §§ 1º e 2º (multa de 40% ou 20% sobre os depósitos do contrato). Arredondamento para 2 casas
    /// (<see cref="System.MidpointRounding.AwayFromZero"/>).
    /// </remarks>
    /// <example>
    /// <code>
    /// decimal deposit = FgtsCalculator.Deposit(3000m, WorkerCategory.Create("101").Value).Value; // 240.00
    /// </code>
    /// </example>
    public static class FgtsCalculator
    {
        /// <summary>Alíquota geral, em percentual.</summary>
        public static readonly decimal GeneralRate = 8m;

        /// <summary>Alíquota do aprendiz (categoria 103), em percentual.</summary>
        public static readonly decimal ApprenticeRate = 2m;

        /// <summary>Alíquota do empregado doméstico (categoria 104), com a indenização compensatória de 3,2%, em percentual.</summary>
        public static readonly decimal DomesticRate = 11.2m;

        /// <summary>Devolve a alíquota do FGTS da categoria.</summary>
        /// <param name="category">Categoria do trabalhador.</param>
        /// <returns>2 para aprendiz, 11,2 para doméstico e 8 para as demais.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="category"/> é nulo.</exception>
        public static decimal RateFor(WorkerCategory category)
        {
            Guard.NotNull(category, nameof(category));
            if (category.IsApprentice)
            {
                return ApprenticeRate;
            }

            return category.IsDomestic ? DomesticRate : GeneralRate;
        }

        /// <summary>Calcula o depósito mensal do FGTS.</summary>
        /// <param name="base">Base de cálculo do FGTS do mês (remuneração com incidência).</param>
        /// <param name="category">Categoria do trabalhador.</param>
        /// <returns>Sucesso com o depósito, ou falha <see cref="FgtsErrorCodes.Amount"/> quando a base é negativa.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="category"/> é nulo.</exception>
        public static Result<decimal> Deposit(decimal @base, WorkerCategory category)
        {
            var rate = RateFor(category);
            return @base < 0m ? Fail.Amount<decimal>(FgtsErrorCodes.Amount, "base do FGTS", @base) : Result.Success(Money.Percent(@base, rate));
        }

        /// <summary>Devolve o percentual da multa rescisória do tipo de término.</summary>
        /// <param name="type">Tipo de término.</param>
        /// <returns>40, 20 ou 0.</returns>
        public static decimal FineRate(FgtsTerminationType type)
        {
            switch (type)
            {
                case FgtsTerminationType.WithoutCause:
                case FgtsTerminationType.Indirect:
                    return 40m;
                case FgtsTerminationType.ReciprocalFault:
                case FgtsTerminationType.ForceMajeure:
                case FgtsTerminationType.Agreement:
                    return 20m;
                default:
                    return 0m;
            }
        }

        /// <summary>Calcula a multa rescisória sobre os depósitos do contrato, atualizados.</summary>
        /// <param name="balance">Saldo dos depósitos do contrato, com correção, inclusive os sacados.</param>
        /// <param name="type">Tipo de término.</param>
        /// <returns>Sucesso com a multa, ou falha <see cref="FgtsErrorCodes.Amount"/> quando o saldo é negativo.</returns>
        public static Result<decimal> TerminationFine(decimal balance, FgtsTerminationType type) =>
            balance < 0m ? Fail.Amount<decimal>(FgtsErrorCodes.Amount, "saldo do FGTS", balance) : Result.Success(Money.Percent(balance, FineRate(type)));
    }
}
