using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Labor.ESocial;
using MaatLib.Labor.Fgts;
using MaatLib.Labor.Inss;
using MaatLib.Labor.Mte;
using MaatLib.Labor.Tests.Mte;
using MaatLib.Tables;
using Xunit;

namespace MaatLib.Labor.Tests.Documentation
{
    /// <summary>Admissão do primeiro exemplo do README.</summary>
    public sealed class Admission
    {
        public string? Cpf { get; set; } = "529.982.247-25";

        public string? Nis { get; set; } = "120.50503.73-5";

        public string? Cbo { get; set; } = "2124-05";

        public string? Category { get; set; } = "101";

        public decimal Salary { get; set; } = 3000m;

        public string State { get; set; } = "SP";

        public int WageBand { get; set; } = 1;

        public DateTime Start { get; set; } = new DateTime(2026, 7, 1);

        public DateTime? SentAt { get; set; } = new DateTime(2026, 6, 30);

        public Result<Admission> Validate() =>
            Maat.For(this)
                .Field(x => x.Cpf).Required().Cpf()
                .Field(x => x.Nis).Required().Nis()
                .Field(x => x.Cbo).Required().Cbo()
                .Field(x => x.Category).Required().WorkerCategory()
                .Field(x => x.Salary).AtLeastMinimumWage(x => x.Start).AtLeastStateWageFloor(x => x.State, x => x.WageBand, x => x.Start)
                .Field(x => x.SentAt).AdmissionSentInTime(x => x.Start)
                .Validate();
    }

    /// <summary>Porta de qualificação do exemplo de personalização do README.</summary>
    public sealed class QualificacaoCadastral : IQualificationQuery
    {
        public Task<Result<bool>> QualifyAsync(WorkerQualification worker, CancellationToken cancellationToken = default) =>
            Task.FromResult(Result.Success(worker.Nis is object));
    }

    /// <summary>Trabalhador do exemplo de qualificação cadastral do README.</summary>
    public sealed class Trabalhador
    {
        public string? Cpf { get; set; } = "52998224725";

        public string? Nis { get; set; }

        public string? Nome { get; set; } = "Ana";

        public DateTime? Nascimento { get; set; } = new DateTime(1990, 5, 1);
    }

    public class ReadmeExamplesTests
    {
        [Fact]
        public void PrimeiroUso_AdmissaoValida_Aceita() => Assert.True(new Admission().Validate().IsSuccess);

        [Fact]
        public void PrimeiroUso_SalarioAbaixoDoMinimo_MostraOErroDoReadme()
        {
            var errors = new Admission { Salary = 1500m }.Validate().Errors;

            Assert.Equal(
                "Salary: [MAAT.CLT.MINIMUM_WAGE] O campo Salary não pode ser menor que o salário mínimo (1621.00).",
                errors.Select(e => $"{e.Field}: [{e.Code}] {e.Message}").First());
            Assert.Single(errors);
        }

        [Fact]
        public void PrimeiroUso_EnvioAtrasado_FalhaNoPrazoDoS2200() =>
            Assert.Equal(ESocialErrorCodes.AdmissionDeadline, Assert.Single(new Admission { SentAt = new DateTime(2026, 7, 1) }.Validate().Errors).Code);

        [Fact]
        public void ESocial_TipoDoEvento_TemONamespaceDoReadme()
        {
            var tipo = ESocialEventType.Find("S-2200").Value;

            Assert.Same(tipo, ESocialEventType.Find("evtAdmissao").Value);
            Assert.Equal("http://www.esocial.gov.br/schema/evt/evtAdmissao/v_S_01_03_00", tipo.Namespace);
            Assert.True(new ESocialSchemaValidator(tipo).Validate(Samples.Xml("evtAdmissao")).IsSuccess);
            Assert.Equal("S-2200", new ESocialDocumentValidator(new FakeSignatureVerifier(true)).Validate(Samples.Xml("evtAdmissao")).Value.Code);
        }

        [Fact]
        public void ESocial_SequenciaDoReadme_RecusaAAlteracaoSemAdmissao()
        {
            var empregador = ESocialEventId.Generate("11.222.333/0001-81", DateTime.Now, 1).Value;
            var eventos = new[]
            {
                new ESocialEvent(ESocialEventType.Find("S-1000").Value, empregador, date: new DateTime(2026, 1, 1)),
                new ESocialEvent(ESocialEventType.Find("S-2206").Value, workerCpf: "529.982.247-25", date: new DateTime(2026, 3, 1)),
            };

            var error = Assert.Single(new ESocialEventSequence().Validate(eventos).Errors);

            Assert.Equal("Events[1]: [MAAT.ESOCIAL.REGRA_EXISTE_VINCULO] O evento S-2206 (posição 2) exige a admissão (S-2200) do trabalhador enviada antes.", $"{error.Field}: [{error.Code}] {error.Message}");
        }

        [Fact]
        public void ESocial_RegraPropria_EntraNaListaDasOficiais()
        {
            var regras = ESocialEventSequence.DefaultRules(new FixedClock(new DateTime(2026, 12, 7))).Concat(new[] { new ESocial.RejectRule("S-1005") });
            var eventos = new[] { new ESocialEvent(ESocialEventType.Find("S-1000").Value), new ESocialEvent(ESocialEventType.Find("S-1005").Value) };

            Assert.Equal("TEST.REJECT", Assert.Single(new ESocialEventSequence(regras).Validate(eventos).Errors).Code);
        }

        [Fact]
        public void Calculos_Inss_ConferemComOReadme()
        {
            var junho = new DateTime(2026, 6, 1);

            Assert.Equal("120.50503.73-5", Nis.Create("120.50503.73-5").Value.Format());
            Assert.Equal(248.60m, EmployeeContribution.Calculate(3000m, junho).Value);
            Assert.Equal(8475.55m, EmployeeContribution.Ceiling(junho).Value);
            var patronal = EmployerContribution.Calculate(10000m, ratRate: 2m, fap: 1.5m, thirdPartyRate: 5.8m).Value;
            Assert.Equal(new[] { 2000m, 3m, 300m, 580m }, new[] { patronal.Company, patronal.AdjustedRat, patronal.Rat, patronal.ThirdParties });
            Assert.Equal(5.8m, ThirdPartyCode.Create("0115").Value.Rate);
            Assert.True(Fpas.IsValid("515"));
            Assert.Equal(178.31m, IndividualContribution.Calculate(3000m, IndividualPlan.Simplified, junho).Value);
            Assert.Equal(880m, ServiceWithholding.Calculate(10000m, deductions: 2000m, payrollRelief: false).Value);
        }

        [Fact]
        public void Calculos_FgtsEMte_ConferemComOReadme()
        {
            Assert.Equal(20m, FgtsCalculator.Deposit(1000m, WorkerCategory.Create("103").Value).Value);
            Assert.Equal(2000m, FgtsCalculator.TerminationFine(10000m, FgtsTerminationType.Agreement).Value);
            Assert.Equal(new DateTime(2026, 12, 18), FgtsDueDate.For(new DateTime(2026, 11, 1)));
            Assert.True(FgtsIncidence.IsCompatible("12", "5001"));

            Assert.Equal("Analista de desenvolvimento de sistemas", Cbo.Create("2124-05").Value.Title);
            var turno = WorkShift.Create(new DateTime(2026, 3, 2, 22, 0, 0), new DateTime(2026, 3, 3, 5, 0, 0)).Value;
            Assert.Equal(TimeSpan.FromHours(7), NightWork.Hours(turno, NightWorkKind.Urban));
            Assert.Equal(TimeSpan.FromHours(8), NightWork.ReducedHours(turno));
            Assert.Equal(TimeSpan.FromHours(7), WorkJourney.Check(new[] { turno }).Value.Total);
            Assert.Equal(1, AfdFile.Validate(TimeClockFileTests.Afd(TimeClockFileTests.Marking(1)), RepType.RepC).Value);
            Assert.Equal(new[] { 6, 7 }, new[] { Quotas.MinimumApprentices(101), Quotas.RequiredDisabledEmployees(201) });
            Assert.Equal(24, Vacation.EntitledDays(10));
            Assert.Equal(4000m, Vacation.Pay(3000m, 30).Value);
            Assert.Equal(10, ThirteenthSalary.Months(2026, new DateTime(2026, 3, 17), null));
            Assert.Equal(new DateTime(2027, 3, 10), OccupationalHealth.PeriodicExamDue(new DateTime(2026, 3, 10), exposedToRisks: true));
        }

        [Fact]
        public void Calculos_ESocial_ConferemComOReadme()
        {
            Assert.Equal("ID1112223330000002026120708000000001", ESocialEventId.Generate("11.222.333/0001-81", new DateTime(2026, 12, 7, 8, 0, 0), 1).Value.Value);
            Assert.Equal(new DateTime(2026, 3, 13), ESocialDeadlines.Periodic(new DateTime(2026, 2, 1)));
            Assert.Equal(new DateTime(2026, 4, 6), ESocialDeadlines.Cat(new DateTime(2026, 4, 2), death: false));
            Assert.Equal(1, HarmfulAgent.Create("01.01.001").Value.Group);
            Assert.False(TerminationReason.Create("11").Value.EndsContract);
        }

        [Fact]
        public void Tabelas_ProvedorComFallback_UsaATabelaDoErp()
        {
            var banco = new MapTableProvider().With("pisos-estaduais", "uf;faixa;inicio;fim;valor\nRJ;1;2026-01-01;;1700.00");
            var tables = new LaborTables(new FallbackTableProvider(banco, LaborTables.EmbeddedProvider));

            Assert.Equal(1700m, tables.FindStateWageFloor("RJ", 1, new DateTime(2026, 6, 1)).Value);
            Assert.Equal(248.60m, EmployeeContribution.Calculate(3000m, new DateTime(2026, 6, 1), tables).Value);
        }

        [Fact]
        public void Personalizacao_MensagemECodigoProprios_SubstituemOsPadroes()
        {
            var error = Assert.Single(Maat.For(new Admission { Nis = "12050503736" }).Field(x => x.Nis).Nis("NIS {field} inválido", "ERP.NIS").Validate().Errors);

            Assert.Equal(new Error("ERP.NIS", "NIS Nis inválido", "Nis"), error);
            Assert.Equal(
                "Salário de 1500 abaixo do mínimo",
                Assert.Single(Maat.For(new Admission { Salary = 1500m }).Field(x => x.Salary).AtLeastMinimumWage(x => x.Start, x => $"Salário de {x.Salary} abaixo do mínimo").Validate().Errors).Message);
        }

        [Fact]
        public async Task Personalizacao_PortaDeQualificacao_RecusaSemNis()
        {
            var result = await Maat.For(new Trabalhador())
                .Field(x => x.Cpf).QualifiedRegistration(new QualificacaoCadastral(), x => x.Nis, x => x.Nome, x => x.Nascimento)
                .ValidateAsync();

            Assert.Equal(ESocialErrorCodes.Qualification, Assert.Single(result.Errors).Code);
        }
    }
}
