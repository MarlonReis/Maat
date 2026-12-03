using System;
using MaatLib.Tax.ReceitaFederal;
using Xunit;

namespace MaatLib.Tax.Tests.Extensions
{
    public class ReceitaFederalTaxRulesTests
    {
        private static readonly FixedClock Today = new FixedClock(new DateTime(2026, 12, 3));

        [Fact]
        public void Ncm_CodigoDaTipi_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("8471.30.12", b => b.Ncm());
            Check.Valid<string?>(null, b => b.Ncm());
            Check.Overloads<string?>("84713099", NcmErrorCodes.Invalid, "O campo Value deve ser uma NCM de 8 dígitos existente na TIPI.", (b, m, c) => b.Ncm(m, c), (b, m, c) => b.Ncm(m, c));
        }

        [Fact]
        public void ExTipi_ExDaNcm_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("01", b => b.ExTipi(x => x.Other), "0305.71.00");
            Check.Valid<string?>("1", b => b.ExTipi(x => x.Other), "03057100");
            Check.Valid<string?>(null, b => b.ExTipi(x => x.Other), "03057100");
            Check.Valid<string?>("9", b => b.ExTipi(x => x.Other), null!);
            Check.Overloads<string?>("9", NcmErrorCodes.ExTipi, "O campo Value deve ser um Ex-TIPI existente para a NCM 03057100.", (b, m, c) => b.ExTipi(x => x.Other, m, c), (b, m, c) => b.ExTipi(x => x.Other, m, c), "03057100");
            Check.ThrowsNull("ncm", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).ExTipi(null!));
            Check.ThrowsNull("ncm", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).ExTipi(null!, _ => "m"));
        }

        [Fact]
        public void IpiCst_CodigoDaTabela_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("50", b => b.IpiCst());
            Check.Valid<string?>(null, b => b.IpiCst());
            Check.Overloads<string?>("06", CstErrorCodes.Ipi, "O campo Value deve ser um CST do IPI válido.", (b, m, c) => b.IpiCst(m, c), (b, m, c) => b.IpiCst(m, c));
        }

        [Fact]
        public void IpiLegalFramework_CodigoDaTabela_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("999", b => b.IpiLegalFramework());
            Check.Valid<string?>(null, b => b.IpiLegalFramework());
            Check.Overloads<string?>("000", CstErrorCodes.IpiLegalFramework, "O campo Value deve ser um código de enquadramento legal do IPI válido.", (b, m, c) => b.IpiLegalFramework(m, c), (b, m, c) => b.IpiLegalFramework(m, c));
        }

        [Theory]
        [InlineData("001", "04", true)]
        [InlineData("001", " 54 ", true)]
        [InlineData("001", "50", false)]
        [InlineData("999", "50", true)]
        [InlineData("000", "50", true)]
        [InlineData("001", null, true)]
        [InlineData(null, "50", true)]
        public void MatchesIpiCst_EnquadramentoECst_ConfereOGrupo(string? framework, string? cst, bool valid) =>
            Assert.Equal(valid, Check.Run(framework, b => b.MatchesIpiCst(_ => cst)).IsSuccess);

        [Fact]
        public void MatchesIpiCst_Sobrecargas_ValidaCodigoMensagemECampo()
        {
            Check.Overloads<string?>("001", CstErrorCodes.IpiFrameworkMismatch, "O campo Value deve ser um enquadramento legal compatível com o CST do IPI 50.", (b, m, c) => b.MatchesIpiCst(x => x.Other, m, c), (b, m, c) => b.MatchesIpiCst(x => x.Other, m, c), "50");
            Check.ThrowsNull("cst", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).MatchesIpiCst(null!));
            Check.ThrowsNull("cst", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).MatchesIpiCst(null!, _ => "m"));
        }

        [Fact]
        public void PisCofinsCst_CodigoDaTabela_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("01", b => b.PisCofinsCst());
            Check.Valid<string?>(null, b => b.PisCofinsCst());
            Check.Overloads<string?>("10", CstErrorCodes.PisCofins, "O campo Value deve ser um CST do PIS/COFINS válido.", (b, m, c) => b.PisCofinsCst(m, c), (b, m, c) => b.PisCofinsCst(m, c));
        }

        [Theory]
        [InlineData("001", "04", true)]
        [InlineData("101", "04", true)]
        [InlineData("101", "06", true)]
        [InlineData("001", "06", false)]
        [InlineData("999", "04", false)]
        [InlineData("123", "01", true)]
        [InlineData("123", "XX", true)]
        [InlineData("123", null, true)]
        [InlineData(null, "04", true)]
        public void NatureOfRevenue_CodigoECst_ProcuraNasTabelasDoCst(string? nature, string? cst, bool valid) =>
            Assert.Equal(valid, Check.Run(nature, b => b.NatureOfRevenue(_ => cst)).IsSuccess);

        [Fact]
        public void NatureOfRevenue_Sobrecargas_ValidaCodigoMensagemECampo()
        {
            Check.Overloads<string?>("001", CstErrorCodes.NatureOfRevenue, "O campo Value deve ser uma natureza da receita das tabelas exigidas pelo CST 06.", (b, m, c) => b.NatureOfRevenue(x => x.Other, m, c), (b, m, c) => b.NatureOfRevenue(x => x.Other, m, c), "06");
            Check.ThrowsNull("cst", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).NatureOfRevenue(null!));
            Check.ThrowsNull("cst", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).NatureOfRevenue(null!, _ => "m"));
        }

        [Fact]
        public void DarfRevenueCode_CodigoDaTabela_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("0561", b => b.DarfRevenueCode());
            Check.Valid<string?>(null, b => b.DarfRevenueCode());
            Check.Overloads<string?>("9999", ReceitaFederalErrorCodes.DarfCode, "O campo Value deve ser um código de receita do DARF válido.", (b, m, c) => b.DarfRevenueCode(m, c), (b, m, c) => b.DarfRevenueCode(m, c));
        }

        [Fact]
        public void DarfPayable_ValorMinimo_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value é menor que o valor mínimo de um DARF (R$ 10); acumule-o para o próximo período.";
            Check.Valid(10m, b => b.DarfPayable());
            Check.Valid<decimal?>(10.01m, b => b.DarfPayable());
            Check.Valid<decimal?>(null, b => b.DarfPayable());
            Check.Overloads(9.99m, ReceitaFederalErrorCodes.DarfMinimum, message, (b, m, c) => b.DarfPayable(m, c), (b, m, c) => b.DarfPayable(m, c));
            Check.Overloads<decimal?>(0m, ReceitaFederalErrorCodes.DarfMinimum, message, (b, m, c) => b.DarfPayable(m, c), (b, m, c) => b.DarfPayable(m, c));
        }

        [Theory]
        [InlineData(TaxRegime.PresumedProfit, 78000000, true)]
        [InlineData(TaxRegime.PresumedProfit, 78000000.01, false)]
        [InlineData(TaxRegime.SimplesNacional, 4800000, true)]
        [InlineData(TaxRegime.SimplesNacional, 4800000.01, false)]
        [InlineData(TaxRegime.RealProfit, 1000000000, true)]
        [InlineData(TaxRegime.ArbitratedProfit, 1000000000, true)]
        public void AdmitsRevenue_RegimeEReceita_ConfereOLimite(TaxRegime regime, double revenue, bool valid)
        {
            Assert.Equal(valid, Check.Run(regime, b => b.AdmitsRevenue(_ => (decimal)revenue, Today)).IsSuccess);
            Assert.Equal(valid, Check.Run<TaxRegime?>(regime, b => b.AdmitsRevenue(_ => (decimal)revenue, Today)).IsSuccess);
            Assert.Equal(valid, Check.Run(regime, b => b.AdmitsRevenue(_ => (decimal)revenue)).IsSuccess);
        }

        [Fact]
        public void AdmitsRevenue_SemReceitaOuSemTabela_Aceita()
        {
            Check.Valid(TaxRegime.PresumedProfit, b => b.AdmitsRevenue(_ => null));
            Check.Valid<TaxRegime?>(null, b => b.AdmitsRevenue(_ => 1e12m));
            Check.Valid(TaxRegime.SimplesNacional, b => b.AdmitsRevenue(_ => 1e12m, new FixedClock(new DateTime(2017, 12, 31))));
        }

        [Fact]
        public void AdmitsRevenue_Sobrecargas_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value não admite a receita bruta anual de 78000000.01.";
            Check.Overloads(TaxRegime.PresumedProfit, ReceitaFederalErrorCodes.Regime, message, (b, m, c) => b.AdmitsRevenue(_ => 78000000.01m, m, c), (b, m, c) => b.AdmitsRevenue(_ => 78000000.01m, m, c));
            Check.Overloads(TaxRegime.PresumedProfit, ReceitaFederalErrorCodes.Regime, message, (b, m, c) => b.AdmitsRevenue(_ => 78000000.01m, Today, m, c), (b, m, c) => b.AdmitsRevenue(_ => 78000000.01m, Today, m, c));
            Check.Overloads<TaxRegime?>(TaxRegime.PresumedProfit, ReceitaFederalErrorCodes.Regime, message, (b, m, c) => b.AdmitsRevenue(_ => 78000000.01m, m, c), (b, m, c) => b.AdmitsRevenue(_ => 78000000.01m, m, c));
            Check.Overloads<TaxRegime?>(TaxRegime.PresumedProfit, ReceitaFederalErrorCodes.Regime, message, (b, m, c) => b.AdmitsRevenue(_ => 78000000.01m, Today, m, c), (b, m, c) => b.AdmitsRevenue(_ => 78000000.01m, Today, m, c));
            var builder = Maat.For(new Box<TaxRegime>(TaxRegime.RealProfit)).Field(x => x.Value);
            Check.ThrowsNull("revenue", () => builder.AdmitsRevenue(null!));
            Check.ThrowsNull("clock", () => builder.AdmitsRevenue(_ => 1m, (MaatLib.Time.IClock)null!));
            Check.ThrowsNull("clock", () => builder.AdmitsRevenue(_ => 1m, null!, _ => "m"));
        }
    }
}
