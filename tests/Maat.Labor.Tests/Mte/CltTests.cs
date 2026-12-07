using System;
using MaatLib.Labor.Mte;
using Xunit;

namespace MaatLib.Labor.Tests.Mte
{
    public class CltTests
    {
        [Fact]
        public void Cbo_CodigoDaTabela_TrazTituloEFamilia()
        {
            var cbo = Cbo.Create("2124-05").Value;

            Assert.Equal("212405", cbo.Value);
            Assert.Equal("Analista de desenvolvimento de sistemas", cbo.Title);
            Assert.Equal("2124", cbo.Family);
            Assert.Equal("2124-05", cbo.Format());
            Assert.Equal("212405", cbo.ToString());
            Assert.True(Cbo.IsValid("411010"));
        }

        [Theory]
        [InlineData("21240", "MAAT.CBO.FORMAT", "O código CBO 21240 não está no formato esperado (6 dígitos).")]
        [InlineData("2124A5", "MAAT.CBO.FORMAT", "O código CBO 2124A5 não está no formato esperado (6 dígitos).")]
        [InlineData("999999", "MAAT.CBO.NOT_FOUND", "O código CBO 999999 não existe na tabela oficial.")]
        public void Cbo_CodigoInvalido_Falha(string text, string code, string message)
        {
            Assert.Equal(new Error(code, message), Assert.Single(Cbo.Create(text).Errors));
            Assert.False(Cbo.IsValid(text));
        }

        [Fact]
        public void Cbo_TabelasNulas_Lanca() => Check.ThrowsNull("tables", () => Cbo.Create("212405", null!));

        [Theory]
        [InlineData(true, "2027-03-10")]
        [InlineData(false, "2028-03-10")]
        public void PeriodicExamDue_Risco_DevolveOVencimento(bool exposed, string due) =>
            Assert.Equal(DateTime.Parse(due, System.Globalization.CultureInfo.InvariantCulture), OccupationalHealth.PeriodicExamDue(new DateTime(2026, 3, 10, 14, 0, 0), exposed));

        [Theory]
        [InlineData(30, true)]
        [InlineData(29, false)]
        public void RequiresReturnToWorkExam_Dias_ExigeAPartirDe30(int days, bool expected) =>
            Assert.Equal(expected, OccupationalHealth.RequiresReturnToWorkExam(days));

        [Fact]
        public void DismissalExamDue_FimDoContrato_SomaDezDias()
        {
            Assert.Equal(new DateTime(2026, 3, 20), OccupationalHealth.DismissalExamDue(new DateTime(2026, 3, 10, 15, 0, 0)));
            Assert.Equal(30, OccupationalHealth.ReturnToWorkLeaveDays);
            Assert.Equal(10, OccupationalHealth.DismissalExamDays);
        }

        [Theory]
        [InlineData("2026-05-16 23:00", 2, true)]
        [InlineData("2026-05-17", 2, false)]
        [InlineData("2026-05-16", 1, true)]
        [InlineData("2026-04-01", 3, true)]
        [InlineData("2026-04-02", 3, false)]
        [InlineData("2026-04-11", 2, true)]
        [InlineData("2026-04-11", 4, false)]
        public void DismissalExamWaived_UltimoExame_DispensaPeloGrauDeRisco(string end, int degree, bool expected) =>
            Assert.Equal(expected, OccupationalHealth.DismissalExamWaived(new DateTime(2026, 1, 1, 10, 0, 0), DateTime.Parse(end, System.Globalization.CultureInfo.InvariantCulture), degree));

        [Theory]
        [InlineData(true, "2029-03-10")]
        [InlineData(false, "2028-03-10")]
        public void RiskProgramReviewDue_Certificacao_DevolveARevisao(bool certified, string due) =>
            Assert.Equal(DateTime.Parse(due, System.Globalization.CultureInfo.InvariantCulture), OccupationalHealth.RiskProgramReviewDue(new DateTime(2026, 3, 10, 9, 0, 0), certified));

        [Theory]
        [InlineData(100, 5, 15)]
        [InlineData(101, 6, 15)]
        [InlineData(19, 1, 2)]
        [InlineData(20, 1, 3)]
        [InlineData(10, 1, 1)]
        [InlineData(1, 1, 1)]
        [InlineData(0, 0, 0)]
        [InlineData(-5, 0, 0)]
        public void Apprentices_Empregados_CalculaACota(int employees, int minimum, int maximum)
        {
            Assert.Equal(minimum, Quotas.MinimumApprentices(employees));
            Assert.Equal(maximum, Quotas.MaximumApprentices(employees));
        }

        [Theory]
        [InlineData(99, 0)]
        [InlineData(100, 2)]
        [InlineData(151, 4)]
        [InlineData(200, 4)]
        [InlineData(201, 7)]
        [InlineData(500, 15)]
        [InlineData(501, 21)]
        [InlineData(1000, 40)]
        [InlineData(1001, 51)]
        public void RequiredDisabledEmployees_Empregados_CalculaACota(int employees, int expected) =>
            Assert.Equal(expected, Quotas.RequiredDisabledEmployees(employees));

        [Theory]
        [InlineData(0, 30)]
        [InlineData(5, 30)]
        [InlineData(6, 24)]
        [InlineData(14, 24)]
        [InlineData(15, 18)]
        [InlineData(23, 18)]
        [InlineData(24, 12)]
        [InlineData(32, 12)]
        [InlineData(33, 0)]
        public void EntitledDays_Faltas_AplicaOArt130(int absences, int days) => Assert.Equal(days, Vacation.EntitledDays(absences));

        [Theory]
        [InlineData(3000, 30, 4000)]
        [InlineData(3000, 10, 1333.33)]
        [InlineData(3000, 1, 133.33)]
        [InlineData(0, 30, 0)]
        public void Pay_Dias_SomaOTercoConstitucional(decimal salary, int days, decimal expected) => Assert.Equal(expected, Vacation.Pay(salary, days).Value);

        [Theory]
        [InlineData(-1, 30, "O valor -1 informado em salário está fora do intervalo aceito.")]
        [InlineData(3000, 0, "O valor 0 informado em dias de férias está fora do intervalo aceito.")]
        [InlineData(3000, 31, "O valor 31 informado em dias de férias está fora do intervalo aceito.")]
        public void Pay_ValorInvalido_Falha(decimal salary, int days, string message) =>
            Assert.Equal(new Error(CltErrorCodes.Amount, message), Assert.Single(Vacation.Pay(salary, days).Errors));

        [Theory]
        [InlineData(true, 30)]
        [InlineData(true, 14, 10, 6)]
        [InlineData(true, 5, 14, 5)]
        [InlineData(false, 14, 5, 5, 6)]
        [InlineData(false, 13, 10, 7)]
        [InlineData(false, 20, 4, 6)]
        [InlineData(false)]
        public void IsValidSplit_Periodos_ConfereOArt134(bool expected, params int[] periods) =>
            Assert.Equal(expected, Vacation.IsValidSplit(Check.Lazy(periods)));

        [Fact]
        public void IsValidSplit_Nulo_Lanca() => Check.ThrowsNull("periods", () => Vacation.IsValidSplit(null!));

        [Theory]
        [InlineData("2020-01-01", null, 12)]
        [InlineData("2026-03-17", null, 10)]
        [InlineData("2026-03-18", null, 9)]
        [InlineData("2020-01-01", "2026-06-15", 6)]
        [InlineData("2020-01-01", "2026-06-14", 5)]
        [InlineData("2027-01-01", null, 0)]
        [InlineData("2020-01-01", "2025-12-31", 0)]
        [InlineData("2026-02-14 10:00", "2026-02-28 08:00", 1)]
        public void Months_Contrato_ContaOsAvos(string admission, string? termination, int expected) =>
            Assert.Equal(expected, ThirteenthSalary.Months(
                2026,
                DateTime.Parse(admission, System.Globalization.CultureInfo.InvariantCulture),
                termination is null ? (DateTime?)null : DateTime.Parse(termination, System.Globalization.CultureInfo.InvariantCulture)));

        [Theory]
        [InlineData(1200, 12, 1200)]
        [InlineData(1200, 7, 700)]
        [InlineData(1000, 7, 583.33)]
        [InlineData(1000, 0, 0)]
        [InlineData(0, 12, 0)]
        public void Amount_Avos_Calcula(decimal salary, int months, decimal expected) => Assert.Equal(expected, ThirteenthSalary.Amount(salary, months).Value);

        [Theory]
        [InlineData(-1, 12, "O valor -1 informado em remuneração está fora do intervalo aceito.")]
        [InlineData(1000, -1, "O valor -1 informado em avos do 13º está fora do intervalo aceito.")]
        [InlineData(1000, 13, "O valor 13 informado em avos do 13º está fora do intervalo aceito.")]
        public void Amount_ValorInvalido_Falha(decimal salary, int months, string message) =>
            Assert.Equal(new Error(CltErrorCodes.Amount, message), Assert.Single(ThirteenthSalary.Amount(salary, months).Errors));

        [Fact]
        public void Installments_Ano_DevolveOsPrazosDaLei4749()
        {
            Assert.Equal(new DateTime(2026, 11, 30), ThirteenthSalary.FirstInstallmentDue(2026));
            Assert.Equal(new DateTime(2026, 12, 20), ThirteenthSalary.SecondInstallmentDue(2026));
        }
    }
}
