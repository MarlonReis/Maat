using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Xunit;

namespace MaatLib.Identity.Tests
{
    /// <summary>Objeto validado nos testes: um campo <c>Value</c> e um campo de comparação <c>Other</c>.</summary>
    public sealed class Box<TField>
    {
        public Box(TField value, TField other = default!)
        {
            Value = value;
            Other = other;
        }

        public TField Value { get; set; }

        public TField Other { get; set; }

        public string? Name { get; set; } = "Ana";
    }

    /// <summary>Objeto que contém uma <see cref="Box{TField}"/>, para testar o caminho do campo em contrato aninhado.</summary>
    public sealed class Holder<TField>
    {
        public Box<TField>? Child { get; set; }
    }

    /// <summary>Contrato montado a partir de uma função.</summary>
    public sealed class DelegateContract<T> : Contract<T>
    {
        private readonly Func<IContractBuilder<T>, IContractBuilder<T>> define;

        public DelegateContract(Func<IContractBuilder<T>, IContractBuilder<T>> define) => this.define = define;

        protected override IContractBuilder<T> Define(IContractBuilder<T> contract) => define(contract);
    }

    internal static class Check
    {
        internal static Result<Box<TField>> Run<TField>(TField value, Func<IRuleBuilder<Box<TField>, TField>, IContractBuilder<Box<TField>>> rule, TField other = default!) =>
            rule(Maat.For(new Box<TField>(value, other)).Field(x => x.Value)).Validate();

        internal static void Valid<TField>(TField value, Func<IRuleBuilder<Box<TField>, TField>, IContractBuilder<Box<TField>>> rule, TField other = default!)
        {
            var result = Run(value, rule, other);
            Assert.True(result.IsSuccess, result.IsSuccess ? string.Empty : result.Errors[0].ToString());
        }

        internal static Error Error<TField>(TField value, Func<IRuleBuilder<Box<TField>, TField>, IContractBuilder<Box<TField>>> rule, TField other = default!)
        {
            var result = Run(value, rule, other);
            Assert.True(result.IsFailure);
            var error = Assert.Single(result.Errors);
            Assert.Equal("Value", error.Field);
            return error;
        }

        internal static void Invalid<TField>(TField value, Func<IRuleBuilder<Box<TField>, TField>, IContractBuilder<Box<TField>>> rule, string code, string message, TField other = default!) =>
            Assert.Equal(new Error(code, message, "Value"), Error(value, rule, other));

        internal static void Invalid<TField>(TField value, Func<IRuleBuilder<Box<TField>, TField>, IContractBuilder<Box<TField>>> rule, string code) =>
            Assert.Equal(code, Error(value, rule, default!).Code);

        /// <summary>Confere só o código, com valor no campo de comparação <c>Other</c>. Nome próprio para não confundir <paramref name="other"/> com a mensagem em campos de texto.</summary>
        internal static void InvalidWithOther<TField>(TField value, Func<IRuleBuilder<Box<TField>, TField>, IContractBuilder<Box<TField>>> rule, string code, TField other) =>
            Assert.Equal(code, Error(value, rule, other).Code);

        /// <summary>
        /// Confere as duas sobrecargas de uma extensão: mensagem padrão, mensagem fixa com marcadores, mensagem dinâmica, código
        /// personalizado, <c>When</c>, caminho em contrato aninhado e construtor ou mensagem nulos.
        /// </summary>
        internal static void Overloads<TField>(
            TField invalid,
            string code,
            string message,
            Func<IRuleBuilder<Box<TField>, TField>, string?, string?, IContractBuilder<Box<TField>>> text,
            Func<IRuleBuilder<Box<TField>, TField>, Func<Box<TField>, string>, string?, IContractBuilder<Box<TField>>> function,
            TField other = default!)
        {
            Invalid(invalid, b => text(b, null, null), code, message, other);
            Invalid(invalid, b => text(b, "Fixa {field}", "X.1"), "X.1", "Fixa Value", other);
            Invalid(invalid, b => function(b, x => "Dinâmica " + x.Name, null), code, "Dinâmica Ana", other);
            Invalid(invalid, b => function(b, x => "{field}", "X.2"), "X.2", "Value", other);
            Valid(invalid, b => text(b.When(_ => false), null, null), other);
            Valid(invalid, b => function(b.When(_ => false), _ => "m", null), other);

            var holder = new Holder<TField> { Child = new Box<TField>(invalid, other) };
            var nested = Maat.For(holder).Field(x => x.Child).SetContract(new DelegateContract<Box<TField>>(c => text(c.Field(x => x.Value), null, null))).Validate();
            Assert.Equal(new Error(code, message, "Child.Value"), Assert.Single(nested.Errors));

            ThrowsNull("builder", () => text(null!, null, null));
            ThrowsNull("builder", () => function(null!, _ => "m", null));
            ThrowsNull("message", () => function(Maat.For(new Box<TField>(invalid, other)).Field(x => x.Value), null!, null));
        }

        internal static void ThrowsNull(string parameter, Action action) =>
            Assert.Equal(parameter, Assert.Throws<ArgumentNullException>(action).ParamName);

        internal static void ThrowsArgument(string parameter, Action action) =>
            Assert.Equal(parameter, Assert.Throws<ArgumentException>(action).ParamName);

        internal static void ThrowsOutOfRange(string parameter, Action action) =>
            Assert.Equal(parameter, Assert.Throws<ArgumentOutOfRangeException>(action).ParamName);

        internal static IEnumerable<int> Lazy(params int[] values)
        {
            foreach (var value in values)
            {
                yield return value;
            }
        }
    }

    /// <summary>Executa uma ação sob as culturas pt-BR, en-US e invariante, para provar que as regras não dependem da cultura da thread.</summary>
    internal static class Cultures
    {
        internal static readonly CultureInfo Brazil = CultureInfo.GetCultureInfo("pt-BR");

        internal static readonly CultureInfo UnitedStates = CultureInfo.GetCultureInfo("en-US");

        internal static void Each(Action action)
        {
            var culture = Thread.CurrentThread.CurrentCulture;
            var uiCulture = Thread.CurrentThread.CurrentUICulture;
            try
            {
                foreach (var candidate in new[] { Brazil, UnitedStates, CultureInfo.InvariantCulture })
                {
                    Thread.CurrentThread.CurrentCulture = candidate;
                    Thread.CurrentThread.CurrentUICulture = candidate;
                    action();
                }
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = culture;
                Thread.CurrentThread.CurrentUICulture = uiCulture;
            }
        }
    }
}
