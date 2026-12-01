using System;
using System.Collections.Generic;
using MaatLib.Tests.Fluent;
using Xunit;

namespace MaatLib.Tests.Rules
{
    public sealed class RuleSemanticsTests
    {
        private static Result<Box<TField>> Run<TField>(TField value, Func<IRuleBuilder<Box<TField>, TField>, IContractBuilder<Box<TField>>> rule) =>
            rule(Maat.For(new Box<TField>(value)).Field(x => x.Value)).Validate();

        private static void Valid<TField>(TField value, Func<IRuleBuilder<Box<TField>, TField>, IContractBuilder<Box<TField>>> rule) =>
            Assert.True(Run(value, rule).IsSuccess);

        private static void Invalid<TField>(TField value, Func<IRuleBuilder<Box<TField>, TField>, IContractBuilder<Box<TField>>> rule, string code, string message)
        {
            var error = Support.SingleError(Run(value, rule));
            Assert.Equal(new Error(code, message, "Value"), error);
        }

        private static IEnumerable<int> Lazy(params int[] values)
        {
            foreach (var value in values)
            {
                yield return value;
            }
        }

        [Theory]
        [InlineData("a")]
        [InlineData(" a ")]
        public void Required_TextoPreenchido_Valido(string value) => Valid<string?>(value, b => b.Required());

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public void Required_TextoVazio_FalhaObrigatorio(string? value) =>
            Invalid(value, b => b.Required(), "MAAT.REQUIRED", "O campo Value é obrigatório.");

        [Fact]
        public void Required_ObjetoEAnulavel_ExigeValor()
        {
            Valid<Address?>(new Address(), b => b.Required());
            Invalid<Address?>(null, b => b.Required(), "MAAT.REQUIRED", "O campo Value é obrigatório.");
            Valid<int?>(0, b => b.Required());
            Invalid<int?>(null, b => b.Required(), "MAAT.REQUIRED", "O campo Value é obrigatório.");
        }

        [Fact]
        public void NotNull_ObjetoEAnulavel_ExigeValor()
        {
            Valid<Address?>(new Address(), b => b.NotNull());
            Invalid<Address?>(null, b => b.NotNull(), "MAAT.NOT_NULL", "O campo Value não pode ser nulo.");
            Valid<int?>(0, b => b.NotNull());
            Invalid<int?>(null, b => b.NotNull(), "MAAT.NOT_NULL", "O campo Value não pode ser nulo.");
            Valid<string?>(string.Empty, b => b.NotNull());
        }

        [Fact]
        public void Null_ObjetoEAnulavel_ExigeNulo()
        {
            Valid<Address?>(null, b => b.Null());
            Invalid<Address?>(new Address(), b => b.Null(), "MAAT.NULL", "O campo Value deve ser nulo.");
            Valid<int?>(null, b => b.Null());
            Invalid<int?>(0, b => b.Null(), "MAAT.NULL", "O campo Value deve ser nulo.");
        }

        [Fact]
        public void NotEmpty_TextoEColecao_ExigeConteudo()
        {
            Valid<string?>(" ", b => b.NotEmpty());
            Invalid<string?>(null, b => b.NotEmpty(), "MAAT.NOT_EMPTY", "O campo Value não pode ser vazio.");
            Invalid<string?>(string.Empty, b => b.NotEmpty(), "MAAT.NOT_EMPTY", "O campo Value não pode ser vazio.");
            Valid<IEnumerable<int>?>(new[] { 1 }, b => b.NotEmpty());
            Valid<IEnumerable<int>?>(Lazy(1, 2), b => b.NotEmpty());
            Invalid<IEnumerable<int>?>(null, b => b.NotEmpty(), "MAAT.NOT_EMPTY", "O campo Value não pode ser vazio.");
            Invalid<IEnumerable<int>?>(Lazy(), b => b.NotEmpty(), "MAAT.NOT_EMPTY", "O campo Value não pode ser vazio.");
        }

        [Fact]
        public void Empty_TextoEColecao_ExigeVazio()
        {
            Valid<string?>(null, b => b.Empty());
            Valid<string?>(string.Empty, b => b.Empty());
            Invalid<string?>(" ", b => b.Empty(), "MAAT.EMPTY", "O campo Value deve ser vazio.");
            Valid<IEnumerable<int>?>(null, b => b.Empty());
            Valid<IEnumerable<int>?>(Lazy(), b => b.Empty());
            Invalid<IEnumerable<int>?>(Lazy(1), b => b.Empty(), "MAAT.EMPTY", "O campo Value deve ser vazio.");
        }

        [Fact]
        public void GreaterThan_Limites_ExigeEstritamenteMaior()
        {
            Valid(6m, b => b.GreaterThan(5m));
            Invalid(5m, b => b.GreaterThan(5m), "MAAT.GREATER_THAN", "O campo Value deve ser maior que 5.");
            Valid<decimal?>(null, b => b.GreaterThan(5m));
            Invalid<decimal?>(5.5m, b => b.GreaterThan(6.5m), "MAAT.GREATER_THAN", "O campo Value deve ser maior que 6.5.");
        }

        [Fact]
        public void GreaterThanOrEqual_Limites_AceitaIgual()
        {
            Valid(5, b => b.GreaterThanOrEqual(5));
            Invalid(4, b => b.GreaterThanOrEqual(5), "MAAT.GREATER_THAN_OR_EQUAL", "O campo Value deve ser maior ou igual a 5.");
        }

        [Fact]
        public void LessThan_Limites_ExigeEstritamenteMenor()
        {
            Valid(4, b => b.LessThan(5));
            Invalid(5, b => b.LessThan(5), "MAAT.LESS_THAN", "O campo Value deve ser menor que 5.");
        }

        [Fact]
        public void LessThanOrEqual_Limites_AceitaIgual()
        {
            Valid(5, b => b.LessThanOrEqual(5));
            Invalid(6, b => b.LessThanOrEqual(5), "MAAT.LESS_THAN_OR_EQUAL", "O campo Value deve ser menor ou igual a 5.");
            Invalid(new DateTime(2026, 1, 2), b => b.LessThanOrEqual(new DateTime(2026, 1, 1)), "MAAT.LESS_THAN_OR_EQUAL", "O campo Value deve ser menor ou igual a 01/01/2026 00:00:00.");
        }

        [Fact]
        public void Comparacao_OutroCampo_LidoNaValidacao()
        {
            var employee = new Employee { Salary = 5000m, SalaryCap = 4000m };
            var error = Support.SingleError(Maat.For(employee)
                .Field(x => x.Salary).LessThanOrEqual(x => x.SalaryCap, "O salário não pode passar de {compare}.")
                .Validate());
            Assert.Equal(new Error("MAAT.LESS_THAN_OR_EQUAL", "O salário não pode passar de 4000.", "Salary"), error);
            employee.SalaryCap = 5000m;
            Assert.True(Maat.For(employee).Field(x => x.Salary).LessThanOrEqual(x => x.SalaryCap).Validate().IsSuccess);
        }

        [Fact]
        public void Comparacao_OutroCampoNulo_LancaArgumentNullException()
        {
            var builder = Maat.For(new RuleModel()).Field(x => x.Amount);
            Support.ThrowsNull("other", () => builder.GreaterThan((Func<RuleModel, decimal>)null!));
            Support.ThrowsNull("other", () => builder.Equal((Func<RuleModel, decimal>)null!));
            Support.ThrowsNull("other", () => builder.NotEqual((Func<RuleModel, decimal>)null!));
        }

        [Fact]
        public void Equal_Valores_ComparaPorIgualdadeOrdinal()
        {
            Valid<string?>("a", b => b.Equal("a"));
            Valid<string?>(null, b => b.Equal("a"));
            Invalid<string?>("A", b => b.Equal("a"), "MAAT.EQUAL", "O campo Value deve ser igual a a.");
        }

        [Fact]
        public void NotEqual_Valores_ExigeDiferente()
        {
            Valid<string?>("A", b => b.NotEqual("a"));
            Valid<string?>(null, b => b.NotEqual((string?)null));
            Invalid<string?>("a", b => b.NotEqual("a"), "MAAT.NOT_EQUAL", "O campo Value deve ser diferente de a.");
        }

        [Fact]
        public void Between_Limites_Inclusivos()
        {
            Valid(1, b => b.Between(1, 3));
            Valid(3, b => b.Between(1, 3));
            Valid(2, b => b.Between(2, 2));
            Invalid(0, b => b.Between(1, 3), "MAAT.BETWEEN", "O campo Value deve estar entre 1 e 3.");
            Invalid(4, b => b.Between(1, 3), "MAAT.BETWEEN", "O campo Value deve estar entre 1 e 3.");
            Valid<int?>(null, b => b.Between(1, 3));
        }

        [Fact]
        public void Between_MaximoMenorQueMinimo_LancaArgumentOutOfRangeException() =>
            Support.ThrowsOutOfRange("max", "O máximo deve ser maior ou igual ao mínimo.", () => Maat.For(new RuleModel()).Field(x => x.Amount).Between(3m, 2m));

        [Fact]
        public void Sinal_Limites_ConsideraZero()
        {
            Valid(1, b => b.Positive());
            Invalid(0, b => b.Positive(), "MAAT.POSITIVE", "O campo Value deve ser maior que zero.");
            Valid(0, b => b.PositiveOrZero());
            Invalid(-1, b => b.PositiveOrZero(), "MAAT.POSITIVE_OR_ZERO", "O campo Value não pode ser negativo.");
            Valid(-1, b => b.Negative());
            Invalid(0, b => b.Negative(), "MAAT.NEGATIVE", "O campo Value deve ser menor que zero.");
            Valid<int?>(null, b => b.Positive());
        }

        [Theory]
        [InlineData("0")]
        [InlineData("9")]
        [InlineData("123")]
        [InlineData("-1")]
        [InlineData("+1")]
        [InlineData("12.34")]
        [InlineData("-0.5")]
        [InlineData("1.0")]
        [InlineData("1.9")]
        [InlineData("10.25")]
        public void IsNumber_Numeros_Valido(string value) => Valid<string?>(value, b => b.IsNumber());

        [Theory]
        [InlineData("")]
        [InlineData("a")]
        [InlineData("1a")]
        [InlineData("a1")]
        [InlineData("1.")]
        [InlineData(".5")]
        [InlineData("1.2.3")]
        [InlineData("1x5")]
        [InlineData("1.a")]
        [InlineData("1.5a")]
        [InlineData("+")]
        [InlineData("-")]
        [InlineData("+.5")]
        [InlineData("--1")]
        [InlineData(" 1")]
        [InlineData("1 ")]
        [InlineData("1,5")]
        [InlineData("١")]
        public void IsNumber_NaoNumeros_FalhaNumero(string value) =>
            Invalid<string?>(value, b => b.IsNumber(), "MAAT.NUMBER", "O campo Value deve ser numérico.");

        [Theory]
        [InlineData("ana.silva@totvs.com.br")]
        [InlineData("ab@cd.ef")]
        [InlineData("a@b.c")]
        [InlineData("first.last+tag@sub.domain.com.br")]
        public void Email_Validos_Aceitos(string value) => Valid<string?>(value, b => b.Email());

        [Theory]
        [InlineData("a@b")]
        [InlineData("@b.c")]
        [InlineData("a@.c")]
        [InlineData("a@b.")]
        [InlineData("a@b@c.d")]
        [InlineData("a@b..c")]
        [InlineData("a@b.c.")]
        [InlineData(" a@b.c")]
        [InlineData("a@b.c ")]
        [InlineData("a b@c.d")]
        [InlineData("a@b c.d")]
        [InlineData("a@b.c d")]
        [InlineData("ab")]
        [InlineData("a@b.c@d")]
        [InlineData("a@b.\tc")]
        [InlineData("a\n@b.c")]
        public void Email_Invalidos_FalhaEmail(string value) =>
            Invalid<string?>(value, b => b.Email(), "MAAT.EMAIL", "O campo Value deve ser um e-mail válido.");

        [Fact]
        public void Matches_Padrao_Avaliado()
        {
            Valid<string?>("123", b => b.Matches("^[0-9]+$"));
            Invalid<string?>("12a", b => b.Matches("^[0-9]+$"), "MAAT.MATCHES", "O campo Value está em um formato inválido.");
            Support.ThrowsNull("pattern", () => Maat.For(new RuleModel()).Field(x => x.Text).Matches(null!));
        }

        [Fact]
        public void Length_Faixa_LimitesInclusivos()
        {
            Valid<string?>("ab", b => b.Length(2, 3));
            Valid<string?>("abc", b => b.Length(2, 3));
            Valid<string?>(string.Empty, b => b.Length(0, 0));
            Invalid<string?>("a", b => b.Length(2, 3), "MAAT.LENGTH", "O campo Value deve ter entre 2 e 3 caracteres.");
            Invalid<string?>("abcd", b => b.Length(2, 3, "{length} de {min}-{max}"), "MAAT.LENGTH", "4 de 2-3");
        }

        [Fact]
        public void Length_Exato_ExigeQuantidade()
        {
            Valid<string?>("abc", b => b.Length(3));
            Invalid<string?>("ab", b => b.Length(3), "MAAT.EXACT_LENGTH", "O campo Value deve ter exatamente 3 caracteres.");
            Invalid<string?>("abcd", b => b.Length(3), "MAAT.EXACT_LENGTH", "O campo Value deve ter exatamente 3 caracteres.");
        }

        [Fact]
        public void MinMaxLength_Limites_Inclusivos()
        {
            Valid<string?>("ab", b => b.MinLength(2));
            Invalid<string?>("a", b => b.MinLength(2), "MAAT.MIN_LENGTH", "O campo Value deve ter ao menos 2 caracteres.");
            Valid<string?>("ab", b => b.MaxLength(2));
            Invalid<string?>("abc", b => b.MaxLength(2), "MAAT.MAX_LENGTH", "O campo Value deve ter no máximo 2 caracteres.");
            Valid<string?>(null, b => b.MinLength(2).MaxLength(2).Length(2).Length(2, 3).Email().IsNumber().Matches("x").Cpf().Cnpj());
        }

        [Fact]
        public void Length_LimitesInvalidos_LancaArgumentOutOfRangeException()
        {
            const string negative = "O tamanho não pode ser negativo.";
            var builder = Maat.For(new RuleModel()).Field(x => x.Text);
            Support.ThrowsOutOfRange("min", negative, () => builder.Length(-1, 2));
            Support.ThrowsOutOfRange("max", "O máximo deve ser maior ou igual ao mínimo.", () => builder.Length(3, 2));
            Support.ThrowsOutOfRange("length", negative, () => builder.Length(-1));
            Support.ThrowsOutOfRange("min", negative, () => builder.MinLength(-1));
            Support.ThrowsOutOfRange("max", negative, () => builder.MaxLength(-1));
            Valid<string?>(string.Empty, b => b.MinLength(0).MaxLength(0).Length(0));
        }

        [Theory]
        [InlineData("529.982.247-25")]
        [InlineData("52998224725")]
        [InlineData("10000000019")]
        [InlineData("10000000108")]
        [InlineData("10000000280")]
        [InlineData("10000000604")]
        [InlineData("10000000795")]
        [InlineData("10000002810")]
        public void Cpf_Validos_Aceitos(string value) => Valid<string?>(value, b => b.Cpf());

        [Theory]
        [InlineData("529.982.247-35")]
        [InlineData("529.982.247-26")]
        [InlineData("111.111.111-11")]
        [InlineData("5299822472")]
        [InlineData("529982247250")]
        [InlineData("5299822472a")]
        [InlineData("")]
        public void Cpf_Invalidos_FalhaCpf(string value) =>
            Invalid<string?>(value, b => b.Cpf(), "MAAT.CPF.INVALID", "O CPF " + value + " não é válido.");

        [Theory]
        [InlineData("11.222.333/0001-81")]
        [InlineData("11222333000181")]
        [InlineData("12.ABC.345/01DE-35")]
        [InlineData("12abc34501de35")]
        public void Cnpj_Validos_Aceitos(string value) => Valid<string?>(value, b => b.Cnpj());

        [Theory]
        [InlineData("11222333000191")]
        [InlineData("11222333000182")]
        [InlineData("00000000000000")]
        [InlineData("1122233300018")]
        [InlineData("112223330001810")]
        [InlineData("12ABC34501DE3A")]
        [InlineData("12ABC345*1DE03")]
        [InlineData("12ABC34501DE3")]
        public void Cnpj_Invalidos_FalhaCnpj(string value) =>
            Invalid<string?>(value, b => b.Cnpj(), "MAAT.CNPJ.INVALID", "O CNPJ " + value + " não é válido.");

        [Fact]
        public void Regras_ConstrutorNulo_LancaArgumentNullException()
        {
            IRuleBuilder<RuleModel, string?> nothing = null!;
            Support.ThrowsNull("builder", () => nothing.Required());
            Support.ThrowsNull("builder", () => nothing.Required(m => "x"));
        }

        [Fact]
        public void Regras_MensagemFuncaoNula_LancaArgumentNullException() =>
            Support.ThrowsNull("message", () => Maat.For(new RuleModel()).Field(x => x.Text).Required((Func<RuleModel, string>)null!));

        [Fact]
        public void ExemploDoUsuario_RegrasNomeadas_ValidaComoCombinado()
        {
            var employee = new Employee { Name = "52998224726", Salary = 5000m, SalaryCap = 4000m, IsCompany = true };
            var result = Maat.For(employee)
                .Field(x => x.Name)
                    .Required("Informe o CPF do colaborador.")
                    .Cpf("O CPF {value} não é válido.")
                .Field(x => x.Salary)
                    .Positive()
                    .LessThanOrEqual(x => x.SalaryCap, "O salário não pode passar de {compare}.")
                .Field(x => x.Address).When(x => x.IsCompany).Required().SetContract(new AddressContract())
                .Validate();
            Assert.Equal(
                new[]
                {
                    new Error("MAAT.CPF.INVALID", "O CPF 52998224726 não é válido.", "Name"),
                    new Error("MAAT.LESS_THAN_OR_EQUAL", "O salário não pode passar de 4000.", "Salary"),
                    new Error("MAAT.REQUIRED", "O campo Address é obrigatório.", "Address"),
                },
                result.Errors);
        }
    }

    public sealed class Box<TField>
    {
        public Box(TField value) => Value = value;

        public TField Value { get; }
    }
}
