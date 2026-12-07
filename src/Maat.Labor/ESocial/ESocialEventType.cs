using System;
using System.Collections.Generic;
using System.Linq;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial
{
    /// <summary>Evento do leiaute S-1.3 do eSocial: código (S-xxxx), nome do leiaute (raiz do XSD) e grupo.</summary>
    /// <remarks>
    /// Leiaute S-1.3, consolidado até a NT 08/2026: 50 eventos com XSD próprio. O namespace de cada evento é
    /// <c>http://www.esocial.gov.br/schema/evt/{leiaute}/v_S_01_03_00</c>.
    /// </remarks>
    /// <example>
    /// <code>
    /// ESocialEventType admission = ESocialEventType.Find("S-2200").Value;
    /// string schema = admission.Namespace; // http://www.esocial.gov.br/schema/evt/evtAdmissao/v_S_01_03_00
    /// </code>
    /// </example>
    public sealed class ESocialEventType
    {
        /// <summary>Versão do leiaute dos XSD embutidos.</summary>
        public const string LayoutVersion = "v_S_01_03_00";

        private static readonly ESocialEventType[] Catalog =
        {
            new ESocialEventType("S-1000", "evtInfoEmpregador", ESocialEventGroup.Employer, "Informações do Empregador/Contribuinte/Órgão Público"),
            new ESocialEventType("S-1005", "evtTabEstab", ESocialEventGroup.Table, "Tabela de Estabelecimentos, Obras ou Unidades de Órgãos Públicos"),
            new ESocialEventType("S-1010", "evtTabRubrica", ESocialEventGroup.Table, "Tabela de Rubricas"),
            new ESocialEventType("S-1020", "evtTabLotacao", ESocialEventGroup.Table, "Tabela de Lotações Tributárias"),
            new ESocialEventType("S-1070", "evtTabProcesso", ESocialEventGroup.Table, "Tabela de Processos Administrativos/Judiciais"),
            new ESocialEventType("S-1200", "evtRemun", ESocialEventGroup.Periodic, "Remuneração de Trabalhador vinculado ao Regime Geral de Previd. Social"),
            new ESocialEventType("S-1202", "evtRmnRPPS", ESocialEventGroup.Periodic, "Remuneração de Servidor vinculado ao Regime Próprio de Previd. Social"),
            new ESocialEventType("S-1207", "evtBenPrRP", ESocialEventGroup.Periodic, "Benefícios - Entes Públicos"),
            new ESocialEventType("S-1210", "evtPgtos", ESocialEventGroup.Periodic, "Pagamentos de Rendimentos do Trabalho"),
            new ESocialEventType("S-1260", "evtComProd", ESocialEventGroup.Periodic, "Comercialização da Produção Rural Pessoa Física"),
            new ESocialEventType("S-1270", "evtContratAvNP", ESocialEventGroup.Periodic, "Contratação de Trabalhadores Avulsos Não Portuários"),
            new ESocialEventType("S-1280", "evtInfoComplPer", ESocialEventGroup.Periodic, "Informações Complementares aos Eventos Periódicos"),
            new ESocialEventType("S-1298", "evtReabreEvPer", ESocialEventGroup.Periodic, "Reabertura dos Eventos Periódicos"),
            new ESocialEventType("S-1299", "evtFechaEvPer", ESocialEventGroup.Periodic, "Fechamento dos Eventos Periódicos"),
            new ESocialEventType("S-2190", "evtAdmPrelim", ESocialEventGroup.NonPeriodic, "Registro Preliminar de Trabalhador"),
            new ESocialEventType("S-2200", "evtAdmissao", ESocialEventGroup.NonPeriodic, "Cadastramento Inicial do Vínculo e Admissão/Ingresso de Trabalhador"),
            new ESocialEventType("S-2205", "evtAltCadastral", ESocialEventGroup.NonPeriodic, "Alteração de Dados Cadastrais do Trabalhador"),
            new ESocialEventType("S-2206", "evtAltContratual", ESocialEventGroup.NonPeriodic, "Alteração de Contrato de Trabalho/Relação Estatutária"),
            new ESocialEventType("S-2210", "evtCAT", ESocialEventGroup.NonPeriodic, "Comunicação de Acidente de Trabalho"),
            new ESocialEventType("S-2220", "evtMonit", ESocialEventGroup.NonPeriodic, "Monitoramento da Saúde do Trabalhador"),
            new ESocialEventType("S-2221", "evtToxic", ESocialEventGroup.NonPeriodic, "Exame Toxicológico do Motorista Profissional Empregado"),
            new ESocialEventType("S-2230", "evtAfastTemp", ESocialEventGroup.NonPeriodic, "Afastamento Temporário"),
            new ESocialEventType("S-2231", "evtCessao", ESocialEventGroup.NonPeriodic, "Cessão/Exercício em Outro Órgão"),
            new ESocialEventType("S-2240", "evtExpRisco", ESocialEventGroup.NonPeriodic, "Condições Ambientais do Trabalho - Agentes Nocivos"),
            new ESocialEventType("S-2298", "evtReintegr", ESocialEventGroup.NonPeriodic, "Reintegração/Outros Provimentos"),
            new ESocialEventType("S-2299", "evtDeslig", ESocialEventGroup.NonPeriodic, "Desligamento"),
            new ESocialEventType("S-2300", "evtTSVInicio", ESocialEventGroup.NonPeriodic, "Trabalhador Sem Vínculo de Emprego/Estatutário - Início"),
            new ESocialEventType("S-2306", "evtTSVAltContr", ESocialEventGroup.NonPeriodic, "Trabalhador Sem Vínculo de Emprego/Estatutário - Alteração Contratual"),
            new ESocialEventType("S-2399", "evtTSVTermino", ESocialEventGroup.NonPeriodic, "Trabalhador Sem Vínculo de Emprego/Estatutário - Término"),
            new ESocialEventType("S-2400", "evtCdBenefIn", ESocialEventGroup.NonPeriodic, "Cadastro de Beneficiário - Entes Públicos - Início"),
            new ESocialEventType("S-2405", "evtCdBenefAlt", ESocialEventGroup.NonPeriodic, "Cadastro de Beneficiário - Entes Públicos - Alteração"),
            new ESocialEventType("S-2410", "evtCdBenIn", ESocialEventGroup.NonPeriodic, "Cadastro de Benefício - Entes Públicos - Início"),
            new ESocialEventType("S-2416", "evtCdBenAlt", ESocialEventGroup.NonPeriodic, "Cadastro de Benefício - Entes Públicos - Alteração"),
            new ESocialEventType("S-2418", "evtReativBen", ESocialEventGroup.NonPeriodic, "Reativação de Benefício - Entes Públicos"),
            new ESocialEventType("S-2420", "evtCdBenTerm", ESocialEventGroup.NonPeriodic, "Cadastro de Benefício - Entes Públicos - Término"),
            new ESocialEventType("S-2500", "evtProcTrab", ESocialEventGroup.NonPeriodic, "Processo Trabalhista"),
            new ESocialEventType("S-2501", "evtContProc", ESocialEventGroup.NonPeriodic, "Informações de Tributos Decorrentes de Processo Trabalhista"),
            new ESocialEventType("S-2555", "evtConsolidContProc", ESocialEventGroup.NonPeriodic, "Solicitação de Consolidação das Informações de Tributos Decorrentes de Processo Trabalhista"),
            new ESocialEventType("S-3000", "evtExclusao", ESocialEventGroup.Exclusion, "Exclusão de Eventos"),
            new ESocialEventType("S-3500", "evtExcProcTrab", ESocialEventGroup.Exclusion, "Exclusão de Eventos - Processo Trabalhista"),
            new ESocialEventType("S-5001", "evtBasesTrab", ESocialEventGroup.Totalizer, "Informações das Contribuições Sociais por Trabalhador"),
            new ESocialEventType("S-5002", "evtIrrfBenef", ESocialEventGroup.Totalizer, "Imposto de Renda Retido na Fonte por Trabalhador"),
            new ESocialEventType("S-5003", "evtBasesFGTS", ESocialEventGroup.Totalizer, "Informações do FGTS por Trabalhador"),
            new ESocialEventType("S-5011", "evtCS", ESocialEventGroup.Totalizer, "Informações das Contribuições Sociais Consolidadas por Contribuinte"),
            new ESocialEventType("S-5012", "evtIrrf", ESocialEventGroup.Totalizer, "Imposto de Renda Retido na Fonte Consolidado por Contribuinte"),
            new ESocialEventType("S-5013", "evtFGTS", ESocialEventGroup.Totalizer, "Informações do FGTS Consolidadas por Contribuinte"),
            new ESocialEventType("S-5501", "evtTribProcTrab", ESocialEventGroup.Totalizer, "Informações Consolidadas de Tributos Decorrentes de Processo Trabalhista"),
            new ESocialEventType("S-5503", "evtFGTSProcTrab", ESocialEventGroup.Totalizer, "Informações do FGTS por Trabalhador em Processo Trabalhista"),
            new ESocialEventType("S-8200", "evtAnotJud", ESocialEventGroup.NonPeriodic, "Anotação Judicial do Vínculo"),
            new ESocialEventType("S-8299", "evtBaixa", ESocialEventGroup.NonPeriodic, "Baixa Judicial do Vínculo"),
        };

        private ESocialEventType(string code, string layout, ESocialEventGroup group, string description)
        {
            Code = code;
            Layout = layout;
            Group = group;
            Description = description;
        }

        /// <summary>Todos os eventos do leiaute, em ordem de código.</summary>
        public static IReadOnlyList<ESocialEventType> All => Catalog;

        /// <summary>Código do evento (ex.: <c>S-2200</c>).</summary>
        public string Code { get; }

        /// <summary>Nome do leiaute, que é o elemento filho de <c>eSocial</c> e o nome do XSD (ex.: <c>evtAdmissao</c>).</summary>
        public string Layout { get; }

        /// <summary>Grupo do evento.</summary>
        public ESocialEventGroup Group { get; }

        /// <summary>Descrição oficial.</summary>
        public string Description { get; }

        /// <summary>Namespace XML do evento.</summary>
        public string Namespace => "http://www.esocial.gov.br/schema/evt/" + Layout + "/" + LayoutVersion;

        /// <summary>Busca o evento pelo código (<c>S-2200</c> ou <c>2200</c>) ou pelo nome do leiaute (<c>evtAdmissao</c>).</summary>
        /// <param name="codeOrLayout">Código ou leiaute.</param>
        /// <returns>Sucesso com o evento, ou falha <see cref="ESocialErrorCodes.EventType"/>.</returns>
        public static Result<ESocialEventType> Find(string? codeOrLayout)
        {
            var text = string.Concat(codeOrLayout, null).Trim();
            var code = text.StartsWith("S-", StringComparison.OrdinalIgnoreCase) ? text : "S-" + text;
            var found = Catalog.FirstOrDefault(type => string.Equals(type.Code, code, StringComparison.OrdinalIgnoreCase) || type.Layout == text);
            return found is object ? Result.Success(found) : Fail.NotFound<ESocialEventType>(ESocialErrorCodes.EventType, "evento do eSocial", text);
        }

        /// <summary>Devolve o código e a descrição.</summary>
        /// <returns>Por exemplo, <c>S-2200 - Cadastramento Inicial do Vínculo...</c>.</returns>
        public override string ToString() => Code + " - " + Description;
    }
}
