using System;
using System.Collections.Generic;
using MaatLib.Finance.Cmn;
using Xunit;

namespace MaatLib.Finance.Tests.Cmn
{
    public class EffectiveCostTests
    {
        private static readonly DateTime Release = new DateTime(2026, 1, 1);

        private static readonly CashFlow[] OneYear = { new CashFlow(new DateTime(2027, 1, 1), 1100m) };

        [Fact]
        public void PresentValue_UmAno_DescontaPelaTaxaAnual()
        {
            Assert.Equal(1000m, Math.Round(EffectiveCost.PresentValue(10m, Release, OneYear), 6));
            Assert.Equal(1100m, Math.Round(EffectiveCost.PresentValue(0m, Release, OneYear), 6));
            Assert.Equal(1000m, Math.Round(EffectiveCost.PresentValue(10m, new DateTime(2026, 1, 1, 15, 0, 0), OneYear), 6));
            Assert.Equal(0m, EffectiveCost.PresentValue(10m, Release, Array.Empty<CashFlow>()));
            Check.ThrowsNull("flows", () => EffectiveCost.PresentValue(1m, Release, null!));
        }

        [Fact]
        public void PresentValue_MeioAno_UsaDias365()
        {
            var flows = new[] { new CashFlow(Release.AddDays(365), 550m), new CashFlow(Release.AddDays(730), 605m) };
            Assert.Equal(1000m, Math.Round(EffectiveCost.PresentValue(10m, Release, flows), 6));
        }

        [Theory]
        [InlineData(10)]
        [InlineData(10.004)]
        [InlineData(9.996)]
        public void Check_CetDentroDoArredondamento_DevolveSucesso(decimal cet) => Assert.Equal(cet, EffectiveCost.Check(cet, 1000m, Release, OneYear).Value);

        [Fact]
        public void Check_LimitesExatos_SaoAceitos()
        {
            var atHigher = EffectiveCost.PresentValue(10.005m, Release, OneYear);
            var atLower = EffectiveCost.PresentValue(9.995m, Release, OneYear);
            Assert.True(EffectiveCost.Check(10m, atHigher, Release, OneYear).IsSuccess);
            Assert.True(EffectiveCost.Check(10m, atLower, Release, OneYear).IsSuccess);
            Assert.True(EffectiveCost.Check(10m, atHigher - 0.0000001m, Release, OneYear).IsFailure);
            Assert.True(EffectiveCost.Check(10m, atLower + 0.0000001m, Release, OneYear).IsFailure);
        }

        [Theory]
        [InlineData(10.01)]
        [InlineData(9.99)]
        public void Check_CetForaDoArredondamento_DevolveDivergencia(decimal cet) =>
            Assert.Equal(new Error(BankErrorCodes.CetMismatch, $"O CET {cet.ToString(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"))}% a.a. não corresponde ao valor liberado e às parcelas."), Assert.Single(EffectiveCost.Check(cet, 1000m, Release, OneYear).Errors));

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Check_CetNaoPositivo_DevolveAusente(decimal cet) =>
            Assert.Equal(new Error(BankErrorCodes.CetMissing, $"O CET {cet} deve ser informado com valor positivo."), Assert.Single(EffectiveCost.Check(cet, 1000m, Release, OneYear).Errors));

        [Fact]
        public void Check_FluxosInvalidos_DevolveErroDeFluxo()
        {
            var message = "O valor liberado deve ser positivo e as parcelas precisam ter valor positivo e data depois da liberação.";
            var expected = new Error(BankErrorCodes.CetFlows, message);
            Assert.Equal(expected, Assert.Single(EffectiveCost.Check(10m, 0m, Release, OneYear).Errors));
            Assert.Equal(expected, Assert.Single(EffectiveCost.Check(10m, 1000m, Release, Array.Empty<CashFlow>()).Errors));
            Assert.Equal(expected, Assert.Single(EffectiveCost.Check(10m, 1000m, Release, new[] { new CashFlow(Release, 1100m) }).Errors));
            Assert.Equal(expected, Assert.Single(EffectiveCost.Check(10m, 1000m, Release, new[] { new CashFlow(Release.AddDays(365), 0m) }).Errors));
            Assert.True(EffectiveCost.Check(10m, 0.01m, Release, OneYear).IsFailure);
            Assert.True(EffectiveCost.Check(10m, 1000m, Release, new[] { new CashFlow(Release.AddDays(1), 0.01m) }).IsFailure);
            Assert.True(EffectiveCost.Check(10m, 1000m, Release.AddHours(10), OneYear).IsSuccess);
            Check.ThrowsNull("flows", () => EffectiveCost.Check(1m, 1m, Release, null!));
        }

        [Fact]
        public void Check_FluxosPreguicosos_EnumeraUmaVez()
        {
            var calls = 0;
            IEnumerable<CashFlow> Flows()
            {
                calls++;
                yield return OneYear[0];
            }

            Assert.True(EffectiveCost.Check(10m, 1000m, Release, Flows()).IsSuccess);
            Assert.Equal(1, calls);
        }

        [Fact]
        public void CashFlow_Igualdade_PorDataEValor()
        {
            var first = new CashFlow(new DateTime(2026, 2, 1, 10, 0, 0), 10m);
            var second = new CashFlow(new DateTime(2026, 2, 1), 10m);
            Assert.Equal(new DateTime(2026, 2, 1), first.Date);
            Assert.Equal(10m, first.Amount);
            Assert.True(first == second);
            Assert.False(first != second);
            Assert.True(first != new CashFlow(second.Date, 11m));
            Assert.True(first != new CashFlow(second.Date.AddDays(1), 10m));
            Assert.True(first.Equals((object)second));
            Assert.False(first.Equals((object)"x"));
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
        }
    }

    public class CreditLimitsTests
    {
        [Theory]
        [InlineData(-0.01, false)]
        [InlineData(0, true)]
        [InlineData(8, true)]
        [InlineData(8.01, false)]
        public void IsOverdraftRateAllowed_Taxa_ConfereTeto(decimal rate, bool expected) => Assert.Equal(expected, CreditLimits.IsOverdraftRateAllowed(rate));

        [Theory]
        [InlineData(-0.01, 1000, false)]
        [InlineData(0, 1000, true)]
        [InlineData(1000, 1000, true)]
        [InlineData(1000.01, 1000, false)]
        public void IsRevolvingChargeAllowed_Encargos_ConfereCemPorCento(decimal charges, decimal principal, bool expected) =>
            Assert.Equal(expected, CreditLimits.IsRevolvingChargeAllowed(charges, principal));
    }

    public class CreditStagesTests
    {
        [Theory]
        [InlineData(-5, CreditStage.Stage1)]
        [InlineData(30, CreditStage.Stage1)]
        [InlineData(31, CreditStage.Stage2)]
        [InlineData(90, CreditStage.Stage2)]
        [InlineData(91, CreditStage.Stage3)]
        public void MinimumFor_Atraso_DevolveEstagio(int days, CreditStage expected) => Assert.Equal(expected, CreditStages.MinimumFor(days));

        [Theory]
        [InlineData(CreditStage.Stage1, 31, false)]
        [InlineData(CreditStage.Stage2, 31, true)]
        [InlineData(CreditStage.Stage3, 31, true)]
        [InlineData(CreditStage.Stage3, 0, true)]
        [InlineData((CreditStage)3, 0, false)]
        public void IsAdequate_Estagio_NaoPodeSerMelhor(CreditStage stage, int days, bool expected) => Assert.Equal(expected, CreditStages.IsAdequate(stage, days));

        [Theory]
        [InlineData(-0.01, 100, false)]
        [InlineData(0, 100, true)]
        [InlineData(100, 100, true)]
        [InlineData(100.01, 100, false)]
        public void IsExpectedLossValid_Perda_EntreZeroEExposicao(decimal loss, decimal exposure, bool expected) =>
            Assert.Equal(expected, CreditStages.IsExpectedLossValid(loss, exposure));
    }

    public class ConsignedMarginTests
    {
        [Theory]
        [InlineData(ConsignedRegime.Inss, ConsignedProduct.Loan, 35)]
        [InlineData(ConsignedRegime.Inss, ConsignedProduct.CreditCard, 5)]
        [InlineData(ConsignedRegime.Inss, ConsignedProduct.BenefitCard, 5)]
        [InlineData(ConsignedRegime.PrivateEmployee, ConsignedProduct.Loan, 35)]
        [InlineData(ConsignedRegime.PrivateEmployee, ConsignedProduct.CreditCard, 5)]
        [InlineData(ConsignedRegime.PrivateEmployee, ConsignedProduct.BenefitCard, 0)]
        [InlineData(ConsignedRegime.FederalServant, ConsignedProduct.Loan, 35)]
        [InlineData(ConsignedRegime.FederalServant, ConsignedProduct.CreditCard, 5)]
        [InlineData(ConsignedRegime.FederalServant, ConsignedProduct.BenefitCard, 5)]
        public void Percent_RegimeEProduto_DevolvePercentual(ConsignedRegime regime, ConsignedProduct product, decimal expected) =>
            Assert.Equal(expected, ConsignedMargin.Percent(regime, product));

        [Fact]
        public void Available_Renda_ArredondaCentavos()
        {
            Assert.Equal(1050m, ConsignedMargin.Available(3000m, ConsignedRegime.Inss, ConsignedProduct.Loan).Value);
            Assert.Equal(0.35m, ConsignedMargin.Available(1m, ConsignedRegime.Inss, ConsignedProduct.Loan).Value);
            Assert.Equal(0.18m, ConsignedMargin.Available(0.5m, ConsignedRegime.Inss, ConsignedProduct.Loan).Value);
            Assert.Equal(0m, ConsignedMargin.Available(0m, ConsignedRegime.Inss, ConsignedProduct.Loan).Value);
            Assert.Equal(new Error(BankErrorCodes.ConsignedIncome, "O valor -0,01 de renda líquida não é aceito."), Assert.Single(ConsignedMargin.Available(-0.01m, ConsignedRegime.Inss, ConsignedProduct.Loan).Errors));
        }

        [Theory]
        [InlineData(-1, 0, "regime")]
        [InlineData(3, 0, "regime")]
        [InlineData(0, -1, "product")]
        [InlineData(0, 3, "product")]
        public void Percent_ValorIndefinido_Lanca(int regime, int product, string parameter)
        {
            Check.ThrowsOutOfRange(parameter, () => ConsignedMargin.Percent((ConsignedRegime)regime, (ConsignedProduct)product));
            Check.ThrowsOutOfRange(parameter, () => ConsignedMargin.Available(1m, (ConsignedRegime)regime, (ConsignedProduct)product));
        }
    }

    public class BankingCorrespondentTests
    {
        [Fact]
        public void Create_CnpjECompeValidos_DevolveCorrespondente()
        {
            var correspondent = BankingCorrespondent.Create("11.222.333/0001-81", "237").Value;
            Assert.Equal("11222333000181", correspondent.Cnpj.Value);
            Assert.Equal("237", correspondent.Institution.Value);
        }

        [Fact]
        public void Create_Invalidos_AcumulaErros()
        {
            var errors = BankingCorrespondent.Create("11.222.333/0001-80", "999").Errors;
            Assert.Equal(2, errors.Count);
            Assert.Equal(BankErrorCodes.CompeNotFound, errors[1].Code);
        }

        [Theory]
        [InlineData(0, true)]
        [InlineData(0.01, false)]
        [InlineData(-0.01, false)]
        public void IsFeeAllowed_Tarifa_SoZero(decimal fee, bool expected) => Assert.Equal(expected, BankingCorrespondent.IsFeeAllowed(fee));
    }
}
