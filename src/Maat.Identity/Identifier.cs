using System;

namespace MaatLib.Identity
{
    /// <summary>Base dos objetos de valor de identificação (CPF, CNPJ, CEP, GTIN...): valor normalizado, máscara e igualdade por valor.</summary>
    /// <typeparam name="TSelf">O próprio tipo do identificador.</typeparam>
    /// <remarks>
    /// Segue a convenção da casa ("parse, don't validate"): o objeto só é criado pela fábrica estática <c>Create(string)</c>,
    /// que devolve <see cref="Result{T}"/>. Depois de criado, ele é sempre válido, imutável e thread-safe.
    /// Os identificadores devem ser guardados como texto (<see cref="Value"/>), nunca como número, para não perder zeros à esquerda.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Cpf&gt; cpf = Cpf.Create("529.982.247-25");
    /// string text = cpf.Match(c =&gt; c.Format(), errors =&gt; errors[0].Message); // "529.982.247-25"
    /// </code>
    /// </example>
    public abstract class Identifier<TSelf> : IEquatable<TSelf>
        where TSelf : Identifier<TSelf>
    {
        /// <summary>Inicializa o identificador com o valor já normalizado e validado.</summary>
        /// <param name="value">Valor sem máscara.</param>
        private protected Identifier(string value) => Value = value;

        /// <summary>Valor normalizado, sem máscara (só dígitos ou, no CNPJ alfanumérico, dígitos e letras maiúsculas).</summary>
        public string Value { get; }

        /// <summary>Compara dois identificadores pelo valor.</summary>
        /// <param name="left">Primeiro identificador.</param>
        /// <param name="right">Segundo identificador.</param>
        /// <returns><see langword="true"/> quando os dois são nulos ou têm o mesmo valor.</returns>
        public static bool operator ==(Identifier<TSelf>? left, Identifier<TSelf>? right) =>
            left is null ? right is null : left.Equals(right as TSelf);

        /// <summary>Compara dois identificadores pelo valor.</summary>
        /// <param name="left">Primeiro identificador.</param>
        /// <param name="right">Segundo identificador.</param>
        /// <returns><see langword="true"/> quando os valores são diferentes.</returns>
        public static bool operator !=(Identifier<TSelf>? left, Identifier<TSelf>? right) => !(left == right);

        /// <summary>Devolve o valor com a máscara oficial.</summary>
        /// <returns>O valor formatado, como <c>529.982.247-25</c>.</returns>
        public abstract string Format();

        /// <summary>Devolve o valor com parte dos caracteres ocultos, para exibição e registro em conformidade com a LGPD.</summary>
        /// <returns>O valor mascarado, como <c>***.982.247-**</c>.</returns>
        /// <remarks>Lei 13.709/2018 (LGPD), art. 6º, III (necessidade) e art. 46 (segurança).</remarks>
        public abstract string Mask();

        /// <summary>Compara com outro identificador do mesmo tipo.</summary>
        /// <param name="other">Outro identificador.</param>
        /// <returns><see langword="true"/> quando os valores são iguais (comparação ordinal).</returns>
        public bool Equals(TSelf? other) => other is object && string.Equals(Value, other.Value, StringComparison.Ordinal);

        /// <summary>Compara com outro objeto.</summary>
        /// <param name="obj">Outro objeto.</param>
        /// <returns><see langword="true"/> quando é um identificador do mesmo tipo e com o mesmo valor.</returns>
        public override bool Equals(object? obj) => Equals(obj as TSelf);

        /// <summary>Código de hash do valor.</summary>
        /// <returns>O hash ordinal de <see cref="Value"/>.</returns>
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);

        /// <summary>Devolve o valor formatado (<see cref="Format"/>).</summary>
        /// <returns>O valor com máscara.</returns>
        public override string ToString() => Format();
    }
}
