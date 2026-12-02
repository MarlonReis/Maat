using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace MaatLib
{
    /// <summary>Construtor de um contrato de validação fluente para um objeto de <typeparamref name="T"/>.</summary>
    /// <typeparam name="T">Tipo do objeto validado.</typeparam>
    /// <remarks>Obtido por <see cref="Maat.For{T}(T)"/>. Não é thread-safe: use uma instância por validação.</remarks>
    public interface IContractBuilder<T>
    {
        /// <summary>Inicia as regras de um campo do objeto.</summary>
        /// <typeparam name="TField">Tipo do campo. Só as regras compatíveis com esse tipo ficam disponíveis.</typeparam>
        /// <param name="selector">Expressão que acessa diretamente uma propriedade ou um campo, como <c>x =&gt; x.Cpf</c>.</param>
        /// <returns>O construtor de regras do campo.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="selector"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="selector"/> não é um acesso direto a membro do parâmetro.</exception>
        IRuleBuilder<T, TField> Field<TField>(Expression<Func<T, TField>> selector);

        /// <summary>Executa o contrato acumulando todos os erros (<see cref="ValidationMode.Accumulate"/>).</summary>
        /// <returns>O sucesso com o próprio objeto, ou a falha com os erros encontrados, na ordem dos campos.</returns>
        Result<T> Validate();

        /// <summary>Executa o contrato no modo informado.</summary>
        /// <param name="mode">Modo de execução. Valores diferentes de <see cref="ValidationMode.FailFast"/> acumulam os erros.</param>
        /// <returns>O sucesso com o próprio objeto, ou a falha com os erros encontrados.</returns>
        /// <remarks>Em todos os modos, cada campo para na primeira regra que falhar.</remarks>
        Result<T> Validate(ValidationMode mode);

        /// <summary>Executa o contrato de forma assíncrona, acumulando todos os erros. Executa também as regras assíncronas, como <c>MustAsync</c>.</summary>
        /// <param name="cancellationToken">Token de cancelamento, verificado antes de cada campo e repassado às regras assíncronas.</param>
        /// <returns>O sucesso com o próprio objeto, ou a falha com os erros encontrados, na ordem dos campos.</returns>
        /// <exception cref="System.OperationCanceledException">O token foi cancelado.</exception>
        Task<Result<T>> ValidateAsync(CancellationToken cancellationToken = default);

        /// <summary>Executa o contrato de forma assíncrona no modo informado.</summary>
        /// <param name="mode">Modo de execução. Valores diferentes de <see cref="ValidationMode.FailFast"/> acumulam os erros.</param>
        /// <param name="cancellationToken">Token de cancelamento, verificado antes de cada campo e repassado às regras assíncronas.</param>
        /// <returns>O sucesso com o próprio objeto, ou a falha com os erros encontrados.</returns>
        /// <exception cref="System.OperationCanceledException">O token foi cancelado.</exception>
        Task<Result<T>> ValidateAsync(ValidationMode mode, CancellationToken cancellationToken = default);

        /// <summary>Reaproveita as regras de outro contrato do mesmo tipo. Os erros dele entram com os caminhos originais.</summary>
        /// <param name="contract">Contrato a incluir, como um <see cref="Contract{T}"/>.</param>
        /// <returns>O mesmo construtor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="contract"/> é nulo.</exception>
        /// <example>
        /// <code>
        /// Maat.For(employee).Include(new PersonContract()).Field(x =&gt; x.Salary).Positive().Validate();
        /// </code>
        /// </example>
        IContractBuilder<T> Include(IValidator<T, T> contract);
    }
}
