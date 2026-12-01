using System;
using System.Collections.Generic;
using Xunit;

namespace VeritasLib.Tests.Fluent
{
    public sealed class ContractTests
    {
        private static readonly Func<string?, bool> Pass = _ => true;
        private static readonly Func<string?, bool> FailAlways = _ => false;

        private static Employee Ana() => new Employee { Name = "Ana", Salary = 5000m, SalaryCap = 4000m, Age = 30 };

        [Fact]
        public void For_InstanciaNula_LancaArgumentNullException()
        {
            Support.ThrowsNull("instance", () => Veritas.For<Employee>(null!));
            Support.ThrowsNull("instance", () => Veritas.For<Employee>(null!, new DictionaryMessageProvider(new Dictionary<string, string>())));
        }

        [Fact]
        public void For_ProvedorNulo_LancaArgumentNullException() =>
            Support.ThrowsNull("messageProvider", () => Veritas.For(Ana(), null!));

        [Fact]
        public void Validate_SemCampos_SucessoComMesmaInstancia()
        {
            var employee = Ana();
            Assert.Same(employee, Veritas.For(employee).Validate().Value);
            Assert.Same(employee, Veritas.For(employee).Validate(ValidationMode.FailFast).Value);
        }

        [Fact]
        public void Validate_RegrasValidas_Sucesso()
        {
            var employee = Ana();
            var result = Veritas.For(employee).Field(x => x.Name).Must(Pass).Field(x => x.Age).Must(age => age > 18).Validate();
            Assert.Same(employee, result.Value);
        }

        [Fact]
        public void Must_PredicadoFalso_ErroPadrao()
        {
            var error = Support.SingleError(Veritas.For(Ana()).Field(x => x.Name).Must(FailAlways).Validate());
            Assert.Equal(new Error("VER.PREDICATE.INVALID", "O campo Name é inválido.", "Name"), error);
        }

        [Fact]
        public void Must_MensagemComMarcadores_SubstituiCampoEValor()
        {
            var error = Support.SingleError(Veritas.For(Ana()).Field(x => x.Name).Must(FailAlways, "{field} '{value}' {outro}").Validate());
            Assert.Equal("Name 'Ana' {outro}", error.Message);
        }

        [Fact]
        public void Must_CodigoPersonalizado_UsaCodigo() =>
            Assert.Equal("RH001", Support.SingleError(Veritas.For(Ana()).Field(x => x.Name).Must(FailAlways, code: "RH001").Validate()).Code);

        [Fact]
        public void Must_MensagemPorFuncao_UsaObjeto()
        {
            var error = Support.SingleError(Veritas.For(Ana()).Field(x => x.Name).Must(FailAlways, x => "Nome de " + x.Name + " ({value})", "RH002").Validate());
            Assert.Equal(new Error("RH002", "Nome de Ana (Ana)", "Name"), error);
        }

        [Fact]
        public void Must_PredicadoComObjeto_ComparaCampos()
        {
            var error = Support.SingleError(Veritas.For(Ana())
                .Field(x => x.Salary).Must((x, salary) => salary <= x.SalaryCap, "Teto {value}.")
                .Validate());
            Assert.Equal(new Error("VER.PREDICATE.INVALID", "Teto 5000.", "Salary"), error);
            Assert.True(Veritas.For(new Employee { Salary = 1m, SalaryCap = 2m }).Field(x => x.Salary).Must((x, s) => s <= x.SalaryCap).Validate().IsSuccess);
        }

        [Fact]
        public void Must_PredicadoComObjetoEMensagemPorFuncao_UsaObjeto()
        {
            var error = Support.SingleError(Veritas.For(Ana())
                .Field(x => x.Salary).Must((x, salary) => salary <= x.SalaryCap, x => "Máximo " + x.SalaryCap, "RH003")
                .Validate());
            Assert.Equal(new Error("RH003", "Máximo 4000", "Salary"), error);
        }

        [Fact]
        public void Must_ArgumentosNulos_LancaArgumentNullException()
        {
            IRuleBuilder<Employee, string?> nothing = null!;
            var builder = Veritas.For(Ana()).Field(x => x.Name);
            Support.ThrowsNull("builder", () => nothing.Must(Pass));
            Support.ThrowsNull("builder", () => nothing.Must(Pass, x => "m"));
            Support.ThrowsNull("builder", () => nothing.Must((x, v) => true));
            Support.ThrowsNull("builder", () => nothing.Must((x, v) => true, x => "m"));
            Support.ThrowsNull("predicate", () => builder.Must((Func<string?, bool>)null!));
            Support.ThrowsNull("predicate", () => builder.Must((Func<string?, bool>)null!, x => "m"));
            Support.ThrowsNull("predicate", () => builder.Must((Func<Employee, string?, bool>)null!));
            Support.ThrowsNull("predicate", () => builder.Must((Func<Employee, string?, bool>)null!, x => "m"));
            Support.ThrowsNull("message", () => builder.Must(Pass, (Func<Employee, string>)null!));
            Support.ThrowsNull("message", () => builder.Must((x, v) => true, (Func<Employee, string>)null!));
        }

        [Fact]
        public void AddRule_RegraNula_LancaArgumentNullException()
        {
            var builder = Veritas.For(Ana()).Field(x => x.Name);
            Support.ThrowsNull("rule", () => builder.AddRule(null!));
            Support.ThrowsNull("rule", () => builder.AddRule(null!, x => "m"));
        }

        [Fact]
        public void AddRule_RegraDeStringAnulavelEmCampoString_AceitaPorCovariancia()
        {
            var error = Support.SingleError(Veritas.For(new Address { ZipCode = "123" }).Field(x => x.ZipCode!).MinLength(8).Validate());
            Assert.Equal(new Error("VER.TEST.MIN_LENGTH", "ZipCode precisa de 8 caracteres; recebido '123'.", "ZipCode"), error);
        }

        [Fact]
        public void AddRule_ArgumentoValueDaRegra_SobrescreveValorPadrao()
        {
            var error = Support.SingleError(Veritas.For(Ana()).Field(x => x.Name).AddRule(new MaskedValueRule()).Validate());
            Assert.Equal("Name=***", error.Message);
        }

        [Fact]
        public void Validate_DuasRegrasFalhamNoMesmoCampo_ParaNaPrimeira() =>
            Support.AssertFailure(Veritas.For(Ana()).Field(x => x.Name).Must(FailAlways, code: "A").Must(FailAlways, code: "B").Validate(), "A");

        [Fact]
        public void Validate_PrimeiraRegraPassa_AvaliaSegunda() =>
            Support.AssertFailure(Veritas.For(Ana()).Field(x => x.Name).Must(Pass, code: "A").Must(FailAlways, code: "B").Validate(), "B");

        [Fact]
        public void Validate_Acumular_ErrosDeTodosOsCamposNaOrdem()
        {
            var builder = Veritas.For(Ana())
                .Field(x => x.Name).Must(FailAlways, code: "A")
                .Field(x => x.Age).Must(age => age > 40, code: "B")
                .Field(x => x.Salary).Must(s => s > 0, code: "C");
            Support.AssertFailure(builder.Validate(), "A", "B");
            Support.AssertFailure(builder.Validate(ValidationMode.Accumulate), "A", "B");
        }

        [Fact]
        public void Validate_FalharRapido_ParaNoPrimeiroCampoComErro()
        {
            Support.AssertFailure(
                Veritas.For(Ana()).Field(x => x.Name).Must(FailAlways, code: "A").Field(x => x.Age).Must(age => age > 40, code: "B").Validate(ValidationMode.FailFast),
                "A");
            Support.AssertFailure(
                Veritas.For(Ana()).Field(x => x.Name).Must(Pass, code: "A").Field(x => x.Age).Must(age => age > 40, code: "B").Validate(ValidationMode.FailFast),
                "B");
        }

        [Fact]
        public void Validate_ConstrutorDeContrato_ValidaDiretamente()
        {
            IContractBuilder<Employee> builder = Veritas.For(Ana());
            builder.Field(x => x.Name).Must(FailAlways, code: "A");
            builder.Field(x => x.Age).Must(age => age > 40, code: "B");
            Support.AssertFailure(builder.Validate(), "A", "B");
            Support.AssertFailure(builder.Validate(ValidationMode.FailFast), "A");
        }

        [Fact]
        public void When_CondicaoFalsa_IgnoraRegrasSeguintes() =>
            Assert.True(Veritas.For(Ana()).Field(x => x.Name).When(x => x.IsCompany).Must(FailAlways).Validate().IsSuccess);

        [Fact]
        public void When_CondicaoVerdadeira_AplicaRegras() =>
            Support.AssertFailure(Veritas.For(Ana()).Field(x => x.Name).When(x => !x.IsCompany).Must(FailAlways).Validate(), "VER.PREDICATE.INVALID");

        [Fact]
        public void When_DuasCondicoes_ExigeAmbas()
        {
            Assert.True(Veritas.For(Ana()).Field(x => x.Name).When(x => true).When(x => false).Must(FailAlways).Validate().IsSuccess);
            Assert.True(Veritas.For(Ana()).Field(x => x.Name).When(x => false).When(x => true).Must(FailAlways).Validate().IsSuccess);
            Assert.True(Veritas.For(Ana()).Field(x => x.Name).When(x => true).When(x => true).Must(FailAlways).Validate().IsFailure);
        }

        [Fact]
        public void When_RegraAnterior_ContinuaSendoAplicada()
        {
            Support.AssertFailure(Veritas.For(Ana()).Field(x => x.Name).Must(FailAlways, code: "A").When(x => false).Validate(), "A");
            Assert.True(Veritas.For(Ana()).Field(x => x.Name).Must(Pass, code: "A").When(x => false).Must(FailAlways, code: "B").Validate().IsSuccess);
        }

        [Fact]
        public void When_OutroCampo_NaoAfetado() =>
            Support.AssertFailure(
                Veritas.For(Ana()).Field(x => x.Name).When(x => false).Must(FailAlways, code: "A").Field(x => x.Name).Must(FailAlways, code: "B").Validate(),
                "B");

        [Fact]
        public void When_CondicaoNula_LancaArgumentNullException() =>
            Support.ThrowsNull("condition", () => Veritas.For(Ana()).Field(x => x.Name).When(null!));

        [Fact]
        public void WithMessage_Texto_SubstituiMensagemDaRegraAnterior()
        {
            var error = Support.SingleError(Veritas.For(Ana()).Field(x => x.Name).Must(FailAlways, "original").WithMessage("Novo {field}").Validate());
            Assert.Equal("Novo Name", error.Message);
        }

        [Fact]
        public void WithMessage_Funcao_UsaObjeto()
        {
            var error = Support.SingleError(Veritas.For(Ana()).Field(x => x.Name).Must(FailAlways).WithMessage(x => "Idade " + x.Age).Validate());
            Assert.Equal("Idade 30", error.Message);
        }

        [Fact]
        public void WithMessage_ApenasRegraAnterior_NaoAfetaOutras()
        {
            var result = Veritas.For(Ana())
                .Field(x => x.Name).Must(Pass).WithMessage("primeira").Must(FailAlways)
                .Validate();
            Assert.Equal("O campo Name é inválido.", Support.SingleError(result).Message);
        }

        [Fact]
        public void WithCode_SubstituiCodigo() =>
            Support.AssertFailure(Veritas.For(Ana()).Field(x => x.Name).Must(FailAlways).WithCode("RH009").Validate(), "RH009");

        [Fact]
        public void WithSeverity_DefineGravidade() =>
            Assert.Equal(Severity.Warning, Support.SingleError(Veritas.For(Ana()).Field(x => x.Name).Must(FailAlways).WithSeverity(Severity.Warning).Validate()).Severity);

        [Fact]
        public void WithName_NomeAmigavel_UsadoNoMarcadorSemMudarCaminho()
        {
            var error = Support.SingleError(Veritas.For(Ana()).Field(x => x.Name).Must(FailAlways).WithName("Nome do colaborador").Validate());
            Assert.Equal(new Error("VER.PREDICATE.INVALID", "O campo Nome do colaborador é inválido.", "Name"), error);
        }

        [Fact]
        public void WithX_ArgumentosNulos_LancaArgumentNullException()
        {
            var builder = Veritas.For(Ana()).Field(x => x.Name).Must(Pass);
            Support.ThrowsNull("message", () => builder.WithMessage((string)null!));
            Support.ThrowsNull("message", () => builder.WithMessage((Func<Employee, string>)null!));
            Support.ThrowsNull("code", () => builder.WithCode(null!));
            Support.ThrowsNull("displayName", () => builder.WithName(null!));
        }

        [Fact]
        public void WithX_SemRegraAnterior_LancaInvalidOperationException()
        {
            var builder = Veritas.For(Ana()).Field(x => x.Name);
            Support.ThrowsInvalidOperation("WithMessage deve ser chamado logo após uma regra do campo.", () => builder.WithMessage("m"));
            Support.ThrowsInvalidOperation("WithMessage deve ser chamado logo após uma regra do campo.", () => builder.WithMessage(x => "m"));
            Support.ThrowsInvalidOperation("WithCode deve ser chamado logo após uma regra do campo.", () => builder.WithCode("c"));
            Support.ThrowsInvalidOperation("WithSeverity deve ser chamado logo após uma regra do campo.", () => builder.WithSeverity(Severity.Warning));
        }

        [Fact]
        public void WithX_DepoisDeSetContract_LancaInvalidOperationException()
        {
            var builder = Veritas.For(Ana()).Field(x => x.Address).Must(a => true).SetContract(new AddressContract());
            Support.ThrowsInvalidOperation("WithMessage deve ser chamado logo após uma regra do campo.", () => builder.WithMessage("m"));
        }

        [Fact]
        public void Provedor_MensagemCadastrada_SubstituiPadrao()
        {
            var provider = new DictionaryMessageProvider(new Dictionary<string, string> { ["VER.PREDICATE.INVALID"] = "Confira {field}." });
            var result = Veritas.For(Ana(), provider)
                .Field(x => x.Name).Must(FailAlways)
                .Field(x => x.Age).Must(a => false).WithCode("RH010")
                .Field(x => x.Salary).Must(s => false, "Própria.")
                .Validate();
            Assert.Equal(new[] { "Confira Name.", "Confira Age.", "Própria." }, System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(result.Errors, e => e.Message)));
        }

        [Fact]
        public void SetContract_FilhoInvalido_ErrosComPrefixo()
        {
            var employee = Ana();
            employee.Address = new Address { ZipCode = "1" };
            var result = Veritas.For(employee).Field(x => x.Address).SetContract(new AddressContract()).Validate();
            Assert.Equal(
                new[] { new Error("VER.ZIP", "CEP inválido.", "Address.ZipCode"), new Error("VER.CITY", "Cidade obrigatória.", "Address.City") },
                result.Errors);
        }

        [Fact]
        public void SetContract_ErroSemCampo_UsaCaminhoDoCampo()
        {
            var employee = Ana();
            employee.Address = new Address();
            var contract = new CountingContract { Fail = true };
            var error = Support.SingleError(Veritas.For(employee).Field(x => x.Address).SetContract(contract).Must(a => false, code: "DEPOIS").Validate());
            Assert.Equal(new Error("VER.NESTED", "Erro aninhado.", "Address"), error);
        }

        [Fact]
        public void SetContract_FilhoValido_ContinuaRegrasSeguintes()
        {
            var employee = Ana();
            employee.Address = new Address { ZipCode = "12345678", City = "SP" };
            Assert.True(Veritas.For(employee).Field(x => x.Address).SetContract(new AddressContract()).Validate().IsSuccess);
            Support.AssertFailure(
                Veritas.For(employee).Field(x => x.Address).SetContract(new AddressContract()).Must(a => false, code: "DEPOIS").Validate(),
                "DEPOIS");
        }

        [Fact]
        public void SetContract_ValorNulo_NaoExecutaContratoEContinua()
        {
            var contract = new CountingContract { Fail = true };
            Support.AssertFailure(
                Veritas.For(Ana()).Field(x => x.Address).SetContract(contract).Must(a => a != null, code: "OBRIGATORIO").Validate(),
                "OBRIGATORIO");
            Assert.Equal(0, contract.Calls);
        }

        [Fact]
        public void SetContract_ComCondicaoFalsa_NaoExecuta()
        {
            var employee = Ana();
            employee.Address = new Address();
            var contract = new CountingContract { Fail = true };
            Assert.True(Veritas.For(employee).Field(x => x.Address).When(x => false).SetContract(contract).Validate().IsSuccess);
            Assert.Equal(0, contract.Calls);
        }

        [Fact]
        public void SetContract_ArgumentosNulos_LancaArgumentNullException()
        {
            IRuleBuilder<Employee, Address?> nothing = null!;
            Support.ThrowsNull("builder", () => nothing.SetContract(new AddressContract()));
            Support.ThrowsNull("contract", () => Veritas.For(Ana()).Field(x => x.Address).SetContract<Employee, Address, Address>(null!));
            Support.ThrowsNull("contract", () => Veritas.For(Ana()).Field(x => x.Address).AddContract<Address>(null!));
        }

        [Fact]
        public void AddContract_CampoStruct_ValidaComContrato()
        {
            var error = Support.SingleError(Veritas.For(Ana()).Field(x => x.Age).AddContract(new AgeContract()).Validate());
            Assert.Equal(new Error("VER.AGE", "Idade.", "Age.Value"), error);
        }

        private sealed class AgeContract : IValidator<int, int>
        {
            public Result<int> Validate(int input) => Result.Failure<int>("VER.AGE", "Idade.", "Value");
        }

        [Fact]
        public void ContractBase_EntradaNula_LancaArgumentNullException() =>
            Support.ThrowsNull("input", () => new AddressContract().Validate(null!));

        [Fact]
        public void ContractBase_EntradaValida_Sucesso()
        {
            var address = new Address { ZipCode = "12345678", City = "SP" };
            Assert.Same(address, new AddressContract().Validate(address).Value);
        }

        [Fact]
        public void Field_SeletorNulo_LancaArgumentNullException() =>
            Support.ThrowsNull("selector", () => Veritas.For(Ana()).Field<string>(null!));

        [Fact]
        public void Field_SeletorInvalido_LancaArgumentException()
        {
            var other = Ana();
            const string message = "A expressão deve acessar diretamente uma propriedade ou um campo do objeto, como x => x.Cpf.";
            Support.ThrowsArgument("selector", message, () => Veritas.For(Ana()).Field(x => x.Address!.ZipCode));
            Support.ThrowsArgument("selector", message, () => Veritas.For(Ana()).Field(x => x.Name + "!"));
            Support.ThrowsArgument("selector", message, () => Veritas.For(Ana()).Field(x => Employee.Static));
            Support.ThrowsArgument("selector", message, () => Veritas.For(Ana()).Field(x => other.Name));
        }

        [Fact]
        public void Field_CampoPublico_LidoPeloSeletor() =>
            Assert.Equal("Age=30", Support.SingleError(Veritas.For(Ana()).Field(x => x.Age).Must(a => false, "{field}={value}").Validate()).Message);
    }
}
