using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using VeritasLib.Internal;

namespace VeritasLib
{
    /// <summary>
    /// Resultado de uma validação, criação ou cálculo no padrão Either: um sucesso com um valor de <typeparamref name="T"/>
    /// ou uma falha com uma <see cref="ErrorCollection"/>.
    /// </summary>
    /// <typeparam name="T">Tipo do valor em caso de sucesso.</typeparam>
    /// <remarks>
    /// <para>Crie instâncias com <see cref="Result.Success{T}(T)"/> e <see cref="Result.Failure{T}(ErrorCollection)"/>.</para>
    /// <para>
    /// O valor <c>default</c> do struct é um estado não inicializado: qualquer leitura nele lança <see cref="InvalidOperationException"/>,
    /// com exceção de <see cref="Equals(Result{T})"/>, <see cref="GetHashCode"/> e <see cref="ToString"/>.
    /// </para>
    /// <para>Não há conversões implícitas, para evitar ambiguidade entre valor e erro.</para>
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Employee&gt; resultado = employee.Validate();
    /// string texto = resultado.Match(
    ///     ok =&gt; "Colaborador válido.",
    ///     errors =&gt; string.Join(", ", errors.Select(e =&gt; e.Message)));
    /// </code>
    /// </example>
    public readonly struct Result<T> : IEquatable<Result<T>>
    {
        private readonly T value;
        private readonly ErrorCollection? errors;
        private readonly bool isSuccess;

        internal Result(T value)
        {
            this.value = value;
            errors = null;
            isSuccess = true;
        }

        internal Result(ErrorCollection errors)
        {
            value = default!;
            this.errors = errors;
            isSuccess = false;
        }

        /// <summary>Indica se o resultado é um sucesso.</summary>
        /// <exception cref="InvalidOperationException">O resultado não foi inicializado.</exception>
        public bool IsSuccess
        {
            get
            {
                EnsureInitialized();
                return isSuccess;
            }
        }

        /// <summary>Indica se o resultado é uma falha.</summary>
        /// <exception cref="InvalidOperationException">O resultado não foi inicializado.</exception>
        public bool IsFailure => !IsSuccess;

        /// <summary>Valor do sucesso.</summary>
        /// <exception cref="InvalidOperationException">O resultado é uma falha ou não foi inicializado.</exception>
        public T Value
        {
            get
            {
                EnsureInitialized();
                return isSuccess ? value : throw new InvalidOperationException(CoreMessages.ResultHasNoValue);
            }
        }

        /// <summary>Erros da falha.</summary>
        /// <exception cref="InvalidOperationException">O resultado é um sucesso ou não foi inicializado.</exception>
        public ErrorCollection Errors
        {
            get
            {
                EnsureInitialized();
                return errors ?? throw new InvalidOperationException(CoreMessages.ResultHasNoErrors);
            }
        }

        internal T UncheckedValue => value;

        internal ErrorCollection? ErrorsOrNull
        {
            get
            {
                EnsureInitialized();
                return errors;
            }
        }

        /// <summary>Compara dois resultados por valor.</summary>
        /// <param name="left">Primeiro resultado.</param>
        /// <param name="right">Segundo resultado.</param>
        /// <returns><see langword="true"/> quando são iguais.</returns>
        public static bool operator ==(Result<T> left, Result<T> right) => left.Equals(right);

        /// <summary>Compara dois resultados por valor.</summary>
        /// <param name="left">Primeiro resultado.</param>
        /// <param name="right">Segundo resultado.</param>
        /// <returns><see langword="true"/> quando são diferentes.</returns>
        public static bool operator !=(Result<T> left, Result<T> right) => !left.Equals(right);

        /// <summary>Executa uma das funções conforme o estado e devolve o retorno dela.</summary>
        /// <typeparam name="TResult">Tipo do retorno.</typeparam>
        /// <param name="onSuccess">Função executada com o valor, em caso de sucesso.</param>
        /// <param name="onFailure">Função executada com os erros, em caso de falha.</param>
        /// <returns>O retorno da função executada.</returns>
        /// <exception cref="ArgumentNullException">Alguma função é nula.</exception>
        /// <exception cref="InvalidOperationException">O resultado não foi inicializado.</exception>
        public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<ErrorCollection, TResult> onFailure)
        {
            if (onSuccess is null)
            {
                throw new ArgumentNullException(nameof(onSuccess));
            }

            if (onFailure is null)
            {
                throw new ArgumentNullException(nameof(onFailure));
            }

            EnsureInitialized();
            return isSuccess ? onSuccess(value) : onFailure(errors!);
        }

        /// <summary>Executa uma das ações conforme o estado.</summary>
        /// <param name="onSuccess">Ação executada com o valor, em caso de sucesso.</param>
        /// <param name="onFailure">Ação executada com os erros, em caso de falha.</param>
        /// <exception cref="ArgumentNullException">Alguma ação é nula.</exception>
        /// <exception cref="InvalidOperationException">O resultado não foi inicializado.</exception>
        public void Switch(Action<T> onSuccess, Action<ErrorCollection> onFailure)
        {
            if (onSuccess is null)
            {
                throw new ArgumentNullException(nameof(onSuccess));
            }

            if (onFailure is null)
            {
                throw new ArgumentNullException(nameof(onFailure));
            }

            EnsureInitialized();
            if (isSuccess)
            {
                onSuccess(value);
            }
            else
            {
                onFailure(errors!);
            }
        }

        /// <summary>Transforma o valor do sucesso. Uma falha é propagada sem chamar <paramref name="map"/>.</summary>
        /// <typeparam name="TNew">Tipo do novo valor.</typeparam>
        /// <param name="map">Função de transformação. Não pode devolver nulo.</param>
        /// <returns>Um sucesso com o valor transformado, ou a mesma falha.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="map"/> é nulo ou devolveu nulo.</exception>
        /// <exception cref="InvalidOperationException">O resultado não foi inicializado.</exception>
        public Result<TNew> Map<TNew>(Func<T, TNew> map)
        {
            if (map is null)
            {
                throw new ArgumentNullException(nameof(map));
            }

            EnsureInitialized();
            return isSuccess ? Result.Success(map(value)) : new Result<TNew>(errors!);
        }

        /// <summary>Encadeia outra operação que também devolve um <see cref="Result{T}"/>. Uma falha é propagada sem chamar <paramref name="bind"/>.</summary>
        /// <typeparam name="TNew">Tipo do valor da próxima operação.</typeparam>
        /// <param name="bind">Próxima operação.</param>
        /// <returns>O resultado da próxima operação, ou a mesma falha.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="bind"/> é nulo.</exception>
        /// <exception cref="InvalidOperationException">O resultado não foi inicializado.</exception>
        public Result<TNew> Bind<TNew>(Func<T, Result<TNew>> bind)
        {
            if (bind is null)
            {
                throw new ArgumentNullException(nameof(bind));
            }

            EnsureInitialized();
            return isSuccess ? bind(value) : new Result<TNew>(errors!);
        }

        /// <summary>Transforma os erros da falha. Um sucesso é devolvido sem chamar <paramref name="map"/>.</summary>
        /// <param name="map">Função que recebe e devolve a coleção de erros. Não pode devolver nulo.</param>
        /// <returns>A falha com os erros transformados, ou o mesmo sucesso.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="map"/> é nulo ou devolveu nulo.</exception>
        /// <exception cref="InvalidOperationException">O resultado não foi inicializado.</exception>
        public Result<T> MapErrors(Func<ErrorCollection, ErrorCollection> map)
        {
            if (map is null)
            {
                throw new ArgumentNullException(nameof(map));
            }

            EnsureInitialized();
            return isSuccess ? this : Result.Failure<T>(map(errors!));
        }

        /// <summary>Devolve o valor do sucesso ou <paramref name="fallback"/> em caso de falha.</summary>
        /// <param name="fallback">Valor usado em caso de falha.</param>
        /// <returns>O valor do sucesso ou <paramref name="fallback"/>.</returns>
        /// <exception cref="InvalidOperationException">O resultado não foi inicializado.</exception>
        public T GetValueOrDefault(T fallback)
        {
            EnsureInitialized();
            return isSuccess ? value : fallback;
        }

        /// <summary>Tenta obter o valor do sucesso.</summary>
        /// <param name="result">Recebe o valor, em caso de sucesso.</param>
        /// <returns><see langword="true"/> em caso de sucesso.</returns>
        /// <exception cref="InvalidOperationException">O resultado não foi inicializado.</exception>
        public bool TryGetValue([MaybeNullWhen(false)] out T result)
        {
            EnsureInitialized();
            result = value;
            return isSuccess;
        }

        /// <summary>Tenta obter os erros da falha.</summary>
        /// <param name="result">Recebe os erros, em caso de falha.</param>
        /// <returns><see langword="true"/> em caso de falha.</returns>
        /// <exception cref="InvalidOperationException">O resultado não foi inicializado.</exception>
        public bool TryGetErrors([NotNullWhen(true)] out ErrorCollection? result)
        {
            EnsureInitialized();
            result = errors;
            return !isSuccess;
        }

        /// <summary>Indica se este resultado é igual a outro: mesmo estado e mesmo valor ou mesmos erros.</summary>
        /// <param name="other">Resultado a comparar.</param>
        /// <returns><see langword="true"/> quando são iguais.</returns>
        public bool Equals(Result<T> other) =>
            isSuccess == other.isSuccess
            && EqualityComparer<T>.Default.Equals(value, other.value)
            && Equals(errors, other.errors);

        /// <summary>Indica se o objeto é um <see cref="Result{T}"/> igual a este.</summary>
        /// <param name="obj">Objeto a comparar.</param>
        /// <returns><see langword="true"/> quando são iguais.</returns>
        public override bool Equals(object? obj) => obj is Result<T> other && Equals(other);

        /// <summary>Código de hash do valor ou dos erros.</summary>
        /// <returns>O código de hash.</returns>
        public override int GetHashCode() => errors?.GetHashCode() ?? EqualityComparer<T>.Default.GetHashCode(value!);

        /// <summary>Representação textual: <c>Success(valor)</c>, <c>Failure(erros)</c> ou <c>Uninitialized</c>.</summary>
        /// <returns>O texto do resultado.</returns>
        public override string ToString()
        {
            if (isSuccess)
            {
                return "Success(" + Convert.ToString(value, CultureInfo.InvariantCulture) + ")";
            }

            return errors is null ? "Uninitialized" : "Failure(" + errors.ToString() + ")";
        }

        private void EnsureInitialized()
        {
            if (!isSuccess && errors is null)
            {
                throw new InvalidOperationException(CoreMessages.ResultUninitialized);
            }
        }
    }
}
