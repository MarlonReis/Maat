using System.Threading;
using System.Threading.Tasks;

namespace MaatLib.Identity.ReceitaFederal
{
    /// <summary>Situação cadastral do CPF na Receita Federal.</summary>
    /// <remarks>IN RFB 1.548/2015, art. 21 a 24 (situações regular, suspensa, titular falecido, pendente de regularização, cancelada e nula).</remarks>
    public enum CpfStatus
    {
        /// <summary>Situação não informada.</summary>
        Unknown = 0,

        /// <summary>Regular.</summary>
        Regular = 1,

        /// <summary>Suspensa (cadastro incorreto ou incompleto).</summary>
        Suspended = 2,

        /// <summary>Cancelada (multiplicidade, decisão administrativa ou judicial).</summary>
        Canceled = 3,

        /// <summary>Nula (fraude constatada).</summary>
        Annulled = 4,

        /// <summary>Pendente de regularização (falta de entrega de declaração).</summary>
        PendingRegularization = 5,

        /// <summary>Titular falecido.</summary>
        HolderDeceased = 6,
    }

    /// <summary>Porta de consulta da situação cadastral do CPF. O ERP implementa com o serviço da RFB ou de um parceiro.</summary>
    /// <remarks>Sem implementação HTTP na biblioteca. Falhas de comunicação devem virar falhas do <see cref="Result{T}"/>, não exceções.</remarks>
    /// <example>
    /// <code>
    /// Maat.For(person).Field(x =&gt; x.Cpf).Cpf().RegularCpf(cpfQuery).ValidateAsync();
    /// </code>
    /// </example>
    public interface ICpfStatusQuery
    {
        /// <summary>Consulta a situação cadastral.</summary>
        /// <param name="cpf">CPF já validado.</param>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        /// <returns>A situação; ou a falha com o motivo da indisponibilidade.</returns>
        Task<Result<CpfStatus>> QueryStatusAsync(Cpf cpf, CancellationToken cancellationToken = default);
    }
}
