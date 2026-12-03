using System;
using System.Globalization;
using MaatLib.Fluent;
using MaatLib.Tax.Confaz;
using MaatLib.Tax.Pgfn;
using MaatLib.Tax.ReceitaFederal;
using MaatLib.Tax.Sefaz;
using MaatLib.Tax.SimplesNacional;
using MaatLib.Tax.TaxReform;
using MaatLib.Time;

namespace MaatLib.Tax.Internal
{
    /// <summary>Fábricas das regras fluentes do módulo. As extensões públicas só escolhem a fábrica e a sobrecarga.</summary>
    internal static class TaxRules
    {
        // ----- SEFAZ -----
        internal static IFieldRule<T, string?> StateRegistration<T>(Func<T, string?> state, StateRegistrationValidators validators)
        {
            Guard.NotNull(state, nameof(state));
            Guard.NotNull(validators, nameof(validators));
            return Compare<T>(StateRegistrationErrorCodes.Invalid, () => TaxMessages.StateRegistrationInvalid, state, (value, uf) => Sefaz.StateRegistration.Create(value, uf, validators).IsSuccess);
        }

        internal static IFieldRule<T, string?> StateRegistrationOrExempt<T>(Func<T, string?> state)
        {
            Guard.NotNull(state, nameof(state));
            return Compare<T>(StateRegistrationErrorCodes.Invalid, () => TaxMessages.StateRegistrationOrExemptInvalid, state, (value, uf) => Sefaz.StateRegistration.IsExempt(value) || Sefaz.StateRegistration.IsValid(value, uf));
        }

        internal static IFieldRule<T, TaxpayerIndicator> TaxpayerIndicator<T>(Func<T, string?> registration)
        {
            Guard.NotNull(registration, nameof(registration));
            return new DelegateRule<T, TaxpayerIndicator>(StateRegistrationErrorCodes.Indicator, () => TaxMessages.StateRegistrationIndicator, (instance, indicator) =>
            {
                var text = string.Concat(registration(instance), null).Trim();
                var informed = text.Length > 0 && !Sefaz.StateRegistration.IsExempt(text);
                return indicator == Sefaz.TaxpayerIndicator.Contributor ? informed : indicator != Sefaz.TaxpayerIndicator.ExemptContributor || !informed;
            }, instance => registration(instance));
        }

        internal static IFieldRule<T, string?> IcmsCst<T>() => Text<T>(CstErrorCodes.Icms, () => TaxMessages.IcmsCstInvalid, Sefaz.IcmsCst.IsValid);

        internal static IFieldRule<T, string?> Csosn<T>() => Text<T>(CsosnErrorCodes.Invalid, () => TaxMessages.CsosnInvalid, Sefaz.Csosn.IsValid);

        internal static IFieldRule<T, int> IcmsOrigin<T>() =>
            new DelegateRule<T, int>(CstErrorCodes.Origin, () => TaxMessages.IcmsOriginInvalid, (_, origin) => origin >= 0 && origin <= 8, _ => null);

        internal static IFieldRule<T, string?> MatchesTaxRegime<T>(Func<T, TaxRegimeCode?> crt)
        {
            Guard.NotNull(crt, nameof(crt));
            return new DelegateRule<T, string?>(CstErrorCodes.Regime, () => TaxMessages.IcmsRegimeMismatch, (instance, value) =>
            {
                var regime = crt(instance);
                if (value is null || regime is null)
                {
                    return true;
                }

                return regime == TaxRegimeCode.SimplesNacional || regime == TaxRegimeCode.Mei ? Sefaz.Csosn.IsValid(value) : Sefaz.IcmsCst.IsValid(value);
            }, instance => (int)crt(instance)!);
        }

        internal static IFieldRule<T, decimal> InterstateRate<T>(Func<T, string?> origin, Func<T, string?> destination, Func<T, IcmsOrigin?> productOrigin)
        {
            Guard.NotNull(origin, nameof(origin));
            Guard.NotNull(destination, nameof(destination));
            Guard.NotNull(productOrigin, nameof(productOrigin));
            Func<T, decimal?> expected = instance => productOrigin(instance) is IcmsOrigin product
                ? IcmsRates.Interstate(origin(instance), destination(instance), product).Match(found => (decimal?)found, _ => null)
                : null;
            return new DelegateRule<T, decimal>(IcmsErrorCodes.InterstateRate, () => TaxMessages.InterstateRateInvalid,
                (instance, rate) => !(expected(instance) is decimal found) || found == rate,
                instance => expected(instance));
        }

        internal static IFieldRule<T, string?> TaxBenefitCode<T>(Func<T, string?> state)
        {
            Guard.NotNull(state, nameof(state));
            return Compare<T>(IcmsErrorCodes.BenefitCode, () => TaxMessages.BenefitCodeInvalid, state, (value, uf) => Sefaz.TaxBenefitCode.Create(value).Match(code => code.IsFrom(uf), _ => false));
        }

        internal static IAsyncFieldRule<T, string?> EnabledTaxpayer<T>(ITaxpayerRegistryQuery query, Func<T, string?> state)
        {
            Guard.NotNull(query, nameof(query));
            Guard.NotNull(state, nameof(state));
            return new AsyncQueryRule<T>(StateRegistrationErrorCodes.NotEnabled, () => TaxMessages.StateRegistrationNotEnabled, async (instance, value, token) =>
                !Sefaz.StateRegistration.Create(value, state(instance)).TryGetValue(out var registration)
                || (await query.QueryAsync(registration, token).ConfigureAwait(false)).Match(situation => situation == TaxpayerSituation.Enabled, _ => false));
        }

        // ----- CONFAZ -----
        internal static IFieldRule<T, string?> Cfop<T>() => Text<T>(CfopErrorCodes.Invalid, () => TaxMessages.CfopInvalid, Confaz.Cfop.IsValid);

        internal static IFieldRule<T, string?> CfopDestination<T>(Func<T, string?> origin, Func<T, string?> destination)
        {
            Guard.NotNull(origin, nameof(origin));
            Guard.NotNull(destination, nameof(destination));
            return CfopDestination<T>(instance => Scope(origin(instance), destination(instance)));
        }

        internal static IFieldRule<T, string?> CfopDestination<T>(Func<T, OperationScope?> destination)
        {
            Guard.NotNull(destination, nameof(destination));
            return new DelegateRule<T, string?>(CfopErrorCodes.Destination, () => TaxMessages.CfopDestination, (instance, value) =>
            {
                if (value is null)
                {
                    return true;
                }

                var scope = destination(instance);
                if (!scope.HasValue)
                {
                    return true;
                }

                var scopeValue = scope.GetValueOrDefault();
                return Confaz.Cfop.Create(value).Match(cfop => cfop.IsCompatibleWith(scopeValue), _ => true);
            }, instance => ScopeName(destination(instance)));
        }

        internal static IFieldRule<T, string?> Cest<T>() => Text<T>(CestErrorCodes.Invalid, () => TaxMessages.CestInvalid, Confaz.Cest.IsValid);

        internal static IFieldRule<T, string?> CestMatchesNcm<T>(Func<T, string?> ncm)
        {
            Guard.NotNull(ncm, nameof(ncm));
            return Compare<T>(CestErrorCodes.NcmMismatch, () => TaxMessages.CestNcmMismatch, ncm, (value, code) => Confaz.Cest.Create(value).Match(cest => cest.MatchesNcm(code), _ => true));
        }

        internal static IFieldRule<T, string?> ImportContentSheet<T>() => Text<T>(IcmsErrorCodes.ImportContentSheet, () => TaxMessages.FciInvalid, Confaz.ImportContentSheet.IsValid);

        internal static IFieldRule<T, string?> FciRequiredForOrigin<T>(Func<T, IcmsOrigin?> origin)
        {
            Guard.NotNull(origin, nameof(origin));
            return new DelegateRule<T, string?>(IcmsErrorCodes.ImportContentSheetRequired, () => TaxMessages.FciRequired, (instance, value) =>
                !(origin(instance) is IcmsOrigin product && Confaz.ImportContentSheet.IsRequiredFor(product)) || !string.IsNullOrWhiteSpace(value),
                instance => (int)origin(instance)!);
        }

        internal static IFieldRule<T, string?> IcmsAdjustmentCode<T>(Func<T, string?> state)
        {
            Guard.NotNull(state, nameof(state));
            return Compare<T>(IcmsErrorCodes.AdjustmentCode, () => TaxMessages.AdjustmentCodeInvalid, state, (value, uf) => Confaz.IcmsAdjustmentCode.Create(value).Match(code => code.IsFrom(uf), _ => false));
        }

        // ----- Receita Federal -----
        internal static IFieldRule<T, string?> Ncm<T>() => Text<T>(NcmErrorCodes.Invalid, () => TaxMessages.NcmInvalid, ReceitaFederal.Ncm.IsValid);

        internal static IFieldRule<T, string?> ExTipi<T>(Func<T, string?> ncm)
        {
            Guard.NotNull(ncm, nameof(ncm));
            return Compare<T>(NcmErrorCodes.ExTipi, () => TaxMessages.ExTipiInvalid, ncm, (value, code) => TaxTables.Embedded.FindExTipi(Chars.Clean(code), Chars.Clean(value).PadLeft(2, '0')).IsSuccess);
        }

        internal static IFieldRule<T, string?> IpiCst<T>() => Text<T>(CstErrorCodes.Ipi, () => TaxMessages.IpiCstInvalid, ReceitaFederal.IpiCst.IsValid);

        internal static IFieldRule<T, string?> IpiLegalFramework<T>() => Text<T>(CstErrorCodes.IpiLegalFramework, () => TaxMessages.IpiLegalFrameworkInvalid, ReceitaFederal.IpiLegalFramework.IsValid);

        internal static IFieldRule<T, string?> IpiFrameworkMatchesCst<T>(Func<T, string?> cst)
        {
            Guard.NotNull(cst, nameof(cst));
            return Compare<T>(CstErrorCodes.IpiFrameworkMismatch, () => TaxMessages.IpiFrameworkMismatch, cst, (value, code) =>
                ReceitaFederal.IpiLegalFramework.Create(value).Match(framework => framework.Allows(Chars.Clean(code)), _ => true));
        }

        internal static IFieldRule<T, string?> PisCofinsCst<T>() => Text<T>(CstErrorCodes.PisCofins, () => TaxMessages.PisCofinsCstInvalid, ReceitaFederal.PisCofinsCst.IsValid);

        internal static IFieldRule<T, string?> NatureOfRevenue<T>(Func<T, string?> cst)
        {
            Guard.NotNull(cst, nameof(cst));
            return Compare<T>(CstErrorCodes.NatureOfRevenue, () => TaxMessages.NatureOfRevenueInvalid, cst, (value, code) =>
                ReceitaFederal.PisCofinsCst.Create(code).Match(
                    found => HasNatureOfRevenue(found, Chars.Clean(value)),
                    _ => true));
        }

        internal static IFieldRule<T, string?> DarfRevenueCode<T>() => Text<T>(ReceitaFederalErrorCodes.DarfCode, () => TaxMessages.DarfCodeInvalid, ReceitaFederal.DarfRevenueCode.IsValid);

        internal static IFieldRule<T, decimal> DarfPayable<T>() =>
            new DelegateRule<T, decimal>(ReceitaFederalErrorCodes.DarfMinimum, () => TaxMessages.DarfMinimum, (_, total) => FederalWithholding.IsPayable(total), _ => FederalWithholding.MinimumDarf);

        internal static IFieldRule<T, TaxRegime> AdmitsRevenue<T>(Func<T, decimal?> revenue, IClock clock)
        {
            Guard.NotNull(revenue, nameof(revenue));
            Guard.NotNull(clock, nameof(clock));
            return new DelegateRule<T, TaxRegime>(ReceitaFederalErrorCodes.Regime, () => TaxMessages.RegimeRevenue, (instance, regime) =>
            {
                var amount = revenue(instance);
                if (amount is null)
                {
                    return true;
                }

                if (regime == TaxRegime.PresumedProfit)
                {
                    return amount <= 78000000m;
                }

                return regime != TaxRegime.SimplesNacional
                    || TaxTables.Embedded.FindSimplesNacionalLimits(clock.Today).Match(limits => amount <= limits.GrossRevenue, _ => true);
            }, instance => revenue(instance));
        }

        // ----- Simples Nacional -----
        internal static IFieldRule<T, decimal> SimplesLimit<T>(IClock clock, Func<SimplesNacionalLimits, decimal> limit, string code, Func<string> message)
        {
            Guard.NotNull(clock, nameof(clock));
            Func<decimal?> current = () => TaxTables.Embedded.FindSimplesNacionalLimits(clock.Today).Match(limits => (decimal?)limit(limits), _ => null);
            return new DelegateRule<T, decimal>(code, message, (_, revenue) => !(current() is decimal maximum) || revenue <= maximum, _ => current());
        }

        internal static IFieldRule<T, string?> AllowedInSimplesNacional<T>() =>
            Text<T>(SimplesNacionalErrorCodes.ImpedingActivity, () => TaxMessages.SimplesImpedingActivity, value =>
                TaxTables.Embedded.FindSimplesNacionalActivity(Chars.Clean(value)).Value != SimplesNacionalActivity.Impeding);

        internal static IFieldRule<T, decimal> AllowsIcmsCredit<T>(Func<T, string?> csosn)
        {
            Guard.NotNull(csosn, nameof(csosn));
            return new DelegateRule<T, decimal>(CsosnErrorCodes.Credit, () => TaxMessages.CsosnCredit, (instance, credit) =>
                credit == 0m || Sefaz.Csosn.Create(csosn(instance)).Match(code => code.AllowsCredit, _ => true), instance => csosn(instance));
        }

        internal static IFieldRule<T, SimplesNacionalAnnex> MatchesFactorR<T>(Func<T, decimal?> payroll, Func<T, decimal?> rbt12, IClock clock)
        {
            Guard.NotNull(payroll, nameof(payroll));
            Guard.NotNull(rbt12, nameof(rbt12));
            Guard.NotNull(clock, nameof(clock));
            Func<T, SimplesNacionalAnnex?> expected = instance => payroll(instance) is decimal folha && rbt12(instance) is decimal receita
                ? new SimplesNacionalCalculator().AnnexByFactorR(folha, receita, clock.Today).Match(annex => (SimplesNacionalAnnex?)annex, _ => null)
                : null;
            return new DelegateRule<T, SimplesNacionalAnnex>(SimplesNacionalErrorCodes.FactorR, () => TaxMessages.FactorRMismatch, (instance, annex) =>
                (annex != SimplesNacionalAnnex.III && annex != SimplesNacionalAnnex.V) || !(expected(instance) is SimplesNacionalAnnex found) || found == annex,
                instance => expected(instance));
        }

        internal static IFieldRule<T, DateTime> PgdasDeadline<T>(Func<T, DateTime?> period)
        {
            Guard.NotNull(period, nameof(period));
            Func<T, DateTime?> deadline = instance => period(instance) is DateTime month ? new SimplesNacionalCalculator().PgdasDeadline(month) : (DateTime?)null;
            return new DelegateRule<T, DateTime>(SimplesNacionalErrorCodes.Deadline, () => TaxMessages.PgdasDeadline, (instance, date) => !(date.Date > deadline(instance)), instance => deadline(instance)?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
        }

        // ----- PGFN -----
        internal static IFieldRule<T, string?> DebtInscriptionNumber<T>() => Text<T>(PgfnErrorCodes.Inscription, () => TaxMessages.DebtInscriptionInvalid, Pgfn.DebtInscriptionNumber.IsValid);

        internal static IFieldRule<T, TaxClearanceCertificate?> ValidCertificate<T>(IClock clock)
        {
            Guard.NotNull(clock, nameof(clock));
            return new DelegateRule<T, TaxClearanceCertificate?>(PgfnErrorCodes.Certificate, () => TaxMessages.CertificateInvalid, (_, certificate) => certificate is null || certificate.IsValidOn(clock.Today), _ => null);
        }

        internal static IAsyncFieldRule<T, string?> RegularTaxStatus<T>(ITaxClearanceQuery query, IClock clock)
        {
            Guard.NotNull(query, nameof(query));
            Guard.NotNull(clock, nameof(clock));
            return new AsyncQueryRule<T>(PgfnErrorCodes.Certificate, () => TaxMessages.TaxStatusIrregular, async (_, value, token) =>
                (await query.QueryAsync(Chars.Clean(value), token).ConfigureAwait(false)).Match(certificate => certificate.IsValidOn(clock.Today), _ => false));
        }

        internal static IAsyncFieldRule<T, string?> NoEnrolledDebts<T>(IEnrolledDebtQuery query)
        {
            Guard.NotNull(query, nameof(query));
            return new AsyncQueryRule<T>(PgfnErrorCodes.Debts, () => TaxMessages.EnrolledDebts, async (_, value, token) =>
                (await query.QueryAsync(Chars.Clean(value), token).ConfigureAwait(false)).Match(situation => !situation.HasEnrolledDebts && !situation.HasProtest, _ => false));
        }

        // ----- Reforma tributária -----
        internal static IFieldRule<T, string?> IbsCbsCst<T>() => Text<T>(IbsCbsErrorCodes.Cst, () => TaxMessages.IbsCbsCstInvalid, TaxReform.IbsCbsCst.IsValid);

        internal static IFieldRule<T, string?> ClassTrib<T>() => Text<T>(IbsCbsErrorCodes.ClassTrib, () => TaxMessages.ClassTribInvalid, TaxReform.ClassTrib.IsValid);

        internal static IFieldRule<T, string?> ClassTribMatchesCst<T>(Func<T, string?> cst)
        {
            Guard.NotNull(cst, nameof(cst));
            return Compare<T>(IbsCbsErrorCodes.ClassTribMismatch, () => TaxMessages.ClassTribMismatch, cst, (value, code) => Chars.Clean(value).StartsWith(Chars.Clean(code), StringComparison.Ordinal) && Chars.Clean(code).Length == 3);
        }

        internal static IFieldRule<T, string?> ClassTribDocument<T>(int model) =>
            new DelegateRule<T, string?>(IbsCbsErrorCodes.Document, () => TaxMessages.ClassTribDocument, (_, value) =>
                value is null || AllowedIn(value, model), _ => model);

        internal static IFieldRule<T, decimal> LegalRate<T>(TaxReformTribute tribute, Func<T, DateTime?> date)
        {
            Guard.NotNull(date, nameof(date));
            Func<T, decimal?> expected = instance => date(instance) is DateTime day
                ? TaxTables.Embedded.FindIbsCbsRates(day).Match(rates => rates.RateFor(tribute), _ => null)
                : null;
            return new DelegateRule<T, decimal>(IbsCbsErrorCodes.Rate, () => TaxMessages.LegalRate, (instance, rate) => !(expected(instance) is decimal found) || found == rate, instance => expected(instance));
        }

        internal static IFieldRule<T, decimal> ReductionMatchesClassTrib<T>(Func<T, string?> classTrib, TaxReformTribute tribute)
        {
            Guard.NotNull(classTrib, nameof(classTrib));
            Func<T, decimal?> expected = instance => TaxReform.ClassTrib.Create(classTrib(instance)).Match(code => (decimal?)code.ReductionFor(tribute), _ => null);
            return new DelegateRule<T, decimal>(IbsCbsErrorCodes.Reduction, () => TaxMessages.ReductionMismatch, (instance, reduction) => !(expected(instance) is decimal found) || found == reduction, instance => expected(instance));
        }

        internal static IFieldRule<T, TField> RequiredForSelectiveTax<T, TField>(Func<T, string?> ncm, Func<T, DateTime?> date)
        {
            Guard.NotNull(ncm, nameof(ncm));
            Guard.NotNull(date, nameof(date));
            return new DelegateRule<T, TField>(IbsCbsErrorCodes.SelectiveTax, () => TaxMessages.SelectiveTaxRequired, (instance, value) =>
                value is object || !(date(instance) is DateTime day) || !TaxTables.Embedded.IsSubjectToSelectiveTax(Chars.Clean(ncm(instance)), day).Value,
                instance => ncm(instance));
        }

        internal static IFieldRule<T, decimal> MatchesComputedAmount<T>(Func<T, decimal?> taxBase, Func<T, decimal?> rate, Func<T, decimal?> reduction)
        {
            Guard.NotNull(taxBase, nameof(taxBase));
            Guard.NotNull(rate, nameof(rate));
            Guard.NotNull(reduction, nameof(reduction));
            Func<T, decimal?> expected = instance => taxBase(instance) is decimal amount && rate(instance) is decimal percent
                ? TaxReformRates.Compute(amount, percent, reduction(instance) ?? 0m).Match(value => (decimal?)value, _ => null)
                : null;
            return new DelegateRule<T, decimal>(IbsCbsErrorCodes.Amount, () => TaxMessages.AmountMismatch, (instance, value) => !(expected(instance) is decimal found) || found == value, instance => expected(instance));
        }

        internal static IFieldRule<T, TField> GroupRequiredByCst<T, TField>(Func<T, string?> cst, IbsCbsGroup group)
        {
            Guard.NotNull(cst, nameof(cst));
            Func<T, GroupRequirement?> requirement = instance => RequirementFor(cst(instance), group);
            return new DelegateRule<T, TField>(IbsCbsErrorCodes.Group, () => TaxMessages.GroupMismatch, (instance, value) =>
            {
                var required = requirement(instance);
                return required is null || required == GroupRequirement.Optional || (value is object) == (required == GroupRequirement.Required);
            }, instance => cst(instance));
        }

        // Métodos próprios, e não lambdas dentro das lambdas das regras, para não gerar o ramo do delegate em cache.
        private static bool HasNatureOfRevenue(PisCofinsCst cst, string code)
        {
            foreach (var table in cst.NatureOfRevenueTables)
            {
                if (TaxTables.Embedded.FindNatureOfRevenue(table, code).IsSuccess)
                {
                    return true;
                }
            }

            return cst.NatureOfRevenueTables.Count == 0;
        }

        private static bool AllowedIn(string value, int model) => TaxReform.ClassTrib.Create(value).Match(code => code.IsAllowedIn(model), _ => true);

        private static GroupRequirement? RequirementFor(string? cst, IbsCbsGroup group) =>
            TaxReform.IbsCbsCst.Create(cst).Match(code => (GroupRequirement?)code.RequirementFor(group), _ => null);

        private static string? ScopeName(OperationScope? scope) =>
            scope == OperationScope.Internal ? "interna" : scope == OperationScope.Interstate ? "interestadual" : "exterior";

        private static OperationScope? Scope(string? origin, string? destination)
        {
            if (origin is null || destination is null)
            {
                return null;
            }

            if (string.Equals(destination.Trim(), "EX", StringComparison.OrdinalIgnoreCase))
            {
                return OperationScope.Foreign;
            }

            return string.Equals(origin.Trim(), destination.Trim(), StringComparison.OrdinalIgnoreCase) ? OperationScope.Internal : OperationScope.Interstate;
        }

        private static DelegateRule<T, string?> Text<T>(string code, Func<string> message, Func<string, bool> accepts) =>
            new DelegateRule<T, string?>(code, message, (_, value) => value is null || accepts(value), _ => null);

        private static DelegateRule<T, string?> Compare<T>(string code, Func<string> message, Func<T, string?> other, Func<string, string, bool> accepts) =>
            new DelegateRule<T, string?>(code, message, (instance, value) => value is null || !(other(instance) is string compare) || accepts(value, compare), instance => other(instance));
    }
}
