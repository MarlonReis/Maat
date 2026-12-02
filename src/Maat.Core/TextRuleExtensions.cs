using System;
using MaatLib.Rules;

namespace MaatLib
{
    /// <summary>Regras de texto: número, tamanho, e-mail e expressão regular.</summary>
    /// <remarks>
    /// Toda regra aceita a mensagem como parâmetro opcional, com os marcadores <c>{field}</c>, <c>{value}</c>, <c>{compare}</c>,
    /// <c>{min}</c> e <c>{max}</c>, ou uma função que monta a mensagem a partir do objeto, e um código opcional que substitui o padrão.
    /// </remarks>
    public static class TextRuleExtensions
    {
        /// <summary>Exige texto numérico: sinal opcional, dígitos de 0 a 9 e parte decimal opcional com ponto, como <c>-12.50</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Number"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Independe da cultura: o separador decimal é sempre o ponto, sem separador de milhar. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> IsNumber<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule<T, string?>(builder, IsNumberRule<T>.Instance, message, code);

        /// <summary>Exige texto numérico: sinal opcional, dígitos de 0 a 9 e parte decimal opcional com ponto, como <c>-12.50</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Number"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Independe da cultura: o separador decimal é sempre o ponto, sem separador de milhar. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> IsNumber<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule<T, string?>(builder, IsNumberRule<T>.Instance, message, code);

        /// <summary>Exige quantidade de caracteres entre <paramref name="min"/> e <paramref name="max"/>, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Mínimo de caracteres, no marcador <c>{min}</c>.</param>
        /// <param name="max">Máximo de caracteres, no marcador <c>{max}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Length"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="min"/> é negativo ou <paramref name="max"/> é menor que <paramref name="min"/>.</exception>
        /// <remarks>O tamanho atual fica no marcador <c>{length}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> Length<T>(this IRuleBuilder<T, string?> builder, int min, int max, string? message = null, string? code = null)
            => Apply.Rule<T, string?>(builder, new LengthRule<T>(min, max), message, code);

        /// <summary>Exige quantidade de caracteres entre <paramref name="min"/> e <paramref name="max"/>, inclusive.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Mínimo de caracteres, no marcador <c>{min}</c>.</param>
        /// <param name="max">Máximo de caracteres, no marcador <c>{max}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Length"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="min"/> é negativo ou <paramref name="max"/> é menor que <paramref name="min"/>.</exception>
        /// <remarks>O tamanho atual fica no marcador <c>{length}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> Length<T>(this IRuleBuilder<T, string?> builder, int min, int max, Func<T, string> message, string? code = null)
            => Apply.Rule<T, string?>(builder, new LengthRule<T>(min, max), message, code);

        /// <summary>Exige exatamente <paramref name="length"/> caracteres.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="length">Quantidade exigida, no marcador <c>{length}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.ExactLength"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException">O tamanho é negativo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> Length<T>(this IRuleBuilder<T, string?> builder, int length, string? message = null, string? code = null)
            => Apply.Rule<T, string?>(builder, new ExactLengthRule<T>(length), message, code);

        /// <summary>Exige exatamente <paramref name="length"/> caracteres.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="length">Quantidade exigida, no marcador <c>{length}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.ExactLength"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException">O tamanho é negativo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> Length<T>(this IRuleBuilder<T, string?> builder, int length, Func<T, string> message, string? code = null)
            => Apply.Rule<T, string?>(builder, new ExactLengthRule<T>(length), message, code);

        /// <summary>Exige ao menos <paramref name="min"/> caracteres.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Mínimo de caracteres, no marcador <c>{min}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.MinLength"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException">O tamanho é negativo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> MinLength<T>(this IRuleBuilder<T, string?> builder, int min, string? message = null, string? code = null)
            => Apply.Rule<T, string?>(builder, new MinLengthRule<T>(min), message, code);

        /// <summary>Exige ao menos <paramref name="min"/> caracteres.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="min">Mínimo de caracteres, no marcador <c>{min}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.MinLength"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException">O tamanho é negativo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> MinLength<T>(this IRuleBuilder<T, string?> builder, int min, Func<T, string> message, string? code = null)
            => Apply.Rule<T, string?>(builder, new MinLengthRule<T>(min), message, code);

        /// <summary>Exige no máximo <paramref name="max"/> caracteres.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="max">Máximo de caracteres, no marcador <c>{max}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.MaxLength"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException">O tamanho é negativo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> MaxLength<T>(this IRuleBuilder<T, string?> builder, int max, string? message = null, string? code = null)
            => Apply.Rule<T, string?>(builder, new MaxLengthRule<T>(max), message, code);

        /// <summary>Exige no máximo <paramref name="max"/> caracteres.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="max">Máximo de caracteres, no marcador <c>{max}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.MaxLength"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException">O tamanho é negativo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> MaxLength<T>(this IRuleBuilder<T, string?> builder, int max, Func<T, string> message, string? code = null)
            => Apply.Rule<T, string?>(builder, new MaxLengthRule<T>(max), message, code);

        /// <summary>Exige e-mail com formato válido: parte local, arroba e domínio com ao menos um ponto, sem espaços.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Email"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Verifica só o formato (RFC 5321, de forma simplificada: até 254 caracteres, parte local até 64 e domínio com ponto), não a existência da caixa postal. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> Email<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule<T, string?>(builder, EmailRule<T>.Instance, message, code);

        /// <summary>Exige e-mail com formato válido: parte local, arroba e domínio com ao menos um ponto, sem espaços.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Email"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Verifica só o formato (RFC 5321, de forma simplificada: até 254 caracteres, parte local até 64 e domínio com ponto), não a existência da caixa postal. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> Email<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule<T, string?>(builder, EmailRule<T>.Instance, message, code);

        /// <summary>Exige texto que corresponda à expressão regular.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="pattern">Expressão regular .NET, avaliada com tempo limite de 1 segundo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Matches"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="pattern"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> Matches<T>(this IRuleBuilder<T, string?> builder, string pattern, string? message = null, string? code = null)
            => Apply.Rule<T, string?>(builder, new MatchesRule<T>(pattern), message, code);

        /// <summary>Exige texto que corresponda à expressão regular.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="pattern">Expressão regular .NET, avaliada com tempo limite de 1 segundo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Matches"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo ou <paramref name="pattern"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> Matches<T>(this IRuleBuilder<T, string?> builder, string pattern, Func<T, string> message, string? code = null)
            => Apply.Rule<T, string?>(builder, new MatchesRule<T>(pattern), message, code);
    }
}
