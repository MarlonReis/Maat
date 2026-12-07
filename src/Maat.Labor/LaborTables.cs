using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MaatLib.Labor.ESocial;
using MaatLib.Labor.Inss;
using MaatLib.Labor.Internal;
using MaatLib.Labor.Mte;
using MaatLib.Tables;

namespace MaatLib.Labor
{
    /// <summary>Tabelas de domínio e tabelas com vigência do módulo trabalhista e previdenciário.</summary>
    /// <remarks>
    /// As tabelas vêm de um <see cref="ITableProvider"/> (inversão de dependência). <see cref="Embedded"/> usa os CSV embutidos, com a fonte e a data
    /// no cabeçalho; para usar versões mais novas sem atualizar o pacote, passe <c>new FallbackTableProvider(provedorDoErp, LaborTables.EmbeddedProvider)</c>.
    /// Cada tabela é lida uma vez, na primeira consulta, de forma thread-safe. Tabelas embutidas: <c>cbo</c> (CBO 2002), <c>esocial-categorias</c>
    /// (Tabela 01), <c>esocial-motivos-afastamento</c> (Tabela 18), <c>esocial-motivos-desligamento</c> (Tabela 19), <c>fpas</c>, <c>terceiros</c>,
    /// <c>inss-empregado</c> (2024 a 2026), <c>salario-minimo</c> (2024 a 2026) e <c>pisos-estaduais</c> (PR, RS, SC e SP em 2026; as demais UFs vêm
    /// do ERP). Tabelas com vigência têm as colunas <c>inicio</c> e <c>fim</c> (<c>yyyy-MM-dd</c>). Uma tabela malformada lança
    /// <see cref="FormatException"/> na primeira consulta: é erro de configuração.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;decimal&gt; minimum = LaborTables.Embedded.FindMinimumWage(new DateTime(2026, 1, 1)); // 1621.00
    /// var tables = new LaborTables(new FallbackTableProvider(erpTables, LaborTables.EmbeddedProvider));
    /// </code>
    /// </example>
    public sealed class LaborTables
    {
        private readonly LookupTable<Cbo> cbos;
        private readonly LookupTable<WorkerCategory> categories;
        private readonly LookupTable<LeaveReason> leaveReasons;
        private readonly LookupTable<TerminationReason> terminationReasons;
        private readonly LookupTable<Fpas> fpas;
        private readonly LookupTable<ThirdPartyEntity> thirdParties;
        private readonly VersionedLookup<IReadOnlyList<InssBracket>> inss;
        private readonly VersionedLookup<decimal> minimumWages;
        private readonly VersionedLookup<decimal> stateFloors;

        /// <summary>Cria as tabelas a partir do provedor informado.</summary>
        /// <param name="provider">Provedor das tabelas.</param>
        /// <exception cref="ArgumentNullException"><paramref name="provider"/> é nulo.</exception>
        public LaborTables(ITableProvider provider)
        {
            Guard.NotNull(provider, nameof(provider));
            cbos = new LookupTable<Cbo>(provider, "cbo", "codigo", row => new Cbo(row["codigo"], row["titulo"]));
            categories = new LookupTable<WorkerCategory>(provider, "esocial-categorias", "codigo", row => new WorkerCategory(row["codigo"], row["descricao"]));
            leaveReasons = new LookupTable<LeaveReason>(provider, "esocial-motivos-afastamento", "codigo", row => new LeaveReason(row["codigo"], row["descricao"]));
            terminationReasons = new LookupTable<TerminationReason>(provider, "esocial-motivos-desligamento", "codigo", row =>
                new TerminationReason(row["codigo"], row["rescisao"] == "1", row["descricao"]));
            fpas = new LookupTable<Fpas>(provider, "fpas", "codigo", row => new Fpas(row["codigo"]));
            thirdParties = new LookupTable<ThirdPartyEntity>(provider, "terceiros", "codigo", row =>
                new ThirdPartyEntity(int.Parse(row["codigo"], NumberStyles.None, CultureInfo.InvariantCulture), row["entidade"], Parse.Decimal(row["aliquota"])));
            inss = new VersionedLookup<IReadOnlyList<InssBracket>>(provider, "inss-empregado", _ => string.Empty, rows => rows
                .OrderBy(row => Parse.Decimal(row["faixa"]))
                .Select(row => new InssBracket(Parse.Decimal(row["limite"]), Parse.Decimal(row["aliquota"])))
                .ToList());
            minimumWages = new VersionedLookup<decimal>(provider, "salario-minimo", _ => string.Empty, rows => Parse.Decimal(rows[0]["valor"]));
            stateFloors = new VersionedLookup<decimal>(provider, "pisos-estaduais", row => FloorKey(row["uf"], row["faixa"]), rows => Parse.Decimal(rows[0]["valor"]));
        }

        /// <summary>Provedor dos CSV embutidos na biblioteca.</summary>
        public static ITableProvider EmbeddedProvider { get; } = new EmbeddedTableProvider(typeof(LaborTables).Assembly, "MaatLib.Labor.Tables");

        /// <summary>Tabelas embutidas, usadas pelas fábricas e pelas regras fluentes do módulo.</summary>
        public static LaborTables Embedded { get; } = new LaborTables(EmbeddedProvider);

        /// <summary>Busca uma ocupação da CBO 2002.</summary>
        /// <param name="code">Código de 6 dígitos, sem máscara.</param>
        /// <returns>A ocupação; a falha <see cref="CboErrorCodes.NotFound"/>; ou a falha do provedor.</returns>
        /// <remarks>Portaria MTE 397/2002.</remarks>
        public Result<Cbo> FindCbo(string code) => cbos.Find(code, () => Fail.NotFound<Cbo>(CboErrorCodes.NotFound, "código CBO", code));

        /// <summary>Busca uma categoria de trabalhador (Tabela 01 do eSocial).</summary>
        /// <param name="code">Código de 3 dígitos.</param>
        /// <returns>A categoria; a falha <see cref="ESocialErrorCodes.Category"/>; ou a falha do provedor.</returns>
        /// <remarks>Leiaute S-1.3, Tabela 01.</remarks>
        public Result<WorkerCategory> FindCategory(string code) =>
            categories.Find(code, () => Fail.NotFound<WorkerCategory>(ESocialErrorCodes.Category, "código de categoria", code));

        /// <summary>Busca um motivo de afastamento (Tabela 18 do eSocial).</summary>
        /// <param name="code">Código de 2 dígitos.</param>
        /// <returns>O motivo; a falha <see cref="ESocialErrorCodes.LeaveReason"/>; ou a falha do provedor.</returns>
        /// <remarks>Leiaute S-1.3, Tabela 18.</remarks>
        public Result<LeaveReason> FindLeaveReason(string code) =>
            leaveReasons.Find(code, () => Fail.NotFound<LeaveReason>(ESocialErrorCodes.LeaveReason, "motivo de afastamento", code));

        /// <summary>Busca um motivo de desligamento (Tabela 19 do eSocial).</summary>
        /// <param name="code">Código de 2 dígitos.</param>
        /// <returns>O motivo; a falha <see cref="ESocialErrorCodes.TerminationReason"/>; ou a falha do provedor.</returns>
        /// <remarks>Leiaute S-1.3, Tabela 19.</remarks>
        public Result<TerminationReason> FindTerminationReason(string code) =>
            terminationReasons.Find(code, () => Fail.NotFound<TerminationReason>(ESocialErrorCodes.TerminationReason, "motivo de desligamento", code));

        /// <summary>Busca um código FPAS.</summary>
        /// <param name="code">Código de 3 dígitos.</param>
        /// <returns>O FPAS; a falha <see cref="InssErrorCodes.Fpas"/>; ou a falha do provedor.</returns>
        /// <remarks>IN RFB 2.110/2022; eSocial S-1.3, Tabela 04.</remarks>
        public Result<Fpas> FindFpas(string code) => fpas.Find(code, () => Fail.NotFound<Fpas>(InssErrorCodes.Fpas, "código FPAS", code));

        /// <summary>Busca uma entidade de terceiros pelo código (potência de 2).</summary>
        /// <param name="code">Código da entidade (1, 2, 4... 4096).</param>
        /// <returns>A entidade; a falha <see cref="InssErrorCodes.ThirdParty"/>; ou a falha do provedor.</returns>
        /// <remarks>eSocial S-1.3, Tabela 04.</remarks>
        public Result<ThirdPartyEntity> FindThirdPartyEntity(int code)
        {
            var key = code.ToString("D4", CultureInfo.InvariantCulture);
            return thirdParties.Find(key, () => Fail.NotFound<ThirdPartyEntity>(InssErrorCodes.ThirdParty, "código de terceiros", key));
        }

        /// <summary>Busca a tabela progressiva do INSS do empregado vigente na data.</summary>
        /// <param name="date">Data dentro da competência.</param>
        /// <returns>As faixas em ordem; a falha <see cref="InssErrorCodes.TableNotFound"/>; ou a falha do provedor.</returns>
        /// <remarks>Lei 8.212/1991, art. 20; Portarias Interministeriais MPS/MF 2/2024, 6/2025 e 13/2026.</remarks>
        public Result<IReadOnlyList<InssBracket>> FindInssBrackets(DateTime date) =>
            inss.Find(string.Empty, date, () => NotInForce<IReadOnlyList<InssBracket>>(InssErrorCodes.TableNotFound, "tabela do INSS", date));

        /// <summary>Busca o salário mínimo nacional vigente na data.</summary>
        /// <param name="date">Data de referência.</param>
        /// <returns>O valor mensal; a falha <see cref="CltErrorCodes.WageTableNotFound"/>; ou a falha do provedor.</returns>
        /// <remarks>CF, art. 7º, IV; Decretos 11.864/2023, 12.342/2024 e 12.797/2025.</remarks>
        public Result<decimal> FindMinimumWage(DateTime date) =>
            minimumWages.Find(string.Empty, date, () => NotInForce<decimal>(CltErrorCodes.WageTableNotFound, "salário mínimo", date));

        /// <summary>Busca o piso salarial estadual vigente na data.</summary>
        /// <param name="state">Sigla da UF.</param>
        /// <param name="band">Faixa, grupo ou inciso da lei estadual (1, 2, 3...).</param>
        /// <param name="date">Data de referência.</param>
        /// <returns>O valor mensal; a falha <see cref="CltErrorCodes.WageTableNotFound"/>; ou a falha do provedor.</returns>
        /// <remarks>LC 103/2000 e as leis estaduais citadas no cabeçalho da tabela.</remarks>
        public Result<decimal> FindStateWageFloor(string state, int band, DateTime date) =>
            stateFloors.Find(FloorKey(Guard.NotNull(state, nameof(state)).Trim().ToUpperInvariant(), band.ToString(CultureInfo.InvariantCulture)), date, () =>
                NotInForce<decimal>(CltErrorCodes.WageTableNotFound, "piso salarial de " + state + " na faixa " + band.ToString(CultureInfo.InvariantCulture), date));

        private static string FloorKey(string state, string band) => state + "|" + band;

        private static Result<T> NotInForce<T>(string code, string what, DateTime date) => Fail.With<T>(code, LaborMessages.NotInForceCreate, what, date);
    }
}
