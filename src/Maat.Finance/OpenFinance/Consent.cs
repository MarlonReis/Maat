using System;
using System.Collections.Generic;
using System.Linq;
using MaatLib.Finance.Internal;

namespace MaatLib.Finance.OpenFinance
{
    /// <summary>Situação de um consentimento do Open Finance Brasil.</summary>
    /// <remarks>Especificação da API de consentimentos (v3): <c>AWAITING_AUTHORISATION</c>, <c>AUTHORISED</c>, <c>REJECTED</c> e <c>CONSUMED</c>.</remarks>
    public enum ConsentStatus
    {
        /// <summary>Aguardando a autorização do cliente.</summary>
        AwaitingAuthorisation = 0,

        /// <summary>Autorizado.</summary>
        Authorised = 1,

        /// <summary>Rejeitado ou revogado.</summary>
        Rejected = 2,

        /// <summary>Consumido (pagamento efetivado).</summary>
        Consumed = 3,
    }

    /// <summary>Regras de consentimento do Open Finance Brasil: validade, situação, transições e permissões.</summary>
    /// <remarks>
    /// Resolução Conjunta 1/2020 (art. 10: consentimento com finalidade, prazo de até 12 meses e dados determinados) e especificação da API de
    /// consentimentos v3: a validade vai até 12 meses da criação; as transições são de aguardando para autorizado ou rejeitado e de autorizado
    /// para consumido ou rejeitado (revogação); toda solicitação de dados inclui <c>RESOURCES_READ</c>.
    /// </remarks>
    /// <example>
    /// <code>
    /// bool valid = ConsentRules.IsExpirationValid(new DateTime(2026, 1, 10), new DateTime(2027, 1, 10)); // true
    /// Result&lt;IReadOnlyList&lt;string&gt;&gt; permissions = ConsentRules.ValidatePermissions(new[] { "ACCOUNTS_READ", "RESOURCES_READ" });
    /// </code>
    /// </example>
    public static class ConsentRules
    {
        /// <summary>Validade máxima do consentimento, em meses.</summary>
        public const int MaxValidityMonths = 12;

        /// <summary>Permissão obrigatória em todo consentimento de dados.</summary>
        public const string ResourcesRead = "RESOURCES_READ";

        private static readonly string[] StatusCodes = { "AWAITING_AUTHORISATION", "AUTHORISED", "REJECTED", "CONSUMED" };

        // switch em vez de HashSet estático: os rótulos de case são constantes, e a lista não depende de um inicializador estático.
        private static bool IsKnownPermission(string permission)
        {
            switch (permission)
            {
                case "ACCOUNTS_READ":
                case "ACCOUNTS_BALANCES_READ":
                case "ACCOUNTS_TRANSACTIONS_READ":
                case "ACCOUNTS_OVERDRAFT_LIMITS_READ":
                case "CREDIT_CARDS_ACCOUNTS_READ":
                case "CREDIT_CARDS_ACCOUNTS_BILLS_READ":
                case "CREDIT_CARDS_ACCOUNTS_BILLS_TRANSACTIONS_READ":
                case "CREDIT_CARDS_ACCOUNTS_LIMITS_READ":
                case "CREDIT_CARDS_ACCOUNTS_TRANSACTIONS_READ":
                case "CUSTOMERS_PERSONAL_IDENTIFICATIONS_READ":
                case "CUSTOMERS_PERSONAL_ADITTIONALINFO_READ":
                case "CUSTOMERS_BUSINESS_IDENTIFICATIONS_READ":
                case "CUSTOMERS_BUSINESS_ADITTIONALINFO_READ":
                case "FINANCINGS_READ":
                case "FINANCINGS_SCHEDULED_INSTALMENTS_READ":
                case "FINANCINGS_PAYMENTS_READ":
                case "FINANCINGS_WARRANTIES_READ":
                case "INVOICE_FINANCINGS_READ":
                case "INVOICE_FINANCINGS_SCHEDULED_INSTALMENTS_READ":
                case "INVOICE_FINANCINGS_PAYMENTS_READ":
                case "INVOICE_FINANCINGS_WARRANTIES_READ":
                case "LOANS_READ":
                case "LOANS_SCHEDULED_INSTALMENTS_READ":
                case "LOANS_PAYMENTS_READ":
                case "LOANS_WARRANTIES_READ":
                case "UNARRANGED_ACCOUNTS_OVERDRAFT_READ":
                case "UNARRANGED_ACCOUNTS_OVERDRAFT_SCHEDULED_INSTALMENTS_READ":
                case "UNARRANGED_ACCOUNTS_OVERDRAFT_PAYMENTS_READ":
                case "UNARRANGED_ACCOUNTS_OVERDRAFT_WARRANTIES_READ":
                case "BANK_FIXED_INCOMES_READ":
                case "CREDIT_FIXED_INCOMES_READ":
                case "FUNDS_READ":
                case "VARIABLE_INCOMES_READ":
                case "TREASURE_TITLES_READ":
                case "EXCHANGES_READ":
                case ResourcesRead:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>Indica se a data de expiração é posterior à criação e não passa de 12 meses.</summary>
        /// <param name="createdAt">Criação do consentimento.</param>
        /// <param name="expiresAt">Expiração pedida.</param>
        /// <returns><see langword="true"/> quando a validade está entre a criação (exclusive) e 12 meses depois (inclusive).</returns>
        public static bool IsExpirationValid(DateTime createdAt, DateTime expiresAt) => expiresAt > createdAt && expiresAt <= createdAt.AddMonths(MaxValidityMonths);

        /// <summary>Converte a situação da API.</summary>
        /// <param name="code">AWAITING_AUTHORISATION, AUTHORISED, REJECTED ou CONSUMED.</param>
        /// <returns>Sucesso com a situação; ou falha <see cref="OpenFinanceErrorCodes.ConsentStatus"/>.</returns>
        public static Result<ConsentStatus> ParseStatus(string? code)
        {
            var index = Array.IndexOf(StatusCodes, code);
            return index < 0
                ? Fail.NotFound<ConsentStatus>(OpenFinanceErrorCodes.ConsentStatus, "situação de consentimento", string.Concat(code, null))
                : Result.Success((ConsentStatus)index);
        }

        /// <summary>Indica se a transição de situação é permitida.</summary>
        /// <param name="from">Situação atual.</param>
        /// <param name="to">Nova situação.</param>
        /// <returns><see langword="true"/> para aguardando → autorizado ou rejeitado, e autorizado → consumido ou rejeitado.</returns>
        public static bool CanTransition(ConsentStatus from, ConsentStatus to) =>
            (from == ConsentStatus.AwaitingAuthorisation && (to == ConsentStatus.Authorised || to == ConsentStatus.Rejected))
            || (from == ConsentStatus.Authorised && (to == ConsentStatus.Consumed || to == ConsentStatus.Rejected));

        /// <summary>Valida as permissões de um consentimento de dados.</summary>
        /// <param name="permissions">Permissões pedidas.</param>
        /// <returns>
        /// Sucesso com as permissões; ou falha <see cref="OpenFinanceErrorCodes.ConsentPermissions"/> quando a lista é nula, vazia, tem repetição,
        /// permissão desconhecida ou não inclui <c>RESOURCES_READ</c>.
        /// </returns>
        public static Result<IReadOnlyList<string>> ValidatePermissions(IEnumerable<string>? permissions)
        {
            var list = (permissions ?? Enumerable.Empty<string>()).ToList();
            var valid = list.Contains(ResourcesRead) && list.Distinct(StringComparer.Ordinal).Count() == list.Count && list.All(IsKnownPermission);
            return valid
                ? Result.Success<IReadOnlyList<string>>(list)
                : Fail.With<IReadOnlyList<string>>(OpenFinanceErrorCodes.ConsentPermissions, FinanceMessages.ConsentPermissionsCreate);
        }
    }
}
