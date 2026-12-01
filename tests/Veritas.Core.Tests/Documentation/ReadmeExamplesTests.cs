using System;
using System.Collections.Generic;
using System.Linq;
using VeritasLib.Algorithms;
using VeritasLib.Tables;
using VeritasLib.Text;
using VeritasLib.Time;
using VeritasLib.Xml;
using Xunit;

namespace VeritasLib.Tests.Documentation
{
    /// <summary>Cada teste reproduz um exemplo do README.md da raiz. Se um falhar, o README está desatualizado.</summary>
    public sealed class ReadmeExamplesTests
    {
        private static Employee ValidEmployee() => new Employee
        {
            Name = "Ana Souza",
            Cpf = "529.982.247-25",
            Email = "ana.souza@empresa.com.br",
            Salary = 3500m,
            SalaryCap = 5000m,
            Address = new Address { ZipCode = "01310100", City = "São Paulo" },
        };

        [Fact]
        public void PrimeiroUso_ColaboradorValido_Sucesso()
        {
            Result<Employee> result = ValidEmployee().Validate();
            Assert.True(result.IsSuccess);
        }

        [Fact]
        public void PrimeiroUso_ColaboradorInvalido_ListaErros()
        {
            var employee = new Employee
            {
                Name = "Ana Souza",
                Cpf = "123.456.789-00",
                Email = "ana@empresa",
                Salary = 0m,
                SalaryCap = 5000m,
                Address = new Address { ZipCode = "0131" },
            };

            var lines = employee.Validate().Errors.Select(error => error.ToString()).ToArray();

            Assert.Equal(
                new[]
                {
                    "[VER.CPF.INVALID] Cpf: O CPF 123.456.789-00 não é válido.",
                    "[VER.EMAIL] Email: O campo Email deve ser um e-mail válido.",
                    "[VER.POSITIVE] Salary: O campo Salary deve ser maior que zero.",
                    "[VER.EXACT_LENGTH] Address.ZipCode: O CEP deve ter 8 dígitos.",
                    "[VER.REQUIRED] Address.City: O campo City é obrigatório.",
                },
                lines);
        }

        [Fact]
        public void Match_SucessoEFalha_DevolveTexto()
        {
            var employee = ValidEmployee();
            string ok = employee.Validate().Match(
                valid => $"{valid.Name} foi validado.",
                errors => $"{errors.Count} erro(s): " + string.Join(" | ", errors.Select(e => e.Message)));
            Assert.Equal("Ana Souza foi validado.", ok);

            employee.Salary = 6000m;
            string fail = employee.Validate().Match(
                valid => $"{valid.Name} foi validado.",
                errors => $"{errors.Count} erro(s): " + string.Join(" | ", errors.Select(e => e.Message)));
            Assert.Equal("1 erro(s): O salário não pode passar de 5000.", fail);
        }

        [Fact]
        public void When_EmpresaSemCnpj_ExigeCnpj()
        {
            var employee = ValidEmployee();
            employee.IsCompany = true;
            var error = Support.SingleError(employee.Validate());
            Assert.Equal("[VER.REQUIRED] Cnpj: O campo Cnpj é obrigatório.", error.ToString());
            employee.Cnpj = "12.ABC.345/01DE-35";
            Assert.True(employee.Validate().IsSuccess);
        }

        [Fact]
        public void Personalizacao_NomeFuncaoCodigoGravidade_Aplicados()
        {
            var person = new Person { Name = "", Salary = -10m };
            var result = Veritas.For(person)
                .Field(x => x.Name)
                    .Required().WithName("nome completo")
                .Field(x => x.Salary)
                    .Positive(x => $"O salário de {x.Name} precisa ser positivo, mas veio {x.Salary}.", "RH001")
                    .WithSeverity(Severity.Warning)
                .Validate();

            Assert.Equal("O campo nome completo é obrigatório.", result.Errors[0].Message);
            Assert.Equal("Name", result.Errors[0].Field);
            Assert.Equal("RH001", result.Errors[1].Code);
            Assert.Equal("O salário de  precisa ser positivo, mas veio -10.", result.Errors[1].Message);
            Assert.Equal(Severity.Warning, result.Errors[1].Severity);
        }

        [Fact]
        public void WithMessage_RegraAnterior_Substituida()
        {
            var person = new Person { Name = "Al" };
            var error = Support.SingleError(Veritas.For(person)
                .Field(x => x.Name).MinLength(3).WithMessage("O nome precisa de {min} letras ou mais.").WithCode("RH010")
                .Validate());
            Assert.Equal("[RH010] Name: O nome precisa de 3 letras ou mais.", error.ToString());
        }

        [Fact]
        public void Provedor_MensagensDaEmpresa_SubstituemPadrao()
        {
            var messages = new DictionaryMessageProvider(new Dictionary<string, string>
            {
                ["VER.REQUIRED"] = "Por favor, preencha o campo {field}.",
            });

            var error = Support.SingleError(Veritas.For(new Person(), messages).Field(x => x.Name).Required().Validate());
            Assert.Equal("Por favor, preencha o campo Name.", error.Message);
        }

        [Fact]
        public void Must_RegraDeNegocio_UsadaComoEscape()
        {
            var person = new Person { Name = "Ana", BirthDate = DateTime.Today.AddDays(1) };
            var error = Support.SingleError(Veritas.For(person)
                .Field(x => x.BirthDate)
                    .Must(date => date <= DateTime.Today, "A data de nascimento não pode estar no futuro.", "RH002")
                .Validate());
            Assert.Equal("[RH002] BirthDate: A data de nascimento não pode estar no futuro.", error.ToString());
        }

        [Fact]
        public void FailFast_ParaNoPrimeiroCampo()
        {
            var person = new Person { Name = null, Salary = 0m };
            var builder = Veritas.For(person)
                .Field(x => x.Name).Required()
                .Field(x => x.Salary).Positive();
            Assert.Equal(2, builder.Validate().Errors.Count);
            Assert.Single(builder.Validate(ValidationMode.FailFast).Errors);
        }

        [Fact]
        public void Combine_VariosResultados_AcumulaErros()
        {
            Result<Unit> all = Result.Combine(
                Veritas.For(new Person()).Field(x => x.Name).Required().Validate().Map(_ => Unit.Value),
                Veritas.For(new Address()).Field(x => x.City).Required().Validate().Map(_ => Unit.Value));
            Assert.Equal(2, all.Errors.Count);

            Result<string> label = Result.Combine(
                Result.Success("Ana"),
                Result.Success(30),
                (name, age) => $"{name}, {age} anos");
            Assert.Equal("Ana, 30 anos", label.Value);
        }

        [Fact]
        public void Algoritmos_Exemplos_DigitosConhecidos()
        {
            Result<char> cpfDigit = Modulo11.ComputeDigit("529982247", WeightSequence.Descending(2), Modulo11Policy.Complement());
            Assert.Equal('2', cpfDigit.Value);
            Assert.Equal('1', Modulo11.ComputeDigit("1122233300018", WeightSequence.Cyclic(2, 9), Modulo11Policy.Complement()).Value);
            Assert.Equal('5', Modulo10.ComputeGtinDigit("789835741001").Value);
            Assert.Equal('3', Luhn.ComputeDigit("7992739871").Value);
            Assert.Equal("29B1", Crc16Ccitt.ComputeHex("123456789"));
            Assert.Equal("VER.ALGORITHM.NON_DIGIT", Modulo11.ComputeDigit("12A", WeightSequence.Descending(2), Modulo11Policy.Complement()).Errors[0].Code);
        }

        [Fact]
        public void Texto_NormalizarEMascarar_Exemplos()
        {
            Assert.Equal("52998224725", Normalizer.DigitsOnly("529.982.247-25"));
            Assert.Equal("12ABC34501DE35", Normalizer.AlphanumericOnly("12.abc.345/01de-35"));
            Assert.Equal("Joao Conceicao", Normalizer.RemoveAccents("João Conceição"));
            Assert.True(Normalizer.IsRepeatedSequence("11111111111"));
            Assert.Equal("529.982.247-25", Masker.Apply("52998224725", "000.000.000-00").Value);
            Assert.Equal("VER.MASK.MISMATCH", Masker.Apply("123", "000.000.000-00").Errors[0].Code);
            Assert.Equal("529.***.***-25", Masker.Redact("529.982.247-25", 3, 2));
            Assert.Equal("an*.*****@empresa.com.br", Masker.Redact("ana.souza@empresa.com.br", 2, 12));
        }

        [Fact]
        public void Vigencia_TabelaVersionada_Exemplo()
        {
            var rates = new VersionedTable<string, decimal>(new[]
            {
                new VersionedEntry<string, decimal>("CBS", new Validity(new DateTime(2026, 1, 1), new DateTime(2026, 12, 31)), 0.009m),
                new VersionedEntry<string, decimal>("CBS", new Validity(new DateTime(2027, 1, 1)), 0.088m),
            });

            Assert.Equal(0.009m, rates.Get("CBS", new DateTime(2026, 6, 15)).Value);
            Assert.Equal(0.088m, rates.Get("CBS", new DateTime(2030, 1, 1)).Value);
            Assert.Equal("Nenhum valor vigente para a chave CBS em 2025-12-31.", rates.Get("CBS", new DateTime(2025, 12, 31)).Errors[0].Message);
            Assert.True(SystemClock.Instance.Today <= DateTime.Today);
        }

        [Fact]
        public void Tabelas_CsvEDominio_Exemplo()
        {
            const string csv = "# fonte: IBGE\n# data: 2026-01-01\nsigla;nome\nSP;São Paulo\nRJ;Rio de Janeiro\n";
            CsvTable table = EmbeddedCsvReader.Parse(csv).Value;
            Assert.Equal("IBGE", table.Metadata["fonte"]);
            Assert.Equal(1, table.IndexOf("nome"));

            var states = new InMemoryTable<string, string>(table.Rows.Select(row => new KeyValuePair<string, string>(row[0], row[1])));
            Assert.Equal("Rio de Janeiro", states.Get("RJ").Value);
            Assert.Equal("A chave MG não existe na tabela.", states.Get("MG").Errors[0].Message);
        }

        [Fact]
        public void Xml_Esquema_Exemplo()
        {
            var validator = new XmlSchemaValidator(typeof(ReadmeExamplesTests).Assembly, "VeritasLib.Tests.Resources.pessoa.xsd");
            Result<Unit> result = validator.Validate("<pessoa xmlns=\"urn:veritas:teste\"><nome>Ana</nome><idade>trinta</idade></pessoa>");
            Assert.Equal("VER.XML.SCHEMA_VIOLATION", result.Errors[0].Code);
            Assert.StartsWith("Linha 1, coluna ", result.Errors[0].Message, StringComparison.Ordinal);
        }
    }
}
