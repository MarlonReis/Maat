using System;
using System.Collections.Generic;
using System.Globalization;
using MaatLib.Fluent;
using MaatLib.Finance.Bacen;
using MaatLib.Finance.Cmn;
using MaatLib.Finance.OpenFinance;
using MaatLib.Finance.Pix;
using MaatLib.Time;

namespace MaatLib.Finance.Internal
{
    /// <summary>Fábricas das regras fluentes do módulo. As extensões públicas só escolhem a fábrica e a sobrecarga.</summary>
    internal static class FinanceRules
    {
        // ----- Bacen -----
        internal static IFieldRule<T, string?> Compe<T>() => Text<T>(BankErrorCodes.Compe, () => FinanceMessages.CompeInvalid, Bacen.Compe.IsValid);

        internal static IFieldRule<T, string?> Ispb<T>() => Text<T>(BankErrorCodes.Ispb, () => FinanceMessages.IspbInvalid, Bacen.Ispb.IsValid);

        internal static IFieldRule<T, string?> BankAccount<T>(Func<T, string?> bankCode)
        {
            Guard.NotNull(bankCode, nameof(bankCode));
            return new DelegateRule<T, string?>(BankErrorCodes.Account, () => FinanceMessages.AccountInvalid,
                (instance, value) => value is null || Bacen.BankAccount.IsValid(bankCode(instance), value), instance => bankCode(instance));
        }

        internal static IFieldRule<T, string?> AccountType<T>() => Text<T>(BankErrorCodes.AccountType, () => FinanceMessages.AccountTypeInvalid, AccountTypes.IsValid);

        internal static IFieldRule<T, string?> ReferenceIndex<T>() => Text<T>(BankErrorCodes.ReferenceIndex, () => FinanceMessages.ReferenceIndexInvalid, ReferenceIndexes.IsValid);

        internal static IFieldRule<T, string?> FxPurpose<T>() => Text<T>(BankErrorCodes.FxPurpose, () => FinanceMessages.FxPurposeInvalid, Bacen.FxPurpose.IsValid);

        internal static IFieldRule<T, decimal> InformalExchange<T>() =>
            Amount<T>(BankErrorCodes.InformalExchange, () => FinanceMessages.InformalExchange, (_, amount) => ExchangeLimits.IsInformalTradeAllowed(amount));

        internal static IFieldRule<T, decimal> CashDeclared<T>(Func<T, bool> declared)
        {
            Guard.NotNull(declared, nameof(declared));
            return Amount<T>(BankErrorCodes.CashDeclaration, () => FinanceMessages.CashDeclaration,
                (instance, amount) => !ExchangeLimits.RequiresCashDeclaration(amount) || declared(instance));
        }

        // ----- CMN -----
        internal static IFieldRule<T, decimal> ConsistentCet<T>(Func<T, decimal> financedAmount, Func<T, DateTime> releaseDate, Func<T, IEnumerable<CashFlow>?> flows)
        {
            Guard.NotNull(financedAmount, nameof(financedAmount));
            Guard.NotNull(releaseDate, nameof(releaseDate));
            Guard.NotNull(flows, nameof(flows));
            return Amount<T>(BankErrorCodes.Cet, () => FinanceMessages.CetInvalid, (instance, cet) =>
                flows(instance) is IEnumerable<CashFlow> found && EffectiveCost.Check(cet, financedAmount(instance), releaseDate(instance), found).IsSuccess);
        }

        internal static IFieldRule<T, decimal> OverdraftRate<T>() =>
            Amount<T>(BankErrorCodes.OverdraftRate, () => FinanceMessages.OverdraftRate, (_, rate) => CreditLimits.IsOverdraftRateAllowed(rate));

        internal static IFieldRule<T, decimal> RevolvingCharges<T>(Func<T, decimal> principal)
        {
            Guard.NotNull(principal, nameof(principal));
            return new DelegateRule<T, decimal>(BankErrorCodes.RevolvingCharges, () => FinanceMessages.RevolvingCharges,
                (instance, charges) => CreditLimits.IsRevolvingChargeAllowed(charges, principal(instance)), instance => principal(instance));
        }

        internal static IFieldRule<T, CreditStage> CreditStage<T>(Func<T, int> daysOverdue)
        {
            Guard.NotNull(daysOverdue, nameof(daysOverdue));
            return new DelegateRule<T, CreditStage>(BankErrorCodes.CreditStage, () => FinanceMessages.CreditStage,
                (instance, stage) => CreditStages.IsAdequate(stage, daysOverdue(instance)), instance => (int)CreditStages.MinimumFor(daysOverdue(instance)) + 1);
        }

        internal static IFieldRule<T, decimal> ExpectedLoss<T>(Func<T, decimal> exposure)
        {
            Guard.NotNull(exposure, nameof(exposure));
            return new DelegateRule<T, decimal>(BankErrorCodes.ExpectedLoss, () => FinanceMessages.ExpectedLoss,
                (instance, loss) => CreditStages.IsExpectedLossValid(loss, exposure(instance)), instance => exposure(instance));
        }

        internal static IFieldRule<T, decimal> ConsignedMargin<T>(Func<T, decimal> netIncome, ConsignedRegime regime, ConsignedProduct product)
        {
            Guard.NotNull(netIncome, nameof(netIncome));
            Cmn.ConsignedMargin.Percent(regime, product);
            Func<T, decimal?> margin = instance => Cmn.ConsignedMargin.Available(netIncome(instance), regime, product).Match(found => (decimal?)found, _ => null);
            return new DelegateRule<T, decimal>(BankErrorCodes.ConsignedMargin, () => FinanceMessages.ConsignedMargin,
                (instance, installment) => installment <= margin(instance), instance => margin(instance));
        }

        internal static IFieldRule<T, decimal> CorrespondentFee<T>() =>
            Amount<T>(BankErrorCodes.CorrespondentFee, () => FinanceMessages.CorrespondentFee, (_, fee) => BankingCorrespondent.IsFeeAllowed(fee));

        // ----- Pix -----
        internal static IFieldRule<T, string?> PixKey<T>() => Text<T>(PixErrorCodes.Key, () => FinanceMessages.PixKeyInvalid, Pix.PixKey.IsValid);

        internal static IFieldRule<T, string?> PixKey<T>(PixKeyType type)
        {
            var name = Pix.PixKey.Describe(type);
            return new DelegateRule<T, string?>(PixErrorCodes.KeyOfType, () => FinanceMessages.PixKeyOfType,
                (_, value) => value is null || Pix.PixKey.Create(value, type).IsSuccess, _ => name);
        }

        internal static IFieldRule<T, string?> BrCode<T>() => Text<T>(PixErrorCodes.BrCode, () => FinanceMessages.BrCodeInvalid, Pix.BrCode.IsValid);

        internal static IFieldRule<T, string?> EndToEndId<T>() => Text<T>(PixErrorCodes.EndToEndId, () => FinanceMessages.EndToEndIdInvalid, Pix.EndToEndId.IsValid);

        internal static IFieldRule<T, string?> StaticTxId<T>() => Text<T>(PixErrorCodes.StaticTxId, () => FinanceMessages.StaticTxId, TxId.IsValidStatic);

        internal static IFieldRule<T, string?> DynamicTxId<T>() => Text<T>(PixErrorCodes.DynamicTxId, () => FinanceMessages.DynamicTxId, TxId.IsValidDynamic);

        internal static IFieldRule<T, decimal> NightLimit<T>(Func<T, DateTime> moment, Func<T, decimal> limit)
        {
            Guard.NotNull(moment, nameof(moment));
            Guard.NotNull(limit, nameof(limit));
            return new DelegateRule<T, decimal>(PixErrorCodes.NightLimit, () => FinanceMessages.NightLimit,
                (instance, amount) => PixNightLimit.IsWithinLimit(amount, moment(instance), limit(instance)), instance => limit(instance));
        }

        internal static IFieldRule<T, DateTime?> MedRequest<T>(Func<T, DateTime> transactionDate)
        {
            Guard.NotNull(transactionDate, nameof(transactionDate));
            return OnOrBefore<T>(PixErrorCodes.MedDeadline, () => FinanceMessages.MedDeadline, instance => MedDeadlines.RequestDeadline(transactionDate(instance)));
        }

        internal static IFieldRule<T, DateTime?> MedContestation<T>(Func<T, DateTime> returnDate)
        {
            Guard.NotNull(returnDate, nameof(returnDate));
            return OnOrBefore<T>(PixErrorCodes.MedContestation, () => FinanceMessages.MedContestation, instance => MedDeadlines.ContestationDeadline(returnDate(instance)));
        }

        internal static IFieldRule<T, DateTime?> AutomaticWindow<T>(Func<T, DateTime> dueDate)
        {
            Guard.NotNull(dueDate, nameof(dueDate));
            return new DelegateRule<T, DateTime?>(PixErrorCodes.AutomaticWindow, () => FinanceMessages.AutomaticWindow,
                (instance, sent) => !(sent is DateTime date) || PixAutomatic.IsInstructionInWindow(date, dueDate(instance)), _ => null);
        }

        internal static IFieldRule<T, DateTime?> ScheduledPix<T>(IClock clock)
        {
            Guard.NotNull(clock, nameof(clock));
            return new DelegateRule<T, DateTime?>(PixErrorCodes.Schedule, () => FinanceMessages.Schedule,
                (_, scheduled) => !(scheduled is DateTime date) || PixAutomatic.IsSchedulable(date, clock.Today), _ => null);
        }

        internal static IFieldRule<T, string?> PixRecurrence<T>() =>
            Text<T>(PixErrorCodes.Recurrence, () => FinanceMessages.RecurrenceInvalid, code => PixAutomatic.ParseRecurrence(code).IsSuccess);

        internal static IFieldRule<T, DueChargeTerms?> DueCharge<T>() =>
            new DelegateRule<T, DueChargeTerms?>(PixErrorCodes.DueCharge, () => FinanceMessages.DueChargeInvalid, (_, terms) => terms is null || terms.Validate().IsSuccess, _ => null);

        // ----- Open Finance -----
        internal static IFieldRule<T, DateTime?> ConsentExpiration<T>(Func<T, DateTime> createdAt)
        {
            Guard.NotNull(createdAt, nameof(createdAt));
            return new DelegateRule<T, DateTime?>(OpenFinanceErrorCodes.ConsentExpiration, () => FinanceMessages.ConsentExpiration,
                (instance, expires) => !(expires is DateTime date) || ConsentRules.IsExpirationValid(createdAt(instance), date), _ => null);
        }

        internal static IFieldRule<T, string?> ConsentStatus<T>() =>
            Text<T>(OpenFinanceErrorCodes.ConsentStatus, () => FinanceMessages.ConsentStatusInvalid, code => ConsentRules.ParseStatus(code).IsSuccess);

        internal static IFieldRule<T, ConsentStatus> ConsentTransition<T>(Func<T, ConsentStatus> previous)
        {
            Guard.NotNull(previous, nameof(previous));
            return new DelegateRule<T, ConsentStatus>(OpenFinanceErrorCodes.ConsentTransition, () => FinanceMessages.ConsentTransition,
                (instance, status) => ConsentRules.CanTransition(previous(instance), status), instance => previous(instance));
        }

        internal static IFieldRule<T, IEnumerable<string>?> ConsentPermissions<T>() =>
            new DelegateRule<T, IEnumerable<string>?>(OpenFinanceErrorCodes.ConsentPermissions, () => FinanceMessages.ConsentPermissionsInvalid,
                (_, permissions) => permissions is null || ConsentRules.ValidatePermissions(permissions).IsSuccess, _ => null);

        internal static IFieldRule<T, string?> SigningAlgorithm<T>() =>
            Text<T>(OpenFinanceErrorCodes.SigningAlgorithm, () => FinanceMessages.SigningAlgorithm, FapiSecurity.IsSigningAlgorithmAllowed);

        internal static IFieldRule<T, string?> TlsVersion<T>() => Text<T>(OpenFinanceErrorCodes.TlsVersion, () => FinanceMessages.TlsVersion, FapiSecurity.IsTlsVersionAllowed);

        internal static IFieldRule<T, string?> CertificateBound<T>(Func<T, string?> certificateThumbprint)
        {
            Guard.NotNull(certificateThumbprint, nameof(certificateThumbprint));
            return new DelegateRule<T, string?>(OpenFinanceErrorCodes.CertificateBinding, () => FinanceMessages.CertificateBinding,
                (instance, token) => token is null || FapiSecurity.IsCertificateBound(token, certificateThumbprint(instance)), _ => null);
        }

        internal static IFieldRule<T, PaymentInitiation?> PaymentInitiation<T>() =>
            new DelegateRule<T, PaymentInitiation?>(OpenFinanceErrorCodes.Payment, () => FinanceMessages.PaymentInvalid, (_, payment) => payment is null || payment.Validate().IsSuccess, _ => null);

        internal static IAsyncFieldRule<T, string?> ActiveParticipant<T>(IParticipantDirectory directory)
        {
            Guard.NotNull(directory, nameof(directory));
            return new AsyncQueryRule<T>(OpenFinanceErrorCodes.Participant, () => FinanceMessages.Participant, async (_, id, token) =>
                (await directory.IsActiveAsync(id, token).ConfigureAwait(false)).Match(active => active, _ => false));
        }

        internal static IAsyncFieldRule<T, string?> OpenFinanceSchema<T>(IJsonSchemaValidator validator, string schemaId)
        {
            Guard.NotNull(validator, nameof(validator));
            Guard.NotNull(schemaId, nameof(schemaId));
            return new AsyncQueryRule<T>(OpenFinanceErrorCodes.Schema, () => FinanceMessages.Schema, async (_, json, token) =>
                (await validator.IsValidAsync(json, schemaId, token).ConfigureAwait(false)).Match(valid => valid, _ => false));
        }

        // ----- FEBRABAN -----
        internal static IFieldRule<T, string?> BoletoBarcode<T>() => Text<T>(BoletoErrorCodes.Barcode, () => FinanceMessages.BoletoBarcode, Febraban.BoletoBarcode.IsValid);

        internal static IFieldRule<T, string?> BoletoLine<T>() => Text<T>(BoletoErrorCodes.Line, () => FinanceMessages.BoletoLine, Febraban.BoletoLine.IsValid);

        internal static IFieldRule<T, string?> CollectionCode<T>() => Text<T>(BoletoErrorCodes.Collection, () => FinanceMessages.CollectionCode, Febraban.CollectionCode.IsValid);

        internal static IFieldRule<T, string?> CnabOccurrence<T>(Func<T, string?> bankCode)
        {
            Guard.NotNull(bankCode, nameof(bankCode));
            return new DelegateRule<T, string?>(CnabErrorCodes.Occurrence, () => FinanceMessages.CnabOccurrence,
                (instance, code) => code is null || FinanceTables.Embedded.FindOccurrence(string.Concat(bankCode(instance), null), code).IsSuccess, instance => bankCode(instance));
        }

        // ----- auxiliares -----
        private static DelegateRule<T, string?> Text<T>(string code, Func<string> message, Func<string, bool> accepts) =>
            new DelegateRule<T, string?>(code, message, (_, value) => value is null || accepts(value), _ => null);

        private static DelegateRule<T, decimal> Amount<T>(string code, Func<string> message, Func<T, decimal, bool> accepts) =>
            new DelegateRule<T, decimal>(code, message, accepts, _ => null);

        private static DelegateRule<T, DateTime?> OnOrBefore<T>(string code, Func<string> message, Func<T, DateTime> due) =>
            new DelegateRule<T, DateTime?>(code, message, (instance, date) => !(date?.Date > due(instance)), instance => due(instance).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
    }
}
