using System;

namespace VeritasLib.Time
{
    /// <summary>Valor de uma <see cref="VersionedTable{TKey, TValue}"/> associado a uma chave e a uma vigência.</summary>
    /// <typeparam name="TKey">Tipo da chave.</typeparam>
    /// <typeparam name="TValue">Tipo do valor.</typeparam>
    public sealed class VersionedEntry<TKey, TValue>
        where TKey : notnull
    {
        /// <summary>Cria a entrada.</summary>
        /// <param name="key">Chave, como o código de uma alíquota.</param>
        /// <param name="validity">Vigência do valor.</param>
        /// <param name="value">Valor vigente no período.</param>
        /// <exception cref="ArgumentNullException"><paramref name="key"/>, <paramref name="validity"/> ou <paramref name="value"/> é nulo.</exception>
        public VersionedEntry(TKey key, Validity validity, TValue value)
        {
            if (key is null)
            {
                throw new ArgumentNullException(nameof(key));
            }

            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            Key = key;
            Validity = validity ?? throw new ArgumentNullException(nameof(validity));
            Value = value;
        }

        /// <summary>Chave da entrada.</summary>
        public TKey Key { get; }

        /// <summary>Vigência do valor.</summary>
        public Validity Validity { get; }

        /// <summary>Valor vigente no período.</summary>
        public TValue Value { get; }
    }
}
