using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Rules.Conversion;
using MaatLib.Rules.Security;
using Xunit;

namespace MaatLib.Rules.Tests.Documentation
{
    /// <summary>Cada teste reproduz um exemplo de src/Maat.Rules/README.md. Se um falhar, o README está desatualizado.</summary>
    public sealed class ReadmeExamplesTests
    {
        private static readonly FixedClock Clock = new FixedClock(new DateTimeOffset(2026, 12, 2, 10, 0, 0, TimeSpan.Zero));

        [Fact]
        public void PrimeiroUso_FormularioValido_Sucesso()
        {
            var form = new SignUpForm(Clock)
            {
                Login = "ana-souza",
                Password = "Maat#2026",
                ConfirmPassword = "Maat#2026",
                Website = null,
                Quantity = "10",
                BirthDate = new DateTime(1990, 5, 20),
                Tags = new[] { "erp", "fiscal" },
            };

            Assert.Equal("Cadastro válido.", form.Validate().Match(ok => "Cadastro válido.", errors => string.Join(Environment.NewLine, errors.Select(e => e.Message))));
        }

        [Fact]
        public void PrimeiroUso_FormularioInvalido_ListaErros()
        {
            var form = new SignUpForm(Clock)
            {
                Login = "Ana Souza",
                Password = "anasouza",
                ConfirmPassword = "ana",
                Website = "ftp://ana.dev",
                Quantity = "dez",
                BirthDate = new DateTime(2010, 5, 20),
                Tags = new[] { "erp", "fiscal", "erp" },
            };

            Assert.Equal(
                new[]
                {
                    "[MAAT.FORMAT.SLUG] Login: O campo Login deve conter apenas letras minúsculas, dígitos e hifens entre palavras.",
                    "[MAAT.SECURITY.STRONG_PASSWORD] Password: A senha em Password é fraca: deve ter uma letra maiúscula.",
                    "[MAAT.COMPARE.EQUAL_TO] ConfirmPassword: O campo ConfirmPassword deve ser igual ao campo Password.",
                    "[MAAT.FORMAT.URL] Website: O campo Website deve ser uma URL absoluta com um destes esquemas: http, https.",
                    "[MAAT.CONVERT.INVALID] Quantity: O campo Quantity não pode ser convertido para Int32.",
                    "[MAAT.DATE.MIN_AGE] BirthDate: A idade em BirthDate deve ser de pelo menos 18 anos.",
                    "[MAAT.COLLECTION.UNIQUE] Tags: O campo Tags não pode ter itens repetidos (erp).",
                },
                form.Validate().Errors.Select(e => e.ToString()).ToArray());
        }

        [Fact]
        public void PrimeiroUso_SiteVazio_PassaPorSerOpcional()
        {
            var form = new SignUpForm(Clock)
            {
                Login = "ana-souza",
                Password = "Maat#2026",
                ConfirmPassword = "Maat#2026",
                Website = "  ",
                Quantity = "1",
                BirthDate = new DateTime(1990, 5, 20),
            };

            Assert.True(form.Validate().IsSuccess);
        }

        [Fact]
        public void Personalizacao_MensagemCodigoEMarcadores()
        {
            var form = new SignUpForm { Tags = new[] { "a", "b", "c", "d" } };
            var result = Maat.For(form)
                .Field(x => x.Tags).MaxCount(3, "Use no máximo {max} etiquetas; você usou {count}.", "APP.TAGS")
                .Validate();

            Assert.Equal("[APP.TAGS] Tags: Use no máximo 3 etiquetas; você usou 4.", result.Errors[0].ToString());
        }

        [Fact]
        public void Cenarios_ForEach_ErrosComIndice()
        {
            var order = new Order
            {
                Items = new[]
                {
                    new OrderItem { Sku = "A1", Price = 10m },
                    new OrderItem { Sku = null, Price = 0.001m },
                },
            };

            var result = Maat.For(order).Field(x => x.Items).Unique(i => i.Sku).ForEach(new OrderItemContract()).NotEmpty().Validate();

            Assert.Equal(
                new[]
                {
                    "[MAAT.REQUIRED] Items[1].Sku: O campo Sku é obrigatório.",
                    "[MAAT.NUMBER.MAX_DECIMAL_PLACES] Items[1].Price: O campo Price deve ter no máximo 2 casas decimais.",
                },
                result.Errors.Select(e => e.ToString()).ToArray());
        }

        [Theory]
        [InlineData("529.982.247-25", true)]
        [InlineData("11.222.333/0001-81", true)]
        [InlineData("123", false)]
        public void Cenarios_Or_CpfOuCnpj(string document, bool valid)
        {
            var customer = new Customer { Document = document };
            var result = Maat.For(customer).Field(x => x.Document).Required().Or(r => r.Cpf(), r => r.Cnpj()).Validate();

            Assert.Equal(valid, result.IsSuccess);
            if (!valid)
            {
                Assert.Equal("[MAAT.COMPOSITION.OR] Document: O campo Document deve atender a pelo menos uma das alternativas.", result.Errors[0].ToString());
            }
        }

        [Fact]
        public void Cenarios_Not_LoginReservado()
        {
            var customer = new Customer { Login = "Admin" };
            var result = Maat.For(customer)
                .Field(x => x.Login).Not(r => r.EqualIgnoringCaseAndAccents("admin"), "O login {value} é reservado.")
                .Validate();

            Assert.Equal("[MAAT.COMPOSITION.NOT] Login: O login Admin é reservado.", result.Errors[0].ToString());
        }

        [Theory]
        [InlineData("1.234,56", null)]
        [InlineData("1234.56", "[MAAT.CONVERT.INVALID] Amount: O campo Amount não pode ser convertido para Decimal.")]
        [InlineData("0,00", "[MAAT.GREATER_THAN] Amount: O campo Amount deve ser maior que 0.")]
        [InlineData("10,999", "[MAAT.NUMBER.MAX_DECIMAL_PLACES] Amount: O campo Amount deve ter no máximo 2 casas decimais.")]
        public void Cenarios_ConvertTo_DecimalEmPtBr(string amount, string? error)
        {
            var form = new PaymentForm { Amount = amount };
            var result = Maat.For(form)
                .Field(x => x.Amount).Required()
                    .ConvertTo(Converters.Decimal(CultureInfo.GetCultureInfo("pt-BR"))).GreaterThan(0m).MaxDecimalPlaces(2)
                .Validate();

            Assert.Equal(error, result.IsSuccess ? null : result.Errors[0].ToString());
        }

        [Fact]
        public async Task Cenarios_MustAsync_ConsultaAssincrona()
        {
            Func<string?, CancellationToken, Task<bool>> loginIsFree = (login, token) => Task.FromResult(login != "ana");
            var customer = new Customer { Login = "ana" };

            var result = await Maat.For(customer)
                .Field(x => x.Login).Required().MustAsync(loginIsFree, "O login {value} já existe.", "APP.LOGIN_TAKEN")
                .ValidateAsync(CancellationToken.None);

            Assert.Equal("[APP.LOGIN_TAKEN] Login: O login ana já existe.", result.Errors[0].ToString());
        }

        [Fact]
        public void Cenarios_DatasComRelogio()
        {
            var invoice = new Invoice { IssueDate = new DateTime(2026, 12, 3), DueDate = new DateTime(2026, 12, 1) };
            var result = Maat.For(invoice)
                .Field(x => x.IssueDate).NotInFuture(Clock)
                .Field(x => x.DueDate).After(x => x.IssueDate)
                .Validate();

            Assert.Equal(
                new[]
                {
                    "[MAAT.DATE.NOT_IN_FUTURE] IssueDate: O campo IssueDate não pode estar no futuro.",
                    "[MAAT.DATE.AFTER] DueDate: O campo DueDate deve ser posterior a 03/12/2026.",
                },
                result.Errors.Select(e => e.ToString()).ToArray());
        }

        [Fact]
        public void Cenarios_Upload()
        {
            var upload = new Upload { FileName = "../nota.pdf", Content = new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D, 0x31 } };
            var result = Maat.For(upload)
                .Field(x => x.FileName).Required().SafeFileName()
                .Field(x => x.Content).Required().MaxSize(5 * 1024 * 1024).FileSignature(FileType.Pdf | FileType.Png)
                .Validate();

            Assert.Equal("[MAAT.SECURITY.SAFE_FILE_NAME] FileName: O campo FileName deve ser um nome de arquivo seguro.", Assert.Single(result.Errors).ToString());
        }

        [Fact]
        public void Cenarios_Enum()
        {
            var customer = new Customer { Status = (Status)99 };
            var result = Maat.For(customer).Field(x => x.Status).IsInEnum().Validate();

            Assert.Equal("[MAAT.ENUM.IN_ENUM] Status: O campo Status deve ser um valor de Status.", result.Errors[0].ToString());
        }
    
        [Theory]
        [InlineData(null, true, true)]
        [InlineData("", false, true)]
        [InlineData("  ", false, true)]
        [InlineData("ana@empresa.com.br", true, true)]
        public void Faq_OptionalVersusSemRequired(string? email, bool withoutOptional, bool withOptional)
        {
            var customer = new Customer { Login = email };
            Assert.Equal(withoutOptional, Maat.For(customer).Field(x => x.Login).Email().Validate().IsSuccess);
            Assert.Equal(withOptional, Maat.For(customer).Field(x => x.Login).Optional().Email().Validate().IsSuccess);
        }

        [Theory]
        [InlineData("1234.56", true, false)]
        [InlineData("1.234,56", false, true)]
        public void Faq_IsDecimalDependeDaCultura(string amount, bool invariant, bool brazil)
        {
            var form = new PaymentForm { Amount = amount };
            Assert.Equal(invariant, Maat.For(form).Field(x => x.Amount).IsDecimal().Validate().IsSuccess);
            Assert.Equal(brazil, Maat.For(form).Field(x => x.Amount).IsDecimal(CultureInfo.GetCultureInfo("pt-BR")).Validate().IsSuccess);
        }

        [Fact]
        public void Recursos_ConversoresSozinhos()
        {
            Result<int> quantity = Converters.Int32(CultureInfo.InvariantCulture).Convert("42");
            Result<bool> active = Converters.Boolean.Convert("Não");
            Assert.Equal(Result.Success(42), quantity);
            Assert.Equal(Result.Success(false), active);
            Assert.True(PasswordOptions.Default.MaxSequenceLength == 3 && PasswordOptions.Default.MinLength == 8);
        }

        [Fact]
        public void Recursos_CodigosDeErro()
        {
            var form = new SignUpForm(Clock) { Tags = new[] { "a", "a" } };
            var result = Maat.For(form).Field(x => x.Tags).Unique().Validate();
            Assert.Contains(result.Errors, e => e.Code == CollectionErrorCodes.Unique);
        }
    }
}
