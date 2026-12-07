using System;
using MaatLib.Finance.Cmn;
using Xunit;

namespace MaatLib.Finance.Tests.Extensions
{
    public class CmnRulesTests
    {
        private static readonly DateTime Release = new DateTime(2026, 1, 1);

        private static readonly CashFlow[] OneYear = { new CashFlow(new DateTime(2027, 1, 1), 1100m) };

        [Fact]
        public void ConsistentCet_Cet_ValidaCodigoMensagemECampo()
        {
            Check.Valid(10m, b => b.ConsistentCet(_ => 1000m, _ => Release, _ => OneYear));
            Check.Invalid(10m, b => b.ConsistentCet(_ => 1000m, _ => Release, _ => null), BankErrorCodes.Cet);
            Check.Overloads(
                11m,
                BankErrorCodes.Cet,
                "O campo Value deve ser o CET anual coerente com o valor liberado e as parcelas.",
                (b, m, c) => b.ConsistentCet(_ => 1000m, _ => Release, _ => OneYear, m, c),
                (b, m, c) => b.ConsistentCet(_ => 1000m, _ => Release, _ => OneYear, m, c));
            Check.ThrowsNull("financedAmount", () => Amount().ConsistentCet(null!, _ => Release, _ => OneYear));
            Check.ThrowsNull("releaseDate", () => Amount().ConsistentCet(_ => 1m, null!, _ => OneYear));
            Check.ThrowsNull("flows", () => Amount().ConsistentCet(_ => 1m, _ => Release, null!));
            Check.ThrowsNull("financedAmount", () => Amount().ConsistentCet(null!, _ => Release, _ => OneYear, _ => "m"));
        }

        [Fact]
        public void OverdraftRate_Taxa_ValidaCodigoMensagemECampo()
        {
            Check.Valid(8m, b => b.OverdraftRate());
            Check.Valid(0m, b => b.OverdraftRate());
            Check.Invalid(-0.01m, b => b.OverdraftRate(), BankErrorCodes.OverdraftRate);
            Check.Overloads(8.01m, BankErrorCodes.OverdraftRate, "O campo Value deve ficar entre 0% e 8% ao mês nos juros do cheque especial.", (b, m, c) => b.OverdraftRate(m, c), (b, m, c) => b.OverdraftRate(m, c));
        }

        [Fact]
        public void RevolvingCharges_Encargos_ValidaCodigoMensagemECampo()
        {
            Check.Valid(1000m, b => b.RevolvingCharges(x => x.Other), 1000m);
            Check.Overloads(
                1000.01m,
                BankErrorCodes.RevolvingCharges,
                "O campo Value não pode passar de 100% do valor original da dívida (1000).",
                (b, m, c) => b.RevolvingCharges(x => x.Other, m, c),
                (b, m, c) => b.RevolvingCharges(x => x.Other, m, c),
                1000m);
            Check.ThrowsNull("principal", () => Amount().RevolvingCharges(null!));
            Check.ThrowsNull("principal", () => Amount().RevolvingCharges(null!, _ => "m"));
        }

        [Fact]
        public void CreditStage_Estagio_ValidaCodigoMensagemECampo()
        {
            Check.Valid(CreditStage.Stage2, b => b.CreditStage(_ => 31));
            Check.Valid(CreditStage.Stage3, b => b.CreditStage(_ => 0));
            Check.Overloads(
                CreditStage.Stage2,
                BankErrorCodes.CreditStage,
                "O campo Value deve ser no mínimo o estágio 3 pelo atraso.",
                (b, m, c) => b.CreditStage(_ => 91, m, c),
                (b, m, c) => b.CreditStage(_ => 91, m, c));
            Check.ThrowsNull("daysOverdue", () => Maat.For(new Box<CreditStage>(CreditStage.Stage1)).Field(x => x.Value).CreditStage(null!));
            Check.ThrowsNull("daysOverdue", () => Maat.For(new Box<CreditStage>(CreditStage.Stage1)).Field(x => x.Value).CreditStage(null!, _ => "m"));
        }

        [Fact]
        public void ExpectedLoss_Perda_ValidaCodigoMensagemECampo()
        {
            Check.Valid(500m, b => b.ExpectedLoss(x => x.Other), 500m);
            Check.Invalid(-1m, b => b.ExpectedLoss(_ => 500m), BankErrorCodes.ExpectedLoss);
            Check.Overloads(
                500.01m,
                BankErrorCodes.ExpectedLoss,
                "O campo Value deve ficar entre zero e a exposição (500).",
                (b, m, c) => b.ExpectedLoss(x => x.Other, m, c),
                (b, m, c) => b.ExpectedLoss(x => x.Other, m, c),
                500m);
            Check.ThrowsNull("exposure", () => Amount().ExpectedLoss(null!));
            Check.ThrowsNull("exposure", () => Amount().ExpectedLoss(null!, _ => "m"));
        }

        [Fact]
        public void WithinConsignedMargin_Parcela_ValidaCodigoMensagemECampo()
        {
            Check.Valid(350m, b => b.WithinConsignedMargin(x => x.Other, ConsignedRegime.Inss, ConsignedProduct.Loan), 1000m);
            Check.Valid(50m, b => b.WithinConsignedMargin(x => x.Other, ConsignedRegime.Inss, ConsignedProduct.BenefitCard), 1000m);
            Check.Invalid(0m, b => b.WithinConsignedMargin(_ => -1m, ConsignedRegime.Inss, ConsignedProduct.Loan), BankErrorCodes.ConsignedMargin);
            Check.Overloads(
                350.01m,
                BankErrorCodes.ConsignedMargin,
                "O campo Value não pode passar da margem consignável (350).",
                (b, m, c) => b.WithinConsignedMargin(x => x.Other, ConsignedRegime.Inss, ConsignedProduct.Loan, m, c),
                (b, m, c) => b.WithinConsignedMargin(x => x.Other, ConsignedRegime.Inss, ConsignedProduct.Loan, m, c),
                1000m);
            Check.ThrowsNull("netIncome", () => Amount().WithinConsignedMargin(null!, ConsignedRegime.Inss, ConsignedProduct.Loan));
            Check.ThrowsNull("netIncome", () => Amount().WithinConsignedMargin(null!, ConsignedRegime.Inss, ConsignedProduct.Loan, _ => "m"));
            Check.ThrowsOutOfRange("regime", () => Amount().WithinConsignedMargin(_ => 1m, (ConsignedRegime)9, ConsignedProduct.Loan));
            Check.ThrowsOutOfRange("product", () => Amount().WithinConsignedMargin(_ => 1m, ConsignedRegime.Inss, (ConsignedProduct)9, _ => "m"));
        }

        [Fact]
        public void CorrespondentFee_Tarifa_ValidaCodigoMensagemECampo()
        {
            Check.Valid(0m, b => b.CorrespondentFee());
            Check.Overloads(0.01m, BankErrorCodes.CorrespondentFee, "O campo Value deve ser zero: o correspondente não pode cobrar tarifa por conta própria.", (b, m, c) => b.CorrespondentFee(m, c), (b, m, c) => b.CorrespondentFee(m, c));
        }

        private static IRuleBuilder<Box<decimal>, decimal> Amount() => Maat.For(new Box<decimal>(1m)).Field(x => x.Value);
    }
}
