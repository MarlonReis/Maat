using System.Threading;
using System.Threading.Tasks;

namespace VeritasLib.Queries
{
    /// <summary>Porta assíncrona para consultas a serviços externos, como situação cadastral do CNPJ ou status da SEFAZ.</summary>
    /// <typeparam name="TRequest">Tipo da consulta.</typeparam>
    /// <typeparam name="TResponse">Tipo da resposta.</typeparam>
    /// <remarks>
    /// A Veritas não traz implementação HTTP: o ERP implementa a porta com seu próprio cliente e política de resiliência.
    /// Convenção para todas as portas: método <c>XxxAsync</c> que devolve <c>Task&lt;Result&lt;T&gt;&gt;</c> e recebe
    /// <see cref="CancellationToken"/> como último parâmetro, com valor padrão. Falhas de comunicação viram falhas do
    /// <see cref="Result{T}"/>, não exceções.
    /// </remarks>
    public interface IAsyncQuery<in TRequest, TResponse>
    {
        /// <summary>Executa a consulta.</summary>
        /// <param name="request">Dados da consulta.</param>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        /// <returns>A resposta, ou a falha com o motivo.</returns>
        Task<Result<TResponse>> QueryAsync(TRequest request, CancellationToken cancellationToken = default);
    }
}
