using System;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial
{
    /// <summary>Resumo de um evento do eSocial para as regras de ordem e dependência entre eventos.</summary>
    /// <remarks>
    /// Guarda só o que as regras oficiais de sequência usam: o tipo, o Id, o CPF do trabalhador, a data do evento (início de validade no S-1000,
    /// admissão no S-2200, desligamento no S-2299, acidente no S-2210, exame no S-2220, início da condição no S-2240...), o período de apuração dos
    /// eventos periódicos e a indicação de óbito na CAT.
    /// </remarks>
    /// <example>
    /// <code>
    /// var admission = new ESocialEvent(ESocialEventType.Find("S-2200").Value, workerCpf: "123.456.789-09", date: new DateTime(2026, 3, 2));
    /// </code>
    /// </example>
    public sealed class ESocialEvent
    {
        /// <summary>Cria o resumo do evento.</summary>
        /// <param name="type">Tipo do evento.</param>
        /// <param name="id">Id do evento, quando já gerado.</param>
        /// <param name="workerCpf">CPF do trabalhador, nos eventos de trabalhador.</param>
        /// <param name="date">Data do evento.</param>
        /// <param name="period">Data dentro do período de apuração, nos eventos periódicos.</param>
        /// <param name="death">Indica CAT com óbito (S-2210).</param>
        /// <exception cref="ArgumentNullException"><paramref name="type"/> é nulo.</exception>
        public ESocialEvent(ESocialEventType type, ESocialEventId? id = null, string? workerCpf = null, DateTime? date = null, DateTime? period = null, bool death = false)
        {
            Type = Guard.NotNull(type, nameof(type));
            Id = id;
            WorkerCpf = workerCpf is null ? null : Chars.Clean(workerCpf);
            Date = date?.Date;
            Period = period is DateTime month ? new DateTime(month.Year, month.Month, 1) : (DateTime?)null;
            Death = death;
        }

        /// <summary>Tipo do evento.</summary>
        public ESocialEventType Type { get; }

        /// <summary>Id do evento.</summary>
        public ESocialEventId? Id { get; }

        /// <summary>CPF do trabalhador, sem máscara.</summary>
        public string? WorkerCpf { get; }

        /// <summary>Data do evento, sem hora.</summary>
        public DateTime? Date { get; }

        /// <summary>Primeiro dia do período de apuração.</summary>
        public DateTime? Period { get; }

        /// <summary>Indica CAT com óbito.</summary>
        public bool Death { get; }

        /// <summary>Indica o código do evento.</summary>
        /// <param name="codes">Códigos aceitos (ex.: <c>S-2200</c>).</param>
        /// <returns><see langword="true"/> quando o código do evento está entre os informados.</returns>
        internal bool Is(params string[] codes) => Array.IndexOf(codes, Type.Code) >= 0;
    }
}
