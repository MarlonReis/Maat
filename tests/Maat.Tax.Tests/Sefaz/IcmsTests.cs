using System;
using MaatLib.Tax.Sefaz;
using Xunit;

namespace MaatLib.Tax.Tests.Sefaz
{
    public class IcmsCodeTests
    {
        [Theory]
        [InlineData("00", "Tributada integralmente")]
        [InlineData("02", "Tributação monofásica própria sobre combustíveis")]
        [InlineData("90", "Outras")]
        public void IcmsCstCreate_CodigoDaTabelaB_DevolveCodigoEDescricao(string code, string description)
        {
            var cst = IcmsCst.Create(code).Value;

            Assert.Equal(code, cst.Value);
            Assert.Equal(description, cst.Description);
            Assert.True(IcmsCst.IsValid(code));
        }

        [Fact]
        public void IcmsCstCreate_CodigoInexistente_DevolveErroComMensagem()
        {
            var error = Assert.Single(IcmsCst.Create("99").Errors);

            Assert.Equal(CstErrorCodes.Icms, error.Code);
            Assert.Equal("O CST do ICMS 99 não existe na tabela oficial.", error.Message);
            Assert.False(IcmsCst.IsValid(null));
            Check.ThrowsNull("tables", () => IcmsCst.Create("00", null!));
        }

        [Theory]
        [InlineData("101", true)]
        [InlineData("102", false)]
        [InlineData("201", true)]
        [InlineData("202", false)]
        [InlineData("500", false)]
        [InlineData("900", true)]
        public void CsosnCreate_Codigo_InformaSePermiteCredito(string code, bool credit)
        {
            var csosn = Csosn.Create(code).Value;

            Assert.Equal(credit, csosn.AllowsCredit);
            Assert.Equal(code, csosn.Value);
            Assert.True(Csosn.IsValid(code));
        }

        [Fact]
        public void CsosnCreate_CodigoInexistente_DevolveErro()
        {
            Assert.Equal("Tributada com permissão de crédito", Csosn.Create("101").Value.Description);
            Assert.Equal("O CSOSN 104 não existe na tabela oficial.", Assert.Single(Csosn.Create("104").Errors).Message);
            Assert.Equal(CsosnErrorCodes.Invalid, Csosn.Create("104").Errors[0].Code);
            Assert.False(Csosn.IsValid("104"));
            Check.ThrowsNull("tables", () => Csosn.Create("101", null!));
        }

        [Fact]
        public void TaxCode_IgualdadePorValor_ComparaOrdinal()
        {
            var a = IcmsCst.Create("00").Value;
            var b = IcmsCst.Create(" 00 ").Value;
            var c = IcmsCst.Create("10").Value;

            Assert.True(a == b);
            Assert.False(a != b);
            Assert.True(a.Equals((object)b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
            Assert.Equal(StringComparer.Ordinal.GetHashCode("00"), a.GetHashCode());
            Assert.True(a != c);
            Assert.False(a.Equals(c));
            Assert.False(a.Equals(null));
            Assert.False(a.Equals((object)"00"));
            Assert.False(a == null);
            Assert.False(null == a);
            Assert.True((IcmsCst?)null == null);
            Assert.Equal("00", a.ToString());
        }

        [Theory]
        [InlineData("SP123456", "SP", "sp")]
        [InlineData("rj-ABC12345", "RJ", "Rj")]
        [InlineData("PR800001", "PR", "pR")]
        [InlineData("SPZZZZZZ", "SP", "Sp")]
        public void TaxBenefitCodeCreate_CodigoValido_GuardaUf(string text, string state, string mixedCase)
        {
            var code = TaxBenefitCode.Create(text).Value;

            Assert.Equal(state, code.State);
            Assert.True(code.IsFrom(mixedCase));
            Assert.True(code.IsFrom(" " + state + " "));
            Assert.False(code.IsFrom("MG"));
            Assert.False(code.IsFrom(null));
            Assert.True(TaxBenefitCode.IsValid(text));
        }

        [Theory]
        [InlineData("SP12345")]
        [InlineData("SP1234567")]
        [InlineData("SP123456789")]
        [InlineData("XX123456")]
        [InlineData("SP12345_")]
        [InlineData("SP12345#")]
        [InlineData("")]
        [InlineData(null)]
        public void TaxBenefitCodeCreate_CodigoInvalido_DevolveErro(string? text)
        {
            var error = Assert.Single(TaxBenefitCode.Create(text).Errors);

            Assert.Equal(IcmsErrorCodes.BenefitCode, error.Code);
            Assert.False(TaxBenefitCode.IsValid(text));
        }

        [Fact]
        public void TaxBenefitCodeCreate_CodigoInvalido_MontaAMensagem() =>
            Assert.Equal(
                "O código de benefício fiscal (cBenef) SP1 não está no formato esperado (UF seguida de 6 ou 8 letras ou dígitos).",
                TaxBenefitCode.Create("SP1").Errors[0].Message);
    }

    public class IcmsRatesTests
    {
        [Theory]
        [InlineData("SP", "BA", IcmsOrigin.National, 7)]
        [InlineData("SP", "ES", IcmsOrigin.National, 7)]
        [InlineData("RS", "MT", IcmsOrigin.NationalBasicProductiveProcess, 7)]
        [InlineData("MG", "DF", IcmsOrigin.NationalImportContentUpTo40, 7)]
        [InlineData("RJ", "PA", IcmsOrigin.ForeignDirectImportWithoutSimilar, 7)]
        [InlineData("PR", "AM", IcmsOrigin.ForeignDomesticPurchaseWithoutSimilar, 7)]
        [InlineData("BA", "SP", IcmsOrigin.National, 12)]
        [InlineData("SP", "RJ", IcmsOrigin.National, 12)]
        [InlineData("SC", "PR", IcmsOrigin.National, 12)]
        [InlineData("ES", "BA", IcmsOrigin.National, 12)]
        [InlineData("GO", "TO", IcmsOrigin.National, 12)]
        [InlineData("SP", "BA", IcmsOrigin.ForeignDirectImport, 4)]
        [InlineData("BA", "SP", IcmsOrigin.ForeignDomesticPurchase, 4)]
        [InlineData("SP", "RJ", IcmsOrigin.NationalImportContentAbove40, 4)]
        [InlineData("sp", " pe ", IcmsOrigin.NationalImportContentAbove70, 4)]
        public void Interstate_OrigemEDestino_DevolveAAliquotaDaResolucaoDoSenado(string origin, string destination, IcmsOrigin productOrigin, int expected) =>
            Assert.Equal(expected, IcmsRates.Interstate(origin, destination, productOrigin).Value);

        [Fact]
        public void Interstate_UfInvalidaOuIgual_DevolveErro()
        {
            Assert.Equal("A operação de XX para SP não tem UFs de origem e de destino válidas.", IcmsRates.Interstate("XX", "SP", IcmsOrigin.National).Errors[0].Message);
            Assert.Equal("A operação de SP para  não tem UFs de origem e de destino válidas.", IcmsRates.Interstate("SP", null, IcmsOrigin.National).Errors[0].Message);
            var internalOperation = Assert.Single(IcmsRates.Interstate("SP", "sp", IcmsOrigin.National).Errors);
            Assert.Equal(IcmsErrorCodes.InterstateRate, internalOperation.Code);
            Assert.Equal("A operação dentro de SP é interna: não há alíquota interestadual.", internalOperation.Message);
        }

        [Theory]
        [InlineData(IcmsOrigin.National, false)]
        [InlineData(IcmsOrigin.ForeignDirectImport, true)]
        [InlineData(IcmsOrigin.ForeignDomesticPurchase, true)]
        [InlineData(IcmsOrigin.NationalImportContentAbove40, true)]
        [InlineData(IcmsOrigin.NationalBasicProductiveProcess, false)]
        [InlineData(IcmsOrigin.NationalImportContentUpTo40, false)]
        [InlineData(IcmsOrigin.ForeignDirectImportWithoutSimilar, false)]
        [InlineData(IcmsOrigin.ForeignDomesticPurchaseWithoutSimilar, false)]
        [InlineData(IcmsOrigin.NationalImportContentAbove70, true)]
        public void IsImported_Origem_SegueAResolucao13De2012(IcmsOrigin origin, bool expected) => Assert.Equal(expected, IcmsRates.IsImported(origin));

        [Fact]
        public void Internal_AlagoasAntesEDepoisDaMudanca_UsaAVigencia()
        {
            var rates = new IcmsRates();

            Assert.Equal(19m, rates.Internal("AL", new DateTime(2026, 3, 31)).Value.Rate);
            Assert.Equal(20.5m, rates.Internal(" al ", new DateTime(2026, 4, 1)).Value.Rate);
            var rj = rates.Internal("RJ", new DateTime(2026, 6, 1)).Value;
            Assert.Equal("RJ", rj.State);
            Assert.Equal(2m, rj.PovertyFund);
            Assert.Equal(rj.Rate + 2m, rj.Total);
        }

        [Fact]
        public void Internal_SemVigencia_DevolveErro()
        {
            var error = Assert.Single(new IcmsRates(TaxTables.Embedded).Internal("SP", new DateTime(2025, 12, 31)).Errors);

            Assert.Equal(IcmsErrorCodes.InternalRate, error.Code);
            Assert.Equal("Não há alíquota interna do ICMS vigente para SP em 31/12/2025.", error.Message);
            Assert.True(new IcmsRates().Internal(null, new DateTime(2026, 6, 1)).IsFailure);
            Check.ThrowsNull("tables", () => new IcmsRates(null!));
        }
    }

    public class DifalTests
    {
        [Theory]
        [InlineData(1000, 7, 18, DifalBase.SingleBase, 110)]
        [InlineData(1000, 12, 18, DifalBase.DoubleBase, 73.17)]
        [InlineData(1000, 4, 20.5, DifalBase.DoubleBase, 207.55)]
        [InlineData(0.25, 0, 10, DifalBase.SingleBase, 0.03)]
        [InlineData(1000, 12, 12, DifalBase.SingleBase, 0)]
        [InlineData(1000, 12, 12, DifalBase.DoubleBase, 0)]
        [InlineData(1000, 12, 11, DifalBase.SingleBase, 0)]
        [InlineData(1000, 12, 11, DifalBase.DoubleBase, 0)]
        [InlineData(0, 12, 18, DifalBase.DoubleBase, 0)]
        [InlineData(1000, 0, 0, DifalBase.SingleBase, 0)]
        [InlineData(1000, 0, 99, DifalBase.DoubleBase, 99000)]
        public void Compute_Valores_CalculaODifal(double value, double interstate, double internalRate, DifalBase difalBase, double expected) =>
            Assert.Equal((decimal)expected, Difal.Compute((decimal)value, (decimal)interstate, (decimal)internalRate, difalBase).Value);

        [Theory]
        [InlineData(-0.01, 12, 18, "O valor -0.01 informado em value está fora do intervalo aceito.")]
        [InlineData(1000, -0.01, 18, "O valor -0.01 informado em interstateRate está fora do intervalo aceito.")]
        [InlineData(1000, 12, -0.01, "O valor -0.01 informado em internalRate está fora do intervalo aceito.")]
        [InlineData(1000, 12, 100, "O valor 100 informado em internalRate está fora do intervalo aceito.")]
        public void Compute_ValorForaDoIntervalo_DevolveErro(double value, double interstate, double internalRate, string message)
        {
            var error = Assert.Single(Difal.Compute((decimal)value, (decimal)interstate, (decimal)internalRate, DifalBase.DoubleBase).Errors);

            Assert.Equal(IcmsErrorCodes.Amount, error.Code);
            Assert.Equal(message, error.Message);
        }

        [Theory]
        [InlineData(1000, 2, 20)]
        [InlineData(1000, 0, 0)]
        [InlineData(1000, 4, 40)]
        [InlineData(0, 2, 0)]
        [InlineData(0.25, 2, 0.01)]
        [InlineData(0.75, 2, 0.02)]
        public void PovertyFund_BaseEAliquota_CalculaOFcp(double taxBase, double rate, double expected) =>
            Assert.Equal((decimal)expected, Difal.PovertyFund((decimal)taxBase, (decimal)rate).Value);

        [Theory]
        [InlineData(-0.01, 2, "taxBase")]
        [InlineData(1000, -0.01, "rate")]
        [InlineData(1000, 4.01, "rate")]
        public void PovertyFund_ForaDoIntervalo_DevolveErro(double taxBase, double rate, string parameter) =>
            Assert.Contains(" informado em " + parameter + " ", Difal.PovertyFund((decimal)taxBase, (decimal)rate).Errors[0].Message, StringComparison.Ordinal);
    }

    public class SubstitutionTaxTests
    {
        [Theory]
        [InlineData(40, 12, 18, 50.24)]
        [InlineData(40, 7, 18, 58.78)]
        [InlineData(0, 0, 0, 0)]
        [InlineData(40, 12, 12, 40)]
        [InlineData(35, 4, 20.5, 63.02)]
        public void AdjustedMva_Valores_AjustaAMva(double mva, double interstate, double internalRate, double expected) =>
            Assert.Equal((decimal)expected, SubstitutionTax.AdjustedMva((decimal)mva, (decimal)interstate, (decimal)internalRate).Value);

        [Theory]
        [InlineData(-0.01, 12, 18, "originalMva")]
        [InlineData(40, -0.01, 18, "interstateRate")]
        [InlineData(40, 100, 18, "interstateRate")]
        [InlineData(40, 12, -0.01, "internalRate")]
        [InlineData(40, 12, 100, "internalRate")]
        public void AdjustedMva_ForaDoIntervalo_DevolveErro(double mva, double interstate, double internalRate, string parameter)
        {
            var error = Assert.Single(SubstitutionTax.AdjustedMva((decimal)mva, (decimal)interstate, (decimal)internalRate).Errors);

            Assert.Equal(IcmsErrorCodes.Amount, error.Code);
            Assert.Contains(" informado em " + parameter + " ", error.Message, StringComparison.Ordinal);
        }

        [Fact]
        public void AdjustedMva_AliquotaInterestadualQuase100_Calcula() =>
            Assert.Equal(-99.99m, SubstitutionTax.AdjustedMva(0m, 99.99m, 0m).Value);

        [Fact]
        public void BaseByMva_ValorEMva_CalculaABase()
        {
            Assert.Equal(1502.40m, SubstitutionTax.BaseByMva(1000m, 50.24m).Value);
            Assert.Equal(1000m, SubstitutionTax.BaseByMva(1000m, 0m).Value);
            Assert.Equal(0m, SubstitutionTax.BaseByMva(0m, 40m).Value);
            Assert.Equal(0.02m, SubstitutionTax.BaseByMva(0.01m, 50m).Value);
            Assert.Contains("operationValue", SubstitutionTax.BaseByMva(-0.01m, 40m).Errors[0].Message, StringComparison.Ordinal);
            Assert.Contains("mva", SubstitutionTax.BaseByMva(1000m, -0.01m).Errors[0].Message, StringComparison.Ordinal);
        }

        [Fact]
        public void BaseByPauta_QuantidadeEValor_CalculaABase()
        {
            Assert.Equal(7.67m, SubstitutionTax.BaseByPauta(3m, 2.555m).Value);
            Assert.Equal(0m, SubstitutionTax.BaseByPauta(0m, 2m).Value);
            Assert.Equal(0m, SubstitutionTax.BaseByPauta(3m, 0m).Value);
            Assert.Contains("quantity", SubstitutionTax.BaseByPauta(-1m, 2m).Errors[0].Message, StringComparison.Ordinal);
            Assert.Contains("unitValue", SubstitutionTax.BaseByPauta(1m, -0.01m).Errors[0].Message, StringComparison.Ordinal);
        }

        [Fact]
        public void Tax_BaseAliquotaEIcmsProprio_CalculaOIcmsSt()
        {
            Assert.Equal(150.43m, SubstitutionTax.Tax(1502.40m, 18m, 120m).Value);
            Assert.Equal(0m, SubstitutionTax.Tax(100m, 18m, 50m).Value);
            Assert.Equal(0m, SubstitutionTax.Tax(100m, 18m, 18m).Value);
            Assert.Equal(100m, SubstitutionTax.Tax(100m, 100m, 0m).Value);
            Assert.Equal(0m, SubstitutionTax.Tax(0m, 0m, 0m).Value);
            Assert.Equal(0.01m, SubstitutionTax.Tax(0.05m, 10m, 0m).Value);
            Assert.Contains("substitutionBase", SubstitutionTax.Tax(-0.01m, 18m, 0m).Errors[0].Message, StringComparison.Ordinal);
            Assert.Contains("internalRate", SubstitutionTax.Tax(100m, -0.01m, 0m).Errors[0].Message, StringComparison.Ordinal);
            Assert.Contains("internalRate", SubstitutionTax.Tax(100m, 100.01m, 0m).Errors[0].Message, StringComparison.Ordinal);
            Assert.Contains("ownIcms", SubstitutionTax.Tax(100m, 18m, -0.01m).Errors[0].Message, StringComparison.Ordinal);
            Assert.Equal(IcmsErrorCodes.Amount, SubstitutionTax.Tax(100m, 18m, -0.01m).Errors[0].Code);
        }
    }
}
