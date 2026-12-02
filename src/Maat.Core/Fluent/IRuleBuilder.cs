using System;
using MaatLib.Fluent;

namespace MaatLib
{
    /// <summary>Construtor das regras de um campo de tipo <typeparamref name="TField"/>.</summary>
    /// <typeparam name="T">Tipo do objeto validado.</typeparam>
    /// <typeparam name="TField">Tipo do campo. É covariante, então regras de <c>string?</c> também valem para <c>string</c>.</typeparam>
    /// <remarks>
    /// <para>As regras concretas são métodos de extensão sobre esta interface, tipados pelo campo, por isso o compilador
    /// impede combinações erradas, como <c>Cpf()</c> em um campo <c>decimal</c>.</para>
    /// <para>Convenção para autores de regras: toda regra, exceto as de obrigatoriedade, considera válido o valor nulo.</para>
    /// </remarks>
    public interface IRuleBuilder<T, out TField> : IContractBuilder<T>
    {
        /// <summary>Acrescenta uma regra ao campo.</summary>
        /// <param name="rule">Regra a acrescentar.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a mensagem padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para o código da regra.</param>
        /// <returns>O mesmo construtor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="rule"/> é nulo.</exception>
        IRuleBuilder<T, TField> AddRule(IFieldRule<T, TField> rule, string? message = null, string? code = null);

        /// <summary>Acrescenta uma regra ao campo, com mensagem montada a partir do objeto validado.</summary>
        /// <param name="rule">Regra a acrescentar.</param>
        /// <param name="message">Função que monta a mensagem. O texto devolvido também aceita marcadores.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para o código da regra.</param>
        /// <returns>O mesmo construtor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="rule"/> ou <paramref name="message"/> é nulo.</exception>
        IRuleBuilder<T, TField> AddRule(IFieldRule<T, TField> rule, Func<T, string> message, string? code = null);

        /// <summary>Acrescenta uma regra assíncrona ao campo. Ela só roda em <see cref="IContractBuilder{T}.ValidateAsync(System.Threading.CancellationToken)"/>.</summary>
        /// <param name="rule">Regra a acrescentar.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a mensagem padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para o código da regra.</param>
        /// <returns>O mesmo construtor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="rule"/> é nulo.</exception>
        IRuleBuilder<T, TField> AddAsyncRule(IAsyncFieldRule<T, TField> rule, string? message = null, string? code = null);

        /// <summary>Acrescenta uma regra assíncrona ao campo, com mensagem montada a partir do objeto validado.</summary>
        /// <param name="rule">Regra a acrescentar.</param>
        /// <param name="message">Função que monta a mensagem.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para o código da regra.</param>
        /// <returns>O mesmo construtor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="rule"/> ou <paramref name="message"/> é nulo.</exception>
        IRuleBuilder<T, TField> AddAsyncRule(IAsyncFieldRule<T, TField> rule, Func<T, string> message, string? code = null);

        /// <summary>Aplica as regras seguintes deste campo só quando a condição for verdadeira. Várias condições se somam (E lógico).</summary>
        /// <param name="condition">Condição sobre o objeto validado.</param>
        /// <returns>O mesmo construtor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="condition"/> é nulo.</exception>
        IRuleBuilder<T, TField> When(Func<T, bool> condition);

        /// <summary>Substitui a mensagem da regra imediatamente anterior.</summary>
        /// <param name="message">Mensagem, com marcadores.</param>
        /// <returns>O mesmo construtor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="message"/> é nulo.</exception>
        /// <exception cref="InvalidOperationException">Não há regra imediatamente anterior neste campo.</exception>
        IRuleBuilder<T, TField> WithMessage(string message);

        /// <summary>Substitui a mensagem da regra imediatamente anterior por uma montada a partir do objeto.</summary>
        /// <param name="message">Função que monta a mensagem.</param>
        /// <returns>O mesmo construtor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="message"/> é nulo.</exception>
        /// <exception cref="InvalidOperationException">Não há regra imediatamente anterior neste campo.</exception>
        IRuleBuilder<T, TField> WithMessage(Func<T, string> message);

        /// <summary>Substitui o código de erro da regra imediatamente anterior.</summary>
        /// <param name="code">Código, como <c>RH001</c>.</param>
        /// <returns>O mesmo construtor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="code"/> é nulo.</exception>
        /// <exception cref="InvalidOperationException">Não há regra imediatamente anterior neste campo.</exception>
        IRuleBuilder<T, TField> WithCode(string code);

        /// <summary>Define a gravidade do erro da regra imediatamente anterior.</summary>
        /// <param name="severity">Gravidade.</param>
        /// <returns>O mesmo construtor.</returns>
        /// <exception cref="InvalidOperationException">Não há regra imediatamente anterior neste campo.</exception>
        IRuleBuilder<T, TField> WithSeverity(Severity severity);

        /// <summary>Define o nome do campo usado no marcador <c>{field}</c>, como <c>CPF do colaborador</c>.</summary>
        /// <param name="displayName">Nome amigável. O caminho em <see cref="Error.Field"/> não muda.</param>
        /// <returns>O mesmo construtor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="displayName"/> é nulo.</exception>
        IRuleBuilder<T, TField> WithName(string displayName);

        /// <summary>Valida o objeto do campo com outro contrato. Os erros recebem o prefixo do campo, como <c>Address.ZipCode</c>.</summary>
        /// <typeparam name="TOutput">Tipo da saída do contrato.</typeparam>
        /// <param name="contract">Contrato do objeto filho. Não é executado quando o valor é nulo.</param>
        /// <returns>O mesmo construtor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="contract"/> é nulo.</exception>
        /// <remarks>Primitiva para autores de extensões. Em campos de classe, prefira <c>SetContract</c>, que aceita campos anuláveis.</remarks>
        IRuleBuilder<T, TField> AddContract<TOutput>(IValidator<TField, TOutput> contract);
    }
}
