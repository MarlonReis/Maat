using System.Threading;
using System.Threading.Tasks;

namespace MaatLib.Identity.ReceitaFederal
{
    /// <summary>Situação cadastral do CNPJ, com os códigos dos Dados Abertos do CNPJ da Receita Federal.</summary>
    /// <remarks>IN RFB 2.119/2022, art. 33 a 39; códigos 01 (nula), 02 (ativa), 03 (suspensa), 04 (inapta) e 08 (baixada).</remarks>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1027:Mark enums with FlagsAttribute", Justification = "Os valores são os códigos de situação cadastral da RFB, não combinações de bits.")]
    public enum CnpjStatus
    {
        /// <summary>Situação não informada.</summary>
        Unknown = 0,

        /// <summary>Nula (01).</summary>
        Annulled = 1,

        /// <summary>Ativa (02).</summary>
        Active = 2,

        /// <summary>Suspensa (03).</summary>
        Suspended = 3,

        /// <summary>Inapta (04).</summary>
        Unfit = 4,

        /// <summary>Baixada (08).</summary>
        Closed = 8,
    }

    /// <summary>Porte da empresa no CNPJ, com os códigos dos Dados Abertos do CNPJ.</summary>
    /// <remarks>LC 123/2006, art. 3º (microempresa e empresa de pequeno porte); códigos 00, 01, 03 e 05 da RFB.</remarks>
    public enum CompanySize
    {
        /// <summary>Não informado (00).</summary>
        NotInformed = 0,

        /// <summary>Microempresa, ME (01).</summary>
        Micro = 1,

        /// <summary>Empresa de pequeno porte, EPP (03).</summary>
        Small = 3,

        /// <summary>Demais (05).</summary>
        Other = 5,
    }

    /// <summary>Porta de consulta da situação cadastral do CNPJ. O ERP implementa com o serviço da RFB ou de um parceiro.</summary>
    /// <remarks>Sem implementação HTTP na biblioteca. Falhas de comunicação devem virar falhas do <see cref="Result{T}"/>, não exceções.</remarks>
    /// <example>
    /// <code>
    /// Maat.For(company).Field(x =&gt; x.Cnpj).Cnpj().ActiveCnpj(cnpjQuery).ValidateAsync();
    /// </code>
    /// </example>
    public interface ICnpjStatusQuery
    {
        /// <summary>Consulta a situação cadastral.</summary>
        /// <param name="cnpj">CNPJ já validado.</param>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        /// <returns>A situação; ou a falha com o motivo da indisponibilidade.</returns>
        Task<Result<CnpjStatus>> QueryStatusAsync(Cnpj cnpj, CancellationToken cancellationToken = default);
    }
}
