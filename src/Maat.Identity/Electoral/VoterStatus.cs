using System.Threading;
using System.Threading.Tasks;

namespace MaatLib.Identity.Electoral
{
    /// <summary>Situação da inscrição eleitoral.</summary>
    /// <remarks>Resolução TSE 23.659/2021 (Cadastro Eleitoral): inscrição regular, suspensa ou cancelada.</remarks>
    public enum VoterStatus
    {
        /// <summary>Situação não informada.</summary>
        Unknown = 0,

        /// <summary>Regular.</summary>
        Regular = 1,

        /// <summary>Suspensa (por exemplo, por suspensão dos direitos políticos).</summary>
        Suspended = 2,

        /// <summary>Cancelada.</summary>
        Canceled = 3,
    }

    /// <summary>Resultado da consulta ao Cadastro Eleitoral: situação do título e quitação eleitoral.</summary>
    /// <remarks>A certidão de quitação eleitoral é exigida para posse em cargo público e outros atos (Código Eleitoral, art. 7º).</remarks>
    public sealed class VoterRegistration
    {
        /// <summary>Cria o resultado da consulta.</summary>
        /// <param name="status">Situação do título.</param>
        /// <param name="hasClearance">Indica se o eleitor está quite com a Justiça Eleitoral.</param>
        public VoterRegistration(VoterStatus status, bool hasClearance)
        {
            Status = status;
            HasClearance = hasClearance;
        }

        /// <summary>Situação do título.</summary>
        public VoterStatus Status { get; }

        /// <summary>Indica se o eleitor está quite com a Justiça Eleitoral.</summary>
        public bool HasClearance { get; }

        /// <summary>Indica se o título está regular e o eleitor quite.</summary>
        public bool IsClear => Status == VoterStatus.Regular && HasClearance;
    }

    /// <summary>Porta de consulta da situação eleitoral no TSE. O ERP implementa com o serviço do TSE ou de um parceiro.</summary>
    /// <remarks>Sem implementação HTTP na biblioteca. Falhas de comunicação devem virar falhas do <see cref="Result{T}"/>.</remarks>
    public interface IVoterStatusQuery
    {
        /// <summary>Consulta a situação do título e a quitação eleitoral.</summary>
        /// <param name="voterId">Título já validado.</param>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        /// <returns>A situação; ou a falha com o motivo da indisponibilidade.</returns>
        Task<Result<VoterRegistration>> QueryStatusAsync(VoterId voterId, CancellationToken cancellationToken = default);
    }
}
