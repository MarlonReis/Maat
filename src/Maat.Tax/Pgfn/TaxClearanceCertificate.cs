using System;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Tax.Internal;

namespace MaatLib.Tax.Pgfn
{
    /// <summary>Tipo da certidão conjunta RFB/PGFN de débitos relativos a tributos federais e à dívida ativa da União.</summary>
    /// <remarks>Portaria Conjunta RFB/PGFN 1.751/2014: CND (negativa), CPEN (positiva com efeitos de negativa) e certidão positiva.</remarks>
    /// <example>
    /// <code>
    /// bool regular = certificate.Kind != TaxClearanceKind.Positive;
    /// </code>
    /// </example>
    public enum TaxClearanceKind
    {
        /// <summary>Certidão negativa de débitos (CND).</summary>
        Negative = 0,

        /// <summary>Certidão positiva com efeitos de negativa (CPEN).</summary>
        PositiveWithNegativeEffects = 1,

        /// <summary>Certidão positiva: há débitos exigíveis.</summary>
        Positive = 2,
    }

    /// <summary>Certidão conjunta RFB/PGFN, com emissão e validade de até 180 dias.</summary>
    /// <remarks>
    /// Portaria Conjunta RFB/PGFN 1.751/2014, art. 6º, e Decreto 6.106/2007, art. 2º, na redação do Decreto 8.302/2014: a CND e a CPEN valem
    /// 180 dias da emissão. Só a CND e a CPEN comprovam a regularidade fiscal (CTN, arts. 205 e 206).
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;TaxClearanceCertificate&gt; cnd = TaxClearanceCertificate.Create(TaxClearanceKind.Negative, new DateTime(2026, 6, 1));
    /// bool valid = cnd.Value.IsValidOn(new DateTime(2026, 11, 28)); // true (vence em 28/11/2026)
    /// </code>
    /// </example>
    public sealed class TaxClearanceCertificate
    {
        /// <summary>Prazo máximo de validade, em dias.</summary>
        public const int ValidityDays = 180;

        private TaxClearanceCertificate(TaxClearanceKind kind, DateTime issueDate, DateTime expirationDate)
        {
            Kind = kind;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
        }

        /// <summary>Tipo da certidão.</summary>
        public TaxClearanceKind Kind { get; }

        /// <summary>Data de emissão.</summary>
        public DateTime IssueDate { get; }

        /// <summary>Último dia de validade.</summary>
        public DateTime ExpirationDate { get; }

        /// <summary>Cria a certidão com validade de 180 dias a partir da emissão.</summary>
        /// <param name="kind">Tipo.</param>
        /// <param name="issueDate">Data de emissão.</param>
        /// <returns>A certidão; ou a falha <see cref="PgfnErrorCodes.Certificate"/> quando o tipo não existe.</returns>
        public static Result<TaxClearanceCertificate> Create(TaxClearanceKind kind, DateTime issueDate) =>
            Create(kind, issueDate, issueDate.Date.AddDays(ValidityDays));

        /// <summary>Cria a certidão com a validade impressa nela.</summary>
        /// <param name="kind">Tipo.</param>
        /// <param name="issueDate">Data de emissão.</param>
        /// <param name="expirationDate">Validade impressa.</param>
        /// <returns>
        /// A certidão; ou a falha <see cref="PgfnErrorCodes.Certificate"/> quando o tipo não existe ou a validade é anterior à emissão
        /// ou passa de 180 dias.
        /// </returns>
        public static Result<TaxClearanceCertificate> Create(TaxClearanceKind kind, DateTime issueDate, DateTime expirationDate)
        {
            var issue = issueDate.Date;
            var expiration = expirationDate.Date;
            var valid = kind >= TaxClearanceKind.Negative && kind <= TaxClearanceKind.Positive && expiration >= issue && expiration <= issue.AddDays(ValidityDays);
            return valid
                ? Result.Success(new TaxClearanceCertificate(kind, issue, expiration))
                : Fail.With<TaxClearanceCertificate>(PgfnErrorCodes.Certificate, TaxMessages.CertificateCreate, kind, issue, expiration);
        }

        /// <summary>Indica se a certidão comprova a regularidade fiscal na data.</summary>
        /// <param name="date">Data da verificação.</param>
        /// <returns><see langword="true"/> para CND ou CPEN dentro da validade.</returns>
        public bool IsValidOn(DateTime date) => Kind != TaxClearanceKind.Positive && date.Date >= IssueDate && date.Date <= ExpirationDate;
    }

    /// <summary>Situação de um contribuinte na dívida ativa da União.</summary>
    /// <remarks>Lei 6.830/1980 e Lei 9.492/1997, art. 1º, parágrafo único (protesto de CDA). Fonte: consulta do Regularize, feita pelo ERP.</remarks>
    /// <example>
    /// <code>
    /// bool clear = !situation.HasEnrolledDebts &amp;&amp; !situation.HasProtest;
    /// </code>
    /// </example>
    public sealed class EnrolledDebtSituation
    {
        /// <summary>Cria a situação devolvida pela consulta.</summary>
        /// <param name="hasEnrolledDebts">Há débitos inscritos em dívida ativa.</param>
        /// <param name="hasProtest">Há certidão de dívida ativa protestada.</param>
        public EnrolledDebtSituation(bool hasEnrolledDebts, bool hasProtest)
        {
            HasEnrolledDebts = hasEnrolledDebts;
            HasProtest = hasProtest;
        }

        /// <summary>Há débitos inscritos em dívida ativa.</summary>
        public bool HasEnrolledDebts { get; }

        /// <summary>Há certidão de dívida ativa protestada.</summary>
        public bool HasProtest { get; }
    }

    /// <summary>Porta de consulta da certidão conjunta RFB/PGFN. O ERP implementa o acesso ao serviço da Receita Federal.</summary>
    /// <remarks>Portaria Conjunta RFB/PGFN 1.751/2014. A biblioteca não faz HTTP.</remarks>
    /// <example>
    /// <code>
    /// await Maat.For(supplier).Field(x =&gt; x.Cnpj).RegularTaxStatus(certificateQuery).ValidateAsync();
    /// </code>
    /// </example>
    public interface ITaxClearanceQuery
    {
        /// <summary>Consulta a certidão vigente do CPF ou CNPJ.</summary>
        /// <param name="document">CPF ou CNPJ, só dígitos (ou letras e dígitos no CNPJ alfanumérico).</param>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        /// <returns>A certidão; ou uma falha da consulta.</returns>
        Task<Result<TaxClearanceCertificate>> QueryAsync(string document, CancellationToken cancellationToken = default);
    }

    /// <summary>Porta de consulta de débitos inscritos em dívida ativa e de protestos (Regularize). O ERP implementa o acesso.</summary>
    /// <remarks>Lei 6.830/1980. A biblioteca não faz HTTP.</remarks>
    /// <example>
    /// <code>
    /// await Maat.For(supplier).Field(x =&gt; x.Cnpj).NoEnrolledDebts(regularizeQuery).ValidateAsync();
    /// </code>
    /// </example>
    public interface IEnrolledDebtQuery
    {
        /// <summary>Consulta a situação do CPF ou CNPJ na dívida ativa da União.</summary>
        /// <param name="document">CPF ou CNPJ, só dígitos (ou letras e dígitos no CNPJ alfanumérico).</param>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        /// <returns>A situação; ou uma falha da consulta.</returns>
        Task<Result<EnrolledDebtSituation>> QueryAsync(string document, CancellationToken cancellationToken = default);
    }
}
