using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using System.Xml;
using MaatLib.Fluent;
using MaatLib.Rules.Internal;
using MaatLib.Rules.Strings;

namespace MaatLib.Rules.Formats
{
    /// <summary>Base das regras de formato sem argumentos: o texto é válido quando <see cref="Accepts"/> o aceita.</summary>
    internal abstract class FormatRule<T> : Rule<T, string?>
    {
        protected override bool IsValid(T instance, string? value) => Accepts(value!);

        protected abstract bool Accepts(string value);
    }

    /// <summary>Exige correspondência com uma <see cref="Regex"/> que tem tempo limite. Estourar o tempo conta como não correspondência.</summary>
    internal sealed class TimedRegexRule<T> : FormatRule<T>
    {
        private readonly Regex regex;

        internal TimedRegexRule(Regex regex)
        {
            this.regex = Guard.NotNull(regex, nameof(regex));
            if (regex.MatchTimeout == Regex.InfiniteMatchTimeout)
            {
                throw new ArgumentException(RuleMessages.RegexWithoutTimeout, nameof(regex));
            }
        }

        public override string Code => CoreErrorCodes.Matches;

        public override string DefaultMessage => RuleMessages.CoreMatches;

        protected override bool Accepts(string value) => Patterns.IsMatch(regex, value);
    }

    /// <summary>Exige URL absoluta com um dos esquemas permitidos, pelo <see cref="Uri"/> da BCL.</summary>
    internal sealed class UrlRule<T> : FormatRule<T>
    {
        private readonly string[] schemes;

        internal UrlRule(IEnumerable<string> schemes) => this.schemes = Lists.NotEmpty(schemes, nameof(schemes));

        public override string Code => FormatErrorCodes.Url;

        public override string DefaultMessage => RuleMessages.FormatUrl;

        protected override bool Accepts(string value)
        {
            if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
            {
                return false;
            }

            foreach (var scheme in schemes)
            {
                if (string.Equals(uri.Scheme, scheme, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        protected override RuleOutcome Describe(T instance, string? value) => RuleOutcome.Invalid().WithArgument("compare", string.Join(", ", schemes));
    }

    /// <summary>Exige GUID em um dos formatos aceitos (<c>N</c>, <c>D</c>, <c>B</c> ou <c>P</c>).</summary>
    internal sealed class GuidRule<T> : FormatRule<T>
    {
        private readonly string[] formats;

        internal GuidRule(GuidFormats formats)
        {
            var list = new List<string>();
            foreach (var flag in new[] { GuidFormats.N, GuidFormats.D, GuidFormats.B, GuidFormats.P })
            {
                if ((formats & flag) == flag)
                {
                    list.Add(flag.ToString());
                }
            }

            if (list.Count == 0)
            {
                throw new ArgumentException(RuleMessages.EmptyList, nameof(formats));
            }

            this.formats = list.ToArray();
        }

        public override string Code => FormatErrorCodes.IsGuid;

        public override string DefaultMessage => RuleMessages.FormatIsGuid;

        protected override bool Accepts(string value)
        {
            foreach (var format in formats)
            {
                if (System.Guid.TryParseExact(value, format, out _))
                {
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>Família de endereço IP aceita.</summary>
    internal enum IpFamily
    {
        /// <summary>IPv4 ou IPv6.</summary>
        Any,

        /// <summary>Só IPv4.</summary>
        V4,

        /// <summary>Só IPv6.</summary>
        V6,
    }

    /// <summary>Exige endereço IP. IPv4 exige quatro octetos decimais de 0 a 255, sem zeros à esquerda.</summary>
    internal sealed class IpAddressRule<T> : FormatRule<T>
    {
        private readonly IpFamily family;

        internal IpAddressRule(IpFamily family) => this.family = family;

        public override string Code => family == IpFamily.Any ? FormatErrorCodes.IpAddress : family == IpFamily.V4 ? FormatErrorCodes.IpV4 : FormatErrorCodes.IpV6;

        public override string DefaultMessage => family == IpFamily.Any ? RuleMessages.FormatIpAddress : family == IpFamily.V4 ? RuleMessages.FormatIpV4 : RuleMessages.FormatIpV6;

        protected override bool Accepts(string value) =>
            (family != IpFamily.V6 && Ip.IsV4(value)) || (family != IpFamily.V4 && Ip.IsV6(value));
    }

    /// <summary>Exige faixa CIDR: endereço IPv4 com prefixo de 0 a 32 ou IPv6 com prefixo de 0 a 128.</summary>
    internal sealed class CidrRule<T> : FormatRule<T>
    {
        internal static CidrRule<T> Instance { get; } = new CidrRule<T>();

        public override string Code => FormatErrorCodes.Cidr;

        public override string DefaultMessage => RuleMessages.FormatCidr;

        protected override bool Accepts(string value)
        {
            var parts = value.Split('/');
            if (parts.Length != 2 || !Ip.IsDecimal(parts[1], 3))
            {
                return false;
            }

            var prefix = int.Parse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture);
            return Ip.IsV4(parts[0]) ? prefix <= 32 : Ip.IsV6(parts[0]) && prefix <= 128;
        }
    }

    /// <summary>Exige apenas dígitos hexadecimais.</summary>
    internal sealed class HexRule<T> : CharacterRule<T>
    {
        internal static HexRule<T> Instance { get; } = new HexRule<T>();

        public override string Code => FormatErrorCodes.Hex;

        public override string DefaultMessage => RuleMessages.FormatHex;

        protected override bool Accepts(char character) => Chars.IsHex(character);
    }

    /// <summary>Exige Base64 (RFC 4648, seção 4) ou Base64Url (seção 5).</summary>
    internal sealed class Base64Rule<T> : FormatRule<T>
    {
        private readonly bool url;

        private Base64Rule(bool url) => this.url = url;

        internal static Base64Rule<T> Standard { get; } = new Base64Rule<T>(false);

        internal static Base64Rule<T> Url { get; } = new Base64Rule<T>(true);

        public override string Code => url ? FormatErrorCodes.Base64Url : FormatErrorCodes.Base64;

        public override string DefaultMessage => url ? RuleMessages.FormatBase64Url : RuleMessages.FormatBase64;

        protected override bool Accepts(string value)
        {
            var length = value.Length;
            var padding = length > 0 && value[length - 1] == '=' ? (length > 1 && value[length - 2] == '=' ? 2 : 1) : 0;
            if (url ? (length - padding) % 4 == 1 || (padding > 0 && length % 4 != 0) : length % 4 != 0)
            {
                return false;
            }

            for (var index = 0; index < length - padding; index++)
            {
                if (!IsAlphabet(value[index]))
                {
                    return false;
                }
            }

            return true;
        }

        private bool IsAlphabet(char character) =>
            Chars.IsAsciiLetter(character)
            || Chars.IsDigit(character)
            || character == (url ? '-' : '+')
            || character == (url ? '_' : '/');
    }

    /// <summary>Exige telefone no formato E.164: <c>+</c>, código do país sem zero inicial e até 15 dígitos no total.</summary>
    internal sealed class PhoneE164Rule<T> : FormatRule<T>
    {
        internal static PhoneE164Rule<T> Instance { get; } = new PhoneE164Rule<T>();

        public override string Code => FormatErrorCodes.PhoneE164;

        public override string DefaultMessage => RuleMessages.FormatPhoneE164;

        protected override bool Accepts(string value) =>
            value.Length >= 3 && value[0] == '+' && value[1] != '0' && Ip.IsDecimal(value.Substring(1), 15);
    }

    /// <summary>Exige slug: palavras com letras minúsculas ASCII e dígitos, separadas por um hífen.</summary>
    internal sealed class SlugRule<T> : FormatRule<T>
    {
        internal static SlugRule<T> Instance { get; } = new SlugRule<T>();

        public override string Code => FormatErrorCodes.Slug;

        public override string DefaultMessage => RuleMessages.FormatSlug;

        protected override bool Accepts(string value)
        {
            foreach (var word in value.Split('-'))
            {
                if (word.Length == 0)
                {
                    return false;
                }

                foreach (var character in word)
                {
                    if (!Chars.IsLowerAsciiLetter(character) && !Chars.IsDigit(character))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }

    /// <summary>Exige cor hexadecimal <c>#RGB</c> ou <c>#RRGGBB</c>.</summary>
    internal sealed class HexColorRule<T> : FormatRule<T>
    {
        internal static HexColorRule<T> Instance { get; } = new HexColorRule<T>();

        public override string Code => FormatErrorCodes.HexColor;

        public override string DefaultMessage => RuleMessages.FormatHexColor;

        protected override bool Accepts(string value) =>
            (value.Length == 4 || value.Length == 7) && value[0] == '#' && Ip.AllHex(value.Substring(1));
    }

    /// <summary>Exige endereço MAC com seis pares hexadecimais separados por <c>:</c> ou por <c>-</c>, sem misturar.</summary>
    internal sealed class MacAddressRule<T> : FormatRule<T>
    {
        internal static MacAddressRule<T> Instance { get; } = new MacAddressRule<T>();

        public override string Code => FormatErrorCodes.MacAddress;

        public override string DefaultMessage => RuleMessages.FormatMacAddress;

        protected override bool Accepts(string value)
        {
            if (value.Length != 17)
            {
                return false;
            }

            var separator = value[2];
            if (separator != ':' && separator != '-')
            {
                return false;
            }

            foreach (var group in value.Split(separator))
            {
                if (group.Length != 2 || !Ip.AllHex(group))
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>Exige versão semântica 2.0.0 (semver.org): núcleo <c>X.Y.Z</c>, pré-versão após <c>-</c> e metadados após <c>+</c>.</summary>
    internal sealed class SemVerRule<T> : FormatRule<T>
    {
        internal static SemVerRule<T> Instance { get; } = new SemVerRule<T>();

        public override string Code => FormatErrorCodes.SemVer;

        public override string DefaultMessage => RuleMessages.FormatSemVer;

        protected override bool Accepts(string value) => SemVer.IsValid(value);
    }

    /// <summary>
    /// Exige XML bem formado. O <see cref="XmlReader"/> usa as configurações padrão, que já proíbem DTD
    /// (<see cref="DtdProcessing.Prohibit"/>) e não resolvem entidades externas; documento com DTD é inválido.
    /// </summary>
    internal sealed class WellFormedXmlRule<T> : FormatRule<T>
    {
        internal static WellFormedXmlRule<T> Instance { get; } = new WellFormedXmlRule<T>();

        public override string Code => FormatErrorCodes.WellFormedXml;

        public override string DefaultMessage => RuleMessages.FormatWellFormedXml;

        protected override bool Accepts(string value)
        {
            try
            {
                using (var reader = XmlReader.Create(new StringReader(value)))
                {
                    while (reader.Read())
                    {
                    }
                }

                return true;
            }
            catch (XmlException)
            {
                // A BCL só informa XML malformado por exceção; ela é traduzida em regra inválida.
                return false;
            }
        }
    }

    /// <summary>Execução de expressões regulares com tempo limite.</summary>
    internal static class Patterns
    {

        /// <summary>Testa a expressão; estourar o tempo limite conta como não correspondência.</summary>
        internal static bool IsMatch(Regex regex, string value)
        {
            try
            {
                return regex.IsMatch(value);
            }
            catch (RegexMatchTimeoutException)
            {
                // Proteção contra ReDoS: entrada que estoura o tempo limite é tratada como inválida.
                return false;
            }
        }
    }

    /// <summary>Verificações de endereço IP e de dígitos.</summary>
    internal static class Ip
    {
        internal static bool IsV4(string value)
        {
            var octets = value.Split('.');
            if (octets.Length != 4)
            {
                return false;
            }

            foreach (var octet in octets)
            {
                if (!IsDecimal(octet, 3) || (octet.Length > 1 && octet[0] == '0') || int.Parse(octet, NumberStyles.None, CultureInfo.InvariantCulture) > 255)
                {
                    return false;
                }
            }

            return true;
        }

        internal static bool IsV6(string value) =>
            IPAddress.TryParse(value, out var address) && address.AddressFamily == AddressFamily.InterNetworkV6;

        internal static bool IsDecimal(string value, int maxLength)
        {
            if (value.Length == 0 || value.Length > maxLength)
            {
                return false;
            }

            foreach (var character in value)
            {
                if (!Chars.IsDigit(character))
                {
                    return false;
                }
            }

            return true;
        }

        internal static bool AllHex(string value)
        {
            foreach (var character in value)
            {
                if (!Chars.IsHex(character))
                {
                    return false;
                }
            }

            return true;
        }
    }
}

namespace MaatLib.Rules.Formats
{
    /// <summary>Análise de versão semântica 2.0.0 sem expressão regular.</summary>
    internal static class SemVer
    {
        private static readonly char[] Plus = { '+' };
        private static readonly char[] Dash = { '-' };

        internal static bool IsValid(string value)
        {
            var build = value.Split(Plus, 2);
            if (build.Length == 2 && !Identifiers(build[1], false))
            {
                return false;
            }

            var release = build[0].Split(Dash, 2);
            if (release.Length == 2 && !Identifiers(release[1], true))
            {
                return false;
            }

            var core = release[0].Split('.');
            if (core.Length != 3)
            {
                return false;
            }

            foreach (var number in core)
            {
                if (!IsNumber(number))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Identificadores separados por ponto, não vazios, com <c>[0-9A-Za-z-]</c>. Na pré-versão, número não tem zero à esquerda.</summary>
        private static bool Identifiers(string text, bool numericWithoutLeadingZero)
        {
            foreach (var identifier in text.Split('.'))
            {
                if (identifier.Length == 0)
                {
                    return false;
                }

                var numeric = true;
                foreach (var character in identifier)
                {
                    if (!Chars.IsDigit(character) && !Chars.IsAsciiLetter(character) && character != '-')
                    {
                        return false;
                    }

                    numeric &= Chars.IsDigit(character);
                }

                if (numericWithoutLeadingZero && numeric && !IsNumber(identifier))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Número decimal não vazio sem zero à esquerda.</summary>
        private static bool IsNumber(string text)
        {
            if (text.Length == 0 || (text.Length > 1 && text[0] == '0'))
            {
                return false;
            }

            foreach (var character in text)
            {
                if (!Chars.IsDigit(character))
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>Listas de esquemas de URL.</summary>
    internal static class UrlSchemes
    {
        internal static readonly string[] Web = { "http", "https" };
    }
}
