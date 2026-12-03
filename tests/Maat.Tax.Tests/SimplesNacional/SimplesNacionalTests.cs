using System;
using MaatLib.Brazil;
using MaatLib.Tax.SimplesNacional;
using Xunit;

namespace MaatLib.Tax.Tests.SimplesNacional
{
    public class SimplesNacionalCalculatorTests
    {
        private static readonly DateTime Period = new DateTime(2026, 11, 1);

        private static readonly SimplesNacionalCalculator Calculator = new SimplesNacionalCalculator();

        [Theory]
        [InlineData(SimplesNacionalAnnex.I, 0, 4)]
        [InlineData(SimplesNacionalAnnex.I, 100000, 4)]
        [InlineData(SimplesNacionalAnnex.I, 180000, 4)]
        [InlineData(SimplesNacionalAnnex.I, 180000.01, 4)]
        [InlineData(SimplesNacionalAnnex.I, 300000, 5.32)]
        [InlineData(SimplesNacionalAnnex.I, 1000000, 8.45)]
        [InlineData(SimplesNacionalAnnex.I, 3600000, 11.875)]
        [InlineData(SimplesNacionalAnnex.I, 3600000.01, 8.5)]
        [InlineData(SimplesNacionalAnnex.I, 4800000, 11.125)]
        [InlineData(SimplesNacionalAnnex.II, 180000, 4.5)]
        [InlineData(SimplesNacionalAnnex.II, 3600000, 12.325)]
        [InlineData(SimplesNacionalAnnex.II, 4800000, 15)]
        [InlineData(SimplesNacionalAnnex.III, 0, 6)]
        [InlineData(SimplesNacionalAnnex.III, 500000, 9.972)]
        [InlineData(SimplesNacionalAnnex.III, 4800000, 19.5)]
        [InlineData(SimplesNacionalAnnex.IV, 720000, 8.475)]
        [InlineData(SimplesNacionalAnnex.IV, 4800000, 15.75)]
        [InlineData(SimplesNacionalAnnex.V, 180000, 15.5)]
        [InlineData(SimplesNacionalAnnex.V, 250000, 16.2)]
        [InlineData(SimplesNacionalAnnex.V, 4800000, 19.25)]
        [InlineData(SimplesNacionalAnnex.I, 123456.78, 4)]
        [InlineData(SimplesNacionalAnnex.III, 333333.33, 8.392)]
        public void EffectiveRate_FaixasEBordas_CalculaAAliquotaEfetiva(SimplesNacionalAnnex annex, double rbt12, double expected) =>
            Assert.Equal((decimal)expected, Calculator.EffectiveRate(annex, (decimal)rbt12, Period).Value);

        [Fact]
        public void EffectiveRate_ArredondaEmQuatroCasas()
        {
            Assert.Equal(5.65m, Calculator.EffectiveRate(SimplesNacionalAnnex.I, 359999.99m, Period).Value);
            Assert.Equal(7.9724m, Calculator.EffectiveRate(SimplesNacionalAnnex.III, 290000m, Period).Value);
        }

        [Fact]
        public void EffectiveRate_AcimaDoLimiteOuNegativa_DevolveErro()
        {
            Assert.Equal(
                new Error(SimplesNacionalErrorCodes.Limit, "A receita bruta de 4800000.01 ultrapassa a última faixa do Simples Nacional."),
                Assert.Single(Calculator.EffectiveRate(SimplesNacionalAnnex.I, 4800000.01m, Period).Errors));
            Assert.Equal(
                new Error(SimplesNacionalErrorCodes.Revenue, "O valor -0.01 informado em rbt12 está fora do intervalo aceito."),
                Assert.Single(Calculator.EffectiveRate(SimplesNacionalAnnex.I, -0.01m, Period).Errors));
            Assert.Equal(
                new Error(SimplesNacionalErrorCodes.Table, "Não há tabela do Anexo III vigente em 31/12/2017."),
                Assert.Single(Calculator.EffectiveRate(SimplesNacionalAnnex.III, 1m, new DateTime(2017, 12, 31)).Errors));
        }

        [Fact]
        public void Tax_ReceitaDoMes_AplicaAAliquotaEfetiva()
        {
            Assert.Equal(532m, Calculator.Tax(SimplesNacionalAnnex.I, 300000m, 10000m, Period).Value);
            Assert.Equal(0m, Calculator.Tax(SimplesNacionalAnnex.I, 300000m, 0m, Period).Value);
            Assert.Equal(0.04m, Calculator.Tax(SimplesNacionalAnnex.I, 0m, 1m, Period).Value);
            Assert.Equal(new Error(SimplesNacionalErrorCodes.Revenue, "O valor -1 informado em monthlyRevenue está fora do intervalo aceito."), Assert.Single(Calculator.Tax(SimplesNacionalAnnex.I, 1m, -1m, Period).Errors));
            Assert.True(Calculator.Tax(SimplesNacionalAnnex.I, 5000000m, 1m, Period).IsFailure);
        }

        [Theory]
        [InlineData(280000, 1000000, 28)]
        [InlineData(279999.99, 1000000, 28)]
        [InlineData(1, 3, 33.3333)]
        [InlineData(0, 1000, 0)]
        [InlineData(2, 3, 66.6667)]
        public void FactorR_FolhaEReceita_CalculaOPercentual(double payroll, double rbt12, double expected) =>
            Assert.Equal((decimal)expected, SimplesNacionalCalculator.FactorR((decimal)payroll, (decimal)rbt12).Value);

        [Fact]
        public void FactorR_ValoresInvalidos_DevolveErro()
        {
            Assert.Contains("payroll12", SimplesNacionalCalculator.FactorR(-0.01m, 1m).Errors[0].Message, StringComparison.Ordinal);
            Assert.Contains("rbt12", SimplesNacionalCalculator.FactorR(1m, 0m).Errors[0].Message, StringComparison.Ordinal);
            Assert.Contains("rbt12", SimplesNacionalCalculator.FactorR(1m, -1m).Errors[0].Message, StringComparison.Ordinal);
            Assert.Equal(SimplesNacionalErrorCodes.Revenue, SimplesNacionalCalculator.FactorR(1m, 0m).Errors[0].Code);
        }

        [Theory]
        [InlineData(280000, 1000000, SimplesNacionalAnnex.III)]
        [InlineData(300000, 1000000, SimplesNacionalAnnex.III)]
        [InlineData(279999.99, 1000000, SimplesNacionalAnnex.III)]
        [InlineData(279990, 1000000, SimplesNacionalAnnex.V)]
        [InlineData(0, 1000000, SimplesNacionalAnnex.V)]
        public void AnnexByFactorR_FatorR_EscolheAnexoIIIOuV(double payroll, double rbt12, SimplesNacionalAnnex expected) =>
            Assert.Equal(expected, Calculator.AnnexByFactorR((decimal)payroll, (decimal)rbt12, Period).Value);

        [Fact]
        public void AnnexByFactorR_SemLimitesVigentes_DevolveErro()
        {
            Assert.Equal("Não há limites do Simples Nacional vigente em 31/12/2017.", Calculator.AnnexByFactorR(1m, 1m, new DateTime(2017, 12, 31)).Errors[0].Message);
            Assert.True(Calculator.AnnexByFactorR(1m, 0m, Period).IsFailure);
        }

        [Theory]
        [InlineData(2026, 1, 31, 2026, 2, 20)]
        [InlineData(2026, 11, 1, 2026, 12, 21)]
        [InlineData(2026, 8, 15, 2026, 9, 21)]
        [InlineData(2026, 12, 1, 2027, 1, 20)]
        public void PgdasDeadline_Periodo_Dia20DoMesSeguinteNoDiaUtil(int year, int month, int day, int dueYear, int dueMonth, int dueDay) =>
            Assert.Equal(new DateTime(dueYear, dueMonth, dueDay), Calculator.PgdasDeadline(new DateTime(year, month, day)));

        [Theory]
        [InlineData(2025, 2026, 3, 31)]
        [InlineData(2023, 2024, 4, 1)]
        public void DefisDeadline_Ano_31DeMarcoNoDiaUtil(int year, int dueYear, int dueMonth, int dueDay) =>
            Assert.Equal(new DateTime(dueYear, dueMonth, dueDay), Calculator.DefisDeadline(year));

        [Theory]
        [InlineData(2025, 2026, 6, 1)]
        [InlineData(2026, 2027, 5, 31)]
        public void DasnSimeiDeadline_Ano_31DeMaioNoDiaUtil(int year, int dueYear, int dueMonth, int dueDay) =>
            Assert.Equal(new DateTime(dueYear, dueMonth, dueDay), Calculator.DasnSimeiDeadline(year));

        [Fact]
        public void Construtor_CalendarioProprio_UsaOsFeriadosDoErp()
        {
            var calendar = new BusinessCalendar(NationalHolidayProvider.Instance, new FixedHolidays(new DateTime(2026, 2, 20)));

            Assert.Equal(new DateTime(2026, 2, 23), new SimplesNacionalCalculator(TaxTables.Embedded, calendar).PgdasDeadline(new DateTime(2026, 1, 1)));
            Check.ThrowsNull("tables", () => new SimplesNacionalCalculator(null!, calendar));
            Check.ThrowsNull("calendar", () => new SimplesNacionalCalculator(TaxTables.Embedded, null!));
        }
    }

    /// <summary>Provedor de feriados com datas fixas, para testar o calendário do ERP.</summary>
    internal sealed class FixedHolidays : IHolidayProvider
    {
        private readonly DateTime[] dates;

        internal FixedHolidays(params DateTime[] dates) => this.dates = dates;

        public System.Collections.Generic.IEnumerable<Holiday> GetHolidays(int year)
        {
            foreach (var date in dates)
            {
                if (date.Year == year)
                {
                    yield return new Holiday(date, "Feriado do ERP", HolidayKind.Municipal);
                }
            }
        }
    }

    public class SimplesNacionalLimitsTests
    {
        [Fact]
        public void FindLimits_Vigencia2018_TemOsLimitesDaLc155()
        {
            var limits = TaxTables.Embedded.FindSimplesNacionalLimits(new DateTime(2026, 1, 1)).Value;

            Assert.Equal(4800000m, limits.GrossRevenue);
            Assert.Equal(3600000m, limits.StateSublimit);
            Assert.Equal(81000m, limits.Mei);
            Assert.Equal(28m, limits.FactorR);
        }

        [Theory]
        [InlineData(81000, 1, 6750)]
        [InlineData(81000, 6, 40500)]
        [InlineData(81000, 12, 81000)]
        [InlineData(4800000, 7, 2800000)]
        [InlineData(100, 7, 58.33)]
        [InlineData(10, 9, 7.5)]
        [InlineData(1, 1, 0.08)]
        public void Proportional_Meses_DivideOLimitePorDoze(double limit, int months, double expected) =>
            Assert.Equal((decimal)expected, SimplesNacionalLimits.Proportional((decimal)limit, months));

        [Theory]
        [InlineData(0)]
        [InlineData(13)]
        [InlineData(-1)]
        public void Proportional_MesesForaDoIntervalo_LancaExcecao(int months)
        {
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => SimplesNacionalLimits.Proportional(81000m, months));

            Assert.Equal("months", exception.ParamName);
            Assert.Equal(months, exception.ActualValue);
            Assert.StartsWith("O número de meses deve ficar entre 1 e 12.", exception.Message, StringComparison.Ordinal);
        }

        [Theory]
        [InlineData("1220401", SimplesNacionalActivity.Impeding)]
        [InlineData("8299799", SimplesNacionalActivity.Ambiguous)]
        [InlineData("4711302", SimplesNacionalActivity.Allowed)]
        public void FindActivity_Cnae_InformaASituacao(string cnae, SimplesNacionalActivity expected) =>
            Assert.Equal(expected, TaxTables.Embedded.FindSimplesNacionalActivity(cnae).Value);

        [Fact]
        public void FindBrackets_AnexoI_TemSeisFaixasOrdenadas()
        {
            var brackets = TaxTables.Embedded.FindSimplesNacionalBrackets(SimplesNacionalAnnex.I, new DateTime(2026, 1, 1)).Value;

            Assert.Equal(6, brackets.Count);
            Assert.Equal(180000m, brackets[0].UpperLimit);
            Assert.Equal(4m, brackets[0].Rate);
            Assert.Equal(0m, brackets[0].Deduction);
            Assert.Equal(4800000m, brackets[5].UpperLimit);
            Assert.Equal(378000m, brackets[5].Deduction);
        }
    }
}
