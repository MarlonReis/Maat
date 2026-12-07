namespace MaatLib.Labor
{
    /// <summary>
    /// Códigos de erro estáveis da área eSocial (<c>MAAT.ESOCIAL.*</c>). As regras oficiais do leiaute (<c>REGRA_*</c>) mantêm o nome oficial no código,
    /// como em <c>MAAT.ESOCIAL.REGRA_EXISTE_INFO_EMPREGADOR</c>.
    /// </summary>
    public static class ESocialErrorCodes
    {
        /// <summary><c>MAAT.ESOCIAL.EVENT_ID</c>: Id do evento fora do formato de 36 posições.</summary>
        public const string EventId = "MAAT.ESOCIAL.EVENT_ID";

        /// <summary><c>MAAT.ESOCIAL.EVENT_TYPE</c>: Código ou leiaute de evento inexistente no S-1.3.</summary>
        public const string EventType = "MAAT.ESOCIAL.EVENT_TYPE";

        /// <summary><c>MAAT.ESOCIAL.SCHEMA</c>: XML do evento fora do XSD do leiaute S-1.3.</summary>
        public const string Schema = "MAAT.ESOCIAL.SCHEMA";

        /// <summary><c>MAAT.ESOCIAL.MALFORMED</c>: XML do evento malformado.</summary>
        public const string Malformed = "MAAT.ESOCIAL.MALFORMED";

        /// <summary><c>MAAT.ESOCIAL.SIGNATURE</c>: Assinatura XMLDSig do evento inválida.</summary>
        public const string Signature = "MAAT.ESOCIAL.SIGNATURE";

        /// <summary><c>MAAT.ESOCIAL.CATEGORY</c>: Categoria do trabalhador inexistente na Tabela 01.</summary>
        public const string Category = "MAAT.ESOCIAL.CATEGORY";

        /// <summary><c>MAAT.ESOCIAL.LEAVE_REASON</c>: Motivo de afastamento inexistente na Tabela 18.</summary>
        public const string LeaveReason = "MAAT.ESOCIAL.LEAVE_REASON";

        /// <summary><c>MAAT.ESOCIAL.TERMINATION_REASON</c>: Motivo de desligamento inexistente na Tabela 19 ou que não implica rescisão.</summary>
        public const string TerminationReason = "MAAT.ESOCIAL.TERMINATION_REASON";

        /// <summary><c>MAAT.ESOCIAL.RUBRIC_NATURE</c>: Natureza da rubrica fora do formato da Tabela 03.</summary>
        public const string RubricNature = "MAAT.ESOCIAL.RUBRIC_NATURE";

        /// <summary><c>MAAT.ESOCIAL.HARMFUL_AGENT</c>: Código de agente nocivo fora da Tabela 24.</summary>
        public const string HarmfulAgent = "MAAT.ESOCIAL.HARMFUL_AGENT";

        /// <summary><c>MAAT.ESOCIAL.HARMFUL_AGENT_ABSENCE</c>: Código 09.01.001 (ausência de agente nocivo) informado com outros agentes.</summary>
        public const string HarmfulAgentAbsence = "MAAT.ESOCIAL.HARMFUL_AGENT_ABSENCE";

        /// <summary><c>MAAT.ESOCIAL.QUALIFICATION</c>: CPF, NIS, nome e data de nascimento divergentes do CNIS na qualificação cadastral.</summary>
        public const string Qualification = "MAAT.ESOCIAL.QUALIFICATION";

        /// <summary><c>MAAT.ESOCIAL.ADMISSION_DEADLINE</c>: Admissão (S-2200) enviada depois do dia anterior ao início.</summary>
        public const string AdmissionDeadline = "MAAT.ESOCIAL.ADMISSION_DEADLINE";

        /// <summary><c>MAAT.ESOCIAL.PERIODIC_DEADLINE</c>: Evento periódico enviado depois do dia 15 do mês seguinte.</summary>
        public const string PeriodicDeadline = "MAAT.ESOCIAL.PERIODIC_DEADLINE";

        /// <summary><c>MAAT.ESOCIAL.CAT_DEADLINE</c>: CAT (S-2210) enviada fora do prazo.</summary>
        public const string CatDeadline = "MAAT.ESOCIAL.CAT_DEADLINE";

        /// <summary><c>MAAT.ESOCIAL.SST_DEADLINE</c>: Evento de SST (S-2220 ou S-2240) enviado depois do dia 15 do mês seguinte.</summary>
        public const string SstDeadline = "MAAT.ESOCIAL.SST_DEADLINE";

        /// <summary><c>MAAT.ESOCIAL.REGRA_EXISTE_INFO_EMPREGADOR</c>: Evento enviado antes do S-1000 (informações do empregador).</summary>
        public const string RegraExisteInfoEmpregador = "MAAT.ESOCIAL.REGRA_EXISTE_INFO_EMPREGADOR";

        /// <summary><c>MAAT.ESOCIAL.REGRA_VALIDA_ID_EVENTO</c>: Id do evento com inscrição diferente da do empregador do S-1000.</summary>
        public const string RegraValidaIdEvento = "MAAT.ESOCIAL.REGRA_VALIDA_ID_EVENTO";

        /// <summary><c>MAAT.ESOCIAL.REGRA_CONTROLE_DUPLICIDADE</c>: Id do evento repetido.</summary>
        public const string RegraControleDuplicidade = "MAAT.ESOCIAL.REGRA_CONTROLE_DUPLICIDADE";

        /// <summary><c>MAAT.ESOCIAL.REGRA_VALIDA_TRABALHADOR_BASE_CPF</c>: CPF do trabalhador inválido.</summary>
        public const string RegraValidaTrabalhadorBaseCpf = "MAAT.ESOCIAL.REGRA_VALIDA_TRABALHADOR_BASE_CPF";

        /// <summary><c>MAAT.ESOCIAL.REGRA_EXISTE_VINCULO</c>: Evento do vínculo sem a admissão (S-2200) do trabalhador.</summary>
        public const string RegraExisteVinculo = "MAAT.ESOCIAL.REGRA_EXISTE_VINCULO";

        /// <summary><c>MAAT.ESOCIAL.REGRA_VINCULO_ATIVO_NA_DTEVENTO</c>: Vínculo desligado (S-2299) antes da data do evento.</summary>
        public const string RegraVinculoAtivoNaDtevento = "MAAT.ESOCIAL.REGRA_VINCULO_ATIVO_NA_DTEVENTO";

        /// <summary><c>MAAT.ESOCIAL.REGRA_EXISTE_EVENTO_DESLIGAMENTO</c>: Reintegração (S-2298) sem desligamento (S-2299) anterior.</summary>
        public const string RegraExisteEventoDesligamento = "MAAT.ESOCIAL.REGRA_EXISTE_EVENTO_DESLIGAMENTO";

        /// <summary><c>MAAT.ESOCIAL.REGRA_EVENTO_POSTERIOR_CAT_OBITO</c>: Evento posterior à data do óbito informada na CAT (S-2210).</summary>
        public const string RegraEventoPosteriorCatObito = "MAAT.ESOCIAL.REGRA_EVENTO_POSTERIOR_CAT_OBITO";

        /// <summary><c>MAAT.ESOCIAL.REGRA_VALIDA_DT_FUTURA</c>: Data do evento posterior à data atual.</summary>
        public const string RegraValidaDtFutura = "MAAT.ESOCIAL.REGRA_VALIDA_DT_FUTURA";

        /// <summary><c>MAAT.ESOCIAL.REGRA_VALIDA_PERIODO_APURACAO</c>: Período de apuração futuro ou anterior ao início das informações do empregador.</summary>
        public const string RegraValidaPeriodoApuracao = "MAAT.ESOCIAL.REGRA_VALIDA_PERIODO_APURACAO";

        /// <summary><c>MAAT.ESOCIAL.REGRA_ENVIO_PROC_FECHAMENTO</c>: Evento periódico de um período já fechado (S-1299) e não reaberto (S-1298).</summary>
        public const string RegraEnvioProcFechamento = "MAAT.ESOCIAL.REGRA_ENVIO_PROC_FECHAMENTO";

        /// <summary><c>MAAT.ESOCIAL.REGRA_VALIDA_FECHAMENTO_FOPAG</c>: Fechamento (S-1299) de um período já fechado.</summary>
        public const string RegraValidaFechamentoFopag = "MAAT.ESOCIAL.REGRA_VALIDA_FECHAMENTO_FOPAG";

        /// <summary><c>MAAT.ESOCIAL.REGRA_REABERTURA_VALIDA_PERIODO_APURACAO</c>: Reabertura (S-1298) de um período que não está fechado.</summary>
        public const string RegraReaberturaValidaPeriodoApuracao = "MAAT.ESOCIAL.REGRA_REABERTURA_VALIDA_PERIODO_APURACAO";
    }
}
