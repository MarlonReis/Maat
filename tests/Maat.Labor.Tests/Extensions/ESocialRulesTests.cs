using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Labor.ESocial;
using MaatLib.Labor.Tests.ESocial;
using Xunit;

namespace MaatLib.Labor.Tests.Extensions
{
    public class ESocialRulesTests
    {
        private static IRuleBuilder<Box<DateTime?>, DateTime?> Date() => Maat.For(new Box<DateTime?>(null)).Field(x => x.Value);

        private static IRuleBuilder<Box<string?>, string?> Text() => Maat.For(new Box<string?>(null)).Field(x => x.Value);

        private static DateTime? Day(int year, int month, int day) => new DateTime(year, month, day);

        [Fact]
        public void ESocialEventId_Id_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>(EventIdTests.Valid, b => b.ESocialEventId());
            Check.Valid<string?>(null, b => b.ESocialEventId());
            Check.Overloads<string?>("ID1", ESocialErrorCodes.EventId, "O campo Value deve ser um Id de evento do eSocial com 36 posições.", (b, m, c) => b.ESocialEventId(m, c), (b, m, c) => b.ESocialEventId(m, c));
        }

        [Fact]
        public void WorkerCategory_Categoria_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("101", b => b.WorkerCategory());
            Check.Valid<string?>(null, b => b.WorkerCategory());
            Check.Overloads<string?>("999", ESocialErrorCodes.Category, "O campo Value deve ser uma categoria de trabalhador da Tabela 01 do eSocial.", (b, m, c) => b.WorkerCategory(m, c), (b, m, c) => b.WorkerCategory(m, c));
        }

        [Fact]
        public void LeaveReason_Motivo_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("01", b => b.LeaveReason());
            Check.Valid<string?>(null, b => b.LeaveReason());
            Check.Overloads<string?>("99", ESocialErrorCodes.LeaveReason, "O campo Value deve ser um motivo de afastamento da Tabela 18 do eSocial.", (b, m, c) => b.LeaveReason(m, c), (b, m, c) => b.LeaveReason(m, c));
        }

        [Fact]
        public void TerminationReason_Motivo_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value deve ser um motivo de desligamento da Tabela 19 do eSocial que implique rescisão.";

            Check.Valid<string?>("02", b => b.TerminationReason());
            Check.Valid<string?>(null, b => b.TerminationReason());
            Check.Invalid<string?>("99", b => b.TerminationReason(), ESocialErrorCodes.TerminationReason);
            Check.Overloads<string?>("11", ESocialErrorCodes.TerminationReason, message, (b, m, c) => b.TerminationReason(m, c), (b, m, c) => b.TerminationReason(m, c));
        }

        [Fact]
        public void RubricNature_Natureza_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("1000", b => b.RubricNature());
            Check.Valid<string?>(null, b => b.RubricNature());
            Check.Overloads<string?>("0100", ESocialErrorCodes.RubricNature, "O campo Value deve ser uma natureza de rubrica de 4 dígitos da Tabela 03 do eSocial.", (b, m, c) => b.RubricNature(m, c), (b, m, c) => b.RubricNature(m, c));
        }

        [Fact]
        public void HarmfulAgents_Codigos_ValidaCodigoMensagemECampo()
        {
            Check.Valid<IEnumerable<string>?>(new[] { "01.01.001", "02.01.021" }, b => b.HarmfulAgents());
            Check.Valid<IEnumerable<string>?>(null, b => b.HarmfulAgents());
            Check.Overloads<IEnumerable<string>?>(
                new[] { "01.01.001", "06.01.001" },
                ESocialErrorCodes.HarmfulAgent,
                "O campo Value deve ter só códigos de agente nocivo da Tabela 24 do eSocial.",
                (b, m, c) => b.HarmfulAgents(m, c),
                (b, m, c) => b.HarmfulAgents(m, c));
        }

        [Fact]
        public void HarmfulAgentAbsenceExclusive_Codigos_ValidaCodigoMensagemECampo()
        {
            Check.Valid<IEnumerable<string>?>(new[] { "09.01.001" }, b => b.HarmfulAgentAbsenceExclusive());
            Check.Valid<IEnumerable<string>?>(null, b => b.HarmfulAgentAbsenceExclusive());
            Check.Overloads<IEnumerable<string>?>(
                new[] { "09.01.001", "01.01.001" },
                ESocialErrorCodes.HarmfulAgentAbsence,
                "O campo Value não pode ter o código 09.01.001 (ausência de agente nocivo) junto com outros agentes.",
                (b, m, c) => b.HarmfulAgentAbsenceExclusive(m, c),
                (b, m, c) => b.HarmfulAgentAbsenceExclusive(m, c));
        }

        [Fact]
        public void ESocialSchema_Xml_ValidaCodigoMensagemECampo()
        {
            var closing = ESocialEventType.Find("S-1299").Value;

            Check.Valid<string?>(Samples.Xml("evtFechaEvPer"), b => b.ESocialSchema(closing));
            Check.Valid<string?>(null, b => b.ESocialSchema(closing));
            Check.Invalid<string?>("<eSocial", b => b.ESocialSchema(closing), ESocialErrorCodes.Schema);
            Check.Overloads<string?>(
                "<eSocial/>",
                ESocialErrorCodes.Schema,
                "O campo Value deve ser um XML válido pelo XSD do evento S-1299 do leiaute S-1.3.",
                (b, m, c) => b.ESocialSchema(closing, m, c),
                (b, m, c) => b.ESocialSchema(closing, m, c));
            Check.ThrowsNull("eventType", () => Text().ESocialSchema(null!));
            Check.ThrowsNull("eventType", () => Text().ESocialSchema(null!, _ => "m"));
        }

        [Fact]
        public void AdmissionSentInTime_Envio_ValidaCodigoMensagemECampo()
        {
            Check.Valid(Day(2026, 3, 1), b => b.AdmissionSentInTime(_ => new DateTime(2026, 3, 2)));
            Check.Valid(Day(2026, 3, 9), b => b.AdmissionSentInTime(_ => null));
            Check.Valid<DateTime?>(null, b => b.AdmissionSentInTime(_ => new DateTime(2026, 3, 2)));
            Check.Overloads(
                Day(2026, 3, 2),
                ESocialErrorCodes.AdmissionDeadline,
                "O campo Value deve ser até o dia anterior ao início da prestação do serviço (01/03/2026).",
                (b, m, c) => b.AdmissionSentInTime(_ => new DateTime(2026, 3, 2), m, c),
                (b, m, c) => b.AdmissionSentInTime(_ => new DateTime(2026, 3, 2), m, c));
            Check.ThrowsNull("start", () => Date().AdmissionSentInTime(null!));
            Check.ThrowsNull("start", () => Date().AdmissionSentInTime(null!, _ => "m"));
        }

        [Fact]
        public void PeriodicSentInTime_Envio_ValidaCodigoMensagemECampo()
        {
            Check.Valid(Day(2026, 12, 15), b => b.PeriodicSentInTime(_ => new DateTime(2026, 11, 1)));
            Check.Valid(Day(2030, 1, 1), b => b.PeriodicSentInTime(_ => null));
            Check.Overloads(
                Day(2026, 12, 16),
                ESocialErrorCodes.PeriodicDeadline,
                "O campo Value deve ser até o dia 15 do mês seguinte ao do período de apuração (15/12/2026).",
                (b, m, c) => b.PeriodicSentInTime(_ => new DateTime(2026, 11, 1), m, c),
                (b, m, c) => b.PeriodicSentInTime(_ => new DateTime(2026, 11, 1), m, c));
            Check.ThrowsNull("period", () => Date().PeriodicSentInTime(null!));
            Check.ThrowsNull("period", () => Date().PeriodicSentInTime(null!, _ => "m"));
        }

        [Fact]
        public void CatSentInTime_Envio_ValidaCodigoMensagemECampo()
        {
            Check.Valid(Day(2026, 3, 9), b => b.CatSentInTime(_ => new DateTime(2026, 3, 6, 10, 0, 0), _ => false));
            Check.Valid(Day(2026, 3, 6), b => b.CatSentInTime(_ => new DateTime(2026, 3, 6, 10, 0, 0), _ => true));
            Check.Valid(Day(2030, 1, 1), b => b.CatSentInTime(_ => null, _ => true));
            Check.Invalid(Day(2026, 3, 7), b => b.CatSentInTime(_ => new DateTime(2026, 3, 6, 10, 0, 0), _ => true), ESocialErrorCodes.CatDeadline, "O campo Value deve ser até o prazo da CAT (06/03/2026).");
            Check.Overloads(
                Day(2026, 3, 10),
                ESocialErrorCodes.CatDeadline,
                "O campo Value deve ser até o prazo da CAT (09/03/2026).",
                (b, m, c) => b.CatSentInTime(_ => new DateTime(2026, 3, 6), _ => false, m, c),
                (b, m, c) => b.CatSentInTime(_ => new DateTime(2026, 3, 6), _ => false, m, c));
            Check.ThrowsNull("accident", () => Date().CatSentInTime(null!, _ => false));
            Check.ThrowsNull("death", () => Date().CatSentInTime(_ => null, null!));
            Check.ThrowsNull("accident", () => Date().CatSentInTime(null!, _ => false, _ => "m"));
        }

        [Fact]
        public void OccupationalHealthSentInTime_Envio_ValidaCodigoMensagemECampo()
        {
            Check.Valid(Day(2026, 4, 15), b => b.OccupationalHealthSentInTime(_ => new DateTime(2026, 3, 10)));
            Check.Valid(Day(2030, 1, 1), b => b.OccupationalHealthSentInTime(_ => null));
            Check.Overloads(
                Day(2026, 4, 16),
                ESocialErrorCodes.SstDeadline,
                "O campo Value deve ser até o dia 15 do mês seguinte ao do exame ou da condição (15/04/2026).",
                (b, m, c) => b.OccupationalHealthSentInTime(_ => new DateTime(2026, 3, 10), m, c),
                (b, m, c) => b.OccupationalHealthSentInTime(_ => new DateTime(2026, 3, 10), m, c));
            Check.ThrowsNull("date", () => Date().OccupationalHealthSentInTime(null!));
            Check.ThrowsNull("date", () => Date().OccupationalHealthSentInTime(null!, _ => "m"));
        }

        [Fact]
        public async Task QualifiedRegistration_Consulta_ValidaCodigoMensagemECampo()
        {
            var query = new FakeQualificationQuery(Result.Success(false));

            await Check.OverloadsAsync<string?>(
                "52998224725",
                ESocialErrorCodes.Qualification,
                "O campo Value não passou na qualificação cadastral (CPF, NIS, nome e data de nascimento).",
                (b, m, c) => b.QualifiedRegistration(query, _ => "12050503735", x => x.Name, _ => new DateTime(1990, 5, 1), m, c),
                (b, m, c) => b.QualifiedRegistration(query, _ => "12050503735", x => x.Name, _ => new DateTime(1990, 5, 1), m, c));
        }

        [Fact]
        public async Task QualifiedRegistration_Qualificado_EnviaOsDadosDoTrabalhador()
        {
            var query = new FakeQualificationQuery(Result.Success(true));
            using (var source = new CancellationTokenSource())
            {
                var result = await Check.RunAsync<string?>("52998224725", b => b.QualifiedRegistration(query, _ => "12050503735", x => x.Name, _ => new DateTime(1990, 5, 1)), token: source.Token);

                Assert.True(result.IsSuccess);
                Assert.Equal("52998224725", query.Last!.Cpf);
                Assert.Equal("12050503735", query.Last.Nis);
                Assert.Equal("Ana", query.Last.Name);
                Assert.Equal(new DateTime(1990, 5, 1), query.Last.BirthDate);
                Assert.Equal(source.Token, query.Token);
            }
        }

        [Fact]
        public async Task QualifiedRegistration_FalhaNaConsultaOuNulo_TrataComoNaoQualificado()
        {
            var failing = new FakeQualificationQuery(Result.Failure<bool>("TEST.DOWN", "fora do ar"));
            var unused = new FakeQualificationQuery(Result.Success(false));

            Assert.Equal(ESocialErrorCodes.Qualification, Assert.Single((await Check.RunAsync<string?>("52998224725", b => b.QualifiedRegistration(failing, _ => null, _ => null, _ => null))).Errors).Code);
            Assert.True((await Check.RunAsync<string?>(null, b => b.QualifiedRegistration(unused, _ => null, _ => null, _ => null))).IsSuccess);
            Assert.Null(unused.Last);
        }

        [Fact]
        public void QualifiedRegistration_Nulos_Lanca()
        {
            var query = new FakeQualificationQuery(Result.Success(true));

            Check.ThrowsNull("query", () => Text().QualifiedRegistration(null!, _ => null, _ => null, _ => null));
            Check.ThrowsNull("nis", () => Text().QualifiedRegistration(query, null!, _ => null, _ => null));
            Check.ThrowsNull("name", () => Text().QualifiedRegistration(query, _ => null, null!, _ => null));
            Check.ThrowsNull("birthDate", () => Text().QualifiedRegistration(query, _ => null, _ => null, null!));
            Check.ThrowsNull("query", () => Text().QualifiedRegistration(null!, _ => null, _ => null, _ => null, _ => "m"));
        }

        [Fact]
        public void WorkerQualification_Construtor_GuardaOsCampos()
        {
            var worker = new WorkerQualification("52998224725", null, null, null);

            Assert.Equal("52998224725", worker.Cpf);
            Assert.Null(worker.Nis);
            Assert.Null(worker.Name);
            Assert.Null(worker.BirthDate);
        }

        [Fact]
        public async Task QualifiedRegistration_ContextoDeSincronizacao_NaoCapturado()
        {
            var pending = new TaskCompletionSource<Result<bool>>();
            var query = new FakeQualificationQuery(Result.Success(false)) { Pending = pending.Task };
            var context = new CountingContext();
            var previous = SynchronizationContext.Current;
            Task<Result<Box<string?>>> validation;
            SynchronizationContext.SetSynchronizationContext(context);
            try
            {
                validation = Maat.For(new Box<string?>("52998224725")).Field(x => x.Value).QualifiedRegistration(query, _ => null, _ => null, _ => null).ValidateAsync();
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(previous);
            }

            await Task.Run(() => pending.SetResult(Result.Success(true)));
            Assert.True((await validation).IsSuccess);
            Assert.Equal(0, context.Posts);
        }
    }
}
