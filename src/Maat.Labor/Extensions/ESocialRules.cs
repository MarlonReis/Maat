using System;
using System.Collections.Generic;
using MaatLib.Labor;
using MaatLib.Labor.ESocial;
using MaatLib.Labor.Internal;

namespace MaatLib
{
    /// <summary>Regras do eSocial: Id do evento, tabelas, XSD do leiaute S-1.3, agentes nocivos, prazos e qualificação cadastral.</summary>
    /// <remarks>Módulo Maat.Labor. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são registradas pela API pública <c>AddRule</c> do Core.</remarks>
    public static class ESocialRules
    {
        /// <summary>Exige Id de evento do eSocial com 36 posições.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.EventId"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.EventId"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Leiaute S-1.3, REGRA_VALIDA_ID_EVENTO. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(evt).Field(x =&gt; x.Id).ESocialEventId().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ESocialEventId<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.ESocialEventId<T>(), message, code);

        /// <summary>Exige Id de evento do eSocial com 36 posições.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.EventId"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.EventId"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Leiaute S-1.3, REGRA_VALIDA_ID_EVENTO. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(evt).Field(x =&gt; x.Id).ESocialEventId().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ESocialEventId<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.ESocialEventId<T>(), message, code);

        /// <summary>Exige categoria de trabalhador da Tabela 01.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.Category"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.Category"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Leiaute S-1.3, Tabela 01. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.Category).WorkerCategory().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> WorkerCategory<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.WorkerCategory<T>(), message, code);

        /// <summary>Exige categoria de trabalhador da Tabela 01.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.Category"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.Category"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Leiaute S-1.3, Tabela 01. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.Category).WorkerCategory().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> WorkerCategory<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.WorkerCategory<T>(), message, code);

        /// <summary>Exige motivo de afastamento da Tabela 18.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.LeaveReason"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.LeaveReason"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Leiaute S-1.3, Tabela 18. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(leave).Field(x =&gt; x.Reason).LeaveReason().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> LeaveReason<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.LeaveReason<T>(), message, code);

        /// <summary>Exige motivo de afastamento da Tabela 18.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.LeaveReason"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.LeaveReason"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Leiaute S-1.3, Tabela 18. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(leave).Field(x =&gt; x.Reason).LeaveReason().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> LeaveReason<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.LeaveReason<T>(), message, code);

        /// <summary>Exige motivo de desligamento da Tabela 19 que implique rescisão do contrato.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.TerminationReason"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.TerminationReason"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Leiaute S-1.3, Tabela 19 e validação de <c>TS_mtvDeslig</c>. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(termination).Field(x =&gt; x.Reason).TerminationReason().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> TerminationReason<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.TerminationReason<T>(), message, code);

        /// <summary>Exige motivo de desligamento da Tabela 19 que implique rescisão do contrato.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.TerminationReason"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.TerminationReason"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Leiaute S-1.3, Tabela 19 e validação de <c>TS_mtvDeslig</c>. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(termination).Field(x =&gt; x.Reason).TerminationReason().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> TerminationReason<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.TerminationReason<T>(), message, code);

        /// <summary>Exige natureza de rubrica de 4 dígitos (Tabela 03).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.RubricNature"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.RubricNature"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Leiaute S-1.3, Tabela 03. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(rubric).Field(x =&gt; x.Nature).RubricNature().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> RubricNature<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.RubricNature<T>(), message, code);

        /// <summary>Exige natureza de rubrica de 4 dígitos (Tabela 03).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.RubricNature"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.RubricNature"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Leiaute S-1.3, Tabela 03. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(rubric).Field(x =&gt; x.Nature).RubricNature().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> RubricNature<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.RubricNature<T>(), message, code);

        /// <summary>Exige só códigos de agente nocivo da Tabela 24.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.HarmfulAgent"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.HarmfulAgent"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Leiaute S-1.3, S-2240, campo <c>codAgNoc</c>. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(exposure).Field(x =&gt; x.Agents).HarmfulAgents().HarmfulAgentAbsenceExclusive().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<string>?> HarmfulAgents<T>(this IRuleBuilder<T, IEnumerable<string>?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.HarmfulAgents<T>(), message, code);

        /// <summary>Exige só códigos de agente nocivo da Tabela 24.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.HarmfulAgent"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.HarmfulAgent"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Leiaute S-1.3, S-2240, campo <c>codAgNoc</c>. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(exposure).Field(x =&gt; x.Agents).HarmfulAgents().HarmfulAgentAbsenceExclusive().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<string>?> HarmfulAgents<T>(this IRuleBuilder<T, IEnumerable<string>?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.HarmfulAgents<T>(), message, code);

        /// <summary>Proíbe o código 09.01.001 (ausência de agente nocivo) junto com outros agentes.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.HarmfulAgentAbsence"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.HarmfulAgentAbsence"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Leiaute S-1.3, S-2240, validação de <c>codAgNoc</c>. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(exposure).Field(x =&gt; x.Agents).HarmfulAgentAbsenceExclusive().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<string>?> HarmfulAgentAbsenceExclusive<T>(this IRuleBuilder<T, IEnumerable<string>?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.HarmfulAgentAbsenceExclusive<T>(), message, code);

        /// <summary>Proíbe o código 09.01.001 (ausência de agente nocivo) junto com outros agentes.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.HarmfulAgentAbsence"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.HarmfulAgentAbsence"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Leiaute S-1.3, S-2240, validação de <c>codAgNoc</c>. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(exposure).Field(x =&gt; x.Agents).HarmfulAgentAbsenceExclusive().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<string>?> HarmfulAgentAbsenceExclusive<T>(this IRuleBuilder<T, IEnumerable<string>?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.HarmfulAgentAbsenceExclusive<T>(), message, code);

        /// <summary>Exige XML válido pelo XSD oficial do evento; <c>{compare}</c> recebe o código do evento.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="eventType">Evento do leiaute S-1.3.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.Schema"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.Schema"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="eventType"/> é nulo.</exception>
        /// <remarks>XSD do leiaute S-1.3 consolidados até a NT 08/2026. O validador é criado uma vez, ao montar a regra. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(batch).Field(x =&gt; x.Xml).ESocialSchema(ESocialEventType.Find("S-2200").Value).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ESocialSchema<T>(this IRuleBuilder<T, string?> builder, ESocialEventType eventType, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.ESocialSchema<T>(eventType), message, code);

        /// <summary>Exige XML válido pelo XSD oficial do evento; <c>{compare}</c> recebe o código do evento.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="eventType">Evento do leiaute S-1.3.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.Schema"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.Schema"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="eventType"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>XSD do leiaute S-1.3 consolidados até a NT 08/2026. O validador é criado uma vez, ao montar a regra. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(batch).Field(x =&gt; x.Xml).ESocialSchema(ESocialEventType.Find("S-2200").Value).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ESocialSchema<T>(this IRuleBuilder<T, string?> builder, ESocialEventType eventType, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.ESocialSchema<T>(eventType), message, code);

        /// <summary>Exige envio da admissão (S-2200) até o dia anterior ao início; <c>{compare}</c> recebe o prazo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="start">Início da prestação do serviço.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.AdmissionDeadline"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.AdmissionDeadline"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="start"/> é nulo.</exception>
        /// <remarks>Manual de Orientação do eSocial, S-2200. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(evt).Field(x =&gt; x.SentOn).AdmissionSentInTime(x =&gt; x.Start).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> AdmissionSentInTime<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime?> start, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.AdmissionSentInTime<T>(start), message, code);

        /// <summary>Exige envio da admissão (S-2200) até o dia anterior ao início; <c>{compare}</c> recebe o prazo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="start">Início da prestação do serviço.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.AdmissionDeadline"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.AdmissionDeadline"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="start"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Manual de Orientação do eSocial, S-2200. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(evt).Field(x =&gt; x.SentOn).AdmissionSentInTime(x =&gt; x.Start).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> AdmissionSentInTime<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime?> start, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.AdmissionSentInTime<T>(start), message, code);

        /// <summary>Exige envio do evento periódico até o dia 15 do mês seguinte (antecipado para o dia útil anterior); <c>{compare}</c> recebe o prazo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="period">Data dentro do período de apuração.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.PeriodicDeadline"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.PeriodicDeadline"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="period"/> é nulo.</exception>
        /// <remarks>Manual de Orientação do eSocial, eventos S-1200 a S-1299. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(evt).Field(x =&gt; x.SentOn).PeriodicSentInTime(x =&gt; x.Period).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> PeriodicSentInTime<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime?> period, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.PeriodicSentInTime<T>(period), message, code);

        /// <summary>Exige envio do evento periódico até o dia 15 do mês seguinte (antecipado para o dia útil anterior); <c>{compare}</c> recebe o prazo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="period">Data dentro do período de apuração.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.PeriodicDeadline"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.PeriodicDeadline"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="period"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Manual de Orientação do eSocial, eventos S-1200 a S-1299. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(evt).Field(x =&gt; x.SentOn).PeriodicSentInTime(x =&gt; x.Period).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> PeriodicSentInTime<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime?> period, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.PeriodicSentInTime<T>(period), message, code);

        /// <summary>Exige envio da CAT (S-2210) até o primeiro dia útil seguinte ao acidente, ou no mesmo dia em caso de óbito; <c>{compare}</c> recebe o prazo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="accident">Data do acidente.</param>
        /// <param name="death">Acidente com óbito.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.CatDeadline"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.CatDeadline"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="accident"/> ou <paramref name="death"/> é nulo.</exception>
        /// <remarks>Lei 8.213/1991, art. 22. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(cat).Field(x =&gt; x.SentOn).CatSentInTime(x =&gt; x.Accident, x =&gt; x.Death).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> CatSentInTime<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime?> accident, Func<T, bool> death, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.CatSentInTime<T>(accident, death), message, code);

        /// <summary>Exige envio da CAT (S-2210) até o primeiro dia útil seguinte ao acidente, ou no mesmo dia em caso de óbito; <c>{compare}</c> recebe o prazo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="accident">Data do acidente.</param>
        /// <param name="death">Acidente com óbito.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.CatDeadline"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.CatDeadline"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="accident"/>, <paramref name="death"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 8.213/1991, art. 22. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(cat).Field(x =&gt; x.SentOn).CatSentInTime(x =&gt; x.Accident, x =&gt; x.Death).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> CatSentInTime<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime?> accident, Func<T, bool> death, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.CatSentInTime<T>(accident, death), message, code);

        /// <summary>Exige envio do S-2220 ou do S-2240 até o dia 15 do mês seguinte; <c>{compare}</c> recebe o prazo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="date">Data do exame (S-2220) ou do início da condição (S-2240).</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.SstDeadline"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.SstDeadline"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="date"/> é nulo.</exception>
        /// <remarks>Manual de Orientação do eSocial, S-2220 e S-2240. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(evt).Field(x =&gt; x.SentOn).OccupationalHealthSentInTime(x =&gt; x.ExamDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> OccupationalHealthSentInTime<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime?> date, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.OccupationalHealthSentInTime<T>(date), message, code);

        /// <summary>Exige envio do S-2220 ou do S-2240 até o dia 15 do mês seguinte; <c>{compare}</c> recebe o prazo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="date">Data do exame (S-2220) ou do início da condição (S-2240).</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.SstDeadline"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.SstDeadline"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="date"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Manual de Orientação do eSocial, S-2220 e S-2240. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(evt).Field(x =&gt; x.SentOn).OccupationalHealthSentInTime(x =&gt; x.ExamDate).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> OccupationalHealthSentInTime<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, DateTime?> date, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.OccupationalHealthSentInTime<T>(date), message, code);

        /// <summary>Exige, de forma assíncrona, CPF, NIS, nome e data de nascimento qualificados no CNIS.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="query">Porta da qualificação cadastral.</param>
        /// <param name="nis">NIS do trabalhador.</param>
        /// <param name="name">Nome completo.</param>
        /// <param name="birthDate">Data de nascimento.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.Qualification"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.Qualification"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="query"/>, <paramref name="nis"/>, <paramref name="name"/> ou <paramref name="birthDate"/> é nulo.</exception>
        /// <remarks>Qualificação cadastral do eSocial. Falha da consulta conta como não qualificado. Use <c>ValidateAsync</c>. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(worker).Field(x =&gt; x.Cpf).QualifiedRegistration(query, x =&gt; x.Nis, x =&gt; x.Name, x =&gt; x.BirthDate).ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> QualifiedRegistration<T>(this IRuleBuilder<T, string?> builder, IQualificationQuery query, Func<T, string?> nis, Func<T, string?> name, Func<T, DateTime?> birthDate, string? message = null, string? code = null)
            => Apply.AsyncRule(builder, LaborRules.QualifiedRegistration<T>(query, nis, name, birthDate), message, code);

        /// <summary>Exige, de forma assíncrona, CPF, NIS, nome e data de nascimento qualificados no CNIS.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="query">Porta da qualificação cadastral.</param>
        /// <param name="nis">NIS do trabalhador.</param>
        /// <param name="name">Nome completo.</param>
        /// <param name="birthDate">Data de nascimento.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ESocialErrorCodes.Qualification"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ESocialErrorCodes.Qualification"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="query"/>, <paramref name="nis"/>, <paramref name="name"/>, <paramref name="birthDate"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Qualificação cadastral do eSocial. Falha da consulta conta como não qualificado. Use <c>ValidateAsync</c>. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// await Maat.For(worker).Field(x =&gt; x.Cpf).QualifiedRegistration(query, x =&gt; x.Nis, x =&gt; x.Name, x =&gt; x.BirthDate).ValidateAsync();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> QualifiedRegistration<T>(this IRuleBuilder<T, string?> builder, IQualificationQuery query, Func<T, string?> nis, Func<T, string?> name, Func<T, DateTime?> birthDate, Func<T, string> message, string? code = null)
            => Apply.AsyncRule(builder, LaborRules.QualifiedRegistration<T>(query, nis, name, birthDate), message, code);
    }
}
