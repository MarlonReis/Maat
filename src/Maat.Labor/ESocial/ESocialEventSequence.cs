using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MaatLib.Labor.ESocial.Rules;
using MaatLib.Labor.Internal;
using MaatLib.Time;

namespace MaatLib.Labor.ESocial
{
    /// <summary>Validador da ordem e da dependência entre eventos do eSocial: empregador, tabelas, trabalhador, remuneração e fechamento.</summary>
    /// <remarks>
    /// Manual de Orientação do eSocial (MOS) e regras do leiaute S-1.3. Os eventos são conferidos na ordem de envio, cada um contra o histórico dos
    /// eventos anteriores aceitos (<see cref="ESocialHistory"/>); um evento rejeitado não entra no histórico, como no ambiente nacional. As regras
    /// padrão (<see cref="DefaultRules(IClock)"/>) são classes próprias com o nome oficial: REGRA_EXISTE_INFO_EMPREGADOR, REGRA_VALIDA_ID_EVENTO,
    /// REGRA_CONTROLE_DUPLICIDADE, REGRA_VALIDA_TRABALHADOR_BASE_CPF, REGRA_EXISTE_VINCULO, REGRA_VINCULO_ATIVO_NA_DTEVENTO,
    /// REGRA_EXISTE_EVENTO_DESLIGAMENTO, REGRA_EVENTO_POSTERIOR_CAT_OBITO, REGRA_VALIDA_DT_FUTURA, REGRA_VALIDA_PERIODO_APURACAO,
    /// REGRA_ENVIO_PROC_FECHAMENTO, REGRA_VALIDA_FECHAMENTO_FOPAG e REGRA_REABERTURA_VALIDA_PERIODO_APURACAO. As demais regras do leiaute dependem de
    /// dados que só o ambiente nacional tem (RET completo, CNIS, processos) e são conferidas por ele.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;ESocialHistory&gt; result = new ESocialEventSequence().Validate(events);
    /// // erro em Events[3]: MAAT.ESOCIAL.REGRA_EXISTE_VINCULO
    /// </code>
    /// </example>
    public sealed class ESocialEventSequence
    {
        private readonly IReadOnlyList<IESocialEventRule> rules;

        /// <summary>Cria o validador com as regras padrão e a data de hoje do <see cref="SystemClock"/>.</summary>
        public ESocialEventSequence()
            : this(DefaultRules(SystemClock.Instance))
        {
        }

        /// <summary>Cria o validador com as regras informadas.</summary>
        /// <param name="rules">Regras conferidas em cada evento, na ordem.</param>
        /// <exception cref="ArgumentNullException"><paramref name="rules"/> é nulo ou tem regra nula.</exception>
        public ESocialEventSequence(IEnumerable<IESocialEventRule> rules) =>
            this.rules = Guard.NotNull(rules, nameof(rules)).Select(rule => Guard.NotNull(rule, nameof(rules))).ToList();

        /// <summary>Regras oficiais implementadas pela biblioteca.</summary>
        /// <param name="clock">Relógio das regras que dependem da data de hoje.</param>
        /// <returns>Uma nova lista com as 13 regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="clock"/> é nulo.</exception>
        public static IReadOnlyList<IESocialEventRule> DefaultRules(IClock clock) => new IESocialEventRule[]
        {
            new RegraExisteInfoEmpregador(),
            new RegraValidaIdEvento(),
            new RegraControleDuplicidade(),
            new RegraValidaTrabalhadorBaseCpf(),
            new RegraExisteVinculo(),
            new RegraVinculoAtivoNaDtevento(),
            new RegraExisteEventoDesligamento(),
            new RegraEventoPosteriorCatObito(),
            new RegraValidaDtFutura(clock),
            new RegraValidaPeriodoApuracao(clock),
            new RegraEnvioProcFechamento(),
            new RegraValidaFechamentoFopag(),
            new RegraReaberturaValidaPeriodoApuracao(),
        };

        /// <summary>Confere os eventos na ordem de envio.</summary>
        /// <param name="events">Eventos, na ordem em que seriam enviados.</param>
        /// <returns>
        /// Sucesso com o histórico, quando todos os eventos são aceitos; ou falha com um erro por regra violada, com o campo <c>Events[n]</c> e o
        /// código da regra (ex.: <see cref="ESocialErrorCodes.RegraExisteInfoEmpregador"/>).
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="events"/> é nulo ou tem evento nulo.</exception>
        public Result<ESocialHistory> Validate(IEnumerable<ESocialEvent> events)
        {
            Guard.NotNull(events, nameof(events));
            var history = new ESocialHistory();
            var errors = new List<Error>();
            var index = 0;
            foreach (var current in events)
            {
                Guard.NotNull(current, nameof(events));
                var violations = rules.Where(rule => !rule.Accepts(current, history)).ToList();
                foreach (var rule in violations)
                {
                    errors.Add(new Error(rule.Code, LaborMessages.Format(rule.DefaultMessage, current.Type.Code, index + 1), "Events[" + index.ToString(CultureInfo.InvariantCulture) + "]"));
                }

                if (violations.Count == 0)
                {
                    history.Add(current);
                }

                index++;
            }

            return errors.Count == 0 ? Result.Success(history) : Result.Failure<ESocialHistory>(new ErrorCollection(errors));
        }
    }
}
