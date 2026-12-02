using System;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Identity.Internal;
using MaatLib.Identity.ReceitaFederal;

namespace MaatLib.Identity.Health
{
    /// <summary>Porta de consulta ao CADSUS para obter o CPF vinculado a um CNS. O ERP implementa com o serviço do DATASUS.</summary>
    /// <remarks>Sem implementação HTTP na biblioteca. Falhas de comunicação devem virar falhas do <see cref="Result{T}"/>.</remarks>
    public interface ICnsRegistryQuery
    {
        /// <summary>Obtém o CPF vinculado ao CNS.</summary>
        /// <param name="cns">CNS já validado.</param>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        /// <returns>O CPF do titular; ou a falha com o motivo (CNS sem CPF, serviço indisponível...).</returns>
        Task<Result<Cpf>> FindCpfAsync(Cns cns, CancellationToken cancellationToken = default);
    }

    /// <summary>Vínculo entre o CNS e o CPF do paciente ou beneficiário.</summary>
    /// <remarks>Cadastro Nacional de Usuários do SUS (CADSUS), que vincula o CNS ao CPF do usuário (Portaria GM/MS 940/2011).</remarks>
    /// <example>
    /// <code>
    /// Result&lt;Unit&gt; linked = await CnsCpfLink.VerifyAsync(cadsus, cns, cpf, cancellationToken);
    /// </code>
    /// </example>
    public static class CnsCpfLink
    {
        /// <summary>Confere se o CNS está vinculado ao CPF.</summary>
        /// <param name="query">Porta de consulta ao CADSUS.</param>
        /// <param name="cns">CNS do paciente.</param>
        /// <param name="cpf">CPF esperado.</param>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        /// <returns>Sucesso quando o CPF vinculado é o esperado; a falha <see cref="CnsErrorCodes.CpfMismatch"/> quando é outro; ou a falha da consulta.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="query"/>, <paramref name="cns"/> ou <paramref name="cpf"/> é nulo.</exception>
        public static async Task<Result<Unit>> VerifyAsync(ICnsRegistryQuery query, Cns cns, Cpf cpf, CancellationToken cancellationToken = default)
        {
            Guard.NotNull(query, nameof(query));
            Guard.NotNull(cns, nameof(cns));
            Guard.NotNull(cpf, nameof(cpf));
            var found = await query.FindCpfAsync(cns, cancellationToken).ConfigureAwait(false);
            return found.Bind(linked => linked == cpf
                ? Result.Success()
                : Fail.With<Unit>(CnsErrorCodes.CpfMismatch, IdentityMessages.CnsCpfMismatchCreate, cns.Format(), cpf.Mask()));
        }
    }
}
