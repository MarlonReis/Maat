using System;

namespace VeritasLib
{
    /// <summary>
    /// Tipo sem valor, usado como resultado de validações que não produzem saída, como em <see cref="Result{T}"/> de <see cref="Unit"/>.
    /// </summary>
    /// <remarks>Equivale ao <c>void</c> em um contexto genérico, conforme o padrão funcional Either/Result.</remarks>
    public readonly struct Unit : IEquatable<Unit>
    {
        /// <summary>A única instância de <see cref="Unit"/>.</summary>
        public static readonly Unit Value;

        /// <summary>Compara duas instâncias. Toda instância é igual a qualquer outra.</summary>
        /// <param name="left">Primeira instância.</param>
        /// <param name="right">Segunda instância.</param>
        /// <returns>Sempre <see langword="true"/>.</returns>
        public static bool operator ==(Unit left, Unit right) => left.Equals(right);

        /// <summary>Compara duas instâncias. Nenhuma instância é diferente de outra.</summary>
        /// <param name="left">Primeira instância.</param>
        /// <param name="right">Segunda instância.</param>
        /// <returns>Sempre <see langword="false"/>.</returns>
        public static bool operator !=(Unit left, Unit right) => !left.Equals(right);

        /// <summary>Indica se esta instância é igual a outra <see cref="Unit"/>.</summary>
        /// <param name="other">Instância a comparar.</param>
        /// <returns>Sempre <see langword="true"/>.</returns>
        public bool Equals(Unit other) => true;

        /// <summary>Indica se o objeto informado é um <see cref="Unit"/>.</summary>
        /// <param name="obj">Objeto a comparar.</param>
        /// <returns><see langword="true"/> quando <paramref name="obj"/> é um <see cref="Unit"/>.</returns>
        public override bool Equals(object? obj) => obj is Unit;

        /// <summary>Devolve o código de hash, que é sempre zero.</summary>
        /// <returns>Zero.</returns>
        public override int GetHashCode() => 0;

        /// <summary>Representação textual de <see cref="Unit"/>.</summary>
        /// <returns>O texto <c>()</c>.</returns>
        public override string ToString() => "()";
    }
}
