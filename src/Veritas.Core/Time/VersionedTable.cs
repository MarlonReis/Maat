using System;
using System.Collections.Generic;
using VeritasLib.Internal;

namespace VeritasLib.Time
{
    /// <summary>Tabela de valores com vigência, como alíquotas e leiautes que mudam ao longo do tempo.</summary>
    /// <typeparam name="TKey">Tipo da chave.</typeparam>
    /// <typeparam name="TValue">Tipo do valor.</typeparam>
    /// <remarks>Imutável e thread-safe. Vigências da mesma chave não podem se sobrepor, o que é verificado na construção.</remarks>
    /// <example>
    /// <code>
    /// var aliquotas = new VersionedTable&lt;string, decimal&gt;(new[]
    /// {
    ///     new VersionedEntry&lt;string, decimal&gt;("IBS", new Validity(new DateTime(2026, 1, 1), new DateTime(2026, 12, 31)), 0.001m),
    ///     new VersionedEntry&lt;string, decimal&gt;("IBS", new Validity(new DateTime(2027, 1, 1)), 0.001m),
    /// });
    /// Result&lt;decimal&gt; aliquota = aliquotas.Get("IBS", clock.Today);
    /// </code>
    /// </example>
    public sealed class VersionedTable<TKey, TValue>
        where TKey : notnull
    {
        private readonly Dictionary<TKey, List<VersionedEntry<TKey, TValue>>> entries;

        /// <summary>Cria a tabela.</summary>
        /// <param name="entries">Entradas, sem itens nulos.</param>
        /// <param name="comparer">Comparador de chaves, ou <see langword="null"/> para o padrão.</param>
        /// <exception cref="ArgumentNullException"><paramref name="entries"/> é nulo ou contém nulo.</exception>
        /// <exception cref="ArgumentException">Há vigências sobrepostas para a mesma chave.</exception>
        public VersionedTable(IEnumerable<VersionedEntry<TKey, TValue>> entries, IEqualityComparer<TKey>? comparer = null)
        {
            if (entries is null)
            {
                throw new ArgumentNullException(nameof(entries));
            }

            this.entries = new Dictionary<TKey, List<VersionedEntry<TKey, TValue>>>(comparer);
            foreach (var entry in entries)
            {
                Add(entry ?? throw new ArgumentNullException(nameof(entries)), nameof(entries));
            }
        }

        /// <summary>Obtém o valor vigente da chave na data.</summary>
        /// <param name="key">Chave.</param>
        /// <param name="date">Data de referência.</param>
        /// <returns>O valor vigente; ou a falha <see cref="CoreErrorCodes.ValidityNotFound"/> quando não há valor para a chave na data.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="key"/> é nulo.</exception>
        public Result<TValue> Get(TKey key, DateTime date)
        {
            if (entries.TryGetValue(key, out var versions))
            {
                foreach (var version in versions)
                {
                    if (version.Validity.Contains(date))
                    {
                        return Result.Success(version.Value);
                    }
                }
            }

            return Result.Failure<TValue>(
                CoreErrorCodes.ValidityNotFound,
                CoreMessages.Format(CoreMessages.ValidityNotFound, key, date));
        }

        private void Add(VersionedEntry<TKey, TValue> entry, string parameterName)
        {
            if (!entries.TryGetValue(entry.Key, out var versions))
            {
                versions = new List<VersionedEntry<TKey, TValue>>();
                entries.Add(entry.Key, versions);
            }

            foreach (var version in versions)
            {
                if (version.Validity.Overlaps(entry.Validity))
                {
                    throw new ArgumentException(
                        CoreMessages.Format(CoreMessages.ValidityOverlap, entry.Key, version.Validity, entry.Validity),
                        parameterName);
                }
            }

            versions.Add(entry);
        }
    }
}
