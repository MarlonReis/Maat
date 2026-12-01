using System;
using VeritasLib.Fluent;

namespace VeritasLib
{
    /// <summary>Ponto de entrada da API fluente de validação da Veritas.</summary>
    /// <remarks>
    /// Cada chamada cria um construtor novo, sem estado compartilhado. As expressões de campo são compiladas uma vez
    /// e guardadas em cache, por isso a validação não usa reflexão a cada execução.
    /// </remarks>
    /// <example>
    /// <code>
    /// public Result&lt;Employee&gt; Validate() =&gt;
    ///     Veritas.For(this)
    ///         .Field(x =&gt; x.Cpf)
    ///             .Required("Informe o CPF do colaborador.")
    ///             .Cpf("O CPF {value} não é válido.")
    ///         .Field(x =&gt; x.Salary)
    ///             .Positive()
    ///             .LessThanOrEqual(x =&gt; x.SalaryCap, "O salário não pode passar de {compare}.")
    ///         .Field(x =&gt; x.Cnpj).When(x =&gt; x.IsCompany).Required().Cnpj()
    ///         .Field(x =&gt; x.Address).Required().SetContract(new AddressContract())
    ///         .Validate();
    /// </code>
    /// </example>
    public static class Veritas
    {
        /// <summary>Inicia a validação fluente de um objeto, com as mensagens padrão.</summary>
        /// <typeparam name="T">Tipo do objeto.</typeparam>
        /// <param name="instance">Objeto a validar.</param>
        /// <returns>O construtor do contrato.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="instance"/> é nulo.</exception>
        public static IContractBuilder<T> For<T>(T instance) => For(instance, EmptyMessageProvider.Instance);

        /// <summary>Inicia a validação fluente de um objeto, com um provedor de mensagens.</summary>
        /// <typeparam name="T">Tipo do objeto.</typeparam>
        /// <param name="instance">Objeto a validar.</param>
        /// <param name="messageProvider">Provedor que substitui as mensagens padrão.</param>
        /// <returns>O construtor do contrato.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="instance"/> ou <paramref name="messageProvider"/> é nulo.</exception>
        public static IContractBuilder<T> For<T>(T instance, IMessageProvider messageProvider)
        {
            if (instance is null)
            {
                throw new ArgumentNullException(nameof(instance));
            }

            if (messageProvider is null)
            {
                throw new ArgumentNullException(nameof(messageProvider));
            }

            return new ContractBuilder<T>(instance, messageProvider);
        }
    }
}
