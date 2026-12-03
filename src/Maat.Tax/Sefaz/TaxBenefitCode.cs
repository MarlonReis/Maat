using System;
using MaatLib.Brazil;
using MaatLib.Tax.Internal;

namespace MaatLib.Tax.Sefaz
{
    /// <summary>Código de benefício fiscal na UF (<c>cBenef</c> da NF-e): sigla da UF seguida de 6 ou 8 caracteres alfanuméricos.</summary>
    /// <remarks>
    /// NT 2019.001 da NF-e (campo <c>cBenef</c>, tamanho 8 ou 10) e Ajuste SINIEF 01/2019. Cada UF publica a própria tabela de códigos e decide
    /// em quais CST ele é obrigatório; confira a existência pela tabela do ERP. A regra fluente confere o formato e a UF do prefixo.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;TaxBenefitCode&gt; code = TaxBenefitCode.Create("PR810001");
    /// Maat.For(item).Field(x =&gt; x.BenefitCode).TaxBenefitCode(x =&gt; x.IssuerState).Validate();
    /// </code>
    /// </example>
    public sealed class TaxBenefitCode : TaxCode<TaxBenefitCode>
    {
        private TaxBenefitCode(string value)
            : base(value)
        {
        }

        /// <summary>UF que concede o benefício (os 2 primeiros caracteres).</summary>
        public string State => Value.Substring(0, 2);

        /// <summary>Valida o formato do código.</summary>
        /// <param name="text">Código, como <c>PR810001</c>.</param>
        /// <returns>O código; ou a falha <see cref="IcmsErrorCodes.BenefitCode"/>.</returns>
        public static Result<TaxBenefitCode> Create(string? text)
        {
            var value = Chars.Clean(text);
            return (value.Length == 8 || value.Length == 10) && BrazilianState.IsValid(value.Substring(0, 2)) && Chars.AreAlphanumeric(value)
                ? Result.Success(new TaxBenefitCode(value))
                : Fail.Format<TaxBenefitCode>(IcmsErrorCodes.BenefitCode, "código de benefício fiscal (cBenef)", text, "UF seguida de 6 ou 8 letras ou dígitos");
        }

        /// <summary>Indica se o texto é um código de benefício bem formado.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Indica se o benefício é da UF informada.</summary>
        /// <param name="state">Sigla da UF.</param>
        /// <returns><see langword="true"/> quando o prefixo é a UF, sem diferenciar caixa.</returns>
        public bool IsFrom(string? state) => string.Equals(State, string.Concat(state, null).Trim(), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Situação do contribuinte no cadastro do ICMS devolvida pela consulta à SEFAZ.</summary>
    /// <remarks>Web service <c>CadConsultaCadastro4</c> (MOC da NF-e, Anexo II): campo <c>cSit</c>, 0 = não habilitado e 1 = habilitado.</remarks>
    /// <example>
    /// <code>
    /// bool ok = registration.Situation == TaxpayerSituation.Enabled;
    /// </code>
    /// </example>
    public enum TaxpayerSituation
    {
        /// <summary>0: não habilitado.</summary>
        NotEnabled = 0,

        /// <summary>1: habilitado.</summary>
        Enabled = 1,
    }

    /// <summary>Porta de consulta ao cadastro de contribuintes do ICMS (<c>CadConsultaCadastro4</c>). O ERP implementa o acesso à SEFAZ.</summary>
    /// <remarks>
    /// MOC da NF-e 4.00, web service de consulta cadastral. A biblioteca não faz HTTP: a implementação recebe a inscrição já validada e
    /// devolve a situação, ou uma falha quando a consulta não pôde ser feita (a regra trata a falha como inválida).
    /// </remarks>
    /// <example>
    /// <code>
    /// await Maat.For(customer).Field(x =&gt; x.StateRegistration).EnabledTaxpayer(sefazQuery, x =&gt; x.State).ValidateAsync();
    /// </code>
    /// </example>
    public interface ITaxpayerRegistryQuery
    {
        /// <summary>Consulta a situação da inscrição no cadastro da UF.</summary>
        /// <param name="registration">Inscrição já validada.</param>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        /// <returns>A situação; ou uma falha da consulta.</returns>
        System.Threading.Tasks.Task<Result<TaxpayerSituation>> QueryAsync(StateRegistration registration, System.Threading.CancellationToken cancellationToken = default);
    }
}
