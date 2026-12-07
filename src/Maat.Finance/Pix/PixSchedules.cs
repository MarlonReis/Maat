using System;
using MaatLib.Finance.Internal;

namespace MaatLib.Finance.Pix
{
    /// <summary>Limite do Pix no período noturno.</summary>
    /// <remarks>
    /// Regulamento do Pix (Resolução BCB 1/2020, com a Resolução BCB 142/2021): para pessoas físicas, o período noturno vai das 20h às 6h
    /// (ou das 22h às 6h, por escolha do cliente), com limite de R$ 1.000 por transação, salvo ajuste pedido pelo cliente.
    /// </remarks>
    /// <example>
    /// <code>
    /// bool allowed = PixNightLimit.IsWithinLimit(1500m, new DateTime(2026, 3, 10, 21, 0, 0)); // false
    /// </code>
    /// </example>
    public static class PixNightLimit
    {
        /// <summary>Limite padrão por transação no período noturno, em reais.</summary>
        public static decimal DefaultLimit => 1000m;

        /// <summary>Hora de início padrão do período noturno.</summary>
        public const int DefaultStartHour = 20;

        /// <summary>Hora de início alternativa, à escolha do cliente.</summary>
        public const int AlternativeStartHour = 22;

        /// <summary>Hora de fim do período noturno.</summary>
        public const int EndHour = 6;

        /// <summary>Indica se o momento está no período noturno.</summary>
        /// <param name="moment">Data e hora local da transação (horário de Brasília).</param>
        /// <param name="startHour">Início do período: 20 (padrão) ou 22.</param>
        /// <returns><see langword="true"/> das <paramref name="startHour"/> horas até 5h59.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="startHour"/> não é 20 nem 22.</exception>
        public static bool IsNight(DateTime moment, int startHour = DefaultStartHour)
        {
            if (startHour != DefaultStartHour && startHour != AlternativeStartHour)
            {
                throw new ArgumentOutOfRangeException(nameof(startHour));
            }

            return moment.Hour >= startHour || moment.Hour < EndHour;
        }

        /// <summary>Indica se o valor respeita o limite noturno.</summary>
        /// <param name="amount">Valor da transação.</param>
        /// <param name="moment">Data e hora local da transação.</param>
        /// <param name="limit">Limite noturno do cliente.</param>
        /// <param name="startHour">Início do período: 20 ou 22.</param>
        /// <returns><see langword="true"/> fora do período noturno ou quando o valor não passa do limite.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="startHour"/> não é 20 nem 22.</exception>
        public static bool IsWithinLimit(decimal amount, DateTime moment, decimal limit = 1000m, int startHour = DefaultStartHour) =>
            !IsNight(moment, startHour) || amount <= limit;
    }

    /// <summary>Prazos do Mecanismo Especial de Devolução (MED) do Pix.</summary>
    /// <remarks>
    /// Regulamento do Pix e Manual Operacional do DICT: a vítima de fraude pede a devolução em até 80 dias da transação; o recebedor contesta a
    /// devolução em até 30 dias, prazo ampliado para 80 dias para devoluções a partir de 01/09/2026 (Instrução Normativa BCB 766). O prazo anterior
    /// continua valendo para devoluções feitas antes dessa data.
    /// </remarks>
    /// <example>
    /// <code>
    /// DateTime last = MedDeadlines.RequestDeadline(new DateTime(2026, 1, 10)); // 31/03/2026
    /// </code>
    /// </example>
    public static class MedDeadlines
    {
        /// <summary>Dias para a vítima pedir a devolução.</summary>
        public const int RequestDays = 80;

        /// <summary>Dias para contestar a devolução, antes de 01/09/2026.</summary>
        public const int FormerContestationDays = 30;

        /// <summary>Dias para contestar a devolução, a partir de 01/09/2026.</summary>
        public const int ContestationDays = 80;

        /// <summary>Data em que a contestação passou a ter 80 dias.</summary>
        public static readonly DateTime ContestationChange = new DateTime(2026, 9, 1);

        /// <summary>Último dia para pedir a devolução pelo MED.</summary>
        /// <param name="transactionDate">Data do Pix contestado.</param>
        /// <returns>A data da transação mais 80 dias.</returns>
        public static DateTime RequestDeadline(DateTime transactionDate) => transactionDate.Date.AddDays(RequestDays);

        /// <summary>Último dia para o recebedor contestar a devolução, pela regra vigente na data da devolução.</summary>
        /// <param name="returnDate">Data da devolução.</param>
        /// <returns>A data da devolução mais 30 ou 80 dias.</returns>
        public static DateTime ContestationDeadline(DateTime returnDate) =>
            returnDate.Date.AddDays(returnDate.Date < ContestationChange ? FormerContestationDays : ContestationDays);
    }

    /// <summary>Periodicidade de uma recorrência do Pix Automático.</summary>
    /// <remarks>API Pix do Banco Central, recurso <c>rec</c>, campo <c>periodicidade</c>.</remarks>
    public enum PixRecurrence
    {
        /// <summary><c>SEMANAL</c>.</summary>
        Weekly = 0,

        /// <summary><c>MENSAL</c>.</summary>
        Monthly = 1,

        /// <summary><c>TRIMESTRAL</c>.</summary>
        Quarterly = 2,

        /// <summary><c>SEMESTRAL</c>.</summary>
        SemiAnnual = 3,

        /// <summary><c>ANUAL</c>.</summary>
        Annual = 4,
    }

    /// <summary>Regras de prazo do Pix Automático e do Pix Agendado.</summary>
    /// <remarks>
    /// Pix Automático (Resolução BCB 402/2024, em vigor desde 16/06/2025): o recebedor envia cada cobrança entre 10 e 2 dias antes da data do
    /// pagamento. Pix Agendado (inclusive o recorrente, desde 28/10/2024): o agendamento é para data futura.
    /// </remarks>
    /// <example>
    /// <code>
    /// bool inWindow = PixAutomatic.IsInstructionInWindow(new DateTime(2026, 3, 1), new DateTime(2026, 3, 10)); // true
    /// </code>
    /// </example>
    public static class PixAutomatic
    {
        /// <summary>Antecedência máxima, em dias, do envio da cobrança.</summary>
        public const int MaxDaysBefore = 10;

        /// <summary>Antecedência mínima, em dias, do envio da cobrança.</summary>
        public const int MinDaysBefore = 2;

        private static readonly string[] RecurrenceCodes = { "SEMANAL", "MENSAL", "TRIMESTRAL", "SEMESTRAL", "ANUAL" };

        /// <summary>Indica se a cobrança foi enviada na janela de 10 a 2 dias antes do pagamento.</summary>
        /// <param name="sentDate">Data do envio da cobrança.</param>
        /// <param name="dueDate">Data do pagamento.</param>
        /// <returns><see langword="true"/> quando o envio está na janela.</returns>
        public static bool IsInstructionInWindow(DateTime sentDate, DateTime dueDate)
        {
            var days = (dueDate.Date - sentDate.Date).Days;
            return days >= MinDaysBefore && days <= MaxDaysBefore;
        }

        /// <summary>Indica se o agendamento é para uma data futura.</summary>
        /// <param name="scheduledDate">Data agendada.</param>
        /// <param name="today">Data de hoje.</param>
        /// <returns><see langword="true"/> quando a data agendada é posterior a hoje.</returns>
        public static bool IsSchedulable(DateTime scheduledDate, DateTime today) => scheduledDate.Date > today.Date;

        /// <summary>Converte a periodicidade da API Pix.</summary>
        /// <param name="code">SEMANAL, MENSAL, TRIMESTRAL, SEMESTRAL ou ANUAL.</param>
        /// <returns>Sucesso com a periodicidade; ou falha <see cref="PixErrorCodes.Recurrence"/>.</returns>
        public static Result<PixRecurrence> ParseRecurrence(string? code)
        {
            var index = Array.IndexOf(RecurrenceCodes, code);
            return index < 0
                ? Fail.NotFound<PixRecurrence>(PixErrorCodes.Recurrence, "periodicidade do Pix Automático", string.Concat(code, null))
                : Result.Success((PixRecurrence)index);
        }
    }
}
