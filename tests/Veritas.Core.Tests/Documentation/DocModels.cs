using System;

namespace VeritasLib.Tests.Documentation
{
    public sealed class Employee : IValidatable<Employee>
    {
        public string? Name { get; set; }

        public string? Cpf { get; set; }

        public string? Email { get; set; }

        public decimal Salary { get; set; }

        public decimal SalaryCap { get; set; }

        public bool IsCompany { get; set; }

        public string? Cnpj { get; set; }

        public Address? Address { get; set; }

        public Result<Employee> Validate() =>
            Veritas.For(this)
                .Field(x => x.Name)
                    .Required("Informe o nome do colaborador.")
                    .MaxLength(100)
                .Field(x => x.Cpf)
                    .Required("Informe o CPF do colaborador.")
                    .Cpf("O CPF {value} não é válido.")
                .Field(x => x.Email)
                    .Required()
                    .Email()
                .Field(x => x.Salary)
                    .Positive()
                    .LessThanOrEqual(x => x.SalaryCap, "O salário não pode passar de {compare}.")
                .Field(x => x.Cnpj)
                    .When(x => x.IsCompany)
                    .Required()
                    .Cnpj()
                .Field(x => x.Address)
                    .Required()
                    .SetContract(new AddressContract())
                .Validate();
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
                .Field(x => x.ZipCode).Required().Length(8, "O CEP deve ter 8 dígitos.").IsNumber()
                .Field(x => x.City).Required();
    }

    public sealed class Person
    {
        public string? Name { get; set; }

        public DateTime BirthDate { get; set; }

        public decimal Salary { get; set; }
    }
}
