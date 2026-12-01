using System;

namespace VeritasLib
{
    /// <summary>Contrato reutilizável para validar objetos de <typeparamref name="T"/>, como objetos filhos usados em <c>SetContract</c>.</summary>
    /// <typeparam name="T">Tipo validado.</typeparam>
    /// <example>
    /// <code>
    /// public sealed class AddressContract : Contract&lt;Address&gt;
    /// {
    ///     protected override IContractBuilder&lt;Address&gt; Define(IContractBuilder&lt;Address&gt; contract) =&gt;
    ///         contract
    ///             .Field(x =&gt; x.ZipCode).Required().Length(8, "O CEP deve ter 8 dígitos.")
    ///             .Field(x =&gt; x.City).Required();
    /// }
    /// </code>
    /// </example>
    public abstract class Contract<T> : IValidator<T, T>
    {
        /// <summary>Valida a entrada com as regras de <see cref="Define"/>.</summary>
        /// <param name="input">Objeto a validar.</param>
        /// <returns>O sucesso com o próprio objeto, ou a falha com os erros encontrados.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="input"/> é nulo.</exception>
        public Result<T> Validate(T input)
        {
            if (input is null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            return Define(Veritas.For(input)).Validate();
        }

        /// <summary>Declara as regras do contrato.</summary>
        /// <param name="contract">Construtor já iniciado com o objeto a validar.</param>
        /// <returns>O construtor com as regras declaradas.</returns>
        protected abstract IContractBuilder<T> Define(IContractBuilder<T> contract);
    }
}
