using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace MaatLib.Rules.Tests
{
    public sealed class CompositionTests
    {
        private static IRuleBuilder<Box<string?>, string?> Builder(string? value) => Maat.For(new Box<string?>(value)).Field(x => x.Value);

        [Theory]
        [InlineData("admin", false)]
        [InlineData("ana", true)]
        [InlineData(null, true)]
        public void Not_ValorQueAtendeARegra_Falha(string? value, bool valid) =>
            Assert.Equal(valid, Check.Run(value, b => b.Not(r => r.Equal("admin"))).IsSuccess);

        [Theory]
        [InlineData("ab", false)]
        [InlineData("a", true)]
        [InlineData("abcd", true)]
        public void Not_CadeiaDeRegras_NegaOConjunto(string value, bool valid) =>
            Assert.Equal(valid, Check.Run<string?>(value, b => b.Not(r => r.MinLength(2).MaxLength(3))).IsSuccess);

        [Fact]
        public void Not_SobrecargasEArgumentos()
        {
            const string Message = "O campo Value não pode atender à regra MAAT.MIN_LENGTH, MAAT.MAX_LENGTH.";
            Check.Overloads<string?>("ab", CompositionErrorCodes.Not, Message, (b, m, c) => b.Not(r => r.MinLength(2).MaxLength(3), m, c), (b, m, c) => b.Not(r => r.MinLength(2).MaxLength(3), m, c));
            Check.Invalid<string?>("admin", b => b.Not(r => r.Equal("admin", _ => "ignorada", "X.9")), CompositionErrorCodes.Not, "O campo Value não pode atender à regra MAAT.EQUAL.");
            Check.ThrowsNull("rules", () => Builder("x").Not(null!));
            Check.ThrowsNull("rules", () => Builder("x").Not(null!, _ => "m"));
            Check.ThrowsArgument("rules", () => Builder("x").Not(r => r));
            Check.ThrowsNull("rule", () => Builder("x").Not(r => r.AddRule(null!)));
        }

        [Theory]
        [InlineData("a", true)]
        [InlineData("bb", true)]
        [InlineData("c", false)]
        [InlineData("bbbb", false)]
        [InlineData(null, true)]
        public void Or_AoMenosUmaAlternativa(string? value, bool valid) =>
            Assert.Equal(valid, Check.Run(value, b => b.Or(r => r.Equal("a"), r => r.MinLength(2).MaxLength(3))).IsSuccess);

        [Fact]
        public void Or_SobrecargasEArgumentos()
        {
            const string Message = "O campo Value deve atender a pelo menos uma das alternativas.";
            Check.Overloads<string?>("c", CompositionErrorCodes.Or, Message, (b, m, c) => b.Or(r => r.Equal("a"), r => r.Equal("b"), m, c), (b, m, c) => b.Or(r => r.Equal("a"), r => r.Equal("b"), m, c));
            Check.Invalid<string?>("c", b => b.Or(r => r.Equal("a"), r => r.MinLength(2).MaxLength(3), "{compare}"), CompositionErrorCodes.Or, "MAAT.EQUAL | MAAT.MIN_LENGTH, MAAT.MAX_LENGTH");
            Check.ThrowsNull("first", () => Builder("x").Or(null!, r => r.Equal("a")));
            Check.ThrowsNull("second", () => Builder("x").Or(r => r.Equal("a"), null!));
            Check.ThrowsNull("first", () => Builder("x").Or(null!, r => r.Equal("a"), _ => "m"));
            Check.ThrowsArgument("first", () => Builder("x").Or(r => r, r => r.Equal("a")));
            Check.ThrowsArgument("second", () => Builder("x").Or(r => r.Equal("a"), r => r));
        }

        public static TheoryData<string, Func<IRuleBuilder<Box<string?>, string?>, IRuleBuilder<Box<string?>, string?>>> Unsupported =>
            new TheoryData<string, Func<IRuleBuilder<Box<string?>, string?>, IRuleBuilder<Box<string?>, string?>>>
            {
                { "AddAsyncRule", r => r.MustAsync((v, _) => Task.FromResult(true)) },
                { "AddAsyncRule", r => r.MustAsync((v, _) => Task.FromResult(true), _ => "m") },
                { "When", r => r.When(_ => true) },
                { "WithMessage", r => r.Equal("a").WithMessage("m") },
                { "WithMessage", r => r.Equal("a").WithMessage(_ => "m") },
                { "WithCode", r => r.Equal("a").WithCode("c") },
                { "WithSeverity", r => r.Equal("a").WithSeverity(Severity.Warning) },
                { "WithName", r => r.Equal("a").WithName("n") },
                { "AddContract", r => r.AddContract(new DelegateContract<string?>(c => c)) },
                { "Field", r => { r.Field(x => x.Name); return r; } },
                { "Validate", r => { r.Validate(); return r; } },
                { "Validate", r => { r.Validate(ValidationMode.FailFast); return r; } },
                { "ValidateAsync", r => { _ = r.ValidateAsync(); return r; } },
                { "ValidateAsync", r => { _ = r.ValidateAsync(ValidationMode.FailFast); return r; } },
                { "Include", r => { r.Include(new DelegateContract<Box<string?>>(c => c)); return r; } },
            };

        [Theory]
        [MemberData(nameof(Unsupported))]
        public void OrENot_OperacaoNaoSuportada_Lanca(string method, Func<IRuleBuilder<Box<string?>, string?>, IRuleBuilder<Box<string?>, string?>> rules)
        {
            var expected = method + " não pode ser usado dentro de Or ou Not.";
            Assert.Equal(expected, Assert.Throws<InvalidOperationException>(() => Builder("x").Not(rules)).Message);
            Assert.Equal(expected, Assert.Throws<InvalidOperationException>(() => Builder("x").Or(r => r.Equal("a"), rules)).Message);
        }

        [Theory]
        [InlineData("ok", true)]
        [InlineData("x", false)]
        [InlineData(null, false)]
        public async Task MustAsync_PredicadoDoValor(string? value, bool valid)
        {
            using (var source = new CancellationTokenSource())
            {
                var token = source.Token;
                var seen = CancellationToken.None;
                var result = await Builder(value).MustAsync((v, t) =>
                {
                    seen = t;
                    return Task.FromResult(v == "ok");
                }).ValidateAsync(token);
                Assert.Equal(valid, result.IsSuccess);
                Assert.Equal(token, seen);
                if (!valid)
                {
                    Assert.Equal(new Error(CoreErrorCodes.PredicateInvalid, "O campo Value é inválido.", "Value"), Assert.Single(result.Errors));
                }
            }
        }

        [Theory]
        [InlineData("Ana", true)]
        [InlineData("Bia", false)]
        public async Task MustAsync_PredicadoDoObjeto(string value, bool valid)
        {
            using (var source = new CancellationTokenSource())
            {
                var token = source.Token;
                var seen = CancellationToken.None;
                var result = await Builder(value).MustAsync((x, v, t) =>
                {
                    seen = t;
                    return Task.FromResult(v == x.Name);
                }).ValidateAsync(token);
                Assert.Equal(valid, result.IsSuccess);
                Assert.Equal(token, seen);
            }
        }

        [Fact]
        public async Task MustAsync_Sobrecargas()
        {
            Func<string?, CancellationToken, Task<bool>> value = (v, _) => Task.FromResult(false);
            Func<Box<string?>, string?, CancellationToken, Task<bool>> instance = (x, v, _) => Task.FromResult(false);
            Assert.Equal(new Error("X.1", "Fixa Value", "Value"), Assert.Single((await Builder("a").MustAsync(value, "Fixa {field}", "X.1").ValidateAsync()).Errors));
            Assert.Equal(new Error("X.2", "Dinâmica Ana", "Value"), Assert.Single((await Builder("a").MustAsync(value, x => "Dinâmica " + x.Name, "X.2").ValidateAsync()).Errors));
            Assert.Equal(new Error("X.3", "Fixa Value", "Value"), Assert.Single((await Builder("a").MustAsync(instance, "Fixa {field}", "X.3").ValidateAsync()).Errors));
            Assert.Equal(new Error("X.4", "Dinâmica Ana", "Value"), Assert.Single((await Builder("a").MustAsync(instance, x => "Dinâmica " + x.Name, "X.4").ValidateAsync()).Errors));
            Assert.True((await Builder("a").When(_ => false).MustAsync(value).ValidateAsync()).IsSuccess);
        }

        [Fact]
        public void MustAsync_ArgumentosNulos_Lancam()
        {
            IRuleBuilder<Box<string?>, string?> none = null!;
            Func<string?, CancellationToken, Task<bool>> value = (v, _) => Task.FromResult(true);
            Func<Box<string?>, string?, CancellationToken, Task<bool>> instance = (x, v, _) => Task.FromResult(true);
            Check.ThrowsNull("builder", () => none.MustAsync(value));
            Check.ThrowsNull("builder", () => none.MustAsync(value, _ => "m"));
            Check.ThrowsNull("builder", () => none.MustAsync(instance));
            Check.ThrowsNull("builder", () => none.MustAsync(instance, _ => "m"));
            Check.ThrowsNull("predicate", () => Builder("a").MustAsync((Func<string?, CancellationToken, Task<bool>>)null!));
            Check.ThrowsNull("predicate", () => Builder("a").MustAsync((Func<string?, CancellationToken, Task<bool>>)null!, _ => "m"));
            Check.ThrowsNull("predicate", () => Builder("a").MustAsync((Func<Box<string?>, string?, CancellationToken, Task<bool>>)null!));
            Check.ThrowsNull("predicate", () => Builder("a").MustAsync((Func<Box<string?>, string?, CancellationToken, Task<bool>>)null!, _ => "m"));
            Check.ThrowsNull("message", () => Builder("a").MustAsync(value, (Func<Box<string?>, string>)null!));
        }

        [Fact]
        public async Task MustAsync_ContextoDeSincronizacao_NaoCapturado()
        {
            var pending = new TaskCompletionSource<bool>();
            var context = new CountingContext();
            var previous = SynchronizationContext.Current;
            Task<Result<Box<string?>>> validation;
            SynchronizationContext.SetSynchronizationContext(context);
            try
            {
                validation = Builder("a").MustAsync((v, _) => pending.Task).ValidateAsync();
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(previous);
            }

            await Task.Run(() => pending.SetResult(false));
            Assert.False((await validation).IsSuccess);
            Assert.Equal(0, context.Posts);
        }

        [Fact]
        public void MustAsync_EmValidate_Lanca()
        {
            var error = Assert.Throws<InvalidOperationException>(() => Builder("a").MustAsync((v, _) => Task.FromResult(true)).Validate());
            Assert.Equal("O contrato tem regra assíncrona: use ValidateAsync em vez de Validate.", error.Message);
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
    }
}
