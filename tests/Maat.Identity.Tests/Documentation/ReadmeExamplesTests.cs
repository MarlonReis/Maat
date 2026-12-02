using System;
using System.Linq;
using System.Threading.Tasks;
using MaatLib.Brazil;
using MaatLib.Identity.Address;
using MaatLib.Identity.Electoral;
using MaatLib.Identity.Gs1;
using MaatLib.Identity.ReceitaFederal;
using Xunit;

namespace MaatLib.Identity.Tests.Documentation
{
    /// <summary>Cada teste reproduz um exemplo de src/Maat.Identity/README.md. Se um falhar, o README está desatualizado.</summary>
    public sealed class ReadmeExamplesTests
    {
        [Fact]
        public void PrimeiroUso_ClienteValido_Sucesso()
        {
            var customer = new Customer
            {
                Cpf = "529.982.247-25",
                Mobile = "(11) 91234-5678",
                State = "SP",
                ZipCode = "01310-100",
                CityCode = "3550308",
                VoterId = "1023 8501 0574",
            };

            Assert.Equal("Cliente válido.", customer.Validate().Match(ok => "Cliente válido.", errors => string.Join(Environment.NewLine, errors.Select(e => e.Message))));
        }

        [Fact]
        public void PrimeiroUso_ClienteInvalido_ListaErros()
        {
            var customer = new Customer
            {
                Cpf = "529.982.247-26",
                Mobile = "(11) 3456-7890",
                State = "RJ",
                ZipCode = "01310-100",
                CityCode = "3550308",
                VoterId = "1023 8501 0575",
            };

            Assert.Equal(
                new[]
                {
                    "[MAAT.CPF.INVALID] Cpf: O CPF 529.982.247-26 não é válido.",
                    "[MAAT.BRAZIL.MOBILE_PHONE] Mobile: O campo Mobile deve ser um celular brasileiro com DDD e 9 dígitos começando por 9.",
                    "[MAAT.CEP.STATE_MISMATCH] ZipCode: O CEP 01310-100 não pertence à UF RJ.",
                    "[MAAT.IBGE.CITY_STATE_MISMATCH] CityCode: O município 3550308 não pertence à UF RJ.",
                    "[MAAT.VOTERID.INVALID] VoterId: O campo VoterId deve ser um título de eleitor válido.",
                },
                customer.Validate().Errors.Select(e => e.ToString()).ToArray());
        }

        [Fact]
        public void Identificadores_CpfCnpj_FormatoMascaraEDv()
        {
            var cpf = Cpf.Create("52998224725").Value;
            Assert.Equal("529.982.247-25", cpf.Format());
            Assert.Equal("***.982.247-**", cpf.Mask());
            Assert.Equal("ES, RJ", cpf.FiscalRegion.ToString());

            var cnpj = Cnpj.Create("12.abc.345/01de-35").Value;
            Assert.Equal("12ABC34501DE35", cnpj.Value);
            Assert.True(cnpj.IsAlphanumeric);
            Assert.Equal("35", Cnpj.ComputeCheckDigits("12ABC34501DE").Value);
            Assert.Equal(CnpjErrorCodes.NumericOnly, Cnpj.Create("12.ABC.345/01DE-35", CnpjFormat.NumericOnly).Errors[0].Code);

            var error = Cpf.Create("111.111.111-11").Errors[0];
            Assert.Equal("[MAAT.CPF.REPEATED_DIGITS] O CPF 111.111.111-11 não pode ter todos os caracteres iguais.", error.ToString());
        }

        [Fact]
        public void Brasil_CalendarioMoedaTelefone()
        {
            var calendar = BusinessCalendar.National;
            Assert.Equal(new DateTime(2026, 12, 28), calendar.AddBusinessDays(new DateTime(2026, 12, 24), 1));
            Assert.Equal(new DateTime(2027, 2, 10), calendar.AdjustToBusinessDay(new DateTime(2027, 2, 8)));
            Assert.Equal("R$ 1.234,50", BrazilianCurrency.Format(1234.5m));
            Assert.Equal(1234.56m, BrazilianCurrency.Parse("R$ 1.234,56").Value);
            Assert.Equal("mil duzentos e trinta e quatro reais e cinquenta e seis centavos", BrazilianCurrency.ToWords(1234.56m).Value);
            var phone = BrazilianPhone.Create("+55 (11) 91234-5678").Value;
            Assert.Equal("+5511912345678", phone.ToE164());
            Assert.Equal("(11) *****-5678", phone.Mask());
            Assert.Equal("SP", BrazilianState.FromIbgeCode(35).Value.Abbreviation);
        }

        [Fact]
        public void Endereco_ConsistenciaEntreCepMunicipioEUf()
        {
            var result = AddressConsistency.Check("01310-100", "3304557", "SP");
            Assert.Equal(new[] { "[MAAT.IBGE.CITY_STATE_MISMATCH] O município 3304557 não pertence à UF SP." }, result.Errors.Select(e => e.ToString()).ToArray());
            Assert.Equal("Rio de Janeiro", IbgeCityCode.Create("3304557").Value.Name);
        }

        [Fact]
        public void Tabelas_ConsultasNasTabelasEmbutidas()
        {
            Assert.Equal("São Paulo/SP", IdentityTables.Embedded.FindCity("3550308").Value.ToString());
            Assert.Equal("1058 BRASIL", IdentityTables.Embedded.FindCountry("1058").Value.ToString());
            Assert.Equal("DESENVOLVIMENTO DE PROGRAMAS DE COMPUTADOR SOB ENCOMENDA", IdentityTables.Embedded.FindCnae("6201501").Value);
            Assert.Equal("206-2 Sociedade Empresária Limitada", IdentityTables.Embedded.FindLegalNature("2062").Value.ToString());
        }

        [Fact]
        public void Personalizacao_MensagemECodigoProprios()
        {
            var customer = new Customer { ZipCode = "00000-000", CityCode = "3550308", State = "RJ" };
            var result = Maat.For(customer)
                .Field(x => x.ZipCode).Cep("Confira o CEP {value}.", "CRM.CEP")
                .Field(x => x.CityCode).CityInState(x => x.State, x => $"O município não é de {x.State}.")
                .Validate();
            Assert.Equal(
                new[] { "[CRM.CEP] ZipCode: Confira o CEP 00000-000.", "[MAAT.IBGE.CITY_STATE_MISMATCH] CityCode: O município não é de RJ." },
                result.Errors.Select(e => e.ToString()).ToArray());
        }

        [Fact]
        public void CnpjNumerico_RecusaAlfanumerico()
        {
            var company = new Supplier { Cnpj = "12.ABC.345/01DE-35" };
            Assert.Equal("MAAT.CNPJ.INVALID", Assert.Single(Maat.For(company).Field(x => x.Cnpj).Required().Cnpj(CnpjFormat.NumericOnly).Validate().Errors).Code);
            Assert.Equal(CnpjErrorCodes.NumericOnly, Assert.Single(Cnpj.Create("12.ABC.345/01DE-35", CnpjFormat.NumericOnly).Errors).Code);
        }

        [Fact]
        public void DiaUtil_FeriadosLocais()
        {
            var calendar = new BusinessCalendar(NationalHolidayProvider.Instance, new CityHolidays());
            var invoice = new Invoice { DueDate = new DateTime(2027, 1, 25) };
            Assert.Equal("MAAT.BRAZIL.BUSINESS_DAY", Assert.Single(Maat.For(invoice).Field(x => x.DueDate).BusinessDay(calendar).Validate().Errors).Code);
            Assert.True(BusinessCalendar.National.IsBusinessDay(new DateTime(2027, 1, 25)));
        }

        [Fact]
        public void Gtin_ItemDeNfe()
        {
            var item = new InvoiceItem { Cean = "SEM GTIN", CeanTrib = "7891000315507" };
            Assert.Equal(new[] { "[MAAT.GTIN.TAXABLE_MISMATCH] CeanTrib: O campo CeanTrib deve ser coerente com o cEAN SEM GTIN: SEM GTIN nos dois ou GTIN nos dois." }, item.Validate().Errors.Select(e => e.ToString()).ToArray());
            Assert.True(Gtin.Create("7891000315507").Value.IsBrazilian);
        }

        [Fact]
        public void Titulo_DvEUf()
        {
            var voterId = VoterId.Create("102385010574").Value;
            Assert.Equal("BA", voterId.State);
            Assert.Equal("74", VoterId.ComputeCheckDigits("10238501", "05").Value);
        }

        [Fact]
        public async Task Situacao_ConsultaPorPorta()
        {
            var query = new FakeCnpjQuery();
            var result = await Maat.For(new Supplier { Cnpj = "11.222.333/0001-81" })
                .Field(x => x.Cnpj).Required().Cnpj().ActiveCnpj(query)
                .ValidateAsync();
            Assert.Equal(new[] { "[MAAT.CNPJ.STATUS] Cnpj: O campo Cnpj deve indicar um CNPJ ativo." }, result.Errors.Select(e => e.ToString()).ToArray());
        }
    }
}
