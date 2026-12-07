using MaatLib.Finance.Bacen;
using MaatLib.Identity.ReceitaFederal;

namespace MaatLib.Finance.Cmn
{
    /// <summary>Correspondente no País: empresa contratada por uma instituição para atender clientes em seu nome.</summary>
    /// <remarks>
    /// Resolução CMN 4.935/2021: o correspondente é pessoa jurídica (CNPJ) contratada por instituição autorizada, que responde pelos serviços
    /// prestados; o correspondente não pode cobrar do cliente tarifa ou comissão por conta própria (<see cref="IsFeeAllowed"/>).
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;BankingCorrespondent&gt; correspondent = BankingCorrespondent.Create("11.222.333/0001-81", "237");
    /// </code>
    /// </example>
    public sealed class BankingCorrespondent
    {
        private BankingCorrespondent(Cnpj cnpj, Compe institution)
        {
            Cnpj = cnpj;
            Institution = institution;
        }

        /// <summary>CNPJ do correspondente.</summary>
        public Cnpj Cnpj { get; }

        /// <summary>Instituição contratante.</summary>
        public Compe Institution { get; }

        /// <summary>Cria o correspondente, conferindo o CNPJ e o código COMPE da contratante.</summary>
        /// <param name="cnpj">CNPJ do correspondente, numérico ou alfanumérico.</param>
        /// <param name="institutionCompe">Código COMPE da instituição contratante.</param>
        /// <returns>Sucesso com o correspondente; ou as falhas do CNPJ e do COMPE, acumuladas.</returns>
        public static Result<BankingCorrespondent> Create(string? cnpj, string? institutionCompe) =>
            Result.Combine(Identity.ReceitaFederal.Cnpj.Create(cnpj), Compe.Create(institutionCompe), (found, compe) => new BankingCorrespondent(found, compe));

        /// <summary>Indica se o valor cobrado do cliente pelo correspondente é permitido.</summary>
        /// <param name="feeChargedByCorrespondent">Tarifa ou comissão cobrada pelo correspondente por conta própria.</param>
        /// <returns><see langword="true"/> somente quando o valor é zero.</returns>
        public static bool IsFeeAllowed(decimal feeChargedByCorrespondent) => feeChargedByCorrespondent == 0m;
    }
}
