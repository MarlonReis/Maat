using System;
using System.Linq.Expressions;

namespace VeritasLib
{
    /// <summary>Construtor de um contrato de validação fluente para um objeto de <typeparamref name="T"/>.</summary>
    /// <typeparam name="T">Tipo do objeto validado.</typeparam>
    /// <remarks>Obtido por <see cref="Veritas.For{T}(T)"/>. Não é thread-safe: use uma instância por validação.</remarks>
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
    }
}
