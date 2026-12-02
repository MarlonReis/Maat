using System;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Brazil;
using MaatLib.Identity.Electoral;
using MaatLib.Identity.ReceitaFederal;
using Xunit;

namespace MaatLib.Identity.Tests.Extensions
{
    /// <summary>Contexto de sincronização que conta as continuações enviadas a ele.</summary>
    internal sealed class CountingContext : SynchronizationContext
    {
        private int posts;

        public int Posts => posts;

        public override void Post(SendOrPostCallback d, object? state)
        {
            Interlocked.Increment(ref posts);
            base.Post(d, state);
        }
    }

    public class BrazilExtensionTests
    {
        [Fact]
        public void State_SiglaDaUf_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("sp", b => b.State());
            Check.Valid<string?>(null, b => b.State());
            Check.Overloads<string?>("XX", BrazilErrorCodes.State, "O campo Value deve ser a sigla de uma UF brasileira.", (b, m, c) => b.State(m, c), (b, m, c) => b.State(m, c));
        }

        [Fact]
        public void StateIbgeCode_CodigoDaUf_ValidaCodigoMensagemECampo()
        {
            Check.Valid(35, b => b.StateIbgeCode());
            Check.Valid<int?>(35, b => b.StateIbgeCode());
            Check.Valid<int?>(null, b => b.StateIbgeCode());
            const string message = "O campo Value deve ser o código IBGE de uma UF (11 a 53).";
            Check.Overloads(10, BrazilErrorCodes.StateIbgeCode, message, (b, m, c) => b.StateIbgeCode(m, c), (b, m, c) => b.StateIbgeCode(m, c));
            Check.Overloads<int?>(54, BrazilErrorCodes.StateIbgeCode, message, (b, m, c) => b.StateIbgeCode(m, c), (b, m, c) => b.StateIbgeCode(m, c));
        }

        [Fact]
        public void Phone_TelefoneComDdd_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("(11) 3456-7890", b => b.Phone());
            Check.Valid<string?>("(11) 91234-5678", b => b.Phone());
            Check.Valid<string?>(null, b => b.Phone());
            Check.Overloads<string?>("(10) 3456-7890", BrazilErrorCodes.Phone, "O campo Value deve ser um telefone brasileiro com DDD válido.", (b, m, c) => b.Phone(m, c), (b, m, c) => b.Phone(m, c));
        }

        [Fact]
        public void MobilePhone_SoCelular_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("(11) 91234-5678", b => b.MobilePhone());
            Check.Valid<string?>(null, b => b.MobilePhone());
            Check.Invalid<string?>("abc", b => b.MobilePhone(), BrazilErrorCodes.MobilePhone);
            Check.Overloads<string?>("(11) 3456-7890", BrazilErrorCodes.MobilePhone, "O campo Value deve ser um celular brasileiro com DDD e 9 dígitos começando por 9.", (b, m, c) => b.MobilePhone(m, c), (b, m, c) => b.MobilePhone(m, c));
        }

        [Fact]
        public void AreaCode_Ddd_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("11", b => b.AreaCode());
            Check.Valid<string?>(null, b => b.AreaCode());
            Check.Overloads<string?>("20", BrazilErrorCodes.AreaCode, "O campo Value deve ser um DDD válido.", (b, m, c) => b.AreaCode(m, c), (b, m, c) => b.AreaCode(m, c));
        }

        [Fact]
        public void Currency_ValorEmReais_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("R$ 1.234,56", b => b.Currency());
            Check.Valid<string?>(null, b => b.Currency());
            Check.Overloads<string?>("1,234", BrazilErrorCodes.Currency, "O campo Value deve ser um valor em reais com até duas casas decimais, como 1.234,56.", (b, m, c) => b.Currency(m, c), (b, m, c) => b.Currency(m, c));
        }

        [Fact]
        public void BusinessDay_CalendarioNacional_ValidaCodigoMensagemECampo()
        {
            var monday = new DateTime(2025, 3, 10);
            var christmas = new DateTime(2025, 12, 25);
            const string message = "O campo Value deve ser um dia útil.";
            Check.Valid(monday, b => b.BusinessDay());
            Check.Valid<DateTime?>(monday, b => b.BusinessDay());
            Check.Valid<DateTime?>(null, b => b.BusinessDay());
            Check.Overloads(christmas, BrazilErrorCodes.BusinessDay, message, (b, m, c) => b.BusinessDay(m, c), (b, m, c) => b.BusinessDay(m, c));
            Check.Overloads<DateTime?>(new DateTime(2025, 3, 8), BrazilErrorCodes.BusinessDay, message, (b, m, c) => b.BusinessDay(m, c), (b, m, c) => b.BusinessDay(m, c));
        }

        [Fact]
        public void BusinessDay_CalendarioInformado_UsaOsFeriadosDoCalendario()
        {
            var anniversary = new DateTime(2025, 1, 25);
            var monday = new DateTime(2025, 3, 10);
            var calendar = new BusinessCalendar(NationalHolidayProvider.Instance, new FixedProvider(monday));
            const string message = "O campo Value deve ser um dia útil.";
            Check.Valid(anniversary.AddDays(-1), b => b.BusinessDay(calendar));
            Check.Valid<DateTime?>(null, b => b.BusinessDay(calendar));
            Check.Overloads(monday, BrazilErrorCodes.BusinessDay, message, (b, m, c) => b.BusinessDay(calendar, m, c), (b, m, c) => b.BusinessDay(calendar, m, c));
            Check.Overloads<DateTime?>(monday, BrazilErrorCodes.BusinessDay, message, (b, m, c) => b.BusinessDay(calendar, m, c), (b, m, c) => b.BusinessDay(calendar, m, c));
            Check.ThrowsNull("calendar", () => Maat.For(new Box<DateTime>(monday)).Field(x => x.Value).BusinessDay((BusinessCalendar)null!));
            Check.ThrowsNull("calendar", () => Maat.For(new Box<DateTime>(monday)).Field(x => x.Value).BusinessDay(null!, _ => "m"));
            Check.ThrowsNull("calendar", () => Maat.For(new Box<DateTime?>(monday)).Field(x => x.Value).BusinessDay((BusinessCalendar)null!));
            Check.ThrowsNull("calendar", () => Maat.For(new Box<DateTime?>(monday)).Field(x => x.Value).BusinessDay(null!, _ => "m"));
        }

        [Fact]
        public void BrazilianOffset_FusoOficial_ValidaCodigoMensagemECampo()
        {
            var brasilia = new DateTimeOffset(2025, 3, 10, 9, 0, 0, TimeSpan.FromHours(-3));
            var utc = new DateTimeOffset(2025, 3, 10, 9, 0, 0, TimeSpan.Zero);
            const string message = "O campo Value deve estar em um fuso horário oficial do Brasil (UTC-2 a UTC-5).";
            Check.Valid(brasilia, b => b.BrazilianOffset());
            Check.Valid<DateTimeOffset?>(brasilia, b => b.BrazilianOffset());
            Check.Valid<DateTimeOffset?>(null, b => b.BrazilianOffset());
            Check.Overloads(utc, BrazilErrorCodes.TimeZone, message, (b, m, c) => b.BrazilianOffset(m, c), (b, m, c) => b.BrazilianOffset(m, c));
            Check.Overloads<DateTimeOffset?>(utc, BrazilErrorCodes.TimeZone, message, (b, m, c) => b.BrazilianOffset(m, c), (b, m, c) => b.BrazilianOffset(m, c));
        }

        private sealed class FixedProvider : IHolidayProvider
        {
            private readonly DateTime date;

            public FixedProvider(DateTime date) => this.date = date;

            public System.Collections.Generic.IEnumerable<Holiday> GetHolidays(int year)
            {
                yield return new Holiday(date, "Feriado de teste", HolidayKind.Municipal);
            }
        }
    }

    public class ReceitaFederalExtensionTests
    {
        [Fact]
        public void Regular_SituacaoDoCpf_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value deve indicar um CPF em situação regular.";
            Check.Valid(CpfStatus.Regular, b => b.Regular());
            Check.Valid<CpfStatus?>(CpfStatus.Regular, b => b.Regular());
            Check.Valid<CpfStatus?>(null, b => b.Regular());
            Check.Overloads(CpfStatus.Suspended, CpfErrorCodes.Status, message, (b, m, c) => b.Regular(m, c), (b, m, c) => b.Regular(m, c));
            Check.Overloads<CpfStatus?>(CpfStatus.Unknown, CpfErrorCodes.Status, message, (b, m, c) => b.Regular(m, c), (b, m, c) => b.Regular(m, c));
        }

        [Fact]
        public void Active_SituacaoDoCnpj_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value deve indicar um CNPJ ativo.";
            Check.Valid(CnpjStatus.Active, b => b.Active());
            Check.Valid<CnpjStatus?>(CnpjStatus.Active, b => b.Active());
            Check.Valid<CnpjStatus?>(null, b => b.Active());
            Check.Overloads(CnpjStatus.Closed, CnpjErrorCodes.Status, message, (b, m, c) => b.Active(m, c), (b, m, c) => b.Active(m, c));
            Check.Overloads<CnpjStatus?>(CnpjStatus.Unknown, CnpjErrorCodes.Status, message, (b, m, c) => b.Active(m, c), (b, m, c) => b.Active(m, c));
        }

        [Fact]
        public void Cnpj_FormatoAlfanumerico_AceitaLetras()
        {
            Check.Valid<string?>("12.ABC.345/01DE-35", b => b.Cnpj(CnpjFormat.Alphanumeric));
            Check.Valid<string?>(null, b => b.Cnpj(CnpjFormat.Alphanumeric));
            Check.Overloads<string?>("11.222.333/0001-82", CnpjErrorCodes.Invalid, "O campo Value deve ser um CNPJ válido.", (b, m, c) => b.Cnpj(CnpjFormat.Alphanumeric, m, c), (b, m, c) => b.Cnpj(CnpjFormat.Alphanumeric, m, c));
        }

        [Fact]
        public void Cnpj_FormatoNumerico_RecusaLetras()
        {
            Check.Valid<string?>("11.222.333/0001-81", b => b.Cnpj(CnpjFormat.NumericOnly));
            Check.Overloads<string?>("12.ABC.345/01DE-35", CnpjErrorCodes.Invalid, "O campo Value deve ser um CNPJ numérico válido.", (b, m, c) => b.Cnpj(CnpjFormat.NumericOnly, m, c), (b, m, c) => b.Cnpj(CnpjFormat.NumericOnly, m, c));
        }

        [Fact]
        public void LegalNature_TabelaDaReceita_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("206-2", b => b.LegalNature());
            Check.Valid<string?>(null, b => b.LegalNature());
            Check.Overloads<string?>("0000", CnpjErrorCodes.LegalNature, "O campo Value deve ser um código de natureza jurídica válido.", (b, m, c) => b.LegalNature(m, c), (b, m, c) => b.LegalNature(m, c));
        }

        [Fact]
        public async Task RegularCpf_ConsultaPelaPorta_AcusaSituacaoIrregular()
        {
            var query = new CpfQuery();
            const string message = "O campo Value deve indicar um CPF em situação regular.";
            Assert.True((await Maat.For(new Box<string?>("529.982.247-25")).Field(x => x.Value).RegularCpf(query).ValidateAsync()).IsSuccess);
            Assert.Equal("52998224725", query.Last!.Value);
            Assert.True((await Maat.For(new Box<string?>(null)).Field(x => x.Value).RegularCpf(query).ValidateAsync()).IsSuccess);
            Assert.True((await Maat.For(new Box<string?>("123")).Field(x => x.Value).RegularCpf(query).ValidateAsync()).IsSuccess);
            Assert.Equal(1, query.Calls);

            query.Status = Result.Success(CpfStatus.Suspended);
            Assert.Equal(new Error(CpfErrorCodes.Status, message, "Value"), Assert.Single((await Maat.For(new Box<string?>("52998224725")).Field(x => x.Value).RegularCpf(query).ValidateAsync()).Errors));
            Assert.Equal(new Error("X.1", "Fixa Value", "Value"), Assert.Single((await Maat.For(new Box<string?>("52998224725")).Field(x => x.Value).RegularCpf(query, "Fixa {field}", "X.1").ValidateAsync()).Errors));
            Assert.Equal(new Error(CpfErrorCodes.Status, "Dinâmica Ana", "Value"), Assert.Single((await Maat.For(new Box<string?>("52998224725")).Field(x => x.Value).RegularCpf(query, x => "Dinâmica " + x.Name).ValidateAsync()).Errors));
            Assert.Equal("X.2", Assert.Single((await Maat.For(new Box<string?>("52998224725")).Field(x => x.Value).RegularCpf(query, _ => "m", "X.2").ValidateAsync()).Errors).Code);

            query.Status = Result.Failure<CpfStatus>("TEST.DOWN", "Fora do ar.");
            Assert.Equal(CpfErrorCodes.Status, Assert.Single((await Maat.For(new Box<string?>("52998224725")).Field(x => x.Value).RegularCpf(query).ValidateAsync()).Errors).Code);

            Check.ThrowsNull("query", () => Maat.For(new Box<string?>("x")).Field(x => x.Value).RegularCpf(null!));
            Check.ThrowsNull("query", () => Maat.For(new Box<string?>("x")).Field(x => x.Value).RegularCpf(null!, _ => "m"));
            Check.ThrowsNull("builder", () => ReceitaFederalRules.RegularCpf<Box<string?>>(null!, query));
            Check.ThrowsNull("builder", () => ReceitaFederalRules.RegularCpf<Box<string?>>(null!, query, _ => "m"));
            Check.ThrowsNull("message", () => Maat.For(new Box<string?>("x")).Field(x => x.Value).RegularCpf(query, (Func<Box<string?>, string>)null!));
        }

        [Fact]
        public async Task ActiveCnpj_ConsultaPelaPorta_AcusaCnpjInativo()
        {
            var query = new CnpjQuery();
            const string message = "O campo Value deve indicar um CNPJ ativo.";
            using var source = new CancellationTokenSource();
            Assert.True((await Maat.For(new Box<string?>("12.ABC.345/01DE-35")).Field(x => x.Value).ActiveCnpj(query).ValidateAsync(source.Token)).IsSuccess);
            Assert.Equal("12ABC34501DE35", query.Last!.Value);
            Assert.Equal(source.Token, query.Token);
            Assert.True((await Maat.For(new Box<string?>(null)).Field(x => x.Value).ActiveCnpj(query).ValidateAsync()).IsSuccess);
            Assert.True((await Maat.For(new Box<string?>("11222333000182")).Field(x => x.Value).ActiveCnpj(query).ValidateAsync()).IsSuccess);
            Assert.Equal(1, query.Calls);

            query.Status = Result.Success(CnpjStatus.Unfit);
            Assert.Equal(new Error(CnpjErrorCodes.Status, message, "Value"), Assert.Single((await Maat.For(new Box<string?>("11222333000181")).Field(x => x.Value).ActiveCnpj(query).ValidateAsync()).Errors));
            Assert.Equal(new Error("X.1", "Fixa Value", "Value"), Assert.Single((await Maat.For(new Box<string?>("11222333000181")).Field(x => x.Value).ActiveCnpj(query, "Fixa {field}", "X.1").ValidateAsync()).Errors));
            Assert.Equal(new Error(CnpjErrorCodes.Status, "Dinâmica Ana", "Value"), Assert.Single((await Maat.For(new Box<string?>("11222333000181")).Field(x => x.Value).ActiveCnpj(query, x => "Dinâmica " + x.Name).ValidateAsync()).Errors));
            Assert.Equal("X.2", Assert.Single((await Maat.For(new Box<string?>("11222333000181")).Field(x => x.Value).ActiveCnpj(query, _ => "m", "X.2").ValidateAsync()).Errors).Code);

            query.Status = Result.Failure<CnpjStatus>("TEST.DOWN", "Fora do ar.");
            Assert.Equal(CnpjErrorCodes.Status, Assert.Single((await Maat.For(new Box<string?>("11222333000181")).Field(x => x.Value).ActiveCnpj(query).ValidateAsync()).Errors).Code);

            Check.ThrowsNull("query", () => Maat.For(new Box<string?>("x")).Field(x => x.Value).ActiveCnpj(null!));
            Check.ThrowsNull("query", () => Maat.For(new Box<string?>("x")).Field(x => x.Value).ActiveCnpj(null!, _ => "m"));
            Check.ThrowsNull("builder", () => ReceitaFederalRules.ActiveCnpj<Box<string?>>(null!, query));
            Check.ThrowsNull("builder", () => ReceitaFederalRules.ActiveCnpj<Box<string?>>(null!, query, _ => "m"));
            Check.ThrowsNull("message", () => Maat.For(new Box<string?>("x")).Field(x => x.Value).ActiveCnpj(query, (Func<Box<string?>, string>)null!));
        }

        [Fact]
        public async Task RegularCpf_ContextoDeSincronizacao_NaoCapturado()
        {
            var pending = new TaskCompletionSource<Result<CpfStatus>>();
            var context = new CountingContext();
            var previous = SynchronizationContext.Current;
            Task<Result<Box<string?>>> validation;
            SynchronizationContext.SetSynchronizationContext(context);
            try
            {
                validation = Maat.For(new Box<string?>("52998224725")).Field(x => x.Value).RegularCpf(new PendingCpfQuery(pending.Task)).ValidateAsync();
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(previous);
            }

            await Task.Run(() => pending.SetResult(Result.Success(CpfStatus.Regular)));
            Assert.True((await validation).IsSuccess);
            Assert.Equal(0, context.Posts);
        }

        private sealed class PendingCpfQuery : ICpfStatusQuery
        {
            private readonly Task<Result<CpfStatus>> status;

            public PendingCpfQuery(Task<Result<CpfStatus>> status) => this.status = status;

            public Task<Result<CpfStatus>> QueryStatusAsync(Cpf cpf, CancellationToken cancellationToken) => status;
        }

        private sealed class CpfQuery : ICpfStatusQuery
        {
            public Result<CpfStatus> Status { get; set; } = Result.Success(CpfStatus.Regular);

            public Cpf? Last { get; private set; }

            public int Calls { get; private set; }

            public Task<Result<CpfStatus>> QueryStatusAsync(Cpf cpf, CancellationToken cancellationToken)
            {
                Last = cpf;
                Calls++;
                return Task.FromResult(Status);
            }
        }

        private sealed class CnpjQuery : ICnpjStatusQuery
        {
            public Result<CnpjStatus> Status { get; set; } = Result.Success(CnpjStatus.Active);

            public Cnpj? Last { get; private set; }

            public CancellationToken Token { get; private set; }

            public int Calls { get; private set; }

            public Task<Result<CnpjStatus>> QueryStatusAsync(Cnpj cnpj, CancellationToken cancellationToken)
            {
                Last = cnpj;
                Token = cancellationToken;
                Calls++;
                return Task.FromResult(Status);
            }
        }
    }

    public class RegistryExtensionTests
    {
        [Fact]
        public void Caepf_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("529.982.247/001-25", b => b.Caepf());
            Check.Valid<string?>(null, b => b.Caepf());
            Check.Overloads<string?>("52998224700126", CaepfErrorCodes.Invalid, "O campo Value deve ser um CAEPF válido.", (b, m, c) => b.Caepf(m, c), (b, m, c) => b.Caepf(m, c));
        }

        [Fact]
        public void Cno_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("11.111.11111/18", b => b.Cno());
            Check.Valid<string?>(null, b => b.Cno());
            Check.Overloads<string?>("111111111117", CnoErrorCodes.Invalid, "O campo Value deve ser um CNO válido.", (b, m, c) => b.Cno(m, c), (b, m, c) => b.Cno(m, c));
        }

        [Fact]
        public void Cib_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("1.234.567-9", b => b.Cib());
            Check.Valid<string?>(null, b => b.Cib());
            Check.Overloads<string?>("12345678", CibErrorCodes.Invalid, "O campo Value deve ser um CIB válido.", (b, m, c) => b.Cib(m, c), (b, m, c) => b.Cib(m, c));
        }

        [Fact]
        public void Cnae_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("6201-5/01", b => b.Cnae());
            Check.Valid<string?>(null, b => b.Cnae());
            Check.Overloads<string?>("6201599", CnaeErrorCodes.Invalid, "O campo Value deve ser uma subclasse CNAE 2.3 válida.", (b, m, c) => b.Cnae(m, c), (b, m, c) => b.Cnae(m, c));
        }
    }

    public class VoterIdExtensionTests
    {
        [Fact]
        public void VoterId_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("1023 8501 0574", b => b.VoterId());
            Check.Valid<string?>(null, b => b.VoterId());
            Check.Overloads<string?>("102385010575", VoterIdErrorCodes.Invalid, "O campo Value deve ser um título de eleitor válido.", (b, m, c) => b.VoterId(m, c), (b, m, c) => b.VoterId(m, c));
        }

        [Theory]
        [InlineData("1", true)]
        [InlineData("0001", true)]
        [InlineData("9999", true)]
        [InlineData("", false)]
        [InlineData("0", false)]
        [InlineData("0000", false)]
        [InlineData("10000", false)]
        [InlineData("12A", false)]
        public void ElectoralZoneESection_AteQuatroDigitosNaoNulos(string value, bool valid)
        {
            Assert.Equal(valid, Check.Run<string?>(value, b => b.ElectoralZone()).IsSuccess);
            Assert.Equal(valid, Check.Run<string?>(value, b => b.ElectoralSection()).IsSuccess);
        }

        [Fact]
        public void ElectoralZoneESection_ValidamCodigoMensagemECampo()
        {
            Check.Valid<string?>(null, b => b.ElectoralZone());
            Check.Valid<string?>(null, b => b.ElectoralSection());
            Check.Overloads<string?>("00000", VoterIdErrorCodes.Zone, "O campo Value deve ser uma zona eleitoral com até 4 dígitos.", (b, m, c) => b.ElectoralZone(m, c), (b, m, c) => b.ElectoralZone(m, c));
            Check.Overloads<string?>("12345", VoterIdErrorCodes.Section, "O campo Value deve ser uma seção eleitoral com até 4 dígitos.", (b, m, c) => b.ElectoralSection(m, c), (b, m, c) => b.ElectoralSection(m, c));
        }

        [Fact]
        public void Regular_SituacaoDoTitulo_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value deve indicar um título de eleitor em situação regular.";
            Check.Valid(VoterStatus.Regular, b => b.Regular());
            Check.Valid<VoterStatus?>(VoterStatus.Regular, b => b.Regular());
            Check.Valid<VoterStatus?>(null, b => b.Regular());
            Check.Overloads(VoterStatus.Canceled, VoterIdErrorCodes.Status, message, (b, m, c) => b.Regular(m, c), (b, m, c) => b.Regular(m, c));
            Check.Overloads<VoterStatus?>(VoterStatus.Suspended, VoterIdErrorCodes.Status, message, (b, m, c) => b.Regular(m, c), (b, m, c) => b.Regular(m, c));
        }

        [Fact]
        public void ElectoralClearance_QuitacaoEleitoral_ValidaCodigoMensagemECampo()
        {
            Check.Valid<VoterRegistration?>(new VoterRegistration(VoterStatus.Regular, true), b => b.ElectoralClearance());
            Check.Valid<VoterRegistration?>(null, b => b.ElectoralClearance());
            Check.Invalid<VoterRegistration?>(new VoterRegistration(VoterStatus.Canceled, true), b => b.ElectoralClearance(), VoterIdErrorCodes.Clearance);
            Check.Overloads<VoterRegistration?>(new VoterRegistration(VoterStatus.Regular, false), VoterIdErrorCodes.Clearance, "O campo Value deve indicar um eleitor quite com a Justiça Eleitoral.", (b, m, c) => b.ElectoralClearance(m, c), (b, m, c) => b.ElectoralClearance(m, c));
        }
    }

    public class AddressExtensionTests
    {
        [Fact]
        public void Cep_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("01310-100", b => b.Cep());
            Check.Valid<string?>(null, b => b.Cep());
            Check.Overloads<string?>("00000-000", CepErrorCodes.Invalid, "O campo Value deve ser um CEP válido.", (b, m, c) => b.Cep(m, c), (b, m, c) => b.Cep(m, c));
        }

        [Fact]
        public void MatchesState_CepForaDaUf_InformaUfEmCompare()
        {
            Check.Valid<string?>("01310-100", b => b.MatchesState(x => x.Other), "sp");
            Check.Valid<string?>("01310-100", b => b.MatchesState(x => x.Other), null);
            Check.Valid<string?>(null, b => b.MatchesState(x => x.Other), "RJ");
            Check.Valid<string?>("00000-000", b => b.MatchesState(x => x.Other), "RJ");
            Check.Overloads<string?>("01310-100", CepErrorCodes.StateMismatch, "O CEP 01310-100 não pertence à UF RJ.", (b, m, c) => b.MatchesState(x => x.Other, m, c), (b, m, c) => b.MatchesState(x => x.Other, m, c), "RJ");
            Check.ThrowsNull("state", () => Maat.For(new Box<string?>("x")).Field(x => x.Value).MatchesState(null!));
            Check.ThrowsNull("state", () => Maat.For(new Box<string?>("x")).Field(x => x.Value).MatchesState(null!, _ => "m"));
        }

        [Fact]
        public void MatchesCity_CepForaDaUfDoMunicipio_InformaMunicipioEmCompare()
        {
            Check.Valid<string?>("01310-100", b => b.MatchesCity(x => x.Other), "3550308");
            Check.Valid<string?>("01310-100", b => b.MatchesCity(x => x.Other), null);
            Check.Valid<string?>("01310-100", b => b.MatchesCity(x => x.Other), "9999999");
            Check.Valid<string?>("00000-000", b => b.MatchesCity(x => x.Other), "3304557");
            Check.Overloads<string?>("01310-100", CepErrorCodes.CityMismatch, "O CEP 01310-100 não pertence à UF do município 3304557.", (b, m, c) => b.MatchesCity(x => x.Other, m, c), (b, m, c) => b.MatchesCity(x => x.Other, m, c), "3304557");
            Check.ThrowsNull("cityCode", () => Maat.For(new Box<string?>("x")).Field(x => x.Value).MatchesCity(null!));
            Check.ThrowsNull("cityCode", () => Maat.For(new Box<string?>("x")).Field(x => x.Value).MatchesCity(null!, _ => "m"));
        }

        [Fact]
        public void IbgeCityCode_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("3550308", b => b.IbgeCityCode());
            Check.Valid<string?>(null, b => b.IbgeCityCode());
            Check.Overloads<string?>("3550309", IbgeErrorCodes.City, "O campo Value deve ser um código de município do IBGE válido.", (b, m, c) => b.IbgeCityCode(m, c), (b, m, c) => b.IbgeCityCode(m, c));
        }

        [Fact]
        public void CityInState_MunicipioDeOutraUf_InformaUfEmCompare()
        {
            Check.Valid<string?>("3550308", b => b.CityInState(x => x.Other), " sp ");
            Check.Valid<string?>("3550308", b => b.CityInState(x => x.Other), null);
            Check.Valid<string?>("3550309", b => b.CityInState(x => x.Other), "RJ");
            Check.Overloads<string?>("3550308", IbgeErrorCodes.CityStateMismatch, "O município 3550308 não pertence à UF RJ.", (b, m, c) => b.CityInState(x => x.Other, m, c), (b, m, c) => b.CityInState(x => x.Other, m, c), "RJ");
            Check.ThrowsNull("state", () => Maat.For(new Box<string?>("x")).Field(x => x.Value).CityInState(null!));
            Check.ThrowsNull("state", () => Maat.For(new Box<string?>("x")).Field(x => x.Value).CityInState(null!, _ => "m"));
        }

        [Fact]
        public void CountryCode_TabelaDoBacen_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("1058", b => b.CountryCode());
            Check.Valid<string?>(null, b => b.CountryCode());
            Check.Overloads<string?>("9999", IbgeErrorCodes.Country, "O campo Value deve ser um código de país da tabela do BACEN.", (b, m, c) => b.CountryCode(m, c), (b, m, c) => b.CountryCode(m, c));
        }
    }

    public class HealthAndGs1ExtensionTests
    {
        [Fact]
        public void Cns_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("700 0000 0000 0005", b => b.Cns());
            Check.Valid<string?>(null, b => b.Cns());
            Check.Overloads<string?>("700000000000004", CnsErrorCodes.Invalid, "O campo Value deve ser um Cartão Nacional de Saúde válido.", (b, m, c) => b.Cns(m, c), (b, m, c) => b.Cns(m, c));
        }

        [Fact]
        public void Gtin_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("7891000315507", b => b.Gtin());
            Check.Valid<string?>(null, b => b.Gtin());
            Check.Overloads<string?>("SEM GTIN", GtinErrorCodes.Invalid, "O campo Value deve ser um GTIN válido.", (b, m, c) => b.Gtin(m, c), (b, m, c) => b.Gtin(m, c));
        }

        [Fact]
        public void NfeGtin_AceitaSemGtin_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("7891000315507", b => b.NfeGtin());
            Check.Valid<string?>("SEM GTIN", b => b.NfeGtin());
            Check.Valid<string?>(null, b => b.NfeGtin());
            Check.Overloads<string?>("7891000315508", GtinErrorCodes.Nfe, "O campo Value deve ser um GTIN válido ou SEM GTIN.", (b, m, c) => b.NfeGtin(m, c), (b, m, c) => b.NfeGtin(m, c));
        }

        [Fact]
        public void NfeTaxableGtin_CoerenteComCean_InformaCeanEmCompare()
        {
            Check.Valid<string?>("SEM GTIN", b => b.NfeTaxableGtin(x => x.Other), "SEM GTIN");
            Check.Valid<string?>("7891000315507", b => b.NfeTaxableGtin(x => x.Other), "7891000315507");
            Check.Valid<string?>("SEM GTIN", b => b.NfeTaxableGtin(x => x.Other), null);
            Check.Invalid<string?>("7891000315507", b => b.NfeTaxableGtin(x => x.Other), GtinErrorCodes.TaxableMismatch, "O campo Value deve ser coerente com o cEAN SEM GTIN: SEM GTIN nos dois ou GTIN nos dois.", "SEM GTIN");
            Check.Overloads<string?>("SEM GTIN", GtinErrorCodes.TaxableMismatch, "O campo Value deve ser coerente com o cEAN 7891000315507: SEM GTIN nos dois ou GTIN nos dois.", (b, m, c) => b.NfeTaxableGtin(x => x.Other, m, c), (b, m, c) => b.NfeTaxableGtin(x => x.Other, m, c), "7891000315507");
            Check.ThrowsNull("cean", () => Maat.For(new Box<string?>("x")).Field(x => x.Value).NfeTaxableGtin(null!));
            Check.ThrowsNull("cean", () => Maat.For(new Box<string?>("x")).Field(x => x.Value).NfeTaxableGtin(null!, _ => "m"));
        }
    }
}
