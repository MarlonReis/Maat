using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using MaatLib.Rules;
using MaatLib.Rules.Formats;
using MaatLib.Rules.Internal;

namespace MaatLib
{
    /// <summary>Regras de padrões e formatos: expressão regular com tempo limite, URL, GUID, IP, CIDR, hexadecimal, Base64, telefone E.164, slug, cor, MAC, SemVer e XML.</summary>
    /// <remarks>
    /// As expressões regulares internas são compiladas uma vez, com tempo limite e <see cref="RegexOptions.CultureInvariant"/>. O e-mail fica no Core (<c>Email</c>).
    /// <para>Toda regra tem duas sobrecargas: mensagem opcional com marcadores (<c>{field}</c>, <c>{value}</c>, <c>{compare}</c>, <c>{min}</c>,
    /// <c>{max}</c>) e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são métodos de extensão
    /// tipados pelo campo: o compilador impede combinações erradas.</para>
    /// </remarks>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1720:Identifier contains type name", Justification = "Guid() é o nome da regra na convenção da Maat.")]
    public static class FormatRules
    {
        /// <summary>Exige texto que corresponda à expressão regular informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="regex">Expressão já construída, com tempo limite e de preferência em um campo <c>static readonly</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Matches"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.Matches"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="regex"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="regex"/> não tem tempo limite (<see cref="Regex.InfiniteMatchTimeout"/>).</exception>
        /// <remarks>Amplia <c>Matches(pattern)</c> do Core, permitindo reaproveitar a mesma <see cref="Regex"/> (cache). O tempo limite é obrigatório e estourá-lo conta como não correspondência, protegendo contra ReDoS. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// private static readonly Regex Code = new Regex("^[A-Z]{3}$", RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));
        /// Maat.For(item).Field(x =&gt; x.Code).Matches(Code).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Matches<T>(this IRuleBuilder<T, string?> builder, Regex regex, string? message = null, string? code = null)
            => Apply.Rule(builder, new TimedRegexRule<T>(Guard.NotNull(regex, nameof(regex))), message, code);

        /// <summary>Exige texto que corresponda à expressão regular informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="regex">Expressão já construída, com tempo limite e de preferência em um campo <c>static readonly</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Matches"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CoreErrorCodes.Matches"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="regex"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="regex"/> não tem tempo limite (<see cref="Regex.InfiniteMatchTimeout"/>).</exception>
        /// <remarks>Amplia <c>Matches(pattern)</c> do Core, permitindo reaproveitar a mesma <see cref="Regex"/> (cache). O tempo limite é obrigatório e estourá-lo conta como não correspondência, protegendo contra ReDoS. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// private static readonly Regex Code = new Regex("^[A-Z]{3}$", RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));
        /// Maat.For(item).Field(x =&gt; x.Code).Matches(Code).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Matches<T>(this IRuleBuilder<T, string?> builder, Regex regex, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new TimedRegexRule<T>(Guard.NotNull(regex, nameof(regex))), message, code);

        /// <summary>Exige URL absoluta com esquema <c>http</c> ou <c>https</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.Url"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.Url"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Usa <see cref="Uri.TryCreate(string, UriKind, out Uri)"/> da BCL. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Website).Url().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Url<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, new UrlRule<T>(UrlSchemes.Web), message, code);

        /// <summary>Exige URL absoluta com esquema <c>http</c> ou <c>https</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.Url"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.Url"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Usa <see cref="Uri.TryCreate(string, UriKind, out Uri)"/> da BCL. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Website).Url().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Url<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new UrlRule<T>(UrlSchemes.Web), message, code);

        /// <summary>Exige URL absoluta com um dos esquemas informados.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="schemes">Esquemas aceitos, ao menos um, como <c>https</c> ou <c>ftp</c>; vão para <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.Url"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.Url"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="schemes"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="schemes"/> está vazio ou tem item nulo.</exception>
        /// <remarks>Usa <see cref="Uri.TryCreate(string, UriKind, out Uri)"/> da BCL; o esquema é comparado sem diferenciar maiúsculas. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Webhook).Url(new[] { "https" }).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Url<T>(this IRuleBuilder<T, string?> builder, IEnumerable<string> schemes, string? message = null, string? code = null)
            => Apply.Rule(builder, new UrlRule<T>(schemes), message, code);

        /// <summary>Exige URL absoluta com um dos esquemas informados.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="schemes">Esquemas aceitos, ao menos um, como <c>https</c> ou <c>ftp</c>; vão para <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.Url"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.Url"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="schemes"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="schemes"/> está vazio ou tem item nulo.</exception>
        /// <remarks>Usa <see cref="Uri.TryCreate(string, UriKind, out Uri)"/> da BCL; o esquema é comparado sem diferenciar maiúsculas. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Webhook).Url(new[] { "https" }).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Url<T>(this IRuleBuilder<T, string?> builder, IEnumerable<string> schemes, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new UrlRule<T>(schemes), message, code);

        /// <summary>Exige GUID em qualquer um dos formatos <c>N</c>, <c>D</c>, <c>B</c> e <c>P</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.IsGuid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.IsGuid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(request).Field(x =&gt; x.CorrelationId).Guid().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Guid<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, new GuidRule<T>(GuidFormats.All), message, code);

        /// <summary>Exige GUID em qualquer um dos formatos <c>N</c>, <c>D</c>, <c>B</c> e <c>P</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.IsGuid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.IsGuid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(request).Field(x =&gt; x.CorrelationId).Guid().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Guid<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new GuidRule<T>(GuidFormats.All), message, code);

        /// <summary>Exige GUID em um dos formatos informados.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="formats">Formatos aceitos, combináveis com <c>|</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.IsGuid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.IsGuid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="formats"/> não tem nenhum formato.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(request).Field(x =&gt; x.CorrelationId).Guid(GuidFormats.D).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Guid<T>(this IRuleBuilder<T, string?> builder, GuidFormats formats, string? message = null, string? code = null)
            => Apply.Rule(builder, new GuidRule<T>(formats), message, code);

        /// <summary>Exige GUID em um dos formatos informados.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="formats">Formatos aceitos, combináveis com <c>|</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.IsGuid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.IsGuid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="formats"/> não tem nenhum formato.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(request).Field(x =&gt; x.CorrelationId).Guid(GuidFormats.D).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Guid<T>(this IRuleBuilder<T, string?> builder, GuidFormats formats, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new GuidRule<T>(formats), message, code);

        /// <summary>Exige endereço IPv4 ou IPv6.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.IpAddress"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.IpAddress"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).IpAddress().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IpAddress<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, new IpAddressRule<T>(IpFamily.Any), message, code);

        /// <summary>Exige endereço IPv4 ou IPv6.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.IpAddress"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.IpAddress"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).IpAddress().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IpAddress<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new IpAddressRule<T>(IpFamily.Any), message, code);

        /// <summary>Exige endereço IPv4 com quatro octetos decimais de 0 a 255, sem zeros à esquerda.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.IpV4"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.IpV4"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).IpV4().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IpV4<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, new IpAddressRule<T>(IpFamily.V4), message, code);

        /// <summary>Exige endereço IPv4 com quatro octetos decimais de 0 a 255, sem zeros à esquerda.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.IpV4"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.IpV4"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).IpV4().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IpV4<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new IpAddressRule<T>(IpFamily.V4), message, code);

        /// <summary>Exige endereço IPv6 (RFC 4291).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.IpV6"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.IpV6"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).IpV6().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IpV6<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, new IpAddressRule<T>(IpFamily.V6), message, code);

        /// <summary>Exige endereço IPv6 (RFC 4291).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.IpV6"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.IpV6"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).IpV6().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IpV6<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new IpAddressRule<T>(IpFamily.V6), message, code);

        /// <summary>Exige faixa CIDR: IPv4 com prefixo de 0 a 32 ou IPv6 com prefixo de 0 a 128.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.Cidr"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.Cidr"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).Cidr().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cidr<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, CidrRule<T>.Instance, message, code);

        /// <summary>Exige faixa CIDR: IPv4 com prefixo de 0 a 32 ou IPv6 com prefixo de 0 a 128.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.Cidr"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.Cidr"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).Cidr().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cidr<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, CidrRule<T>.Instance, message, code);

        /// <summary>Exige apenas dígitos hexadecimais (0-9, a-f, A-F).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.Hex"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.Hex"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Texto vazio é válido. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).Hex().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Hex<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, HexRule<T>.Instance, message, code);

        /// <summary>Exige apenas dígitos hexadecimais (0-9, a-f, A-F).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.Hex"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.Hex"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Texto vazio é válido. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).Hex().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Hex<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, HexRule<T>.Instance, message, code);

        /// <summary>Exige Base64 (RFC 4648, seção 4), com preenchimento <c>=</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.Base64"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.Base64"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).Base64().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Base64<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, Base64Rule<T>.Standard, message, code);

        /// <summary>Exige Base64 (RFC 4648, seção 4), com preenchimento <c>=</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.Base64"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.Base64"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).Base64().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Base64<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, Base64Rule<T>.Standard, message, code);

        /// <summary>Exige Base64Url (RFC 4648, seção 5), com preenchimento opcional.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.Base64Url"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.Base64Url"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).Base64Url().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Base64Url<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, Base64Rule<T>.Url, message, code);

        /// <summary>Exige Base64Url (RFC 4648, seção 5), com preenchimento opcional.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.Base64Url"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.Base64Url"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).Base64Url().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Base64Url<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, Base64Rule<T>.Url, message, code);

        /// <summary>Exige telefone no formato E.164 da UIT: <c>+</c>, código do país e até 15 dígitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.PhoneE164"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.PhoneE164"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Recomendação UIT-T E.164. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).PhoneE164().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> PhoneE164<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, PhoneE164Rule<T>.Instance, message, code);

        /// <summary>Exige telefone no formato E.164 da UIT: <c>+</c>, código do país e até 15 dígitos.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.PhoneE164"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.PhoneE164"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Recomendação UIT-T E.164. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).PhoneE164().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> PhoneE164<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, PhoneE164Rule<T>.Instance, message, code);

        /// <summary>Exige slug: palavras com letras minúsculas ASCII e dígitos, separadas por um hífen, como <c>nota-fiscal-2025</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.Slug"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.Slug"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).Slug().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Slug<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, SlugRule<T>.Instance, message, code);

        /// <summary>Exige slug: palavras com letras minúsculas ASCII e dígitos, separadas por um hífen, como <c>nota-fiscal-2025</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.Slug"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.Slug"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).Slug().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Slug<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, SlugRule<T>.Instance, message, code);

        /// <summary>Exige cor hexadecimal <c>#RGB</c> ou <c>#RRGGBB</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.HexColor"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.HexColor"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).HexColor().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> HexColor<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, HexColorRule<T>.Instance, message, code);

        /// <summary>Exige cor hexadecimal <c>#RGB</c> ou <c>#RRGGBB</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.HexColor"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.HexColor"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).HexColor().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> HexColor<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, HexColorRule<T>.Instance, message, code);

        /// <summary>Exige endereço MAC com seis pares hexadecimais separados por <c>:</c> ou <c>-</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.MacAddress"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.MacAddress"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).MacAddress().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MacAddress<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, MacAddressRule<T>.Instance, message, code);

        /// <summary>Exige endereço MAC com seis pares hexadecimais separados por <c>:</c> ou <c>-</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.MacAddress"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.MacAddress"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).MacAddress().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MacAddress<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, MacAddressRule<T>.Instance, message, code);

        /// <summary>Exige versão semântica 2.0.0, como <c>1.2.3-rc.1+build.5</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.SemVer"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.SemVer"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Usa a expressão oficial de semver.org, com tempo limite. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).SemVer().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> SemVer<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, SemVerRule<T>.Instance, message, code);

        /// <summary>Exige versão semântica 2.0.0, como <c>1.2.3-rc.1+build.5</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.SemVer"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.SemVer"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Usa a expressão oficial de semver.org, com tempo limite. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).SemVer().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> SemVer<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, SemVerRule<T>.Instance, message, code);

        /// <summary>Exige XML bem formado, lido com <c>XmlReader</c> seguro: DTD proibido e sem resolver entidades externas (XXE).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.WellFormedXml"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.WellFormedXml"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).WellFormedXml().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> WellFormedXml<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, WellFormedXmlRule<T>.Instance, message, code);

        /// <summary>Exige XML bem formado, lido com <c>XmlReader</c> seguro: DTD proibido e sem resolver entidades externas (XXE).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="FormatErrorCodes.WellFormedXml"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="FormatErrorCodes.WellFormedXml"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(device).Field(x =&gt; x.Value).WellFormedXml().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> WellFormedXml<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, WellFormedXmlRule<T>.Instance, message, code);
    }
}
