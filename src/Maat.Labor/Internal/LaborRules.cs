using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MaatLib.Fluent;
using MaatLib.Labor.ESocial;
using MaatLib.Labor.Fgts;
using MaatLib.Labor.Inss;
using MaatLib.Labor.Mte;
using MaatLib.Time;

namespace MaatLib.Labor.Internal
{
    /// <summary>Fábricas das regras fluentes do módulo. As extensões públicas só escolhem a fábrica e a sobrecarga.</summary>
    internal static class LaborRules
    {
        // ----- NIS e INSS -----
        internal static IFieldRule<T, string?> Nis<T>() => Text<T>(NisErrorCodes.Invalid, () => LaborMessages.NisInvalid, Inss.Nis.IsValid);

        internal static IFieldRule<T, string?> Fpas<T>() => Text<T>(InssErrorCodes.Fpas, () => LaborMessages.FpasInvalid, Inss.Fpas.IsValid);

        internal static IFieldRule<T, string?> ThirdPartyCode<T>() => Text<T>(InssErrorCodes.ThirdParty, () => LaborMessages.ThirdPartyInvalid, Inss.ThirdPartyCode.IsValid);

        internal static IFieldRule<T, decimal> RatRate<T>() =>
            new DelegateRule<T, decimal>(InssErrorCodes.RatRate, () => LaborMessages.RatRateInvalid, (_, rate) => EmployerContribution.IsRatRate(rate), _ => null);

        internal static IFieldRule<T, decimal> Fap<T>() =>
            new DelegateRule<T, decimal>(InssErrorCodes.Fap, () => LaborMessages.FapInvalid, (_, fap) => EmployerContribution.IsFap(fap), _ => null);

        internal static IFieldRule<T, decimal> WithinInssCeiling<T>(Func<T, DateTime> competence)
        {
            Guard.NotNull(competence, nameof(competence));
            Func<T, decimal?> ceiling = instance => Optional(EmployeeContribution.Ceiling(competence(instance)));
            return new DelegateRule<T, decimal>(InssErrorCodes.Ceiling, () => LaborMessages.InssCeiling,
                (instance, value) => !(value > ceiling(instance)), instance => ceiling(instance));
        }

        internal static IFieldRule<T, decimal> InssContribution<T>(Func<T, decimal> salary, Func<T, DateTime> competence)
        {
            Guard.NotNull(salary, nameof(salary));
            Guard.NotNull(competence, nameof(competence));
            Func<T, decimal?> expected = instance => Optional(EmployeeContribution.Calculate(salary(instance), competence(instance)));
            return Equals<T>(InssErrorCodes.Contribution, () => LaborMessages.InssContribution, expected);
        }

        // ----- FGTS -----
        internal static IFieldRule<T, string?> FgtsIncidence<T>(Func<T, string?> nature)
        {
            Guard.NotNull(nature, nameof(nature));
            return new DelegateRule<T, string?>(FgtsErrorCodes.Incidence, () => LaborMessages.FgtsIncidence, (instance, code) =>
                code is null || (nature(instance) is string found ? Fgts.FgtsIncidence.IsCompatible(code, Chars.Clean(found)) : Fgts.FgtsIncidence.IsValid(code)),
                instance => nature(instance));
        }

        internal static IFieldRule<T, decimal> FgtsDeposit<T>(Func<T, decimal> fgtsBase, Func<T, string?> category)
        {
            Guard.NotNull(fgtsBase, nameof(fgtsBase));
            Guard.NotNull(category, nameof(category));
            Func<T, decimal?> expected = instance => Optional(ESocial.WorkerCategory.Create(category(instance)).Bind(found => FgtsCalculator.Deposit(fgtsBase(instance), found)));
            return Equals<T>(FgtsErrorCodes.Deposit, () => LaborMessages.FgtsDeposit, expected);
        }

        internal static IFieldRule<T, decimal> TerminationFine<T>(Func<T, decimal> balance, Func<T, FgtsTerminationType> type)
        {
            Guard.NotNull(balance, nameof(balance));
            Guard.NotNull(type, nameof(type));
            Func<T, decimal?> expected = instance => Optional(FgtsCalculator.TerminationFine(balance(instance), type(instance)));
            return Equals<T>(FgtsErrorCodes.TerminationFine, () => LaborMessages.FgtsTerminationFine, expected);
        }

        internal static IFieldRule<T, DateTime?> GfdPaidInTime<T>(Func<T, DateTime> competence)
        {
            Guard.NotNull(competence, nameof(competence));
            return OnOrBefore<T>(FgtsErrorCodes.DueDate, () => LaborMessages.GfdDueDate, instance => FgtsDueDate.For(competence(instance)));
        }

        internal static IFieldRule<T, GfdPaymentMethod> GfdPaidByPix<T>() =>
            new DelegateRule<T, GfdPaymentMethod>(FgtsErrorCodes.PaymentMethod, () => LaborMessages.GfdPix, (_, method) => method == GfdPaymentMethod.Pix, _ => null);

        // ----- MTE e CLT -----
        internal static IFieldRule<T, string?> Cbo<T>() => Text<T>(CboErrorCodes.Invalid, () => LaborMessages.CboInvalid, Mte.Cbo.IsValid);

        internal static IFieldRule<T, string?> CboAllowed<T>(Func<T, IEnumerable<string>?> allowed)
        {
            Guard.NotNull(allowed, nameof(allowed));
            Func<T, List<string>> codes = instance => (allowed(instance) ?? Enumerable.Empty<string>()).Select(Chars.Clean).ToList();
            return new DelegateRule<T, string?>(CboErrorCodes.Incompatible, () => LaborMessages.CboIncompatible, (instance, value) =>
            {
                var list = codes(instance);
                return value is null || list.Count == 0 || list.Contains(Chars.Clean(value));
            }, instance => string.Join(", ", codes(instance)));
        }

        internal static IFieldRule<T, decimal> AtLeastMinimumWage<T>(Func<T, DateTime> competence)
        {
            Guard.NotNull(competence, nameof(competence));
            return AtLeast<T>(CltErrorCodes.MinimumWage, () => LaborMessages.MinimumWage, instance => Optional(LaborTables.Embedded.FindMinimumWage(competence(instance))));
        }

        internal static IFieldRule<T, decimal> AtLeastStateWageFloor<T>(Func<T, string?> state, Func<T, int> band, Func<T, DateTime> competence)
        {
            Guard.NotNull(state, nameof(state));
            Guard.NotNull(band, nameof(band));
            Guard.NotNull(competence, nameof(competence));
            return AtLeast<T>(CltErrorCodes.StateWageFloor, () => LaborMessages.StateWageFloor, instance =>
                state(instance) is string uf ? Optional(LaborTables.Embedded.FindStateWageFloor(uf, band(instance), competence(instance))) : null);
        }

        internal static IFieldRule<T, int> ApprenticeQuota<T>(Func<T, int> employees)
        {
            Guard.NotNull(employees, nameof(employees));
            return new DelegateRule<T, int>(CltErrorCodes.ApprenticeQuota, () => LaborMessages.ApprenticeQuota, (instance, count) =>
                count >= Quotas.MinimumApprentices(employees(instance)) && count <= Quotas.MaximumApprentices(employees(instance)),
                instance => Quotas.MinimumApprentices(employees(instance)).ToString(CultureInfo.InvariantCulture) + " a " + Quotas.MaximumApprentices(employees(instance)).ToString(CultureInfo.InvariantCulture));
        }

        internal static IFieldRule<T, int> DisabilityQuota<T>(Func<T, int> employees)
        {
            Guard.NotNull(employees, nameof(employees));
            return new DelegateRule<T, int>(CltErrorCodes.DisabilityQuota, () => LaborMessages.DisabilityQuota,
                (instance, count) => count >= Quotas.RequiredDisabledEmployees(employees(instance)), instance => Quotas.RequiredDisabledEmployees(employees(instance)));
        }

        internal static IFieldRule<T, IEnumerable<WorkShift>?> DailyLimit<T>() => Journey<T>(CltErrorCodes.DailyLimit, () => LaborMessages.DailyLimit);

        internal static IFieldRule<T, IEnumerable<WorkShift>?> WeeklyLimit<T>() => Journey<T>(CltErrorCodes.WeeklyLimit, () => LaborMessages.WeeklyLimit);

        internal static IFieldRule<T, IEnumerable<WorkShift>?> RestBetweenShifts<T>() => Journey<T>(CltErrorCodes.RestBetweenShifts, () => LaborMessages.RestBetweenShifts);

        private static DelegateRule<T, IEnumerable<WorkShift>?> Journey<T>(string code, Func<string> message) =>
            new DelegateRule<T, IEnumerable<WorkShift>?>(code, message, (_, shifts) => WithinJourney(shifts, code), _ => null);

        // Método próprio, e não lambda dentro da lambda, para o compilador não guardar o delegate em cache (ramo que nunca se repete).
        private static bool WithinJourney(IEnumerable<WorkShift>? shifts, string code)
        {
            if (shifts is null)
            {
                return true;
            }

            var result = WorkJourney.Check(shifts);
            return result.IsSuccess || result.Errors.All(error => error.Code != code);
        }

        internal static IFieldRule<T, string?> AfdFile<T>(RepType rep) =>
            new DelegateRule<T, string?>(CltErrorCodes.TimeClockFile, () => LaborMessages.AfdInvalid, (_, content) => content is null || Mte.AfdFile.Validate(content, rep).IsSuccess, _ => null);

        internal static IFieldRule<T, string?> AejFile<T>() => Text<T>(CltErrorCodes.JourneyFile, () => LaborMessages.AejInvalid, content => Mte.AejFile.Validate(content).IsSuccess);

        internal static IFieldRule<T, DateTime?> PeriodicExamUpToDate<T>(Func<T, bool> exposedToRisks, IClock clock)
        {
            Guard.NotNull(exposedToRisks, nameof(exposedToRisks));
            Guard.NotNull(clock, nameof(clock));
            return UpToDate<T>(CltErrorCodes.MedicalExam, () => LaborMessages.MedicalExam, (instance, last) => OccupationalHealth.PeriodicExamDue(last, exposedToRisks(instance)), clock);
        }

        internal static IFieldRule<T, DateTime?> RiskProgramUpToDate<T>(Func<T, bool> certifiedManagement, IClock clock)
        {
            Guard.NotNull(certifiedManagement, nameof(certifiedManagement));
            Guard.NotNull(clock, nameof(clock));
            return UpToDate<T>(CltErrorCodes.RiskProgram, () => LaborMessages.RiskProgram, (instance, last) => OccupationalHealth.RiskProgramReviewDue(last, certifiedManagement(instance)), clock);
        }

        internal static IFieldRule<T, int> VacationDays<T>(Func<T, int> absences)
        {
            Guard.NotNull(absences, nameof(absences));
            return new DelegateRule<T, int>(CltErrorCodes.Vacation, () => LaborMessages.VacationDays,
                (instance, days) => days <= Vacation.EntitledDays(absences(instance)), instance => Vacation.EntitledDays(absences(instance)));
        }

        internal static IFieldRule<T, IEnumerable<int>?> VacationSplit<T>() =>
            new DelegateRule<T, IEnumerable<int>?>(CltErrorCodes.VacationSplit, () => LaborMessages.VacationSplit, (_, periods) => periods is null || Vacation.IsValidSplit(periods), _ => null);

        // ----- eSocial -----
        internal static IFieldRule<T, string?> ESocialEventId<T>() => Text<T>(ESocialErrorCodes.EventId, () => LaborMessages.EventIdInvalid, ESocial.ESocialEventId.IsValid);

        internal static IFieldRule<T, string?> WorkerCategory<T>() => Text<T>(ESocialErrorCodes.Category, () => LaborMessages.CategoryInvalid, ESocial.WorkerCategory.IsValid);

        internal static IFieldRule<T, string?> LeaveReason<T>() => Text<T>(ESocialErrorCodes.LeaveReason, () => LaborMessages.LeaveReasonInvalid, ESocial.LeaveReason.IsValid);

        internal static IFieldRule<T, string?> TerminationReason<T>() =>
            Text<T>(ESocialErrorCodes.TerminationReason, () => LaborMessages.TerminationReasonInvalid, value => ESocial.TerminationReason.Create(value).Match(reason => reason.EndsContract, _ => false));

        internal static IFieldRule<T, string?> RubricNature<T>() => Text<T>(ESocialErrorCodes.RubricNature, () => LaborMessages.RubricNatureInvalid, ESocial.RubricNature.IsValid);

        internal static IFieldRule<T, IEnumerable<string>?> HarmfulAgents<T>() =>
            new DelegateRule<T, IEnumerable<string>?>(ESocialErrorCodes.HarmfulAgent, () => LaborMessages.HarmfulAgentInvalid, (_, codes) => codes is null || codes.All(HarmfulAgent.IsValid), _ => null);

        internal static IFieldRule<T, IEnumerable<string>?> HarmfulAgentAbsenceExclusive<T>() =>
            new DelegateRule<T, IEnumerable<string>?>(ESocialErrorCodes.HarmfulAgentAbsence, () => LaborMessages.HarmfulAgentAbsence, (_, codes) => codes is null || HarmfulAgent.IsAbsenceExclusive(codes), _ => null);

        internal static IFieldRule<T, string?> ESocialSchema<T>(ESocialEventType eventType)
        {
            var validator = new ESocialSchemaValidator(Guard.NotNull(eventType, nameof(eventType)));
            return new DelegateRule<T, string?>(ESocialErrorCodes.Schema, () => LaborMessages.SchemaInvalid, (_, xml) => xml is null || validator.Validate(xml).IsSuccess, _ => eventType.Code);
        }

        internal static IFieldRule<T, DateTime?> AdmissionSentInTime<T>(Func<T, DateTime?> start)
        {
            Guard.NotNull(start, nameof(start));
            return OnOrBefore<T>(ESocialErrorCodes.AdmissionDeadline, () => LaborMessages.AdmissionDeadline, instance => start(instance) is DateTime date ? ESocialDeadlines.Admission(date) : (DateTime?)null);
        }

        internal static IFieldRule<T, DateTime?> PeriodicSentInTime<T>(Func<T, DateTime?> period)
        {
            Guard.NotNull(period, nameof(period));
            return OnOrBefore<T>(ESocialErrorCodes.PeriodicDeadline, () => LaborMessages.PeriodicDeadline, instance => period(instance) is DateTime date ? ESocialDeadlines.Periodic(date) : (DateTime?)null);
        }

        internal static IFieldRule<T, DateTime?> CatSentInTime<T>(Func<T, DateTime?> accident, Func<T, bool> death)
        {
            Guard.NotNull(accident, nameof(accident));
            Guard.NotNull(death, nameof(death));
            return OnOrBefore<T>(ESocialErrorCodes.CatDeadline, () => LaborMessages.CatDeadline, instance => accident(instance) is DateTime date ? ESocialDeadlines.Cat(date, death(instance)) : (DateTime?)null);
        }

        internal static IFieldRule<T, DateTime?> OccupationalHealthSentInTime<T>(Func<T, DateTime?> date)
        {
            Guard.NotNull(date, nameof(date));
            return OnOrBefore<T>(ESocialErrorCodes.SstDeadline, () => LaborMessages.SstDeadline, instance => date(instance) is DateTime found ? ESocialDeadlines.OccupationalHealth(found) : (DateTime?)null);
        }

        internal static IAsyncFieldRule<T, string?> QualifiedRegistration<T>(IQualificationQuery query, Func<T, string?> nis, Func<T, string?> name, Func<T, DateTime?> birthDate)
        {
            Guard.NotNull(query, nameof(query));
            Guard.NotNull(nis, nameof(nis));
            Guard.NotNull(name, nameof(name));
            Guard.NotNull(birthDate, nameof(birthDate));
            return new AsyncQueryRule<T>(ESocialErrorCodes.Qualification, () => LaborMessages.Qualification, async (instance, cpf, token) =>
                (await query.QualifyAsync(new WorkerQualification(cpf, nis(instance), name(instance), birthDate(instance)), token).ConfigureAwait(false)).Match(qualified => qualified, _ => false));
        }

        // ----- auxiliares -----
        private static decimal? Optional(Result<decimal> result) => result.Match(value => (decimal?)value, _ => null);

        private static DelegateRule<T, string?> Text<T>(string code, Func<string> message, Func<string, bool> accepts) =>
            new DelegateRule<T, string?>(code, message, (_, value) => value is null || accepts(value), _ => null);

        private static DelegateRule<T, decimal> Equals<T>(string code, Func<string> message, Func<T, decimal?> expected) =>
            new DelegateRule<T, decimal>(code, message, (instance, value) => !(expected(instance) is decimal found) || found == value, instance => expected(instance));

        private static DelegateRule<T, decimal> AtLeast<T>(string code, Func<string> message, Func<T, decimal?> minimum) =>
            new DelegateRule<T, decimal>(code, message, (instance, value) => !(value < minimum(instance)), instance => minimum(instance));

        private static DelegateRule<T, DateTime?> OnOrBefore<T>(string code, Func<string> message, Func<T, DateTime?> due) =>
            new DelegateRule<T, DateTime?>(code, message, (instance, date) => !(date?.Date > due(instance)), instance => due(instance)?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));

        private static DelegateRule<T, DateTime?> UpToDate<T>(string code, Func<string> message, Func<T, DateTime, DateTime> due, IClock clock) =>
            new DelegateRule<T, DateTime?>(code, message, (instance, last) => !(last is DateTime date) || !(clock.Today.Date > due(instance, date.Date)), _ => null);
    }
}
