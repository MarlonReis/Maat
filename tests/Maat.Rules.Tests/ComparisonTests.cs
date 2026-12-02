using System;
using System.Collections.Generic;
using Xunit;

namespace MaatLib.Rules.Tests
{
    public sealed class ComparisonTests
    {
        [Theory]
        [InlineData(0, false)]
        [InlineData(1, true)]
        [InlineData(9, true)]
        [InlineData(10, false)]
        [InlineData(-1, false)]
        [InlineData(11, false)]
        public void ExclusiveBetween_LimitesExcluidos(int value, bool valid)
        {
            Assert.Equal(valid, Check.Run(value, b => b.ExclusiveBetween(0, 10)).IsSuccess);
            Assert.Equal(valid, Check.Run<int?>(value, b => b.ExclusiveBetween(0, 10)).IsSuccess);
        }

        [Fact]
        public void ExclusiveBetween_SobrecargasEArgumentos()
        {
            const string Message = "O campo Value deve estar entre 0 e 10, sem incluir os limites.";
            Check.Overloads(10, ComparisonErrorCodes.ExclusiveBetween, Message, (b, m, c) => b.ExclusiveBetween(0, 10, m, c), (b, m, c) => b.ExclusiveBetween(0, 10, m, c));
            Check.Overloads<int?>(0, ComparisonErrorCodes.ExclusiveBetween, Message, (b, m, c) => b.ExclusiveBetween(0, 10, m, c), (b, m, c) => b.ExclusiveBetween(0, 10, m, c));
            Check.ThrowsOutOfRange("max", () => Check.Run(1, b => b.ExclusiveBetween(2, 1)));
            Check.Invalid(5, b => b.ExclusiveBetween(5, 5), ComparisonErrorCodes.ExclusiveBetween);
            Check.Valid<int?>(null, b => b.ExclusiveBetween(0, 1));
        }

        [Fact]
        public void EqualNotEqual_ComComparador()
        {
            Check.Valid<string?>("ADMIN", b => b.Equal("admin", StringComparer.OrdinalIgnoreCase));
            Check.Invalid<string?>("ADMIN", b => b.Equal("admin", StringComparer.Ordinal), CoreErrorCodes.Equal, "O campo Value deve ser igual a admin.");
            Check.Valid<string?>("ADMIN", b => b.Equal(x => x.Other, StringComparer.OrdinalIgnoreCase), "admin");
            Check.Invalid<string?>("ADMIN", b => b.NotEqual("admin", StringComparer.OrdinalIgnoreCase), CoreErrorCodes.NotEqual, "O campo Value deve ser diferente de admin.");
            Check.Valid<string?>("ADMIN", b => b.NotEqual("admin", StringComparer.Ordinal));
            Check.Overloads<string?>("a", CoreErrorCodes.Equal, "O campo Value deve ser igual a b.", (b, m, c) => b.Equal("b", StringComparer.Ordinal, m, c), (b, m, c) => b.Equal("b", StringComparer.Ordinal, m, c));
            Check.Overloads<string?>("a", CoreErrorCodes.Equal, "O campo Value deve ser igual a b.", (b, m, c) => b.Equal(x => x.Other, StringComparer.Ordinal, m, c), (b, m, c) => b.Equal(x => x.Other, StringComparer.Ordinal, m, c), "b");
            Check.Overloads<string?>("a", CoreErrorCodes.NotEqual, "O campo Value deve ser diferente de A.", (b, m, c) => b.NotEqual("A", StringComparer.OrdinalIgnoreCase, m, c), (b, m, c) => b.NotEqual("A", StringComparer.OrdinalIgnoreCase, m, c));
            Check.Overloads<string?>("a", CoreErrorCodes.NotEqual, "O campo Value deve ser diferente de A.", (b, m, c) => b.NotEqual(x => x.Other, StringComparer.OrdinalIgnoreCase, m, c), (b, m, c) => b.NotEqual(x => x.Other, StringComparer.OrdinalIgnoreCase, m, c), "A");
            Check.ThrowsNull("comparer", () => Check.Run<string?>("a", b => b.Equal("a", (IEqualityComparer<string?>)null!)));
            Check.ThrowsNull("other", () => Check.Run<string?>("a", b => b.Equal((Func<Box<string?>, string?>)null!, StringComparer.Ordinal)));
        }

        [Fact]
        public void ComparacaoDeReferencia_Version()
        {
            var v1 = new Version(1, 0);
            var v2 = new Version(2, 0);
            Check.Valid<Version?>(v2, b => b.GreaterThan(v1).GreaterThanOrEqual(v2).LessThan(new Version(3, 0)).LessThanOrEqual(v2));
            Check.Invalid<Version?>(v1, b => b.GreaterThan(v1), CoreErrorCodes.GreaterThan, "O campo Value deve ser maior que 1.0.");
            Check.Invalid<Version?>(v1, b => b.GreaterThanOrEqual(v2), CoreErrorCodes.GreaterThanOrEqual);
            Check.Invalid<Version?>(v1, b => b.LessThan(v1), CoreErrorCodes.LessThan);
            Check.Invalid<Version?>(v2, b => b.LessThanOrEqual(v1), CoreErrorCodes.LessThanOrEqual);
            Check.Valid<Version?>(v1, b => b.GreaterThanOrEqual(v1).LessThanOrEqual(v1));
            Check.Valid<Version?>(null, b => b.GreaterThan(v1));
            Check.Valid<Version?>(v1, b => b.GreaterThan(x => x.Other));
            Check.Valid<string?>("b", b => b.GreaterThan(x => x.Other), "a");
            Check.InvalidWithOther<string?>("a", b => b.GreaterThan(x => x.Other), CoreErrorCodes.GreaterThan, "b");
        }

        [Fact]
        public void ComparacaoDeReferencia_Sobrecargas()
        {
            var v1 = new Version(1, 0);
            Check.Overloads<Version?>(v1, CoreErrorCodes.GreaterThan, "O campo Value deve ser maior que 1.0.", (b, m, c) => b.GreaterThan(v1, m, c), (b, m, c) => b.GreaterThan(v1, m, c));
            Check.Overloads<Version?>(v1, CoreErrorCodes.GreaterThan, "O campo Value deve ser maior que 1.0.", (b, m, c) => b.GreaterThan(x => x.Other, m, c), (b, m, c) => b.GreaterThan(x => x.Other, m, c), v1);
            Check.Overloads<Version?>(v1, CoreErrorCodes.GreaterThanOrEqual, "O campo Value deve ser maior ou igual a 2.0.", (b, m, c) => b.GreaterThanOrEqual(new Version(2, 0), m, c), (b, m, c) => b.GreaterThanOrEqual(new Version(2, 0), m, c));
            Check.Overloads<Version?>(v1, CoreErrorCodes.GreaterThanOrEqual, "O campo Value deve ser maior ou igual a 2.0.", (b, m, c) => b.GreaterThanOrEqual(x => x.Other, m, c), (b, m, c) => b.GreaterThanOrEqual(x => x.Other, m, c), new Version(2, 0));
            Check.Overloads<Version?>(v1, CoreErrorCodes.LessThan, "O campo Value deve ser menor que 1.0.", (b, m, c) => b.LessThan(v1, m, c), (b, m, c) => b.LessThan(v1, m, c));
            Check.Overloads<Version?>(v1, CoreErrorCodes.LessThan, "O campo Value deve ser menor que 1.0.", (b, m, c) => b.LessThan(x => x.Other, m, c), (b, m, c) => b.LessThan(x => x.Other, m, c), v1);
            Check.Overloads<Version?>(new Version(2, 0), CoreErrorCodes.LessThanOrEqual, "O campo Value deve ser menor ou igual a 1.0.", (b, m, c) => b.LessThanOrEqual(v1, m, c), (b, m, c) => b.LessThanOrEqual(v1, m, c));
            Check.Overloads<Version?>(new Version(2, 0), CoreErrorCodes.LessThanOrEqual, "O campo Value deve ser menor ou igual a 1.0.", (b, m, c) => b.LessThanOrEqual(x => x.Other, m, c), (b, m, c) => b.LessThanOrEqual(x => x.Other, m, c), v1);
            Check.ThrowsNull("other", () => Check.Run<Version?>(v1, b => b.LessThan((Func<Box<Version?>, Version?>)null!)));
        }

        [Fact]
        public void InNotIn_Listas()
        {
            Check.Valid<string?>("SP", b => b.In(new[] { "SP", "RJ" }));
            Check.Valid<string?>("sp", b => b.In(new[] { "SP", "RJ" }, StringComparer.OrdinalIgnoreCase));
            Check.Invalid<string?>("sp", b => b.In(new[] { "SP", "RJ" }), ComparisonErrorCodes.In, "O campo Value deve ser um destes valores: SP, RJ.");
            Check.Valid<string?>("MG", b => b.NotIn(new[] { "SP", "RJ" }));
            Check.Invalid<string?>("rj", b => b.NotIn(new[] { "SP", "RJ" }, StringComparer.OrdinalIgnoreCase), ComparisonErrorCodes.NotIn);
            Check.Valid(3, b => b.In(new[] { 1, 2, 3 }));
            Check.Overloads<string?>("MG", ComparisonErrorCodes.In, "O campo Value deve ser um destes valores: SP, RJ.", (b, m, c) => b.In(new[] { "SP", "RJ" }, m, c), (b, m, c) => b.In(new[] { "SP", "RJ" }, m, c));
            Check.Overloads<string?>("MG", ComparisonErrorCodes.In, "O campo Value deve ser um destes valores: SP.", (b, m, c) => b.In(new[] { "SP" }, StringComparer.Ordinal, m, c), (b, m, c) => b.In(new[] { "SP" }, StringComparer.Ordinal, m, c));
            Check.Overloads<string?>("SP", ComparisonErrorCodes.NotIn, "O campo Value não pode ser um destes valores: SP, RJ.", (b, m, c) => b.NotIn(new[] { "SP", "RJ" }, m, c), (b, m, c) => b.NotIn(new[] { "SP", "RJ" }, m, c));
            Check.Overloads<string?>("SP", ComparisonErrorCodes.NotIn, "O campo Value não pode ser um destes valores: SP.", (b, m, c) => b.NotIn(new[] { "SP" }, StringComparer.Ordinal, m, c), (b, m, c) => b.NotIn(new[] { "SP" }, StringComparer.Ordinal, m, c));
            Check.ThrowsNull("values", () => Check.Run<string?>("a", b => b.In(null!)));
            Check.ThrowsNull("comparer", () => Check.Run<string?>("a", b => b.In(new[] { "a" }, (IEqualityComparer<string?>)null!)));
            Check.ThrowsArgument("values", () => Check.Run<string?>("a", b => b.In(new List<string?>())));
        }

        [Fact]
        public void EqualTo_ConfirmacaoDeSenha_NaoExpoeOValor()
        {
            Check.Valid<string?>("s3nh@", b => b.EqualTo(x => x.Other), "s3nh@");
            Check.Valid<string?>(null, b => b.EqualTo(x => x.Other), null);
            Check.InvalidWithOther<string?>(null, b => b.EqualTo(x => x.Other), ComparisonErrorCodes.EqualTo, "x");
            Check.Overloads<string?>("s3nh@", ComparisonErrorCodes.EqualTo, "O campo Value deve ser igual ao campo Other.", (b, m, c) => b.EqualTo(x => x.Other, m, c), (b, m, c) => b.EqualTo(x => x.Other, m, c), "outra");
            Check.ThrowsNull("other", () => Check.Run<string?>("a", b => b.EqualTo(null!)));
            Check.ThrowsArgument("other", () => Check.Run<string?>("a", b => b.EqualTo(x => x.Other + "!")));
            Check.ThrowsArgument("other", () => Check.Run<string?>("a", b => b.EqualTo(x => Outside.Text)));
        }

        private static class Outside
        {
            internal static string? Text { get; set; }
        }
    }
}
