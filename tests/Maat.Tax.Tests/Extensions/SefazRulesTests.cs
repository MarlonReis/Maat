using System.Threading;
using System.Threading.Tasks;
using MaatLib.Tax.Sefaz;
using MaatLib.Tax.Tests.Sefaz;
using Xunit;

namespace MaatLib.Tax.Tests.Extensions
{
    /// <summary>Porta de cadastro de contribuintes escrita à mão: devolve a situação configurada e guarda a última consulta.</summary>
    internal sealed class RegistryQuery : ITaxpayerRegistryQuery
    {
        public Result<TaxpayerSituation> Situation { get; set; } = Result.Success(TaxpayerSituation.Enabled);

        public Task<Result<TaxpayerSituation>>? Pending { get; set; }

        public StateRegistration? Last { get; private set; }

        public CancellationToken Token { get; private set; }

        public int Calls { get; private set; }

        public Task<Result<TaxpayerSituation>> QueryAsync(StateRegistration registration, CancellationToken cancellationToken = default)
        {
            Calls++;
            Last = registration;
            Token = cancellationToken;
            return Pending ?? Task.FromResult(Situation);
        }
    }

    public class SefazRulesTests
    {
        [Fact]
        public void StateRegistration_IeDaUfDoOutroCampo_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("110.042.490.114", b => b.StateRegistration(x => x.Other), "sp");
            Check.Valid<string?>(null, b => b.StateRegistration(x => x.Other), "SP");
            Check.Valid<string?>("123", b => b.StateRegistration(x => x.Other), null!);
            Check.InvalidWithOther<string?>("110042490114", b => b.StateRegistration(x => x.Other), StateRegistrationErrorCodes.Invalid, "XX");
            Check.Overloads<string?>(
                "110042490115",
                StateRegistrationErrorCodes.Invalid,
                "O campo Value deve ser uma Inscrição Estadual válida para a UF SP.",
                (b, m, c) => b.StateRegistration(x => x.Other, m, c),
                (b, m, c) => b.StateRegistration(x => x.Other, m, c),
                "SP");
            Check.ThrowsNull("state", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).StateRegistration(null!));
            Check.ThrowsNull("state", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).StateRegistration(null!, _ => "m"));
        }

        [Fact]
        public void StateRegistration_ValidadoresProprios_UsaAEstrategiaDoErp()
        {
            var validators = StateRegistrationValidators.Default.With(new FixedValidator("SP"));

            Check.Valid<string?>("123", b => b.StateRegistration(x => x.Other, validators), "SP");
            Check.Overloads<string?>(
                "110042490114",
                StateRegistrationErrorCodes.Invalid,
                "O campo Value deve ser uma Inscrição Estadual válida para a UF SP.",
                (b, m, c) => b.StateRegistration(x => x.Other, validators, m, c),
                (b, m, c) => b.StateRegistration(x => x.Other, validators, m, c),
                "SP");
            Check.ThrowsNull("validators", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).StateRegistration(x => x.Other, (StateRegistrationValidators)null!));
            Check.ThrowsNull("validators", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).StateRegistration(x => x.Other, null!, _ => "m"));
            Check.ThrowsNull("state", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).StateRegistration(null!, validators));
        }

        [Fact]
        public void StateRegistrationOrExempt_IsentoOuIeValida_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("ISENTO", b => b.StateRegistrationOrExempt(x => x.Other), "SP");
            Check.Valid<string?>(" isento ", b => b.StateRegistrationOrExempt(x => x.Other), "SP");
            Check.Valid<string?>("110042490114", b => b.StateRegistrationOrExempt(x => x.Other), "SP");
            Check.Valid<string?>("123", b => b.StateRegistrationOrExempt(x => x.Other), null!);
            Check.Overloads<string?>(
                "123",
                StateRegistrationErrorCodes.Invalid,
                "O campo Value deve ser uma Inscrição Estadual válida para a UF SP ou ISENTO.",
                (b, m, c) => b.StateRegistrationOrExempt(x => x.Other, m, c),
                (b, m, c) => b.StateRegistrationOrExempt(x => x.Other, m, c),
                "SP");
            Check.ThrowsNull("state", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).StateRegistrationOrExempt(null!));
            Check.ThrowsNull("state", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).StateRegistrationOrExempt(null!, _ => "m"));
        }

        [Theory]
        [InlineData(TaxpayerIndicator.Contributor, "110042490114", true)]
        [InlineData(TaxpayerIndicator.Contributor, "", false)]
        [InlineData(TaxpayerIndicator.Contributor, "   ", false)]
        [InlineData(TaxpayerIndicator.Contributor, null, false)]
        [InlineData(TaxpayerIndicator.Contributor, "isento", false)]
        [InlineData(TaxpayerIndicator.ExemptContributor, "", true)]
        [InlineData(TaxpayerIndicator.ExemptContributor, null, true)]
        [InlineData(TaxpayerIndicator.ExemptContributor, "ISENTO", true)]
        [InlineData(TaxpayerIndicator.ExemptContributor, "110042490114", false)]
        [InlineData(TaxpayerIndicator.NonContributor, "110042490114", true)]
        [InlineData(TaxpayerIndicator.NonContributor, "", true)]
        public void MatchesStateRegistration_IndicadorEIe_ConfereOIndIEDest(TaxpayerIndicator indicator, string? registration, bool valid)
        {
            Assert.Equal(valid, Check.Run(indicator, b => b.MatchesStateRegistration(_ => registration)).IsSuccess);
            Assert.Equal(valid, Check.Run<TaxpayerIndicator?>(indicator, b => b.MatchesStateRegistration(_ => registration)).IsSuccess);
        }

        [Fact]
        public void MatchesStateRegistration_Sobrecargas_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value não é compatível com a Inscrição Estadual informada (Ana): o contribuinte (1) exige a IE e o contribuinte isento (2) não a informa.";
            Check.Valid<TaxpayerIndicator?>(null, b => b.MatchesStateRegistration(_ => "x"));
            Check.Overloads(TaxpayerIndicator.ExemptContributor, StateRegistrationErrorCodes.Indicator, message, (b, m, c) => b.MatchesStateRegistration(x => x.Name, m, c), (b, m, c) => b.MatchesStateRegistration(x => x.Name, m, c));
            Check.Overloads<TaxpayerIndicator?>(TaxpayerIndicator.ExemptContributor, StateRegistrationErrorCodes.Indicator, message, (b, m, c) => b.MatchesStateRegistration(x => x.Name, m, c), (b, m, c) => b.MatchesStateRegistration(x => x.Name, m, c));
            Check.ThrowsNull("registration", () => Maat.For(new Box<TaxpayerIndicator>(TaxpayerIndicator.Contributor)).Field(x => x.Value).MatchesStateRegistration(null!));
            Check.ThrowsNull("registration", () => Maat.For(new Box<TaxpayerIndicator?>(null)).Field(x => x.Value).MatchesStateRegistration(null!, _ => "m"));
        }

        [Fact]
        public void IcmsCst_CodigoDaTabelaB_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("00", b => b.IcmsCst());
            Check.Valid<string?>(null, b => b.IcmsCst());
            Check.Overloads<string?>("99", CstErrorCodes.Icms, "O campo Value deve ser um código de tributação do ICMS válido (Tabela B).", (b, m, c) => b.IcmsCst(m, c), (b, m, c) => b.IcmsCst(m, c));
        }

        [Fact]
        public void Csosn_CodigoDoSimples_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("101", b => b.Csosn());
            Check.Valid<string?>(null, b => b.Csosn());
            Check.Overloads<string?>("104", CsosnErrorCodes.Invalid, "O campo Value deve ser um CSOSN válido.", (b, m, c) => b.Csosn(m, c), (b, m, c) => b.Csosn(m, c));
        }

        [Fact]
        public void IcmsOrigin_ZeroAOito_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value deve ser uma origem da mercadoria de 0 a 8.";
            Check.Valid(0, b => b.IcmsOrigin());
            Check.Valid(8, b => b.IcmsOrigin());
            Check.Valid<int?>(5, b => b.IcmsOrigin());
            Check.Valid<int?>(null, b => b.IcmsOrigin());
            Check.Invalid(-1, b => b.IcmsOrigin(), CstErrorCodes.Origin);
            Check.Overloads(9, CstErrorCodes.Origin, message, (b, m, c) => b.IcmsOrigin(m, c), (b, m, c) => b.IcmsOrigin(m, c));
            Check.Overloads<int?>(-1, CstErrorCodes.Origin, message, (b, m, c) => b.IcmsOrigin(m, c), (b, m, c) => b.IcmsOrigin(m, c));
        }

        [Theory]
        [InlineData(TaxRegimeCode.SimplesNacional, "101", true)]
        [InlineData(TaxRegimeCode.SimplesNacional, "00", false)]
        [InlineData(TaxRegimeCode.Mei, "102", true)]
        [InlineData(TaxRegimeCode.Mei, "00", false)]
        [InlineData(TaxRegimeCode.SimplesNacionalExcess, "00", true)]
        [InlineData(TaxRegimeCode.SimplesNacionalExcess, "101", false)]
        [InlineData(TaxRegimeCode.Normal, "10", true)]
        [InlineData(TaxRegimeCode.Normal, "101", false)]
        [InlineData(null, "XYZ", true)]
        [InlineData(TaxRegimeCode.Normal, null, true)]
        public void MatchesTaxRegime_CrtECodigo_ExigeCsosnOuCst(TaxRegimeCode? crt, string? value, bool valid) =>
            Assert.Equal(valid, Check.Run(value, b => b.MatchesTaxRegime(_ => crt)).IsSuccess);

        [Fact]
        public void MatchesTaxRegime_Sobrecargas_ValidaCodigoMensagemECampo()
        {
            Check.Overloads<string?>(
                "00",
                CstErrorCodes.Regime,
                "O campo Value deve ser um CSOSN quando o CRT é 1 ou 4 e um CST do ICMS quando o CRT é 2 ou 3 (CRT 1).",
                (b, m, c) => b.MatchesTaxRegime(_ => TaxRegimeCode.SimplesNacional, m, c),
                (b, m, c) => b.MatchesTaxRegime(_ => TaxRegimeCode.SimplesNacional, m, c));
            Check.ThrowsNull("crt", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).MatchesTaxRegime(null!));
            Check.ThrowsNull("crt", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).MatchesTaxRegime(null!, _ => "m"));
        }

        [Fact]
        public void InterstateIcmsRate_AliquotaDaOperacao_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value deve ser a alíquota interestadual da operação (7%).";
            Check.Valid(7m, b => b.InterstateIcmsRate(_ => "SP", _ => "BA", _ => IcmsOrigin.National));
            Check.Valid(4m, b => b.InterstateIcmsRate(_ => "SP", _ => "BA", _ => IcmsOrigin.ForeignDirectImport));
            Check.Valid(12m, b => b.InterstateIcmsRate(_ => "SP", _ => "BA", _ => null));
            Check.Valid(12m, b => b.InterstateIcmsRate(_ => "SP", _ => "SP", _ => IcmsOrigin.National));
            Check.Valid<decimal?>(null, b => b.InterstateIcmsRate(_ => "SP", _ => "BA", _ => IcmsOrigin.National));
            Check.Valid<decimal?>(7m, b => b.InterstateIcmsRate(_ => "SP", _ => "BA", _ => IcmsOrigin.National));
            Check.Overloads(12m, IcmsErrorCodes.InterstateRate, message, (b, m, c) => b.InterstateIcmsRate(_ => "SP", _ => "BA", _ => IcmsOrigin.National, m, c), (b, m, c) => b.InterstateIcmsRate(_ => "SP", _ => "BA", _ => IcmsOrigin.National, m, c));
            Check.Overloads<decimal?>(4m, IcmsErrorCodes.InterstateRate, message, (b, m, c) => b.InterstateIcmsRate(_ => "SP", _ => "BA", _ => IcmsOrigin.National, m, c), (b, m, c) => b.InterstateIcmsRate(_ => "SP", _ => "BA", _ => IcmsOrigin.National, m, c));
            var builder = Maat.For(new Box<decimal>(1m)).Field(x => x.Value);
            Check.ThrowsNull("origin", () => builder.InterstateIcmsRate(null!, _ => "BA", _ => IcmsOrigin.National));
            Check.ThrowsNull("destination", () => builder.InterstateIcmsRate(_ => "SP", null!, _ => IcmsOrigin.National));
            Check.ThrowsNull("productOrigin", () => builder.InterstateIcmsRate(_ => "SP", _ => "BA", null!));
        }

        [Fact]
        public void TaxBenefitCode_CodigoDaUf_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("SP123456", b => b.TaxBenefitCode(x => x.Other), "sp");
            Check.Valid<string?>(null, b => b.TaxBenefitCode(x => x.Other), "SP");
            Check.Valid<string?>("1", b => b.TaxBenefitCode(x => x.Other), null!);
            Check.InvalidWithOther<string?>("SP1", b => b.TaxBenefitCode(x => x.Other), IcmsErrorCodes.BenefitCode, "SP");
            Check.Overloads<string?>(
                "SP123456",
                IcmsErrorCodes.BenefitCode,
                "O campo Value deve ser um código de benefício fiscal (cBenef) da UF RJ.",
                (b, m, c) => b.TaxBenefitCode(x => x.Other, m, c),
                (b, m, c) => b.TaxBenefitCode(x => x.Other, m, c),
                "RJ");
            Check.ThrowsNull("state", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).TaxBenefitCode(null!));
            Check.ThrowsNull("state", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).TaxBenefitCode(null!, _ => "m"));
        }

        [Fact]
        public async Task EnabledTaxpayer_ConsultaPelaPorta_AcusaIeNaoHabilitada()
        {
            var query = new RegistryQuery();
            using var source = new CancellationTokenSource();

            Assert.True((await Check.RunAsync<string?>("110.042.490.114", b => b.EnabledTaxpayer(query, x => x.Other), "sp", source.Token)).IsSuccess);
            Assert.Equal("110042490114", query.Last!.Value);
            Assert.Equal("SP", query.Last.State);
            Assert.Equal(source.Token, query.Token);
            Assert.True((await Check.RunAsync<string?>(null, b => b.EnabledTaxpayer(query, x => x.Other), "SP")).IsSuccess);
            Assert.True((await Check.RunAsync<string?>("110042490115", b => b.EnabledTaxpayer(query, x => x.Other), "SP")).IsSuccess);
            Assert.Equal(1, query.Calls);

            query.Situation = Result.Success(TaxpayerSituation.NotEnabled);
            await Check.OverloadsAsync<string?>(
                "110042490114",
                StateRegistrationErrorCodes.NotEnabled,
                "O campo Value deve ser uma Inscrição Estadual habilitada no cadastro de contribuintes da SEFAZ.",
                (b, m, c) => b.EnabledTaxpayer(query, x => x.Other, m, c),
                (b, m, c) => b.EnabledTaxpayer(query, x => x.Other, m, c),
                "SP");

            query.Situation = Result.Failure<TaxpayerSituation>("TEST.DOWN", "Fora do ar.");
            Assert.Equal(StateRegistrationErrorCodes.NotEnabled, Assert.Single((await Check.RunAsync<string?>("110042490114", b => b.EnabledTaxpayer(query, x => x.Other), "SP")).Errors).Code);

            var builder = Maat.For(new Box<string?>("1")).Field(x => x.Value);
            Check.ThrowsNull("query", () => builder.EnabledTaxpayer(null!, x => x.Other));
            Check.ThrowsNull("query", () => builder.EnabledTaxpayer(null!, x => x.Other, _ => "m"));
            Check.ThrowsNull("state", () => builder.EnabledTaxpayer(query, null!));
        }

        [Fact]
        public async Task EnabledTaxpayer_ContextoDeSincronizacao_NaoCapturado()
        {
            var pending = new TaskCompletionSource<Result<TaxpayerSituation>>();
            var query = new RegistryQuery { Pending = pending.Task };
            var context = new CountingContext();
            var previous = SynchronizationContext.Current;
            Task<Result<Box<string?>>> validation;
            SynchronizationContext.SetSynchronizationContext(context);
            try
            {
                validation = Maat.For(new Box<string?>("110042490114", "SP")).Field(x => x.Value).EnabledTaxpayer(query, x => x.Other).ValidateAsync();
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(previous);
            }

            await Task.Run(() => pending.SetResult(Result.Success(TaxpayerSituation.Enabled)));
            Assert.True((await validation).IsSuccess);
            Assert.Equal(0, context.Posts);
        }
    }
}
