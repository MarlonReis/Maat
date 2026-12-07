using System;
using System.Collections.Generic;

namespace MaatLib.Labor.ESocial
{
    /// <summary>Estado dos eventos já aceitos em uma sequência, consultado pelas regras de ordem e dependência.</summary>
    /// <remarks>
    /// Reproduz, para a sequência validada, o que o Registro de Eventos Trabalhistas (RET) do ambiente nacional guarda: o empregador (S-1000), os Ids
    /// recebidos, as admissões (S-2200), os desligamentos (S-2299, desfeitos pela reintegração S-2298), os óbitos informados na CAT (S-2210) e os
    /// períodos fechados (S-1299, reabertos pelo S-1298). Só eventos sem erro entram no histórico.
    /// </remarks>
    /// <example>
    /// <code>
    /// ESocialHistory history = new ESocialEventSequence().Validate(events).Value;
    /// bool closed = history.IsClosed(new DateTime(2026, 11, 1));
    /// </code>
    /// </example>
    public sealed class ESocialHistory
    {
        private readonly HashSet<ESocialEventId> ids = new HashSet<ESocialEventId>();
        private readonly Dictionary<string, DateTime?> admissions = new Dictionary<string, DateTime?>(StringComparer.Ordinal);
        private readonly Dictionary<string, DateTime?> terminations = new Dictionary<string, DateTime?>(StringComparer.Ordinal);
        private readonly Dictionary<string, DateTime?> deaths = new Dictionary<string, DateTime?>(StringComparer.Ordinal);
        private readonly HashSet<DateTime> closed = new HashSet<DateTime>();

        internal ESocialHistory()
        {
        }

        /// <summary>Indica que o S-1000 já foi aceito.</summary>
        public bool HasEmployer { get; private set; }

        /// <summary>Id do S-1000 aceito, quando informado.</summary>
        public ESocialEventId? EmployerId { get; private set; }

        /// <summary>Início da validade das informações do empregador (data do S-1000).</summary>
        public DateTime? EmployerStart { get; private set; }

        /// <summary>Número de eventos aceitos.</summary>
        public int Count { get; private set; }

        /// <summary>Indica se o Id já foi aceito.</summary>
        /// <param name="id">Id do evento.</param>
        /// <returns><see langword="true"/> quando já existe evento com o mesmo Id.</returns>
        public bool Contains(ESocialEventId id) => ids.Contains(id);

        /// <summary>Indica se o trabalhador tem admissão (S-2200).</summary>
        /// <param name="cpf">CPF sem máscara.</param>
        /// <returns><see langword="true"/> quando há S-2200 aceito para o CPF.</returns>
        public bool IsAdmitted(string cpf) => admissions.ContainsKey(cpf);

        /// <summary>Data do desligamento (S-2299) vigente do trabalhador.</summary>
        /// <param name="cpf">CPF sem máscara.</param>
        /// <param name="date">Data do desligamento, quando informada.</param>
        /// <returns><see langword="true"/> quando o trabalhador está desligado.</returns>
        public bool TryGetTermination(string cpf, out DateTime? date) => terminations.TryGetValue(cpf, out date);

        /// <summary>Data do óbito informada na CAT (S-2210).</summary>
        /// <param name="cpf">CPF sem máscara.</param>
        /// <param name="date">Data do acidente com óbito.</param>
        /// <returns><see langword="true"/> quando há CAT com óbito para o CPF.</returns>
        public bool TryGetDeath(string cpf, out DateTime? date) => deaths.TryGetValue(cpf, out date);

        /// <summary>Indica se o período de apuração está fechado (S-1299 sem S-1298 posterior).</summary>
        /// <param name="period">Data dentro do período.</param>
        /// <returns><see langword="true"/> quando o período está fechado.</returns>
        public bool IsClosed(DateTime period) => closed.Contains(new DateTime(period.Year, period.Month, 1));

        internal void Add(ESocialEvent accepted)
        {
            Count++;
            if (accepted.Id is ESocialEventId id)
            {
                ids.Add(id);
            }

            if (accepted.Is("S-1000"))
            {
                HasEmployer = true;
                EmployerId = EmployerId ?? accepted.Id;
                EmployerStart = EmployerStart ?? accepted.Date;
            }

            if (accepted.WorkerCpf is string cpf)
            {
                Worker(accepted, cpf);
            }

            if (accepted.Period is DateTime period)
            {
                Period(accepted, period);
            }
        }

        private void Worker(ESocialEvent accepted, string cpf)
        {
            if (accepted.Is("S-2200"))
            {
                admissions[cpf] = accepted.Date;
            }
            else if (accepted.Is("S-2299"))
            {
                terminations[cpf] = accepted.Date;
            }
            else if (accepted.Is("S-2298"))
            {
                terminations.Remove(cpf);
            }
            else if (accepted.Is("S-2210") && accepted.Death)
            {
                deaths[cpf] = accepted.Date;
            }
        }

        private void Period(ESocialEvent accepted, DateTime period)
        {
            if (accepted.Is("S-1299"))
            {
                closed.Add(period);
            }
            else if (accepted.Is("S-1298"))
            {
                closed.Remove(period);
            }
        }
    }
}
