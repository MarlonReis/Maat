using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Algorithms;
using MaatLib.Finance.Bacen;
using MaatLib.Finance.Cmn;
using MaatLib.Finance.Febraban;
using MaatLib.Finance.OpenFinance;
using MaatLib.Finance.Pix;
using MaatLib.Tables;
using Xunit;

namespace MaatLib.Finance.Tests.Documentation
{
    /// <summary>Forma de pagamento do primeiro exemplo do README.</summary>
    public enum PaymentType
    {
        /// <summary>Pix.</summary>
        Pix,

        /// <summary>Boleto.</summary>
        Boleto,
    }

    /// <summary>Pagamento do primeiro exemplo do README.</summary>
    public sealed class Payment
    {
        public PaymentType PaymentType { get; set; }

        public string? PixKey { get; set; } = "a@b.com";

        public string? Barcode { get; set; }

        public string? BankCode { get; set; } = "001";

        public string? Account { get; set; } = "0001-9/00012345-5";

        public decimal Amount { get; set; } = 900m;

        public DateTime Moment { get; set; } = new DateTime(2026, 5, 20, 21, 0, 0);

        public string Fornecedor { get; set; } = "ACME";

        public Result<Payment> Validate() =>
            Maat.For(this)
                .Field(x => x.PixKey).When(x => x.PaymentType == PaymentType.Pix).Required().PixKey("A chave Pix {value} não é válida.")
                .Field(x => x.Barcode).When(x => x.PaymentType == PaymentType.Boleto).Required().BoletoLine()
                .Field(x => x.BankCode).Required().Compe()
                .Field(x => x.Account).Required().BankAccount(x => x.BankCode)
                .Field(x => x.Amount).When(x => x.PaymentType == PaymentType.Pix).WithinNightLimit(x => x.Moment, _ => 1000m)
                .Validate();
    }

    /// <summary>Estratégia de DV do exemplo de personalização do README.</summary>
    public sealed class MeuBancoCheckDigit : IAccountCheckDigitCalculator
    {
        public string BankCode => "999";

        public int AgencyLength => 4;

        public int AccountLength => 6;

        public char? ComputeAgencyDigit(string agency) => null;

        public char ComputeAccountDigit(string agency, string account) =>
            Modulo11.ComputeDigit(agency + account, WeightSequence.Cyclic(2, 9), Modulo11Policy.Complement('0', '0')).Value;
    }

    /// <summary>Requisição do exemplo das portas do Open Finance.</summary>
    public sealed class Requisicao
    {
        public string? OrganisationId { get; set; } = "org-1";

        public string? Body { get; set; } = "{}";
    }

    /// <summary>Porta de diretório do exemplo do README.</summary>
    public sealed class DiretorioOpenFinance : IParticipantDirectory
    {
        public Task<Result<bool>> IsActiveAsync(string organisationId, CancellationToken cancellationToken = default) =>
            Task.FromResult(Result.Success(organisationId == "org-1"));
    }

    /// <summary>Porta de JSON Schema do exemplo do README.</summary>
    public sealed class ValidadorJson : IJsonSchemaValidator
    {
        public Task<Result<bool>> IsValidAsync(string json, string schemaId, CancellationToken cancellationToken = default) =>
            Task.FromResult(Result.Success(json.Length > 0 && json[0] == '{'));
    }

    public class ReadmeExamplesTests
    {
        [Fact]
        public void PrimeiroUso_PagamentoCorreto_DevolveSucesso()
        {
            Assert.True(new Payment().Validate().IsSuccess);
            Assert.True(new Payment { PaymentType = PaymentType.Boleto, PixKey = null, Barcode = "00190.00009 01234.567897 01234.567897 1 13270000015000", Amount = 5000m }.Validate().IsSuccess);
        }

        [Fact]
        public void PrimeiroUso_ContaErrada_DevolveErroDaConta()
        {
            var error = Assert.Single(new Payment { Account = "0001-9/00012345-6" }.Validate().Errors);
            Assert.Equal(new Error("MAAT.BANK.ACCOUNT", "O campo Account deve ser agência e conta válidas para o banco 001.", "Account"), error);
            Assert.Equal("A chave Pix x não é válida.", Assert.Single(new Payment { PixKey = "x" }.Validate().Errors).Message);
            Assert.Equal(PixErrorCodes.NightLimit, Assert.Single(new Payment { Amount = 1500m }.Validate().Errors).Code);
        }

        [Fact]
        public void ObjetosDeValor_ExemplosDoReadme_DevolvemOsValoresDocumentados()
        {
            Assert.Equal("Itaú Unibanco S.A.", Compe.Create("341").Value.Institution.Name);
            Assert.Equal("001 0001-9/00012345-5", BankAccount.Create("001", "0001-9/00012345-5").Value.ToString());
            Assert.True(BankAccount.IsValid("341", "0057/12345-7"));
            Assert.Equal("SVGS", AccountTypes.ToCode(AccountType.Savings));
            Assert.Equal(433, ReferenceIndexes.SgsSeries(ReferenceIndexes.Parse("ipca").Value));
            Assert.True(ExchangeLimits.RequiresCashDeclaration(10000.01m));

            var parcelas = new[] { new CashFlow(new DateTime(2027, 1, 1), 1100m) };
            Assert.True(EffectiveCost.Check(10m, 1000m, new DateTime(2026, 1, 1), parcelas).IsSuccess);
            Assert.Equal(CreditStage.Stage2, CreditStages.MinimumFor(45));
            Assert.Equal(350m, ConsignedMargin.Available(1000m, ConsignedRegime.Inss, ConsignedProduct.Loan).Value);
            Assert.False(CreditLimits.IsOverdraftRateAllowed(8.01m));

            var key = PixKey.Create("A@B.COM").Value;
            Assert.Equal(PixKeyType.Email, key.Type);
            Assert.Equal("a@b.com", key.Value);
            var qr = BrCode.CreateStatic("+5511912345678", "Loja Exemplo", "SAO PAULO", 10.50m, "PEDIDO123").Value;
            Assert.Equal("00020126360014br.gov.bcb.pix0114+5511912345678520400005303986540510.505802BR5912Loja Exemplo6009SAO PAULO62130509PEDIDO12363044DE3", qr.Payload);
            Assert.Equal(10.50m, BrCode.Parse(qr.Payload).Value.Amount);
            Assert.Equal("90400888", EndToEndId.Create("E9040088820260115143012345abcdeF").Value.Ispb);
            Assert.False(TxId.IsValidDynamic("PEDIDO123"));
            Assert.False(PixNightLimit.IsWithinLimit(1500m, new DateTime(2026, 5, 20, 21, 0, 0)));
            Assert.Equal(new DateTime(2026, 11, 20), MedDeadlines.ContestationDeadline(new DateTime(2026, 9, 1)));
            Assert.True(PixAutomatic.IsInstructionInWindow(new DateTime(2026, 5, 18), new DateTime(2026, 5, 20)));

            Assert.True(ConsentRules.CanTransition(ConsentStatus.Authorised, ConsentStatus.Consumed));
            Assert.True(ConsentRules.ValidatePermissions(new[] { "ACCOUNTS_READ" }).IsFailure);
            Assert.False(FapiSecurity.IsSigningAlgorithmAllowed("RS256"));
        }

        [Fact]
        public void Boleto_ExemplosDoReadme_DevolvemOsValoresDocumentados()
        {
            var linha = BoletoLine.Create("00190.00009 01234.567897 01234.567897 1 13270000015000").Value;
            var barras = linha.ToBarcode();
            Assert.Equal("00191132700000150000000001234567890123456789", barras.Value);
            Assert.Equal("001", barras.BankCode);
            Assert.Equal(150.00m, barras.Amount);
            Assert.Equal(new DateTime(2026, 1, 15), barras.DueDate(new DateTime(2026, 1, 1)).Value);
            Assert.Equal("00190.00009 01234.567897 01234.567897 1 13270000015000", barras.ToLine().Format());

            Assert.Equal(9999, DueDateFactor.FromDate(new DateTime(2025, 2, 21)).Value);
            Assert.Equal(1000, DueDateFactor.FromDate(new DateTime(2025, 2, 22)).Value);
            Assert.Equal(1001, DueDateFactor.FromDate(new DateTime(2025, 2, 23)).Value);
            Assert.Equal(new DateTime(2025, 2, 22), DueDateFactor.ToDate(1000, new DateTime(2025, 3, 1)).Value);
            Assert.Equal(new DateTime(2000, 7, 3), DueDateFactor.ToDate(1000, new DateTime(2000, 7, 3)).Value);

            var conta = CollectionCode.Create("816300000014500123455551555555555559555555555559").Value;
            Assert.Equal("81630000001500123455555555555555555555555555", conta.Value);
            Assert.Equal('1', conta.Segment);
            Assert.True(conta.UsesModulo10);
        }

        [Fact]
        public void Cnab_LeiauteDoBanco_ValidaArquivo400()
        {
            var leiaute = new CnabLayout("Banco X 400", 400, new[]
            {
                new CnabRecordLayout("Header", CnabRecordRole.FileHeader, new Dictionary<int, char> { [1] = '0' }, new CnabField[0]),
                new CnabRecordLayout("Detalhe", CnabRecordRole.Detail, new Dictionary<int, char> { [1] = '1' },
                    new[] { new CnabField("Ocorrencia", 109, 2, CnabFieldType.Numeric), new CnabField("Sequencial", 395, 6, CnabFieldType.Numeric) }),
                new CnabRecordLayout("Trailer", CnabRecordRole.FileTrailer, new Dictionary<int, char> { [1] = '9' }, new CnabField[0]),
            });
            var linhas = new[] { "0".PadRight(400), ("1" + new string(' ', 107) + "06").PadRight(394) + "000002", "9".PadRight(400) };
            var resumo = CnabReader.Validate(new StringReader(string.Join("\n", linhas)), leiaute).Value;
            Assert.Equal(3, resumo.Records);
            Assert.Equal(1, resumo.Details);
            Assert.Equal("06", CnabReader.ReadRecords(new StringReader(string.Join("\n", linhas)), leiaute).Skip(1).First().Value.Fields["Ocorrencia"]);

            Assert.Equal("Liquidação", FinanceTables.Embedded.FindOccurrence("341", "06").Value.Description);
            Assert.Equal("Baixa por ter sido liquidado", FinanceTables.Embedded.FindOccurrence("341", "10").Value.Description);
        }

        [Fact]
        public void Tabelas_ProvedorProprio_TemPrioridade()
        {
            var meuProvedor = new MapTableProvider().With("instituicoes", "compe;ispb;nome\n336;31872495;Banco C6 S.A.");
            var tabelas = new FinanceTables(new FallbackTableProvider(meuProvedor, FinanceTables.EmbeddedProvider));
            Assert.True(Compe.Create("336", tabelas).IsSuccess);
            Assert.True(FxPurpose.Create("12005", tabelas).IsSuccess);
        }

        [Fact]
        public void Personalizacao_EstrategiaDoBanco_ConfereODv()
        {
            var registro = AccountCheckDigits.Default.With(new MeuBancoCheckDigit());
            Assert.True(BankAccount.Create("999", "1234/000001-9", registro).IsSuccess);
            Assert.Equal(BankErrorCodes.AccountCheckDigit, BankAccount.Create("999", "1234/000001-8", registro).Errors[0].Code);
        }

        [Fact]
        public void Personalizacao_MensagemECodigo_SubstituemOPadrao()
        {
            var pagamento = new Payment { PixKey = "x", Barcode = "123" };
            var errors = Maat.For(pagamento)
                .Field(x => x.PixKey).PixKey("A chave Pix {value} não é válida.", "ERP.PIX")
                .Field(x => x.Barcode).BoletoLine(x => $"A linha do boleto de {x.Fornecedor} não confere.")
                .Validate().Errors;
            Assert.Equal(new Error("ERP.PIX", "A chave Pix x não é válida.", "PixKey"), errors[0]);
            Assert.Equal(new Error(BoletoErrorCodes.Line, "A linha do boleto de ACME não confere.", "Barcode"), errors[1]);
        }

        [Fact]
        public async Task Personalizacao_PortasDoOpenFinance_SaoChamadas()
        {
            var requisicao = new Requisicao();
            var result = await Maat.For(requisicao)
                .Field(x => x.OrganisationId).ActiveParticipant(new DiretorioOpenFinance())
                .Field(x => x.Body).MatchesOpenFinanceSchema(new ValidadorJson(), "payments-v4/consents")
                .ValidateAsync(CancellationToken.None);
            Assert.True(result.IsSuccess);
            requisicao.OrganisationId = "org-2";
            requisicao.Body = "[]";
            var errors = (await Maat.For(requisicao)
                .Field(x => x.OrganisationId).ActiveParticipant(new DiretorioOpenFinance())
                .Field(x => x.Body).MatchesOpenFinanceSchema(new ValidadorJson(), "payments-v4/consents")
                .ValidateAsync(CancellationToken.None)).Errors;
            Assert.Equal(new[] { OpenFinanceErrorCodes.Participant, OpenFinanceErrorCodes.Schema }, errors.Select(error => error.Code));
        }
    }
}
