using MaatLib.Tax.Confaz;
using MaatLib.Tax.Sefaz;
using Xunit;

namespace MaatLib.Tax.Tests.Extensions
{
    public class ConfazRulesTests
    {
        [Fact]
        public void Cfop_CodigoDaTabela_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("5.102", b => b.Cfop());
            Check.Valid<string?>(null, b => b.Cfop());
            Check.Overloads<string?>("5100", CfopErrorCodes.Invalid, "O campo Value deve ser um CFOP válido.", (b, m, c) => b.Cfop(m, c), (b, m, c) => b.Cfop(m, c));
        }

        [Theory]
        [InlineData("5102", "SP", "sp", true)]
        [InlineData("6102", "SP", "RJ", true)]
        [InlineData("7102", "SP", " ex ", true)]
        [InlineData("5102", "SP", "RJ", false)]
        [InlineData("6102", "SP", " SP ", false)]
        [InlineData("6102", "SP", "EX", false)]
        [InlineData("7102", "SP", "RJ", false)]
        [InlineData("6102", null, "RJ", true)]
        [InlineData("5102", "SP", null, true)]
        [InlineData("9999", "SP", "RJ", true)]
        [InlineData(null, "SP", "RJ", true)]
        public void CompatibleWithDestination_UfsDaOperacao_ConfereOPrimeiroDigito(string? cfop, string? origin, string? destination, bool valid) =>
            Assert.Equal(valid, Check.Run(cfop, b => b.CompatibleWithDestination(_ => origin, _ => destination)).IsSuccess);

        [Fact]
        public void CompatibleWithDestination_Sobrecargas_ValidaCodigoMensagemECampo()
        {
            Check.Overloads<string?>("5102", CfopErrorCodes.Destination, "O campo Value deve ser um CFOP compatível com o destino da operação (interestadual).", (b, m, c) => b.CompatibleWithDestination(_ => "SP", _ => "RJ", m, c), (b, m, c) => b.CompatibleWithDestination(_ => "SP", _ => "RJ", m, c));
            Check.Overloads<string?>("6102", CfopErrorCodes.Destination, "O campo Value deve ser um CFOP compatível com o destino da operação (interna).", (b, m, c) => b.CompatibleWithDestination(_ => OperationScope.Internal, m, c), (b, m, c) => b.CompatibleWithDestination(_ => OperationScope.Internal, m, c));
            Check.Overloads<string?>("5102", CfopErrorCodes.Destination, "O campo Value deve ser um CFOP compatível com o destino da operação (exterior).", (b, m, c) => b.CompatibleWithDestination(_ => OperationScope.Foreign, m, c), (b, m, c) => b.CompatibleWithDestination(_ => OperationScope.Foreign, m, c));
            Check.Valid<string?>("5102", b => b.CompatibleWithDestination(_ => (OperationScope?)null));
            Check.Valid<string?>("7102", b => b.CompatibleWithDestination(_ => OperationScope.Foreign));
            var builder = Maat.For(new Box<string?>("1")).Field(x => x.Value);
            Check.ThrowsNull("origin", () => builder.CompatibleWithDestination((System.Func<Box<string?>, string?>)null!, _ => "SP"));
            Check.ThrowsNull("destination", () => builder.CompatibleWithDestination(_ => "SP", (System.Func<Box<string?>, string?>)null!));
            Check.ThrowsNull("destination", () => builder.CompatibleWithDestination((System.Func<Box<string?>, OperationScope?>)null!));
            Check.ThrowsNull("destination", () => builder.CompatibleWithDestination((System.Func<Box<string?>, OperationScope?>)null!, _ => "m"));
        }

        [Fact]
        public void Cest_CodigoDaTabela_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("01.001.00", b => b.Cest());
            Check.Valid<string?>(null, b => b.Cest());
            Check.Overloads<string?>("9999999", CestErrorCodes.Invalid, "O campo Value deve ser um CEST válido.", (b, m, c) => b.Cest(m, c), (b, m, c) => b.Cest(m, c));
        }

        [Fact]
        public void MatchesNcm_CestDaNcm_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("0100100", b => b.MatchesNcm(x => x.Other), "3815.12.10");
            Check.Valid<string?>("9999999", b => b.MatchesNcm(x => x.Other), "38151200");
            Check.Valid<string?>("0100100", b => b.MatchesNcm(x => x.Other), null!);
            Check.Valid<string?>(null, b => b.MatchesNcm(x => x.Other), "38151200");
            Check.Overloads<string?>("0100100", CestErrorCodes.NcmMismatch, "O campo Value deve ser um CEST vinculado à NCM 38151200.", (b, m, c) => b.MatchesNcm(x => x.Other, m, c), (b, m, c) => b.MatchesNcm(x => x.Other, m, c), "38151200");
            Check.ThrowsNull("ncm", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).MatchesNcm(null!));
            Check.ThrowsNull("ncm", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).MatchesNcm(null!, _ => "m"));
        }

        [Fact]
        public void ImportContentSheet_NumeroDaFci_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("B01F70AF-10BF-4B1F-848C-65FF57F616FE", b => b.ImportContentSheet());
            Check.Valid<string?>(null, b => b.ImportContentSheet());
            Check.Overloads<string?>("B01F70AF", IcmsErrorCodes.ImportContentSheet, "O campo Value deve ser um número de FCI no formato XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX.", (b, m, c) => b.ImportContentSheet(m, c), (b, m, c) => b.ImportContentSheet(m, c));
        }

        [Theory]
        [InlineData(IcmsOrigin.NationalImportContentAbove40, "B01F70AF-10BF-4B1F-848C-65FF57F616FE", true)]
        [InlineData(IcmsOrigin.NationalImportContentAbove40, null, false)]
        [InlineData(IcmsOrigin.NationalImportContentUpTo40, "", false)]
        [InlineData(IcmsOrigin.NationalImportContentAbove70, "  ", false)]
        [InlineData(IcmsOrigin.National, null, true)]
        [InlineData(IcmsOrigin.ForeignDirectImport, null, true)]
        [InlineData(null, null, true)]
        public void RequiredForOrigin_OrigemDaMercadoria_ExigeFciNasOrigens358(IcmsOrigin? origin, string? fci, bool valid) =>
            Assert.Equal(valid, Check.Run(fci, b => b.RequiredForOrigin(_ => origin)).IsSuccess);

        [Fact]
        public void RequiredForOrigin_Sobrecargas_ValidaCodigoMensagemECampo()
        {
            Check.Overloads<string?>("", IcmsErrorCodes.ImportContentSheetRequired, "O campo Value é obrigatório para mercadoria de origem 3 (conteúdo de importação).", (b, m, c) => b.RequiredForOrigin(_ => IcmsOrigin.NationalImportContentAbove40, m, c), (b, m, c) => b.RequiredForOrigin(_ => IcmsOrigin.NationalImportContentAbove40, m, c));
            Check.ThrowsNull("origin", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).RequiredForOrigin(null!));
            Check.ThrowsNull("origin", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).RequiredForOrigin(null!, _ => "m"));
        }

        [Fact]
        public void IcmsAdjustmentCode_CodigoDaUf_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("SP000001", b => b.IcmsAdjustmentCode(x => x.Other), " sp ");
            Check.Valid<string?>(null, b => b.IcmsAdjustmentCode(x => x.Other), "SP");
            Check.Valid<string?>("X", b => b.IcmsAdjustmentCode(x => x.Other), null!);
            Check.InvalidWithOther<string?>("SP9", b => b.IcmsAdjustmentCode(x => x.Other), IcmsErrorCodes.AdjustmentCode, "SP");
            Check.Overloads<string?>("SP000001", IcmsErrorCodes.AdjustmentCode, "O campo Value deve ser um código de ajuste da apuração do ICMS da UF MG.", (b, m, c) => b.IcmsAdjustmentCode(x => x.Other, m, c), (b, m, c) => b.IcmsAdjustmentCode(x => x.Other, m, c), "MG");
            Check.ThrowsNull("state", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).IcmsAdjustmentCode(null!));
            Check.ThrowsNull("state", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).IcmsAdjustmentCode(null!, _ => "m"));
        }
    }
}
