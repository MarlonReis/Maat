using System;
using System.Linq;
using MaatLib.Labor.Inss;
using Xunit;

namespace MaatLib.Labor.Tests.Inss
{
    public class InssTests
    {
        private static readonly DateTime June2026 = new DateTime(2026, 6, 10);

        private static readonly DateTime June2023 = new DateTime(2023, 6, 1);

        [Theory]
        [InlineData(3000, 248.60)]
        [InlineData(1000, 75.00)]
        [InlineData(1621, 121.58)]
        [InlineData(8475.55, 988.09)]
        [InlineData(10000, 988.09)]
        [InlineData(0, 0)]
        public void Calculate_Salario2026_AplicaATabelaProgressiva(decimal salary, decimal expected) =>
            Assert.Equal(expected, EmployeeContribution.Calculate(salary, June2026).Value);

        [Fact]
        public void Calculate_Salario2024_UsaATabelaDaCompetencia()
        {
            Assert.Equal(258.82m, EmployeeContribution.Calculate(3000m, new DateTime(2024, 5, 1)).Value);
            Assert.Equal(253.41m, EmployeeContribution.Calculate(3000m, new DateTime(2025, 5, 1)).Value);
        }

        [Fact]
        public void Calculate_SalarioNegativo_FalhaComValor() =>
            Assert.Equal(new Error(InssErrorCodes.Amount, "O valor -0,01 informado em salário de contribuição está fora do intervalo aceito."), Assert.Single(EmployeeContribution.Calculate(-0.01m, June2026).Errors));

        [Fact]
        public void Calculate_CompetenciaSemTabela_FalhaComTabela() =>
            Assert.Equal(new Error(InssErrorCodes.TableNotFound, "Não há tabela do INSS vigente em 01/06/2023."), Assert.Single(EmployeeContribution.Calculate(3000m, June2023).Errors));

        [Fact]
        public void Calculate_TabelasNulas_Lanca()
        {
            Check.ThrowsNull("tables", () => EmployeeContribution.Calculate(1m, June2026, null!));
            Check.ThrowsNull("tables", () => EmployeeContribution.Ceiling(June2026, null!));
        }

        [Fact]
        public void Ceiling_Competencia_DevolveOTeto()
        {
            Assert.Equal(7786.02m, EmployeeContribution.Ceiling(new DateTime(2024, 12, 31)).Value);
            Assert.Equal(8157.41m, EmployeeContribution.Ceiling(new DateTime(2025, 1, 1)).Value);
            Assert.Equal(8475.55m, EmployeeContribution.Ceiling(June2026).Value);
            Assert.Equal(InssErrorCodes.TableNotFound, EmployeeContribution.Ceiling(June2023).Errors[0].Code);
        }

        [Fact]
        public void Calculate_TabelaDoProvedor_OrdenaAsFaixas()
        {
            var tables = new LaborTables(new FakeTableProvider("inss-empregado", "inicio;fim;faixa;limite;aliquota\n2026-01-01;;2;2000.00;10\n2026-01-01;;1;1000.00;5"));

            Assert.Equal(150m, EmployeeContribution.Calculate(2500m, June2026, tables).Value);
            Assert.Equal(2000m, EmployeeContribution.Ceiling(June2026, tables).Value);
        }

        [Fact]
        public void EmployerContribution_Folha_SomaEmpresaRatETerceiros()
        {
            var result = EmployerContribution.Calculate(10000m, 2m, 1.5m, 5.8m).Value;

            Assert.Equal(2000m, result.Company);
            Assert.Equal(3m, result.AdjustedRat);
            Assert.Equal(300m, result.Rat);
            Assert.Equal(580m, result.ThirdParties);
            Assert.Equal(2880m, result.Total);
        }

        [Fact]
        public void EmployerContribution_FapComQuatroCasas_AjustaORat()
        {
            var result = EmployerContribution.Calculate(10000m, 3m, 0.5123m, 0m).Value;

            Assert.Equal(1.5369m, result.AdjustedRat);
            Assert.Equal(153.69m, result.Rat);
            Assert.Equal(0m, result.ThirdParties);
        }

        [Fact]
        public void EmployerContribution_Limites_Aceita()
        {
            Assert.Equal(0m, EmployerContribution.Calculate(0m, 1m, 0.5m, 100m).Value.Total);
            Assert.Equal(20m, EmployerContribution.Calculate(100m, 1m, 2m, 100m).Value.Company);
        }

        [Theory]
        [InlineData(-1, 1, 1, 0, "MAAT.INSS.AMOUNT", "O valor -1 informado em folha está fora do intervalo aceito.")]
        [InlineData(1, 4, 1, 0, "MAAT.INSS.RAT_RATE", "O valor 4 informado em RAT está fora do intervalo aceito.")]
        [InlineData(1, 1, 2.0001, 0, "MAAT.INSS.FAP", "O valor 2,0001 informado em FAP está fora do intervalo aceito.")]
        [InlineData(1, 1, 0.4999, 0, "MAAT.INSS.FAP", "O valor 0,4999 informado em FAP está fora do intervalo aceito.")]
        [InlineData(1, 1, 1, -0.1, "MAAT.INSS.AMOUNT", "O valor -0,1 informado em alíquota de terceiros está fora do intervalo aceito.")]
        [InlineData(1, 1, 1, 100.1, "MAAT.INSS.AMOUNT", "O valor 100,1 informado em alíquota de terceiros está fora do intervalo aceito.")]
        public void EmployerContribution_ParametroInvalido_Falha(decimal payroll, decimal rat, decimal fap, decimal third, string code, string message) =>
            Assert.Equal(new Error(code, message), Assert.Single(EmployerContribution.Calculate(payroll, rat, fap, third).Errors));

        [Theory]
        [InlineData(1, true)]
        [InlineData(2, true)]
        [InlineData(3, true)]
        [InlineData(0, false)]
        [InlineData(1.5, false)]
        [InlineData(4, false)]
        public void IsRatRate_Aliquota_AceitaUmDoisOuTres(decimal rate, bool expected) => Assert.Equal(expected, EmployerContribution.IsRatRate(rate));

        [Theory]
        [InlineData(0.5, true)]
        [InlineData(2, true)]
        [InlineData(1.2345, true)]
        [InlineData(0.4999, false)]
        [InlineData(2.0001, false)]
        [InlineData(1.00001, false)]
        public void IsFap_Fator_AceitaDeMeioADoisComQuatroCasas(decimal fap, bool expected) => Assert.Equal(expected, EmployerContribution.IsFap(fap));

        [Theory]
        [InlineData("507")]
        [InlineData("515")]
        [InlineData("8.76")]
        public void Fpas_CodigoDaTabela_Cria(string text)
        {
            Assert.True(Fpas.IsValid(text));
            Assert.Equal(text.Replace(".", string.Empty), Fpas.Create(text).Value.Value);
        }

        [Theory]
        [InlineData("50", "MAAT.INSS.FPAS", "O código FPAS 50 não está no formato esperado (3 dígitos).")]
        [InlineData("50A", "MAAT.INSS.FPAS", "O código FPAS 50A não está no formato esperado (3 dígitos).")]
        [InlineData("508", "MAAT.INSS.FPAS", "O código FPAS 508 tem dígito verificador inválido.")]
        [InlineData("019", "MAAT.INSS.FPAS", "O código FPAS 019 não existe na tabela oficial.")]
        public void Fpas_CodigoInvalido_Falha(string text, string code, string message)
        {
            Assert.Equal(new Error(code, message), Assert.Single(Fpas.Create(text).Errors));
            Assert.False(Fpas.IsValid(text));
        }

        [Fact]
        public void Fpas_TabelasNulas_Lanca() => Check.ThrowsNull("tables", () => Fpas.Create("507", null!));

        [Fact]
        public void ThirdPartyCode_Comercio_SomaAsEntidades()
        {
            var code = ThirdPartyCode.Create("0115").Value;

            Assert.Equal("0115", code.Value);
            Assert.Equal(new[] { "Salário-educação", "INCRA", "SENAC", "SESC", "SEBRAE" }, code.Entities.Select(entity => entity.Name));
            Assert.Equal(new[] { 1, 2, 16, 32, 64 }, code.Entities.Select(entity => entity.Code));
            Assert.Equal(new[] { 2.5m, 0.2m, 1.0m, 1.5m, 0.6m }, code.Entities.Select(entity => entity.Rate));
            Assert.Equal(5.8m, code.Rate);
            Assert.True(ThirdPartyCode.IsValid("0115"));
        }

        [Fact]
        public void ThirdPartyCode_TodasAsEntidades_Cria()
        {
            var code = ThirdPartyCode.Create("8191").Value;

            Assert.Equal(13, code.Entities.Count);
            Assert.Equal("SESCOOP", code.Entities[12].Name);
            Assert.Equal(20.8m, code.Rate);
        }

        [Fact]
        public void ThirdPartyCode_Zero_NaoTemEntidades()
        {
            var code = ThirdPartyCode.Create("0000").Value;

            Assert.Empty(code.Entities);
            Assert.Equal(0m, code.Rate);
        }

        [Theory]
        [InlineData("115", "O código de terceiros 115 não está no formato esperado (4 dígitos).")]
        [InlineData("01A5", "O código de terceiros 01A5 não está no formato esperado (4 dígitos).")]
        [InlineData("8192", "O código de terceiros 8192 não existe na tabela oficial.")]
        [InlineData("9999", "O código de terceiros 9999 não existe na tabela oficial.")]
        public void ThirdPartyCode_CodigoInvalido_Falha(string text, string message)
        {
            Assert.Equal(new Error(InssErrorCodes.ThirdParty, message), Assert.Single(ThirdPartyCode.Create(text).Errors));
            Assert.False(ThirdPartyCode.IsValid(text));
        }

        [Fact]
        public void ThirdPartyCode_EntidadeForaDaTabela_PropagaAFalha()
        {
            var tables = new LaborTables(new FakeTableProvider("terceiros", "codigo;entidade;aliquota\n0001;Salário-educação;2.5"));

            Assert.Single(ThirdPartyCode.Create("0001", tables).Value.Entities);
            Assert.Equal(new Error(InssErrorCodes.ThirdParty, "O código de terceiros 0002 não existe na tabela oficial."), Assert.Single(ThirdPartyCode.Create("0003", tables).Errors));
            Check.ThrowsNull("tables", () => ThirdPartyCode.Create("0001", null!));
        }

        [Fact]
        public void IsPartOf_Codigos_ConfereAsEntidades()
        {
            var commerce = ThirdPartyCode.Create("0115").Value;

            Assert.True(ThirdPartyCode.Create("0001").Value.IsPartOf(commerce));
            Assert.True(ThirdPartyCode.Create("0066").Value.IsPartOf(commerce));
            Assert.True(commerce.IsPartOf(commerce));
            Assert.False(ThirdPartyCode.Create("0004").Value.IsPartOf(commerce));
            Assert.False(commerce.IsPartOf(ThirdPartyCode.Create("0001").Value));
            Check.ThrowsNull("other", () => commerce.IsPartOf(null!));
        }

        [Theory]
        [InlineData(10000, 0, false, 1100)]
        [InlineData(10000, 2000, false, 880)]
        [InlineData(10000, 0, true, 350)]
        [InlineData(10000, 10000, false, 0)]
        [InlineData(0, 0, false, 0)]
        public void ServiceWithholding_Nota_Retem(decimal invoice, decimal deductions, bool relief, decimal expected) =>
            Assert.Equal(expected, ServiceWithholding.Calculate(invoice, deductions, relief).Value);

        [Theory]
        [InlineData(-1, 0, "O valor -1 informado em valor da nota está fora do intervalo aceito.")]
        [InlineData(100, -1, "O valor -1 informado em deduções está fora do intervalo aceito.")]
        [InlineData(100, 100.01, "O valor 100,01 informado em deduções está fora do intervalo aceito.")]
        public void ServiceWithholding_ValorInvalido_Falha(decimal invoice, decimal deductions, string message) =>
            Assert.Equal(new Error(InssErrorCodes.Amount, message), Assert.Single(ServiceWithholding.Calculate(invoice, deductions, false).Errors));

        [Theory]
        [InlineData(3000, IndividualPlan.Normal, 600)]
        [InlineData(1000, IndividualPlan.Normal, 324.20)]
        [InlineData(0, IndividualPlan.Normal, 324.20)]
        [InlineData(10000, IndividualPlan.Normal, 1695.11)]
        [InlineData(3000, IndividualPlan.Simplified, 178.31)]
        [InlineData(3000, IndividualPlan.Mei, 81.05)]
        [InlineData(3000, IndividualPlan.ServiceToCompany, 330)]
        [InlineData(10000, IndividualPlan.ServiceToCompany, 932.31)]
        public void IndividualContribution_Plano_Calcula(decimal remuneration, IndividualPlan plan, decimal expected) =>
            Assert.Equal(expected, IndividualContribution.Calculate(remuneration, plan, June2026).Value);

        [Fact]
        public void IndividualContribution_ValorOuPlanoInvalido_Falha()
        {
            Assert.Equal(new Error(InssErrorCodes.Amount, "O valor -1 informado em remuneração está fora do intervalo aceito."), Assert.Single(IndividualContribution.Calculate(-1m, IndividualPlan.Normal, June2026).Errors));
            Assert.Equal(new Error(InssErrorCodes.Amount, "O valor 9 informado em forma de contribuição está fora do intervalo aceito."), Assert.Single(IndividualContribution.Calculate(1m, (IndividualPlan)9, June2026).Errors));
            Check.ThrowsNull("tables", () => IndividualContribution.Calculate(1m, IndividualPlan.Normal, June2026, null!));
        }

        [Theory]
        [InlineData(IndividualPlan.Normal, "MAAT.CLT.WAGE_TABLE_NOT_FOUND", "Não há salário mínimo vigente em 01/06/2023.")]
        [InlineData(IndividualPlan.Simplified, "MAAT.CLT.WAGE_TABLE_NOT_FOUND", "Não há salário mínimo vigente em 01/06/2023.")]
        [InlineData(IndividualPlan.Mei, "MAAT.CLT.WAGE_TABLE_NOT_FOUND", "Não há salário mínimo vigente em 01/06/2023.")]
        [InlineData(IndividualPlan.ServiceToCompany, "MAAT.INSS.TABLE_NOT_FOUND", "Não há tabela do INSS vigente em 01/06/2023.")]
        public void IndividualContribution_SemTabela_Falha(IndividualPlan plan, string code, string message) =>
            Assert.Equal(new Error(code, message), Assert.Single(IndividualContribution.Calculate(1m, plan, June2023).Errors));

        [Fact]
        public void IndividualContribution_SemTabelaDoInss_FalhaNoPlanoNormal()
        {
            var tables = new LaborTables(new FakeTableProvider("salario-minimo", "inicio;fim;valor\n2026-01-01;;1621.00"));

            Assert.Equal("TEST.MISSING", Assert.Single(IndividualContribution.Calculate(3000m, IndividualPlan.Normal, June2026, tables).Errors).Code);
            Assert.Equal(178.31m, IndividualContribution.Calculate(3000m, IndividualPlan.Simplified, June2026, tables).Value);
        }
    }
}
