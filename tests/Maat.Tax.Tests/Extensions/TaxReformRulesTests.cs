using System;
using MaatLib.Tax.TaxReform;
using Xunit;

namespace MaatLib.Tax.Tests.Extensions
{
    public class TaxReformRulesTests
    {
        private static readonly DateTime Year2026 = new DateTime(2026, 6, 1);

        [Fact]
        public void IbsCbsCst_CodigoDaTabela_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("000", b => b.IbsCbsCst());
            Check.Valid<string?>(null, b => b.IbsCbsCst());
            Check.Overloads<string?>("999", IbsCbsErrorCodes.Cst, "O campo Value deve ser um CST do IBS e da CBS válido.", (b, m, c) => b.IbsCbsCst(m, c), (b, m, c) => b.IbsCbsCst(m, c));
        }

        [Fact]
        public void ClassTrib_CodigoDaTabela_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("000001", b => b.ClassTrib());
            Check.Valid<string?>(null, b => b.ClassTrib());
            Check.Overloads<string?>("999999", IbsCbsErrorCodes.ClassTrib, "O campo Value deve ser um código de classificação tributária (cClassTrib) válido.", (b, m, c) => b.ClassTrib(m, c), (b, m, c) => b.ClassTrib(m, c));
        }

        [Theory]
        [InlineData("011001", "011", true)]
        [InlineData("011001", " 011 ", true)]
        [InlineData("011001", "01", false)]
        [InlineData("011001", "0110", false)]
        [InlineData("011001", "000", false)]
        [InlineData("011001", null, true)]
        [InlineData(null, "000", true)]
        public void MatchesCst_ClassTribECst_ConfereOPrefixo(string? classTrib, string? cst, bool valid) =>
            Assert.Equal(valid, Check.Run(classTrib, b => b.MatchesCst(_ => cst)).IsSuccess);

        [Fact]
        public void MatchesCst_Sobrecargas_ValidaCodigoMensagemECampo()
        {
            Check.Overloads<string?>("000001", IbsCbsErrorCodes.ClassTribMismatch, "O campo Value deve começar pelo CST 011.", (b, m, c) => b.MatchesCst(x => x.Other, m, c), (b, m, c) => b.MatchesCst(x => x.Other, m, c), "011");
            Check.ThrowsNull("cst", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).MatchesCst(null!));
            Check.ThrowsNull("cst", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).MatchesCst(null!, _ => "m"));
        }

        [Theory]
        [InlineData("011001", 94, true)]
        [InlineData("011001", 55, false)]
        [InlineData("200003", 65, true)]
        [InlineData("999999", 55, true)]
        [InlineData(null, 55, true)]
        public void AllowedInDocument_ModeloDoDocumento_ConfereOsModelosDaClassificacao(string? classTrib, int model, bool valid) =>
            Assert.Equal(valid, Check.Run(classTrib, b => b.AllowedInDocument(model)).IsSuccess);

        [Fact]
        public void AllowedInDocument_Sobrecargas_ValidaCodigoMensagemECampo() =>
            Check.Overloads<string?>("011001", IbsCbsErrorCodes.Document, "O campo Value não é aceito no modelo de documento 55.", (b, m, c) => b.AllowedInDocument(55, m, c), (b, m, c) => b.AllowedInDocument(55, m, c));

        [Theory]
        [InlineData(TaxReformTribute.Cbs, 0.9, true)]
        [InlineData(TaxReformTribute.Cbs, 0.1, false)]
        [InlineData(TaxReformTribute.IbsState, 0.1, true)]
        [InlineData(TaxReformTribute.IbsState, 0, false)]
        [InlineData(TaxReformTribute.IbsCity, 0, true)]
        [InlineData(TaxReformTribute.IbsCity, 0.1, false)]
        public void LegalRate_TributoEAno_ConfereAAliquotaDaLei(TaxReformTribute tribute, double rate, bool valid)
        {
            Assert.Equal(valid, Check.Run((decimal)rate, b => b.LegalRate(tribute, _ => Year2026)).IsSuccess);
            Assert.Equal(valid, Check.Run<decimal?>((decimal)rate, b => b.LegalRate(tribute, _ => Year2026)).IsSuccess);
        }

        [Fact]
        public void LegalRate_SemDataOuSemAliquotaFixada_Aceita()
        {
            Check.Valid(5m, b => b.LegalRate(TaxReformTribute.Cbs, _ => null));
            Check.Valid(5m, b => b.LegalRate(TaxReformTribute.Cbs, _ => new DateTime(2027, 1, 1)));
            Check.Valid(5m, b => b.LegalRate(TaxReformTribute.Cbs, _ => new DateTime(2025, 1, 1)));
            Check.Valid<decimal?>(null, b => b.LegalRate(TaxReformTribute.Cbs, _ => Year2026));
            Check.Invalid(0.1m, b => b.LegalRate(TaxReformTribute.IbsState, _ => new DateTime(2027, 1, 1)), IbsCbsErrorCodes.Rate);
        }

        [Fact]
        public void LegalRate_Sobrecargas_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value deve ser a alíquota fixada em lei para a data (0.9%).";
            Check.Overloads(1m, IbsCbsErrorCodes.Rate, message, (b, m, c) => b.LegalRate(TaxReformTribute.Cbs, _ => Year2026, m, c), (b, m, c) => b.LegalRate(TaxReformTribute.Cbs, _ => Year2026, m, c));
            Check.Overloads<decimal?>(1m, IbsCbsErrorCodes.Rate, message, (b, m, c) => b.LegalRate(TaxReformTribute.Cbs, _ => Year2026, m, c), (b, m, c) => b.LegalRate(TaxReformTribute.Cbs, _ => Year2026, m, c));
            Check.ThrowsNull("date", () => Maat.For(new Box<decimal>(1m)).Field(x => x.Value).LegalRate(TaxReformTribute.Cbs, null!));
            Check.ThrowsNull("date", () => Maat.For(new Box<decimal?>(1m)).Field(x => x.Value).LegalRate(TaxReformTribute.Cbs, null!, _ => "m"));
        }

        [Theory]
        [InlineData("200025", TaxReformTribute.Cbs, 100, true)]
        [InlineData("200025", TaxReformTribute.Cbs, 60, false)]
        [InlineData("200025", TaxReformTribute.IbsState, 60, true)]
        [InlineData("200025", TaxReformTribute.IbsCity, 60, true)]
        [InlineData("200025", TaxReformTribute.IbsCity, 100, false)]
        [InlineData("999999", TaxReformTribute.Cbs, 7, true)]
        [InlineData(null, TaxReformTribute.Cbs, 7, true)]
        public void MatchesClassTribReduction_ClassificacaoETributo_ConfereAReducao(string? classTrib, TaxReformTribute tribute, double reduction, bool valid)
        {
            Assert.Equal(valid, Check.Run((decimal)reduction, b => b.MatchesClassTribReduction(_ => classTrib, tribute)).IsSuccess);
            Assert.Equal(valid, Check.Run<decimal?>((decimal)reduction, b => b.MatchesClassTribReduction(_ => classTrib, tribute)).IsSuccess);
        }

        [Fact]
        public void MatchesClassTribReduction_Sobrecargas_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value deve ser o percentual de redução previsto para a classificação tributária (60%).";
            Check.Valid<decimal?>(null, b => b.MatchesClassTribReduction(_ => "011001", TaxReformTribute.Cbs));
            Check.Overloads(30m, IbsCbsErrorCodes.Reduction, message, (b, m, c) => b.MatchesClassTribReduction(_ => "011001", TaxReformTribute.Cbs, m, c), (b, m, c) => b.MatchesClassTribReduction(_ => "011001", TaxReformTribute.Cbs, m, c));
            Check.Overloads<decimal?>(30m, IbsCbsErrorCodes.Reduction, message, (b, m, c) => b.MatchesClassTribReduction(_ => "011001", TaxReformTribute.Cbs, m, c), (b, m, c) => b.MatchesClassTribReduction(_ => "011001", TaxReformTribute.Cbs, m, c));
            Check.ThrowsNull("classTrib", () => Maat.For(new Box<decimal>(1m)).Field(x => x.Value).MatchesClassTribReduction(null!, TaxReformTribute.Cbs));
            Check.ThrowsNull("classTrib", () => Maat.For(new Box<decimal?>(1m)).Field(x => x.Value).MatchesClassTribReduction(null!, TaxReformTribute.Cbs, _ => "m"));
        }

        [Theory]
        [InlineData(1000.0, 0.9, 60.0, 3.6, true)]
        [InlineData(1000.0, 0.9, 60.0, 3.61, false)]
        [InlineData(1000.0, 0.9, null, 9, true)]
        [InlineData(1000.0, 0.9, null, 3.6, false)]
        [InlineData(null, 0.9, 60.0, 1, true)]
        [InlineData(1000.0, null, 60.0, 1, true)]
        [InlineData(1000.0, 101.0, null, 1, true)]
        public void MatchesComputedAmount_BaseAliquotaEReducao_ConfereOValor(double? taxBase, double? rate, double? reduction, double amount, bool valid)
        {
            Assert.Equal(valid, Check.Run((decimal)amount, b => b.MatchesComputedAmount(_ => (decimal?)taxBase, _ => (decimal?)rate, _ => (decimal?)reduction)).IsSuccess);
            Assert.Equal(valid, Check.Run<decimal?>((decimal)amount, b => b.MatchesComputedAmount(_ => (decimal?)taxBase, _ => (decimal?)rate, _ => (decimal?)reduction)).IsSuccess);
        }

        [Fact]
        public void MatchesComputedAmount_Sobrecargas_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value difere do valor calculado (3.6).";
            Check.Valid<decimal?>(null, b => b.MatchesComputedAmount(_ => 1000m, _ => 0.9m, _ => 60m));
            Check.Overloads(3m, IbsCbsErrorCodes.Amount, message, (b, m, c) => b.MatchesComputedAmount(_ => 1000m, _ => 0.9m, _ => 60m, m, c), (b, m, c) => b.MatchesComputedAmount(_ => 1000m, _ => 0.9m, _ => 60m, m, c));
            Check.Overloads<decimal?>(3m, IbsCbsErrorCodes.Amount, message, (b, m, c) => b.MatchesComputedAmount(_ => 1000m, _ => 0.9m, _ => 60m, m, c), (b, m, c) => b.MatchesComputedAmount(_ => 1000m, _ => 0.9m, _ => 60m, m, c));
            var builder = Maat.For(new Box<decimal>(1m)).Field(x => x.Value);
            Check.ThrowsNull("taxBase", () => builder.MatchesComputedAmount(null!, _ => 1m, _ => 1m));
            Check.ThrowsNull("rate", () => builder.MatchesComputedAmount(_ => 1m, null!, _ => 1m));
            Check.ThrowsNull("reduction", () => builder.MatchesComputedAmount(_ => 1m, _ => 1m, null!));
        }

        [Theory]
        [InlineData("011", IbsCbsGroup.Reduction, "grupo", true)]
        [InlineData("011", IbsCbsGroup.Reduction, null, false)]
        [InlineData("000", IbsCbsGroup.Reduction, "grupo", false)]
        [InlineData("000", IbsCbsGroup.Reduction, null, true)]
        [InlineData("510", IbsCbsGroup.Deferral, "grupo", true)]
        [InlineData("510", IbsCbsGroup.Deferral, null, false)]
        [InlineData("620", IbsCbsGroup.Monophasic, null, false)]
        [InlineData("620", IbsCbsGroup.Monophasic, "grupo", true)]
        [InlineData("800", IbsCbsGroup.CreditTransfer, null, false)]
        [InlineData("800", IbsCbsGroup.CreditTransfer, "grupo", true)]
        [InlineData("800", IbsCbsGroup.Reduction, "grupo", false)]
        [InlineData("999", IbsCbsGroup.Reduction, "grupo", true)]
        [InlineData(null, IbsCbsGroup.Reduction, "grupo", true)]
        public void GroupRequiredByCst_CstEGrupo_ExigeOuVedaOGrupo(string? cst, IbsCbsGroup group, string? value, bool valid) =>
            Assert.Equal(valid, Check.Run(value, b => b.GroupRequiredByCst(_ => cst, group)).IsSuccess);

        [Fact]
        public void GroupRequiredByCst_Sobrecargas_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value está em desacordo com o CST 000 (grupo obrigatório ausente ou vedado informado).";
            Check.Overloads<string?>("grupo", IbsCbsErrorCodes.Group, message, (b, m, c) => b.GroupRequiredByCst(_ => "000", IbsCbsGroup.Reduction, m, c), (b, m, c) => b.GroupRequiredByCst(_ => "000", IbsCbsGroup.Reduction, m, c));
            Check.Overloads<decimal?>(1m, IbsCbsErrorCodes.Group, message, (b, m, c) => b.GroupRequiredByCst(_ => "000", IbsCbsGroup.Deferral, m, c), (b, m, c) => b.GroupRequiredByCst(_ => "000", IbsCbsGroup.Deferral, m, c));
            Check.ThrowsNull("cst", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).GroupRequiredByCst(null!, IbsCbsGroup.Reduction));
            Check.ThrowsNull("cst", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).GroupRequiredByCst(null!, IbsCbsGroup.Reduction, _ => "m"));
        }

        [Theory]
        [InlineData("2203.00.00", 2027, null, false)]
        [InlineData("22030000", 2027, "grupo", true)]
        [InlineData("22030000", 2026, null, true)]
        [InlineData("84713012", 2027, null, true)]
        [InlineData(null, 2027, null, true)]
        public void RequiredForSelectiveTax_NcmEData_ExigeOGrupoDoImpostoSeletivo(string? ncm, int year, string? value, bool valid) =>
            Assert.Equal(valid, Check.Run(value, b => b.RequiredForSelectiveTax(_ => ncm, _ => new DateTime(year, 6, 1))).IsSuccess);

        [Fact]
        public void RequiredForSelectiveTax_Sobrecargas_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value é obrigatório porque a NCM 22030000 está sujeita ao Imposto Seletivo.";
            Check.Valid<string?>(null, b => b.RequiredForSelectiveTax(_ => "22030000", _ => null));
            Check.Overloads<string?>(null, IbsCbsErrorCodes.SelectiveTax, message, (b, m, c) => b.RequiredForSelectiveTax(_ => "22030000", _ => new DateTime(2027, 1, 1), m, c), (b, m, c) => b.RequiredForSelectiveTax(_ => "22030000", _ => new DateTime(2027, 1, 1), m, c));
            Check.Overloads<decimal?>(null, IbsCbsErrorCodes.SelectiveTax, message, (b, m, c) => b.RequiredForSelectiveTax(_ => "22030000", _ => new DateTime(2027, 1, 1), m, c), (b, m, c) => b.RequiredForSelectiveTax(_ => "22030000", _ => new DateTime(2027, 1, 1), m, c));
            var builder = Maat.For(new Box<string?>("1")).Field(x => x.Value);
            Check.ThrowsNull("ncm", () => builder.RequiredForSelectiveTax(null!, _ => null));
            Check.ThrowsNull("date", () => builder.RequiredForSelectiveTax(_ => "1", null!));
        }

        [Fact]
        public void ReductionFor_TabelaPropria_EscolheOTributo()
        {
            var provider = new MapTableProvider().With("ibscbs-classtrib", "codigo;cst;inicio;fim;reducao_cbs;reducao_ibs_uf;reducao_ibs_mun;modelos;descricao\n900001;900;2026-01-01;;10;20;30;55;Teste");
            var code = new TaxTables(provider).FindClassTrib("900001").Value;

            Assert.Equal(10m, code.ReductionFor(TaxReformTribute.Cbs));
            Assert.Equal(20m, code.ReductionFor(TaxReformTribute.IbsState));
            Assert.Equal(30m, code.ReductionFor(TaxReformTribute.IbsCity));
        }

        [Fact]
        public void RequirementFor_TabelaPropria_EscolheOGrupo()
        {
            var provider = new MapTableProvider().With("ibscbs-cst", "codigo;inicio;fim;descricao;gRed;gDif;gIBSCBSMono;gTransfCred\n900;2026-01-01;;Teste;obrigatorio;opcional;vedado;obrigatorio\n901;2026-01-01;;Teste;vedado;obrigatorio;opcional;vedado");
            var tables = new TaxTables(provider);
            var first = tables.FindIbsCbsCst("900").Value;
            var second = tables.FindIbsCbsCst("901").Value;

            Assert.Equal(GroupRequirement.Required, first.RequirementFor(IbsCbsGroup.Reduction));
            Assert.Equal(GroupRequirement.Optional, first.RequirementFor(IbsCbsGroup.Deferral));
            Assert.Equal(GroupRequirement.Forbidden, first.RequirementFor(IbsCbsGroup.Monophasic));
            Assert.Equal(GroupRequirement.Required, first.RequirementFor(IbsCbsGroup.CreditTransfer));
            Assert.Equal(GroupRequirement.Forbidden, second.RequirementFor(IbsCbsGroup.Reduction));
            Assert.Equal(GroupRequirement.Required, second.RequirementFor(IbsCbsGroup.Deferral));
            Assert.Equal(GroupRequirement.Optional, second.RequirementFor(IbsCbsGroup.Monophasic));
            Assert.Equal(GroupRequirement.Forbidden, second.RequirementFor(IbsCbsGroup.CreditTransfer));
        }

        [Fact]
        public void RateFor_Ano2026_EscolheOTributo()
        {
            var rates = new TaxReformRates().For(Year2026).Value;

            Assert.Equal(0.9m, rates.RateFor(TaxReformTribute.Cbs));
            Assert.Equal(0.1m, rates.RateFor(TaxReformTribute.IbsState));
            Assert.Equal(0m, rates.RateFor(TaxReformTribute.IbsCity));
            Assert.Null(new TaxReformRates().For(new DateTime(2027, 1, 1)).Value.RateFor(TaxReformTribute.Cbs));
        }
    }
}
