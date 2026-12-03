using System;
using System.Linq;
using MaatLib.Tables;
using MaatLib.Tax.Confaz;
using MaatLib.Tax.ReceitaFederal;
using MaatLib.Tax.Sefaz;
using MaatLib.Tax.SimplesNacional;
using MaatLib.Tax.TaxReform;
using MaatLib.Tax.Pgfn;
using Xunit;

namespace MaatLib.Tax.Tests.Documentation
{
    /// <summary>Item de NF-e do primeiro exemplo do README.</summary>
    public sealed class NfeItem
    {
        public string EmitterState { get; set; } = "SP";

        public string RecipientState { get; set; } = "BA";

        public string? RecipientIe { get; set; }

        public TaxpayerIndicator Indicator { get; set; }

        public TaxRegimeCode Crt { get; set; }

        public string? Cfop { get; set; }

        public string? Ncm { get; set; }

        public string? Cest { get; set; }

        public string? IcmsCode { get; set; }

        public IcmsOrigin Origin { get; set; }

        public decimal InterstateRate { get; set; }

        public string? Fci { get; set; }

        public string? IbsCbsCst { get; set; }

        public string? ClassTrib { get; set; }

        public decimal CbsRate { get; set; }

        public DateTime IssueDate { get; set; }

        public Result<NfeItem> Validate() =>
            Maat.For(this)
                .Field(x => x.RecipientIe).StateRegistrationOrExempt(x => x.RecipientState)
                .Field(x => x.Indicator).MatchesStateRegistration(x => x.RecipientIe)
                .Field(x => x.Cfop).Required().Cfop().CompatibleWithDestination(x => x.EmitterState, x => x.RecipientState)
                .Field(x => x.Ncm).Required().Ncm()
                .Field(x => x.Cest).Cest().MatchesNcm(x => x.Ncm)
                .Field(x => x.IcmsCode).Required().MatchesTaxRegime(x => x.Crt)
                .Field(x => x.InterstateRate).InterstateIcmsRate(x => x.EmitterState, x => x.RecipientState, x => x.Origin)
                .Field(x => x.Fci).ImportContentSheet().RequiredForOrigin(x => x.Origin)
                .Field(x => x.IbsCbsCst).IbsCbsCst()
                .Field(x => x.ClassTrib).ClassTrib().MatchesCst(x => x.IbsCbsCst).AllowedInDocument(55)
                .Field(x => x.CbsRate).LegalRate(TaxReformTribute.Cbs, x => x.IssueDate)
                .Validate();
    }

    /// <summary>Estratégia própria de SP do exemplo de personalização do README.</summary>
    public sealed class CustomSpRule : StateRegistrationValidator
    {
        public CustomSpRule()
            : base("SP", new[] { 12 })
        {
        }

        protected override bool HasValidCheckDigits(string value) => true;

        protected override string MaskFor(string value) => "000.000.000.000";
    }

    public class ReadmeExamplesTests
    {
        private static NfeItem ValidItem() => new NfeItem
        {
            RecipientIe = "ISENTO",
            Indicator = TaxpayerIndicator.ExemptContributor,
            Crt = TaxRegimeCode.Normal,
            Cfop = "6.102",
            Ncm = "3815.12.10",
            Cest = "01.001.00",
            IcmsCode = "00",
            Origin = IcmsOrigin.National,
            InterstateRate = 7m,
            IbsCbsCst = "000",
            ClassTrib = "000001",
            CbsRate = 0.9m,
            IssueDate = new DateTime(2026, 12, 3),
        };

        [Fact]
        public void PrimeiroUso_ItemCorreto_Valida() => Assert.True(ValidItem().Validate().IsSuccess);

        [Fact]
        public void PrimeiroUso_CfopInterno_AcusaODestino()
        {
            var item = ValidItem();
            item.Cfop = "5102";

            var error = Assert.Single(item.Validate().Errors);
            Assert.Equal("Cfop: [MAAT.CFOP.DESTINATION] O campo Cfop deve ser um CFOP compatível com o destino da operação (interestadual).", $"{error.Field}: [{error.Code}] {error.Message}");
        }

        [Fact]
        public void PrimeiroUso_VariosErros_ListaTodos()
        {
            var item = ValidItem();
            item.Indicator = TaxpayerIndicator.Contributor;
            item.IcmsCode = "101";
            item.InterstateRate = 12m;
            item.Origin = IcmsOrigin.NationalImportContentAbove40;
            item.ClassTrib = "011001";
            item.CbsRate = 1m;

            var codes = item.Validate().Errors.Select(e => e.Code).ToList();
            Assert.Equal(
                new[]
                {
                    StateRegistrationErrorCodes.Indicator, CstErrorCodes.Regime, IcmsErrorCodes.InterstateRate, IcmsErrorCodes.ImportContentSheetRequired,
                    IbsCbsErrorCodes.ClassTribMismatch, IbsCbsErrorCodes.Rate,
                },
                codes);
        }

        [Fact]
        public void ObjetosDeValor_ExemplosDaSecao5_DevolvemOsValoresDoReadme()
        {
            Assert.Equal("110.042.490.114", StateRegistration.Create("110.042.490.114", "SP").Value.Format());
            Assert.True(StateRegistration.Create("P-01100424.3/002", "SP").IsSuccess);
            Assert.True(StateRegistration.IsExempt("isento"));

            var cfop = Cfop.Create("6.102").Value;
            Assert.Equal(OperationDirection.Exit, cfop.Direction);
            Assert.Equal(OperationScope.Interstate, cfop.Scope);
            Assert.Equal(15m, Ncm.Create("8471.30.12").Value.IpiRate);
            Assert.True(Cest.Create("01.001.00").Value.MatchesNcm("38151210"));
            Assert.Equal(60m, ClassTrib.Create("011001").Value.ReductionFor(TaxReformTribute.Cbs));

            Assert.Equal(7m, IcmsRates.Interstate("SP", "BA", IcmsOrigin.National).Value);
            Assert.Equal(20.5m, new IcmsRates().Internal("AL", new DateTime(2026, 5, 1)).Value.Rate);
            Assert.Equal(73.17m, Difal.Compute(1000m, 12m, 18m, DifalBase.DoubleBase).Value);
            Assert.Equal(50.24m, SubstitutionTax.AdjustedMva(40m, 12m, 18m).Value);

            Assert.Equal(0m, new IncomeTaxCalculator().Monthly(5000m, 607.20m, new DateTime(2026, 1, 5)).Value.Tax);

            var simples = new SimplesNacionalCalculator();
            Assert.Equal(9.972m, simples.EffectiveRate(SimplesNacionalAnnex.III, 500000m, new DateTime(2026, 11, 1)).Value);
            Assert.Equal(SimplesNacionalAnnex.III, simples.AnnexByFactorR(280000m, 1000000m, new DateTime(2026, 11, 1)).Value);
            Assert.Equal(new DateTime(2026, 12, 21), simples.PgdasDeadline(new DateTime(2026, 11, 1)));

            Assert.Equal(200m, Installments.Ordinary(12000m, 60, DebtorProfile.Individual).Value);
            Assert.Equal(120, Installments.SettlementMaximum(DebtorProfile.Company, socialSecurity: false));

            Assert.Equal(3.6m, TaxReformRates.Compute(1000m, 0.9m, 60m).Value);
            Assert.Equal(14.4m, new TaxReformRates().TransitionRate(18m, new DateTime(2030, 1, 1)).Value);
        }

        [Fact]
        public void Tabelas_ProvedorProprioComFallback_UsaAsEmbutidas()
        {
            var provider = new FallbackTableProvider(new MapTableProvider().With("ncm", "codigo;ipi\n84713012;10"), TaxTables.EmbeddedProvider);
            var tables = new TaxTables(provider);

            Assert.Equal(10m, Ncm.Create("84713012", tables).Value.IpiRate);
            Assert.Equal(18m, new IcmsRates(tables).Internal("SP", new DateTime(2026, 6, 1)).Value.Rate);
        }

        [Fact]
        public void Personalizacao_EstrategiaPropriaDaUf_ValeNaRegraFluente()
        {
            var validators = StateRegistrationValidators.Default.With(new CustomSpRule());

            Assert.True(StateRegistration.Create("110042490115", "SP", validators).IsSuccess);
            Assert.True(Maat.For(new Box<string?>("110042490115", "SP")).Field(x => x.Value).StateRegistration(x => x.Other, validators).Validate().IsSuccess);
        }
    }
}
