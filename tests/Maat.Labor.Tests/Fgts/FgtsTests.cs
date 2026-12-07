using System;
using MaatLib.Brazil;
using MaatLib.Labor.ESocial;
using MaatLib.Labor.Fgts;
using Xunit;

namespace MaatLib.Labor.Tests.Fgts
{
    public class FgtsTests
    {
        private static WorkerCategory Category(string code) => WorkerCategory.Create(code).Value;

        [Theory]
        [InlineData("101", 8)]
        [InlineData("105", 8)]
        [InlineData("103", 2)]
        [InlineData("104", 11.2)]
        public void RateFor_Categoria_DevolveAAliquota(string category, decimal rate) => Assert.Equal(rate, FgtsCalculator.RateFor(Category(category)));

        [Theory]
        [InlineData("101", 1000, 80)]
        [InlineData("103", 1000, 20)]
        [InlineData("104", 1000, 112)]
        [InlineData("101", 1234.56, 98.76)]
        [InlineData("101", 0, 0)]
        public void Deposit_Base_AplicaAAliquotaDaCategoria(string category, decimal fgtsBase, decimal expected) =>
            Assert.Equal(expected, FgtsCalculator.Deposit(fgtsBase, Category(category)).Value);

        [Fact]
        public void Deposit_BaseNegativa_Falha() =>
            Assert.Equal(new Error(FgtsErrorCodes.Amount, "O valor -1 informado em base do FGTS está fora do intervalo aceito."), Assert.Single(FgtsCalculator.Deposit(-1m, Category("101")).Errors));

        [Fact]
        public void Deposit_CategoriaNula_Lanca()
        {
            Check.ThrowsNull("category", () => FgtsCalculator.RateFor(null!));
            Check.ThrowsNull("category", () => FgtsCalculator.Deposit(1m, null!));
        }

        [Theory]
        [InlineData(FgtsTerminationType.NoFine, 0)]
        [InlineData(FgtsTerminationType.WithoutCause, 40)]
        [InlineData(FgtsTerminationType.Indirect, 40)]
        [InlineData(FgtsTerminationType.ReciprocalFault, 20)]
        [InlineData(FgtsTerminationType.ForceMajeure, 20)]
        [InlineData(FgtsTerminationType.Agreement, 20)]
        [InlineData((FgtsTerminationType)99, 0)]
        public void FineRate_Tipo_DevolveAMulta(FgtsTerminationType type, decimal rate) => Assert.Equal(rate, FgtsCalculator.FineRate(type));

        [Theory]
        [InlineData(10000, FgtsTerminationType.WithoutCause, 4000)]
        [InlineData(10000, FgtsTerminationType.Agreement, 2000)]
        [InlineData(10000, FgtsTerminationType.NoFine, 0)]
        [InlineData(0, FgtsTerminationType.WithoutCause, 0)]
        public void TerminationFine_Saldo_Calcula(decimal balance, FgtsTerminationType type, decimal expected) =>
            Assert.Equal(expected, FgtsCalculator.TerminationFine(balance, type).Value);

        [Fact]
        public void TerminationFine_SaldoNegativo_Falha() =>
            Assert.Equal(new Error(FgtsErrorCodes.Amount, "O valor -0,01 informado em saldo do FGTS está fora do intervalo aceito."), Assert.Single(FgtsCalculator.TerminationFine(-0.01m, FgtsTerminationType.WithoutCause).Errors));

        [Theory]
        [InlineData("2024-02-29", "2024-03-07")]
        [InlineData("2024-03-01", "2024-04-19")]
        [InlineData("2026-01-31", "2026-02-20")]
        [InlineData("2026-10-15", "2026-11-19")]
        [InlineData("2026-11-01", "2026-12-18")]
        [InlineData("2023-08-10", "2023-09-06")]
        public void For_Competencia_DevolveOVencimentoEmDiaUtil(string competence, string due) =>
            Assert.Equal(DateTime.Parse(due, System.Globalization.CultureInfo.InvariantCulture), FgtsDueDate.For(DateTime.Parse(competence, System.Globalization.CultureInfo.InvariantCulture)));

        [Fact]
        public void For_CalendarioSemFeriados_SoRecuaOFimDeSemana()
        {
            var calendar = new BusinessCalendar(Array.Empty<IHolidayProvider>());

            Assert.Equal(new DateTime(2026, 11, 20), FgtsDueDate.For(new DateTime(2026, 10, 1), calendar));
            Assert.Equal(new DateTime(2024, 3, 1), FgtsDueDate.FgtsDigitalStart);
            Check.ThrowsNull("calendar", () => FgtsDueDate.For(new DateTime(2026, 10, 1), null!));
        }

        [Theory]
        [InlineData("00", true)]
        [InlineData("11", true)]
        [InlineData("12", true)]
        [InlineData("21", true)]
        [InlineData("31", true)]
        [InlineData("91", true)]
        [InlineData("92", true)]
        [InlineData("93", true)]
        [InlineData("13", false)]
        [InlineData("1", false)]
        [InlineData(null, false)]
        public void IsValid_Codigo_ConfereOsCodigosDoLeiaute(string? code, bool expected) => Assert.Equal(expected, FgtsIncidence.IsValid(code));

        [Theory]
        [InlineData("11", "1000", true)]
        [InlineData("00", "1000", true)]
        [InlineData("21", "1000", true)]
        [InlineData("91", "1000", true)]
        [InlineData("12", "5001", true)]
        [InlineData("92", "5001", true)]
        [InlineData("12", "6001", true)]
        [InlineData("92", "6001", true)]
        [InlineData("00", "5001", true)]
        [InlineData("31", "9253", true)]
        [InlineData("12", "1000", false)]
        [InlineData("92", "6002", false)]
        [InlineData("11", "5001", false)]
        [InlineData("93", "5001", false)]
        [InlineData("11", "9253", false)]
        [InlineData("00", "9253", false)]
        [InlineData("31", "1000", false)]
        [InlineData("13", "1000", false)]
        [InlineData("11", null, false)]
        [InlineData("11", "100", false)]
        [InlineData("11", "10A0", false)]
        public void IsCompatible_CodigoENatureza_ConfereAsRegrasDoLeiaute(string code, string? nature, bool expected) =>
            Assert.Equal(expected, FgtsIncidence.IsCompatible(code, nature));
    }
}
