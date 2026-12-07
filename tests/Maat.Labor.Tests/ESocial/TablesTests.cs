using System;
using System.Globalization;
using MaatLib.Brazil;
using MaatLib.Labor.ESocial;
using Xunit;

namespace MaatLib.Labor.Tests.ESocial
{
    public class TablesTests
    {
        [Theory]
        [InlineData("101", 1, true, false, false)]
        [InlineData("103", 1, true, true, false)]
        [InlineData("104", 1, true, false, true)]
        [InlineData("201", 2, false, false, false)]
        [InlineData("701", 7, false, false, false)]
        public void WorkerCategory_Codigo_ClassificaOGrupo(string code, int group, bool employee, bool apprentice, bool domestic)
        {
            var category = WorkerCategory.Create(code).Value;

            Assert.Equal(group, category.Group);
            Assert.Equal(employee, category.IsEmployee);
            Assert.Equal(apprentice, category.IsApprentice);
            Assert.Equal(domestic, category.IsDomestic);
            Assert.NotEmpty(category.Description);
            Assert.True(WorkerCategory.IsValid(code));
        }

        [Fact]
        public void WorkerCategory_Descricao_VemDaTabela01() =>
            Assert.Equal("Empregado - Aprendiz", WorkerCategory.Create("103").Value.Description);

        [Theory]
        [InlineData("10", "MAAT.ESOCIAL.CATEGORY", "O código de categoria 10 não está no formato esperado (3 dígitos).")]
        [InlineData("10A", "MAAT.ESOCIAL.CATEGORY", "O código de categoria 10A não está no formato esperado (3 dígitos).")]
        [InlineData("999", "MAAT.ESOCIAL.CATEGORY", "O código de categoria 999 não existe na tabela oficial.")]
        public void WorkerCategory_CodigoInvalido_Falha(string text, string code, string message)
        {
            Assert.Equal(new Error(code, message), Assert.Single(WorkerCategory.Create(text).Errors));
            Assert.False(WorkerCategory.IsValid(text));
        }

        [Theory]
        [InlineData("01", true)]
        [InlineData("03", true)]
        [InlineData("05", false)]
        [InlineData("06", false)]
        public void LeaveReason_Codigo_MarcaADoenca(string code, bool sickness)
        {
            var reason = LeaveReason.Create(code).Value;

            Assert.Equal(sickness, reason.IsSickness);
            Assert.NotEmpty(reason.Description);
            Assert.True(LeaveReason.IsValid(code));
        }

        [Theory]
        [InlineData("1", "O motivo de afastamento 1 não está no formato esperado (2 dígitos).")]
        [InlineData("0A", "O motivo de afastamento 0A não está no formato esperado (2 dígitos).")]
        [InlineData("99", "O motivo de afastamento 99 não existe na tabela oficial.")]
        public void LeaveReason_CodigoInvalido_Falha(string text, string message)
        {
            Assert.Equal(new Error(ESocialErrorCodes.LeaveReason, message), Assert.Single(LeaveReason.Create(text).Errors));
            Assert.False(LeaveReason.IsValid(text));
        }

        [Theory]
        [InlineData("02", true)]
        [InlineData("11", false)]
        [InlineData("44", false)]
        public void TerminationReason_Codigo_MarcaARescisao(string code, bool ends)
        {
            var reason = TerminationReason.Create(code).Value;

            Assert.Equal(ends, reason.EndsContract);
            Assert.NotEmpty(reason.Description);
            Assert.True(TerminationReason.IsValid(code));
        }

        [Theory]
        [InlineData("2", "O motivo de desligamento 2 não está no formato esperado (2 dígitos).")]
        [InlineData("99", "O motivo de desligamento 99 não existe na tabela oficial.")]
        public void TerminationReason_CodigoInvalido_Falha(string text, string message)
        {
            Assert.Equal(new Error(ESocialErrorCodes.TerminationReason, message), Assert.Single(TerminationReason.Create(text).Errors));
            Assert.False(TerminationReason.IsValid(text));
        }

        [Fact]
        public void Create_TabelasNulas_Lanca()
        {
            Check.ThrowsNull("tables", () => WorkerCategory.Create("101", null!));
            Check.ThrowsNull("tables", () => LeaveReason.Create("01", null!));
            Check.ThrowsNull("tables", () => TerminationReason.Create("02", null!));
        }

        [Theory]
        [InlineData("1000", false, false)]
        [InlineData("5001", true, false)]
        [InlineData("9201", false, true)]
        [InlineData("1.000", false, false)]
        public void RubricNature_Codigo_Classifica(string text, bool thirteenth, bool deduction)
        {
            var nature = RubricNature.Create(text).Value;

            Assert.Equal(thirteenth, nature.IsThirteenthSalary);
            Assert.Equal(deduction, nature.IsDeduction);
            Assert.True(RubricNature.IsValid(text));
        }

        [Theory]
        [InlineData("0100")]
        [InlineData("100")]
        [InlineData("10A0")]
        [InlineData(null)]
        public void RubricNature_CodigoInvalido_Falha(string? text)
        {
            Assert.Equal(
                new Error(ESocialErrorCodes.RubricNature, "O código de natureza da rubrica " + text + " não está no formato esperado (4 dígitos da Tabela 03)."),
                Assert.Single(RubricNature.Create(text).Errors));
            Assert.False(RubricNature.IsValid(text));
        }

        [Theory]
        [InlineData("01.01.001", 1)]
        [InlineData("05.01.001", 5)]
        [InlineData("02.01.021", 2)]
        [InlineData(" 03.01.001 ", 3)]
        [InlineData("09.01.001", 9)]
        public void HarmfulAgent_Codigo_LeOGrupo(string text, int group)
        {
            Assert.Equal(group, HarmfulAgent.Create(text).Value.Group);
            Assert.True(HarmfulAgent.IsValid(text));
        }

        [Theory]
        [InlineData("00.01.001")]
        [InlineData("06.01.001")]
        [InlineData("10.01.001")]
        [InlineData("09.01.002")]
        [InlineData("01x01.001")]
        [InlineData("01.01x001")]
        [InlineData("01.0A.001")]
        [InlineData("01.01.0011")]
        [InlineData("01.01.01")]
        [InlineData(null)]
        public void HarmfulAgent_CodigoInvalido_Falha(string? text)
        {
            Assert.Equal(
                new Error(ESocialErrorCodes.HarmfulAgent, "O código de agente nocivo " + text + " não está no formato esperado (00.00.000 da Tabela 24)."),
                Assert.Single(HarmfulAgent.Create(text).Errors));
            Assert.False(HarmfulAgent.IsValid(text));
        }

        [Fact]
        public void IsAbsenceExclusive_Codigos_NaoMisturaAusenciaComAgentes()
        {
            Assert.True(HarmfulAgent.IsAbsenceExclusive(new[] { "09.01.001" }));
            Assert.True(HarmfulAgent.IsAbsenceExclusive(new[] { "01.01.001", "02.01.001" }));
            Assert.True(HarmfulAgent.IsAbsenceExclusive(Array.Empty<string>()));
            Assert.False(HarmfulAgent.IsAbsenceExclusive(new[] { "01.01.001", "09.01.001" }));
            Assert.False(HarmfulAgent.IsAbsenceExclusive(new[] { "09.01.001", "09.01.001" }));
            Assert.Equal("09.01.001", HarmfulAgent.Absence);
            Check.ThrowsNull("codes", () => HarmfulAgent.IsAbsenceExclusive(null!));
        }

        private static DateTime Day(string text) => DateTime.Parse(text, CultureInfo.InvariantCulture);

        [Fact]
        public void Admission_Inicio_DevolveODiaAnterior() =>
            Assert.Equal(Day("2026-03-01"), ESocialDeadlines.Admission(Day("2026-03-02 10:00")));

        [Theory]
        [InlineData("2026-11-01", "2026-12-15")]
        [InlineData("2026-02-28", "2026-03-13")]
        [InlineData("2026-03-31", "2026-04-15")]
        public void Periodic_Periodo_DevolveODia15UtilDoMesSeguinte(string period, string due) =>
            Assert.Equal(Day(due), ESocialDeadlines.Periodic(Day(period)));

        [Fact]
        public void Periodic_CalendarioProprio_UsaOsFeriadosDele()
        {
            var calendar = new BusinessCalendar(Array.Empty<IHolidayProvider>());

            Assert.Equal(Day("2026-03-13"), ESocialDeadlines.Periodic(Day("2026-02-01"), calendar));
            Check.ThrowsNull("calendar", () => ESocialDeadlines.Periodic(Day("2026-02-01"), null!));
        }

        [Theory]
        [InlineData("2026-03-06 10:00", false, "2026-03-09")]
        [InlineData("2026-03-02 10:00", false, "2026-03-03")]
        [InlineData("2026-03-06 10:00", true, "2026-03-06")]
        [InlineData("2026-04-02 10:00", false, "2026-04-06")]
        public void Cat_Acidente_DevolveOPrazo(string accident, bool death, string due) =>
            Assert.Equal(Day(due), ESocialDeadlines.Cat(Day(accident), death));

        [Fact]
        public void Cat_CalendarioNulo_Lanca() => Check.ThrowsNull("calendar", () => ESocialDeadlines.Cat(Day("2026-03-06"), false, null!));

        [Theory]
        [InlineData("2026-03-10", "2026-04-15")]
        [InlineData("2026-12-31 18:00", "2027-01-15")]
        public void OccupationalHealth_Data_DevolveODia15DoMesSeguinte(string date, string due) =>
            Assert.Equal(Day(due), ESocialDeadlines.OccupationalHealth(Day(date)));
    }
}
