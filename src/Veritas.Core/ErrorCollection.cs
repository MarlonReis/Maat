using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using VeritasLib.Internal;

namespace VeritasLib
{
    /// <summary>
    /// Coleção imutável e nunca vazia de <see cref="Error"/>, carregada por um <see cref="Result{T}"/> em falha.
    /// </summary>
    /// <remarks>A ordem dos erros é preservada. A igualdade é por valor e considera a ordem.</remarks>
    /// <example>
    /// <code>
    /// var erros = new ErrorCollection(
    ///     new Error("VER.CPF.INVALID", "CPF inválido.", "Cpf"),
    ///     new Error("VER.EMAIL.INVALID", "E-mail inválido.", "Email"));
    /// </code>
    /// </example>
    public sealed class ErrorCollection : IReadOnlyList<Error>, IEquatable<ErrorCollection>
    {
        private readonly Error[] items;

        /// <summary>Cria a coleção a partir dos erros informados.</summary>
        /// <param name="errors">Erros, com ao menos um item e nenhum nulo.</param>
        /// <exception cref="ArgumentNullException"><paramref name="errors"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="errors"/> é vazio ou contém nulo.</exception>
        public ErrorCollection(params Error[] errors)
            : this((IEnumerable<Error>)errors)
        {
        }

        /// <summary>Cria a coleção a partir dos erros informados.</summary>
        /// <param name="errors">Erros, com ao menos um item e nenhum nulo.</param>
        /// <exception cref="ArgumentNullException"><paramref name="errors"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="errors"/> é vazio ou contém nulo.</exception>
        public ErrorCollection(IEnumerable<Error> errors)
        {
            if (errors is null)
            {
                throw new ArgumentNullException(nameof(errors));
            }

            items = errors.ToArray();
            if (items.Length == 0)
            {
                throw new ArgumentException(CoreMessages.ErrorCollectionEmpty, nameof(errors));
            }

            if (Array.IndexOf(items, null) != -1)
            {
                throw new ArgumentException(CoreMessages.CollectionNullItem, nameof(errors));
            }
        }

        /// <summary>Quantidade de erros, sempre maior que zero.</summary>
        public int Count => items.Length;

        /// <summary>Obtém o erro na posição informada.</summary>
        /// <param name="index">Posição, a partir de zero.</param>
        /// <returns>O erro na posição.</returns>
        /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> está fora da coleção.</exception>
        public Error this[int index] => items[index];

        /// <summary>Compara duas coleções por valor.</summary>
        /// <param name="left">Primeira coleção.</param>
        /// <param name="right">Segunda coleção.</param>
        /// <returns><see langword="true"/> quando têm os mesmos erros, na mesma ordem.</returns>
        public static bool operator ==(ErrorCollection? left, ErrorCollection? right) => Equals(left, right);

        /// <summary>Compara duas coleções por valor.</summary>
        /// <param name="left">Primeira coleção.</param>
        /// <param name="right">Segunda coleção.</param>
        /// <returns><see langword="true"/> quando os erros ou a ordem diferem.</returns>
        public static bool operator !=(ErrorCollection? left, ErrorCollection? right) => !Equals(left, right);

        /// <summary>Cria uma nova coleção com os erros desta seguidos dos erros de <paramref name="other"/>.</summary>
        /// <param name="other">Coleção a acrescentar.</param>
        /// <returns>Uma nova coleção com todos os erros.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="other"/> é nulo.</exception>
        public ErrorCollection Concat(ErrorCollection other)
        {
            if (other is null)
            {
                throw new ArgumentNullException(nameof(other));
            }

            return new ErrorCollection(items.Concat(other.items));
        }

        /// <summary>Devolve um enumerador dos erros.</summary>
        /// <returns>O enumerador.</returns>
        public IEnumerator<Error> GetEnumerator() => ((IEnumerable<Error>)items).GetEnumerator();

        /// <inheritdoc/>
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        /// <summary>Indica se esta coleção é igual a outra, por valor e na mesma ordem.</summary>
        /// <param name="other">Coleção a comparar.</param>
        /// <returns><see langword="true"/> quando têm os mesmos erros, na mesma ordem.</returns>
        public bool Equals(ErrorCollection? other) => other is object && items.SequenceEqual(other.items);

        /// <summary>Indica se o objeto é uma <see cref="ErrorCollection"/> igual a esta.</summary>
        /// <param name="obj">Objeto a comparar.</param>
        /// <returns><see langword="true"/> quando os erros são iguais.</returns>
        public override bool Equals(object? obj) => Equals(obj as ErrorCollection);

        /// <summary>Código de hash baseado no primeiro erro.</summary>
        /// <returns>O código de hash.</returns>
        public override int GetHashCode() => items[0].GetHashCode();

        /// <summary>Representação textual com os erros separados por <c>; </c>.</summary>
        /// <returns>O texto da coleção.</returns>
        public override string ToString() => string.Join("; ", items.Select(error => error.ToString()));

        internal static ErrorCollection? Merge(params ErrorCollection?[] parts)
        {
            var errors = parts.Where(part => part is object).SelectMany(part => part!).ToArray();
            return errors.Length == 0 ? null : new ErrorCollection(errors);
        }
    }
}
