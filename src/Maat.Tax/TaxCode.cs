using System;

namespace MaatLib.Tax
{
    /// <summary>Base dos códigos fiscais de tabela (NCM, CFOP, CST, CSOSN, CEST, cClassTrib...): valor normalizado e igualdade por valor.</summary>
    /// <typeparam name="TSelf">O próprio tipo do código.</typeparam>
    /// <remarks>
    /// Segue a convenção da casa ("parse, don't validate"): o código só é criado pela fábrica estática <c>Create</c>, que devolve
    /// <see cref="Result{T}"/>. Depois de criado, ele é válido, imutável e thread-safe. Guarde os códigos como texto, nunca como número,
    /// para não perder zeros à esquerda.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Cfop&gt; cfop = Cfop.Create("5.102");
    /// string text = cfop.Match(c =&gt; c.Value, errors =&gt; errors[0].Message); // "5102"
    /// </code>
    /// </example>
    public abstract class TaxCode<TSelf> : IEquatable<TSelf>
        where TSelf : TaxCode<TSelf>
    {
        /// <summary>Inicializa o código com o valor já normalizado e validado.</summary>
        /// <param name="value">Valor sem máscara.</param>
        private protected TaxCode(string value) => Value = value;

        /// <summary>Valor normalizado, sem máscara.</summary>
        public string Value { get; }

        /// <summary>Compara dois códigos pelo valor.</summary>
        /// <param name="left">Primeiro código.</param>
        /// <param name="right">Segundo código.</param>
        /// <returns><see langword="true"/> quando os dois são nulos ou têm o mesmo valor.</returns>
        public static bool operator ==(TaxCode<TSelf>? left, TaxCode<TSelf>? right) =>
            left is null ? right is null : left.Equals(right as TSelf);

        /// <summary>Compara dois códigos pelo valor.</summary>
        /// <param name="left">Primeiro código.</param>
        /// <param name="right">Segundo código.</param>
        /// <returns><see langword="true"/> quando os valores são diferentes.</returns>
        public static bool operator !=(TaxCode<TSelf>? left, TaxCode<TSelf>? right) => !(left == right);

        /// <summary>Compara com outro código do mesmo tipo.</summary>
        /// <param name="other">Outro código.</param>
        /// <returns><see langword="true"/> quando os valores são iguais (comparação ordinal).</returns>
        public bool Equals(TSelf? other) => other is object && string.Equals(Value, other.Value, StringComparison.Ordinal);

        /// <summary>Compara com outro objeto.</summary>
        /// <param name="obj">Outro objeto.</param>
        /// <returns><see langword="true"/> quando é um código do mesmo tipo e com o mesmo valor.</returns>
        public override bool Equals(object? obj) => Equals(obj as TSelf);

        /// <summary>Código de hash do valor.</summary>
        /// <returns>O hash ordinal de <see cref="Value"/>.</returns>
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);

        /// <summary>Devolve o valor (sem máscara).</summary>
        /// <returns>O mesmo que <see cref="Value"/>.</returns>
        public override string ToString() => Value;
    }
}
