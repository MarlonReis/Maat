using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Fluent;
using Xunit;

namespace MaatLib.Rules.Tests
{
    public sealed class PresenceTests
    {
        private const string NotDefaultMessage = "O campo Value não pode ter o valor padrão.";

        [Fact]
        public void NotDefault_ValorPadrao_FalhaNotDefault()
        {
            Check.Invalid(0, b => b.NotDefault(), PresenceErrorCodes.NotDefault, NotDefaultMessage);
            Check.Invalid(Guid.Empty, b => b.NotDefault(), PresenceErrorCodes.NotDefault, NotDefaultMessage);
            Check.Invalid(DateTime.MinValue, b => b.NotDefault(), PresenceErrorCodes.NotDefault, NotDefaultMessage);
            Check.Invalid<int?>(0, b => b.NotDefault(), PresenceErrorCodes.NotDefault, NotDefaultMessage);
        }

        [Fact]
        public void NotDefault_ValorPreenchido_Valido()
        {
            Check.Valid(1, b => b.NotDefault());
            Check.Valid(-1, b => b.NotDefault());
            Check.Valid(Guid.NewGuid(), b => b.NotDefault());
            Check.Valid<int?>(null, b => b.NotDefault());
            Check.Valid<int?>(5, b => b.NotDefault());
        }

        [Fact]
        public void NotDefault_Sobrecargas_SeguemAConvencao()
        {
            Check.Overloads(0, PresenceErrorCodes.NotDefault, NotDefaultMessage, (b, m, c) => b.NotDefault(m, c), (b, m, c) => b.NotDefault(m, c));
            Check.Overloads<int?>(0, PresenceErrorCodes.NotDefault, NotDefaultMessage, (b, m, c) => b.NotDefault(m, c), (b, m, c) => b.NotDefault(m, c));
        }

        [Fact]
        public void HasValue_AnulavelSemValor_FalhaHasValue()
        {
            Check.Valid<int?>(0, b => b.HasValue());
            Check.Overloads<int?>(null, PresenceErrorCodes.HasValue, "O campo Value deve ter um valor.", (b, m, c) => b.HasValue(m, c), (b, m, c) => b.HasValue(m, c));
        }

        [Fact]
        public void NotEmpty_Guid_ExigeGuidPreenchido()
        {
            Check.Valid(Guid.NewGuid(), b => b.NotEmpty());
            Check.Valid<Guid?>(Guid.NewGuid(), b => b.NotEmpty());
            Check.Invalid<Guid?>(null, b => b.NotEmpty(), CoreErrorCodes.NotEmpty, "O campo Value não pode ser vazio.");
            Check.Overloads(Guid.Empty, CoreErrorCodes.NotEmpty, "O campo Value não pode ser vazio.", (b, m, c) => b.NotEmpty(m, c), (b, m, c) => b.NotEmpty(m, c));
            Check.Overloads<Guid?>(Guid.Empty, CoreErrorCodes.NotEmpty, "O campo Value não pode ser vazio.", (b, m, c) => b.NotEmpty(m, c), (b, m, c) => b.NotEmpty(m, c));
        }

        [Fact]
        public void Empty_Guid_ExigeGuidVazio()
        {
            Check.Valid(Guid.Empty, b => b.Empty());
            Check.Valid<Guid?>(null, b => b.Empty());
            Check.Valid<Guid?>(Guid.Empty, b => b.Empty());
            Check.Overloads(Guid.NewGuid(), CoreErrorCodes.Empty, "O campo Value deve ser vazio.", (b, m, c) => b.Empty(m, c), (b, m, c) => b.Empty(m, c));
            Check.Overloads<Guid?>(Guid.NewGuid(), CoreErrorCodes.Empty, "O campo Value deve ser vazio.", (b, m, c) => b.Empty(m, c), (b, m, c) => b.Empty(m, c));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Optional_TextoAusente_NaoExecutaAsRegrasSeguintes(string? value) =>
            Check.Valid(value, b => b.Optional().Email().MinLength(10));

        [Fact]
        public void Optional_TextoPresente_ExecutaAsRegras() =>
            Check.Invalid<string?>("abc", b => b.Optional().Email(), CoreErrorCodes.Email);

        [Fact]
        public void Optional_ColecaoEObjetos_ConferePresenca()
        {
            Check.Valid<IEnumerable<int>?>(new int[0], b => b.Optional().Must(_ => false));
            Check.Invalid<IEnumerable<int>?>(new[] { 1 }, b => b.Optional().Must(_ => false), CoreErrorCodes.PredicateInvalid);
            Check.Invalid<int?>(0, b => b.Optional().Must(_ => false), CoreErrorCodes.PredicateInvalid);
            Check.Valid<int?>(null, b => b.Optional().Must(_ => false));
        }

        [Fact]
        public void Optional_ConfiguracoesDaRegra_RepassadasAoCampo()
        {
            var error = Check.Error<string?>("abc", b => b.Optional().When(_ => true).Email().WithMessage("m {field}").WithCode("C").WithSeverity(Severity.Warning).WithName("E-mail"));
            Assert.Equal(new Error("C", "m E-mail", "Value", Severity.Warning), error);
            var dynamicMessage = Check.Error<string?>("abc", b => b.Optional().Email().WithMessage(x => "fn " + x.Name));
            Assert.Equal("fn Ana", dynamicMessage.Message);
            Check.Valid<string?>("abc", b => b.Optional().When(_ => false).Email());
        }

        [Fact]
        public void Optional_SobrecargasDeAddRule_EnvolvemARegra()
        {
            Assert.Equal("fixa", Check.Error<string?>("x", b => b.Optional().AddRule(new FailRule(), "fixa", "C")).Message);
            Assert.Equal("fn", Check.Error<string?>("x", b => b.Optional().AddRule(new FailRule(), _ => "fn", "C")).Message);
            Assert.Equal("C", Check.Error<string?>("x", b => b.Optional().AddRule(new FailRule(), _ => "fn", "C")).Code);
            Check.Valid<string?>(" ", b => b.Optional().AddRule(new FailRule(), _ => "fn"));
            Check.ThrowsNull("rule", () => Maat.For(new Box<string?>("x")).Field(x => x.Value).Optional().AddRule(null!));
        }

        [Fact]
        public void Optional_SetContractEFieldEValidate_RepassadosAoContrato()
        {
            var holder = new Holder<string?> { Child = new Box<string?>("abc") };
            var contract = new DelegateContract<Box<string?>>(c => c.Field(x => x.Value).Email());
            var nested = Maat.For(holder).Field(x => x.Child).Optional().SetContract(contract).Validate(ValidationMode.FailFast);
            Assert.Equal("Child.Value", Assert.Single(nested.Errors).Field);
            var next = Maat.For(new Box<string?>(" ") { Name = null }).Field(x => x.Value).Optional().Email().Field(x => x.Name).Required().Validate();
            Assert.Equal("Name", Assert.Single(next.Errors).Field);
            var included = Maat.For(new Box<string?>("abc")).Field(x => x.Value).Optional().Include(new DelegateContract<Box<string?>>(c => c.Field(x => x.Value).Email())).Validate();
            Assert.Equal(CoreErrorCodes.Email, Assert.Single(included.Errors).Code);
            Check.ThrowsNull("builder", () => PresenceRules.Optional<object, string?>(null!));
        }

        [Fact]
        public async Task Optional_RegrasAssincronas_SoComValorPresente()
        {
            var present = await Maat.For(new Box<string?>("x")).Field(x => x.Value).Optional().AddAsyncRule(new FailAsyncRule()).ValidateAsync();
            Assert.Equal("MAAT.TEST.ASYNC", Assert.Single(present.Errors).Code);
            var absent = await Maat.For(new Box<string?>(string.Empty)).Field(x => x.Value).Optional().AddAsyncRule(new FailAsyncRule(), _ => "fn").ValidateAsync(ValidationMode.FailFast);
            Assert.True(absent.IsSuccess);
            var dynamicMessage = await Maat.For(new Box<string?>("x")).Field(x => x.Value).Optional().AddAsyncRule(new FailAsyncRule(), _ => "fn", "C").ValidateAsync(CancellationToken.None);
            Assert.Equal(new Error("C", "fn", "Value"), Assert.Single(dynamicMessage.Errors));
            Check.ThrowsNull("rule", () => Maat.For(new Box<string?>("x")).Field(x => x.Value).Optional().AddAsyncRule(null!));
        }

        private sealed class FailRule : IFieldRule<Box<string?>, string?>
        {
            public string Code => "MAAT.TEST.FAIL";

            public string DefaultMessage => "falhou";

            public RuleOutcome Evaluate(Box<string?> instance, string? value) => RuleOutcome.Invalid();
        }

        private sealed class FailAsyncRule : IAsyncFieldRule<Box<string?>, string?>
        {
            public string Code => "MAAT.TEST.ASYNC";

            public string DefaultMessage => "falhou";

            public Task<RuleOutcome> EvaluateAsync(Box<string?> instance, string? value, CancellationToken cancellationToken) => Task.FromResult(RuleOutcome.Invalid());
        }
    }
}
