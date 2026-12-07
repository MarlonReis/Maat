using System;
using MaatLib.Finance.Pix;
using Xunit;

namespace MaatLib.Finance.Tests.Pix
{
    public class PixSchedulesTests
    {
        [Theory]
        [InlineData(19, 59, 20, false)]
        [InlineData(20, 0, 20, true)]
        [InlineData(21, 0, 22, false)]
        [InlineData(22, 0, 22, true)]
        [InlineData(5, 59, 20, true)]
        [InlineData(6, 0, 20, false)]
        [InlineData(0, 0, 22, true)]
        public void IsNight_Hora_ConfereJanela(int hour, int minute, int start, bool expected) =>
            Assert.Equal(expected, PixNightLimit.IsNight(new DateTime(2026, 3, 10, hour, minute, 0), start));

        [Theory]
        [InlineData(19)]
        [InlineData(21)]
        [InlineData(23)]
        public void IsNight_InicioInvalido_Lanca(int start) => Check.ThrowsOutOfRange("startHour", () => PixNightLimit.IsNight(DateTime.Today, start));

        [Fact]
        public void IsWithinLimit_Valor_SoLimitaANoite()
        {
            var night = new DateTime(2026, 3, 10, 21, 0, 0);
            var day = new DateTime(2026, 3, 10, 12, 0, 0);
            Assert.True(PixNightLimit.IsWithinLimit(1000m, night));
            Assert.False(PixNightLimit.IsWithinLimit(1000.01m, night));
            Assert.True(PixNightLimit.IsWithinLimit(5000m, day));
            Assert.True(PixNightLimit.IsWithinLimit(1000.01m, night, 2000m));
            Assert.True(PixNightLimit.IsWithinLimit(1000.01m, night, 1000m, 22));
            Assert.Equal(20, PixNightLimit.DefaultStartHour);
        }

        [Fact]
        public void MedDeadlines_Prazos_ContamDias()
        {
            Assert.Equal(new DateTime(2026, 3, 31), MedDeadlines.RequestDeadline(new DateTime(2026, 1, 10, 15, 0, 0)));
            Assert.Equal(new DateTime(2026, 9, 30), MedDeadlines.ContestationDeadline(new DateTime(2026, 8, 31, 23, 0, 0)));
            Assert.Equal(new DateTime(2026, 11, 20), MedDeadlines.ContestationDeadline(new DateTime(2026, 9, 1, 10, 0, 0)));
        }

        [Theory]
        [InlineData(11, false)]
        [InlineData(10, true)]
        [InlineData(2, true)]
        [InlineData(1, false)]
        public void IsInstructionInWindow_Antecedencia_DezADoisDias(int daysBefore, bool expected)
        {
            var due = new DateTime(2026, 3, 20);
            Assert.Equal(expected, PixAutomatic.IsInstructionInWindow(due.AddDays(-daysBefore).AddHours(23), due.AddHours(1)));
        }

        [Fact]
        public void IsSchedulable_Data_SoFutura()
        {
            var today = new DateTime(2026, 3, 10, 22, 0, 0);
            Assert.False(PixAutomatic.IsSchedulable(new DateTime(2026, 3, 10, 23, 0, 0), today));
            Assert.True(PixAutomatic.IsSchedulable(new DateTime(2026, 3, 11), today));
        }

        [Theory]
        [InlineData("SEMANAL", PixRecurrence.Weekly)]
        [InlineData("MENSAL", PixRecurrence.Monthly)]
        [InlineData("TRIMESTRAL", PixRecurrence.Quarterly)]
        [InlineData("SEMESTRAL", PixRecurrence.SemiAnnual)]
        [InlineData("ANUAL", PixRecurrence.Annual)]
        public void ParseRecurrence_Codigo_DevolvePeriodicidade(string code, PixRecurrence expected) => Assert.Equal(expected, PixAutomatic.ParseRecurrence(code).Value);

        [Fact]
        public void ParseRecurrence_Inexistente_DevolveErro()
        {
            Assert.Equal(new Error(PixErrorCodes.Recurrence, "O periodicidade do Pix Automático DIARIA não existe na tabela oficial."), Assert.Single(PixAutomatic.ParseRecurrence("DIARIA").Errors));
            Assert.Equal(PixErrorCodes.Recurrence, PixAutomatic.ParseRecurrence(null).Errors[0].Code);
        }
    }

    public class DueChargeTermsTests
    {
        private static readonly DateTime Due = new DateTime(2026, 5, 10);

        [Fact]
        public void Validate_CondicoesCompletas_DevolveSucesso()
        {
            var terms = new DueChargeTerms(
                150m,
                Due.AddHours(5),
                new ChargeComponent(DueChargeTerms.PercentModality, 100m),
                new ChargeComponent(8, 0.01m),
                new ChargeComponent(DueChargeTerms.FixedModality, 149.99m),
                new ChargeComponent(DueChargeTerms.FixedModality, 0m),
                new[] { new FixedDateDiscount(Due.AddDays(-2), 10m), new FixedDateDiscount(Due.AddDays(-1), 5m), new FixedDateDiscount(Due.AddHours(3), 1m) },
                0);
            Assert.Same(terms, terms.Validate().Value);
            Assert.Equal(Due, terms.DueDate);
            Assert.Equal(150m, terms.OriginalAmount);
            Assert.Equal(100m, terms.Penalty!.Value);
            Assert.Equal(8, terms.Interest!.Modality);
            Assert.Equal(149.99m, terms.Abatement!.Value);
            Assert.Equal(0m, terms.Discount!.Value);
            Assert.Equal(Due, terms.DiscountDates[2].Date);
            Assert.Equal(0, terms.DaysValidAfterDue);
            Assert.Equal(30, new DueChargeTerms(1m, Due).DaysValidAfterDue);
            Assert.Empty(new DueChargeTerms(1m, Due).DiscountDates);
            Assert.True(new DueChargeTerms(1m, Due).Validate().IsSuccess);
        }

        [Fact]
        public void Validate_TudoInvalido_AcumulaErros()
        {
            var terms = new DueChargeTerms(0m, Due, new ChargeComponent(3, 1m), new ChargeComponent(9, 1m), new ChargeComponent(3, 1m), new ChargeComponent(7, 1m), null, -1);
            var codes = new[]
            {
                PixErrorCodes.DueChargeAmount, PixErrorCodes.DueChargeValidity, PixErrorCodes.DueChargePenalty,
                PixErrorCodes.DueChargeInterest, PixErrorCodes.DueChargeAbatement, PixErrorCodes.DueChargeDiscount,
            };
            var errors = terms.Validate().Errors;
            Assert.Equal(codes, System.Linq.Enumerable.Select(errors, error => error.Code));
            Assert.Equal("O valor original da cobrança com vencimento deve ser positivo.", errors[0].Message);
            Assert.Equal("Os dias de validade após o vencimento não podem ser negativos.", errors[1].Message);
            Assert.Equal("A multa deve ter modalidade 1 (valor menor que o original) ou 2 (percentual até 100%).", errors[2].Message);
            Assert.Equal("Os juros devem ter modalidade de 1 a 8 e valor positivo.", errors[3].Message);
            Assert.Equal("O abatimento deve ter modalidade 1 (valor menor que o original) ou 2 (percentual abaixo de 100%).", errors[4].Message);
            Assert.Equal("O desconto deve ter modalidade 1 ou 2 com 1 a 3 datas distintas até o vencimento, ou modalidade de 3 a 6 com valor positivo e sem datas.", errors[5].Message);
            Assert.Null(errors[0].Field);
        }

        [Theory]
        [InlineData(1, 100, true)]
        [InlineData(1, 99.99, true)]
        [InlineData(1, 0, false)]
        [InlineData(2, 100, true)]
        [InlineData(2, 100.01, false)]
        [InlineData(2, 0, false)]
        [InlineData(0, 1, false)]
        public void Validate_Multa_ConfereModalidadeEValor(int modality, decimal value, bool valid) =>
            Assert.Equal(valid, Codes(new DueChargeTerms(100.01m, Due, penalty: new ChargeComponent(modality, value))).Length == 0);

        [Theory]
        [InlineData(1, 100, false)]
        [InlineData(1, 99.99, true)]
        [InlineData(2, 99.99, true)]
        [InlineData(2, 100, false)]
        public void Validate_Abatimento_ConferePercentualAbaixoDeCem(int modality, decimal value, bool valid) =>
            Assert.Equal(valid, Codes(new DueChargeTerms(100m, Due, abatement: new ChargeComponent(modality, value))).Length == 0);

        [Theory]
        [InlineData(0, 1, false)]
        [InlineData(1, 1, true)]
        [InlineData(8, 1, true)]
        [InlineData(9, 1, false)]
        [InlineData(1, 0, false)]
        public void Validate_Juros_ModalidadeDeUmAOito(int modality, decimal value, bool valid) =>
            Assert.Equal(valid, Codes(new DueChargeTerms(100m, Due, interest: new ChargeComponent(modality, value))).Length == 0);

        [Theory]
        [InlineData(2, 0, false)]
        [InlineData(3, 0, true)]
        [InlineData(6, 0, true)]
        [InlineData(7, 0, false)]
        [InlineData(3, 1, false)]
        public void Validate_DescontoPorAntecipacao_SemDatas(int modality, int dates, bool valid)
        {
            var list = new FixedDateDiscount[dates];
            for (var index = 0; index < dates; index++)
            {
                list[index] = new FixedDateDiscount(Due, 1m);
            }

            Assert.Equal(valid, Codes(new DueChargeTerms(100m, Due, discount: new ChargeComponent(modality, 1m), discountDates: list)).Length == 0);
            Assert.False(Codes(new DueChargeTerms(100m, Due, discount: new ChargeComponent(modality, 0m), discountDates: list)).Length == 0 && modality >= 3);
        }

        [Fact]
        public void Validate_DescontoAteData_ConfereDatas()
        {
            static bool Valid(int modality, params FixedDateDiscount[] dates) =>
                new DueChargeTerms(100m, Due, discount: new ChargeComponent(modality, 0m), discountDates: dates).Validate().IsSuccess;

            Assert.True(Valid(1, new FixedDateDiscount(Due, 99.99m)));
            Assert.False(Valid(1, new FixedDateDiscount(Due, 100m)));
            Assert.True(Valid(2, new FixedDateDiscount(Due, 99.99m)));
            Assert.False(Valid(2, new FixedDateDiscount(Due, 100m)));
            Assert.False(Valid(1, new FixedDateDiscount(Due, 0m)));
            Assert.False(Valid(1));
            Assert.False(Valid(1, new FixedDateDiscount(Due.AddDays(1), 1m)));
            Assert.False(Valid(1, new FixedDateDiscount(Due, 1m), new FixedDateDiscount(Due.AddHours(2), 1m)));
            Assert.True(Valid(1, new FixedDateDiscount(Due.AddDays(-3), 1m), new FixedDateDiscount(Due.AddDays(-2), 1m), new FixedDateDiscount(Due, 1m)));
            Assert.False(Valid(1, new FixedDateDiscount(Due.AddDays(-3), 1m), new FixedDateDiscount(Due.AddDays(-2), 1m), new FixedDateDiscount(Due.AddDays(-1), 1m), new FixedDateDiscount(Due, 1m)));
            Assert.False(new DueChargeTerms(100m, Due, discountDates: new[] { new FixedDateDiscount(Due, 1m) }).Validate().IsSuccess);
        }

        private static string[] Codes(DueChargeTerms terms) => terms.Validate().Match(_ => new string[0], errors => System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(errors, error => error.Code)));
    }
}
