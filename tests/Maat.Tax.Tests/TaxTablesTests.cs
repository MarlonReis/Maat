using System;
using System.Collections.Generic;
using MaatLib.Tables;
using MaatLib.Tax.ReceitaFederal;
using MaatLib.Tax.SimplesNacional;
using MaatLib.Tax.TaxReform;
using MaatLib.Time;
using Xunit;

namespace MaatLib.Tax.Tests
{
    /// <summary>Provedor com várias tabelas em memória; conta as leituras de cada uma.</summary>
    public sealed class MapTableProvider : ITableProvider
    {
        private readonly Dictionary<string, string> tables = new Dictionary<string, string>(StringComparer.Ordinal);

        public Dictionary<string, int> Calls { get; } = new Dictionary<string, int>(StringComparer.Ordinal);

        public MapTableProvider With(string name, string content)
        {
            tables[name] = content;
            return this;
        }

        public Result<CsvTable> GetTable(string name)
        {
            Calls[name] = Calls.TryGetValue(name, out var count) ? count + 1 : 1;
            return tables.TryGetValue(name, out var content)
                ? EmbeddedCsvReader.Parse(content)
                : Result.Failure<CsvTable>("TEST.MISSING", "Tabela " + name + " ausente.");
        }
    }

    public class TaxTablesTests
    {
        private static readonly DateTime Day = new DateTime(2026, 6, 1);

        private static readonly Error Missing = new Error("TEST.MISSING", "Tabela ncm ausente.");

        [Fact]
        public void Find_TabelaAusente_PropagaAFalhaDoProvedor()
        {
            var tables = new TaxTables(new MapTableProvider());

            Assert.Equal(Missing, Assert.Single(tables.FindNcm("84713012").Errors));
            Assert.Equal("TEST.MISSING", tables.FindExTipi("1", "01").Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindIpiCst("50").Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindIpiLegalFramework("999").Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindPisCofinsCst("01").Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindNatureOfRevenue("4.3.10", "001").Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindDarfRevenueCode("0561").Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindIncomeTaxTable(Day).Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindIncomeTaxReduction(Day).Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindIcmsCst("00").Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindCsosn("101").Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindInternalIcmsRate("SP", Day).Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindCfop("5102").Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindCest("0100100").Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindAgreement("ICMS 52/2017", "SP", Day).Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindSimplesNacionalBrackets(SimplesNacionalAnnex.I, Day).Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindSimplesNacionalLimits(Day).Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindSimplesNacionalActivity("1220401").Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindIbsCbsCst("000").Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindClassTrib("000001").Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindIbsCbsRates(Day).Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindTransitionFactor(Day).Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.IsSubjectToSelectiveTax("22030000", Day).Errors[0].Code);
        }

        [Fact]
        public void Find_SegundaConsulta_LeATabelaUmaVez()
        {
            var provider = new MapTableProvider().With("cfop", "codigo;descricao\n5102;Venda");
            var tables = new TaxTables(provider);

            Assert.Equal("Venda", tables.FindCfop("5102").Value.Description);
            Assert.True(tables.FindCfop("6102").IsFailure);
            Assert.Equal(1, provider.Calls["cfop"]);
        }

        [Fact]
        public void FindAgreement_AdesaoComVigencia_EncontraPelaUfEData()
        {
            var provider = new MapTableProvider().With("convenios", "codigo;uf;inicio;fim;descricao\nICMS 52/2017;SP;2018-01-01;2026-12-31;Substituição tributária\nICMS 52/2017;RJ;2018-01-01;;Substituição tributária no RJ");
            var tables = new TaxTables(provider);

            var agreement = tables.FindAgreement("ICMS 52/2017", "SP", Day).Value;
            Assert.Equal("ICMS 52/2017", agreement.Code);
            Assert.Equal("SP", agreement.State);
            Assert.Equal("Substituição tributária", agreement.Description);
            Assert.Equal(new DateTime(2018, 1, 1), agreement.Validity.Start);
            Assert.Equal(new DateTime(2026, 12, 31), agreement.Validity.End);
            Assert.Equal("Substituição tributária no RJ", tables.FindAgreement("ICMS 52/2017", "RJ", new DateTime(2030, 1, 1)).Value.Description);
            Assert.Equal(
                new Error(IcmsErrorCodes.Agreement, "Não há adesão de SP ao ato ICMS 52/2017 vigente em 01/01/2027."),
                Assert.Single(tables.FindAgreement("ICMS 52/2017", "SP", new DateTime(2027, 1, 1)).Errors));
            Assert.True(tables.FindAgreement("ICMS 52/2017", "MG", Day).IsFailure);
        }

        [Fact]
        public void FindAgreement_TabelaEmbutida_SemAdesoesAinda() =>
            Assert.Equal(IcmsErrorCodes.Agreement, TaxTables.Embedded.FindAgreement("ICMS 52/2017", "SP", Day).Errors[0].Code);

        [Fact]
        public void FindIbsCbsCst_GrupoOpcional_LeOsTresValores()
        {
            var provider = new MapTableProvider().With(
                "ibscbs-cst",
                "codigo;inicio;fim;descricao;gRed;gDif;gIBSCBSMono;gTransfCred\n900;2026-01-01;2026-12-31;Teste;opcional;obrigatorio;vedado;outro");
            var cst = new TaxTables(provider).FindIbsCbsCst("900").Value;

            Assert.Equal(GroupRequirement.Optional, cst.Reduction);
            Assert.Equal(GroupRequirement.Required, cst.Deferral);
            Assert.Equal(GroupRequirement.Forbidden, cst.Monophasic);
            Assert.Equal(GroupRequirement.Forbidden, cst.CreditTransfer);
            Assert.Equal(new DateTime(2026, 12, 31), cst.Validity.End);
        }

        [Fact]
        public void FindDarfRevenueCode_PeriodicidadeAnual_LeOEnum()
        {
            var provider = new MapTableProvider().With("darf", "codigo;periodicidade;descricao\n0211;Annual;IRPF anual");

            Assert.Equal(DarfPeriodicity.Annual, new TaxTables(provider).FindDarfRevenueCode("0211").Value.Periodicity);
        }

        [Fact]
        public void FindExTipiRate_Excecao_DevolveAAliquotaOuNt()
        {
            var exTipi = TaxTables.Embedded.FindExTipi("03057100", "01").Value;
            Assert.Equal(3.25m, exTipi.IpiRate);
            Assert.Equal("03057100", exTipi.Ncm);
            Assert.Equal("01", exTipi.Number);
            Assert.Null(TaxTables.Embedded.FindExTipi("02109100", "01").Value.IpiRate);
            Assert.Equal(
                new Error(NcmErrorCodes.ExTipi, "O Ex-TIPI 09 não existe para a NCM 03057100."),
                Assert.Single(TaxTables.Embedded.FindExTipi("03057100", "09").Errors));
        }

        [Fact]
        public void FindCsosn_TabelaPropria_LeOCredito()
        {
            var provider = new MapTableProvider().With("csosn", "codigo;credito;descricao\n101;1;Com crédito\n102;0;Sem crédito\n103;2;Outro");
            var tables = new TaxTables(provider);

            Assert.True(tables.FindCsosn("101").Value.AllowsCredit);
            Assert.False(tables.FindCsosn("102").Value.AllowsCredit);
            Assert.False(tables.FindCsosn("103").Value.AllowsCredit);
        }

        [Fact]
        public void FindPisCofinsCst_SentidoDaTabela_LeEntradaESaida()
        {
            var provider = new MapTableProvider().With("cst-pis-cofins", "codigo;sentido;descricao\n01;S;Saída\n50;E;Entrada\n99;X;Outro");
            var tables = new TaxTables(provider);

            Assert.Equal(OperationDirection.Exit, tables.FindPisCofinsCst("01").Value.Direction);
            Assert.Equal(OperationDirection.Entry, tables.FindPisCofinsCst("50").Value.Direction);
            Assert.Equal(OperationDirection.Exit, tables.FindPisCofinsCst("99").Value.Direction);
        }

        [Fact]
        public void IsSubjectToSelectiveTax_TabelaPropria_ConferePrefixoEVigencia()
        {
            var provider = new MapTableProvider().With("is-ncm", "prefixo;cclasstrib;inicio;fim\n2203;000001;2027-01-01;2027-12-31\n2402;000001;2028-01-01;");
            var tables = new TaxTables(provider);

            Assert.True(tables.IsSubjectToSelectiveTax("22030000", new DateTime(2027, 12, 31)).Value);
            Assert.False(tables.IsSubjectToSelectiveTax("22030000", new DateTime(2028, 1, 1)).Value);
            Assert.False(tables.IsSubjectToSelectiveTax("24020000", new DateTime(2027, 12, 31)).Value);
            Assert.True(tables.IsSubjectToSelectiveTax("24020000", new DateTime(2030, 1, 1)).Value);
            Assert.False(tables.IsSubjectToSelectiveTax("2203", new DateTime(2026, 12, 31)).Value);
            Assert.False(tables.IsSubjectToSelectiveTax("220", new DateTime(2027, 6, 1)).Value);
        }

        [Fact]
        public void FindClassTrib_SemModelos_ListaVazia()
        {
            var provider = new MapTableProvider().With("ibscbs-classtrib", "codigo;cst;inicio;fim;reducao_cbs;reducao_ibs_uf;reducao_ibs_mun;modelos;descricao\n900001;900;2026-01-01;2026-12-31;10.5;20;30;;Teste");
            var code = new TaxTables(provider).FindClassTrib("900001").Value;

            Assert.Empty(code.DocumentModels);
            Assert.Equal(10.5m, code.CbsReduction);
            Assert.Equal(20m, code.IbsStateReduction);
            Assert.Equal(30m, code.IbsCityReduction);
            Assert.Equal(new DateTime(2026, 12, 31), code.Validity.End);
        }

        [Fact]
        public void Embedded_ProvedorDoAssembly_LeAsTabelas()
        {
            Assert.True(TaxTables.EmbeddedProvider.GetTable("ncm").IsSuccess);
            Assert.True(TaxTables.EmbeddedProvider.GetTable("convenios").IsSuccess);
            Assert.Same(TaxTables.Embedded, TaxTables.Embedded);
            Check.ThrowsNull("provider", () => new TaxTables(null!));
        }

        [Fact]
        public void FindIncomeTaxTable_TabelaPropriaForaDeOrdem_OrdenaPelaFaixa()
        {
            var provider = new MapTableProvider().With(
                "irrf-tabela",
                "inicio;fim;faixa;limite;aliquota;deducao\n2026-01-01;;2;;10;100\n2026-01-01;;1;1000;0;0");
            var brackets = new TaxTables(provider).FindIncomeTaxTable(Day).Value;

            Assert.Equal(1000m, brackets[0].UpperLimit);
            Assert.Null(brackets[1].UpperLimit);
            Assert.Equal(100m, brackets[1].Deduction);
            Assert.Equal(100m, new IncomeTaxCalculator(new TaxTables(provider)).Monthly(2000m, 0m, Day).Value.Tax);
        }

        [Fact]
        public void FindSimplesNacionalBrackets_TabelaPropriaForaDeOrdem_OrdenaPelaFaixa()
        {
            var provider = new MapTableProvider().With(
                "simples-anexos",
                "anexo;faixa;inicio;fim;limite;aliquota;deducao\nI;10;2026-01-01;;2000;10;100\nI;2;2026-01-01;;1000;5;0");
            var brackets = new TaxTables(provider).FindSimplesNacionalBrackets(SimplesNacionalAnnex.I, Day).Value;

            Assert.Equal(1000m, brackets[0].UpperLimit);
            Assert.Equal(2000m, brackets[1].UpperLimit);
        }

        [Fact]
        public void NovaInstancia_TabelasEmbutidas_CarregaOsCamposDeCadaTabela()
        {
            var tables = new TaxTables(TaxTables.EmbeddedProvider);

            Assert.Equal(3.25m, tables.FindNcm("03054100").Value.IpiRate);
            Assert.Null(tables.FindNcm("01012100").Value.IpiRate);
            var framework = tables.FindIpiLegalFramework("001").Value;
            Assert.Equal(IpiLegalFrameworkGroup.Immunity, framework.Group);
            Assert.Equal("04", framework.EntryCst);
            Assert.Equal("54", framework.ExitCst);
            var reduction = tables.FindIncomeTaxReduction(new DateTime(2026, 1, 1)).Value;
            Assert.Equal(5000m, reduction.FullLimit);
            Assert.Equal(312.89m, reduction.Maximum);
            Assert.Equal(7350m, reduction.PartialLimit);
            Assert.Equal(978.62m, reduction.Constant);
            Assert.Equal(0.133145m, reduction.Coefficient);
            var limits = tables.FindSimplesNacionalLimits(new DateTime(2026, 1, 1)).Value;
            Assert.Equal(4800000m, limits.GrossRevenue);
            Assert.Equal(3600000m, limits.StateSublimit);
            Assert.Equal(81000m, limits.Mei);
            Assert.Equal(28m, limits.FactorR);
            Assert.Equal(SimplesNacionalActivity.Impeding, tables.FindSimplesNacionalActivity("1220401").Value);
            Assert.Equal(0m, reduction.For(10000m));
        }

        [Fact]
        public void NovaInstancia_TabelasEmbutidas_CarregaAsDemaisTabelas()
        {
            var tables = new TaxTables(TaxTables.EmbeddedProvider);
            var day = new DateTime(2026, 6, 1);

            var exTipi = tables.FindExTipi("03057100", "01").Value;
            Assert.Equal(("03057100", "01", (decimal?)3.25m), (exTipi.Ncm, exTipi.Number, exTipi.IpiRate));
            var ipiCst = tables.FindIpiCst("00").Value;
            Assert.Equal((OperationDirection.Entry, "Entrada com recuperação de crédito"), (ipiCst.Direction, ipiCst.Description));
            var pisCofins = tables.FindPisCofinsCst("01").Value;
            Assert.Equal((OperationDirection.Exit, "Operação Tributável com Alíquota Básica"), (pisCofins.Direction, pisCofins.Description));
            var nature = tables.FindNatureOfRevenue("4.3.10", "150").Value;
            Assert.Equal(("4.3.10", "150", new Validity(new DateTime(2025, 1, 1), new DateTime(2027, 12, 31))), (nature.Table, nature.Value, nature.Validity));
            Assert.Equal("Nafta Petroquímica e Condensado Destinados às Centrais Petroquímicas", nature.Description);
            var darf = tables.FindDarfRevenueCode("2089").Value;
            Assert.Equal((DarfPeriodicity.Quarterly, "IRPJ - Lucro presumido"), (darf.Periodicity, darf.Description));
            var brackets = tables.FindIncomeTaxTable(day).Value;
            Assert.Equal((2428.80m, 0m, 0m), (brackets[0].UpperLimit!.Value, brackets[0].Rate, brackets[0].Deduction));
            Assert.Equal(((decimal?)null, 27.5m, 908.73m), (brackets[4].UpperLimit, brackets[4].Rate, brackets[4].Deduction));
            var icmsCst = tables.FindIcmsCst("00").Value;
            Assert.Equal(("00", "Tributada integralmente"), (icmsCst.Value, icmsCst.Description));
            var csosn = tables.FindCsosn("101").Value;
            Assert.Equal(("101", true, "Tributada com permissão de crédito"), (csosn.Value, csosn.AllowsCredit, csosn.Description));
            var rate = tables.FindInternalIcmsRate("RJ", day).Value;
            Assert.Equal(("RJ", 20m, 2m), (rate.State, rate.Rate, rate.PovertyFund));
            var cfop = tables.FindCfop("5102").Value;
            Assert.Equal(("5102", "Venda de mercadoria adquirida ou recebida de terceiros"), (cfop.Value, cfop.Description));
            var cest = tables.FindCest("0100100").Value;
            Assert.Equal("0100100", cest.Value);
            Assert.Equal(new[] { "38151210", "3815129" }, cest.NcmPrefixes);
            Assert.StartsWith("Catalisadores em colmeia", cest.Description, StringComparison.Ordinal);
            var annex = tables.FindSimplesNacionalBrackets(SimplesNacionalAnnex.III, day).Value;
            Assert.Equal((360000m, 11.20m, 9360m), (annex[1].UpperLimit, annex[1].Rate, annex[1].Deduction));
            var ibsCbsCst = tables.FindIbsCbsCst("515").Value;
            Assert.Equal(("515", new Validity(new DateTime(2026, 1, 1)), "Diferimento com redução de alíquota"), (ibsCbsCst.Value, ibsCbsCst.Validity, ibsCbsCst.Description));
            Assert.Equal(
                (GroupRequirement.Required, GroupRequirement.Required, GroupRequirement.Forbidden, GroupRequirement.Forbidden),
                (ibsCbsCst.Reduction, ibsCbsCst.Deferral, ibsCbsCst.Monophasic, ibsCbsCst.CreditTransfer));
            var mono = tables.FindIbsCbsCst("620").Value;
            Assert.Equal((GroupRequirement.Required, GroupRequirement.Forbidden), (mono.Monophasic, mono.CreditTransfer));
            Assert.Equal(GroupRequirement.Required, tables.FindIbsCbsCst("800").Value.CreditTransfer);
            var classTrib = tables.FindClassTrib("200025").Value;
            Assert.Equal(("200025", new Validity(new DateTime(2026, 1, 1))), (classTrib.Value, classTrib.Validity));
            Assert.Equal((100m, 60m, 60m), (classTrib.CbsReduction, classTrib.IbsStateReduction, classTrib.IbsCityReduction));
            Assert.Equal(new[] { 91 }, classTrib.DocumentModels);
            Assert.StartsWith("Fornecimento dos serviços de educação", classTrib.Description, StringComparison.Ordinal);
            var rates = tables.FindIbsCbsRates(day).Value;
            Assert.Equal(((decimal?)0.9m, 0.1m, 0m), (rates.Cbs, rates.IbsState, rates.IbsCity));
            var later = tables.FindIbsCbsRates(new DateTime(2027, 6, 1)).Value;
            Assert.Equal(((decimal?)null, 0.05m, 0.05m), (later.Cbs, later.IbsState, later.IbsCity));
            Assert.Equal(0.9m, tables.FindTransitionFactor(new DateTime(2029, 6, 1)).Value);
            Assert.True(tables.IsSubjectToSelectiveTax("22021000", new DateTime(2027, 1, 1)).Value);
            Assert.False(tables.IsSubjectToSelectiveTax("22021000", new DateTime(2026, 12, 31)).Value);
        }

        [Fact]
        public void FindAgreement_CodigoEUfQueSeConcatenamIgual_NaoMisturaOsConvenios()
        {
            var provider = new MapTableProvider().With("convenios", "codigo;uf;inicio;fim;descricao\nAB;C;2018-01-01;;Primeiro\nA;BC;2018-01-01;;Segundo");
            var tables = new TaxTables(provider);

            Assert.Equal("Primeiro", tables.FindAgreement("AB", "C", new DateTime(2020, 1, 1)).Value.Description);
            Assert.Equal("Segundo", tables.FindAgreement("A", "BC", new DateTime(2020, 1, 1)).Value.Description);
        }

        [Fact]
        public void FindSimplesNacionalActivity_SituacaoComCaixaDiferente_LancaExcecao()
        {
            var tables = new TaxTables(new MapTableProvider().With("simples-cnae", "subclasse;situacao\n1220401;impeding"));

            Assert.Throws<ArgumentException>(() => tables.FindSimplesNacionalActivity("1220401"));
        }

        [Fact]
        public void For_RendimentoIgualAoLimiteParcial_AindaAplicaAReducaoParcial()
        {
            var provider = new MapTableProvider().With("irrf-reducao", "inicio;fim;limite_total;reducao_maxima;limite_parcial;constante;coeficiente\n2020-01-01;;1000;100;2000;300;0.1");
            var reduction = new TaxTables(provider).FindIncomeTaxReduction(new DateTime(2024, 1, 1)).Value;

            Assert.Equal(100m, reduction.For(2000m));
            Assert.Equal(0m, reduction.For(2000.01m));
        }

        [Fact]
        public void Monthly_TabelaDescontinuaNoLimiteDaFaixa_UsaAFaixaDoLimite()
        {
            var provider = new MapTableProvider().With("irrf-tabela", "inicio;fim;faixa;limite;aliquota;deducao\n2020-01-01;;1;1000.00;10;50\n2020-01-01;;2;;20;0");
            var calculator = new IncomeTaxCalculator(new TaxTables(provider));

            Assert.Equal(50m, calculator.Monthly(1000m, 0m, new DateTime(2024, 1, 1)).Value.GrossTax);
            Assert.Equal(200m, calculator.Monthly(1000.01m, 0m, new DateTime(2024, 1, 1)).Value.GrossTax);
        }
    }
}
