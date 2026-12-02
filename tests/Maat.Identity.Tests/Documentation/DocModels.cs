using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Brazil;
using MaatLib.Identity.ReceitaFederal;

namespace MaatLib.Identity.Tests.Documentation
{
    /// <summary>Cadastro de cliente do primeiro exemplo do README.</summary>
    public sealed class Customer : IValidatable<Customer>
    {
        public string? Cpf { get; set; }

        public string? Mobile { get; set; }

        public string? ZipCode { get; set; }

        public string? State { get; set; }

        public string? CityCode { get; set; }

        public string? VoterId { get; set; }

        public Result<Customer> Validate() =>
            Maat.For(this)
                .Field(x => x.Cpf).Required().Cpf()
                .Field(x => x.Mobile).Required().MobilePhone()
                .Field(x => x.State).Required().State()
                .Field(x => x.ZipCode).Required().Cep().MatchesState(x => x.State)
                .Field(x => x.CityCode).Required().IbgeCityCode().CityInState(x => x.State)
                .Field(x => x.VoterId).VoterId()
                .Validate();
    }

    /// <summary>Item de NF-e do exemplo de GTIN do README.</summary>
    public sealed class InvoiceItem : IValidatable<InvoiceItem>
    {
        public string? Cean { get; set; }

        public string? CeanTrib { get; set; }

        public Result<InvoiceItem> Validate() =>
            Maat.For(this)
                .Field(x => x.Cean).Required().NfeGtin()
                .Field(x => x.CeanTrib).Required().NfeGtin().NfeTaxableGtin(x => x.Cean)
                .Validate();
    }

    /// <summary>Fornecedor do exemplo de consulta de situação do README.</summary>
    public sealed class Supplier
    {
        public string? Cnpj { get; set; }
    }

    /// <summary>Porta de exemplo: em produção, chamaria o serviço contratado de consulta ao CNPJ.</summary>
    public sealed class FakeCnpjQuery : ICnpjStatusQuery
    {
        public Task<Result<CnpjStatus>> QueryStatusAsync(Cnpj cnpj, CancellationToken cancellationToken) =>
            Task.FromResult(Result.Success(cnpj.IsAlphanumeric ? CnpjStatus.Active : CnpjStatus.Closed));
    }

    /// <summary>Feriados municipais do exemplo de dia útil do README.</summary>
    public sealed class CityHolidays : IHolidayProvider
    {
        public IEnumerable<Holiday> GetHolidays(int year)
        {
            yield return new Holiday(new DateTime(year, 1, 25), "Aniversário de São Paulo", HolidayKind.Municipal);
        }
    }

    /// <summary>Fatura do exemplo de dia útil do README.</summary>
    public sealed class Invoice
    {
        public DateTime DueDate { get; set; }
    }
}
