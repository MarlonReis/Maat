using System;
using MaatLib.Tax.TaxReform;
using Xunit;

namespace MaatLib.Tax.Tests.TaxReform
{
    public class IbsCbsCodeTests
    {
        [Theory]
        [InlineData("000", GroupRequirement.Forbidden, GroupRequirement.Forbidden, GroupRequirement.Forbidden, GroupRequirement.Forbidden)]
        [InlineData("011", GroupRequirement.Required, GroupRequirement.Forbidden, GroupRequirement.Forbidden, GroupRequirement.Forbidden)]
        [InlineData("510", GroupRequirement.Forbidden, GroupRequirement.Required, GroupRequirement.Forbidden, GroupRequirement.Forbidden)]
        [InlineData("515", GroupRequirement.Required, GroupRequirement.Required, GroupRequirement.Forbidden, GroupRequirement.Forbidden)]
        [InlineData("620", GroupRequirement.Forbidden, GroupRequirement.Forbidden, GroupRequirement.Required, GroupRequirement.Forbidden)]
        [InlineData("800", GroupRequirement.Forbidden, GroupRequirement.Forbidden, GroupRequirement.Forbidden, GroupRequirement.Required)]
        public void IbsCbsCstCreate_Codigo_InformaOsGrupos(string code, GroupRequirement reduction, GroupRequirement deferral, GroupRequirement monophasic, GroupRequirement transfer)
        {
            var cst = IbsCbsCst.Create(code).Value;

            Assert.Equal(reduction, cst.Reduction);
            Assert.Equal(deferral, cst.Deferral);
            Assert.Equal(monophasic, cst.Monophasic);
            Assert.Equal(transfer, cst.CreditTransfer);
            Assert.Equal(new DateTime(2026, 1, 1), cst.Validity.Start);
            Assert.Null(cst.Validity.End);
            Assert.True(IbsCbsCst.IsValid(code));
        }

        [Fact]
        public void IbsCbsCstCreate_CodigoInexistente_DevolveErro()
        {
            Assert.Equal("Tributação integral", IbsCbsCst.Create("000").Value.Description);
            Assert.Equal(new Error(IbsCbsErrorCodes.Cst, "O CST do IBS e da CBS 999 não existe na tabela oficial."), Assert.Single(IbsCbsCst.Create("999").Errors));
            Assert.False(IbsCbsCst.IsValid(null));
            Check.ThrowsNull("tables", () => IbsCbsCst.Create("000", null!));
        }

        [Fact]
        public void ClassTribCreate_Codigo_InformaReducoesEModelos()
        {
            var code = ClassTrib.Create("011001").Value;

            Assert.Equal("011", code.Cst);
            Assert.Equal(60m, code.CbsReduction);
            Assert.Equal(60m, code.IbsStateReduction);
            Assert.Equal(60m, code.IbsCityReduction);
            Assert.Equal(new[] { 94 }, code.DocumentModels);
            Assert.True(code.IsAllowedIn(94));
            Assert.False(code.IsAllowedIn(55));
            Assert.Equal("Planos de assistência funerária.", code.Description);
            Assert.Equal(new DateTime(2026, 1, 1), code.Validity.Start);
            Assert.True(ClassTrib.IsValid("011001"));
        }

        [Fact]
        public void ClassTribCreate_VariosModelos_LeTodos()
        {
            var code = ClassTrib.Create("200003").Value;

            Assert.Equal(new[] { 55, 65, 96 }, code.DocumentModels);
            Assert.Equal(100m, code.CbsReduction);
        }

        [Fact]
        public void ClassTribCreate_CodigoInexistente_DevolveErro()
        {
            Assert.Equal(new Error(IbsCbsErrorCodes.ClassTrib, "O código de classificação tributária (cClassTrib) 999999 não existe na tabela oficial."), Assert.Single(ClassTrib.Create("999999").Errors));
            Assert.False(ClassTrib.IsValid(null));
            Check.ThrowsNull("tables", () => ClassTrib.Create("000001", null!));
        }
    }

    public class TaxReformRatesTests
    {
        [Theory]
        [InlineData(1000, 0.9, 0, 9)]
        [InlineData(1000, 0.9, 60, 3.6)]
        [InlineData(1000, 0.9, 100, 0)]
        [InlineData(1000, 100, 0, 1000)]
        [InlineData(0, 0.9, 0, 0)]
        [InlineData(1, 0.5, 0, 0.01)]
        [InlineData(1000, 0, 0, 0)]
        [InlineData(333.33, 26.5, 30, 61.83)]
        public void Compute_BaseAliquotaEReducao_CalculaOTributo(double taxBase, double rate, double reduction, double expected) =>
            Assert.Equal((decimal)expected, TaxReformRates.Compute((decimal)taxBase, (decimal)rate, (decimal)reduction).Value);

        [Theory]
        [InlineData(-0.01, 1, 0, "taxBase")]
        [InlineData(1, -0.01, 0, "rate")]
        [InlineData(1, 100.01, 0, "rate")]
        [InlineData(1, 1, -0.01, "reduction")]
        [InlineData(1, 1, 100.01, "reduction")]
        public void Compute_ForaDoIntervalo_DevolveErro(double taxBase, double rate, double reduction, string parameter)
        {
            var error = Assert.Single(TaxReformRates.Compute((decimal)taxBase, (decimal)rate, (decimal)reduction).Errors);

            Assert.Equal(IbsCbsErrorCodes.Amount, error.Code);
            Assert.Contains(" informado em " + parameter + " ", error.Message, StringComparison.Ordinal);
        }

        [Fact]
        public void Deferred_ImpostoEPercentual_CalculaODiferimento()
        {
            Assert.Equal(50m, TaxReformRates.Deferred(100m, 50m).Value);
            Assert.Equal(100m, TaxReformRates.Deferred(100m, 100m).Value);
            Assert.Equal(0m, TaxReformRates.Deferred(100m, 0m).Value);
            Assert.Equal(0m, TaxReformRates.Deferred(0m, 10m).Value);
            Assert.Equal(0.01m, TaxReformRates.Deferred(0.05m, 10m).Value);
            Assert.Contains("tax", TaxReformRates.Deferred(-0.01m, 1m).Errors[0].Message, StringComparison.Ordinal);
            Assert.Contains("deferral", TaxReformRates.Deferred(1m, -0.01m).Errors[0].Message, StringComparison.Ordinal);
            Assert.Contains("deferral", TaxReformRates.Deferred(1m, 100.01m).Errors[0].Message, StringComparison.Ordinal);
            Assert.Equal(IbsCbsErrorCodes.Amount, TaxReformRates.Deferred(1m, 100.01m).Errors[0].Code);
        }

        [Fact]
        public void For_AnoDeTeste2026_DevolveAsAliquotasDaLc214()
        {
            var rates = new TaxReformRates().For(new DateTime(2026, 6, 1)).Value;

            Assert.Equal(0.9m, rates.Cbs);
            Assert.Equal(0.1m, rates.IbsState);
            Assert.Equal(0m, rates.IbsCity);
        }

        [Fact]
        public void For_2027_CbsSemAliquotaFixaEIbsDeTeste()
        {
            var rates = new TaxReformRates(TaxTables.Embedded).For(new DateTime(2028, 12, 31)).Value;

            Assert.Null(rates.Cbs);
            Assert.Equal(0.05m, rates.IbsState);
            Assert.Equal(0.05m, rates.IbsCity);
        }

        [Fact]
        public void For_ForaDaTransicao_DevolveErro()
        {
            Assert.Equal(
                new Error(IbsCbsErrorCodes.Rate, "Não há alíquota do IBS e da CBS fixada em lei vigente em 31/12/2025."),
                Assert.Single(new TaxReformRates().For(new DateTime(2025, 12, 31)).Errors));
            Assert.True(new TaxReformRates().For(new DateTime(2029, 1, 1)).IsFailure);
            Check.ThrowsNull("tables", () => new TaxReformRates(null!));
        }

        [Theory]
        [InlineData(2026, 1, 1, 1)]
        [InlineData(2028, 12, 31, 1)]
        [InlineData(2029, 1, 1, 0.9)]
        [InlineData(2030, 6, 1, 0.8)]
        [InlineData(2031, 6, 1, 0.7)]
        [InlineData(2032, 12, 31, 0.6)]
        [InlineData(2033, 1, 1, 0)]
        public void IcmsIssFactor_Ano_SegueOArt128DoAdct(int year, int month, int day, double expected) =>
            Assert.Equal((decimal)expected, new TaxReformRates().IcmsIssFactor(new DateTime(year, month, day)).Value);

        [Fact]
        public void TransitionRate_Aliquota_ReduzPeloFator()
        {
            var rates = new TaxReformRates();

            Assert.Equal(14.4m, rates.TransitionRate(18m, new DateTime(2030, 1, 1)).Value);
            Assert.Equal(12.25m, rates.TransitionRate(17.5m, new DateTime(2031, 1, 1)).Value);
            Assert.Equal(0.1111m, rates.TransitionRate(0.123456m, new DateTime(2029, 1, 1)).Value);
            Assert.Equal(0.1112m, rates.TransitionRate(0.12355m, new DateTime(2029, 1, 1)).Value);
            Assert.Equal(0m, rates.TransitionRate(18m, new DateTime(2033, 1, 1)).Value);
            Assert.Equal("Não há fator de transição do ICMS e do ISS vigente em 31/12/1899.", rates.TransitionRate(18m, new DateTime(1899, 12, 31)).Errors[0].Message);
        }

        [Theory]
        [InlineData("2203.00.00", 2027, 1, 1, true)]
        [InlineData("22030000", 2026, 12, 31, false)]
        [InlineData("22021000", 2027, 6, 1, true)]
        [InlineData("84713012", 2027, 6, 1, false)]
        [InlineData("", 2027, 6, 1, false)]
        [InlineData(null, 2027, 6, 1, false)]
        public void IsSubjectToSelectiveTax_NcmEData_ConfereOAnexoDoImpostoSeletivo(string? ncm, int year, int month, int day, bool expected) =>
            Assert.Equal(expected, new TaxReformRates().IsSubjectToSelectiveTax(ncm, new DateTime(year, month, day)).Value);
    }
}
