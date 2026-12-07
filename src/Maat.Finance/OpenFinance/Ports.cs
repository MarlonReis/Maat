using System.Threading;
using System.Threading.Tasks;

namespace MaatLib.Finance.OpenFinance
{
    /// <summary>Porta de consulta ao diretório de participantes do Open Finance Brasil.</summary>
    /// <remarks>O diretório publica as organizações, os softwares e os certificados autorizados; a consulta é feita por HTTP fora da biblioteca.</remarks>
    /// <example>
    /// <code>
    /// Maat.For(client).Field(x =&gt; x.OrganisationId).ActiveParticipant(new MeuDiretorio()).ValidateAsync();
    /// </code>
    /// </example>
    public interface IParticipantDirectory
    {
        /// <summary>Indica se a organização está ativa no diretório.</summary>
        /// <param name="organisationId">Identificador da organização no diretório.</param>
        /// <param name="cancellationToken">Cancelamento.</param>
        /// <returns>Sucesso com <see langword="true"/> quando ativa; ou a falha da consulta.</returns>
        Task<Result<bool>> IsActiveAsync(string organisationId, CancellationToken cancellationToken = default);
    }

    /// <summary>Porta de validação de JSON contra o esquema OpenAPI de uma versão da especificação.</summary>
    /// <remarks>
    /// A validação de JSON Schema exige um leitor de JSON, que não existe em netstandard2.0 sem pacote; por isso fica como porta, implementada no
    /// ERP com a biblioteca de sua escolha. O identificador do esquema inclui a API e a versão (por exemplo, <c>payments/v4/CreatePixPayment</c>).
    /// </remarks>
    /// <example>
    /// <code>
    /// Maat.For(request).Field(x =&gt; x.Body).MatchesOpenFinanceSchema(new MeuValidador(), "payments/v4/CreatePixPayment").ValidateAsync();
    /// </code>
    /// </example>
    public interface IJsonSchemaValidator
    {
        /// <summary>Valida o JSON contra o esquema.</summary>
        /// <param name="json">Payload JSON.</param>
        /// <param name="schemaId">Identificador do esquema.</param>
        /// <param name="cancellationToken">Cancelamento.</param>
        /// <returns>Sucesso com <see langword="true"/> quando o payload segue o esquema; ou a falha da validação.</returns>
        Task<Result<bool>> IsValidAsync(string json, string schemaId, CancellationToken cancellationToken = default);
    }
}
