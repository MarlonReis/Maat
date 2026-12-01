using System;
using VeritasLib.Fluent;

namespace VeritasLib.Tests.Fluent
{
    public sealed class Employee
    {
        public string? Name { get; set; }

        public decimal Salary { get; set; }

        public decimal SalaryCap { get; set; }

        public bool IsCompany { get; set; }

        public Address? Address { get; set; }

#pragma warning disable CA1051 // Campo público usado para testar seletores de campo.
        public int Age;
#pragma warning restore CA1051

        public static string Static { get; set; } = "x";
    }

    public sealed class Address
    {
        public string? ZipCode { get; set; }

        public string? City { get; set; }
    }

    public sealed class AddressContract : Contract<Address>
    {
        protected override IContractBuilder<Address> Define(IContractBuilder<Address> contract) =>
            contract
                .Field(x => x.ZipCode).Must(zip => zip != null && zip.Length == 8, "CEP inválido.", "VER.ZIP")
                .Field(x => x.City).Must(city => city != null, "Cidade obrigatória.", "VER.CITY");
    }

    /// <summary>Contrato que devolve erro sem campo e conta as execuções.</summary>
    public sealed class CountingContract : IValidator<Address, string>
    {
        public int Calls { get; private set; }

        public bool Fail { get; set; }

        public Result<string> Validate(Address input)
        {
            Calls++;
            return Fail ? Result.Failure<string>("VER.NESTED", "Erro aninhado.") : Result.Success("ok");
        }
    }

    /// <summary>Regra de tamanho mínimo, escrita como um módulo escreveria, sobre string anulável.</summary>
    public sealed class MinLengthRule : IFieldRule<object, string?>
    {
        private readonly int min;

        public MinLengthRule(int min) => this.min = min;

        public string Code => "VER.TEST.MIN_LENGTH";

        public string DefaultMessage => "{field} precisa de {min} caracteres; recebido '{value}'.";

        public RuleOutcome Evaluate(object instance, string? value) =>
            value is null || value.Length >= min ? RuleOutcome.Valid : RuleOutcome.Invalid().WithArgument("min", min);
    }

    /// <summary>Regra que sobrescreve o argumento value.</summary>
    public sealed class MaskedValueRule : IFieldRule<object, string?>
    {
        public string Code => "VER.TEST.MASKED";

        public string DefaultMessage => "{field}={value}";

        public RuleOutcome Evaluate(object instance, string? value) => RuleOutcome.Invalid().WithArgument("value", "***");
    }

    public static class TestRules
    {
        public static IRuleBuilder<T, string?> MinLength<T>(this IRuleBuilder<T, string?> builder, int min, string? message = null, string? code = null)
            where T : class
        {
            if (builder is null)
            {
                throw new ArgumentNullException(nameof(builder));
            }

            return builder.AddRule(new MinLengthRule(min), message, code);
        }
    }
}
