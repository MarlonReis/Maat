using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Fluent;
using Xunit;

namespace MaatLib.Tests.Fluent
{
    public sealed class AsyncAndIncludeTests
    {
        private static Employee Ana() => new Employee { Name = "Ana", Salary = 5000m, SalaryCap = 4000m, Age = 30 };

        [Fact]
        public void AddAsyncRule_ArgumentosNulos_LancaArgumentNullException()
        {
            var builder = Maat.For(Ana()).Field(x => x.Name);
            Support.ThrowsNull("rule", () => builder.AddAsyncRule(null!));
            Support.ThrowsNull("rule", () => builder.AddAsyncRule(null!, _ => "m"));
            Support.ThrowsNull("message", () => builder.AddAsyncRule(new NameRule(false), (Func<Employee, string>)null!));
        }

        [Fact]
        public async Task ValidateAsync_RegraAssincronaValida_Sucesso()
        {
            var employee = Ana();
            var result = await Maat.For(employee).Field(x => x.Name).AddAsyncRule(new NameRule(true)).ValidateAsync();
            Assert.Same(employee, result.Value);
        }

        [Fact]
        public async Task ValidateAsync_RegraAssincronaInvalida_MensagemPadraoComArgumento()
        {
            var result = await Maat.For(Ana()).Field(x => x.Name).AddAsyncRule(new NameRule(false)).ValidateAsync();
            Assert.Equal(new Error("MAAT.TEST.ASYNC", "Name Ana 7", "Name"), Support.SingleError(result));
        }

        [Fact]
        public async Task ValidateAsync_MensagensECodigos_Personalizados()
        {
            var fixedMessage = await Maat.For(Ana()).Field(x => x.Name).AddAsyncRule(new NameRule(false), "fixa {value}", "C1").ValidateAsync();
            Assert.Equal(new Error("C1", "fixa Ana", "Name"), Support.SingleError(fixedMessage));

            var dynamicMessage = await Maat.For(Ana()).Field(x => x.Name).AddAsyncRule(new NameRule(false), e => "fn " + e.Name, "C2").ValidateAsync();
            Assert.Equal(new Error("C2", "fn Ana", "Name"), Support.SingleError(dynamicMessage));

            var configured = await Maat.For(Ana()).Field(x => x.Name).AddAsyncRule(new NameRule(false))
                .WithMessage("w {compare}").WithCode("C3").WithSeverity(Severity.Warning).ValidateAsync();
            Assert.Equal(new Error("C3", "w 7", "Name", Severity.Warning), Support.SingleError(configured));

            var provider = new DictionaryMessageProvider(new Dictionary<string, string> { ["MAAT.TEST.ASYNC"] = "prov {field}" });
            var provided = await Maat.For(Ana(), provider).Field(x => x.Name).AddAsyncRule(new NameRule(false)).ValidateAsync();
            Assert.Equal("prov Name", Support.SingleError(provided).Message);
        }

        [Fact]
        public void Validate_ContratoComRegraAssincrona_LancaInvalidOperation() =>
            Support.ThrowsInvalidOperation(
                "O contrato tem regra assíncrona: use ValidateAsync em vez de Validate.",
                () => Maat.For(Ana()).Field(x => x.Name).AddAsyncRule(new NameRule(true)).Validate());

        [Fact]
        public async Task ValidateAsync_RegrasSincronasEContrato_MesmoResultadoDeValidate()
        {
            var employee = new Employee { Name = "Ana", Address = new Address() };
            var result = await Maat.For(employee)
                .Field(x => x.Name).Must(_ => false)
                .Field(x => x.Address).SetContract(new AddressContract())
                .ValidateAsync();
            Support.AssertFailure(result, "MAAT.PREDICATE.INVALID", "MAAT.ZIP", "MAAT.CITY");
            Assert.Equal("Address.ZipCode", result.Errors[1].Field);
        }

        [Fact]
        public async Task ValidateAsync_PrimeiraRegraFalha_NaoExecutaAsSeguintesDoCampo()
        {
            var second = new NameRule(false);
            var result = await Maat.For(Ana()).Field(x => x.Name).AddAsyncRule(new NameRule(false)).AddAsyncRule(second).ValidateAsync();
            Assert.Single(result.Errors);
            Assert.Equal(0, second.Calls);
        }

        [Fact]
        public async Task ValidateAsync_CondicaoFalsa_NaoExecutaRegra()
        {
            var rule = new NameRule(false);
            var result = await Maat.For(Ana()).Field(x => x.Name).When(_ => false).AddAsyncRule(rule).ValidateAsync();
            Assert.True(result.IsSuccess);
            Assert.Equal(0, rule.Calls);
        }

        [Fact]
        public async Task ValidateAsync_Modos_AcumulaOuParaNoPrimeiroCampo()
        {
            var accumulate = await Maat.For(Ana()).Field(x => x.Name).AddAsyncRule(new NameRule(false)).Field(x => x.Age).Must(_ => false).ValidateAsync(ValidationMode.Accumulate);
            Assert.Equal(2, accumulate.Errors.Count);

            var failFast = await Maat.For(Ana()).Field(x => x.Name).AddAsyncRule(new NameRule(false)).Field(x => x.Age).Must(_ => false).ValidateAsync(ValidationMode.FailFast);
            Assert.Single(failFast.Errors);

            var builderOverloads = await Maat.For(Ana()).Field(x => x.Age).Must(_ => false).ValidateAsync(ValidationMode.FailFast, CancellationToken.None);
            Assert.Single(builderOverloads.Errors);
        }

        [Fact]
        public async Task ValidateAsync_TokenRepassado_ChegaARegra()
        {
            using (var source = new CancellationTokenSource())
            {
                var rule = new NameRule(true);
                await Maat.For(Ana()).Field(x => x.Name).AddAsyncRule(rule).ValidateAsync(source.Token);
                Assert.Equal(source.Token, rule.Token);
            }
        }

        [Fact]
        public async Task ValidateAsync_TokenCancelado_LancaOperationCanceled()
        {
            using (var source = new CancellationTokenSource())
            {
                source.Cancel();
                var rule = new NameRule(true);
                await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Maat.For(Ana()).Field(x => x.Name).AddAsyncRule(rule).ValidateAsync(source.Token));
                Assert.Equal(0, rule.Calls);
            }
        }

        [Fact]
        public async Task ValidateAsync_FailFastComPrimeiroCampoValido_ContinuaAteOCampoComErro()
        {
            var result = await Maat.For(Ana()).Field(x => x.Name).Must(_ => true).Field(x => x.Age).Must(_ => false).ValidateAsync(ValidationMode.FailFast);
            Support.AssertFailure(result, "MAAT.PREDICATE.INVALID");
        }

        [Fact]
        public async Task ValidateAsync_ContextoDeSincronizacao_NaoCapturado()
        {
            var pending = new TaskCompletionSource<RuleOutcome>();
            var context = new CountingContext();
            var previous = SynchronizationContext.Current;
            Task<Result<Employee>> validation;
            SynchronizationContext.SetSynchronizationContext(context);
            try
            {
                validation = Maat.For(Ana()).Field(x => x.Name).AddAsyncRule(new PendingRule(pending.Task)).ValidateAsync();
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(previous);
            }

            await Task.Run(() => pending.SetResult(RuleOutcome.Valid));
            Assert.True((await validation).IsSuccess);
            Assert.Equal(0, context.Posts);
        }

        [Fact]
        public void Include_ContratoNulo_LancaArgumentNullException()
        {
            Support.ThrowsNull("contract", () => Maat.For(Ana()).Include(null!));
            Support.ThrowsNull("contract", () => Maat.For(Ana()).Field(x => x.Name).Include(null!));
        }

        [Fact]
        public async Task Include_OutroContrato_AcrescentaErrosComCaminhoOriginal()
        {
            var employee = new Employee { Name = null, Age = 30 };
            var result = Maat.For(employee).Field(x => x.Age).Must(_ => false).Include(new EmployeeNameContract()).Validate();
            Support.AssertFailure(result, "MAAT.PREDICATE.INVALID", "MAAT.REQUIRED");
            Assert.Equal("Name", result.Errors[1].Field);

            var asyncResult = await Maat.For(employee).Include(new EmployeeNameContract()).ValidateAsync();
            Support.AssertFailure(asyncResult, "MAAT.REQUIRED");

            var success = Maat.For(Ana()).Field(x => x.Name).Required().Include(new EmployeeNameContract()).Validate();
            Assert.True(success.IsSuccess);
        }

        [Theory]
        [InlineData("[2].Price", "Items[2].Price")]
        [InlineData("Price", "Items.Price")]
        [InlineData("", "Items.")]
        [InlineData(null, "Items")]
        public void AddContract_CaminhoDoErro_JuntaComOuSemPonto(string? field, string expected)
        {
            var result = Maat.For(new Holder()).Field(x => x.Items).AddContract(new FieldValidator(field)).Validate();
            Assert.Equal(expected, Support.SingleError(result).Field);
        }

        [Theory]
        [InlineData(64, 189, true)]
        [InlineData(65, 10, false)]
        [InlineData(64, 190, false)]
        public void Email_LimitesDaRfc5321_Respeitados(int localLength, int domainLength, bool valid)
        {
            var email = new string('a', localLength) + "@" + new string('b', domainLength - 4) + ".com";
            var result = Maat.For(new Holder { Text = email }).Field(x => x.Text).Email().Validate();
            Assert.Equal(valid, result.IsSuccess);
        }

        public sealed class Holder
        {
            public object Items { get; set; } = new object();

            public string? Text { get; set; }
        }

        private sealed class FieldValidator : IValidator<object, object>
        {
            private readonly string? field;

            public FieldValidator(string? field) => this.field = field;

            public Result<object> Validate(object input) => Result.Failure<object>(new Error("C", "M", field));
        }

        private sealed class EmployeeNameContract : Contract<Employee>
        {
            protected override IContractBuilder<Employee> Define(IContractBuilder<Employee> contract) =>
                contract.Field(x => x.Name).Required();
        }

        private sealed class CountingContext : SynchronizationContext
        {
            private int posts;

            public int Posts => posts;

            public override void Post(SendOrPostCallback d, object? state)
            {
                Interlocked.Increment(ref posts);
                base.Post(d, state);
            }
        }

        private sealed class PendingRule : IAsyncFieldRule<Employee, string?>
        {
            private readonly Task<RuleOutcome> outcome;

            public PendingRule(Task<RuleOutcome> outcome) => this.outcome = outcome;

            public string Code => "MAAT.TEST.PENDING";

            public string DefaultMessage => "pendente";

            public Task<RuleOutcome> EvaluateAsync(Employee instance, string? value, CancellationToken cancellationToken) => outcome;
        }

        private sealed class NameRule : IAsyncFieldRule<Employee, string?>
        {
            private readonly bool valid;

            public NameRule(bool valid) => this.valid = valid;

            public int Calls { get; private set; }

            public CancellationToken Token { get; private set; }

            public string Code => "MAAT.TEST.ASYNC";

            public string DefaultMessage => "{field} {value} {compare}";

            public async Task<RuleOutcome> EvaluateAsync(Employee instance, string? value, CancellationToken cancellationToken)
            {
                Calls++;
                Token = cancellationToken;
                await Task.Yield();
                return valid ? RuleOutcome.Valid : RuleOutcome.Invalid().WithArgument("compare", 7);
            }
        }
    }
}
