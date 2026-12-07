using System;

namespace MaatLib.Finance.Bacen
{
    /// <summary>Tipo de conta transacional, com o código ISO 20022 usado no Pix e no Open Finance.</summary>
    /// <remarks>Resolução CMN 4.753/2019 (contas de depósito), Resolução BCB 80/2021 (conta de pagamento) e manual do DICT (CACC, SVGS, TRAN, SLRY).</remarks>
    public enum AccountType
    {
        /// <summary>Conta corrente (<c>CACC</c>).</summary>
        Checking = 0,

        /// <summary>Conta de poupança (<c>SVGS</c>).</summary>
        Savings = 1,

        /// <summary>Conta de pagamento pré-paga (<c>TRAN</c>).</summary>
        Payment = 2,

        /// <summary>Conta salário (<c>SLRY</c>).</summary>
        Salary = 3,
    }

    /// <summary>Conversão entre <see cref="AccountType"/> e os códigos ISO 20022 do Pix e do Open Finance.</summary>
    /// <remarks>Manual do DICT e especificação de pagamentos do Open Finance Brasil.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;AccountType&gt; type = AccountTypes.FromCode("SVGS"); // AccountType.Savings
    /// </code>
    /// </example>
    public static class AccountTypes
    {
        private static readonly string[] Codes = { "CACC", "SVGS", "TRAN", "SLRY" };

        /// <summary>Converte o código ISO 20022 no tipo de conta.</summary>
        /// <param name="code">Código com 4 letras maiúsculas.</param>
        /// <returns>Sucesso com o tipo; ou falha <see cref="BankErrorCodes.AccountType"/> quando o código não existe.</returns>
        public static Result<AccountType> FromCode(string? code)
        {
            var index = Array.IndexOf(Codes, code);
            return index < 0
                ? Internal.Fail.NotFound<AccountType>(BankErrorCodes.AccountType, "tipo de conta", string.Concat(code, null))
                : Result.Success((AccountType)index);
        }

        /// <summary>Devolve o código ISO 20022 do tipo de conta.</summary>
        /// <param name="type">Tipo de conta.</param>
        /// <returns>O código, como <c>CACC</c>.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="type"/> não é um valor definido.</exception>
        public static string ToCode(AccountType type) =>
            type >= AccountType.Checking && type <= AccountType.Salary ? Codes[(int)type] : throw new ArgumentOutOfRangeException(nameof(type));

        /// <summary>Indica se o texto é um código de tipo de conta.</summary>
        /// <param name="code">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="FromCode"/> teria sucesso.</returns>
        public static bool IsValid(string? code) => FromCode(code).IsSuccess;
    }
}
