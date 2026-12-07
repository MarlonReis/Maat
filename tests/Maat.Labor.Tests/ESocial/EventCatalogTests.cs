using MaatLib.Labor.ESocial;
using Xunit;

namespace MaatLib.Labor.Tests.ESocial
{
    public class EventCatalogTests
    {
        public static TheoryData<string, string, ESocialEventGroup, string> Catalog() => new TheoryData<string, string, ESocialEventGroup, string>
        {
            { "S-1000", "evtInfoEmpregador", ESocialEventGroup.Employer, "Informações do Empregador/Contribuinte/Órgão Público" },
            { "S-1005", "evtTabEstab", ESocialEventGroup.Table, "Tabela de Estabelecimentos, Obras ou Unidades de Órgãos Públicos" },
            { "S-1010", "evtTabRubrica", ESocialEventGroup.Table, "Tabela de Rubricas" },
            { "S-1020", "evtTabLotacao", ESocialEventGroup.Table, "Tabela de Lotações Tributárias" },
            { "S-1070", "evtTabProcesso", ESocialEventGroup.Table, "Tabela de Processos Administrativos/Judiciais" },
            { "S-1200", "evtRemun", ESocialEventGroup.Periodic, "Remuneração de Trabalhador vinculado ao Regime Geral de Previd. Social" },
            { "S-1202", "evtRmnRPPS", ESocialEventGroup.Periodic, "Remuneração de Servidor vinculado ao Regime Próprio de Previd. Social" },
            { "S-1207", "evtBenPrRP", ESocialEventGroup.Periodic, "Benefícios - Entes Públicos" },
            { "S-1210", "evtPgtos", ESocialEventGroup.Periodic, "Pagamentos de Rendimentos do Trabalho" },
            { "S-1260", "evtComProd", ESocialEventGroup.Periodic, "Comercialização da Produção Rural Pessoa Física" },
            { "S-1270", "evtContratAvNP", ESocialEventGroup.Periodic, "Contratação de Trabalhadores Avulsos Não Portuários" },
            { "S-1280", "evtInfoComplPer", ESocialEventGroup.Periodic, "Informações Complementares aos Eventos Periódicos" },
            { "S-1298", "evtReabreEvPer", ESocialEventGroup.Periodic, "Reabertura dos Eventos Periódicos" },
            { "S-1299", "evtFechaEvPer", ESocialEventGroup.Periodic, "Fechamento dos Eventos Periódicos" },
            { "S-2190", "evtAdmPrelim", ESocialEventGroup.NonPeriodic, "Registro Preliminar de Trabalhador" },
            { "S-2200", "evtAdmissao", ESocialEventGroup.NonPeriodic, "Cadastramento Inicial do Vínculo e Admissão/Ingresso de Trabalhador" },
            { "S-2205", "evtAltCadastral", ESocialEventGroup.NonPeriodic, "Alteração de Dados Cadastrais do Trabalhador" },
            { "S-2206", "evtAltContratual", ESocialEventGroup.NonPeriodic, "Alteração de Contrato de Trabalho/Relação Estatutária" },
            { "S-2210", "evtCAT", ESocialEventGroup.NonPeriodic, "Comunicação de Acidente de Trabalho" },
            { "S-2220", "evtMonit", ESocialEventGroup.NonPeriodic, "Monitoramento da Saúde do Trabalhador" },
            { "S-2221", "evtToxic", ESocialEventGroup.NonPeriodic, "Exame Toxicológico do Motorista Profissional Empregado" },
            { "S-2230", "evtAfastTemp", ESocialEventGroup.NonPeriodic, "Afastamento Temporário" },
            { "S-2231", "evtCessao", ESocialEventGroup.NonPeriodic, "Cessão/Exercício em Outro Órgão" },
            { "S-2240", "evtExpRisco", ESocialEventGroup.NonPeriodic, "Condições Ambientais do Trabalho - Agentes Nocivos" },
            { "S-2298", "evtReintegr", ESocialEventGroup.NonPeriodic, "Reintegração/Outros Provimentos" },
            { "S-2299", "evtDeslig", ESocialEventGroup.NonPeriodic, "Desligamento" },
            { "S-2300", "evtTSVInicio", ESocialEventGroup.NonPeriodic, "Trabalhador Sem Vínculo de Emprego/Estatutário - Início" },
            { "S-2306", "evtTSVAltContr", ESocialEventGroup.NonPeriodic, "Trabalhador Sem Vínculo de Emprego/Estatutário - Alteração Contratual" },
            { "S-2399", "evtTSVTermino", ESocialEventGroup.NonPeriodic, "Trabalhador Sem Vínculo de Emprego/Estatutário - Término" },
            { "S-2400", "evtCdBenefIn", ESocialEventGroup.NonPeriodic, "Cadastro de Beneficiário - Entes Públicos - Início" },
            { "S-2405", "evtCdBenefAlt", ESocialEventGroup.NonPeriodic, "Cadastro de Beneficiário - Entes Públicos - Alteração" },
            { "S-2410", "evtCdBenIn", ESocialEventGroup.NonPeriodic, "Cadastro de Benefício - Entes Públicos - Início" },
            { "S-2416", "evtCdBenAlt", ESocialEventGroup.NonPeriodic, "Cadastro de Benefício - Entes Públicos - Alteração" },
            { "S-2418", "evtReativBen", ESocialEventGroup.NonPeriodic, "Reativação de Benefício - Entes Públicos" },
            { "S-2420", "evtCdBenTerm", ESocialEventGroup.NonPeriodic, "Cadastro de Benefício - Entes Públicos - Término" },
            { "S-2500", "evtProcTrab", ESocialEventGroup.NonPeriodic, "Processo Trabalhista" },
            { "S-2501", "evtContProc", ESocialEventGroup.NonPeriodic, "Informações de Tributos Decorrentes de Processo Trabalhista" },
            { "S-2555", "evtConsolidContProc", ESocialEventGroup.NonPeriodic, "Solicitação de Consolidação das Informações de Tributos Decorrentes de Processo Trabalhista" },
            { "S-3000", "evtExclusao", ESocialEventGroup.Exclusion, "Exclusão de Eventos" },
            { "S-3500", "evtExcProcTrab", ESocialEventGroup.Exclusion, "Exclusão de Eventos - Processo Trabalhista" },
            { "S-5001", "evtBasesTrab", ESocialEventGroup.Totalizer, "Informações das Contribuições Sociais por Trabalhador" },
            { "S-5002", "evtIrrfBenef", ESocialEventGroup.Totalizer, "Imposto de Renda Retido na Fonte por Trabalhador" },
            { "S-5003", "evtBasesFGTS", ESocialEventGroup.Totalizer, "Informações do FGTS por Trabalhador" },
            { "S-5011", "evtCS", ESocialEventGroup.Totalizer, "Informações das Contribuições Sociais Consolidadas por Contribuinte" },
            { "S-5012", "evtIrrf", ESocialEventGroup.Totalizer, "Imposto de Renda Retido na Fonte Consolidado por Contribuinte" },
            { "S-5013", "evtFGTS", ESocialEventGroup.Totalizer, "Informações do FGTS Consolidadas por Contribuinte" },
            { "S-5501", "evtTribProcTrab", ESocialEventGroup.Totalizer, "Informações Consolidadas de Tributos Decorrentes de Processo Trabalhista" },
            { "S-5503", "evtFGTSProcTrab", ESocialEventGroup.Totalizer, "Informações do FGTS por Trabalhador em Processo Trabalhista" },
            { "S-8200", "evtAnotJud", ESocialEventGroup.NonPeriodic, "Anotação Judicial do Vínculo" },
            { "S-8299", "evtBaixa", ESocialEventGroup.NonPeriodic, "Baixa Judicial do Vínculo" },
        };

        [Theory]
        [MemberData(nameof(Catalog))]
        public void Find_CodigoDoLeiaute_TrazLeiauteGrupoEDescricao(string code, string layout, ESocialEventGroup group, string description)
        {
            var type = ESocialEventType.Find(code).Value;

            Assert.Equal(code, type.Code);
            Assert.Equal(layout, type.Layout);
            Assert.Equal(group, type.Group);
            Assert.Equal(description, type.Description);
            Assert.Same(type, ESocialEventType.Find(layout).Value);
        }

        [Fact]
        public void All_Catalogo_SegueAOrdemDoLeiaute()
        {
            var expected = Catalog();
            var index = 0;
            foreach (var row in expected)
            {
                Assert.Equal(row[0], ESocialEventType.All[index].Code);
                Assert.Equal(row[3], ESocialEventType.All[index].Description);
                index++;
            }

            Assert.Equal(index, ESocialEventType.All.Count);
        }
    }
}
