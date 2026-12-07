using System;
using System.Collections.Generic;
using System.Linq;
using MaatLib.Finance.Internal;

namespace MaatLib.Finance.Pix
{
    /// <summary>Componente de uma cobrança com vencimento (multa, juros, abatimento ou desconto): modalidade e valor ou percentual.</summary>
    /// <remarks>API Pix do Banco Central, recurso <c>cobv</c>, objetos <c>multa</c>, <c>juros</c>, <c>abatimento</c> e <c>desconto</c> (campo <c>valorPerc</c>).</remarks>
    /// <example>
    /// <code>
    /// var penalty = new ChargeComponent(2, 2.00m); // multa de 2%
    /// </code>
    /// </example>
    public sealed class ChargeComponent
    {
        /// <summary>Cria o componente.</summary>
        /// <param name="modality">Modalidade da API Pix.</param>
        /// <param name="value">Valor em reais ou percentual, conforme a modalidade.</param>
        public ChargeComponent(int modality, decimal value)
        {
            Modality = modality;
            Value = value;
        }

        /// <summary>Modalidade da API Pix.</summary>
        public int Modality { get; }

        /// <summary>Valor em reais ou percentual.</summary>
        public decimal Value { get; }
    }

    /// <summary>Desconto até uma data fixa (modalidades 1 e 2 do desconto da <c>cobv</c>).</summary>
    /// <remarks>API Pix, <c>desconto.descontoDataFixa</c>: até três datas, todas até o vencimento.</remarks>
    public sealed class FixedDateDiscount
    {
        /// <summary>Cria o desconto.</summary>
        /// <param name="date">Último dia do desconto.</param>
        /// <param name="value">Valor em reais (modalidade 1) ou percentual (modalidade 2).</param>
        public FixedDateDiscount(DateTime date, decimal value)
        {
            Date = date.Date;
            Value = value;
        }

        /// <summary>Último dia do desconto.</summary>
        public DateTime Date { get; }

        /// <summary>Valor em reais ou percentual.</summary>
        public decimal Value { get; }
    }

    /// <summary>Condições de uma cobrança Pix com vencimento (<c>cobv</c>): valor original, vencimento, multa, juros, abatimento e desconto.</summary>
    /// <remarks>
    /// API Pix do Banco Central (<c>cobv</c>): multa nas modalidades 1 (valor fixo) e 2 (percentual); juros nas modalidades 1 a 8 (valor ou percentual
    /// ao dia, ao mês ou ao ano, em dias corridos ou úteis); abatimento nas modalidades 1 (valor) e 2 (percentual); desconto nas modalidades 1 e 2
    /// (valor ou percentual até datas fixas, de 1 a 3 datas até o vencimento) e 3 a 6 (por antecipação, sem datas). Valores fixos ficam abaixo
    /// do valor original e percentuais de multa até 100% e de abatimento e desconto abaixo de 100%.
    /// </remarks>
    /// <example>
    /// <code>
    /// var terms = new DueChargeTerms(150m, new DateTime(2026, 5, 10), penalty: new ChargeComponent(2, 2m), interest: new ChargeComponent(3, 1m));
    /// Result&lt;DueChargeTerms&gt; checkedTerms = terms.Validate();
    /// </code>
    /// </example>
    public sealed class DueChargeTerms
    {
        /// <summary>Modalidade de valor fixo (multa, abatimento e desconto até data).</summary>
        public const int FixedModality = 1;

        /// <summary>Modalidade percentual (multa, abatimento e desconto até data).</summary>
        public const int PercentModality = 2;

        /// <summary>Quantidade máxima de datas de desconto.</summary>
        public const int MaxDiscountDates = 3;

        /// <summary>Cria as condições.</summary>
        /// <param name="originalAmount">Valor original.</param>
        /// <param name="dueDate">Data de vencimento.</param>
        /// <param name="penalty">Multa, opcional.</param>
        /// <param name="interest">Juros, opcional.</param>
        /// <param name="abatement">Abatimento, opcional.</param>
        /// <param name="discount">Desconto, opcional; nas modalidades 1 e 2 o valor vem das datas.</param>
        /// <param name="discountDates">Datas do desconto das modalidades 1 e 2.</param>
        /// <param name="daysValidAfterDue">Dias em que a cobrança pode ser paga após o vencimento (padrão da API: 30).</param>
        public DueChargeTerms(
            decimal originalAmount,
            DateTime dueDate,
            ChargeComponent? penalty = null,
            ChargeComponent? interest = null,
            ChargeComponent? abatement = null,
            ChargeComponent? discount = null,
            IEnumerable<FixedDateDiscount>? discountDates = null,
            int daysValidAfterDue = 30)
        {
            OriginalAmount = originalAmount;
            DueDate = dueDate.Date;
            Penalty = penalty;
            Interest = interest;
            Abatement = abatement;
            Discount = discount;
            DiscountDates = (discountDates ?? Enumerable.Empty<FixedDateDiscount>()).ToList();
            DaysValidAfterDue = daysValidAfterDue;
        }

        /// <summary>Valor original.</summary>
        public decimal OriginalAmount { get; }

        /// <summary>Data de vencimento.</summary>
        public DateTime DueDate { get; }

        /// <summary>Multa.</summary>
        public ChargeComponent? Penalty { get; }

        /// <summary>Juros.</summary>
        public ChargeComponent? Interest { get; }

        /// <summary>Abatimento.</summary>
        public ChargeComponent? Abatement { get; }

        /// <summary>Desconto.</summary>
        public ChargeComponent? Discount { get; }

        /// <summary>Datas do desconto das modalidades 1 e 2.</summary>
        public IReadOnlyList<FixedDateDiscount> DiscountDates { get; }

        /// <summary>Dias em que a cobrança pode ser paga após o vencimento.</summary>
        public int DaysValidAfterDue { get; }

        /// <summary>Valida todas as condições, acumulando os erros.</summary>
        /// <returns>
        /// Sucesso com as condições; ou falhas <see cref="PixErrorCodes.DueChargeAmount"/>, <see cref="PixErrorCodes.DueChargeValidity"/>,
        /// <see cref="PixErrorCodes.DueChargePenalty"/>, <see cref="PixErrorCodes.DueChargeInterest"/>, <see cref="PixErrorCodes.DueChargeAbatement"/>
        /// e <see cref="PixErrorCodes.DueChargeDiscount"/>.
        /// </returns>
        /// <remarks>API Pix do Banco Central, recurso <c>cobv</c>.</remarks>
        public Result<DueChargeTerms> Validate()
        {
            var errors = new List<Error>();
            Check(errors, OriginalAmount > 0m, PixErrorCodes.DueChargeAmount, FinanceMessages.DueChargeAmountCreate);
            Check(errors, DaysValidAfterDue >= 0, PixErrorCodes.DueChargeValidity, FinanceMessages.DueChargeValidityCreate);
            Check(errors, Penalty is null || IsFixedOrPercent(Penalty.Modality, Penalty.Value, allowFull: true), PixErrorCodes.DueChargePenalty, FinanceMessages.DueChargePenaltyCreate);
            Check(errors, Interest is null || (Interest.Modality >= 1 && Interest.Modality <= 8 && Interest.Value > 0m), PixErrorCodes.DueChargeInterest, FinanceMessages.DueChargeInterestCreate);
            Check(errors, Abatement is null || IsFixedOrPercent(Abatement.Modality, Abatement.Value, allowFull: false), PixErrorCodes.DueChargeAbatement, FinanceMessages.DueChargeAbatementCreate);
            Check(errors, IsDiscountValid(), PixErrorCodes.DueChargeDiscount, FinanceMessages.DueChargeDiscountCreate);
            return errors.Count == 0 ? Result.Success(this) : Result.Failure<DueChargeTerms>(new ErrorCollection(errors));
        }

        private static void Check(List<Error> errors, bool valid, string code, string message)
        {
            if (!valid)
            {
                errors.Add(new Error(code, message));
            }
        }

        private bool IsFixedOrPercent(int modality, decimal value, bool allowFull) =>
            value > 0m && ((modality == FixedModality && value < OriginalAmount) || (modality == PercentModality && (allowFull ? value <= 100m : value < 100m)));

        private bool IsDiscountValid()
        {
            if (Discount is null)
            {
                return DiscountDates.Count == 0;
            }

            if (Discount.Modality == FixedModality || Discount.Modality == PercentModality)
            {
                return DiscountDates.Count > 0 && DiscountDates.Count <= MaxDiscountDates
                    && DiscountDates.Select(item => item.Date).Distinct().Count() == DiscountDates.Count
                    && DiscountDates.All(item => item.Date <= DueDate && IsFixedOrPercent(Discount.Modality, item.Value, allowFull: false));
            }

            return Discount.Modality >= 3 && Discount.Modality <= 6 && Discount.Value > 0m && DiscountDates.Count == 0;
        }
    }
}
