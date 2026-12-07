using System;
using MaatLib.Finance.Bacen;
using MaatLib.Finance.Febraban;
using MaatLib.Finance.Internal;
using MaatLib.Tables;

namespace MaatLib.Finance
{
    /// <summary>Tabelas de domínio do módulo financeiro: instituições (COMPE e ISPB), finalidades de câmbio e ocorrências do retorno CNAB.</summary>
    /// <remarks>
    /// As tabelas vêm de um <see cref="ITableProvider"/> (inversão de dependência). <see cref="Embedded"/> usa os CSV embutidos, com a fonte e a data
    /// no cabeçalho: <c>instituicoes</c> (subconjunto da relação de participantes do STR), <c>cambio-finalidades</c> (Resolução BCB 277/2022) e
    /// <c>cnab-ocorrencias</c> (FEBRABAN, banco 000, mais códigos próprios de bancos). Para a relação completa, passe
    /// <c>new FallbackTableProvider(provedorDoErp, FinanceTables.EmbeddedProvider)</c>. Cada tabela é lida uma vez, na primeira consulta.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;FinancialInstitution&gt; bank = FinanceTables.Embedded.FindInstitution("237");
    /// var tables = new FinanceTables(new FallbackTableProvider(erpTables, FinanceTables.EmbeddedProvider));
    /// </code>
    /// </example>
    public sealed class FinanceTables
    {
        /// <summary>Banco usado nas ocorrências CNAB padrão da FEBRABAN.</summary>
        public const string DefaultOccurrenceBank = "000";

        private readonly LookupTable<FinancialInstitution> institutions;
        private readonly LookupTable<FinancialInstitution> institutionsByIspb;
        private readonly LookupTable<FxPurpose> fxPurposes;
        private readonly LookupTable<CnabOccurrence> occurrences;

        /// <summary>Cria as tabelas a partir do provedor informado.</summary>
        /// <param name="provider">Provedor das tabelas.</param>
        /// <exception cref="ArgumentNullException"><paramref name="provider"/> é nulo.</exception>
        public FinanceTables(ITableProvider provider)
        {
            Guard.NotNull(provider, nameof(provider));
            institutions = new LookupTable<FinancialInstitution>(provider, "instituicoes", row => row["compe"], Institution);
            institutionsByIspb = new LookupTable<FinancialInstitution>(provider, "instituicoes", row => row["ispb"], Institution);
            fxPurposes = new LookupTable<FxPurpose>(provider, "cambio-finalidades", row => row["codigo"], row => new FxPurpose(row["codigo"], row["descricao"]));
            occurrences = new LookupTable<CnabOccurrence>(provider, "cnab-ocorrencias", row => row["banco"] + ":" + row["codigo"], row => new CnabOccurrence(row["banco"], row["codigo"], row["descricao"]));
        }

        /// <summary>Provedor dos CSV embutidos na biblioteca.</summary>
        public static ITableProvider EmbeddedProvider { get; } = new EmbeddedTableProvider(typeof(FinanceTables).Assembly, "MaatLib.Finance.Tables");

        /// <summary>Tabelas embutidas, usadas pelas fábricas e pelas regras fluentes do módulo.</summary>
        public static FinanceTables Embedded { get; } = new FinanceTables(EmbeddedProvider);

        /// <summary>Busca uma instituição pelo código COMPE.</summary>
        /// <param name="compe">Código de 3 dígitos.</param>
        /// <returns>A instituição; a falha <see cref="BankErrorCodes.CompeNotFound"/>; ou a falha do provedor.</returns>
        /// <remarks>Relação de participantes do STR (Banco Central).</remarks>
        public Result<FinancialInstitution> FindInstitution(string compe) =>
            institutions.Find(compe, () => Fail.NotFound<FinancialInstitution>(BankErrorCodes.CompeNotFound, "código COMPE", compe));

        /// <summary>Busca uma instituição pelo ISPB.</summary>
        /// <param name="ispb">ISPB de 8 dígitos.</param>
        /// <returns>A instituição; a falha <see cref="BankErrorCodes.IspbNotFound"/>; ou a falha do provedor.</returns>
        /// <remarks>Relação de participantes do STR e do SPI (Banco Central).</remarks>
        public Result<FinancialInstitution> FindInstitutionByIspb(string ispb) =>
            institutionsByIspb.Find(ispb, () => Fail.NotFound<FinancialInstitution>(BankErrorCodes.IspbNotFound, "ISPB", ispb));

        /// <summary>Busca um código de finalidade de câmbio.</summary>
        /// <param name="code">Código de 5 dígitos.</param>
        /// <returns>A finalidade; a falha <see cref="BankErrorCodes.FxPurposeNotFound"/>; ou a falha do provedor.</returns>
        /// <remarks>Resolução BCB 277/2022, Anexos III a V.</remarks>
        public Result<FxPurpose> FindFxPurpose(string code) =>
            fxPurposes.Find(code, () => Fail.NotFound<FxPurpose>(BankErrorCodes.FxPurposeNotFound, "código de finalidade de câmbio", code));

        /// <summary>Busca uma ocorrência do retorno CNAB do banco; sem código próprio do banco, usa o padrão FEBRABAN (banco 000).</summary>
        /// <param name="bankCode">Código COMPE do banco.</param>
        /// <param name="code">Código da ocorrência, com 2 dígitos.</param>
        /// <returns>A ocorrência; a falha <see cref="CnabErrorCodes.Occurrence"/>; ou a falha do provedor.</returns>
        /// <remarks>FEBRABAN, Layout Padrão CNAB 240 versão 10.11, Nota 6, e manuais dos bancos.</remarks>
        public Result<CnabOccurrence> FindOccurrence(string bankCode, string code) =>
            occurrences.Find(bankCode + ":" + code, () => FindDefaultOccurrence(code));

        // Método próprio, e não lambda dentro da lambda, para não gerar o ramo do delegate em cache.
        private Result<CnabOccurrence> FindDefaultOccurrence(string code) =>
            occurrences.Find(DefaultOccurrenceBank + ":" + code, () => Fail.NotFound<CnabOccurrence>(CnabErrorCodes.Occurrence, "código de ocorrência CNAB", code));

        private static FinancialInstitution Institution(CsvRow row) => new FinancialInstitution(row["compe"], row["ispb"], row["nome"]);
    }
}
