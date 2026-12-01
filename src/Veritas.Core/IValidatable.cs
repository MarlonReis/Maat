namespace VeritasLib
{
    /// <summary>Objeto que sabe validar a si mesmo, no estilo Design by Contract.</summary>
    /// <typeparam name="T">Tipo do próprio objeto.</typeparam>
    /// <example>
    /// <code>
    /// public sealed class Employee : IValidatable&lt;Employee&gt;
    /// {
    ///     public string Cpf { get; set; }
    ///
    ///     public Result&lt;Employee&gt; Validate() =&gt;
    ///         Veritas.For(this)
    ///             .Field(x =&gt; x.Cpf).Required("Informe o CPF.").Cpf("O CPF {value} não é válido.")
    ///             .Validate();
    /// }
    /// </code>
    /// </example>
    public interface IValidatable<T>
    {
        /// <summary>Valida o objeto.</summary>
        /// <returns>O sucesso com o próprio objeto, ou a falha com os erros encontrados.</returns>
        Result<T> Validate();
    }
}
