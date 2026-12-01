using System.Collections.Generic;
using System.Globalization;
using VeritasLib.Fluent;
using Xunit;

namespace VeritasLib.Tests.Fluent
{
    public sealed class InternalsTests
    {
        private static readonly Dictionary<string, object?> Args = new Dictionary<string, object?>
        {
            ["field"] = "Cpf",
            ["value"] = 1.5m,
            ["nulo"] = null,
            ["a"] = "A",
            ["b"] = "B",
        };

        [Theory]
        [InlineData("", "")]
        [InlineData("sem marcadores", "sem marcadores")]
        [InlineData("{field} inválido", "Cpf inválido")]
        [InlineData("O {field} vale {value}.", "O Cpf vale 1.5.")]
        [InlineData("{a}{b}", "AB")]
        [InlineData("[{nulo}]", "[]")]
        [InlineData("{desconhecido} e {a}", "{desconhecido} e A")]
        [InlineData("{}", "{}")]
        [InlineData("chave {aberta", "chave {aberta")]
        [InlineData("x}{a}", "x}A")]
        [InlineData("}", "}")]
        [InlineData("{a} {b", "A {b")]
        public void Format_Modelo_SubstituiMarcadores(string template, string expected)
        {
            var previous = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = new CultureInfo("pt-BR");
            try
            {
                Assert.Equal(expected, MessageFormatter.Format(template, Args));
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        }

        [Fact]
        public void FieldAccessor_MesmoMembro_ReutilizaDelegateCompilado()
        {
            var first = FieldAccessor<Employee, string?>.From(x => x.Name);
            var second = FieldAccessor<Employee, string?>.From(y => y.Name);
            Assert.Same(first, second);
            Assert.Equal("Name", first.Name);
            Assert.Equal("Ana", first.Getter(new Employee { Name = "Ana" }));
        }

        [Fact]
        public void RuleOutcome_Valid_SemArgumentos()
        {
            Assert.True(RuleOutcome.Valid.IsValid);
            Assert.Empty(RuleOutcome.Valid.Arguments);
            Assert.Same(RuleOutcome.Valid, RuleOutcome.Valid);
        }

        [Fact]
        public void RuleOutcome_Invalid_SemArgumentos()
        {
            Assert.False(RuleOutcome.Invalid().IsValid);
            Assert.Empty(RuleOutcome.Invalid().Arguments);
        }

        [Fact]
        public void RuleOutcome_WithArgument_CopiaImutavel()
        {
            var original = RuleOutcome.Invalid().WithArgument("min", 1);
            var changed = original.WithArgument("min", 2).WithArgument("max", 3);
            Assert.False(changed.IsValid);
            Assert.Equal(1, original.Arguments["min"]);
            Assert.Single(original.Arguments);
            Assert.Equal(2, changed.Arguments["min"]);
            Assert.Equal(3, changed.Arguments["max"]);
            Assert.True(RuleOutcome.Valid.WithArgument("x", 1).IsValid);
            Assert.Empty(RuleOutcome.Valid.Arguments);
        }

        [Fact]
        public void RuleOutcome_WithArgumentNomeNulo_LancaArgumentNullException() =>
            Support.ThrowsNull("name", () => RuleOutcome.Invalid().WithArgument(null!, 1));
    }
}
