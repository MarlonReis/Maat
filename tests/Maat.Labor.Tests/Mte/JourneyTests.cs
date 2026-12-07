using System;
using System.Collections.Generic;
using System.Linq;
using MaatLib.Labor.Mte;
using Xunit;

namespace MaatLib.Labor.Tests.Mte
{
    public class JourneyTests
    {
        // 02/03/2026 é uma segunda-feira.
        internal static WorkShift Shift(int day, int startHour, int startMinute, int endDay, int endHour, int endMinute) =>
            WorkShift.Create(new DateTime(2026, 3, day, startHour, startMinute, 0), new DateTime(2026, 3, endDay, endHour, endMinute, 0)).Value;

        internal static WorkShift Shift(int day, int startHour, int endHour) => Shift(day, startHour, 0, day, endHour, 0);

        internal static List<WorkShift> Week(int days, int hours) =>
            Enumerable.Range(2, days).Select(day => Shift(day, 8, 8 + hours)).ToList();

        [Fact]
        public void Create_TurnoValido_GuardaInicioEFim()
        {
            var shift = Shift(2, 8, 17);

            Assert.Equal(new DateTime(2026, 3, 2, 8, 0, 0), shift.Start);
            Assert.Equal(new DateTime(2026, 3, 2, 17, 0, 0), shift.End);
            Assert.Equal(TimeSpan.FromHours(9), shift.Duration);
        }

        [Fact]
        public void Create_VinteEQuatroHoras_Aceita() =>
            Assert.Equal(TimeSpan.FromDays(1), Shift(2, 8, 0, 3, 8, 0).Duration);

        [Theory]
        [InlineData(8, 0, 2, 8, 0, "O turno de 02/03/2026 08:00 a 02/03/2026 08:00 deve terminar depois do início e durar até 24 horas.")]
        [InlineData(8, 0, 2, 7, 59, "O turno de 02/03/2026 08:00 a 02/03/2026 07:59 deve terminar depois do início e durar até 24 horas.")]
        [InlineData(8, 0, 3, 8, 1, "O turno de 02/03/2026 08:00 a 03/03/2026 08:01 deve terminar depois do início e durar até 24 horas.")]
        public void Create_TurnoInvalido_Falha(int startHour, int startMinute, int endDay, int endHour, int endMinute, string message) =>
            Assert.Equal(
                new Error(CltErrorCodes.Shift, message),
                Assert.Single(WorkShift.Create(new DateTime(2026, 3, 2, startHour, startMinute, 0), new DateTime(2026, 3, endDay, endHour, endMinute, 0)).Errors));

        [Theory]
        [InlineData(2, 22, 0, 3, 5, 0, NightWorkKind.Urban, 7)]
        [InlineData(2, 20, 0, 2, 23, 0, NightWorkKind.Urban, 1)]
        [InlineData(2, 20, 0, 2, 23, 0, NightWorkKind.Agriculture, 2)]
        [InlineData(2, 20, 0, 2, 23, 0, NightWorkKind.Livestock, 3)]
        [InlineData(2, 3, 0, 2, 7, 0, NightWorkKind.Urban, 2)]
        [InlineData(2, 3, 0, 2, 7, 0, NightWorkKind.Agriculture, 2)]
        [InlineData(2, 3, 0, 2, 7, 0, NightWorkKind.Livestock, 1)]
        [InlineData(2, 21, 0, 2, 23, 30, NightWorkKind.Urban, 1.5)]
        [InlineData(2, 8, 0, 2, 17, 0, NightWorkKind.Urban, 0)]
        [InlineData(2, 20, 0, 3, 20, 0, NightWorkKind.Urban, 7)]
        [InlineData(2, 4, 0, 3, 4, 0, NightWorkKind.Urban, 7)]
        [InlineData(2, 20, 0, 2, 23, 0, (NightWorkKind)9, 1)]
        public void Hours_Turno_ContaAsHorasNoturnas(int day, int startHour, int startMinute, int endDay, int endHour, int endMinute, NightWorkKind kind, double hours) =>
            Assert.Equal(TimeSpan.FromHours(hours), NightWork.Hours(Shift(day, startHour, startMinute, endDay, endHour, endMinute), kind));

        [Fact]
        public void ReducedHours_TurnoNoturno_ContaAHoraDe52MinutosE30Segundos()
        {
            Assert.Equal(TimeSpan.FromHours(8), NightWork.ReducedHours(Shift(2, 22, 0, 3, 5, 0)));
            Assert.Equal(TimeSpan.FromHours(1), NightWork.ReducedHours(WorkShift.Create(new DateTime(2026, 3, 2, 22, 0, 0), new DateTime(2026, 3, 2, 22, 52, 30)).Value));
            Assert.Equal(new TimeSpan(0, 52, 30), NightWork.ReducedHour);
            Check.ThrowsNull("shift", () => NightWork.Hours(null!, NightWorkKind.Urban));
            Check.ThrowsNull("shift", () => NightWork.ReducedHours(null!));
        }

        [Fact]
        public void Check_SemanaDeQuarentaHoras_Resume()
        {
            var shifts = Enumerable.Range(2, 5).SelectMany(day => new[] { Shift(day, 13, 17), Shift(day, 8, 12) }).ToList();

            var summary = WorkJourney.Check(shifts).Value;

            Assert.Equal(TimeSpan.FromHours(40), summary.Total);
            Assert.Equal(TimeSpan.Zero, summary.Overtime);
            Assert.Equal(TimeSpan.Zero, summary.Night);
        }

        [Fact]
        public void Check_DiasDeDezHoras_ContaAsExtrasSemPassarDaSemana()
        {
            var shifts = Week(5, 10);
            shifts.Add(Shift(7, 8, 12));

            var summary = WorkJourney.Check(shifts).Value;

            Assert.Equal(TimeSpan.FromHours(54), summary.Total);
            Assert.Equal(TimeSpan.FromHours(10), summary.Overtime);
        }

        [Fact]
        public void Check_TurnoNoturno_ResumeAsHorasReduzidas()
        {
            var summary = WorkJourney.Check(new[] { Shift(2, 22, 0, 3, 5, 0), Shift(3, 22, 0, 4, 5, 0) }).Value;

            Assert.Equal(TimeSpan.FromHours(16), summary.Night);
            Assert.Equal(TimeSpan.FromHours(14), summary.Total);
        }

        [Fact]
        public void Check_TurnoQueEncostaNoAnterior_NaoSobrepoe() =>
            Assert.True(WorkJourney.Check(new[] { Shift(2, 8, 12), Shift(2, 12, 13) }).IsSuccess);

        [Fact]
        public void Check_TurnosSobrepostos_Falha() =>
            Assert.Equal(
                new Error(CltErrorCodes.Shift, "O turno que começa em 02/03/2026 11:00 se sobrepõe ao turno anterior."),
                Assert.Single(WorkJourney.Check(new[] { Shift(2, 11, 13), Shift(2, 8, 12) }).Errors));

        [Fact]
        public void Check_DiaAcimaDeDezHoras_Falha()
        {
            Assert.True(WorkJourney.Check(new[] { Shift(2, 8, 18) }).IsSuccess);
            Assert.Equal(
                new Error(CltErrorCodes.DailyLimit, "A jornada de 02/03/2026 tem 10,02 horas, acima de 8 horas mais 2 horas extras (CLT, art. 59)."),
                Assert.Single(WorkJourney.Check(new[] { Shift(2, 8, 0, 2, 18, 1) }).Errors));
        }

        [Fact]
        public void Check_DescansoDeOnzeHoras_Aceita() =>
            Assert.True(WorkJourney.Check(new[] { Shift(2, 13, 21), Shift(3, 8, 16) }).IsSuccess);

        [Fact]
        public void Check_DescansoMenorQueOnzeHoras_Falha() =>
            Assert.Equal(
                new Error(CltErrorCodes.RestBetweenShifts, "A jornada de 03/03/2026 começa 10 horas depois da anterior, menos que as 11 horas do art. 66 da CLT."),
                Assert.Single(WorkJourney.Check(new[] { Shift(2, 14, 22), Shift(3, 8, 16) }).Errors));

        [Fact]
        public void Check_DescansoContaDoUltimoTurnoDoDia() =>
            Assert.Equal(
                CltErrorCodes.RestBetweenShifts,
                Assert.Single(WorkJourney.Check(new[] { Shift(2, 8, 10), Shift(2, 13, 21), Shift(3, 7, 11) }).Errors).Code);

        [Fact]
        public void Check_QuarentaEQuatroHoras_Aceita()
        {
            var shifts = Week(5, 8);
            shifts.Add(Shift(7, 8, 12));

            Assert.True(WorkJourney.Check(shifts).IsSuccess);
        }

        [Fact]
        public void Check_SemanaAcimaDe44Horas_Falha() =>
            Assert.Equal(
                new Error(CltErrorCodes.WeeklyLimit, "A semana iniciada em 02/03/2026 tem 48 horas normais, acima de 44 horas (CF, art. 7º, XIII)."),
                Assert.Single(WorkJourney.Check(Week(6, 8)).Errors));

        [Fact]
        public void Check_DomingoAntesDaSegunda_FicaNaSemanaAnterior()
        {
            var shifts = Week(5, 8);
            shifts.Add(Shift(1, 8, 16));
            shifts.Add(Shift(8, 8, 12));

            Assert.True(WorkJourney.Check(shifts).IsSuccess);

            shifts.Add(Shift(7, 8, 9));
            Assert.Equal(CltErrorCodes.WeeklyLimit, Assert.Single(WorkJourney.Check(shifts).Errors).Code);
        }

        [Fact]
        public void Check_VariosProblemas_ReuneTodosOsErros()
        {
            var shifts = new[] { Shift(2, 8, 0, 2, 19, 0), Shift(2, 18, 20), Shift(3, 6, 10) };

            Assert.Equal(
                new[] { CltErrorCodes.Shift, CltErrorCodes.DailyLimit, CltErrorCodes.RestBetweenShifts },
                WorkJourney.Check(shifts).Errors.Select(error => error.Code));
        }

        [Fact]
        public void Check_ListaVazia_ResumeZero() => Assert.Equal(TimeSpan.Zero, WorkJourney.Check(Array.Empty<WorkShift>()).Value.Total);

        [Fact]
        public void Check_Nulos_Lanca()
        {
            Check.ThrowsNull("shifts", () => WorkJourney.Check(null!));
            Check.ThrowsNull("shifts", () => WorkJourney.Check(new WorkShift[] { null! }));
        }

        [Fact]
        public void Limites_Constantes_SeguemACltEAConstituicao()
        {
            Assert.Equal(TimeSpan.FromHours(8), WorkJourney.DailyHours);
            Assert.Equal(TimeSpan.FromHours(2), WorkJourney.DailyOvertime);
            Assert.Equal(TimeSpan.FromHours(44), WorkJourney.WeeklyHours);
            Assert.Equal(TimeSpan.FromHours(11), WorkJourney.MinimumRest);
        }
    }
}
