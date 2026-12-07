using MaatLib.Finance.Bacen;
using Xunit;

namespace MaatLib.Finance.Tests.Bacen
{
    public class CompeTests
    {
        [Theory]
        [InlineData("341", "60701190", "Itaú Unibanco S.A.")]
        [InlineData(" 001 ", "00000000", "Banco do Brasil S.A.")]
        public void Create_CodigoExistente_DevolveInstituicao(string text, string ispb, string name)
        {
            var compe = Compe.Create(text).Value;
            Assert.Equal(text.Trim(), compe.Value);
            Assert.Equal(text.Trim(), compe.Institution.Compe);
            Assert.Equal(ispb, compe.Institution.Ispb);
            Assert.Equal(name, compe.Institution.Name);
            Assert.True(Compe.IsValid(text));
        }

        [Theory]
        [InlineData(null, "MAAT.BANK.COMPE_FORMAT", "O código COMPE  não está no formato esperado (3 dígitos).")]
        [InlineData("34", "MAAT.BANK.COMPE_FORMAT", "O código COMPE 34 não está no formato esperado (3 dígitos).")]
        [InlineData("3411", "MAAT.BANK.COMPE_FORMAT", "O código COMPE 3411 não está no formato esperado (3 dígitos).")]
        [InlineData("34A", "MAAT.BANK.COMPE_FORMAT", "O código COMPE 34A não está no formato esperado (3 dígitos).")]
        [InlineData("999", "MAAT.BANK.COMPE_NOT_FOUND", "O código COMPE 999 não existe na tabela oficial.")]
        public void Create_CodigoInvalido_DevolveErro(string? text, string code, string message)
        {
            var error = Assert.Single(Compe.Create(text).Errors);
            Assert.Equal(new Error(code, message), error);
            Assert.False(Compe.IsValid(text));
        }

        [Fact]
        public void Create_TabelasDoErp_UsaProvedorInformado()
        {
            var tables = new FinanceTables(new FakeTableProvider("instituicoes", "compe;ispb;nome\n999;12345678;Banco Teste"));
            Assert.Equal("Banco Teste", Compe.Create("999", tables).Value.Institution.Name);
            Assert.Equal("TEST.MISSING", Compe.Create("999", new FinanceTables(new FakeTableProvider("x", "a\n1"))).Errors[0].Code);
            Check.ThrowsNull("tables", () => Compe.Create("001", null!));
        }

        [Fact]
        public void Equals_MesmoCodigo_SaoIguais()
        {
            var first = Compe.Create("237").Value;
            var second = Compe.Create("237").Value;
            var other = Compe.Create("341").Value;
            Assert.True(first == second);
            Assert.False(first != second);
            Assert.True(first != other);
            Assert.True(first.Equals((object)second));
            Assert.False(first.Equals((object)"237"));
            Assert.False(first.Equals(null));
            Assert.True((Compe?)null == null);
            Assert.False(null == first);
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
            Assert.Equal("237", first.ToString());
        }
    }

    public class IspbTests
    {
        [Theory]
        [InlineData("60701190", true)]
        [InlineData("00000000", true)]
        [InlineData("6070119", false)]
        [InlineData("607011900", false)]
        [InlineData("6070119A", false)]
        [InlineData(null, false)]
        public void IsValid_Texto_ConfereOitoDigitos(string? text, bool expected) => Assert.Equal(expected, Ispb.IsValid(text));

        [Fact]
        public void Create_Invalido_DevolveCodigoEMensagem()
        {
            Assert.Equal("60701190", Ispb.Create("60701190").Value.Value);
            Assert.Equal(new Error(BankErrorCodes.IspbFormat, "O ISPB 123 não está no formato esperado (8 dígitos)."), Assert.Single(Ispb.Create("123").Errors));
        }

        [Fact]
        public void FindInstitutionByIspb_Existente_DevolveInstituicao()
        {
            Assert.Equal("237", FinanceTables.Embedded.FindInstitutionByIspb("60746948").Value.Compe);
            Assert.Equal(new Error(BankErrorCodes.IspbNotFound, "O ISPB 11111111 não existe na tabela oficial."), Assert.Single(FinanceTables.Embedded.FindInstitutionByIspb("11111111").Errors));
            Check.ThrowsNull("provider", () => new FinanceTables(null!));
        }
    }

    public class AccountTypeTests
    {
        [Theory]
        [InlineData("CACC", AccountType.Checking)]
        [InlineData("SVGS", AccountType.Savings)]
        [InlineData("TRAN", AccountType.Payment)]
        [InlineData("SLRY", AccountType.Salary)]
        public void FromCode_Existente_DevolveTipoEVolta(string code, AccountType type)
        {
            Assert.Equal(type, AccountTypes.FromCode(code).Value);
            Assert.Equal(code, AccountTypes.ToCode(type));
            Assert.True(AccountTypes.IsValid(code));
        }

        [Theory]
        [InlineData("cacc")]
        [InlineData("")]
        [InlineData(null)]
        public void FromCode_Inexistente_DevolveErro(string? code)
        {
            Assert.Equal(new Error(BankErrorCodes.AccountType, "O tipo de conta " + code + " não existe na tabela oficial."), Assert.Single(AccountTypes.FromCode(code).Errors));
            Assert.False(AccountTypes.IsValid(code));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(4)]
        public void ToCode_ValorIndefinido_Lanca(int value) => Check.ThrowsOutOfRange("type", () => AccountTypes.ToCode((AccountType)value));
    }

    public class ReferenceIndexTests
    {
        [Theory]
        [InlineData("SELIC", ReferenceIndex.Selic, 11)]
        [InlineData("cdi", ReferenceIndex.Cdi, 12)]
        [InlineData(" Tr ", ReferenceIndex.Tr, 226)]
        [InlineData("IPCA", ReferenceIndex.Ipca, 433)]
        [InlineData("ptax", ReferenceIndex.Ptax, 1)]
        public void Parse_Nome_DevolveIndicadorESerie(string name, ReferenceIndex index, int series)
        {
            Assert.Equal(index, ReferenceIndexes.Parse(name).Value);
            Assert.Equal(series, ReferenceIndexes.SgsSeries(index));
            Assert.True(ReferenceIndexes.IsValid(name));
        }

        [Fact]
        public void Parse_Inexistente_DevolveErro()
        {
            Assert.Equal(new Error(BankErrorCodes.ReferenceIndex, "O indicador de referência IGPM não existe na tabela oficial."), Assert.Single(ReferenceIndexes.Parse("IGPM").Errors));
            Assert.Equal(new Error(BankErrorCodes.ReferenceIndex, "O indicador de referência  não existe na tabela oficial."), Assert.Single(ReferenceIndexes.Parse(null).Errors));
            Assert.False(ReferenceIndexes.IsValid("IGPM"));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(5)]
        public void SgsSeries_ValorIndefinido_Lanca(int value) => Check.ThrowsOutOfRange("index", () => ReferenceIndexes.SgsSeries((ReferenceIndex)value));
    }

    public class ForeignExchangeTests
    {
        [Fact]
        public void Create_CodigoExistente_DevolveFinalidade()
        {
            var purpose = FxPurpose.Create("12005").Value;
            Assert.Equal("12005", purpose.Value);
            Assert.Equal("Exportação de mercadorias", purpose.Description);
            Assert.True(FxPurpose.IsValid("12005"));
        }

        [Theory]
        [InlineData("1200", "MAAT.BANK.FX_PURPOSE_FORMAT", "O código de finalidade de câmbio 1200 não está no formato esperado (5 dígitos).")]
        [InlineData("120055", "MAAT.BANK.FX_PURPOSE_FORMAT", "O código de finalidade de câmbio 120055 não está no formato esperado (5 dígitos).")]
        [InlineData("99999", "MAAT.BANK.FX_PURPOSE_NOT_FOUND", "O código de finalidade de câmbio 99999 não existe na tabela oficial.")]
        public void Create_Invalido_DevolveErro(string text, string code, string message)
        {
            Assert.Equal(new Error(code, message), Assert.Single(FxPurpose.Create(text).Errors));
            Assert.False(FxPurpose.IsValid(text));
        }

        [Fact]
        public void Create_TabelasNulas_Lanca() => Check.ThrowsNull("tables", () => FxPurpose.Create("12005", null!));

        [Theory]
        [InlineData(0, false)]
        [InlineData(0.01, true)]
        [InlineData(500, true)]
        [InlineData(500.01, false)]
        public void IsInformalTradeAllowed_Valor_ConfereLimite(decimal amount, bool expected) => Assert.Equal(expected, ExchangeLimits.IsInformalTradeAllowed(amount));

        [Theory]
        [InlineData(10000, false)]
        [InlineData(10000.01, true)]
        public void RequiresCashDeclaration_Valor_ConfereLimite(decimal amount, bool expected) => Assert.Equal(expected, ExchangeLimits.RequiresCashDeclaration(amount));
    }
}
