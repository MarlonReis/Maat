using System;
using System.Collections.Generic;
using VeritasLib.Internal;

namespace VeritasLib.Tables
{
    /// <summary><see cref="IDomainTable{TKey, TItem}"/> em memória, imutável e thread-safe para leitura.</summary>
    /// <typeparam name="TKey">Tipo da chave.</typeparam>
    /// <typeparam name="TItem">Tipo do item.</typeparam>
    /// <example>
    /// <code>
    /// var ufs = new InMemoryTable&lt;string, string&gt;(new Dictionary&lt;string, string&gt; { ["SP"] = "São Paulo" }, StringComparer.Ordinal);
    /// Result&lt;string&gt; nome = ufs.Get("SP");
    /// </code>
    /// </example>
    public sealed class InMemoryTable<TKey, TItem> : IDomainTable<TKey, TItem>
        where TKey : notnull
    {
        private readonly Dictionary<TKey, TItem> items;

        /// <summary>Cria a tabela a partir dos pares chave e item.</summary>
        /// <param name="items">Pares chave e item, com chaves únicas e itens não nulos.</param>
        /// <param name="comparer">Comparador de chaves, ou <see langword="null"/> para o padrão.</param>
        /// <exception cref="ArgumentNullException"><paramref name="items"/> é nulo ou algum item é nulo.</exception>
        /// <exception cref="ArgumentException">Há chaves repetidas.</exception>
        public InMemoryTable(IEnumerable<KeyValuePair<TKey, TItem>> items, IEqualityComparer<TKey>? comparer = null)
        {
            if (items is null)
            {
                throw new ArgumentNullException(nameof(items));
            }

            this.items = new Dictionary<TKey, TItem>(comparer);
            foreach (var pair in items)
            {
                if (pair.Value is null)
                {
                    throw new ArgumentNullException(nameof(items));
                }

                this.items.Add(pair.Key, pair.Value);
            }
        }

        /// <summary>Quantidade de itens.</summary>
        public int Count => items.Count;

        /// <summary>Indica se a chave existe na tabela.</summary>
        /// <param name="key">Chave procurada.</param>
        /// <returns><see langword="true"/> quando a chave existe.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="key"/> é nulo.</exception>
        public bool Contains(TKey key) => items.ContainsKey(key);

        /// <summary>Obtém o item da chave.</summary>
        /// <param name="key">Chave procurada.</param>
        /// <returns>O item; ou a falha <see cref="CoreErrorCodes.TableKeyNotFound"/> quando a chave não existe.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="key"/> é nulo.</exception>
        public Result<TItem> Get(TKey key) =>
            items.TryGetValue(key, out var item)
                ? Result.Success(item)
                : Result.Failure<TItem>(CoreErrorCodes.TableKeyNotFound, CoreMessages.Format(CoreMessages.TableKeyNotFound, key));
    }
}
