using System;
using MaatLib.Finance.Internal;

namespace MaatLib.Finance.Bacen
{
    /// <summary>Código de finalidade (natureza) de uma operação de câmbio, com 5 dígitos.</summary>
    /// <remarks>Resolução BCB 277/2022, Anexos III a V, que regulamenta o marco cambial (Lei 14.286/2021).</remarks>
    /// <example>
    /// <code>
    /// Result&lt;FxPurpose&gt; purpose = FxPurpose.Create("12005"); // exportação de mercadorias
    /// </code>
    /// </example>
    public sealed class FxPurpose : FinanceCode<FxPurpose>
    {
        internal FxPurpose(string value, string description)
            : base(value) => Description = description;

        /// <summary>Descrição da finalidade.</summary>
        public string Description { get; }

        /// <summary>Cria o código e confere se existe nas tabelas embutidas.</summary>
        /// <param name="text">Texto com 5 dígitos.</param>
        /// <returns>Sucesso com o código; ou falha <see cref="BankErrorCodes.FxPurposeFormat"/> ou <see cref="BankErrorCodes.FxPurposeNotFound"/>.</returns>
        public static Result<FxPurpose> Create(string? text) => Create(text, FinanceTables.Embedded);

        /// <summary>Cria o código e confere se existe nas tabelas informadas.</summary>
        /// <param name="text">Texto com 5 dígitos.</param>
        /// <param name="tables">Tabelas do módulo.</param>
        /// <returns>Sucesso com o código; ou falha <see cref="BankErrorCodes.FxPurposeFormat"/>, <see cref="BankErrorCodes.FxPurposeNotFound"/> ou a do provedor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<FxPurpose> Create(string? text, FinanceTables tables)
        {
            Guard.NotNull(tables, nameof(tables));
            var value = Chars.Clean(text);
            return Chars.AreDigits(value, 5)
                ? tables.FindFxPurpose(value)
                : Fail.Format<FxPurpose>(BankErrorCodes.FxPurposeFormat, "código de finalidade de câmbio", text, "5 dígitos");
        }

        /// <summary>Indica se o texto é um código de finalidade existente nas tabelas embutidas.</summary>
        /// <param name="text">Texto com 5 dígitos.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;
    }

    /// <summary>Limites do marco cambial para pessoas físicas.</summary>
    /// <remarks>
    /// Lei 14.286/2021: art. 3º, § 2º, permite a compra e venda de moeda estrangeira em espécie entre pessoas físicas, de forma eventual e não
    /// profissional, até US$ 500; art. 14 obriga a declarar à Receita Federal (e-DBV) o porte de valores acima de US$ 10.000 na entrada ou na saída do País.
    /// </remarks>
    /// <example>
    /// <code>
    /// bool allowed = ExchangeLimits.IsInformalTradeAllowed(450m); // true
    /// bool declare = ExchangeLimits.RequiresCashDeclaration(10000.01m); // true
    /// </code>
    /// </example>
    public static class ExchangeLimits
    {
        /// <summary>Limite, em dólares, da troca eventual de moeda em espécie entre pessoas físicas.</summary>
        public static decimal InformalTradeLimitUsd => 500m;

        /// <summary>Valor, em dólares, acima do qual o porte de recursos em viagem precisa ser declarado.</summary>
        public static decimal CashDeclarationThresholdUsd => 10000m;

        /// <summary>Indica se a troca entre pessoas físicas está dentro do limite.</summary>
        /// <param name="amountUsd">Valor em dólares, ou equivalente.</param>
        /// <returns><see langword="true"/> quando o valor é positivo e não passa de US$ 500.</returns>
        public static bool IsInformalTradeAllowed(decimal amountUsd) => amountUsd > 0m && amountUsd <= InformalTradeLimitUsd;

        /// <summary>Indica se o porte de valores exige declaração.</summary>
        /// <param name="amountUsd">Valor em dólares, ou equivalente.</param>
        /// <returns><see langword="true"/> quando o valor passa de US$ 10.000.</returns>
        public static bool RequiresCashDeclaration(decimal amountUsd) => amountUsd > CashDeclarationThresholdUsd;
    }
}
