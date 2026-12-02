using System;
using MaatLib.Identity.Address;
using MaatLib.Identity.Internal;
using MaatLib.Identity.ReceitaFederal;
using MaatLib.Tables;

namespace MaatLib.Identity
{
    /// <summary>Tabelas de domínio do módulo: municípios do IBGE, países do BACEN, CNAE 2.3 e naturezas jurídicas.</summary>
    /// <remarks>
    /// As tabelas vêm de um <see cref="ITableProvider"/> (inversão de dependência). <see cref="Embedded"/> usa os CSV embutidos na biblioteca,
    /// com a fonte e a data no cabeçalho; para usar versões mais novas sem atualizar o pacote, passe
    /// <c>new FallbackTableProvider(provedorDoErp, IdentityTables.EmbeddedProvider)</c>. Cada tabela é lida uma vez, na primeira consulta, de forma thread-safe.
    /// Nomes e colunas esperados: <c>municipios</c> (<c>codigo;nome;uf</c>), <c>paises</c> (<c>codigo;nome</c>),
    /// <c>cnae</c> (<c>subclasse;descricao</c>) e <c>natureza-juridica</c> (<c>codigo;descricao</c>).
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;IbgeCity&gt; city = IdentityTables.Embedded.FindCity("3550308"); // São Paulo/SP
    /// Result&lt;Country&gt; brazil = IdentityTables.Embedded.FindCountry("1058");
    /// </code>
    /// </example>
    public sealed class IdentityTables
    {
        private readonly LookupTable<IbgeCity> cities;
        private readonly LookupTable<Country> countries;
        private readonly LookupTable<string> cnaes;
        private readonly LookupTable<LegalNature> legalNatures;

        /// <summary>Cria as tabelas a partir do provedor informado.</summary>
        /// <param name="provider">Provedor das tabelas.</param>
        /// <exception cref="ArgumentNullException"><paramref name="provider"/> é nulo.</exception>
        public IdentityTables(ITableProvider provider)
        {
            if (provider is null)
            {
                throw new ArgumentNullException(nameof(provider));
            }

            cities = new LookupTable<IbgeCity>(provider, "municipios", "codigo", (table, row) =>
                new IbgeCity(row[table.IndexOf("codigo")], row[table.IndexOf("nome")], row[table.IndexOf("uf")]));
            countries = new LookupTable<Country>(provider, "paises", "codigo", (table, row) =>
                new Country(row[table.IndexOf("codigo")], row[table.IndexOf("nome")]));
            cnaes = new LookupTable<string>(provider, "cnae", "subclasse", (table, row) => row[table.IndexOf("descricao")]);
            legalNatures = new LookupTable<LegalNature>(provider, "natureza-juridica", "codigo", (table, row) =>
                new LegalNature(row[table.IndexOf("codigo")], row[table.IndexOf("descricao")]));
        }

        /// <summary>Provedor dos CSV embutidos na biblioteca.</summary>
        public static ITableProvider EmbeddedProvider { get; } = new EmbeddedTableProvider(typeof(IdentityTables).Assembly, "MaatLib.Identity.Tables");

        /// <summary>Tabelas embutidas, usadas pelas fábricas e pelas regras fluentes do módulo.</summary>
        public static IdentityTables Embedded { get; } = new IdentityTables(EmbeddedProvider);

        /// <summary>Busca um município pelo código IBGE de 7 dígitos.</summary>
        /// <param name="code">Código sem máscara.</param>
        /// <returns>O município; a falha <see cref="IbgeErrorCodes.CityNotFound"/> quando ele não existe; ou a falha do provedor quando a tabela não está disponível.</returns>
        /// <remarks>Divisão Territorial Brasileira (DTB) do IBGE: 5.571 códigos (5.569 municípios, o Distrito Federal e Fernando de Noronha).</remarks>
        public Result<IbgeCity> FindCity(string code) =>
            cities.Find(code, () => Fail.With<IbgeCity>(IbgeErrorCodes.CityNotFound, IdentityMessages.IbgeNotFoundCreate, code));

        /// <summary>Busca um país pelo código do BACEN (cPais da NF-e).</summary>
        /// <param name="code">Código com 4 dígitos, como <c>1058</c> (Brasil).</param>
        /// <returns>O país; a falha <see cref="IbgeErrorCodes.Country"/> quando ele não existe; ou a falha do provedor quando a tabela não está disponível.</returns>
        /// <remarks>Tabela de Países do Banco Central adotada na NF-e (campos cPais e cPaisDest).</remarks>
        public Result<Country> FindCountry(string code) =>
            countries.Find(code, () => Fail.With<Country>(IbgeErrorCodes.Country, IdentityMessages.CountryNotFoundCreate, code));

        /// <summary>Busca a descrição de uma subclasse CNAE.</summary>
        /// <param name="subclass">Subclasse com 7 dígitos, sem máscara.</param>
        /// <returns>A descrição; a falha <see cref="CnaeErrorCodes.NotFound"/> quando a subclasse não existe; ou a falha do provedor.</returns>
        /// <remarks>CNAE 2.3 (Resolução CONCLA 2/2018 e atualizações), 1.332 subclasses.</remarks>
        public Result<string> FindCnae(string subclass) =>
            cnaes.Find(subclass, () => Fail.With<string>(CnaeErrorCodes.NotFound, IdentityMessages.CnaeNotFoundCreate, subclass));

        /// <summary>Busca uma natureza jurídica pelo código de 4 dígitos.</summary>
        /// <param name="code">Código sem máscara, como <c>2062</c> (Sociedade Empresária Limitada).</param>
        /// <returns>A natureza; a falha <see cref="CnpjErrorCodes.LegalNature"/> quando ela não existe; ou a falha do provedor.</returns>
        /// <remarks>Tabela de Natureza Jurídica 2021 da CONCLA, usada no CNPJ.</remarks>
        public Result<LegalNature> FindLegalNature(string code) =>
            legalNatures.Find(code, () => Fail.With<LegalNature>(CnpjErrorCodes.LegalNature, IdentityMessages.LegalNatureNotFoundCreate, code));
    }
}
