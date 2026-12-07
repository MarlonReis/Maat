using System;
using System.Threading;
using System.Threading.Tasks;

namespace MaatLib.Labor.ESocial
{
    /// <summary>Dados do trabalhador enviados à qualificação cadastral: CPF, NIS, nome e data de nascimento.</summary>
    /// <remarks>
    /// eSocial, Qualificação Cadastral (consulta em lote ou on-line): o CPF, o NIS, o nome e a data de nascimento são comparados com o CPF da
    /// Receita Federal e com o CNIS. Divergências impedem o envio do S-2200 e do S-2300.
    /// </remarks>
    /// <example>
    /// <code>
    /// var data = new WorkerQualification("123.456.789-09", "120.50503.73-5", "Ana Souza", new DateTime(1990, 5, 10));
    /// </code>
    /// </example>
    public sealed class WorkerQualification
    {
        /// <summary>Cria os dados da consulta.</summary>
        /// <param name="cpf">CPF do trabalhador.</param>
        /// <param name="nis">NIS do trabalhador, ou <see langword="null"/> quando não houver.</param>
        /// <param name="name">Nome completo.</param>
        /// <param name="birthDate">Data de nascimento.</param>
        public WorkerQualification(string cpf, string? nis, string? name, DateTime? birthDate)
        {
            Cpf = cpf;
            Nis = nis;
            Name = name;
            BirthDate = birthDate;
        }

        /// <summary>CPF do trabalhador.</summary>
        public string Cpf { get; }

        /// <summary>NIS do trabalhador.</summary>
        public string? Nis { get; }

        /// <summary>Nome completo.</summary>
        public string? Name { get; }

        /// <summary>Data de nascimento.</summary>
        public DateTime? BirthDate { get; }
    }

    /// <summary>Porta da qualificação cadastral do eSocial. O ERP implementa a chamada ao serviço; a biblioteca não faz HTTP.</summary>
    /// <remarks>eSocial, Qualificação Cadastral (Manual de Orientação do eSocial, S-1.3).</remarks>
    /// <example>
    /// <code>
    /// await Maat.For(worker).Field(x =&gt; x.Cpf).QualifiedRegistration(query, x =&gt; x.Nis, x =&gt; x.Name, x =&gt; x.BirthDate).ValidateAsync();
    /// </code>
    /// </example>
    public interface IQualificationQuery
    {
        /// <summary>Consulta a qualificação do trabalhador.</summary>
        /// <param name="worker">Dados do trabalhador.</param>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        /// <returns>Sucesso com <see langword="true"/> quando os dados conferem com o CPF e o CNIS; <see langword="false"/> com divergência; ou falha da consulta.</returns>
        Task<Result<bool>> QualifyAsync(WorkerQualification worker, CancellationToken cancellationToken = default);
    }
}
