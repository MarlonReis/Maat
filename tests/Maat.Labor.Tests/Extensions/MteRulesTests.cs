using System;
using System.Collections.Generic;
using MaatLib.Labor.Mte;
using MaatLib.Labor.Tests.Mte;
using Xunit;

namespace MaatLib.Labor.Tests.Extensions
{
    public class MteRulesTests
    {
        private static readonly DateTime June2026 = new DateTime(2026, 6, 10);

        private static readonly DateTime June2023 = new DateTime(2023, 6, 1);

        private static readonly FixedClock Today = new FixedClock(new DateTime(2026, 12, 7));

        private static IRuleBuilder<Box<decimal>, decimal> Money() => Maat.For(new Box<decimal>(1m)).Field(x => x.Value);

        private static IRuleBuilder<Box<DateTime?>, DateTime?> Date() => Maat.For(new Box<DateTime?>(null)).Field(x => x.Value);

        [Fact]
        public void Cbo_Codigo_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("2124-05", b => b.Cbo());
            Check.Valid<string?>(null, b => b.Cbo());
            Check.Overloads<string?>("999999", CboErrorCodes.Invalid, "O campo Value deve ser uma ocupação de 6 dígitos da CBO 2002.", (b, m, c) => b.Cbo(m, c), (b, m, c) => b.Cbo(m, c));
        }

        [Fact]
        public void CboAllowedFor_Cargo_ValidaCodigoMensagemECampo()
        {
            IEnumerable<string> allowed = new[] { "2124-05", "212410" };

            Check.Valid<string?>("212405", b => b.CboAllowedFor(_ => allowed));
            Check.Valid<string?>("2124-10", b => b.CboAllowedFor(_ => allowed));
            Check.Valid<string?>(null, b => b.CboAllowedFor(_ => allowed));
            Check.Valid<string?>("411010", b => b.CboAllowedFor(_ => null));
            Check.Valid<string?>("411010", b => b.CboAllowedFor(_ => Array.Empty<string>()));
            Check.Overloads<string?>(
                "411010",
                CboErrorCodes.Incompatible,
                "O campo Value deve ser uma CBO compatível com o cargo (212405, 212410).",
                (b, m, c) => b.CboAllowedFor(_ => allowed, m, c),
                (b, m, c) => b.CboAllowedFor(_ => allowed, m, c));
            Check.ThrowsNull("allowed", () => Maat.For(new Box<string?>(null)).Field(x => x.Value).CboAllowedFor(null!));
            Check.ThrowsNull("allowed", () => Maat.For(new Box<string?>(null)).Field(x => x.Value).CboAllowedFor(null!, _ => "m"));
        }

        [Fact]
        public void AtLeastMinimumWage_Salario_ValidaCodigoMensagemECampo()
        {
            Check.Valid(1621m, b => b.AtLeastMinimumWage(_ => June2026));
            Check.Valid(1m, b => b.AtLeastMinimumWage(_ => June2023));
            Check.Overloads(1620.99m, CltErrorCodes.MinimumWage, "O campo Value não pode ser menor que o salário mínimo (1621.00).", (b, m, c) => b.AtLeastMinimumWage(_ => June2026, m, c), (b, m, c) => b.AtLeastMinimumWage(_ => June2026, m, c));
            Check.ThrowsNull("competence", () => Money().AtLeastMinimumWage(null!));
            Check.ThrowsNull("competence", () => Money().AtLeastMinimumWage(null!, _ => "m"));
        }

        [Fact]
        public void AtLeastStateWageFloor_Salario_ValidaCodigoMensagemECampo()
        {
            Check.Valid(1874.36m, b => b.AtLeastStateWageFloor(_ => "SP", _ => 1, _ => June2026));
            Check.Valid(1m, b => b.AtLeastStateWageFloor(_ => null, _ => 1, _ => June2026));
            Check.Valid(1m, b => b.AtLeastStateWageFloor(_ => "RJ", _ => 1, _ => June2026));
            Check.InvalidWithOther(2000m, b => b.AtLeastStateWageFloor(_ => "PR", _ => 3, _ => June2026), CltErrorCodes.StateWageFloor, 0m);
            Check.Overloads(
                1874.35m,
                CltErrorCodes.StateWageFloor,
                "O campo Value não pode ser menor que o piso salarial estadual (1874.36).",
                (b, m, c) => b.AtLeastStateWageFloor(_ => "SP", _ => 1, _ => June2026, m, c),
                (b, m, c) => b.AtLeastStateWageFloor(_ => "SP", _ => 1, _ => June2026, m, c));
            Check.ThrowsNull("state", () => Money().AtLeastStateWageFloor(null!, _ => 1, _ => June2026));
            Check.ThrowsNull("band", () => Money().AtLeastStateWageFloor(_ => "SP", null!, _ => June2026));
            Check.ThrowsNull("competence", () => Money().AtLeastStateWageFloor(_ => "SP", _ => 1, null!));
            Check.ThrowsNull("state", () => Money().AtLeastStateWageFloor(null!, _ => 1, _ => June2026, _ => "m"));
        }

        [Fact]
        public void ApprenticeQuota_Aprendizes_ValidaCodigoMensagemECampo()
        {
            Check.Valid(5, b => b.ApprenticeQuota(_ => 100));
            Check.Valid(15, b => b.ApprenticeQuota(_ => 100));
            Check.InvalidWithOther(16, b => b.ApprenticeQuota(_ => 100), CltErrorCodes.ApprenticeQuota, 0);
            Check.Overloads(4, CltErrorCodes.ApprenticeQuota, "O campo Value deve ficar na cota de aprendizes (5 a 15).", (b, m, c) => b.ApprenticeQuota(_ => 100, m, c), (b, m, c) => b.ApprenticeQuota(_ => 100, m, c));
            Check.ThrowsNull("employees", () => Maat.For(new Box<int>(1)).Field(x => x.Value).ApprenticeQuota(null!));
            Check.ThrowsNull("employees", () => Maat.For(new Box<int>(1)).Field(x => x.Value).ApprenticeQuota(null!, _ => "m"));
        }

        [Fact]
        public void DisabilityQuota_PessoasComDeficiencia_ValidaCodigoMensagemECampo()
        {
            Check.Valid(7, b => b.DisabilityQuota(_ => 201));
            Check.Valid(0, b => b.DisabilityQuota(_ => 99));
            Check.Overloads(6, CltErrorCodes.DisabilityQuota, "O campo Value deve atingir a cota de pessoas com deficiência ou reabilitadas (7).", (b, m, c) => b.DisabilityQuota(_ => 201, m, c), (b, m, c) => b.DisabilityQuota(_ => 201, m, c));
            Check.ThrowsNull("employees", () => Maat.For(new Box<int>(1)).Field(x => x.Value).DisabilityQuota(null!));
            Check.ThrowsNull("employees", () => Maat.For(new Box<int>(1)).Field(x => x.Value).DisabilityQuota(null!, _ => "m"));
        }

        private static IEnumerable<WorkShift> Shifts(params WorkShift[] shifts) => shifts;

        [Fact]
        public void WithinDailyLimit_Turnos_ValidaCodigoMensagemECampo()
        {
            Check.Valid<IEnumerable<WorkShift>?>(Shifts(JourneyTests.Shift(2, 8, 18)), b => b.WithinDailyLimit());
            Check.Valid<IEnumerable<WorkShift>?>(Shifts(JourneyTests.Shift(2, 14, 22), JourneyTests.Shift(3, 8, 16)), b => b.WithinDailyLimit());
            Check.Valid<IEnumerable<WorkShift>?>(null, b => b.WithinDailyLimit());
            Check.Overloads<IEnumerable<WorkShift>?>(
                Shifts(JourneyTests.Shift(2, 8, 19)),
                CltErrorCodes.DailyLimit,
                "O campo Value tem jornada diária acima de 8 horas mais 2 horas extras.",
                (b, m, c) => b.WithinDailyLimit(m, c),
                (b, m, c) => b.WithinDailyLimit(m, c));
            Check.Invalid<IEnumerable<WorkShift>?>(Shifts(JourneyTests.Shift(2, 13, 0, 2, 23, 30), JourneyTests.Shift(3, 8, 16)), b => b.WithinDailyLimit(), CltErrorCodes.DailyLimit);
        }

        [Fact]
        public void WithinWeeklyLimit_Turnos_ValidaCodigoMensagemECampo()
        {
            Check.Valid<IEnumerable<WorkShift>?>(Shifts(JourneyTests.Shift(2, 8, 19)), b => b.WithinWeeklyLimit());
            Check.Valid<IEnumerable<WorkShift>?>(Shifts(JourneyTests.Shift(2, 8, 16)), b => b.WithinWeeklyLimit());
            Check.Valid<IEnumerable<WorkShift>?>(null, b => b.WithinWeeklyLimit());
            Check.Overloads<IEnumerable<WorkShift>?>(
                JourneyTests.Week(6, 8),
                CltErrorCodes.WeeklyLimit,
                "O campo Value tem jornada semanal normal acima de 44 horas.",
                (b, m, c) => b.WithinWeeklyLimit(m, c),
                (b, m, c) => b.WithinWeeklyLimit(m, c));
        }

        [Fact]
        public void RestBetweenShifts_Turnos_ValidaCodigoMensagemECampo()
        {
            Check.Valid<IEnumerable<WorkShift>?>(JourneyTests.Week(6, 8), b => b.RestBetweenShifts());
            Check.Valid<IEnumerable<WorkShift>?>(null, b => b.RestBetweenShifts());
            Check.Overloads<IEnumerable<WorkShift>?>(
                Shifts(JourneyTests.Shift(2, 14, 22), JourneyTests.Shift(3, 8, 16)),
                CltErrorCodes.RestBetweenShifts,
                "O campo Value tem intervalo menor que 11 horas entre duas jornadas.",
                (b, m, c) => b.RestBetweenShifts(m, c),
                (b, m, c) => b.RestBetweenShifts(m, c));
        }

        [Fact]
        public void AfdFile_Arquivo_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>(TimeClockFileTests.Afd(TimeClockFileTests.Marking(1)), b => b.AfdFile(RepType.RepC));
            Check.Valid<string?>(TimeClockFileTests.Afd(TimeClockFileTests.RepPMarking(1)), b => b.AfdFile(RepType.RepP));
            Check.Valid<string?>(null, b => b.AfdFile(RepType.RepC));
            Check.InvalidWithOther<string?>(TimeClockFileTests.Afd(TimeClockFileTests.Marking(1)), b => b.AfdFile(RepType.RepP), CltErrorCodes.TimeClockFile, null);
            Check.Overloads<string?>(
                "invalido",
                CltErrorCodes.TimeClockFile,
                "O campo Value deve ser um AFD no leiaute da Portaria MTP 671/2021.",
                (b, m, c) => b.AfdFile(RepType.RepC, m, c),
                (b, m, c) => b.AfdFile(RepType.RepC, m, c));
        }

        [Fact]
        public void AejFile_Arquivo_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("01|a\n99|2", b => b.AejFile());
            Check.Valid<string?>(null, b => b.AejFile());
            Check.Overloads<string?>("01|a", CltErrorCodes.JourneyFile, "O campo Value deve ser um AEJ no leiaute da Portaria MTP 671/2021.", (b, m, c) => b.AejFile(m, c), (b, m, c) => b.AejFile(m, c));
        }

        [Fact]
        public void PeriodicExamUpToDate_UltimoExame_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value indica exame periódico vencido (NR-7).";

            Check.Valid<DateTime?>(new DateTime(2025, 12, 7, 18, 0, 0), b => b.PeriodicExamUpToDate(_ => true, Today));
            Check.Valid<DateTime?>(new DateTime(2024, 12, 7), b => b.PeriodicExamUpToDate(_ => false, Today));
            Check.Valid<DateTime?>(null, b => b.PeriodicExamUpToDate(_ => true, Today));
            Check.Valid<DateTime?>(DateTime.Today.AddYears(-1), b => b.PeriodicExamUpToDate(_ => true));
            Check.InvalidWithOther<DateTime?>(new DateTime(2024, 12, 6), b => b.PeriodicExamUpToDate(_ => false, Today), CltErrorCodes.MedicalExam, null);
            Check.Overloads<DateTime?>(new DateTime(2025, 12, 6), CltErrorCodes.MedicalExam, message, (b, m, c) => b.PeriodicExamUpToDate(_ => true, Today, m, c), (b, m, c) => b.PeriodicExamUpToDate(_ => true, Today, m, c));
            Check.Overloads<DateTime?>(DateTime.Today.AddYears(-1).AddDays(-1), CltErrorCodes.MedicalExam, message, (b, m, c) => b.PeriodicExamUpToDate(_ => true, m, c), (b, m, c) => b.PeriodicExamUpToDate(_ => true, m, c));
            Check.ThrowsNull("exposedToRisks", () => Date().PeriodicExamUpToDate(null!));
            Check.ThrowsNull("exposedToRisks", () => Date().PeriodicExamUpToDate(null!, _ => "m"));
            Check.ThrowsNull("clock", () => Date().PeriodicExamUpToDate(_ => true, (MaatLib.Time.IClock)null!));
            Check.ThrowsNull("clock", () => Date().PeriodicExamUpToDate(_ => true, null!, _ => "m"));
        }

        [Fact]
        public void RiskProgramUpToDate_UltimaRevisao_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value indica PGR sem revisão no prazo (NR-1).";

            Check.Valid<DateTime?>(new DateTime(2024, 12, 7), b => b.RiskProgramUpToDate(_ => false, Today));
            Check.Valid<DateTime?>(new DateTime(2023, 12, 7), b => b.RiskProgramUpToDate(_ => true, Today));
            Check.Valid<DateTime?>(null, b => b.RiskProgramUpToDate(_ => false, Today));
            Check.Valid<DateTime?>(DateTime.Today.AddYears(-2), b => b.RiskProgramUpToDate(_ => false));
            Check.InvalidWithOther<DateTime?>(new DateTime(2023, 12, 6), b => b.RiskProgramUpToDate(_ => true, Today), CltErrorCodes.RiskProgram, null);
            Check.Overloads<DateTime?>(new DateTime(2024, 12, 6), CltErrorCodes.RiskProgram, message, (b, m, c) => b.RiskProgramUpToDate(_ => false, Today, m, c), (b, m, c) => b.RiskProgramUpToDate(_ => false, Today, m, c));
            Check.Overloads<DateTime?>(DateTime.Today.AddYears(-2).AddDays(-1), CltErrorCodes.RiskProgram, message, (b, m, c) => b.RiskProgramUpToDate(_ => false, m, c), (b, m, c) => b.RiskProgramUpToDate(_ => false, m, c));
            Check.ThrowsNull("certifiedManagement", () => Date().RiskProgramUpToDate(null!));
            Check.ThrowsNull("certifiedManagement", () => Date().RiskProgramUpToDate(null!, _ => "m"));
            Check.ThrowsNull("clock", () => Date().RiskProgramUpToDate(_ => true, (MaatLib.Time.IClock)null!));
            Check.ThrowsNull("clock", () => Date().RiskProgramUpToDate(_ => true, null!, _ => "m"));
        }

        [Fact]
        public void VacationDays_Dias_ValidaCodigoMensagemECampo()
        {
            Check.Valid(24, b => b.VacationDays(_ => 10));
            Check.Valid(30, b => b.VacationDays(_ => 0));
            Check.Overloads(25, CltErrorCodes.Vacation, "O campo Value não pode passar dos dias de férias a que o empregado tem direito (24).", (b, m, c) => b.VacationDays(_ => 10, m, c), (b, m, c) => b.VacationDays(_ => 10, m, c));
            Check.ThrowsNull("absences", () => Maat.For(new Box<int>(1)).Field(x => x.Value).VacationDays(null!));
            Check.ThrowsNull("absences", () => Maat.For(new Box<int>(1)).Field(x => x.Value).VacationDays(null!, _ => "m"));
        }

        [Fact]
        public void VacationSplit_Periodos_ValidaCodigoMensagemECampo()
        {
            Check.Valid<IEnumerable<int>?>(new[] { 14, 10, 6 }, b => b.VacationSplit());
            Check.Valid<IEnumerable<int>?>(null, b => b.VacationSplit());
            Check.Overloads<IEnumerable<int>?>(
                new[] { 26, 4 },
                CltErrorCodes.VacationSplit,
                "O campo Value deve ter até três períodos, um com 14 dias ou mais e os demais com 5 dias ou mais.",
                (b, m, c) => b.VacationSplit(m, c),
                (b, m, c) => b.VacationSplit(m, c));
        }
    }
}
