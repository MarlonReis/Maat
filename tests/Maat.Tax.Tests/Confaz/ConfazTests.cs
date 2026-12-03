using System;
using MaatLib.Tax.Confaz;
using MaatLib.Tax.Sefaz;
using Xunit;

namespace MaatLib.Tax.Tests.Confaz
{
    public class CfopTests
    {
        [Theory]
        [InlineData("1102", OperationDirection.Entry, OperationScope.Internal)]
        [InlineData("2102", OperationDirection.Entry, OperationScope.Interstate)]
        [InlineData("3102", OperationDirection.Entry, OperationScope.Foreign)]
        [InlineData("5102", OperationDirection.Exit, OperationScope.Internal)]
        [InlineData("6102", OperationDirection.Exit, OperationScope.Interstate)]
        [InlineData("7102", OperationDirection.Exit, OperationScope.Foreign)]
        public void Create_CfopDaTabela_InformaSentidoEDestino(string code, OperationDirection direction, OperationScope scope)
        {
            var cfop = Cfop.Create(code).Value;

            Assert.Equal(direction, cfop.Direction);
            Assert.Equal(scope, cfop.Scope);
            Assert.True(cfop.IsCompatibleWith(scope));
            Assert.False(cfop.IsCompatibleWith(scope == OperationScope.Internal ? OperationScope.Interstate : OperationScope.Internal));
        }

        [Fact]
        public void Create_CfopComMascara_GuardaDescricaoEFormata()
        {
            var cfop = Cfop.Create("5.102").Value;

            Assert.Equal("5102", cfop.Value);
            Assert.Equal("5.102", cfop.Format());
            Assert.Equal("Venda de mercadoria adquirida ou recebida de terceiros", cfop.Description);
            Assert.True(Cfop.IsValid("5102"));
        }

        [Theory]
        [InlineData("510", CfopErrorCodes.Format, "O CFOP 510 não está no formato esperado (4 dígitos).")]
        [InlineData("51023", CfopErrorCodes.Format, "O CFOP 51023 não está no formato esperado (4 dígitos).")]
        [InlineData("51O2", CfopErrorCodes.Format, "O CFOP 51O2 não está no formato esperado (4 dígitos).")]
        [InlineData("5100", CfopErrorCodes.NotFound, "O CFOP 5100 não existe na tabela oficial.")]
        public void Create_CfopInvalido_DevolveErro(string text, string code, string message)
        {
            Assert.Equal(new Error(code, message), Assert.Single(Cfop.Create(text).Errors));
            Assert.False(Cfop.IsValid(text));
        }

        [Fact]
        public void Create_TabelasNulas_LancaExcecao() => Check.ThrowsNull("tables", () => Cfop.Create("5102", null!));
    }

    public class CestTests
    {
        [Fact]
        public void Create_CestDaTabela_GuardaNcmsESegmento()
        {
            var cest = Cest.Create("01.001.00").Value;

            Assert.Equal("0100100", cest.Value);
            Assert.Equal("01", cest.Segment);
            Assert.Equal(new[] { "38151210", "3815129" }, cest.NcmPrefixes);
            Assert.StartsWith("Catalisadores em colmeia", cest.Description, StringComparison.Ordinal);
            Assert.Equal("01.001.00", cest.Format());
            Assert.True(Cest.IsValid("0100100"));
        }

        [Theory]
        [InlineData("38151210", true)]
        [InlineData("3815.12.90", true)]
        [InlineData("38151200", false)]
        [InlineData("3815121", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void MatchesNcm_Ncm_ConfereOPrefixo(string? ncm, bool expected) => Assert.Equal(expected, Cest.Create("0100100").Value.MatchesNcm(ncm));

        [Theory]
        [InlineData("010010", CestErrorCodes.Format, "O CEST 010010 não está no formato esperado (7 dígitos).")]
        [InlineData("01001000", CestErrorCodes.Format, "O CEST 01001000 não está no formato esperado (7 dígitos).")]
        [InlineData("9999999", CestErrorCodes.NotFound, "O CEST 9999999 não existe na tabela oficial.")]
        public void Create_CestInvalido_DevolveErro(string text, string code, string message)
        {
            Assert.Equal(new Error(code, message), Assert.Single(Cest.Create(text).Errors));
            Assert.False(Cest.IsValid(text));
        }

        [Fact]
        public void Create_TabelasNulas_LancaExcecao() => Check.ThrowsNull("tables", () => Cest.Create("0100100", null!));
    }

    public class IcmsAdjustmentCodeTests
    {
        [Theory]
        [InlineData("SP000001", "SP", IcmsAdjustmentTax.Icms, 0)]
        [InlineData("MG110002", "MG", IcmsAdjustmentTax.SubstitutionTax, 1)]
        [InlineData("rj229999", "RJ", IcmsAdjustmentTax.DifalAndPovertyFund, 2)]
        [InlineData("PR030000", "PR", IcmsAdjustmentTax.Icms, 3)]
        [InlineData("BA040000", "BA", IcmsAdjustmentTax.Icms, 4)]
        [InlineData("BA050000", "BA", IcmsAdjustmentTax.Icms, 5)]
        [InlineData("SC090000", "SC", IcmsAdjustmentTax.Icms, 9)]
        public void Create_CodigoValido_DecompoeOsCampos(string text, string state, IcmsAdjustmentTax tax, int kind)
        {
            var code = IcmsAdjustmentCode.Create(text).Value;

            Assert.Equal(state, code.State);
            Assert.Equal(tax, code.Tax);
            Assert.Equal(kind, code.Kind);
            Assert.True(code.IsFrom(state));
            Assert.True(code.IsFrom(" " + state + " "));
            Assert.False(code.IsFrom("TO"));
            Assert.False(code.IsFrom(null));
            Assert.True(IcmsAdjustmentCode.IsValid(text));
        }

        [Theory]
        [InlineData("SP00000")]
        [InlineData("SP0000011")]
        [InlineData("XX000001")]
        [InlineData("SP300001")]
        [InlineData("SP/00001")]
        [InlineData("SP060001")]
        [InlineData("SP070001")]
        [InlineData("SP080001")]
        [InlineData("SP00A001")]
        [InlineData("SP0000A1")]
        [InlineData(null)]
        public void Create_CodigoInvalido_DevolveErro(string? text)
        {
            var error = Assert.Single(IcmsAdjustmentCode.Create(text).Errors);

            Assert.Equal(IcmsErrorCodes.AdjustmentCode, error.Code);
            Assert.False(IcmsAdjustmentCode.IsValid(text));
        }

        [Fact]
        public void Create_CodigoInvalido_MontaAMensagem() =>
            Assert.Equal(
                "O código de ajuste do ICMS SP9 não está no formato esperado (UF, apuração (0 a 2), tipo (0 a 5 ou 9) e 4 dígitos).",
                IcmsAdjustmentCode.Create("SP9").Errors[0].Message);
    }

    public class ImportContentSheetTests
    {
        [Theory]
        [InlineData("B01F70AF-10BF-4B1F-848C-65FF57F616FE")]
        [InlineData("00000000-0000-0000-0000-000000000000")]
        [InlineData("ABCDEF09-9999-AAAA-FFFF-123456789ABC")]
        public void Create_FciValida_GuardaOValor(string text)
        {
            Assert.Equal(text, ImportContentSheet.Create(text).Value.Value);
            Assert.True(ImportContentSheet.IsValid(text));
        }

        [Theory]
        [InlineData("B01F70AF-10BF-4B1F-848C-65FF57F616F")]
        [InlineData("B01F70AF-10BF-4B1F-848C-65FF57F616FE0")]
        [InlineData("B01F70AF010BF-4B1F-848C-65FF57F616FE")]
        [InlineData("B01F70AF-10BF-4B1F-848C-65FF57F616FG")]
        [InlineData("b01f70af-10bf-4b1f-848c-65ff57f616fe")]
        [InlineData("B01F70AF-10BF-4B1F-848C-65FF57F616F@")]
        [InlineData("-01F70AF-10BF-4B1F-848C-65FF57F616FE")]
        [InlineData("")]
        [InlineData(null)]
        public void Create_FciInvalida_DevolveErro(string? text)
        {
            Assert.Equal(IcmsErrorCodes.ImportContentSheet, Assert.Single(ImportContentSheet.Create(text).Errors).Code);
            Assert.False(ImportContentSheet.IsValid(text));
        }

        [Fact]
        public void Create_FciInvalida_MontaAMensagem() =>
            Assert.Equal(
                "O número da FCI 123 não está no formato esperado (XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX).",
                ImportContentSheet.Create("123").Errors[0].Message);

        [Theory]
        [InlineData(IcmsOrigin.National, false)]
        [InlineData(IcmsOrigin.ForeignDirectImport, false)]
        [InlineData(IcmsOrigin.ForeignDomesticPurchase, false)]
        [InlineData(IcmsOrigin.NationalImportContentAbove40, true)]
        [InlineData(IcmsOrigin.NationalBasicProductiveProcess, false)]
        [InlineData(IcmsOrigin.NationalImportContentUpTo40, true)]
        [InlineData(IcmsOrigin.ForeignDirectImportWithoutSimilar, false)]
        [InlineData(IcmsOrigin.ForeignDomesticPurchaseWithoutSimilar, false)]
        [InlineData(IcmsOrigin.NationalImportContentAbove70, true)]
        public void IsRequiredFor_Origem_ExigeFciNasOrigens358(IcmsOrigin origin, bool expected) => Assert.Equal(expected, ImportContentSheet.IsRequiredFor(origin));
    }
}
