using System;
using System.Collections.Generic;
using MaatLib.Finance.Internal;

namespace MaatLib.Finance.Bacen
{
    /// <summary>Registro imutável das estratégias de DV de agência e conta, indexado pelo código COMPE.</summary>
    /// <remarks>
    /// <see cref="Default"/> traz Banco do Brasil (001), Bradesco (237) e Itaú (341). Bancos sem estratégia registrada têm só o formato conferido
    /// (dígitos e DV opcional), porque o cálculo não é público para todas as instituições. <see cref="With"/> devolve um novo registro.
    /// </remarks>
    /// <example>
    /// <code>
    /// AccountCheckDigits registry = AccountCheckDigits.Default.With(new MeuBancoCheckDigit());
    /// </code>
    /// </example>
    public sealed class AccountCheckDigits
    {
        private readonly Dictionary<string, IAccountCheckDigitCalculator> calculators;

        private AccountCheckDigits(Dictionary<string, IAccountCheckDigitCalculator> calculators) => this.calculators = calculators;

        /// <summary>Registro com as estratégias embutidas.</summary>
        public static AccountCheckDigits Default { get; } = new AccountCheckDigits(new Dictionary<string, IAccountCheckDigitCalculator>(StringComparer.Ordinal))
            .With(new BancoDoBrasilCheckDigit())
            .With(new BradescoCheckDigit())
            .With(new ItauCheckDigit());

        /// <summary>Devolve um novo registro com a estratégia acrescentada, ou trocada quando o banco já tinha uma.</summary>
        /// <param name="calculator">Estratégia do banco.</param>
        /// <returns>O novo registro; o atual não muda.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="calculator"/> é nulo.</exception>
        public AccountCheckDigits With(IAccountCheckDigitCalculator calculator)
        {
            Guard.NotNull(calculator, nameof(calculator));
            var copy = new Dictionary<string, IAccountCheckDigitCalculator>(calculators, StringComparer.Ordinal) { [calculator.BankCode] = calculator };
            return new AccountCheckDigits(copy);
        }

        /// <summary>Busca a estratégia do banco.</summary>
        /// <param name="bankCode">Código COMPE.</param>
        /// <param name="calculator">A estratégia, quando registrada.</param>
        /// <returns><see langword="true"/> quando o banco tem estratégia.</returns>
        public bool TryGet(string bankCode, out IAccountCheckDigitCalculator calculator) =>
            calculators.TryGetValue(string.Concat(bankCode, null), out calculator!);
    }
}
