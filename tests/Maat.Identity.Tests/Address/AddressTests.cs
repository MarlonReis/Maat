using MaatLib.Identity.Address;
using Xunit;

namespace MaatLib.Identity.Tests.Address
{
    public sealed class AddressTests
    {
        [Theory]
        [InlineData("01000-000", "SP")]
        [InlineData("19999-999", "SP")]
        [InlineData("20000-000", "RJ")]
        [InlineData("28999-999", "RJ")]
        [InlineData("29000-000", "ES")]
        [InlineData("29999-999", "ES")]
        [InlineData("30000-000", "MG")]
        [InlineData("39999-999", "MG")]
        [InlineData("40000-000", "BA")]
        [InlineData("48999-999", "BA")]
        [InlineData("49000-000", "SE")]
        [InlineData("49999-999", "SE")]
        [InlineData("50000-000", "PE")]
        [InlineData("56999-999", "PE")]
        [InlineData("57000-000", "AL")]
        [InlineData("57999-999", "AL")]
        [InlineData("58000-000", "PB")]
        [InlineData("58999-999", "PB")]
        [InlineData("59000-000", "RN")]
        [InlineData("59999-999", "RN")]
        [InlineData("60000-000", "CE")]
        [InlineData("63999-999", "CE")]
        [InlineData("64000-000", "PI")]
        [InlineData("64999-999", "PI")]
        [InlineData("65000-000", "MA")]
        [InlineData("65999-999", "MA")]
        [InlineData("66000-000", "PA")]
        [InlineData("68899-999", "PA")]
        [InlineData("68900-000", "AP")]
        [InlineData("68999-999", "AP")]
        [InlineData("69000-000", "AM")]
        [InlineData("69299-999", "AM")]
        [InlineData("69300-000", "RR")]
        [InlineData("69399-999", "RR")]
        [InlineData("69400-000", "AM")]
        [InlineData("69899-999", "AM")]
        [InlineData("69900-000", "AC")]
        [InlineData("69999-999", "AC")]
        [InlineData("70000-000", "DF")]
        [InlineData("72799-999", "DF")]
        [InlineData("72800-000", "GO")]
        [InlineData("72999-999", "GO")]
        [InlineData("73000-000", "DF")]
        [InlineData("73699-999", "DF")]
        [InlineData("73700-000", "GO")]
        [InlineData("76799-999", "GO")]
        [InlineData("76800-000", "RO")]
        [InlineData("76999-999", "RO")]
        [InlineData("77000-000", "TO")]
        [InlineData("77999-999", "TO")]
        [InlineData("78000-000", "MT")]
        [InlineData("78899-999", "MT")]
        [InlineData("79000-000", "MS")]
        [InlineData("79999-999", "MS")]
        [InlineData("80000-000", "PR")]
        [InlineData("87999-999", "PR")]
        [InlineData("88000-000", "SC")]
        [InlineData("89999-999", "SC")]
        [InlineData("90000-000", "RS")]
        [InlineData("99999-999", "RS")]
        public void Cep_FaixasPorUf(string text, string state)
        {
            var cep = Cep.Create(text).Value;
            Assert.Equal(state, cep.State);
            Assert.True(cep.BelongsTo(state));
            Assert.True(cep.BelongsTo(" " + state.ToUpperInvariant() + " "));
            Assert.False(cep.BelongsTo(state == "SP" ? "RJ" : "SP"));
            Assert.False(cep.BelongsTo(null));
        }

        [Fact]
        public void Cep_FormatoEMascara()
        {
            var cep = Cep.Create("01.310-100").Value;
            Assert.Equal("01310100", cep.Value);
            Assert.Equal("01310-100", cep.Format());
            Assert.Equal("01310-***", cep.Mask());
            Assert.True(cep.BelongsTo("sp"));
            Assert.True(Cep.IsValid("01310100"));
        }

        [Theory]
        [InlineData("0131010", CepErrorCodes.Format, "O CEP 0131010 não está no formato esperado (8 dígitos).")]
        [InlineData("013101000", CepErrorCodes.Format, "O CEP 013101000 não está no formato esperado (8 dígitos).")]
        [InlineData("01310-10A", CepErrorCodes.Format, "O CEP 01310-10A não está no formato esperado (8 dígitos).")]
        [InlineData(null, CepErrorCodes.Format, "O CEP  não está no formato esperado (8 dígitos).")]
        [InlineData("00999-999", CepErrorCodes.Range, "O CEP 00999-999 não está na faixa de nenhuma UF.")]
        [InlineData("00000-000", CepErrorCodes.Range, "O CEP 00000-000 não está na faixa de nenhuma UF.")]
        public void Cep_Invalido(string? text, string code, string message)
        {
            Assert.Equal(new Error(code, message), Assert.Single(Cep.Create(text).Errors));
            Assert.False(Cep.IsValid(text));
        }

        [Theory]
        [InlineData("3550308", "São Paulo", "SP")]
        [InlineData("5300108", "Brasília", "DF")]
        [InlineData("2605459", "Fernando de Noronha", "PE")]
        [InlineData("1302603", "Manaus", "AM")]
        [InlineData("2201919", "Bom Princípio do Piauí", "PI")]
        [InlineData("2201988", "Brejo do Piauí", "PI")]
        [InlineData("2202251", "Canavieira", "PI")]
        [InlineData("2611533", "Quixaba", "PE")]
        [InlineData("3117836", "Cônego Marinho", "MG")]
        [InlineData("3152131", "Ponto Chique", "MG")]
        [InlineData("4305871", "Coronel Barros", "RS")]
        [InlineData("5203939", "Buriti de Goiás", "GO")]
        [InlineData("5203962", "Buritinópolis", "GO")]
        public void IbgeCityCode_Valido(string code, string name, string state)
        {
            var city = IbgeCityCode.Create(code).Value;
            Assert.Equal(code, city.Value);
            Assert.Equal(name, city.Name);
            Assert.Equal(state, city.State);
            Assert.Equal(code, city.Format());
            Assert.Equal(code, city.Mask());
            Assert.True(IbgeCityCode.IsValid(code));
        }

        [Theory]
        [InlineData("355030", IbgeErrorCodes.CityFormat, "O código de município IBGE 355030 não está no formato esperado (7 dígitos).")]
        [InlineData("355030A", IbgeErrorCodes.CityFormat, "O código de município IBGE 355030A não está no formato esperado (7 dígitos).")]
        [InlineData("1000005", IbgeErrorCodes.CityState, "O código de município 1000005 não começa com o código IBGE de uma UF.")]
        [InlineData("5400003", IbgeErrorCodes.CityState, "O código de município 5400003 não começa com o código IBGE de uma UF.")]
        [InlineData("3550309", IbgeErrorCodes.CityCheckDigit, "Os dígitos verificadores do código de município IBGE 3550309 não conferem.")]
        [InlineData("2201918", IbgeErrorCodes.CityCheckDigit, "Os dígitos verificadores do código de município IBGE 2201918 não conferem.")]
        [InlineData("3559994", IbgeErrorCodes.CityNotFound, "O código de município 3559994 não está na tabela do IBGE.")]
        public void IbgeCityCode_Invalido(string code, string errorCode, string message)
        {
            Assert.Equal(new Error(errorCode, message), Assert.Single(IbgeCityCode.Create(code).Errors));
            Assert.False(IbgeCityCode.IsValid(code));
        }

        [Fact]
        public void IbgeCityCode_TabelaDoErp()
        {
            var tables = new IdentityTables(new FakeTableProvider("municipios", "uf;nome;codigo\nSP;Cidade Nova;3559994\n"));
            var city = IbgeCityCode.Create("3559994", tables).Value;
            Assert.Equal("Cidade Nova", city.Name);
            Assert.Equal("SP", city.State);
            Check.ThrowsNull("tables", () => IbgeCityCode.Create("3550308", null!));
        }

        [Fact]
        public void IdentityTables_Embutidas()
        {
            // Instância nova a cada execução: a carga das tabelas (que a instância Embedded faz uma vez só) roda sempre neste teste.
            var tables = new IdentityTables(IdentityTables.EmbeddedProvider);
            var city = tables.FindCity("3550308").Value;
            Assert.Equal("3550308", city.Code);
            Assert.Equal("São Paulo", city.Name);
            Assert.Equal("SP", city.State);
            Assert.Equal("São Paulo/SP", city.ToString());
            var brazil = tables.FindCountry(Country.BrazilCode).Value;
            Assert.Equal("1058", brazil.Code);
            Assert.Equal("BRASIL", brazil.Name);
            Assert.Equal("1058 BRASIL", brazil.ToString());
            Assert.Equal(new Error(IbgeErrorCodes.Country, "O país 9999 não está na tabela de países do BACEN."), Assert.Single(tables.FindCountry("9999").Errors));
            var ltda = tables.FindLegalNature("2062").Value;
            Assert.Equal("2062", ltda.Code);
            Assert.Equal("Sociedade Empresária Limitada", ltda.Description);
            Assert.Equal("206-2", ltda.Format());
            Assert.Equal("206-2 Sociedade Empresária Limitada", ltda.ToString());
            Assert.Equal(new Error(CnpjErrorCodes.LegalNature, "A natureza jurídica 0000 não está na tabela da Receita Federal."), Assert.Single(tables.FindLegalNature("0000").Errors));
            Assert.Equal("CULTIVO DE ARROZ", tables.FindCnae("0111301").Value);
            Assert.Equal("1058 BRASIL", IdentityTables.Embedded.FindCountry("1058").Value.ToString());
            Assert.Equal(5571, IdentityTables.EmbeddedProvider.GetTable("municipios").Value.Rows.Count);
            Assert.Equal(253, IdentityTables.EmbeddedProvider.GetTable("paises").Value.Rows.Count);
            Assert.Equal(89, IdentityTables.EmbeddedProvider.GetTable("natureza-juridica").Value.Rows.Count);
        }

        [Fact]
        public void IdentityTables_ProvedorSemATabela_DevolveAFalhaDoProvedorELeUmaVez()
        {
            var provider = new FakeTableProvider("outra", "a\n1\n");
            var tables = new IdentityTables(provider);
            Assert.Equal(new Error("TEST.MISSING", "Tabela municipios ausente."), Assert.Single(tables.FindCity("3550308").Errors));
            Assert.Equal("TEST.MISSING", tables.FindCity("3550308").Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindCountry("1058").Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindCnae("0111301").Errors[0].Code);
            Assert.Equal("TEST.MISSING", tables.FindLegalNature("2062").Errors[0].Code);
            Assert.Equal(4, provider.Calls);
            Check.ThrowsNull("provider", () => new IdentityTables(null!));
        }

        [Theory]
        [InlineData("01310-100", "3550308", "SP")]
        [InlineData("01310100", "3550308", " sp ")]
        [InlineData("70040-010", "5300108", "DF")]
        public void Check_EnderecoCoerente(string cep, string city, string state) => Assert.True(AddressConsistency.Check(cep, city, state).IsSuccess);

        [Fact]
        public void Check_AcumulaOsErros()
        {
            var result = AddressConsistency.Check("20040-020", "3304557", "SP");
            Assert.Equal(
                new[]
                {
                    new Error(CepErrorCodes.StateMismatch, "O CEP 20040-020 não pertence à UF SP."),
                    new Error(IbgeErrorCodes.CityStateMismatch, "O município 3304557 não pertence à UF SP."),
                },
                result.Errors);
            Assert.Equal(new[] { CepErrorCodes.Format, IbgeErrorCodes.CityFormat }, System.Linq.Enumerable.Select(AddressConsistency.Check("1", "2", "SP").Errors, e => e.Code));
            Assert.Equal(new[] { CepErrorCodes.StateMismatch, IbgeErrorCodes.CityStateMismatch }, System.Linq.Enumerable.Select(AddressConsistency.Check("01310100", "3550308", null).Errors, e => e.Code));
            Assert.Equal(IbgeErrorCodes.CityStateMismatch, Assert.Single(AddressConsistency.Check("01310100", "3304557", "SP").Errors).Code);
            Check.ThrowsNull("tables", () => AddressConsistency.Check("01310100", "3550308", "SP", null!));
        }
    }
}
