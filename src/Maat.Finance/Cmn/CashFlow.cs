using System;

namespace MaatLib.Finance.Cmn
{
    /// <summary>Parcela de um contrato de crédito: data de pagamento e valor, usada no cálculo do CET.</summary>
    /// <remarks>Resolução CMN 4.881/2020: o CET considera todos os fluxos de pagamento, com juros, tributos, tarifas, seguros e demais encargos.</remarks>
    /// <example>
    /// <code>
    /// var flow = new CashFlow(new DateTime(2026, 2, 10), 525.30m);
    /// </code>
    /// </example>
    public readonly struct CashFlow : IEquatable<CashFlow>
    {
        /// <summary>Cria a parcela.</summary>
        /// <param name="date">Data do pagamento.</param>
        /// <param name="amount">Valor pago.</param>
        public CashFlow(DateTime date, decimal amount)
        {
            Date = date.Date;
            Amount = amount;
        }

        /// <summary>Data do pagamento.</summary>
        public DateTime Date { get; }

        /// <summary>Valor pago.</summary>
        public decimal Amount { get; }

        /// <summary>Compara duas parcelas.</summary>
        /// <param name="left">Primeira parcela.</param>
        /// <param name="right">Segunda parcela.</param>
        /// <returns><see langword="true"/> quando data e valor são iguais.</returns>
        public static bool operator ==(CashFlow left, CashFlow right) => left.Equals(right);

        /// <summary>Compara duas parcelas.</summary>
        /// <param name="left">Primeira parcela.</param>
        /// <param name="right">Segunda parcela.</param>
        /// <returns><see langword="true"/> quando diferem.</returns>
        public static bool operator !=(CashFlow left, CashFlow right) => !left.Equals(right);

        /// <summary>Compara com outra parcela.</summary>
        /// <param name="other">Outra parcela.</param>
        /// <returns><see langword="true"/> quando data e valor são iguais.</returns>
        public bool Equals(CashFlow other) => Date == other.Date && Amount == other.Amount;

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is CashFlow other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => Date.GetHashCode() ^ Amount.GetHashCode();
    }
}
