using System;
using System.Linq;

namespace VeritasLib
{
    /// <summary>Fábricas e combinadores de <see cref="Result{T}"/>.</summary>
    /// <remarks>
    /// Implementa o padrão Either com validação aplicativa: <c>Combine</c> acumula os erros de todos os resultados,
    /// em vez de parar no primeiro.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Unit&gt; geral = Result.Combine(
    ///     cpf.Validate().Map(_ =&gt; Unit.Value),
    ///     email.Validate().Map(_ =&gt; Unit.Value));
    /// </code>
    /// </example>
    public static class Result
    {
        /// <summary>Cria um sucesso com o valor informado.</summary>
        /// <typeparam name="T">Tipo do valor.</typeparam>
        /// <param name="value">Valor do sucesso. Não pode ser nulo.</param>
        /// <returns>O sucesso.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> é nulo.</exception>
        public static Result<T> Success<T>(T value)
        {
            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            return new Result<T>(value);
        }

        /// <summary>Cria um sucesso sem valor.</summary>
        /// <returns>Um sucesso de <see cref="Unit"/>.</returns>
        public static Result<Unit> Success() => new Result<Unit>(Unit.Value);

        /// <summary>Cria uma falha com os erros informados.</summary>
        /// <typeparam name="T">Tipo do valor que haveria em caso de sucesso.</typeparam>
        /// <param name="errors">Erros da falha.</param>
        /// <returns>A falha.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="errors"/> é nulo.</exception>
        public static Result<T> Failure<T>(ErrorCollection errors)
        {
            if (errors is null)
            {
                throw new ArgumentNullException(nameof(errors));
            }

            return new Result<T>(errors);
        }

        /// <summary>Cria uma falha com um único erro.</summary>
        /// <typeparam name="T">Tipo do valor que haveria em caso de sucesso.</typeparam>
        /// <param name="error">Erro da falha.</param>
        /// <returns>A falha.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="error"/> é nulo.</exception>
        public static Result<T> Failure<T>(Error error)
        {
            if (error is null)
            {
                throw new ArgumentNullException(nameof(error));
            }

            return new Result<T>(new ErrorCollection(error));
        }

        /// <summary>Cria uma falha com um único erro, a partir de código, mensagem e campo.</summary>
        /// <typeparam name="T">Tipo do valor que haveria em caso de sucesso.</typeparam>
        /// <param name="code">Código estável do erro.</param>
        /// <param name="message">Mensagem do erro.</param>
        /// <param name="field">Campo do erro, ou <see langword="null"/>.</param>
        /// <returns>A falha.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="code"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="code"/> é vazio.</exception>
        public static Result<T> Failure<T>(string code, string message, string? field = null) =>
            Failure<T>(new Error(code, message, field));

        /// <summary>Combina resultados sem valor, acumulando os erros de todos eles.</summary>
        /// <param name="results">Resultados a combinar.</param>
        /// <returns>Um sucesso quando todos são sucesso (ou não há resultados), ou uma falha com todos os erros, na ordem.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="results"/> é nulo.</exception>
        /// <exception cref="InvalidOperationException">Algum resultado não foi inicializado.</exception>
        public static Result<Unit> Combine(params Result<Unit>[] results)
        {
            if (results is null)
            {
                throw new ArgumentNullException(nameof(results));
            }

            var errors = ErrorCollection.Merge(results.Select(result => result.ErrorsOrNull).ToArray());
            return errors is null ? Success() : new Result<Unit>(errors);
        }

        /// <summary>Combina 2 resultados: devolve o sucesso de <paramref name="combine"/> quando todos são sucesso, ou uma falha com todos os erros acumulados.</summary>
        /// <typeparam name="T1">Tipo do valor do primeiro resultado.</typeparam>
        /// <typeparam name="T2">Tipo do valor do segundo resultado.</typeparam>
        /// <typeparam name="TResult">Tipo do valor combinado.</typeparam>
        /// <param name="r1">Primeiro resultado.</param>
        /// <param name="r2">Segundo resultado.</param>
        /// <param name="combine">Função que compõe os valores.</param>
        /// <returns>O sucesso combinado ou a falha com os erros de todos os resultados, na ordem dos argumentos.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="combine"/> é nulo.</exception>
        /// <exception cref="InvalidOperationException">Algum resultado não foi inicializado.</exception>
        public static Result<TResult> Combine<T1, T2, TResult>(Result<T1> r1, Result<T2> r2, Func<T1, T2, TResult> combine)
        {
            if (combine is null)
            {
                throw new ArgumentNullException(nameof(combine));
            }

            var errors = ErrorCollection.Merge(r1.ErrorsOrNull, r2.ErrorsOrNull);
            return errors is null ? Success(combine(r1.UncheckedValue, r2.UncheckedValue)) : new Result<TResult>(errors);
        }

        /// <summary>Combina 3 resultados: devolve o sucesso de <paramref name="combine"/> quando todos são sucesso, ou uma falha com todos os erros acumulados.</summary>
        /// <typeparam name="T1">Tipo do valor do primeiro resultado.</typeparam>
        /// <typeparam name="T2">Tipo do valor do segundo resultado.</typeparam>
        /// <typeparam name="T3">Tipo do valor do terceiro resultado.</typeparam>
        /// <typeparam name="TResult">Tipo do valor combinado.</typeparam>
        /// <param name="r1">Primeiro resultado.</param>
        /// <param name="r2">Segundo resultado.</param>
        /// <param name="r3">Terceiro resultado.</param>
        /// <param name="combine">Função que compõe os valores.</param>
        /// <returns>O sucesso combinado ou a falha com os erros de todos os resultados, na ordem dos argumentos.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="combine"/> é nulo.</exception>
        /// <exception cref="InvalidOperationException">Algum resultado não foi inicializado.</exception>
        public static Result<TResult> Combine<T1, T2, T3, TResult>(Result<T1> r1, Result<T2> r2, Result<T3> r3, Func<T1, T2, T3, TResult> combine)
        {
            if (combine is null)
            {
                throw new ArgumentNullException(nameof(combine));
            }

            var errors = ErrorCollection.Merge(r1.ErrorsOrNull, r2.ErrorsOrNull, r3.ErrorsOrNull);
            return errors is null ? Success(combine(r1.UncheckedValue, r2.UncheckedValue, r3.UncheckedValue)) : new Result<TResult>(errors);
        }

        /// <summary>Combina 4 resultados: devolve o sucesso de <paramref name="combine"/> quando todos são sucesso, ou uma falha com todos os erros acumulados.</summary>
        /// <typeparam name="T1">Tipo do valor do primeiro resultado.</typeparam>
        /// <typeparam name="T2">Tipo do valor do segundo resultado.</typeparam>
        /// <typeparam name="T3">Tipo do valor do terceiro resultado.</typeparam>
        /// <typeparam name="T4">Tipo do valor do quarto resultado.</typeparam>
        /// <typeparam name="TResult">Tipo do valor combinado.</typeparam>
        /// <param name="r1">Primeiro resultado.</param>
        /// <param name="r2">Segundo resultado.</param>
        /// <param name="r3">Terceiro resultado.</param>
        /// <param name="r4">Quarto resultado.</param>
        /// <param name="combine">Função que compõe os valores.</param>
        /// <returns>O sucesso combinado ou a falha com os erros de todos os resultados, na ordem dos argumentos.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="combine"/> é nulo.</exception>
        /// <exception cref="InvalidOperationException">Algum resultado não foi inicializado.</exception>
        public static Result<TResult> Combine<T1, T2, T3, T4, TResult>(Result<T1> r1, Result<T2> r2, Result<T3> r3, Result<T4> r4, Func<T1, T2, T3, T4, TResult> combine)
        {
            if (combine is null)
            {
                throw new ArgumentNullException(nameof(combine));
            }

            var errors = ErrorCollection.Merge(r1.ErrorsOrNull, r2.ErrorsOrNull, r3.ErrorsOrNull, r4.ErrorsOrNull);
            return errors is null ? Success(combine(r1.UncheckedValue, r2.UncheckedValue, r3.UncheckedValue, r4.UncheckedValue)) : new Result<TResult>(errors);
        }

        /// <summary>Combina 5 resultados: devolve o sucesso de <paramref name="combine"/> quando todos são sucesso, ou uma falha com todos os erros acumulados.</summary>
        /// <typeparam name="T1">Tipo do valor do primeiro resultado.</typeparam>
        /// <typeparam name="T2">Tipo do valor do segundo resultado.</typeparam>
        /// <typeparam name="T3">Tipo do valor do terceiro resultado.</typeparam>
        /// <typeparam name="T4">Tipo do valor do quarto resultado.</typeparam>
        /// <typeparam name="T5">Tipo do valor do quinto resultado.</typeparam>
        /// <typeparam name="TResult">Tipo do valor combinado.</typeparam>
        /// <param name="r1">Primeiro resultado.</param>
        /// <param name="r2">Segundo resultado.</param>
        /// <param name="r3">Terceiro resultado.</param>
        /// <param name="r4">Quarto resultado.</param>
        /// <param name="r5">Quinto resultado.</param>
        /// <param name="combine">Função que compõe os valores.</param>
        /// <returns>O sucesso combinado ou a falha com os erros de todos os resultados, na ordem dos argumentos.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="combine"/> é nulo.</exception>
        /// <exception cref="InvalidOperationException">Algum resultado não foi inicializado.</exception>
        public static Result<TResult> Combine<T1, T2, T3, T4, T5, TResult>(Result<T1> r1, Result<T2> r2, Result<T3> r3, Result<T4> r4, Result<T5> r5, Func<T1, T2, T3, T4, T5, TResult> combine)
        {
            if (combine is null)
            {
                throw new ArgumentNullException(nameof(combine));
            }

            var errors = ErrorCollection.Merge(r1.ErrorsOrNull, r2.ErrorsOrNull, r3.ErrorsOrNull, r4.ErrorsOrNull, r5.ErrorsOrNull);
            return errors is null ? Success(combine(r1.UncheckedValue, r2.UncheckedValue, r3.UncheckedValue, r4.UncheckedValue, r5.UncheckedValue)) : new Result<TResult>(errors);
        }

        /// <summary>Combina 6 resultados: devolve o sucesso de <paramref name="combine"/> quando todos são sucesso, ou uma falha com todos os erros acumulados.</summary>
        /// <typeparam name="T1">Tipo do valor do primeiro resultado.</typeparam>
        /// <typeparam name="T2">Tipo do valor do segundo resultado.</typeparam>
        /// <typeparam name="T3">Tipo do valor do terceiro resultado.</typeparam>
        /// <typeparam name="T4">Tipo do valor do quarto resultado.</typeparam>
        /// <typeparam name="T5">Tipo do valor do quinto resultado.</typeparam>
        /// <typeparam name="T6">Tipo do valor do sexto resultado.</typeparam>
        /// <typeparam name="TResult">Tipo do valor combinado.</typeparam>
        /// <param name="r1">Primeiro resultado.</param>
        /// <param name="r2">Segundo resultado.</param>
        /// <param name="r3">Terceiro resultado.</param>
        /// <param name="r4">Quarto resultado.</param>
        /// <param name="r5">Quinto resultado.</param>
        /// <param name="r6">Sexto resultado.</param>
        /// <param name="combine">Função que compõe os valores.</param>
        /// <returns>O sucesso combinado ou a falha com os erros de todos os resultados, na ordem dos argumentos.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="combine"/> é nulo.</exception>
        /// <exception cref="InvalidOperationException">Algum resultado não foi inicializado.</exception>
        public static Result<TResult> Combine<T1, T2, T3, T4, T5, T6, TResult>(Result<T1> r1, Result<T2> r2, Result<T3> r3, Result<T4> r4, Result<T5> r5, Result<T6> r6, Func<T1, T2, T3, T4, T5, T6, TResult> combine)
        {
            if (combine is null)
            {
                throw new ArgumentNullException(nameof(combine));
            }

            var errors = ErrorCollection.Merge(r1.ErrorsOrNull, r2.ErrorsOrNull, r3.ErrorsOrNull, r4.ErrorsOrNull, r5.ErrorsOrNull, r6.ErrorsOrNull);
            return errors is null ? Success(combine(r1.UncheckedValue, r2.UncheckedValue, r3.UncheckedValue, r4.UncheckedValue, r5.UncheckedValue, r6.UncheckedValue)) : new Result<TResult>(errors);
        }

        /// <summary>Combina 7 resultados: devolve o sucesso de <paramref name="combine"/> quando todos são sucesso, ou uma falha com todos os erros acumulados.</summary>
        /// <typeparam name="T1">Tipo do valor do primeiro resultado.</typeparam>
        /// <typeparam name="T2">Tipo do valor do segundo resultado.</typeparam>
        /// <typeparam name="T3">Tipo do valor do terceiro resultado.</typeparam>
        /// <typeparam name="T4">Tipo do valor do quarto resultado.</typeparam>
        /// <typeparam name="T5">Tipo do valor do quinto resultado.</typeparam>
        /// <typeparam name="T6">Tipo do valor do sexto resultado.</typeparam>
        /// <typeparam name="T7">Tipo do valor do sétimo resultado.</typeparam>
        /// <typeparam name="TResult">Tipo do valor combinado.</typeparam>
        /// <param name="r1">Primeiro resultado.</param>
        /// <param name="r2">Segundo resultado.</param>
        /// <param name="r3">Terceiro resultado.</param>
        /// <param name="r4">Quarto resultado.</param>
        /// <param name="r5">Quinto resultado.</param>
        /// <param name="r6">Sexto resultado.</param>
        /// <param name="r7">Sétimo resultado.</param>
        /// <param name="combine">Função que compõe os valores.</param>
        /// <returns>O sucesso combinado ou a falha com os erros de todos os resultados, na ordem dos argumentos.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="combine"/> é nulo.</exception>
        /// <exception cref="InvalidOperationException">Algum resultado não foi inicializado.</exception>
        public static Result<TResult> Combine<T1, T2, T3, T4, T5, T6, T7, TResult>(Result<T1> r1, Result<T2> r2, Result<T3> r3, Result<T4> r4, Result<T5> r5, Result<T6> r6, Result<T7> r7, Func<T1, T2, T3, T4, T5, T6, T7, TResult> combine)
        {
            if (combine is null)
            {
                throw new ArgumentNullException(nameof(combine));
            }

            var errors = ErrorCollection.Merge(r1.ErrorsOrNull, r2.ErrorsOrNull, r3.ErrorsOrNull, r4.ErrorsOrNull, r5.ErrorsOrNull, r6.ErrorsOrNull, r7.ErrorsOrNull);
            return errors is null ? Success(combine(r1.UncheckedValue, r2.UncheckedValue, r3.UncheckedValue, r4.UncheckedValue, r5.UncheckedValue, r6.UncheckedValue, r7.UncheckedValue)) : new Result<TResult>(errors);
        }

        /// <summary>Combina 8 resultados: devolve o sucesso de <paramref name="combine"/> quando todos são sucesso, ou uma falha com todos os erros acumulados.</summary>
        /// <typeparam name="T1">Tipo do valor do primeiro resultado.</typeparam>
        /// <typeparam name="T2">Tipo do valor do segundo resultado.</typeparam>
        /// <typeparam name="T3">Tipo do valor do terceiro resultado.</typeparam>
        /// <typeparam name="T4">Tipo do valor do quarto resultado.</typeparam>
        /// <typeparam name="T5">Tipo do valor do quinto resultado.</typeparam>
        /// <typeparam name="T6">Tipo do valor do sexto resultado.</typeparam>
        /// <typeparam name="T7">Tipo do valor do sétimo resultado.</typeparam>
        /// <typeparam name="T8">Tipo do valor do oitavo resultado.</typeparam>
        /// <typeparam name="TResult">Tipo do valor combinado.</typeparam>
        /// <param name="r1">Primeiro resultado.</param>
        /// <param name="r2">Segundo resultado.</param>
        /// <param name="r3">Terceiro resultado.</param>
        /// <param name="r4">Quarto resultado.</param>
        /// <param name="r5">Quinto resultado.</param>
        /// <param name="r6">Sexto resultado.</param>
        /// <param name="r7">Sétimo resultado.</param>
        /// <param name="r8">Oitavo resultado.</param>
        /// <param name="combine">Função que compõe os valores.</param>
        /// <returns>O sucesso combinado ou a falha com os erros de todos os resultados, na ordem dos argumentos.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="combine"/> é nulo.</exception>
        /// <exception cref="InvalidOperationException">Algum resultado não foi inicializado.</exception>
        public static Result<TResult> Combine<T1, T2, T3, T4, T5, T6, T7, T8, TResult>(Result<T1> r1, Result<T2> r2, Result<T3> r3, Result<T4> r4, Result<T5> r5, Result<T6> r6, Result<T7> r7, Result<T8> r8, Func<T1, T2, T3, T4, T5, T6, T7, T8, TResult> combine)
        {
            if (combine is null)
            {
                throw new ArgumentNullException(nameof(combine));
            }

            var errors = ErrorCollection.Merge(r1.ErrorsOrNull, r2.ErrorsOrNull, r3.ErrorsOrNull, r4.ErrorsOrNull, r5.ErrorsOrNull, r6.ErrorsOrNull, r7.ErrorsOrNull, r8.ErrorsOrNull);
            return errors is null ? Success(combine(r1.UncheckedValue, r2.UncheckedValue, r3.UncheckedValue, r4.UncheckedValue, r5.UncheckedValue, r6.UncheckedValue, r7.UncheckedValue, r8.UncheckedValue)) : new Result<TResult>(errors);
        }
    }
}
