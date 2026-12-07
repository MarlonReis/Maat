using System;

namespace MaatLib.Labor.Mte
{
    /// <summary>Prazos da NR-7 (PCMSO e ASO) e da NR-1 (revisão do PGR).</summary>
    /// <remarks>
    /// NR-7, na redação da Portaria SEPRT 6.734/2020: exame periódico anual para quem está exposto a riscos ocupacionais identificados no PGR ou tem
    /// doença crônica que aumente a suscetibilidade, e a cada dois anos para os demais (item 7.5.8); exame de retorno antes de reassumir, após 30 dias
    /// ou mais de afastamento por doença, acidente ou parto (item 7.5.9); exame demissional até 10 dias após o término do contrato, dispensado
    /// quando o último exame clínico tem até 135 dias (graus de risco 1 e 2) ou 90 dias (graus 3 e 4) (itens 7.5.11 e 7.5.12).
    /// NR-1, na redação da Portaria SEPRT 6.730/2020: o PGR é revisto a cada 2 anos, ou 3 anos com sistema de gestão certificado (item 1.5.4.4.6).
    /// </remarks>
    /// <example>
    /// <code>
    /// DateTime due = OccupationalHealth.PeriodicExamDue(new DateTime(2026, 3, 10), exposedToRisks: true); // 10/03/2027
    /// </code>
    /// </example>
    public static class OccupationalHealth
    {
        /// <summary>Afastamento mínimo, em dias, que exige exame de retorno ao trabalho.</summary>
        public const int ReturnToWorkLeaveDays = 30;

        /// <summary>Prazo, em dias após o término do contrato, para o exame demissional.</summary>
        public const int DismissalExamDays = 10;

        /// <summary>Calcula a data limite do próximo exame periódico.</summary>
        /// <param name="lastExam">Data do último exame clínico.</param>
        /// <param name="exposedToRisks">Exposição a risco ocupacional do PGR ou doença crônica que justifique periodicidade anual.</param>
        /// <returns>Um ano depois para os expostos e dois anos depois para os demais.</returns>
        public static DateTime PeriodicExamDue(DateTime lastExam, bool exposedToRisks) => lastExam.Date.AddYears(exposedToRisks ? 1 : 2);

        /// <summary>Indica se o afastamento exige exame de retorno ao trabalho.</summary>
        /// <param name="leaveDays">Dias de afastamento por doença, acidente ou parto.</param>
        /// <returns><see langword="true"/> para 30 dias ou mais.</returns>
        public static bool RequiresReturnToWorkExam(int leaveDays) => leaveDays >= ReturnToWorkLeaveDays;

        /// <summary>Calcula a data limite do exame demissional.</summary>
        /// <param name="contractEnd">Data do término do contrato.</param>
        /// <returns>10 dias depois do término.</returns>
        public static DateTime DismissalExamDue(DateTime contractEnd) => contractEnd.Date.AddDays(DismissalExamDays);

        /// <summary>Indica se o exame demissional é dispensado pelo último exame clínico recente.</summary>
        /// <param name="lastExam">Data do último exame clínico.</param>
        /// <param name="contractEnd">Data do término do contrato.</param>
        /// <param name="riskDegree">Grau de risco do estabelecimento (NR-4): 1 a 4.</param>
        /// <returns><see langword="true"/> quando o último exame tem até 135 dias (graus 1 e 2) ou 90 dias (graus 3 e 4).</returns>
        public static bool DismissalExamWaived(DateTime lastExam, DateTime contractEnd, int riskDegree) =>
            (contractEnd.Date - lastExam.Date).TotalDays <= (riskDegree <= 2 ? 135 : 90);

        /// <summary>Calcula a data limite da próxima revisão do PGR.</summary>
        /// <param name="lastReview">Data da última revisão ou da elaboração.</param>
        /// <param name="certifiedManagement">Organização com sistema de gestão de SST certificado.</param>
        /// <returns>Dois anos depois, ou três com gestão certificada.</returns>
        public static DateTime RiskProgramReviewDue(DateTime lastReview, bool certifiedManagement) => lastReview.Date.AddYears(certifiedManagement ? 3 : 2);
    }
}
