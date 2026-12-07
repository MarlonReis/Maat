using System;
using MaatLib.Finance.Internal;

namespace MaatLib.Finance.Bacen
{
    /// <summary>Agência e conta de um banco, com os dígitos verificadores conferidos pela estratégia do banco.</summary>
    /// <remarks>
    /// O DV da agência é opcional (muitos cadastros guardam a agência sem ele), mas, se vier, precisa conferir; o DV da conta é obrigatório.
    /// Bancos sem estratégia em <see cref="AccountCheckDigits"/> têm só o formato conferido: agência com até 5 dígitos, conta com até 20 e DV
    /// de um caractere alfanumérico. Resolução CMN 4.753/2019 (abertura de contas) e manuais de cobrança dos bancos.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;BankAccount&gt; account = BankAccount.Create("001", "0001-9/00012345-X");
    /// Maat.For(payment).Field(x =&gt; x.Account).BankAccount(x =&gt; x.BankCode).Validate();
    /// </code>
    /// </example>
    public sealed class BankAccount : IEquatable<BankAccount>
    {
        private const int GenericAgencyLength = 5;
        private const int GenericAccountLength = 20;

        private BankAccount(string bankCode, string agency, char? agencyDigit, string number, char digit)
        {
            BankCode = bankCode;
            Agency = agency;
            AgencyDigit = agencyDigit;
            Number = number;
            Digit = digit;
        }

        /// <summary>Código COMPE do banco.</summary>
        public string BankCode { get; }

        /// <summary>Agência, sem o DV; completada com zeros quando o banco tem estratégia registrada.</summary>
        public string Agency { get; }

        /// <summary>DV da agência, quando informado.</summary>
        public char? AgencyDigit { get; }

        /// <summary>Número da conta, sem o DV; completado com zeros quando o banco tem estratégia registrada.</summary>
        public string Number { get; }

        /// <summary>DV da conta.</summary>
        public char Digit { get; }

        /// <summary>Compara duas contas pelo valor.</summary>
        /// <param name="left">Primeira conta.</param>
        /// <param name="right">Segunda conta.</param>
        /// <returns><see langword="true"/> quando as duas são iguais ou nulas.</returns>
        public static bool operator ==(BankAccount? left, BankAccount? right) => left is null ? right is null : left.Equals(right);

        /// <summary>Compara duas contas pelo valor.</summary>
        /// <param name="left">Primeira conta.</param>
        /// <param name="right">Segunda conta.</param>
        /// <returns><see langword="true"/> quando diferem.</returns>
        public static bool operator !=(BankAccount? left, BankAccount? right) => !(left == right);

        /// <summary>Cria a conta a partir do texto <c>agência[-dv]/conta-dv</c>, com as estratégias de <see cref="AccountCheckDigits.Default"/>.</summary>
        /// <param name="bankCode">Código COMPE do banco.</param>
        /// <param name="text">Agência e conta separadas por barra, como <c>0001-9/00012345-X</c>.</param>
        /// <returns>Sucesso com a conta; ou as falhas de <see cref="Create(string, string, string, AccountCheckDigits)"/>.</returns>
        public static Result<BankAccount> Create(string? bankCode, string? text) => Create(bankCode, text, AccountCheckDigits.Default);

        /// <summary>Cria a conta a partir do texto <c>agência[-dv]/conta-dv</c>.</summary>
        /// <param name="bankCode">Código COMPE do banco.</param>
        /// <param name="text">Agência e conta separadas por barra.</param>
        /// <param name="registry">Estratégias de DV por banco.</param>
        /// <returns>Sucesso com a conta; <see cref="BankErrorCodes.AccountFormat"/> quando falta a barra; ou as falhas de <see cref="Create(string, string, string, AccountCheckDigits)"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="registry"/> é nulo.</exception>
        public static Result<BankAccount> Create(string? bankCode, string? text, AccountCheckDigits registry)
        {
            var parts = string.Concat(text, null).Split('/');
            return parts.Length == 2
                ? Create(bankCode, parts[0], parts[1], registry)
                : Fail.Format<BankAccount>(BankErrorCodes.AccountFormat, "agência e conta", text, "agência/conta-DV");
        }

        /// <summary>Cria a conta a partir da agência e da conta separadas.</summary>
        /// <param name="bankCode">Código COMPE do banco.</param>
        /// <param name="agency">Agência, com ou sem DV após hífen.</param>
        /// <param name="account">Conta com DV após hífen.</param>
        /// <param name="registry">Estratégias de DV por banco.</param>
        /// <returns>
        /// Sucesso com a conta; ou falha <see cref="BankErrorCodes.CompeFormat"/> (banco sem 3 dígitos), <see cref="BankErrorCodes.AgencyFormat"/>,
        /// <see cref="BankErrorCodes.AgencyCheckDigit"/>, <see cref="BankErrorCodes.AccountFormat"/> ou <see cref="BankErrorCodes.AccountCheckDigit"/>.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="registry"/> é nulo.</exception>
        public static Result<BankAccount> Create(string? bankCode, string? agency, string? account, AccountCheckDigits registry)
        {
            Guard.NotNull(registry, nameof(registry));
            var bank = Chars.Clean(bankCode);
            if (!Chars.AreDigits(bank, 3))
            {
                return Fail.Format<BankAccount>(BankErrorCodes.CompeFormat, "código COMPE", bankCode, "3 dígitos");
            }

            var hasCalculator = registry.TryGet(bank, out var calculator);
            var agencyParts = Split(agency, hasCalculator ? calculator.AgencyLength : GenericAgencyLength);
            var accountParts = Split(account, hasCalculator ? calculator.AccountLength : GenericAccountLength);
            if (agencyParts.Number is null)
            {
                return Fail.Format<BankAccount>(BankErrorCodes.AgencyFormat, "agência", agency, "dígitos com DV opcional");
            }

            if (accountParts.Number is null || accountParts.Digit is null)
            {
                return Fail.Format<BankAccount>(BankErrorCodes.AccountFormat, "conta", account, "dígitos e DV");
            }

            return hasCalculator
                ? Check(bank, agencyParts, accountParts, calculator, agency, account)
                : Result.Success(new BankAccount(bank, agencyParts.Number, agencyParts.Digit, accountParts.Number, accountParts.Digit.Value));
        }

        /// <summary>Indica se a conta é válida com as estratégias padrão.</summary>
        /// <param name="bankCode">Código COMPE do banco.</param>
        /// <param name="text">Agência e conta separadas por barra.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string, string)"/> teria sucesso.</returns>
        public static bool IsValid(string? bankCode, string? text) => Create(bankCode, text).IsSuccess;

        /// <summary>Compara com outra conta pelo valor.</summary>
        /// <param name="other">Outra conta.</param>
        /// <returns><see langword="true"/> quando banco, agência e conta são iguais.</returns>
        public bool Equals(BankAccount? other) => other is object && string.Equals(ToString(), other.ToString(), StringComparison.Ordinal);

        /// <inheritdoc/>
        public override bool Equals(object? obj) => Equals(obj as BankAccount);

        /// <inheritdoc/>
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(ToString());

        /// <summary>Devolve banco, agência e conta, como <c>001 0001-9/00012345-X</c>.</summary>
        /// <returns>O texto da conta.</returns>
        public override string ToString() =>
            BankCode + " " + Agency + (AgencyDigit is char digit ? "-" + digit : string.Empty) + "/" + Number + "-" + Digit;

        private static Result<BankAccount> Check(string bank, Parts agencyParts, Parts accountParts, IAccountCheckDigitCalculator calculator, string? agency, string? account)
        {
            var agencyNumber = agencyParts.Number!.PadLeft(calculator.AgencyLength, '0');
            var accountNumber = accountParts.Number!.PadLeft(calculator.AccountLength, '0');
            var expectedAgency = calculator.ComputeAgencyDigit(agencyNumber);
            if (agencyParts.Digit is char informed)
            {
                if (!(expectedAgency is char expected))
                {
                    return Fail.Format<BankAccount>(BankErrorCodes.AgencyFormat, "agência", agency, "agência sem DV");
                }

                if (informed != expected)
                {
                    return Fail.CheckDigit<BankAccount>(BankErrorCodes.AgencyCheckDigit, "agência", agency);
                }
            }

            var accountDigit = accountParts.Digit!.Value;
            return calculator.ComputeAccountDigit(agencyNumber, accountNumber) == accountDigit
                ? Result.Success(new BankAccount(bank, agencyNumber, agencyParts.Digit, accountNumber, accountDigit))
                : Fail.CheckDigit<BankAccount>(BankErrorCodes.AccountCheckDigit, "conta", account);
        }

        /// <summary>Separa número e DV (após o hífen); número nulo quando o formato não confere.</summary>
        private static Parts Split(string? text, int maxLength)
        {
            var pieces = string.Concat(text, null).Trim().ToUpperInvariant().Split('-');
            var number = pieces[0];
            var digit = pieces.Length == 2 && pieces[1].Length == 1 && Chars.AreAlphanumeric(pieces[1]) ? pieces[1][0] : (char?)null;
            var validNumber = number.Length > 0 && number.Length <= maxLength && Chars.AreDigits(number, number.Length);
            return new Parts(validNumber && (pieces.Length == 1 || digit is object) ? number : null, digit);
        }

        private readonly struct Parts
        {
            internal Parts(string? number, char? digit)
            {
                Number = number;
                Digit = digit;
            }

            internal string? Number { get; }

            internal char? Digit { get; }
        }
    }
}
