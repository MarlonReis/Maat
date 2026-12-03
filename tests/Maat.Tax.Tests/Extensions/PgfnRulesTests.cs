using System;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Tax.Pgfn;
using Xunit;

namespace MaatLib.Tax.Tests.Extensions
{
    /// <summary>Porta de certidões escrita à mão.</summary>
    internal sealed class ClearanceQuery : ITaxClearanceQuery
    {
        public Result<TaxClearanceCertificate> Certificate { get; set; } = TaxClearanceCertificate.Create(TaxClearanceKind.Negative, new DateTime(2026, 11, 1));

        public Task<Result<TaxClearanceCertificate>>? Pending { get; set; }

        public string? Last { get; private set; }

        public CancellationToken Token { get; private set; }

        public int Calls { get; private set; }

        public Task<Result<TaxClearanceCertificate>> QueryAsync(string document, CancellationToken cancellationToken = default)
        {
            Calls++;
            Last = document;
            Token = cancellationToken;
            return Pending ?? Task.FromResult(Certificate);
        }
    }

    /// <summary>Porta de dívida ativa escrita à mão.</summary>
    internal sealed class DebtQuery : IEnrolledDebtQuery
    {
        public Result<EnrolledDebtSituation> Situation { get; set; } = Result.Success(new EnrolledDebtSituation(false, false));

        public Task<Result<EnrolledDebtSituation>>? Pending { get; set; }

        public string? Last { get; private set; }

        public CancellationToken Token { get; private set; }

        public int Calls { get; private set; }

        public Task<Result<EnrolledDebtSituation>> QueryAsync(string document, CancellationToken cancellationToken = default)
        {
            Calls++;
            Last = document;
            Token = cancellationToken;
            return Pending ?? Task.FromResult(Situation);
        }
    }

    public class PgfnRulesTests
    {
        private static readonly FixedClock Today = new FixedClock(new DateTime(2026, 12, 3));

        [Fact]
        public void DebtInscriptionNumber_Numero_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("80 6 24 123456-78", b => b.DebtInscriptionNumber());
            Check.Valid<string?>(null, b => b.DebtInscriptionNumber());
            Check.Overloads<string?>("81", PgfnErrorCodes.Inscription, "O campo Value deve ser um número de inscrição em dívida ativa válido.", (b, m, c) => b.DebtInscriptionNumber(m, c), (b, m, c) => b.DebtInscriptionNumber(m, c));
        }

        [Fact]
        public void ValidCertificate_Validade_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value deve ser uma CND ou CPEN dentro da validade.";
            var current = TaxClearanceCertificate.Create(TaxClearanceKind.PositiveWithNegativeEffects, new DateTime(2026, 6, 6)).Value;
            var expired = TaxClearanceCertificate.Create(TaxClearanceKind.Negative, new DateTime(2026, 6, 5)).Value;
            var positive = TaxClearanceCertificate.Create(TaxClearanceKind.Positive, new DateTime(2026, 12, 1)).Value;

            Check.Valid<TaxClearanceCertificate?>(current, b => b.ValidCertificate(Today));
            Check.Valid<TaxClearanceCertificate?>(null, b => b.ValidCertificate(Today));
            Check.Valid<TaxClearanceCertificate?>(TaxClearanceCertificate.Create(TaxClearanceKind.Negative, DateTime.Today).Value, b => b.ValidCertificate());
            Check.Invalid<TaxClearanceCertificate?>(positive, b => b.ValidCertificate(Today), PgfnErrorCodes.Certificate);
            Check.Overloads<TaxClearanceCertificate?>(expired, PgfnErrorCodes.Certificate, message, (b, m, c) => b.ValidCertificate(Today, m, c), (b, m, c) => b.ValidCertificate(Today, m, c));
            Check.Overloads<TaxClearanceCertificate?>(expired, PgfnErrorCodes.Certificate, message, (b, m, c) => b.ValidCertificate(m, c), (b, m, c) => b.ValidCertificate(m, c));
            Check.ThrowsNull("clock", () => Maat.For(new Box<TaxClearanceCertificate?>(null)).Field(x => x.Value).ValidCertificate((MaatLib.Time.IClock)null!));
            Check.ThrowsNull("clock", () => Maat.For(new Box<TaxClearanceCertificate?>(null)).Field(x => x.Value).ValidCertificate(null!, _ => "m"));
        }

        [Fact]
        public async Task RegularTaxStatus_ConsultaPelaPorta_AcusaCertidaoInvalida()
        {
            var query = new ClearanceQuery();
            using var source = new CancellationTokenSource();

            Assert.True((await Check.RunAsync<string?>("11.222.333/0001-81", b => b.RegularTaxStatus(query, Today), null!, source.Token)).IsSuccess);
            Assert.Equal("11222333000181", query.Last);
            Assert.Equal(source.Token, query.Token);
            Assert.True((await Check.RunAsync<string?>(null, b => b.RegularTaxStatus(query, Today))).IsSuccess);
            Assert.Equal(1, query.Calls);

            query.Certificate = TaxClearanceCertificate.Create(TaxClearanceKind.Negative, DateTime.Today);
            Assert.True((await Check.RunAsync<string?>("11222333000181", b => b.RegularTaxStatus(query))).IsSuccess);

            const string message = "O campo Value deve ter certidão negativa (ou positiva com efeitos de negativa) válida na Receita Federal e na PGFN.";
            query.Certificate = TaxClearanceCertificate.Create(TaxClearanceKind.Positive, new DateTime(2026, 11, 1));
            await Check.OverloadsAsync<string?>("11222333000181", PgfnErrorCodes.Certificate, message, (b, m, c) => b.RegularTaxStatus(query, Today, m, c), (b, m, c) => b.RegularTaxStatus(query, Today, m, c));
            await Check.OverloadsAsync<string?>("11222333000181", PgfnErrorCodes.Certificate, message, (b, m, c) => b.RegularTaxStatus(query, m, c), (b, m, c) => b.RegularTaxStatus(query, m, c));

            query.Certificate = Result.Failure<TaxClearanceCertificate>("TEST.DOWN", "Fora do ar.");
            Assert.Equal(PgfnErrorCodes.Certificate, Assert.Single((await Check.RunAsync<string?>("11222333000181", b => b.RegularTaxStatus(query, Today))).Errors).Code);

            var builder = Maat.For(new Box<string?>("1")).Field(x => x.Value);
            Check.ThrowsNull("query", () => builder.RegularTaxStatus(null!));
            Check.ThrowsNull("query", () => builder.RegularTaxStatus(null!, _ => "m"));
            Check.ThrowsNull("clock", () => builder.RegularTaxStatus(query, (MaatLib.Time.IClock)null!));
        }

        [Fact]
        public async Task NoEnrolledDebts_ConsultaPelaPorta_AcusaDividaOuProtesto()
        {
            var query = new DebtQuery();
            using var source = new CancellationTokenSource();

            Assert.True((await Check.RunAsync<string?>("529.982.247-25", b => b.NoEnrolledDebts(query), null!, source.Token)).IsSuccess);
            Assert.Equal("52998224725", query.Last);
            Assert.Equal(source.Token, query.Token);
            Assert.True((await Check.RunAsync<string?>(null, b => b.NoEnrolledDebts(query))).IsSuccess);
            Assert.Equal(1, query.Calls);

            const string message = "O campo Value tem débitos inscritos em dívida ativa da União ou protesto.";
            query.Situation = Result.Success(new EnrolledDebtSituation(true, false));
            await Check.OverloadsAsync<string?>("52998224725", PgfnErrorCodes.Debts, message, (b, m, c) => b.NoEnrolledDebts(query, m, c), (b, m, c) => b.NoEnrolledDebts(query, m, c));
            query.Situation = Result.Success(new EnrolledDebtSituation(false, true));
            Assert.False((await Check.RunAsync<string?>("52998224725", b => b.NoEnrolledDebts(query))).IsSuccess);
            query.Situation = Result.Failure<EnrolledDebtSituation>("TEST.DOWN", "Fora do ar.");
            Assert.Equal(PgfnErrorCodes.Debts, Assert.Single((await Check.RunAsync<string?>("52998224725", b => b.NoEnrolledDebts(query))).Errors).Code);

            Check.ThrowsNull("query", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).NoEnrolledDebts(null!));
            Check.ThrowsNull("query", () => Maat.For(new Box<string?>("1")).Field(x => x.Value).NoEnrolledDebts(null!, _ => "m"));
        }

        [Fact]
        public async Task Consultas_ContextoDeSincronizacao_NaoCapturado()
        {
            var certificate = new TaskCompletionSource<Result<TaxClearanceCertificate>>();
            var debts = new TaskCompletionSource<Result<EnrolledDebtSituation>>();
            var context = new CountingContext();
            var previous = SynchronizationContext.Current;
            Task<Result<Box<string?>>> status;
            Task<Result<Box<string?>>> enrolled;
            SynchronizationContext.SetSynchronizationContext(context);
            try
            {
                status = Maat.For(new Box<string?>("11222333000181")).Field(x => x.Value).RegularTaxStatus(new ClearanceQuery { Pending = certificate.Task }, Today).ValidateAsync();
                enrolled = Maat.For(new Box<string?>("11222333000181")).Field(x => x.Value).NoEnrolledDebts(new DebtQuery { Pending = debts.Task }).ValidateAsync();
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(previous);
            }

            await Task.Run(() =>
            {
                certificate.SetResult(TaxClearanceCertificate.Create(TaxClearanceKind.Negative, new DateTime(2026, 11, 1)));
                debts.SetResult(Result.Success(new EnrolledDebtSituation(false, false)));
            });
            Assert.True((await status).IsSuccess);
            Assert.True((await enrolled).IsSuccess);
            Assert.Equal(0, context.Posts);
        }
    }
}
