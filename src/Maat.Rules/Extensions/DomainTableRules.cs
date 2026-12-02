using System;
using MaatLib.Rules;
using MaatLib.Rules.Enums;
using MaatLib.Rules.Internal;
using MaatLib.Tables;

namespace MaatLib
{
    /// <summary>Regra <c>InTable</c> para campos de tipo valor não anulável, como <c>int</c>.</summary>
    /// <remarks>
    /// Fica separada de <see cref="EnumRules"/> porque o C# não distingue sobrecargas só pela restrição <c>struct</c> ou <c>class</c>; o uso é o mesmo: <c>InTable(tabela)</c>.
    /// <para>Toda regra tem duas sobrecargas: mensagem opcional com marcadores (<c>{field}</c>, <c>{value}</c>, <c>{compare}</c>, <c>{min}</c>,
    /// <c>{max}</c>) e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são métodos de extensão
    /// tipados pelo campo: o compilador impede combinações erradas.</para>
    /// </remarks>
    public static class DomainTableRules
    {
        /// <summary>Exige valor presente na tabela de domínio (campo de tipo valor, como <c>int</c>).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TKey">Tipo da chave.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="table">Tabela de domínio do Core, como uma <c>CsvTable</c> ou <c>InMemoryTable</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="EnumErrorCodes.InTable"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="EnumErrorCodes.InTable"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="table"/> é nulo.</exception>
        /// <remarks>A tabela é consultada por <see cref="IDomainTable{TKey, TItem}.Contains"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.Cfop).InTable(cfopTable).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TKey> InTable<T, TKey, TItem>(this IRuleBuilder<T, TKey> builder, IDomainTable<TKey, TItem> table, string? message = null, string? code = null)
            where TKey : struct
            => Apply.Rule(builder, new InTableRule<T, TKey, TItem>(table), message, code);

        /// <summary>Exige valor presente na tabela de domínio (campo de tipo valor, como <c>int</c>).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TKey">Tipo da chave.</typeparam>
        /// <typeparam name="TItem">Tipo dos itens da coleção.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="table">Tabela de domínio do Core, como uma <c>CsvTable</c> ou <c>InMemoryTable</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="EnumErrorCodes.InTable"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="EnumErrorCodes.InTable"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="table"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>A tabela é consultada por <see cref="IDomainTable{TKey, TItem}.Contains"/>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.Cfop).InTable(cfopTable).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TKey> InTable<T, TKey, TItem>(this IRuleBuilder<T, TKey> builder, IDomainTable<TKey, TItem> table, Func<T, string> message, string? code = null)
            where TKey : struct
            => Apply.Rule(builder, new InTableRule<T, TKey, TItem>(table), message, code);
    }
}
