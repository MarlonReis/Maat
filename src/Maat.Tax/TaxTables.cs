using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MaatLib.Tables;
using MaatLib.Tax.Confaz;
using MaatLib.Tax.Internal;
using MaatLib.Tax.ReceitaFederal;
using MaatLib.Tax.Sefaz;
using MaatLib.Tax.SimplesNacional;
using MaatLib.Tax.TaxReform;
using MaatLib.Time;

namespace MaatLib.Tax
{
    /// <summary>Tabelas de domínio e tabelas com vigência do módulo fiscal.</summary>
    /// <remarks>
    /// As tabelas vêm de um <see cref="ITableProvider"/> (inversão de dependência). <see cref="Embedded"/> usa os CSV embutidos, com a fonte e a data
    /// no cabeçalho; para usar versões mais novas sem atualizar o pacote, passe <c>new FallbackTableProvider(provedorDoErp, TaxTables.EmbeddedProvider)</c>.
    /// Cada tabela é lida uma vez, na primeira consulta, de forma thread-safe. Tabelas com vigência têm as colunas <c>inicio</c> e <c>fim</c>
    /// (<c>yyyy-MM-dd</c>) e são consultadas pela data de referência. Tabelas embutidas: <c>ncm</c>, <c>tipi-ex</c>, <c>cst-ipi</c>,
    /// <c>ipi-enquadramento</c>, <c>cst-pis-cofins</c>, <c>natureza-receita</c>, <c>darf</c>, <c>irrf-tabela</c>, <c>irrf-reducao</c>, <c>cst-icms</c>,
    /// <c>csosn</c>, <c>icms-interna</c>, <c>cfop</c>, <c>cest</c>, <c>convenios</c> (vazia: vem do ERP), <c>simples-anexos</c>, <c>simples-limites</c>,
    /// <c>simples-cnae</c>, <c>ibscbs-cst</c>, <c>ibscbs-classtrib</c>, <c>ibscbs-aliquotas</c>, <c>transicao-icms-iss</c> e <c>is-ncm</c>.
    /// Uma tabela malformada (data ou número fora do padrão) lança <see cref="FormatException"/> na primeira consulta: é erro de configuração.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Ncm&gt; ncm = TaxTables.Embedded.FindNcm("84713012");
    /// var tables = new TaxTables(new FallbackTableProvider(erpTables, TaxTables.EmbeddedProvider));
    /// </code>
    /// </example>
    public sealed class TaxTables
    {
        private static readonly char[] Space = { ' ' };

        private readonly LookupTable<Ncm> ncms;
        private readonly LookupTable<ExTipi> exTipi;
        private readonly LookupTable<IpiCst> ipiCsts;
        private readonly LookupTable<IpiLegalFramework> ipiFrameworks;
        private readonly LookupTable<PisCofinsCst> pisCofinsCsts;
        private readonly LookupTable<NatureOfRevenue> natures;
        private readonly LookupTable<DarfRevenueCode> darfCodes;
        private readonly VersionedLookup<IReadOnlyList<IncomeTaxBracket>> incomeTax;
        private readonly VersionedLookup<IncomeTaxReduction> incomeTaxReduction;
        private readonly LookupTable<IcmsCst> icmsCsts;
        private readonly LookupTable<Csosn> csosns;
        private readonly VersionedLookup<InternalIcmsRate> internalRates;
        private readonly LookupTable<Cfop> cfops;
        private readonly LookupTable<Cest> cests;
        private readonly VersionedLookup<Agreement> agreements;
        private readonly VersionedLookup<IReadOnlyList<SimplesNacionalBracket>> simplesBrackets;
        private readonly VersionedLookup<SimplesNacionalLimits> simplesLimits;
        private readonly LookupTable<SimplesNacionalActivity> simplesActivities;
        private readonly LookupTable<IbsCbsCst> ibsCbsCsts;
        private readonly LookupTable<ClassTrib> classTribs;
        private readonly VersionedLookup<IbsCbsRates> ibsCbsRates;
        private readonly VersionedLookup<decimal> transition;
        private readonly Lazy<Result<List<KeyValuePair<string, Validity>>>> selectiveTax;

        /// <summary>Cria as tabelas a partir do provedor informado.</summary>
        /// <param name="provider">Provedor das tabelas.</param>
        /// <exception cref="ArgumentNullException"><paramref name="provider"/> é nulo.</exception>
        public TaxTables(ITableProvider provider)
        {
            Guard.NotNull(provider, nameof(provider));
            ncms = new LookupTable<Ncm>(provider, "ncm", "codigo", row => new Ncm(row["codigo"], Rate(row["ipi"])));
            exTipi = new LookupTable<ExTipi>(provider, "tipi-ex", "chave", row => new ExTipi(row["ncm"], row["ex"], Rate(row["ipi"])));
            ipiCsts = new LookupTable<IpiCst>(provider, "cst-ipi", "codigo", row => new IpiCst(row["codigo"], Direction(row["sentido"]), row["descricao"]));
            ipiFrameworks = new LookupTable<IpiLegalFramework>(provider, "ipi-enquadramento", "codigo", row => new IpiLegalFramework(
                row["codigo"], Enum<IpiLegalFrameworkGroup>(row["grupo"]), row["cst_entrada"], row["cst_saida"], row["descricao"]));
            pisCofinsCsts = new LookupTable<PisCofinsCst>(provider, "cst-pis-cofins", "codigo", row => new PisCofinsCst(row["codigo"], Direction(row["sentido"]), row["descricao"]));
            natures = new LookupTable<NatureOfRevenue>(provider, "natureza-receita", "chave", row => new NatureOfRevenue(
                row["tabela"], row["codigo"], new Validity(Parse.Date(row["inicio"]), Parse.OptionalDate(row["fim"])), row["descricao"]));
            darfCodes = new LookupTable<DarfRevenueCode>(provider, "darf", "codigo", row => new DarfRevenueCode(row["codigo"], Enum<DarfPeriodicity>(row["periodicidade"]), row["descricao"]));
            incomeTax = new VersionedLookup<IReadOnlyList<IncomeTaxBracket>>(provider, "irrf-tabela", _ => string.Empty, rows => rows
                .OrderBy(row => Parse.Decimal(row["faixa"]))
                .Select(row => new IncomeTaxBracket(Parse.OptionalDecimal(row["limite"]), Parse.Decimal(row["aliquota"]), Parse.Decimal(row["deducao"])))
                .ToList());
            incomeTaxReduction = new VersionedLookup<IncomeTaxReduction>(provider, "irrf-reducao", _ => string.Empty, rows => new IncomeTaxReduction(
                Parse.Decimal(rows[0]["limite_total"]), Parse.Decimal(rows[0]["reducao_maxima"]), Parse.Decimal(rows[0]["limite_parcial"]),
                Parse.Decimal(rows[0]["constante"]), Parse.Decimal(rows[0]["coeficiente"])));
            icmsCsts = new LookupTable<IcmsCst>(provider, "cst-icms", "codigo", row => new IcmsCst(row["codigo"], row["descricao"]));
            csosns = new LookupTable<Csosn>(provider, "csosn", "codigo", row => new Csosn(row["codigo"], row["credito"] == "1", row["descricao"]));
            internalRates = new VersionedLookup<InternalIcmsRate>(provider, "icms-interna", row => row["uf"], rows => new InternalIcmsRate(
                rows[0]["uf"], Parse.Decimal(rows[0]["aliquota"]), Parse.Decimal(rows[0]["fcp"])));
            cfops = new LookupTable<Cfop>(provider, "cfop", "codigo", row => new Cfop(row["codigo"], row["descricao"]));
            cests = new LookupTable<Cest>(provider, "cest", "cest", row => new Cest(
                row["cest"], row["ncm"].Split(Space, StringSplitOptions.RemoveEmptyEntries), row["descricao"]));
            agreements = new VersionedLookup<Agreement>(provider, "convenios", row => AgreementKey(row["codigo"], row["uf"]), rows => new Agreement(
                rows[0]["codigo"], rows[0]["uf"], new Validity(Parse.Date(rows[0]["inicio"]), Parse.OptionalDate(rows[0]["fim"])), rows[0]["descricao"]));
            simplesBrackets = new VersionedLookup<IReadOnlyList<SimplesNacionalBracket>>(provider, "simples-anexos", row => row["anexo"], rows => rows
                .OrderBy(row => Parse.Decimal(row["faixa"]))
                .Select(row => new SimplesNacionalBracket(Parse.Decimal(row["limite"]), Parse.Decimal(row["aliquota"]), Parse.Decimal(row["deducao"])))
                .ToList());
            simplesLimits = new VersionedLookup<SimplesNacionalLimits>(provider, "simples-limites", _ => string.Empty, rows => new SimplesNacionalLimits(
                Parse.Decimal(rows[0]["receita_bruta"]), Parse.Decimal(rows[0]["sublimite"]), Parse.Decimal(rows[0]["mei"]), Parse.Decimal(rows[0]["fator_r"])));
            simplesActivities = new LookupTable<SimplesNacionalActivity>(provider, "simples-cnae", "subclasse", row => Enum<SimplesNacionalActivity>(row["situacao"]));
            ibsCbsCsts = new LookupTable<IbsCbsCst>(provider, "ibscbs-cst", "codigo", row => new IbsCbsCst(
                row["codigo"], new Validity(Parse.Date(row["inicio"]), Parse.OptionalDate(row["fim"])), row["descricao"],
                Requirement(row["gRed"]), Requirement(row["gDif"]), Requirement(row["gIBSCBSMono"]), Requirement(row["gTransfCred"])));
            classTribs = new LookupTable<ClassTrib>(provider, "ibscbs-classtrib", "codigo", row => new ClassTrib(
                row["codigo"], new Validity(Parse.Date(row["inicio"]), Parse.OptionalDate(row["fim"])),
                Parse.Decimal(row["reducao_cbs"]), Parse.Decimal(row["reducao_ibs_uf"]), Parse.Decimal(row["reducao_ibs_mun"]),
                row["modelos"].Split(Space, StringSplitOptions.RemoveEmptyEntries).Select(model => int.Parse(model, NumberStyles.None, CultureInfo.InvariantCulture)).ToList(),
                row["descricao"]));
            ibsCbsRates = new VersionedLookup<IbsCbsRates>(provider, "ibscbs-aliquotas", _ => string.Empty, rows => new IbsCbsRates(
                Parse.OptionalDecimal(rows[0]["cbs"]), Parse.Decimal(rows[0]["ibs_uf"]), Parse.Decimal(rows[0]["ibs_mun"])));
            transition = new VersionedLookup<decimal>(provider, "transicao-icms-iss", _ => string.Empty, rows => Parse.Decimal(rows[0]["fator"]));
            selectiveTax = new Lazy<Result<List<KeyValuePair<string, Validity>>>>(() => provider.GetTable("is-ncm").Map(table => Enumerable
                .Range(0, table.Rows.Count)
                .Select(index => new CsvRow(table, index))
                .Select(row => new KeyValuePair<string, Validity>(row["prefixo"], new Validity(Parse.Date(row["inicio"]), Parse.OptionalDate(row["fim"]))))
                .ToList()));
        }

        /// <summary>Provedor dos CSV embutidos na biblioteca.</summary>
        public static ITableProvider EmbeddedProvider { get; } = new EmbeddedTableProvider(typeof(TaxTables).Assembly, "MaatLib.Tax.Tables");

        /// <summary>Tabelas embutidas, usadas pelas fábricas e pelas regras fluentes do módulo.</summary>
        public static TaxTables Embedded { get; } = new TaxTables(EmbeddedProvider);

        /// <summary>Busca uma NCM de 8 dígitos na TIPI.</summary>
        /// <param name="code">Código sem máscara.</param>
        /// <returns>A NCM; a falha <see cref="NcmErrorCodes.NotFound"/>; ou a falha do provedor quando a tabela não está disponível.</returns>
        /// <remarks>NCM/SH 2022 (Resolução Gecex 272/2021) e TIPI (Decreto 11.158/2022 e alterações).</remarks>
        public Result<Ncm> FindNcm(string code) => ncms.Find(code, () => Fail.NotFound<Ncm>(NcmErrorCodes.NotFound, "código NCM", code));

        /// <summary>Busca um Ex-TIPI e a sua alíquota do IPI.</summary>
        /// <param name="ncm">NCM sem máscara.</param>
        /// <param name="exception">Número do Ex, com 2 ou 3 dígitos.</param>
        /// <returns>O Ex-TIPI, com alíquota nula quando NT; a falha <see cref="NcmErrorCodes.ExTipi"/>; ou a falha do provedor.</returns>
        /// <remarks>Exceções da TIPI (Decreto 11.158/2022 e alterações).</remarks>
        public Result<ExTipi> FindExTipi(string ncm, string exception) =>
            exTipi.Find(ncm + "-" + exception, () => Fail.With<ExTipi>(NcmErrorCodes.ExTipi, TaxMessages.ExTipiNotFoundCreate, exception, ncm));

        /// <summary>Busca um CST do IPI.</summary>
        /// <param name="code">Código de 2 dígitos.</param>
        /// <returns>O CST; a falha <see cref="CstErrorCodes.Ipi"/>; ou a falha do provedor.</returns>
        /// <remarks>IN RFB 1.009/2010.</remarks>
        public Result<IpiCst> FindIpiCst(string code) => ipiCsts.Find(code, () => Fail.NotFound<IpiCst>(CstErrorCodes.Ipi, "CST do IPI", code));

        /// <summary>Busca um código de enquadramento legal do IPI.</summary>
        /// <param name="code">Código de 3 dígitos.</param>
        /// <returns>O enquadramento; a falha <see cref="CstErrorCodes.IpiLegalFramework"/>; ou a falha do provedor.</returns>
        /// <remarks>IN RFB 1.443/2014 e NT 2015.002 da NF-e.</remarks>
        public Result<IpiLegalFramework> FindIpiLegalFramework(string code) =>
            ipiFrameworks.Find(code, () => Fail.NotFound<IpiLegalFramework>(CstErrorCodes.IpiLegalFramework, "enquadramento legal do IPI", code));

        /// <summary>Busca um CST do PIS/COFINS.</summary>
        /// <param name="code">Código de 2 dígitos.</param>
        /// <returns>O CST; a falha <see cref="CstErrorCodes.PisCofins"/>; ou a falha do provedor.</returns>
        /// <remarks>IN RFB 1.009/2010 e Tabela 4.3.3 da EFD-Contribuições.</remarks>
        public Result<PisCofinsCst> FindPisCofinsCst(string code) =>
            pisCofinsCsts.Find(code, () => Fail.NotFound<PisCofinsCst>(CstErrorCodes.PisCofins, "CST do PIS/COFINS", code));

        /// <summary>Busca um código de natureza da receita.</summary>
        /// <param name="table">Tabela da EFD-Contribuições, de <c>4.3.10</c> a <c>4.3.17</c>.</param>
        /// <param name="code">Código de 3 dígitos.</param>
        /// <returns>A natureza; a falha <see cref="CstErrorCodes.NatureOfRevenue"/>; ou a falha do provedor.</returns>
        /// <remarks>Tabelas 4.3.10 a 4.3.17 da EFD-Contribuições.</remarks>
        public Result<NatureOfRevenue> FindNatureOfRevenue(string table, string code) =>
            natures.Find(table + "-" + code, () => Fail.With<NatureOfRevenue>(CstErrorCodes.NatureOfRevenue, TaxMessages.NatureOfRevenueNotFoundCreate, code, table));

        /// <summary>Busca um código de receita do DARF.</summary>
        /// <param name="code">Código de 4 dígitos.</param>
        /// <returns>O código; a falha <see cref="ReceitaFederalErrorCodes.DarfCode"/>; ou a falha do provedor.</returns>
        /// <remarks>Tabela do Sicalc da Receita Federal.</remarks>
        public Result<DarfRevenueCode> FindDarfRevenueCode(string code) =>
            darfCodes.Find(code, () => Fail.NotFound<DarfRevenueCode>(ReceitaFederalErrorCodes.DarfCode, "código de receita do DARF", code));

        /// <summary>Busca a tabela progressiva mensal do IRRF vigente na data.</summary>
        /// <param name="date">Data do pagamento.</param>
        /// <returns>As faixas em ordem; a falha <see cref="ReceitaFederalErrorCodes.IncomeTaxTable"/>; ou a falha do provedor.</returns>
        /// <remarks>Lei 11.482/2007, art. 1º, com as atualizações das Leis 14.848/2024 e 15.191/2025.</remarks>
        public Result<IReadOnlyList<IncomeTaxBracket>> FindIncomeTaxTable(DateTime date) =>
            incomeTax.Find(string.Empty, date, () => NotInForce<IReadOnlyList<IncomeTaxBracket>>(ReceitaFederalErrorCodes.IncomeTaxTable, "tabela do IRRF", date));

        /// <summary>Busca a redução mensal do IRRF vigente na data.</summary>
        /// <param name="date">Data do pagamento.</param>
        /// <returns>Os parâmetros; a falha <see cref="ReceitaFederalErrorCodes.IncomeTaxTable"/> antes de 2026; ou a falha do provedor.</returns>
        /// <remarks>Lei 9.250/1995, art. 3º-A, incluído pela Lei 15.270/2025.</remarks>
        public Result<IncomeTaxReduction> FindIncomeTaxReduction(DateTime date) =>
            incomeTaxReduction.Find(string.Empty, date, () => NotInForce<IncomeTaxReduction>(ReceitaFederalErrorCodes.IncomeTaxTable, "redução do IRRF", date));

        /// <summary>Busca um código de tributação do ICMS (Tabela B).</summary>
        /// <param name="code">Código de 2 dígitos.</param>
        /// <returns>O código; a falha <see cref="CstErrorCodes.Icms"/>; ou a falha do provedor.</returns>
        /// <remarks>Convênio s/nº de 1970, Tabela B.</remarks>
        public Result<IcmsCst> FindIcmsCst(string code) => icmsCsts.Find(code, () => Fail.NotFound<IcmsCst>(CstErrorCodes.Icms, "CST do ICMS", code));

        /// <summary>Busca um CSOSN.</summary>
        /// <param name="code">Código de 3 dígitos.</param>
        /// <returns>O CSOSN; a falha <see cref="CsosnErrorCodes.Invalid"/>; ou a falha do provedor.</returns>
        /// <remarks>Ajuste SINIEF 07/2005, Tabela B-SN.</remarks>
        public Result<Csosn> FindCsosn(string code) => csosns.Find(code, () => Fail.NotFound<Csosn>(CsosnErrorCodes.Invalid, "CSOSN", code));

        /// <summary>Busca a alíquota modal interna do ICMS da UF vigente na data.</summary>
        /// <param name="state">Sigla da UF, em maiúsculas.</param>
        /// <param name="date">Data da operação.</param>
        /// <returns>A alíquota; a falha <see cref="IcmsErrorCodes.InternalRate"/>; ou a falha do provedor.</returns>
        /// <remarks>Leis estaduais do ICMS.</remarks>
        public Result<InternalIcmsRate> FindInternalIcmsRate(string state, DateTime date) =>
            internalRates.Find(state, date, () => Fail.With<InternalIcmsRate>(IcmsErrorCodes.InternalRate, TaxMessages.InternalRateNotFoundCreate, state, date));

        /// <summary>Busca um CFOP.</summary>
        /// <param name="code">Código de 4 dígitos.</param>
        /// <returns>O CFOP; a falha <see cref="CfopErrorCodes.NotFound"/>; ou a falha do provedor.</returns>
        /// <remarks>Ajuste SINIEF 07/2001 e alterações.</remarks>
        public Result<Cfop> FindCfop(string code) => cfops.Find(code, () => Fail.NotFound<Cfop>(CfopErrorCodes.NotFound, "CFOP", code));

        /// <summary>Busca um CEST.</summary>
        /// <param name="code">Código de 7 dígitos.</param>
        /// <returns>O CEST; a falha <see cref="CestErrorCodes.NotFound"/>; ou a falha do provedor.</returns>
        /// <remarks>Convênio ICMS 142/2018, Anexos II a XXVI.</remarks>
        public Result<Cest> FindCest(string code) => cests.Find(code, () => Fail.NotFound<Cest>(CestErrorCodes.NotFound, "CEST", code));

        /// <summary>Busca a adesão de uma UF a um convênio, protocolo ou ajuste SINIEF, vigente na data.</summary>
        /// <param name="code">Identificação do ato, como na tabela do ERP.</param>
        /// <param name="state">Sigla da UF.</param>
        /// <param name="date">Data de referência.</param>
        /// <returns>A adesão; a falha <see cref="IcmsErrorCodes.Agreement"/>; ou a falha do provedor.</returns>
        /// <remarks>LC 24/1975. A tabela <c>convenios</c> embutida está vazia: ela vem do ERP.</remarks>
        public Result<Agreement> FindAgreement(string code, string state, DateTime date) =>
            agreements.Find(AgreementKey(code, state), date, () => Fail.With<Agreement>(IcmsErrorCodes.Agreement, TaxMessages.AgreementNotFoundCreate, code, state, date));

        /// <summary>Busca as faixas de um anexo do Simples Nacional vigentes na data.</summary>
        /// <param name="annex">Anexo.</param>
        /// <param name="date">Período de apuração.</param>
        /// <returns>As faixas em ordem; a falha <see cref="SimplesNacionalErrorCodes.Table"/>; ou a falha do provedor.</returns>
        /// <remarks>LC 123/2006, Anexos I a V, na redação da LC 155/2016.</remarks>
        public Result<IReadOnlyList<SimplesNacionalBracket>> FindSimplesNacionalBrackets(SimplesNacionalAnnex annex, DateTime date) =>
            simplesBrackets.Find(annex.ToString(), date, () => NotInForce<IReadOnlyList<SimplesNacionalBracket>>(SimplesNacionalErrorCodes.Table, "tabela do Anexo " + annex, date));

        /// <summary>Busca os limites do Simples Nacional vigentes na data.</summary>
        /// <param name="date">Data de referência.</param>
        /// <returns>Os limites; a falha <see cref="SimplesNacionalErrorCodes.Table"/>; ou a falha do provedor.</returns>
        /// <remarks>LC 123/2006, arts. 3º, 18-A, 19 e 20.</remarks>
        public Result<SimplesNacionalLimits> FindSimplesNacionalLimits(DateTime date) =>
            simplesLimits.Find(string.Empty, date, () => NotInForce<SimplesNacionalLimits>(SimplesNacionalErrorCodes.Table, "limites do Simples Nacional", date));

        /// <summary>Devolve a situação da subclasse CNAE perante o Simples Nacional.</summary>
        /// <param name="cnae">Subclasse com 7 dígitos, sem máscara.</param>
        /// <returns>Impeditiva, ambígua ou permitida (quando não está nos Anexos VI e VII); ou a falha do provedor.</returns>
        /// <remarks>Resolução CGSN 140/2018, Anexos VI e VII.</remarks>
        public Result<SimplesNacionalActivity> FindSimplesNacionalActivity(string cnae) =>
            simplesActivities.Find(cnae, () => Result.Success(SimplesNacionalActivity.Allowed));

        /// <summary>Busca um CST do IBS e da CBS.</summary>
        /// <param name="code">Código de 3 dígitos.</param>
        /// <returns>O CST; a falha <see cref="IbsCbsErrorCodes.Cst"/>; ou a falha do provedor.</returns>
        /// <remarks>Informe Técnico 2025.002.</remarks>
        public Result<IbsCbsCst> FindIbsCbsCst(string code) => ibsCbsCsts.Find(code, () => Fail.NotFound<IbsCbsCst>(IbsCbsErrorCodes.Cst, "CST do IBS e da CBS", code));

        /// <summary>Busca um código de classificação tributária do IBS e da CBS.</summary>
        /// <param name="code">Código de 6 dígitos.</param>
        /// <returns>A classificação; a falha <see cref="IbsCbsErrorCodes.ClassTrib"/>; ou a falha do provedor.</returns>
        /// <remarks>Informe Técnico 2025.002.</remarks>
        public Result<ClassTrib> FindClassTrib(string code) =>
            classTribs.Find(code, () => Fail.NotFound<ClassTrib>(IbsCbsErrorCodes.ClassTrib, "código de classificação tributária (cClassTrib)", code));

        /// <summary>Busca as alíquotas do IBS e da CBS fixadas em lei para a data.</summary>
        /// <param name="date">Data do fato gerador.</param>
        /// <returns>As alíquotas; a falha <see cref="IbsCbsErrorCodes.Rate"/>; ou a falha do provedor.</returns>
        /// <remarks>LC 214/2025, arts. 343 a 346.</remarks>
        public Result<IbsCbsRates> FindIbsCbsRates(DateTime date) =>
            ibsCbsRates.Find(string.Empty, date, () => NotInForce<IbsCbsRates>(IbsCbsErrorCodes.Rate, "alíquota do IBS e da CBS fixada em lei", date));

        /// <summary>Busca o fator de transição das alíquotas do ICMS e do ISS.</summary>
        /// <param name="date">Data do fato gerador.</param>
        /// <returns>O fator; a falha <see cref="IbsCbsErrorCodes.Rate"/>; ou a falha do provedor.</returns>
        /// <remarks>ADCT, art. 128, e LC 214/2025, arts. 361 e 362.</remarks>
        public Result<decimal> FindTransitionFactor(DateTime date) =>
            transition.Find(string.Empty, date, () => NotInForce<decimal>(IbsCbsErrorCodes.Rate, "fator de transição do ICMS e do ISS", date));

        /// <summary>Indica se a NCM está sujeita ao Imposto Seletivo na data.</summary>
        /// <param name="ncm">NCM sem máscara.</param>
        /// <param name="date">Data do fato gerador.</param>
        /// <returns><see langword="true"/> quando algum prefixo vigente da tabela é início da NCM; ou a falha do provedor.</returns>
        /// <remarks>LC 214/2025, arts. 409 a 434.</remarks>
        public Result<bool> IsSubjectToSelectiveTax(string ncm, DateTime date) =>
            selectiveTax.Value.Map(entries => entries.Any(entry => ncm.StartsWith(entry.Key, StringComparison.Ordinal) && entry.Value.Contains(date)));

        private static string AgreementKey(string code, string state) => code + "|" + state;

        private static decimal? Rate(string text) => text == "NT" ? (decimal?)null : Parse.Decimal(text);

        private static OperationDirection Direction(string text) => text == "E" ? OperationDirection.Entry : OperationDirection.Exit;

        private static GroupRequirement Requirement(string text) =>
            text == "obrigatorio" ? GroupRequirement.Required : text == "opcional" ? GroupRequirement.Optional : GroupRequirement.Forbidden;

        private static TEnum Enum<TEnum>(string text)
            where TEnum : struct =>
#if NETSTANDARD2_0
            (TEnum)System.Enum.Parse(typeof(TEnum), text, ignoreCase: false);
#else
            System.Enum.Parse<TEnum>(text, ignoreCase: false);
#endif

        private static Result<T> NotInForce<T>(string code, string what, DateTime date) => Fail.With<T>(code, TaxMessages.NotInForceCreate, what, date);
    }
}
