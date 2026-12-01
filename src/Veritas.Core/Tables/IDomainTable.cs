namespace VeritasLib.Tables
{
    /// <summary>Tabela de domínio consultável por chave, como CFOP, NCM, CST ou códigos de município do IBGE.</summary>
    /// <typeparam name="TKey">Tipo da chave.</typeparam>
    /// <typeparam name="TItem">Tipo do item.</typeparam>
    public interface IDomainTable<in TKey, TItem>
    {
        /// <summary>Indica se a chave existe na tabela.</summary>
        /// <param name="key">Chave procurada.</param>
        /// <returns><see langword="true"/> quando a chave existe.</returns>
        bool Contains(TKey key);

        /// <summary>Obtém o item da chave.</summary>
        /// <param name="key">Chave procurada.</param>
        /// <returns>O item; ou a falha <see cref="CoreErrorCodes.TableKeyNotFound"/> quando a chave não existe.</returns>
        Result<TItem> Get(TKey key);
    }
}
