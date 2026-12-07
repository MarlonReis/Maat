using System;
using System.Collections.Generic;
using System.Linq;
using MaatLib.Labor.ESocial;
using MaatLib.Labor.ESocial.Rules;
using Xunit;

namespace MaatLib.Labor.Tests.ESocial
{
    /// <summary>Regra escrita à mão: recusa os eventos do código informado.</summary>
    public sealed class RejectRule : IESocialEventRule
    {
        private readonly string code;

        public RejectRule(string code) => this.code = code;

        public string Code => "TEST.REJECT";

        public string DefaultMessage => "Recusado {0} na posição {1}.";

        public bool Accepts(ESocialEvent current, ESocialHistory history) => current.Type.Code != code;
    }

    public class SequenceTests
    {
        internal const string Worker = "529.982.247-25";

        internal const string OtherWorker = "111.444.777-35";

        internal static readonly FixedClock Today = new FixedClock(new DateTime(2026, 12, 7));

        private static int sequence;

        internal static ESocialEventId Id(string employer = "11.222.333/0001-81") =>
            ESocialEventId.Generate(employer, new DateTime(2026, 1, 1, 8, 0, 0), ++sequence % 99999 + 1).Value;

        internal static ESocialEvent Event(string code, string? cpf = null, string? date = null, string? period = null, bool death = false, ESocialEventId? id = null) =>
            new ESocialEvent(
                ESocialEventType.Find(code).Value,
                id,
                cpf,
                date is null ? (DateTime?)null : DateTime.Parse(date, System.Globalization.CultureInfo.InvariantCulture),
                period is null ? (DateTime?)null : DateTime.Parse(period + "-01", System.Globalization.CultureInfo.InvariantCulture),
                death);

        internal static ESocialEvent Employer(ESocialEventId? id = null) => Event("S-1000", date: "2026-01-15", id: id);

        internal static ESocialEvent Admission(string cpf = Worker) => Event("S-2200", cpf, "2026-02-01");

        private static Result<ESocialHistory> Run(params ESocialEvent[] events) => new ESocialEventSequence(ESocialEventSequence.DefaultRules(Today)).Validate(events);

        private static void Valid(params ESocialEvent[] events)
        {
            var result = Run(events);
            Assert.True(result.IsSuccess, result.IsSuccess ? string.Empty : result.Errors[0].ToString());
        }

        private static void Invalid(string code, int position, params ESocialEvent[] events)
        {
            var error = Assert.Single(Run(events).Errors);
            Assert.Equal(code, error.Code);
            Assert.Equal("Events[" + (position - 1).ToString(System.Globalization.CultureInfo.InvariantCulture) + "]", error.Field);
        }

        [Fact]
        public void DefaultRules_Relogio_TrazAsTrezeRegrasOficiais()
        {
            var rules = ESocialEventSequence.DefaultRules(Today);

            Assert.Equal(
                new[]
                {
                    "REGRA_EXISTE_INFO_EMPREGADOR", "REGRA_VALIDA_ID_EVENTO", "REGRA_CONTROLE_DUPLICIDADE", "REGRA_VALIDA_TRABALHADOR_BASE_CPF",
                    "REGRA_EXISTE_VINCULO", "REGRA_VINCULO_ATIVO_NA_DTEVENTO", "REGRA_EXISTE_EVENTO_DESLIGAMENTO", "REGRA_EVENTO_POSTERIOR_CAT_OBITO",
                    "REGRA_VALIDA_DT_FUTURA", "REGRA_VALIDA_PERIODO_APURACAO", "REGRA_ENVIO_PROC_FECHAMENTO", "REGRA_VALIDA_FECHAMENTO_FOPAG",
                    "REGRA_REABERTURA_VALIDA_PERIODO_APURACAO",
                },
                rules.Select(rule => rule.Code.Replace("MAAT.ESOCIAL.", string.Empty)));
            Assert.All(rules, rule => Assert.Contains("{0} (posição {1})", rule.DefaultMessage));
            Check.ThrowsNull("clock", () => ESocialEventSequence.DefaultRules(null!));
        }

        [Fact]
        public void Validate_SequenciaCompleta_MontaOHistorico()
        {
            var employerId = Id();
            var result = Run(
                Employer(employerId),
                Event("S-1005", id: Id()),
                Admission(),
                Event("S-2206", Worker, "2026-03-01"),
                Event("S-1200", Worker, period: "2026-03"),
                Event("S-1299", period: "2026-03"),
                Event("S-1298", period: "2026-03"),
                Event("S-1200", Worker, period: "2026-03"),
                Event("S-1299", period: "2026-03"),
                Event("S-2299", Worker, "2026-05-31"),
                Event("S-2298", Worker, "2026-06-10"),
                Event("S-2206", Worker, "2026-07-01"),
                Event("S-2210", Worker, "2026-08-01", death: true));

            var history = result.Value;
            Assert.Equal(13, history.Count);
            Assert.True(history.HasEmployer);
            Assert.Equal(employerId, history.EmployerId);
            Assert.Equal(new DateTime(2026, 1, 15), history.EmployerStart);
            Assert.True(history.Contains(employerId));
            Assert.False(history.Contains(ESocialEventId.Create(EventIdTests.Valid).Value));
            Assert.True(history.IsAdmitted("52998224725"));
            Assert.False(history.IsAdmitted("11144477735"));
            Assert.False(history.TryGetTermination("52998224725", out _));
            Assert.True(history.TryGetDeath("52998224725", out var death));
            Assert.Equal(new DateTime(2026, 8, 1), death);
            Assert.True(history.IsClosed(new DateTime(2026, 3, 20)));
            Assert.False(history.IsClosed(new DateTime(2026, 4, 1)));
        }

        [Fact]
        public void Validate_SemEventos_DevolveHistoricoVazio()
        {
            var history = Run().Value;

            Assert.Equal(0, history.Count);
            Assert.False(history.HasEmployer);
            Assert.Null(history.EmployerId);
            Assert.Null(history.EmployerStart);
        }

        [Fact]
        public void Validate_ConstrutorPadrao_UsaODiaDeHoje() =>
            Assert.True(new ESocialEventSequence().Validate(new[] { Employer(), Event("S-2210", Worker, DateTime.Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)) }).IsSuccess);

        [Fact]
        public void Validate_RegraRecusada_MontaAMensagemComEventoEPosicao()
        {
            var result = new ESocialEventSequence(new IESocialEventRule[] { new RejectRule("S-1005"), new RegraExisteInfoEmpregador() })
                .Validate(new[] { Employer(), Event("S-1010"), Event("S-1005") });

            Assert.Equal(new Error("TEST.REJECT", "Recusado S-1005 na posição 3.", "Events[2]"), Assert.Single(result.Errors));
        }

        [Fact]
        public void Validate_RegrasOficiais_UsamAMensagemDoLeiaute() =>
            Assert.Equal(
                new Error(ESocialErrorCodes.RegraExisteInfoEmpregador, "O evento S-2200 (posição 1) exige as informações do empregador (S-1000) enviadas antes.", "Events[0]"),
                Assert.Single(Run(Admission()).Errors));

        [Fact]
        public void Validate_EventoRecusado_NaoEntraNoHistorico()
        {
            var result = new ESocialEventSequence(new IESocialEventRule[] { new RejectRule("S-2200"), new RegraExisteVinculo() })
                .Validate(new[] { Admission(), Event("S-2206", Worker, "2026-03-01") });

            Assert.Equal(new[] { "TEST.REJECT", ESocialErrorCodes.RegraExisteVinculo }, result.Errors.Select(error => error.Code));
        }

        [Fact]
        public void Validate_EventoComDuasViolacoes_ApontaAsDuas() =>
            Assert.Equal(
                new[] { ESocialErrorCodes.RegraExisteInfoEmpregador, ESocialErrorCodes.RegraValidaTrabalhadorBaseCpf },
                Run(Event("S-2200", "123.456.789-00", "2026-02-01")).Errors.Select(error => error.Code));

        [Fact]
        public void Validate_SemRegras_AceitaTudo()
        {
            var first = Id();
            var history = new ESocialEventSequence(Array.Empty<IESocialEventRule>()).Validate(new[]
            {
                Event("S-1000", date: "2026-02-01"),
                Event("S-1000", date: "2026-03-01", id: first),
                Event("S-1000", date: "2026-04-01", id: Id()),
                Event("S-2210", Worker, "2026-05-01"),
                Event("S-2206", Worker, "2026-05-02"),
            }).Value;

            Assert.Equal(first, history.EmployerId);
            Assert.Equal(new DateTime(2026, 2, 1), history.EmployerStart);
            Assert.False(history.TryGetDeath("52998224725", out _));
            Assert.False(history.IsAdmitted("52998224725"));
        }

        [Fact]
        public void Validate_Nulos_Lanca()
        {
            Check.ThrowsNull("rules", () => new ESocialEventSequence(null!));
            Check.ThrowsNull("rules", () => new ESocialEventSequence(new IESocialEventRule[] { null! }));
            Check.ThrowsNull("events", () => new ESocialEventSequence().Validate(null!));
            Check.ThrowsNull("events", () => new ESocialEventSequence().Validate(new ESocialEvent[] { null! }));
        }

        [Fact]
        public void Accepts_Nulos_Lanca()
        {
            var history = Run().Value;
            var rule = new RegraExisteInfoEmpregador();

            Check.ThrowsNull("current", () => rule.Accepts(null!, history));
            Check.ThrowsNull("history", () => rule.Accepts(Employer(), null!));
            Check.ThrowsNull("clock", () => new RegraValidaDtFutura(null!));
            Check.ThrowsNull("clock", () => new RegraValidaPeriodoApuracao(null!));
        }

        [Fact]
        public void Event_Construtor_NormalizaOsCampos()
        {
            var id = Id();
            var current = new ESocialEvent(ESocialEventType.Find("S-1200").Value, id, "529.982.247-25", new DateTime(2026, 3, 10, 15, 0, 0), new DateTime(2026, 3, 20), true);

            Assert.Equal("S-1200", current.Type.Code);
            Assert.Equal(id, current.Id);
            Assert.Equal("52998224725", current.WorkerCpf);
            Assert.Equal(new DateTime(2026, 3, 10), current.Date);
            Assert.Equal(new DateTime(2026, 3, 1), current.Period);
            Assert.True(current.Death);
            Check.ThrowsNull("type", () => new ESocialEvent(null!));
        }

        [Fact]
        public void Event_SemOpcionais_FicaNulo()
        {
            var current = new ESocialEvent(ESocialEventType.Find("S-1000").Value);

            Assert.Null(current.Id);
            Assert.Null(current.WorkerCpf);
            Assert.Null(current.Date);
            Assert.Null(current.Period);
            Assert.False(current.Death);
        }

        [Fact]
        public void RegraExisteInfoEmpregador_SemS1000_Recusa()
        {
            Valid(Employer(), Event("S-1005"));
            Invalid(ESocialErrorCodes.RegraExisteInfoEmpregador, 1, Event("S-1005"));
        }

        [Fact]
        public void RegraValidaIdEvento_InscricaoDiferente_Recusa()
        {
            var employer = Employer(Id());

            Valid(employer, Event("S-1005", id: Id("11.222.333/0002-62")));
            Valid(Employer(), Event("S-1005", id: Id("11.444.777/0001-61")));
            Valid(employer, Event("S-1005"));
            Invalid(ESocialErrorCodes.RegraValidaIdEvento, 2, employer, Event("S-1005", id: Id("11.444.777/0001-61")));
            Invalid(ESocialErrorCodes.RegraValidaIdEvento, 2, employer, Event("S-1005", id: Id(Worker)));
            Invalid(ESocialErrorCodes.RegraValidaIdEvento, 2, Employer(Id(Worker)), Event("S-1005", id: Id(OtherWorker)));
        }

        [Fact]
        public void RegraControleDuplicidade_IdRepetido_Recusa()
        {
            var id = Id();

            Invalid(ESocialErrorCodes.RegraControleDuplicidade, 2, Employer(id), Event("S-1005", id: id));
            Valid(Employer(id), Event("S-1005", id: Id()));
        }

        [Fact]
        public void RegraValidaTrabalhadorBaseCpf_CpfInvalido_Recusa()
        {
            Invalid(ESocialErrorCodes.RegraValidaTrabalhadorBaseCpf, 2, Employer(), Event("S-2200", "529.982.247-26", "2026-02-01"));
            Valid(Employer(), Event("S-1005"));
        }

        [Theory]
        [InlineData("S-2205")]
        [InlineData("S-2206")]
        [InlineData("S-2230")]
        [InlineData("S-2299")]
        public void RegraExisteVinculo_SemAdmissao_Recusa(string code)
        {
            Invalid(ESocialErrorCodes.RegraExisteVinculo, 2, Employer(), Event(code, Worker, "2026-03-01"));
            Invalid(ESocialErrorCodes.RegraExisteVinculo, 3, Employer(), Admission(OtherWorker), Event(code, Worker, "2026-03-01"));
            Invalid(ESocialErrorCodes.RegraExisteVinculo, 3, Employer(), Admission(), Event(code, date: "2026-03-01"));
            Valid(Employer(), Admission(), Event(code, Worker, "2026-03-01"));
        }

        [Fact]
        public void RegraExisteVinculo_OutrosEventos_NaoExigemAdmissao() => Valid(Employer(), Event("S-2220", Worker, "2026-03-01"));

        [Theory]
        [InlineData("S-2205")]
        [InlineData("S-2206")]
        [InlineData("S-2230")]
        [InlineData("S-2299")]
        public void RegraVinculoAtivoNaDtevento_DepoisDoDesligamento_Recusa(string code)
        {
            var terminated = new[] { Employer(), Admission(), Event("S-2299", Worker, "2026-05-31") };

            Invalid(ESocialErrorCodes.RegraVinculoAtivoNaDtevento, 4, terminated.Concat(new[] { Event(code, Worker, "2026-06-01") }).ToArray());
            Valid(terminated.Concat(new[] { Event(code, Worker, "2026-05-31") }).ToArray());
            Valid(terminated.Concat(new[] { Event(code, Worker) }).ToArray());
        }

        [Fact]
        public void RegraVinculoAtivoNaDtevento_OutroTrabalhadorOuOutroEvento_Aceita()
        {
            Valid(Employer(), Admission(), Admission(OtherWorker), Event("S-2299", Worker, "2026-05-31"), Event("S-2206", OtherWorker, "2026-06-01"));
            Valid(Employer(), Admission(), Event("S-2299", Worker, "2026-05-31"), Event("S-2220", Worker, "2026-06-01"));
        }

        [Fact]
        public void RegraExisteEventoDesligamento_ReintegracaoSemDesligamento_Recusa()
        {
            Invalid(ESocialErrorCodes.RegraExisteEventoDesligamento, 3, Employer(), Admission(), Event("S-2298", Worker, "2026-06-10"));
            Invalid(ESocialErrorCodes.RegraExisteEventoDesligamento, 4, Employer(), Admission(), Event("S-2299", Worker, "2026-05-31"), Event("S-2298", date: "2026-06-10"));
            Valid(Employer(), Admission(), Event("S-2299", Worker, "2026-05-31"), Event("S-2298", Worker, "2026-06-10"));
        }

        [Fact]
        public void RegraExisteEventoDesligamento_Reintegrado_VoltaAoVinculo() =>
            Invalid(
                ESocialErrorCodes.RegraExisteEventoDesligamento,
                5,
                Employer(),
                Admission(),
                Event("S-2299", Worker, "2026-05-31"),
                Event("S-2298", Worker, "2026-06-10"),
                Event("S-2298", Worker, "2026-06-11"));

        [Fact]
        public void RegraEventoPosteriorCatObito_EventoDepoisDoObito_Recusa()
        {
            var death = new[] { Employer(), Admission(), Event("S-2210", Worker, "2026-04-10", death: true) };

            Invalid(ESocialErrorCodes.RegraEventoPosteriorCatObito, 4, death.Concat(new[] { Event("S-2206", Worker, "2026-04-11") }).ToArray());
            Valid(death.Concat(new[] { Event("S-2206", Worker, "2026-04-10") }).ToArray());
            Valid(death.Concat(new[] { Event("S-2299", Worker, "2026-04-11") }).ToArray());
            Valid(death.Concat(new[] { Event("S-3000", Worker, "2026-04-11") }).ToArray());
            Valid(death.Concat(new[] { Event("S-2206", Worker) }).ToArray());
            Valid(death.Concat(new[] { Event("S-2220", OtherWorker, "2026-04-11") }).ToArray());
            Valid(death.Concat(new[] { Event("S-1005", date: "2026-04-11") }).ToArray());
        }

        [Fact]
        public void RegraEventoPosteriorCatObito_CatSemObito_Aceita() =>
            Valid(Employer(), Admission(), Event("S-2210", Worker, "2026-04-10"), Event("S-2206", Worker, "2026-04-11"));

        [Theory]
        [InlineData("S-2210")]
        [InlineData("S-2220")]
        [InlineData("S-2240")]
        public void RegraValidaDtFutura_EventoDeSstNoFuturo_Recusa(string code)
        {
            Invalid(ESocialErrorCodes.RegraValidaDtFutura, 2, Employer(), Event(code, Worker, "2026-12-08"));
            Valid(Employer(), Event(code, Worker, "2026-12-07"));
            Valid(Employer(), Event(code, Worker));
        }

        [Fact]
        public void RegraValidaDtFutura_OutroEvento_Aceita() => Valid(Employer(), Event("S-2200", Worker, "2026-12-08"));

        [Fact]
        public void RegraValidaPeriodoApuracao_PeriodoForaDoIntervalo_Recusa()
        {
            Invalid(ESocialErrorCodes.RegraValidaPeriodoApuracao, 2, Employer(), Event("S-1200", Worker, period: "2027-01"));
            Invalid(ESocialErrorCodes.RegraValidaPeriodoApuracao, 2, Employer(), Event("S-1200", Worker, period: "2025-12"));
            Valid(Employer(), Event("S-1200", Worker, period: "2026-12"));
            Valid(Employer(), Event("S-1200", Worker, period: "2026-01"));
            Valid(Event("S-1000"), Event("S-1200", Worker, period: "2020-01"));
            Valid(Employer(), Event("S-1200", Worker));
        }

        [Theory]
        [InlineData("S-1200")]
        [InlineData("S-1202")]
        [InlineData("S-1207")]
        [InlineData("S-1210")]
        [InlineData("S-1260")]
        [InlineData("S-1270")]
        [InlineData("S-1280")]
        public void RegraEnvioProcFechamento_PeriodoFechado_Recusa(string code)
        {
            Invalid(ESocialErrorCodes.RegraEnvioProcFechamento, 3, Employer(), Event("S-1299", period: "2026-03"), Event(code, period: "2026-03"));
            Valid(Employer(), Event("S-1299", period: "2026-03"), Event(code, period: "2026-04"));
            Valid(Employer(), Event("S-1299", period: "2026-03"), Event(code));
            Valid(Employer(), Event("S-1299", period: "2026-03"), Event("S-1298", period: "2026-03"), Event(code, period: "2026-03"));
        }

        [Fact]
        public void RegraEnvioProcFechamento_EventoNaoPeriodico_Aceita() =>
            Valid(Employer(), Event("S-1299", period: "2026-03"), Event("S-5001", period: "2026-03"));

        [Fact]
        public void RegraValidaFechamentoFopag_PeriodoJaFechado_Recusa()
        {
            Invalid(ESocialErrorCodes.RegraValidaFechamentoFopag, 3, Employer(), Event("S-1299", period: "2026-03"), Event("S-1299", period: "2026-03"));
            Valid(Employer(), Event("S-1299", period: "2026-03"), Event("S-1299", period: "2026-04"));
            Valid(Employer(), Event("S-1299", period: "2026-03"), Event("S-1299"));
        }

        [Fact]
        public void RegraReaberturaValidaPeriodoApuracao_PeriodoAberto_Recusa()
        {
            Invalid(ESocialErrorCodes.RegraReaberturaValidaPeriodoApuracao, 2, Employer(), Event("S-1298", period: "2026-03"));
            Invalid(ESocialErrorCodes.RegraReaberturaValidaPeriodoApuracao, 3, Employer(), Event("S-1299", period: "2026-03"), Event("S-1298"));
            Invalid(ESocialErrorCodes.RegraReaberturaValidaPeriodoApuracao, 3, Employer(), Event("S-1299", period: "2026-03"), Event("S-1298", period: "2026-04"));
            Valid(Employer(), Event("S-1299", period: "2026-03"), Event("S-1298", period: "2026-03"));
        }

        [Fact]
        public void Rules_MensagemDeCadaRegra_DescreveAViolacao()
        {
            var messages = ESocialEventSequence.DefaultRules(Today).ToDictionary(rule => rule.Code, rule => rule.DefaultMessage);

            Assert.Equal("O evento {0} (posição {1}) repete o Id de um evento já enviado.", messages[ESocialErrorCodes.RegraControleDuplicidade]);
            Assert.Equal("O evento {0} (posição {1}) reabre um período que não está fechado.", messages[ESocialErrorCodes.RegraReaberturaValidaPeriodoApuracao]);
            Assert.Equal(13, new HashSet<string>(messages.Values).Count);
        }
    }
}
