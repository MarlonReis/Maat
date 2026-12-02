using System;
using System.Text;
using MaatLib.Rules;
using MaatLib.Rules.Internal;
using MaatLib.Rules.Strings;

namespace MaatLib
{
    /// <summary>Regras de texto: tamanho em bytes, trechos, classes de caracteres, caixa, espaços e comparação sem acentos.</summary>
    /// <remarks>
    /// Toda comparação de texto é ordinal ou usa o <see cref="StringComparison"/> informado; nenhuma depende da cultura da thread.
    /// <para>Toda regra tem duas sobrecargas: mensagem opcional com marcadores (<c>{field}</c>, <c>{value}</c>, <c>{compare}</c>, <c>{min}</c>,
    /// <c>{max}</c>) e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são métodos de extensão
    /// tipados pelo campo: o compilador impede combinações erradas.</para>
    /// </remarks>
    public static class StringRules
    {
        /// <summary>Exige exatamente <paramref name="length"/> caracteres.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="length">Quantidade exigida, no marcador <c>{length}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.ExactLength"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.ExactLength"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> é negativo.</exception>
        /// <remarks>Mesmo comportamento de <c>Length(length)</c> do Core, com nome explícito. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(address).Field(x =&gt; x.ZipCode).ExactLength(8).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ExactLength<T>(this IRuleBuilder<T, string?> builder, int length, string? message = null, string? code = null)
            => Apply.NotNull(builder).Length(length, message, code);

        /// <summary>Exige exatamente <paramref name="length"/> caracteres.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="length">Quantidade exigida, no marcador <c>{length}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.ExactLength"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.ExactLength"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> é negativo.</exception>
        /// <remarks>Mesmo comportamento de <c>Length(length)</c> do Core, com nome explícito. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(address).Field(x =&gt; x.ZipCode).ExactLength(8).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ExactLength<T>(this IRuleBuilder<T, string?> builder, int length, Func<T, string> message, string? code = null)
            => Apply.NotNull(builder).Length(length, message, code);

        /// <summary>Exige no máximo <paramref name="max"/> bytes na codificação informada, para leiautes de largura fixa.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="max">Máximo de bytes, no marcador <c>{max}</c>.</param>
        /// <param name="encoding">Codificação do arquivo, como ISO-8859-1 ou UTF-8.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.ByteLength"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.ByteLength"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="encoding"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é negativo.</exception>
        /// <remarks>O tamanho atual, em bytes, fica no marcador <c>{length}</c>. Em UTF-8, letras acentuadas ocupam 2 bytes. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Name).ByteLength(60, Encoding.GetEncoding("ISO-8859-1")).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ByteLength<T>(this IRuleBuilder<T, string?> builder, int max, Encoding encoding, string? message = null, string? code = null)
            => Apply.Rule(builder, new ByteLengthRule<T>(max, encoding), message, code);

        /// <summary>Exige no máximo <paramref name="max"/> bytes na codificação informada, para leiautes de largura fixa.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="max">Máximo de bytes, no marcador <c>{max}</c>.</param>
        /// <param name="encoding">Codificação do arquivo, como ISO-8859-1 ou UTF-8.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.ByteLength"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.ByteLength"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="encoding"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é negativo.</exception>
        /// <remarks>O tamanho atual, em bytes, fica no marcador <c>{length}</c>. Em UTF-8, letras acentuadas ocupam 2 bytes. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Name).ByteLength(60, Encoding.GetEncoding("ISO-8859-1")).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ByteLength<T>(this IRuleBuilder<T, string?> builder, int max, Encoding encoding, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new ByteLengthRule<T>(max, encoding), message, code);

        /// <summary>Exige que o texto comece com <paramref name="text"/>, com a comparação informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="text">Trecho procurado, no marcador <c>{compare}</c>.</param>
        /// <param name="comparison">Comparação explícita, como <see cref="StringComparison.Ordinal"/> ou <see cref="StringComparison.OrdinalIgnoreCase"/>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.StartsWith"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.StartsWith"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="text"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Code).StartsWith("BR", StringComparison.Ordinal).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> StartsWith<T>(this IRuleBuilder<T, string?> builder, string text, StringComparison comparison, string? message = null, string? code = null)
            => Apply.Rule(builder, new StartsWithRule<T>(Guard.NotNull(text, nameof(text)), comparison), message, code);

        /// <summary>Exige que o texto comece com <paramref name="text"/>, com a comparação informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="text">Trecho procurado, no marcador <c>{compare}</c>.</param>
        /// <param name="comparison">Comparação explícita, como <see cref="StringComparison.Ordinal"/> ou <see cref="StringComparison.OrdinalIgnoreCase"/>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.StartsWith"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.StartsWith"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="text"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Code).StartsWith("BR", StringComparison.Ordinal).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> StartsWith<T>(this IRuleBuilder<T, string?> builder, string text, StringComparison comparison, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new StartsWithRule<T>(Guard.NotNull(text, nameof(text)), comparison), message, code);

        /// <summary>Exige que o texto termine com <paramref name="text"/>, com a comparação informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="text">Trecho procurado, no marcador <c>{compare}</c>.</param>
        /// <param name="comparison">Comparação explícita, como <see cref="StringComparison.Ordinal"/> ou <see cref="StringComparison.OrdinalIgnoreCase"/>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.EndsWith"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.EndsWith"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="text"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Code).EndsWith("BR", StringComparison.Ordinal).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> EndsWith<T>(this IRuleBuilder<T, string?> builder, string text, StringComparison comparison, string? message = null, string? code = null)
            => Apply.Rule(builder, new EndsWithRule<T>(Guard.NotNull(text, nameof(text)), comparison), message, code);

        /// <summary>Exige que o texto termine com <paramref name="text"/>, com a comparação informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="text">Trecho procurado, no marcador <c>{compare}</c>.</param>
        /// <param name="comparison">Comparação explícita, como <see cref="StringComparison.Ordinal"/> ou <see cref="StringComparison.OrdinalIgnoreCase"/>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.EndsWith"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.EndsWith"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="text"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Code).EndsWith("BR", StringComparison.Ordinal).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> EndsWith<T>(this IRuleBuilder<T, string?> builder, string text, StringComparison comparison, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new EndsWithRule<T>(Guard.NotNull(text, nameof(text)), comparison), message, code);

        /// <summary>Exige que o texto contenha <paramref name="text"/>, com a comparação informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="text">Trecho procurado, no marcador <c>{compare}</c>.</param>
        /// <param name="comparison">Comparação explícita, como <see cref="StringComparison.Ordinal"/> ou <see cref="StringComparison.OrdinalIgnoreCase"/>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.Contains"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.Contains"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="text"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Code).Contains("BR", StringComparison.Ordinal).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Contains<T>(this IRuleBuilder<T, string?> builder, string text, StringComparison comparison, string? message = null, string? code = null)
            => Apply.Rule(builder, new ContainsRule<T>(Guard.NotNull(text, nameof(text)), comparison), message, code);

        /// <summary>Exige que o texto contenha <paramref name="text"/>, com a comparação informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="text">Trecho procurado, no marcador <c>{compare}</c>.</param>
        /// <param name="comparison">Comparação explícita, como <see cref="StringComparison.Ordinal"/> ou <see cref="StringComparison.OrdinalIgnoreCase"/>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.Contains"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.Contains"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="text"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Code).Contains("BR", StringComparison.Ordinal).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Contains<T>(this IRuleBuilder<T, string?> builder, string text, StringComparison comparison, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new ContainsRule<T>(Guard.NotNull(text, nameof(text)), comparison), message, code);

        /// <summary>Exige que o texto não contenha <paramref name="text"/>, com a comparação informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="text">Trecho procurado, no marcador <c>{compare}</c>.</param>
        /// <param name="comparison">Comparação explícita, como <see cref="StringComparison.Ordinal"/> ou <see cref="StringComparison.OrdinalIgnoreCase"/>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.NotContains"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.NotContains"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="text"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Code).NotContains("BR", StringComparison.Ordinal).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NotContains<T>(this IRuleBuilder<T, string?> builder, string text, StringComparison comparison, string? message = null, string? code = null)
            => Apply.Rule(builder, new NotContainsRule<T>(Guard.NotNull(text, nameof(text)), comparison), message, code);

        /// <summary>Exige que o texto não contenha <paramref name="text"/>, com a comparação informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="text">Trecho procurado, no marcador <c>{compare}</c>.</param>
        /// <param name="comparison">Comparação explícita, como <see cref="StringComparison.Ordinal"/> ou <see cref="StringComparison.OrdinalIgnoreCase"/>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.NotContains"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.NotContains"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="text"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Code).NotContains("BR", StringComparison.Ordinal).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NotContains<T>(this IRuleBuilder<T, string?> builder, string text, StringComparison comparison, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new NotContainsRule<T>(Guard.NotNull(text, nameof(text)), comparison), message, code);

        /// <summary>Exige apenas dígitos de 0 a 9.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.Digits"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.Digits"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Texto vazio é válido. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.Phone).Digits().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Digits<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, DigitsRule<T>.Instance, message, code);

        /// <summary>Exige apenas dígitos de 0 a 9.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.Digits"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.Digits"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Texto vazio é válido. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.Phone).Digits().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Digits<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, DigitsRule<T>.Instance, message, code);

        /// <summary>Exige apenas letras, inclusive acentuadas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.Letters"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.Letters"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Texto vazio é válido. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.FirstName).Letters().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Letters<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LettersRule<T>.Instance, message, code);

        /// <summary>Exige apenas letras, inclusive acentuadas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.Letters"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.Letters"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Texto vazio é válido. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.FirstName).Letters().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Letters<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LettersRule<T>.Instance, message, code);

        /// <summary>Exige apenas letras (inclusive acentuadas) e dígitos de 0 a 9.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.Alphanumeric"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.Alphanumeric"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Texto vazio é válido. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.Code).Alphanumeric().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Alphanumeric<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, AlphanumericRule<T>.Instance, message, code);

        /// <summary>Exige apenas letras (inclusive acentuadas) e dígitos de 0 a 9.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.Alphanumeric"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.Alphanumeric"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Texto vazio é válido. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.Code).Alphanumeric().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Alphanumeric<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, AlphanumericRule<T>.Instance, message, code);

        /// <summary>Exige apenas caracteres ASCII (U+0000 a U+007F).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.Ascii"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.Ascii"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.FileName).Ascii().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Ascii<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, AsciiRule<T>.Instance, message, code);

        /// <summary>Exige apenas caracteres ASCII (U+0000 a U+007F).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.Ascii"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.Ascii"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.FileName).Ascii().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Ascii<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, AsciiRule<T>.Instance, message, code);

        /// <summary>Exige texto sem acentos nem outros sinais diacríticos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.NoAccents"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.NoAccents"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.Name).NoAccents().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NoAccents<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, NoAccentsRule<T>.Instance, message, code);

        /// <summary>Exige texto sem acentos nem outros sinais diacríticos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.NoAccents"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.NoAccents"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.Name).NoAccents().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NoAccents<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, NoAccentsRule<T>.Instance, message, code);

        /// <summary>Exige texto sem letras minúsculas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.UpperCase"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.UpperCase"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.State).UpperCase().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> UpperCase<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, UpperCaseRule<T>.Instance, message, code);

        /// <summary>Exige texto sem letras minúsculas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.UpperCase"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.UpperCase"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.State).UpperCase().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> UpperCase<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, UpperCaseRule<T>.Instance, message, code);

        /// <summary>Exige texto sem letras maiúsculas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.LowerCase"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.LowerCase"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.Login).LowerCase().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> LowerCase<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LowerCaseRule<T>.Instance, message, code);

        /// <summary>Exige texto sem letras maiúsculas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.LowerCase"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.LowerCase"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.Login).LowerCase().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> LowerCase<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LowerCaseRule<T>.Instance, message, code);

        /// <summary>Exige texto sem espaços no início e no fim.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.Trimmed"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.Trimmed"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.Name).Trimmed().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Trimmed<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TrimmedRule<T>.Instance, message, code);

        /// <summary>Exige texto sem espaços no início e no fim.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.Trimmed"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.Trimmed"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.Name).Trimmed().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Trimmed<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TrimmedRule<T>.Instance, message, code);

        /// <summary>Exige texto sem caracteres de controle (categoria Unicode Cc), como tabulação e quebra de linha.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.NoControlChars"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.NoControlChars"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.Name).NoControlChars().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NoControlChars<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, NoControlCharsRule<T>.Instance, message, code);

        /// <summary>Exige texto sem caracteres de controle (categoria Unicode Cc), como tabulação e quebra de linha.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.NoControlChars"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.NoControlChars"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(customer).Field(x =&gt; x.Name).NoControlChars().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NoControlChars<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, NoControlCharsRule<T>.Instance, message, code);

        /// <summary>Exige que todos os caracteres pertençam ao conjunto <paramref name="allowed"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="allowed">Caracteres permitidos, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.AllowedChars"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.AllowedChars"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="allowed"/> é nulo.</exception>
        /// <remarks>A comparação é ordinal, caractere a caractere. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Code).AllowedChars("ABCDEF0123456789").Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> AllowedChars<T>(this IRuleBuilder<T, string?> builder, string allowed, string? message = null, string? code = null)
            => Apply.Rule(builder, new AllowedCharsRule<T>(allowed), message, code);

        /// <summary>Exige que todos os caracteres pertençam ao conjunto <paramref name="allowed"/>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="allowed">Caracteres permitidos, no marcador <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.AllowedChars"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.AllowedChars"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="allowed"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>A comparação é ordinal, caractere a caractere. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(line).Field(x =&gt; x.Code).AllowedChars("ABCDEF0123456789").Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> AllowedChars<T>(this IRuleBuilder<T, string?> builder, string allowed, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new AllowedCharsRule<T>(allowed), message, code);

        /// <summary>Exige texto igual a <paramref name="value"/>, sem diferenciar maiúsculas e acentos, para comparar nomes e razões sociais.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Texto esperado, no marcador <c>{compare}</c>. Nulo desliga a comparação.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.EqualIgnoringCaseAndAccents"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.EqualIgnoringCaseAndAccents"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.CompanyName).EqualIgnoringCaseAndAccents("ACAO LTDA").Validate(); // "Ação Ltda" passa
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> EqualIgnoringCaseAndAccents<T>(this IRuleBuilder<T, string?> builder, string? value, string? message = null, string? code = null)
            => Apply.Rule(builder, new EqualIgnoringCaseAndAccentsRule<T>(_ => value), message, code);

        /// <summary>Exige texto igual a <paramref name="value"/>, sem diferenciar maiúsculas e acentos, para comparar nomes e razões sociais.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="value">Texto esperado, no marcador <c>{compare}</c>. Nulo desliga a comparação.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.EqualIgnoringCaseAndAccents"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.EqualIgnoringCaseAndAccents"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.CompanyName).EqualIgnoringCaseAndAccents("ACAO LTDA").Validate(); // "Ação Ltda" passa
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> EqualIgnoringCaseAndAccents<T>(this IRuleBuilder<T, string?> builder, string? value, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new EqualIgnoringCaseAndAccentsRule<T>(_ => value), message, code);

        /// <summary>Exige texto igual ao de outro campo, sem diferenciar maiúsculas e acentos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o texto esperado, como <c>x =&gt; x.RegisteredName</c>. Valor nulo desliga a comparação.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.EqualIgnoringCaseAndAccents"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.EqualIgnoringCaseAndAccents"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="other"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.CompanyName).EqualIgnoringCaseAndAccents(x =&gt; x.RegisteredName).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> EqualIgnoringCaseAndAccents<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> other, string? message = null, string? code = null)
            => Apply.Rule(builder, new EqualIgnoringCaseAndAccentsRule<T>(other), message, code);

        /// <summary>Exige texto igual ao de outro campo, sem diferenciar maiúsculas e acentos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="other">Função que lê o texto esperado, como <c>x =&gt; x.RegisteredName</c>. Valor nulo desliga a comparação.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="StringErrorCodes.EqualIgnoringCaseAndAccents"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="StringErrorCodes.EqualIgnoringCaseAndAccents"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="other"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(invoice).Field(x =&gt; x.CompanyName).EqualIgnoringCaseAndAccents(x =&gt; x.RegisteredName).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> EqualIgnoringCaseAndAccents<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> other, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new EqualIgnoringCaseAndAccentsRule<T>(other), message, code);
    }
}
