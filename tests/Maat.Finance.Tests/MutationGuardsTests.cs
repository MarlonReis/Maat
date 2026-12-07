using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MaatLib.Finance.Bacen;
using MaatLib.Finance.Cmn;
using MaatLib.Finance.Febraban;
using MaatLib.Finance.Internal;
using MaatLib.Finance.OpenFinance;
using MaatLib.Finance.Pix;
using Xunit;

namespace MaatLib.Finance.Tests
{
    /// <summary>Casos de limite que separam o comportamento correto das variações próximas (mutantes).</summary>
    public class MutationGuardsTests
    {
        public static IEnumerable<object[]> KnownPermissions() => new[]
        {
            "ACCOUNTS_READ", "ACCOUNTS_BALANCES_READ", "ACCOUNTS_TRANSACTIONS_READ", "ACCOUNTS_OVERDRAFT_LIMITS_READ",
            "CREDIT_CARDS_ACCOUNTS_READ", "CREDIT_CARDS_ACCOUNTS_BILLS_READ", "CREDIT_CARDS_ACCOUNTS_BILLS_TRANSACTIONS_READ",
            "CREDIT_CARDS_ACCOUNTS_LIMITS_READ", "CREDIT_CARDS_ACCOUNTS_TRANSACTIONS_READ",
            "CUSTOMERS_PERSONAL_IDENTIFICATIONS_READ", "CUSTOMERS_PERSONAL_ADITTIONALINFO_READ",
            "CUSTOMERS_BUSINESS_IDENTIFICATIONS_READ", "CUSTOMERS_BUSINESS_ADITTIONALINFO_READ",
            "FINANCINGS_READ", "FINANCINGS_SCHEDULED_INSTALMENTS_READ", "FINANCINGS_PAYMENTS_READ", "FINANCINGS_WARRANTIES_READ",
            "INVOICE_FINANCINGS_READ", "INVOICE_FINANCINGS_SCHEDULED_INSTALMENTS_READ", "INVOICE_FINANCINGS_PAYMENTS_READ", "INVOICE_FINANCINGS_WARRANTIES_READ",
            "LOANS_READ", "LOANS_SCHEDULED_INSTALMENTS_READ", "LOANS_PAYMENTS_READ", "LOANS_WARRANTIES_READ",
            "UNARRANGED_ACCOUNTS_OVERDRAFT_READ", "UNARRANGED_ACCOUNTS_OVERDRAFT_SCHEDULED_INSTALMENTS_READ",
            "UNARRANGED_ACCOUNTS_OVERDRAFT_PAYMENTS_READ", "UNARRANGED_ACCOUNTS_OVERDRAFT_WARRANTIES_READ",
            "BANK_FIXED_INCOMES_READ", "CREDIT_FIXED_INCOMES_READ", "FUNDS_READ", "VARIABLE_INCOMES_READ", "TREASURE_TITLES_READ",
            "EXCHANGES_READ",
        }.Select(permission => new object[] { permission });

        [Theory]
        [MemberData(nameof(KnownPermissions))]
        public void ValidatePermissions_CadaPermissaoDoCatalogo_EhAceita(string permission)
        {
            Assert.True(ConsentRules.ValidatePermissions(new[] { ConsentRules.ResourcesRead, permission }).IsSuccess);
            Assert.True(ConsentRules.ValidatePermissions(new[] { ConsentRules.ResourcesRead, permission + "X" }).IsFailure);
        }

        [Fact]
        public void Layouts_Catalogo_DeclaraTodosOsRegistrosECampos()
        {
            Assert.Equal(
                "FEBRABAN 240 cobrança/240"
                + "|HeaderArquivo:FileHeader:8=0:Banco@1+3N,Lote@4+4N,TipoRegistro@8+1N"
                + "|HeaderLote:BatchHeader:8=1:Banco@1+3N,Lote@4+4N,TipoRegistro@8+1N"
                + "|SegmentoP:Detail:8=3,14=P:Banco@1+3N,Lote@4+4N,TipoRegistro@8+1N,SequencialLote@9+5N,Segmento@14+1A,CodigoMovimento@16+2N,NossoNumero@38+20A,Vencimento@78+8N,Valor@86+15N"
                + "|SegmentoQ:Detail:8=3,14=Q:Banco@1+3N,Lote@4+4N,TipoRegistro@8+1N,SequencialLote@9+5N,Segmento@14+1A,CodigoMovimento@16+2N,TipoInscricaoPagador@18+1N,InscricaoPagador@19+15N,NomePagador@34+40A"
                + "|SegmentoR:Detail:8=3,14=R:Banco@1+3N,Lote@4+4N,TipoRegistro@8+1N,SequencialLote@9+5N,Segmento@14+1A,CodigoMovimento@16+2N"
                + "|SegmentoT:Detail:8=3,14=T:Banco@1+3N,Lote@4+4N,TipoRegistro@8+1N,SequencialLote@9+5N,Segmento@14+1A,CodigoMovimento@16+2N,NossoNumero@38+20A,Vencimento@74+8N,Valor@82+15N"
                + "|SegmentoU:Detail:8=3,14=U:Banco@1+3N,Lote@4+4N,TipoRegistro@8+1N,SequencialLote@9+5N,Segmento@14+1A,CodigoMovimento@16+2N,ValorPago@78+15N,DataOcorrencia@138+8N"
                + "|TrailerLote:BatchTrailer:8=5:Banco@1+3N,Lote@4+4N,TipoRegistro@8+1N,QuantidadeRegistros@18+6N"
                + "|TrailerArquivo:FileTrailer:8=9:Banco@1+3N,Lote@4+4N,TipoRegistro@8+1N,QuantidadeLotes@18+6N,QuantidadeRegistros@24+6N",
                Describe(CnabLayouts.Febraban240));
            Assert.Equal(
                "CNAB 400/400"
                + "|Header:FileHeader:1=0:TipoRegistro@1+1N,Sequencial@395+6N"
                + "|Detalhe:Detail:1=1:TipoRegistro@1+1N,Sequencial@395+6N,Ocorrencia@109+2N"
                + "|Trailer:FileTrailer:1=9:TipoRegistro@1+1N,Sequencial@395+6N",
                Describe(CnabLayouts.Cnab400));
        }

        [Fact]
        public void Validate_SeletorParcial_NaoReconheceRegistro()
        {
            var line = ("3410001" + "3").PadRight(13, '0') + "X" + new string('0', 226);
            var errors = CnabReader.Validate(new StringReader(line), CnabLayouts.Febraban240).Errors;
            Assert.Equal(CnabErrorCodes.Record, errors[0].Code);
        }

        [Fact]
        public void FindOccurrence_TabelaPropria_ExpoeBancoCodigoEDescricao()
        {
            var tables = new FinanceTables(new MapTableProvider().With("cnab-ocorrencias", "banco;codigo;descricao\n000;06;Liquidação\n033;06;Liquidado"));
            var standard = tables.FindOccurrence("001", "06").Value;
            Assert.Equal("000", standard.BankCode);
            Assert.Equal("06", standard.Code);
            Assert.Equal("Liquidação", standard.Description);
            Assert.Equal("033", tables.FindOccurrence("033", "06").Value.BankCode);
            Assert.Equal("Liquidado", tables.FindOccurrence("033", "06").Value.Description);
        }

        [Theory]
        [InlineData("0001-9/00012345-5", true)]
        [InlineData("0001-9/00012345-5-5", false)]
        [InlineData("0001-9-9/00012345-5", false)]
        [InlineData("-9/00012345-5", false)]
        [InlineData("0001-/00012345-5", false)]
        [InlineData("0001-99/00012345-5", false)]
        [InlineData("0001-9/-5", false)]
        [InlineData("0001-9/00012345", false)]
        [InlineData("0001-9/00012345-", false)]
        public void BankAccount_HifensEDigitos_ConfereFormato(string text, bool expected) =>
            Assert.Equal(expected, BankAccount.IsValid("001", text));

        [Fact]
        public void CashFlow_Hash_CombinaDataEValor()
        {
            var flow = new CashFlow(new DateTime(2027, 1, 1), 1100m);
            Assert.Equal(new DateTime(2027, 1, 1).GetHashCode() ^ 1100m.GetHashCode(), flow.GetHashCode());
        }

        [Fact]
        public void Check_UmaParcelaInvalidaEntreValidas_DevolveErroDeFluxos()
        {
            var release = new DateTime(2026, 1, 1);
            Assert.Equal(BankErrorCodes.CetFlows, EffectiveCost.Check(10m, 1000m, release, new[] { new CashFlow(release.AddDays(365), 1100m), new CashFlow(release.AddDays(400), 0m) }).Errors[0].Code);
            Assert.Equal(BankErrorCodes.CetFlows, EffectiveCost.Check(10m, 1000m, release, new[] { new CashFlow(release.AddDays(365), 1100m), new CashFlow(release, 10m) }).Errors[0].Code);
        }

        [Fact]
        public void CollectionCode_IdentificadorSete_UsaModulo10()
        {
            var code = CollectionCode.Create("81710000001500123455555555555555555555555555").Value;
            Assert.True(code.UsesModulo10);
            Assert.Equal("817100000014500123455551555555555559555555555559", code.ToLine());
            Assert.True(CollectionCode.IsValid("817100000014500123455551555555555559555555555559"));
            Assert.Equal(
                "O dígito verificador do bloco da linha de arrecadação 817100000015500123455551555555555559555555555559 não confere.",
                CollectionCode.Create("817100000015500123455551555555555559555555555559").Errors[0].Message);
        }

        [Fact]
        public void ToDate_ReferenciaNoMeioDosCiclos_FicaComOPrimeiro()
        {
            var first = new DateTime(2000, 7, 3);
            Assert.Equal(first, DueDateFactor.ToDate(1000, first.AddDays(4500)).Value);
            Assert.Equal(new DateTime(2025, 2, 22), DueDateFactor.ToDate(1000, first.AddDays(4501)).Value);
        }

        [Fact]
        public void TxId_LetraZ_EhAceita()
        {
            Assert.True(TxId.IsValidStatic("PEDIDOZ"));
            Assert.True(TxId.IsValidStatic("pedidoz"));
            Assert.True(PixKey.IsValid("a@z.com"));
            Assert.True(PixKey.IsValid("a@zz.com.br"));
        }

        [Fact]
        public void Tlv_Limites_LeOuRecusa()
        {
            Assert.Equal(new[] { new KeyValuePair<string, string>("01", string.Empty) }, Tlv.Read("0100"));
            Assert.Null(Tlv.Read(string.Empty));
            Assert.Null(Tlv.Read("0102AB1"));
            Assert.Null(Tlv.Read("0102AB0105AB"));
            Assert.Null(Tlv.Read("0102AB01X5AB"));
        }

        [Fact]
        public void Validate_UmaDataDeDescontoDepoisDoVencimento_Recusa()
        {
            var due = new DateTime(2026, 5, 10);
            var terms = new DueChargeTerms(
                150m,
                due,
                discount: new ChargeComponent(DueChargeTerms.FixedModality, 10m),
                discountDates: new[] { new FixedDateDiscount(due.AddDays(-1), 10m), new FixedDateDiscount(due.AddDays(1), 5m) });
            Assert.True(terms.Validate().IsFailure);
        }

        private static string Describe(CnabLayout layout) =>
            layout.Name + "/" + layout.RecordLength + string.Concat(layout.Records.Select(record =>
                "|" + record.Name + ":" + record.Role + ":" + string.Join(",", record.Selectors.Select(selector => selector.Key + "=" + selector.Value))
                + ":" + string.Join(",", record.Fields.Select(field => field.Name + "@" + field.Start + "+" + field.Length + (field.Type == CnabFieldType.Numeric ? "N" : "A")))));
    }
}
