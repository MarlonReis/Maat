using System;
using Xunit;

namespace VeritasLib.Tests
{
    public sealed class CompositeValidatorTests
    {
        [Fact]
        public void Validate_TodasRegrasPassam_SucessoComEntrada()
        {
            var validator = new CompositeValidator<string>(new[] { new Rule(s => true, "A"), new Rule(s => true, "B") });
            Assert.Equal("x", validator.Validate("x").Value);
        }

        [Fact]
        public void Validate_RegrasFalham_AcumulaErrosNaOrdem()
        {
            var validator = new CompositeValidator<string>(new[] { new Rule(s => false, "A"), new Rule(s => true, "B"), new Rule(s => false, "C") });
            Support.AssertFailure(validator.Validate("x"), "A", "C");
        }

        [Fact]
        public void Construtor_Nulo_LancaArgumentNullException() =>
            Support.ThrowsNull("rules", () => new CompositeValidator<string>(null!));

        [Fact]
        public void Construtor_ItemNulo_LancaArgumentException() =>
            Support.ThrowsArgument("rules", "A coleção não pode conter itens nulos.", () => new CompositeValidator<string>(new IValidationRule<string>[] { null! }));

        [Fact]
        public void Validate_EntradaNula_LancaArgumentNullException() =>
            Support.ThrowsNull("input", () => new CompositeValidator<string>(Array.Empty<IValidationRule<string>>()).Validate(null!));

        private sealed class Rule : IValidationRule<string>
        {
            private readonly Func<string, bool> predicate;
            private readonly string code;

            public Rule(Func<string, bool> predicate, string code)
            {
                this.predicate = predicate;
                this.code = code;
            }

            public Result<Unit> Check(string target) => predicate(target) ? Result.Success() : Result.Failure<Unit>(code, "erro");
        }
    }
}
