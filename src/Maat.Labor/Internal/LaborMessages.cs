using System.Globalization;
using System.Resources;

namespace MaatLib.Labor.Internal
{
    /// <summary>Acesso tipado às mensagens em pt-BR do arquivo <c>LaborMessages.resx</c>.</summary>
    internal static class LaborMessages
    {
        private static readonly ResourceManager Manager =
            new ResourceManager("MaatLib.Labor.Resources.LaborMessages", typeof(LaborMessages).Assembly);

        internal static string NisInvalid => Get(nameof(NisInvalid));

        internal static string FpasInvalid => Get(nameof(FpasInvalid));

        internal static string ThirdPartyInvalid => Get(nameof(ThirdPartyInvalid));

        internal static string RatRateInvalid => Get(nameof(RatRateInvalid));

        internal static string FapInvalid => Get(nameof(FapInvalid));

        internal static string InssCeiling => Get(nameof(InssCeiling));

        internal static string InssContribution => Get(nameof(InssContribution));

        internal static string FgtsIncidence => Get(nameof(FgtsIncidence));

        internal static string FgtsDeposit => Get(nameof(FgtsDeposit));

        internal static string FgtsTerminationFine => Get(nameof(FgtsTerminationFine));

        internal static string GfdDueDate => Get(nameof(GfdDueDate));

        internal static string GfdPix => Get(nameof(GfdPix));

        internal static string CboInvalid => Get(nameof(CboInvalid));

        internal static string CboIncompatible => Get(nameof(CboIncompatible));

        internal static string MinimumWage => Get(nameof(MinimumWage));

        internal static string StateWageFloor => Get(nameof(StateWageFloor));

        internal static string ApprenticeQuota => Get(nameof(ApprenticeQuota));

        internal static string DisabilityQuota => Get(nameof(DisabilityQuota));

        internal static string DailyLimit => Get(nameof(DailyLimit));

        internal static string WeeklyLimit => Get(nameof(WeeklyLimit));

        internal static string RestBetweenShifts => Get(nameof(RestBetweenShifts));

        internal static string AfdInvalid => Get(nameof(AfdInvalid));

        internal static string AejInvalid => Get(nameof(AejInvalid));

        internal static string MedicalExam => Get(nameof(MedicalExam));

        internal static string RiskProgram => Get(nameof(RiskProgram));

        internal static string VacationDays => Get(nameof(VacationDays));

        internal static string VacationSplit => Get(nameof(VacationSplit));

        internal static string EventIdInvalid => Get(nameof(EventIdInvalid));

        internal static string CategoryInvalid => Get(nameof(CategoryInvalid));

        internal static string LeaveReasonInvalid => Get(nameof(LeaveReasonInvalid));

        internal static string TerminationReasonInvalid => Get(nameof(TerminationReasonInvalid));

        internal static string RubricNatureInvalid => Get(nameof(RubricNatureInvalid));

        internal static string HarmfulAgentInvalid => Get(nameof(HarmfulAgentInvalid));

        internal static string HarmfulAgentAbsence => Get(nameof(HarmfulAgentAbsence));

        internal static string SchemaInvalid => Get(nameof(SchemaInvalid));

        internal static string AdmissionDeadline => Get(nameof(AdmissionDeadline));

        internal static string PeriodicDeadline => Get(nameof(PeriodicDeadline));

        internal static string CatDeadline => Get(nameof(CatDeadline));

        internal static string SstDeadline => Get(nameof(SstDeadline));

        internal static string Qualification => Get(nameof(Qualification));

        internal static string RegraExisteInfoEmpregador => Get(nameof(RegraExisteInfoEmpregador));

        internal static string RegraValidaIdEvento => Get(nameof(RegraValidaIdEvento));

        internal static string RegraControleDuplicidade => Get(nameof(RegraControleDuplicidade));

        internal static string RegraValidaTrabalhadorBaseCpf => Get(nameof(RegraValidaTrabalhadorBaseCpf));

        internal static string RegraExisteVinculo => Get(nameof(RegraExisteVinculo));

        internal static string RegraVinculoAtivoNaDtevento => Get(nameof(RegraVinculoAtivoNaDtevento));

        internal static string RegraExisteEventoDesligamento => Get(nameof(RegraExisteEventoDesligamento));

        internal static string RegraEventoPosteriorCatObito => Get(nameof(RegraEventoPosteriorCatObito));

        internal static string RegraValidaDtFutura => Get(nameof(RegraValidaDtFutura));

        internal static string RegraValidaPeriodoApuracao => Get(nameof(RegraValidaPeriodoApuracao));

        internal static string RegraEnvioProcFechamento => Get(nameof(RegraEnvioProcFechamento));

        internal static string RegraValidaFechamentoFopag => Get(nameof(RegraValidaFechamentoFopag));

        internal static string RegraReaberturaValidaPeriodoApuracao => Get(nameof(RegraReaberturaValidaPeriodoApuracao));

        internal static string DocumentFormat => Get(nameof(DocumentFormat));

        internal static string DocumentNotFound => Get(nameof(DocumentNotFound));

        internal static string DocumentRepeated => Get(nameof(DocumentRepeated));

        internal static string DocumentCheckDigit => Get(nameof(DocumentCheckDigit));

        internal static string AmountInvalid => Get(nameof(AmountInvalid));

        internal static string NotInForceCreate => Get(nameof(NotInForceCreate));

        internal static string ShiftCreate => Get(nameof(ShiftCreate));

        internal static string ShiftOverlapCreate => Get(nameof(ShiftOverlapCreate));

        internal static string DailyLimitCreate => Get(nameof(DailyLimitCreate));

        internal static string WeeklyLimitCreate => Get(nameof(WeeklyLimitCreate));

        internal static string RestCreate => Get(nameof(RestCreate));

        internal static string AfdFrame => Get(nameof(AfdFrame));

        internal static string AfdSequence => Get(nameof(AfdSequence));

        internal static string AfdType => Get(nameof(AfdType));

        internal static string AfdMarking => Get(nameof(AfdMarking));

        internal static string AejFrame => Get(nameof(AejFrame));

        internal static string AejRecord => Get(nameof(AejRecord));

        internal static string SchemaViolation => Get(nameof(SchemaViolation));

        internal static string XmlMalformed => Get(nameof(XmlMalformed));

        internal static string SignatureInvalid => Get(nameof(SignatureInvalid));

        internal static string Format(string template, params object?[] arguments) =>
            string.Format(CultureInfo.GetCultureInfo("pt-BR"), template, arguments);

        private static string Get(string name) => Manager.GetString(name, CultureInfo.CurrentUICulture)!;
    }
}
