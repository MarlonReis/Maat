using System;
using MaatLib.Labor.ESocial;
using MaatLib.Labor.Inss;
using MaatLib.Labor.Mte;
using Xunit;

namespace MaatLib.Labor.Tests
{
    public class LaborTablesTests
    {
        private static readonly DateTime Day = new DateTime(2026, 6, 1);

        [Fact]
        public void Find_TabelaAusente_PropagaAFalhaDoProvedor()
        {
            var tables = new LaborTables(new MapTableProvider());

            Assert.Equal(new Error("TEST.MISSING", "Tabela cbo ausente."), Assert.Single(tables.FindCbo("212405").Errors));
            Assert.Equal("Tabela esocial-categorias ausente.", tables.FindCategory("101").Errors[0].Message);
            Assert.Equal("Tabela esocial-motivos-afastamento ausente.", tables.FindLeaveReason("01").Errors[0].Message);
            Assert.Equal("Tabela esocial-motivos-desligamento ausente.", tables.FindTerminationReason("02").Errors[0].Message);
            Assert.Equal("Tabela fpas ausente.", tables.FindFpas("507").Errors[0].Message);
            Assert.Equal("Tabela terceiros ausente.", tables.FindThirdPartyEntity(1).Errors[0].Message);
            Assert.Equal("Tabela inss-empregado ausente.", tables.FindInssBrackets(Day).Errors[0].Message);
            Assert.Equal("Tabela salario-minimo ausente.", tables.FindMinimumWage(Day).Errors[0].Message);
            Assert.Equal("Tabela pisos-estaduais ausente.", tables.FindStateWageFloor("SP", 1, Day).Errors[0].Message);
        }

        [Fact]
        public void Find_TabelaDoProvedor_LeUmaVezSo()
        {
            var provider = new MapTableProvider().With("cbo", "codigo;titulo\n212405;Analista");
            var tables = new LaborTables(provider);

            Assert.Equal("Analista", tables.FindCbo("212405").Value.Title);
            Assert.Equal(CboErrorCodes.NotFound, tables.FindCbo("411010").Errors[0].Code);
            Assert.Equal(1, provider.Calls["cbo"]);
        }

        [Fact]
        public void Find_CodigoForaDaTabela_FalhaComOCodigoDoModulo()
        {
            var tables = LaborTables.Embedded;

            Assert.Equal(new Error(CboErrorCodes.NotFound, "O código CBO 999999 não existe na tabela oficial."), Assert.Single(tables.FindCbo("999999").Errors));
            Assert.Equal(new Error(ESocialErrorCodes.Category, "O código de categoria 999 não existe na tabela oficial."), Assert.Single(tables.FindCategory("999").Errors));
            Assert.Equal(new Error(ESocialErrorCodes.LeaveReason, "O motivo de afastamento 99 não existe na tabela oficial."), Assert.Single(tables.FindLeaveReason("99").Errors));
            Assert.Equal(new Error(ESocialErrorCodes.TerminationReason, "O motivo de desligamento 99 não existe na tabela oficial."), Assert.Single(tables.FindTerminationReason("99").Errors));
            Assert.Equal(new Error(InssErrorCodes.Fpas, "O código FPAS 019 não existe na tabela oficial."), Assert.Single(tables.FindFpas("019").Errors));
            Assert.Equal(new Error(InssErrorCodes.ThirdParty, "O código de terceiros 0003 não existe na tabela oficial."), Assert.Single(tables.FindThirdPartyEntity(3).Errors));
        }

        [Fact]
        public void FindThirdPartyEntity_Codigo_DevolveAEntidade()
        {
            var entity = LaborTables.Embedded.FindThirdPartyEntity(4096).Value;

            Assert.Equal(4096, entity.Code);
            Assert.Equal("SESCOOP", entity.Name);
            Assert.Equal(2.5m, entity.Rate);
        }

        [Fact]
        public void FindInssBrackets_Competencia_DevolveAsQuatroFaixas()
        {
            var brackets = LaborTables.Embedded.FindInssBrackets(Day).Value;

            Assert.Equal(new[] { 1621m, 2902.84m, 4354.27m, 8475.55m }, new[] { brackets[0].Limit, brackets[1].Limit, brackets[2].Limit, brackets[3].Limit });
            Assert.Equal(new[] { 7.5m, 9m, 12m, 14m }, new[] { brackets[0].Rate, brackets[1].Rate, brackets[2].Rate, brackets[3].Rate });
        }

        [Theory]
        [InlineData("2024-12-31", 1412)]
        [InlineData("2025-01-01", 1518)]
        [InlineData("2026-01-01", 1621)]
        [InlineData("2030-01-01", 1621)]
        public void FindMinimumWage_Data_DevolveOValorVigente(string date, decimal expected) =>
            Assert.Equal(expected, LaborTables.Embedded.FindMinimumWage(DateTime.Parse(date, System.Globalization.CultureInfo.InvariantCulture)).Value);

        [Fact]
        public void FindMinimumWage_AntesDaTabela_Falha() =>
            Assert.Equal(new Error(CltErrorCodes.WageTableNotFound, "Não há salário mínimo vigente em 31/12/2023."), Assert.Single(LaborTables.Embedded.FindMinimumWage(new DateTime(2023, 12, 31)).Errors));

        [Theory]
        [InlineData("SP", 1, "2026-06-01", 1874.36)]
        [InlineData(" sp ", 2, "2026-06-01", 1874.36)]
        [InlineData("PR", 4, "2026-12-31", 2407.90)]
        [InlineData("RS", 5, "2026-05-21", 2388.50)]
        [InlineData("SC", 1, "2027-03-01", 1842.00)]
        public void FindStateWageFloor_UfEFaixa_DevolveOPiso(string state, int band, string date, decimal expected) =>
            Assert.Equal(expected, LaborTables.Embedded.FindStateWageFloor(state, band, DateTime.Parse(date, System.Globalization.CultureInfo.InvariantCulture)).Value);

        [Theory]
        [InlineData("SP", 1, "2026-05-31", "Não há piso salarial de SP na faixa 1 vigente em 31/05/2026.")]
        [InlineData("PR", 1, "2027-01-01", "Não há piso salarial de PR na faixa 1 vigente em 01/01/2027.")]
        [InlineData("RJ", 1, "2026-06-01", "Não há piso salarial de RJ na faixa 1 vigente em 01/06/2026.")]
        [InlineData("SP", 3, "2026-06-01", "Não há piso salarial de SP na faixa 3 vigente em 01/06/2026.")]
        public void FindStateWageFloor_SemPiso_Falha(string state, int band, string date, string message) =>
            Assert.Equal(new Error(CltErrorCodes.WageTableNotFound, message), Assert.Single(LaborTables.Embedded.FindStateWageFloor(state, band, DateTime.Parse(date, System.Globalization.CultureInfo.InvariantCulture)).Errors));

        [Fact]
        public void Constructor_Nulos_Lanca()
        {
            Check.ThrowsNull("provider", () => new LaborTables(null!));
            Check.ThrowsNull("state", () => LaborTables.Embedded.FindStateWageFloor(null!, 1, Day));
        }

        [Fact]
        public void Embedded_Provedor_LeAsTabelasDoAssembly()
        {
            Assert.True(LaborTables.EmbeddedProvider.GetTable("cbo").IsSuccess);
            Assert.Same(LaborTables.Embedded, LaborTables.Embedded);
            Assert.Equal(2782, LaborTables.EmbeddedProvider.GetTable("cbo").Value.Rows.Count);
        }

        [Fact]
        public void Equals_CodigosDoModulo_ComparamPeloValor()
        {
            var first = Cbo.Create("212405").Value;
            var second = Cbo.Create("2124-05").Value;
            var other = Cbo.Create("411010").Value;

            Assert.True(first == second);
            Assert.False(first != second);
            Assert.True(first.Equals(second));
            Assert.True(first.Equals((object)second));
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
            Assert.False(first == other);
            Assert.True(first != other);
            Assert.False(first.Equals((object)"212405"));
            Assert.False(first.Equals((Cbo?)null));
            Assert.False(first == null);
            Assert.False(null == first);
            Assert.True((Cbo?)null == null);
            Assert.False(Fpas.Create("507").Value.Equals((object)RubricNature.Create("5070").Value));
        }

        [Fact]
        public void Find_InstanciaNova_MapeiaAsColunasDeCadaTabela()
        {
            // Instância nova: cada coluna é lida neste teste, e não no cache de LaborTables.Embedded.
            var tables = new LaborTables(LaborTables.EmbeddedProvider);

            Assert.Equal("Analista de desenvolvimento de sistemas", tables.FindCbo("212405").Value.Title);
            Assert.Equal("Empregado - Geral, inclusive o empregado público da administração direta ou indireta contratado pela CLT", tables.FindCategory("101").Value.Description);
            Assert.Equal("Acidente/Doença do trabalho", tables.FindLeaveReason("01").Value.Description);
            var termination = tables.FindTerminationReason("02").Value;
            Assert.True(termination.EndsContract);
            Assert.Equal("Rescisão sem justa causa, por iniciativa do empregador", termination.Description);
            Assert.False(tables.FindTerminationReason("11").Value.EndsContract);
            Assert.Equal("515", tables.FindFpas("515").Value.Value);
            var entity = tables.FindThirdPartyEntity(1).Value;
            Assert.Equal(new object[] { 1, "Salário-educação", 2.5m }, new object[] { entity.Code, entity.Name, entity.Rate });
            Assert.Equal(8475.55m, tables.FindInssBrackets(Day).Value[3].Limit);
            Assert.Equal(1621m, tables.FindMinimumWage(Day).Value);
            Assert.Equal(1874.36m, tables.FindStateWageFloor("SP", 1, Day).Value);
        }

        [Fact]
        public void FindStateWageFloor_UfEFaixaQueSeConfundem_SeparaAsChaves()
        {
            var tables = new LaborTables(new MapTableProvider().With("pisos-estaduais", "uf;faixa;inicio;fim;valor\nSP;11;2026-01-01;;1000.00\nSP1;1;2026-01-01;;2000.00"));

            Assert.Equal(1000m, tables.FindStateWageFloor("SP", 11, Day).Value);
            Assert.Equal(2000m, tables.FindStateWageFloor("SP1", 1, Day).Value);
        }
    }
}
