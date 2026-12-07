using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Finance.OpenFinance;
using Xunit;

namespace MaatLib.Finance.Tests.Extensions
{
    public class OpenFinanceRulesTests
    {
        private static readonly DateTime Created = new DateTime(2026, 1, 15, 10, 0, 0);

        [Fact]
        public void ConsentExpiration_Data_ValidaCodigoMensagemECampo()
        {
            Check.Valid<DateTime?>(Created.AddMonths(12), b => b.ConsentExpiration(_ => Created));
            Check.Valid<DateTime?>(null, b => b.ConsentExpiration(_ => Created));
            Check.Invalid<DateTime?>(Created, b => b.ConsentExpiration(_ => Created), OpenFinanceErrorCodes.ConsentExpiration);
            Check.Overloads<DateTime?>(
                Created.AddMonths(12).AddSeconds(1),
                OpenFinanceErrorCodes.ConsentExpiration,
                "O campo Value deve ser depois da criação do consentimento e em até 12 meses.",
                (b, m, c) => b.ConsentExpiration(_ => Created, m, c),
                (b, m, c) => b.ConsentExpiration(_ => Created, m, c));
            Check.ThrowsNull("createdAt", () => Maat.For(new Box<DateTime?>(null)).Field(x => x.Value).ConsentExpiration(null!));
            Check.ThrowsNull("createdAt", () => Maat.For(new Box<DateTime?>(null)).Field(x => x.Value).ConsentExpiration(null!, _ => "m"));
        }

        [Fact]
        public void ConsentStatus_Codigo_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("AUTHORISED", b => b.ConsentStatus());
            Check.Valid<string?>(null, b => b.ConsentStatus());
            Check.Overloads<string?>("PENDING", OpenFinanceErrorCodes.ConsentStatus, "O campo Value deve ser AWAITING_AUTHORISATION, AUTHORISED, REJECTED ou CONSUMED.", (b, m, c) => b.ConsentStatus(m, c), (b, m, c) => b.ConsentStatus(m, c));
        }

        [Fact]
        public void ConsentTransition_Situacao_ValidaCodigoMensagemECampo()
        {
            Check.Valid(ConsentStatus.Authorised, b => b.ConsentTransition(x => x.Other), ConsentStatus.AwaitingAuthorisation);
            Check.Overloads(
                ConsentStatus.Consumed,
                OpenFinanceErrorCodes.ConsentTransition,
                "O campo Value não é uma transição permitida a partir de AwaitingAuthorisation.",
                (b, m, c) => b.ConsentTransition(x => x.Other, m, c),
                (b, m, c) => b.ConsentTransition(x => x.Other, m, c),
                ConsentStatus.AwaitingAuthorisation);
            Check.ThrowsNull("previous", () => Maat.For(new Box<ConsentStatus>(ConsentStatus.Authorised)).Field(x => x.Value).ConsentTransition(null!));
            Check.ThrowsNull("previous", () => Maat.For(new Box<ConsentStatus>(ConsentStatus.Authorised)).Field(x => x.Value).ConsentTransition(null!, _ => "m"));
        }

        [Fact]
        public void ConsentPermissions_Lista_ValidaCodigoMensagemECampo()
        {
            Check.Valid<IEnumerable<string>?>(new[] { "RESOURCES_READ", "ACCOUNTS_READ" }, b => b.ConsentPermissions());
            Check.Valid<IEnumerable<string>?>(null, b => b.ConsentPermissions());
            Check.Overloads<IEnumerable<string>?>(
                new[] { "ACCOUNTS_READ" },
                OpenFinanceErrorCodes.ConsentPermissions,
                "O campo Value deve ter permissões conhecidas, sem repetição e com RESOURCES_READ.",
                (b, m, c) => b.ConsentPermissions(m, c),
                (b, m, c) => b.ConsentPermissions(m, c));
        }

        [Fact]
        public void FapiSigningAlgorithm_Algoritmo_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("PS256", b => b.FapiSigningAlgorithm());
            Check.Valid<string?>(null, b => b.FapiSigningAlgorithm());
            Check.Overloads<string?>("RS256", OpenFinanceErrorCodes.SigningAlgorithm, "O campo Value deve ser PS256.", (b, m, c) => b.FapiSigningAlgorithm(m, c), (b, m, c) => b.FapiSigningAlgorithm(m, c));
        }

        [Fact]
        public void FapiTlsVersion_Versao_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("TLSv1.3", b => b.FapiTlsVersion());
            Check.Valid<string?>(null, b => b.FapiTlsVersion());
            Check.Overloads<string?>("1.1", OpenFinanceErrorCodes.TlsVersion, "O campo Value deve ser TLS 1.2 ou 1.3.", (b, m, c) => b.FapiTlsVersion(m, c), (b, m, c) => b.FapiTlsVersion(m, c));
        }

        [Fact]
        public void CertificateBound_Impressao_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("abc", b => b.CertificateBound(x => x.Other), "abc");
            Check.Valid<string?>(null, b => b.CertificateBound(x => x.Other), "abc");
            Check.Overloads<string?>(
                "abc",
                OpenFinanceErrorCodes.CertificateBinding,
                "O campo Value deve ser a impressão digital do certificado do cliente.",
                (b, m, c) => b.CertificateBound(x => x.Other, m, c),
                (b, m, c) => b.CertificateBound(x => x.Other, m, c),
                "abd");
            Check.ThrowsNull("certificateThumbprint", () => Text().CertificateBound(null!));
            Check.ThrowsNull("certificateThumbprint", () => Text().CertificateBound(null!, _ => "m"));
        }

        [Fact]
        public void ValidPaymentInitiation_Pagamento_ValidaCodigoMensagemECampo()
        {
            Check.Valid<PaymentInitiation?>(new PaymentInitiation(LocalInstrument.Manual), b => b.ValidPaymentInitiation());
            Check.Valid<PaymentInitiation?>(null, b => b.ValidPaymentInitiation());
            Check.Overloads<PaymentInitiation?>(
                new PaymentInitiation(LocalInstrument.Dict),
                OpenFinanceErrorCodes.Payment,
                "O campo Value tem uma iniciação de pagamento inválida.",
                (b, m, c) => b.ValidPaymentInitiation(m, c),
                (b, m, c) => b.ValidPaymentInitiation(m, c));
        }

        [Fact]
        public async Task ActiveParticipant_Diretorio_ValidaCodigoMensagemECampo()
        {
            var directory = new FakeDirectory(Result.Success(false));
            await Check.OverloadsAsync<string?>(
                "org-1",
                OpenFinanceErrorCodes.Participant,
                "O campo Value deve ser uma organização ativa no diretório do Open Finance.",
                (b, m, c) => b.ActiveParticipant(directory, m, c),
                (b, m, c) => b.ActiveParticipant(directory, m, c));
            Check.ThrowsNull("directory", () => Text().ActiveParticipant(null!));
            Check.ThrowsNull("directory", () => Text().ActiveParticipant(null!, _ => "m"));
        }

        [Fact]
        public async Task ActiveParticipant_AtivoFalhaOuNulo_TrataCadaCaso()
        {
            var active = new FakeDirectory(Result.Success(true));
            using (var source = new CancellationTokenSource())
            {
                Assert.True((await Check.RunAsync<string?>("org-1", b => b.ActiveParticipant(active), token: source.Token)).IsSuccess);
                Assert.Equal("org-1", active.Last);
                Assert.Equal(source.Token, active.Token);
            }

            var failing = new FakeDirectory(Result.Failure<bool>("TEST.DOWN", "fora do ar"));
            Assert.Equal(OpenFinanceErrorCodes.Participant, Assert.Single((await Check.RunAsync<string?>("org-1", b => b.ActiveParticipant(failing))).Errors).Code);

            var unused = new FakeDirectory(Result.Success(false));
            Assert.True((await Check.RunAsync<string?>(null, b => b.ActiveParticipant(unused))).IsSuccess);
            Assert.Null(unused.Last);
        }

        [Fact]
        public async Task ActiveParticipant_ContextoDeSincronizacao_NaoCapturado()
        {
            var pending = new TaskCompletionSource<Result<bool>>();
            var directory = new FakeDirectory(Result.Success(false)) { Pending = pending.Task };
            var context = new CountingContext();
            var previous = SynchronizationContext.Current;
            Task<Result<Box<string?>>> validation;
            SynchronizationContext.SetSynchronizationContext(context);
            try
            {
                validation = Text("org-1").ActiveParticipant(directory).ValidateAsync();
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(previous);
            }

            await Task.Run(() => pending.SetResult(Result.Success(true)));
            Assert.True((await validation).IsSuccess);
            Assert.Equal(0, context.Posts);
        }

        [Fact]
        public async Task MatchesOpenFinanceSchema_Esquema_ValidaCodigoMensagemECampo()
        {
            var validator = new FakeSchemaValidator(Result.Success(false));
            await Check.OverloadsAsync<string?>(
                "{}",
                OpenFinanceErrorCodes.Schema,
                "O campo Value deve seguir o esquema da especificação do Open Finance.",
                (b, m, c) => b.MatchesOpenFinanceSchema(validator, "consents-v3", m, c),
                (b, m, c) => b.MatchesOpenFinanceSchema(validator, "consents-v3", m, c));
            Check.ThrowsNull("validator", () => Text().MatchesOpenFinanceSchema(null!, "s"));
            Check.ThrowsNull("schemaId", () => Text().MatchesOpenFinanceSchema(validator, null!));
            Check.ThrowsNull("validator", () => Text().MatchesOpenFinanceSchema(null!, "s", _ => "m"));
        }

        [Fact]
        public async Task MatchesOpenFinanceSchema_ValidoFalhaOuNulo_TrataCadaCaso()
        {
            var valid = new FakeSchemaValidator(Result.Success(true));
            using (var source = new CancellationTokenSource())
            {
                Assert.True((await Check.RunAsync<string?>("{\"a\":1}", b => b.MatchesOpenFinanceSchema(valid, "consents-v3"), token: source.Token)).IsSuccess);
                Assert.Equal("{\"a\":1}", valid.LastJson);
                Assert.Equal("consents-v3", valid.LastSchema);
                Assert.Equal(source.Token, valid.Token);
            }

            var failing = new FakeSchemaValidator(Result.Failure<bool>("TEST.DOWN", "fora do ar"));
            Assert.Equal(OpenFinanceErrorCodes.Schema, Assert.Single((await Check.RunAsync<string?>("{}", b => b.MatchesOpenFinanceSchema(failing, "s"))).Errors).Code);

            var unused = new FakeSchemaValidator(Result.Success(false));
            Assert.True((await Check.RunAsync<string?>(null, b => b.MatchesOpenFinanceSchema(unused, "s"))).IsSuccess);
            Assert.Null(unused.LastJson);
        }

        [Fact]
        public async Task MatchesOpenFinanceSchema_ContextoDeSincronizacao_NaoCapturado()
        {
            var pending = new TaskCompletionSource<Result<bool>>();
            var validator = new FakeSchemaValidator(Result.Success(false)) { Pending = pending.Task };
            var context = new CountingContext();
            var previous = SynchronizationContext.Current;
            Task<Result<Box<string?>>> validation;
            SynchronizationContext.SetSynchronizationContext(context);
            try
            {
                validation = Text("{}").MatchesOpenFinanceSchema(validator, "s").ValidateAsync();
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(previous);
            }

            await Task.Run(() => pending.SetResult(Result.Success(true)));
            Assert.True((await validation).IsSuccess);
            Assert.Equal(0, context.Posts);
        }

        private static IRuleBuilder<Box<string?>, string?> Text(string? value = null) => Maat.For(new Box<string?>(value)).Field(x => x.Value);

        private sealed class FakeDirectory : IParticipantDirectory
        {
            private readonly Result<bool> answer;

            public FakeDirectory(Result<bool> answer) => this.answer = answer;

            public Task<Result<bool>>? Pending { get; set; }

            public string? Last { get; private set; }

            public CancellationToken Token { get; private set; }

            public Task<Result<bool>> IsActiveAsync(string organisationId, CancellationToken cancellationToken = default)
            {
                Last = organisationId;
                Token = cancellationToken;
                return Pending ?? Task.FromResult(answer);
            }
        }

        private sealed class FakeSchemaValidator : IJsonSchemaValidator
        {
            private readonly Result<bool> answer;

            public FakeSchemaValidator(Result<bool> answer) => this.answer = answer;

            public Task<Result<bool>>? Pending { get; set; }

            public string? LastJson { get; private set; }

            public string? LastSchema { get; private set; }

            public CancellationToken Token { get; private set; }

            public Task<Result<bool>> IsValidAsync(string json, string schemaId, CancellationToken cancellationToken = default)
            {
                LastJson = json;
                LastSchema = schemaId;
                Token = cancellationToken;
                return Pending ?? Task.FromResult(answer);
            }
        }
    }
}
