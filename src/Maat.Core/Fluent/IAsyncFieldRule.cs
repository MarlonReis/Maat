using System.Threading;
using System.Threading.Tasks;

namespace MaatLib.Fluent
{
    /// <summary>Regra assíncrona aplicada ao valor de um campo, executada só por <c>ValidateAsync</c>.</summary>
    /// <typeparam name="T">Tipo do objeto validado.</typeparam>
    /// <typeparam name="TField">Tipo do campo.</typeparam>
    /// <remarks>
    /// Use para consultas de E/S (banco, cache, serviço) feitas pela aplicação. A lib não faz HTTP: a consulta vem de quem
    /// implementa a regra. Um contrato com regra assíncrona executado por <c>Validate()</c> lança <see cref="System.InvalidOperationException"/>.
    /// Implementações devem ser imutáveis e thread-safe e considerar válido o valor nulo.
    /// </remarks>
    public interface IAsyncFieldRule<in T, in TField>
    {
        /// <summary>Código estável do erro, como <c>MAAT.PREDICATE.INVALID</c>.</summary>
        string Code { get; }

        /// <summary>Modelo da mensagem padrão em pt-BR, com marcadores como <c>{field}</c> e <c>{value}</c>.</summary>
        string DefaultMessage { get; }

        /// <summary>Avalia o valor do campo.</summary>
        /// <param name="instance">Objeto validado.</param>
        /// <param name="value">Valor do campo.</param>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        /// <returns><see cref="RuleOutcome.Valid"/>, ou um resultado inválido com os argumentos da mensagem.</returns>
        Task<RuleOutcome> EvaluateAsync(T instance, TField value, CancellationToken cancellationToken);
    }
}
