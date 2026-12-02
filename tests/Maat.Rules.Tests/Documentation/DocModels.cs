using System;
using System.Collections.Generic;
using System.Globalization;
using MaatLib.Rules.Conversion;
using MaatLib.Rules.Security;
using MaatLib.Time;

namespace MaatLib.Rules.Tests.Documentation
{
    /// <summary>Modelo do "Primeiro uso" do README do Maat.Rules.</summary>
    public sealed class SignUpForm : IValidatable<SignUpForm>
    {
        private readonly IClock clock;

        public SignUpForm()
            : this(SystemClock.Instance)
        {
        }

        public SignUpForm(IClock clock) => this.clock = clock;

        public string? Login { get; set; }

        public string? Password { get; set; }

        public string? ConfirmPassword { get; set; }

        public string? Website { get; set; }

        public string? Quantity { get; set; }

        public DateTime BirthDate { get; set; }

        public IReadOnlyList<string>? Tags { get; set; }

        public Result<SignUpForm> Validate() =>
            Maat.For(this)
                .Field(x => x.Login).Required().Slug().MaxLength(20)
                .Field(x => x.Password).Required().StrongPasswordExcludingUser(PasswordOptions.Default, x => x.Login)
                .Field(x => x.ConfirmPassword).EqualTo(x => x.Password)
                .Field(x => x.Website).Optional().Url()
                .Field(x => x.Quantity).Required().ConvertTo(Converters.Int32(CultureInfo.InvariantCulture)).GreaterThan(0)
                .Field(x => x.BirthDate).MinAge(18, clock)
                .Field(x => x.Tags).MaxCount(3).Unique()
                .Validate();
    }

    /// <summary>Item de pedido, usado no exemplo de <c>ForEach</c>.</summary>
    public sealed class OrderItem
    {
        public string? Sku { get; set; }

        public decimal Price { get; set; }
    }

    /// <summary>Contrato de cada item do pedido.</summary>
    public sealed class OrderItemContract : Contract<OrderItem>
    {
        protected override IContractBuilder<OrderItem> Define(IContractBuilder<OrderItem> contract) =>
            contract
                .Field(x => x.Sku).Required()
                .Field(x => x.Price).GreaterThan(0m).MaxDecimalPlaces(2);
    }

    /// <summary>Pedido com lista de itens.</summary>
    public sealed class Order
    {
        public IReadOnlyList<OrderItem>? Items { get; set; }
    }
}

namespace MaatLib.Rules.Tests.Documentation
{
    /// <summary>Cliente dos exemplos de cenários.</summary>
    public sealed class Customer
    {
        public string? Document { get; set; }

        public string? Login { get; set; }

        public Status Status { get; set; } = Status.Ativo;
    }

    /// <summary>Pagamento com valor em texto.</summary>
    public sealed class PaymentForm
    {
        public string? Amount { get; set; }
    }

    /// <summary>Nota com datas.</summary>
    public sealed class Invoice
    {
        public System.DateTime IssueDate { get; set; }

        public System.DateTime DueDate { get; set; }
    }

    /// <summary>Arquivo enviado pelo usuário.</summary>
    public sealed class Upload
    {
        public string? FileName { get; set; }

#pragma warning disable CA1819 // Conteúdo do arquivo, como chega da requisição.
        public byte[]? Content { get; set; }
#pragma warning restore CA1819
    }
}
