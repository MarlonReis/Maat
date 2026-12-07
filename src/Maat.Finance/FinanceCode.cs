using System;

namespace MaatLib.Finance
{
    /// <summary>Base dos códigos do módulo: objeto de valor imutável com igualdade ordinal pelo texto.</summary>
    /// <typeparam name="TSelf">O próprio tipo do código.</typeparam>
    /// <remarks>Cada código derivado cria as instâncias por <c>Create(string)</c>, que devolve <see cref="Result{T}"/>.</remarks>
    public abstract class FinanceCode<TSelf> : IEquatable<TSelf>
        where TSelf : FinanceCode<TSelf>
    {
        private protected FinanceCode(string value) => Value = value;

        /// <summary>O código, sem máscara.</summary>
        public string Value { get; }

        /// <summary>Compara dois códigos pelo valor.</summary>
        /// <param name="left">Primeiro código.</param>
        /// <param name="right">Segundo código.</param>
        /// <returns><see langword="true"/> quando os dois têm o mesmo valor ou são nulos.</returns>
        public static bool operator ==(FinanceCode<TSelf>? left, FinanceCode<TSelf>? right) =>
            left is null ? right is null : left.Equals(right as TSelf);

        /// <summary>Compara dois códigos pelo valor.</summary>
        /// <param name="left">Primeiro código.</param>
        /// <param name="right">Segundo código.</param>
        /// <returns><see langword="true"/> quando os valores diferem.</returns>
        public static bool operator !=(FinanceCode<TSelf>? left, FinanceCode<TSelf>? right) => !(left == right);

        /// <summary>Compara com outro código pelo valor.</summary>
        /// <param name="other">Outro código.</param>
        /// <returns><see langword="true"/> quando os valores são iguais.</returns>
        public bool Equals(TSelf? other) => other is object && string.Equals(Value, other.Value, StringComparison.Ordinal);

        /// <inheritdoc/>
        public override bool Equals(object? obj) => Equals(obj as TSelf);

        /// <inheritdoc/>
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);

        /// <summary>Devolve o código.</summary>
        /// <returns>O mesmo que <see cref="Value"/>.</returns>
        public override string ToString() => Value;
    }
}
