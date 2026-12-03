using System;
using System.Linq;
using MaatLib.Tax.Sefaz;
using MaatLib.Tax.Sefaz.StateRegistrations;
using Xunit;

namespace MaatLib.Tax.Tests.Sefaz
{
    /// <summary>Estratégia de teste: aceita só "123" e devolve a máscara "0-00".</summary>
    internal sealed class FixedValidator : StateRegistrationValidator
    {
        internal FixedValidator(string state)
            : base(state, new[] { 3 })
        {
        }

        protected override bool HasValidCheckDigits(string value) => value == "123";

        protected override string MaskFor(string value) => "0-00";
    }

    /// <summary>Estratégia de teste com máscara que não cabe no valor, para provar o retorno sem máscara.</summary>
    internal sealed class BrokenMaskValidator : StateRegistrationValidator
    {
        internal BrokenMaskValidator()
            : base("ZZ", new[] { 3 }, "1", "2")
        {
        }

        protected override bool HasValidCheckDigits(string value) => true;

        protected override string MaskFor(string value) => "00000";
    }

    public class StateRegistrationTests
    {
        [Fact]
        public void Create_IeValidaComMascara_GuardaNumeroLimpoEUf()
        {
            var ie = StateRegistration.Create(" 110.042.490.114 ", "sp").Value;

            Assert.Equal("110042490114", ie.Value);
            Assert.Equal("SP", ie.State);
            Assert.Equal("110.042.490.114", ie.Format());
            Assert.Equal("110.042.490.114", ie.ToString());
        }

        [Fact]
        public void Create_UfSemValidador_DevolveErroDeUf()
        {
            var error = Assert.Single(StateRegistration.Create("110042490114", "XX").Errors);

            Assert.Equal(StateRegistrationErrorCodes.State, error.Code);
            Assert.Equal("A UF XX não tem validador de Inscrição Estadual registrado.", error.Message);
        }

        [Fact]
        public void Create_NumeroNulo_DevolveErroDeFormato()
        {
            var error = Assert.Single(StateRegistration.Create(null, "SP").Errors);

            Assert.Equal(StateRegistrationErrorCodes.Format, error.Code);
            Assert.Equal("A Inscrição Estadual  não está no formato de SP (12 dígitos, ou P seguido de 12 dígitos no produtor rural).", error.Message);
        }

        [Fact]
        public void Validate_CadaEtapa_MontaAMensagemComNumeroEUf()
        {
            var ac = new StateRegistrationAc();
            var df = new StateRegistrationDf();
            var ba = new StateRegistrationBa();

            Assert.Equal("A Inscrição Estadual 01.02 não está no formato de AC (13 dígitos).", ac.Validate("01.02").Errors[0].Message);
            Assert.Equal("A Inscrição Estadual 123 não está no formato de BA (8 ou 9 dígitos).", ba.Validate("123").Errors[0].Message);
            Assert.Equal("A Inscrição Estadual 0602190200165 não começa por um prefixo aceito em DF (07, 08).", df.Validate("0602190200165").Errors[0].Message);
            Assert.Equal("Os dígitos verificadores da Inscrição Estadual 0102190200166 não conferem para AC.", ac.Validate("0102190200166").Errors[0].Message);
        }

        [Fact]
        public void IsValid_IeValidaEInvalida_DevolveSimENao()
        {
            Assert.True(StateRegistration.IsValid("110042490114", "SP"));
            Assert.False(StateRegistration.IsValid("110042490115", "SP"));
            Assert.False(StateRegistration.IsValid("110042490114", null));
        }

        [Theory]
        [InlineData("ISENTO", true)]
        [InlineData(" isento ", true)]
        [InlineData("ISENTA", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void IsExempt_Texto_ReconheceIsento(string? text, bool expected) => Assert.Equal(expected, StateRegistration.IsExempt(text));

        [Fact]
        public void Exempt_Constante_EIsento() => Assert.Equal("ISENTO", StateRegistration.Exempt);

        [Fact]
        public void Equals_MesmaUfEMesmoNumero_SaoIguais()
        {
            var a = StateRegistration.Create("110042490114", "SP").Value;
            var b = StateRegistration.Create("110.042.490.114", "SP").Value;
            var c = StateRegistration.Create("P011004243002", "SP").Value;
            var custom = new StateRegistrationValidators(new IStateRegistrationValidator[] { new FixedValidator("SP"), new FixedValidator("RJ") });
            var sp = StateRegistration.Create("123", "SP", custom).Value;
            var rj = StateRegistration.Create("123", "RJ", custom).Value;

            Assert.NotNull(a);
            Assert.NotNull(b);
            Assert.NotNull(c);
            Assert.NotNull(sp);
            Assert.NotNull(rj);

            Assert.True(a.Equals(b));
            Assert.True(a == b);
            Assert.False(a != b);
            Assert.True(a.Equals((object)b));
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
            Assert.False(a.Equals(c));
            Assert.True(a != c);
            Assert.False(sp.Equals(rj));
            Assert.False(a.Equals(null));
            Assert.IsNotType<StateRegistration>("110042490114");
            Assert.False(a == null);
            Assert.False(null == a);
            Assert.True((StateRegistration?)null == null);
        }

        [Fact]
        public void Create_ValidadoresNulos_LancaExcecao() =>
            Check.ThrowsNull("validators", () => StateRegistration.Create("1", "SP", null!));

        [Fact]
        public void Validators_Default_TemAs27Ufs()
        {
            var states = StateRegistrationValidators.Default.States;

            Assert.Equal(27, states.Count);
            Assert.Equal("AC", states[0]);
            Assert.Equal("TO", states[26]);
            Assert.Equal(states.OrderBy(s => s, StringComparer.Ordinal), states);
        }

        [Fact]
        public void Validators_ForComEspacosEMinusculas_EncontraAUf()
        {
            Assert.Equal("SP", StateRegistrationValidators.Default.For(" sp ").Value.State);
            Assert.Equal(StateRegistrationErrorCodes.State, StateRegistrationValidators.Default.For(null).Errors[0].Code);
        }

        [Fact]
        public void Validators_With_SubstituiAUfSemMudarOOriginal()
        {
            var custom = StateRegistrationValidators.Default.With(new FixedValidator("SP"));

            Assert.True(StateRegistration.Create("123", "SP", custom).IsSuccess);
            Assert.Equal("1-23", StateRegistration.Create("123", "SP", custom).Value.Format());
            Assert.False(StateRegistration.Create("123", "SP").IsSuccess);
            Assert.Equal(27, custom.States.Count);
            Assert.True(custom.For("ZZ").IsFailure);
            Assert.True(StateRegistrationValidators.Default.With(new FixedValidator("ZZ")).For("ZZ").IsSuccess);
        }

        [Fact]
        public void Validators_ArgumentosNulos_LancamExcecao()
        {
            Check.ThrowsNull("validators", () => new StateRegistrationValidators(null!));
            Check.ThrowsNull("validators", () => new StateRegistrationValidators(new IStateRegistrationValidator[] { null! }));
            Check.ThrowsNull("validator", () => StateRegistrationValidators.Default.With(null!));
        }

        [Fact]
        public void Validator_ArgumentosNulos_LancamExcecao()
        {
            var validator = new StateRegistrationSp();

            Check.ThrowsNull("registration", () => validator.Validate(null!));
            Check.ThrowsNull("registration", () => validator.Format(null!));
        }

        [Fact]
        public void Validator_PrefixosEMascaraQueNaoCabe_UsaPrefixosEDevolveOValorSemMascara()
        {
            var validator = new BrokenMaskValidator();

            Assert.Equal("123", validator.Validate("123").Value);
            Assert.Equal("234", validator.Validate("234").Value);
            Assert.Equal("A Inscrição Estadual 345 não começa por um prefixo aceito em ZZ (1, 2).", validator.Validate("345").Errors[0].Message);
            Assert.Equal("123", validator.Format("123"));
        }

        [Fact]
        public void Validator_SemPrefixos_AceitaQualquerInicio() => Assert.True(new FixedValidator("ZZ").Validate("1.2.3").IsSuccess);
    }
}
