using System;
using System.Text.RegularExpressions;
using MaatLib.Rules.Formats;
using Xunit;

namespace MaatLib.Rules.Tests
{
    public sealed class FormatTests
    {
        private static bool Run(string? value, Func<IRuleBuilder<Box<string?>, string?>, IContractBuilder<Box<string?>>> rule) =>
            Check.Run(value, rule).IsSuccess;

        [Theory]
        [InlineData("ABC", true)]
        [InlineData("AB", false)]
        [InlineData(null, true)]
        public void Matches_ComTempoLimite_ConfereOPadrao(string? value, bool valid)
        {
            var regex = new Regex("^[A-Z]{3}$", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
            Assert.Equal(valid, Run(value, b => b.Matches(regex)));
        }

        [Fact]
        public void Matches_SobrecargasEArgumentos()
        {
            var regex = new Regex("^a$", RegexOptions.None, TimeSpan.FromSeconds(1));
            Check.Overloads<string?>("b", CoreErrorCodes.Matches, "O campo Value está em um formato inválido.", (b, m, c) => b.Matches(regex, m, c), (b, m, c) => b.Matches(regex, m, c));
            Check.ThrowsNull("regex", () => Run("a", b => b.Matches((Regex)null!)));
            Check.ThrowsNull("regex", () => Run("a", b => b.Matches((Regex)null!, _ => "m")));
            Check.ThrowsArgument("regex", () => Run("a", b => b.Matches(new Regex("^a$"))));
        }

        [Fact]
        public void Matches_EstouroDoTempoLimite_ContaComoInvalido()
        {
            var regex = new Regex("^(a+)+$", RegexOptions.None, TimeSpan.FromMilliseconds(1));
            Check.Invalid<string?>(new string('a', 5000) + "!", b => b.Matches(regex), CoreErrorCodes.Matches);
        }

        [Theory]
        [InlineData("https://maat.dev/a?b=1", true)]
        [InlineData("HTTP://maat.dev", true)]
        [InlineData("ftp://maat.dev", false)]
        [InlineData("maat.dev", false)]
        [InlineData("/caminho", false)]
        [InlineData("", false)]
        public void Url_EsquemasWeb(string value, bool valid) => Assert.Equal(valid, Run(value, b => b.Url()));

        [Fact]
        public void Url_SobrecargasEArgumentos()
        {
            Assert.True(Run("FTP://maat.dev", b => b.Url(new[] { "sftp", "ftp" })));
            Assert.False(Run("https://maat.dev", b => b.Url(new[] { "ftp" })));
            Assert.True(Run(null, b => b.Url()));
            Check.Overloads<string?>("x", FormatErrorCodes.Url, "O campo Value deve ser uma URL absoluta com um destes esquemas: http, https.", (b, m, c) => b.Url(m, c), (b, m, c) => b.Url(m, c));
            Check.Overloads<string?>("x", FormatErrorCodes.Url, "O campo Value deve ser uma URL absoluta com um destes esquemas: ftp, sftp.", (b, m, c) => b.Url(new[] { "ftp", "sftp" }, m, c), (b, m, c) => b.Url(new[] { "ftp", "sftp" }, m, c));
            Check.ThrowsNull("schemes", () => Run("x", b => b.Url((System.Collections.Generic.IEnumerable<string>)null!)));
            Check.ThrowsArgument("schemes", () => Run("x", b => b.Url(Array.Empty<string>())));
            Check.ThrowsArgument("schemes", () => Run("x", b => b.Url(new[] { "ftp", null! })));
        }

        [Theory]
        [InlineData("0f8fad5bd9cb469fa16570867728950e", GuidFormats.N, true)]
        [InlineData("0f8fad5b-d9cb-469f-a165-70867728950e", GuidFormats.D, true)]
        [InlineData("{0f8fad5b-d9cb-469f-a165-70867728950e}", GuidFormats.B, true)]
        [InlineData("(0f8fad5b-d9cb-469f-a165-70867728950e)", GuidFormats.P, true)]
        [InlineData("0f8fad5b-d9cb-469f-a165-70867728950e", GuidFormats.N | GuidFormats.B | GuidFormats.P, false)]
        [InlineData("0f8fad5bd9cb469fa16570867728950e", GuidFormats.D | GuidFormats.B | GuidFormats.P, false)]
        [InlineData("{0f8fad5b-d9cb-469f-a165-70867728950e}", GuidFormats.N | GuidFormats.D | GuidFormats.P, false)]
        [InlineData("(0f8fad5b-d9cb-469f-a165-70867728950e)", GuidFormats.N | GuidFormats.D | GuidFormats.B, false)]
        [InlineData("0f8fad5b-d9cb-469f-a165-70867728950g", GuidFormats.All, false)]
        public void Guid_ConformeFormato(string value, GuidFormats formats, bool valid) => Assert.Equal(valid, Run(value, b => b.Guid(formats)));

        [Theory]
        [InlineData("0f8fad5bd9cb469fa16570867728950e")]
        [InlineData("0f8fad5b-d9cb-469f-a165-70867728950e")]
        [InlineData("{0f8fad5b-d9cb-469f-a165-70867728950e}")]
        [InlineData("(0f8fad5b-d9cb-469f-a165-70867728950e)")]
        public void Guid_Padrao_AceitaTodosOsFormatos(string value) => Assert.True(Run(value, b => b.Guid()));

        [Fact]
        public void Guid_SobrecargasEArgumentos()
        {
            Check.Overloads<string?>("x", FormatErrorCodes.IsGuid, "O campo Value deve ser um GUID válido.", (b, m, c) => b.Guid(m, c), (b, m, c) => b.Guid(m, c));
            Check.Overloads<string?>("x", FormatErrorCodes.IsGuid, "O campo Value deve ser um GUID válido.", (b, m, c) => b.Guid(GuidFormats.D, m, c), (b, m, c) => b.Guid(GuidFormats.D, m, c));
            Check.ThrowsArgument("formats", () => Run("x", b => b.Guid(GuidFormats.None)));
            Assert.True(Run(null, b => b.Guid()));
        }

        [Theory]
        [InlineData("0.0.0.0", true, true, false)]
        [InlineData("255.255.255.255", true, true, false)]
        [InlineData("192.168.10.1", true, true, false)]
        [InlineData("256.0.0.1", false, false, false)]
        [InlineData("01.0.0.1", false, false, false)]
        [InlineData("1.2.3", false, false, false)]
        [InlineData("1.2.3.4.5", false, false, false)]
        [InlineData("1..2.3", false, false, false)]
        [InlineData("1234.1.1.1", false, false, false)]
        [InlineData("a.1.1.1", false, false, false)]
        [InlineData("1", false, false, false)]
        [InlineData("::1", true, false, true)]
        [InlineData("2001:db8::ff00:42:8329", true, false, true)]
        [InlineData("::ffff:192.0.2.1", true, false, true)]
        [InlineData("2001:db8::g", false, false, false)]
        [InlineData("", false, false, false)]
        public void Ip_ConformeFamilia(string value, bool any, bool v4, bool v6)
        {
            Assert.Equal(any, Run(value, b => b.IpAddress()));
            Assert.Equal(v4, Run(value, b => b.IpV4()));
            Assert.Equal(v6, Run(value, b => b.IpV6()));
        }

        [Fact]
        public void Ip_Sobrecargas()
        {
            Check.Overloads<string?>("x", FormatErrorCodes.IpAddress, "O campo Value deve ser um endereço IP válido.", (b, m, c) => b.IpAddress(m, c), (b, m, c) => b.IpAddress(m, c));
            Check.Overloads<string?>("::1", FormatErrorCodes.IpV4, "O campo Value deve ser um endereço IPv4 válido.", (b, m, c) => b.IpV4(m, c), (b, m, c) => b.IpV4(m, c));
            Check.Overloads<string?>("1.1.1.1", FormatErrorCodes.IpV6, "O campo Value deve ser um endereço IPv6 válido.", (b, m, c) => b.IpV6(m, c), (b, m, c) => b.IpV6(m, c));
            Assert.True(Run(null, b => b.IpAddress().IpV4().IpV6()));
        }

        [Theory]
        [InlineData("10.0.0.0/8", true)]
        [InlineData("10.0.0.0/0", true)]
        [InlineData("10.0.0.0/32", true)]
        [InlineData("10.0.0.0/33", false)]
        [InlineData("2001:db8::/128", true)]
        [InlineData("2001:db8::/129", false)]
        [InlineData("2001:db8::/32", true)]
        [InlineData("10.0.0.0", false)]
        [InlineData("10.0.0.0/", false)]
        [InlineData("10.0.0.0/8/1", false)]
        [InlineData("10.0.0.0/0008", false)]
        [InlineData("10.0.0.0/a", false)]
        [InlineData("10.0.0/8", false)]
        [InlineData("x::/8", false)]
        public void Cidr_EnderecoEPrefixo(string value, bool valid) => Assert.Equal(valid, Run(value, b => b.Cidr()));

        [Fact]
        public void Cidr_Sobrecargas()
        {
            Check.Overloads<string?>("x", FormatErrorCodes.Cidr, "O campo Value deve ser uma faixa CIDR válida, como 10.0.0.0/8.", (b, m, c) => b.Cidr(m, c), (b, m, c) => b.Cidr(m, c));
            Assert.True(Run(null, b => b.Cidr()));
        }

        [Theory]
        [InlineData("", true)]
        [InlineData("09afAF", true)]
        [InlineData("/", false)]
        [InlineData(":", false)]
        [InlineData("`", false)]
        [InlineData("g", false)]
        [InlineData("@", false)]
        [InlineData("G", false)]
        [InlineData("０", false)]
        public void Hex_LimitesDosIntervalos(string value, bool valid) => Assert.Equal(valid, Run(value, b => b.Hex()));

        [Fact]
        public void Hex_Sobrecargas()
        {
            Check.Overloads<string?>("x", FormatErrorCodes.Hex, "O campo Value deve conter apenas dígitos hexadecimais.", (b, m, c) => b.Hex(m, c), (b, m, c) => b.Hex(m, c));
            Assert.True(Run(null, b => b.Hex()));
        }

        [Theory]
        [InlineData("", true, true)]
        [InlineData("QUJD", true, true)]
        [InlineData("QUI=", true, true)]
        [InlineData("QQ==", true, true)]
        [InlineData("azAZ09+/", true, false)]
        [InlineData("azAZ09-_", false, true)]
        [InlineData("QUI", false, true)]
        [InlineData("QQ", false, true)]
        [InlineData("Q", false, false)]
        [InlineData("QUJDR", false, false)]
        [InlineData("QQ=", false, false)]
        [InlineData("=", false, false)]
        [InlineData("==", false, false)]
        [InlineData("Q===", false, false)]
        [InlineData("QU=I", false, false)]
        [InlineData("`{@[", false, false)]
        [InlineData("ÁÁÁÁ", false, false)]
        [InlineData("QU I", false, false)]
        [InlineData("QU*=", false, false)]
        public void Base64_PadraoEUrl(string value, bool standard, bool url)
        {
            Assert.Equal(standard, Run(value, b => b.Base64()));
            Assert.Equal(url, Run(value, b => b.Base64Url()));
        }

        [Fact]
        public void Base64_Sobrecargas()
        {
            Check.Overloads<string?>("x", FormatErrorCodes.Base64, "O campo Value deve estar em Base64.", (b, m, c) => b.Base64(m, c), (b, m, c) => b.Base64(m, c));
            Check.Overloads<string?>("x", FormatErrorCodes.Base64Url, "O campo Value deve estar em Base64Url.", (b, m, c) => b.Base64Url(m, c), (b, m, c) => b.Base64Url(m, c));
            Assert.True(Run(null, b => b.Base64().Base64Url()));
        }

        [Theory]
        [InlineData("+55", true)]
        [InlineData("+5511999998888", true)]
        [InlineData("+551199999888877", true)]
        [InlineData("+5511999998888777", false)]
        [InlineData("+5", false)]
        [InlineData("+", false)]
        [InlineData("", false)]
        [InlineData("5511999998888", false)]
        [InlineData("+0511999998888", false)]
        [InlineData("+55 11999998888", false)]
        public void PhoneE164_Formato(string value, bool valid) => Assert.Equal(valid, Run(value, b => b.PhoneE164()));

        [Fact]
        public void PhoneE164_Sobrecargas()
        {
            Check.Overloads<string?>("x", FormatErrorCodes.PhoneE164, "O campo Value deve ser um telefone no formato internacional, como +5511999998888.", (b, m, c) => b.PhoneE164(m, c), (b, m, c) => b.PhoneE164(m, c));
            Assert.True(Run(null, b => b.PhoneE164()));
        }

        [Theory]
        [InlineData("a", true)]
        [InlineData("az09-meu-post-2", true)]
        [InlineData("", false)]
        [InlineData("a--b", false)]
        [InlineData("-a", false)]
        [InlineData("a-", false)]
        [InlineData("Abc", false)]
        [InlineData("a_b", false)]
        [InlineData("`", false)]
        [InlineData("{", false)]
        [InlineData("/", false)]
        [InlineData(":", false)]
        [InlineData("ação", false)]
        public void Slug_Formato(string value, bool valid) => Assert.Equal(valid, Run(value, b => b.Slug()));

        [Fact]
        public void Slug_Sobrecargas()
        {
            Check.Overloads<string?>("X", FormatErrorCodes.Slug, "O campo Value deve conter apenas letras minúsculas, dígitos e hifens entre palavras.", (b, m, c) => b.Slug(m, c), (b, m, c) => b.Slug(m, c));
            Assert.True(Run(null, b => b.Slug()));
        }

        [Theory]
        [InlineData("#abc", true)]
        [InlineData("#A1B2C3", true)]
        [InlineData("#abcd", false)]
        [InlineData("#ab", false)]
        [InlineData("#abcdef0", false)]
        [InlineData("1abcdef", false)]
        [InlineData("abcd", false)]
        [InlineData("#ggg", false)]
        public void HexColor_Formato(string value, bool valid) => Assert.Equal(valid, Run(value, b => b.HexColor()));

        [Fact]
        public void HexColor_Sobrecargas()
        {
            Check.Overloads<string?>("x", FormatErrorCodes.HexColor, "O campo Value deve ser uma cor hexadecimal, como #1A2B3C.", (b, m, c) => b.HexColor(m, c), (b, m, c) => b.HexColor(m, c));
            Assert.True(Run(null, b => b.HexColor()));
        }

        [Theory]
        [InlineData("00:1A:2B:3C:4D:5E", true)]
        [InlineData("00-1a-2b-3c-4d-5e", true)]
        [InlineData("00:1A-2B:3C:4D:5E", false)]
        [InlineData("00.1A.2B.3C.4D.5E", false)]
        [InlineData("00:1A:2B:3C:4D:5", false)]
        [InlineData("00:1A:2B:3C:4D:5E:", false)]
        [InlineData("001:A:2B:3C:4D:5E", false)]
        [InlineData("0:1A:2B:3C:4D:5EF", false)]
        [InlineData("0G:1A:2B:3C:4D:5E", false)]
        public void MacAddress_Formato(string value, bool valid) => Assert.Equal(valid, Run(value, b => b.MacAddress()));

        [Fact]
        public void MacAddress_Sobrecargas()
        {
            Check.Overloads<string?>("x", FormatErrorCodes.MacAddress, "O campo Value deve ser um endereço MAC válido.", (b, m, c) => b.MacAddress(m, c), (b, m, c) => b.MacAddress(m, c));
            Assert.True(Run(null, b => b.MacAddress()));
        }

        [Theory]
        [InlineData("0.0.0", true)]
        [InlineData("1.2.3", true)]
        [InlineData("10.20.30", true)]
        [InlineData("1.0.0-alpha", true)]
        [InlineData("1.0.0-alpha.1", true)]
        [InlineData("1.0.0-0.3.7", true)]
        [InlineData("1.0.0-x.7.z.92", true)]
        [InlineData("1.0.0-x-y-z.--", true)]
        [InlineData("1.0.0-0a", true)]
        [InlineData("1.0.0-alpha+001", true)]
        [InlineData("1.0.0+20130313144700", true)]
        [InlineData("1.0.0-beta+exp.sha.5114f85", true)]
        [InlineData("1.0.0+21AF26D3----117B344092BD", true)]
        [InlineData("1.0.0-rc.1+build.1-x", true)]
        [InlineData("1.2", false)]
        [InlineData("1.2.3.4", false)]
        [InlineData("01.2.3", false)]
        [InlineData("1.02.3", false)]
        [InlineData("1.2.03", false)]
        [InlineData("1..3", false)]
        [InlineData("a.b.c", false)]
        [InlineData("1.2.3-", false)]
        [InlineData("1.2.3-alpha..1", false)]
        [InlineData("1.2.3-01", false)]
        [InlineData("1.2.3-alpha_1", false)]
        [InlineData("1.2.3+", false)]
        [InlineData("1.2.3+a..b", false)]
        [InlineData("1.2.3+a+b", false)]
        [InlineData("1.2.3+a_b", false)]
        [InlineData("1.2.3+001", true)]
        [InlineData("-1.2.3", false)]
        [InlineData("1.2.3-ação", false)]
        [InlineData("", false)]
        public void SemVer_Especificacao200(string value, bool valid) => Assert.Equal(valid, Run(value, b => b.SemVer()));

        [Fact]
        public void SemVer_Sobrecargas()
        {
            Check.Overloads<string?>("x", FormatErrorCodes.SemVer, "O campo Value deve ser uma versão semântica, como 1.2.3.", (b, m, c) => b.SemVer(m, c), (b, m, c) => b.SemVer(m, c));
            Assert.True(Run(null, b => b.SemVer()));
        }

        [Theory]
        [InlineData("<a><b x=\"1\"/>texto</a>", true)]
        [InlineData("<?xml version=\"1.0\"?><a/>", true)]
        [InlineData("<a>", false)]
        [InlineData("<a></b>", false)]
        [InlineData("texto", false)]
        [InlineData("", false)]
        [InlineData("<a/><b/>", false)]
        [InlineData("<!DOCTYPE a [<!ENTITY x \"y\">]><a>&x;</a>", false)]
        [InlineData("<!DOCTYPE a SYSTEM \"file:///etc/passwd\"><a/>", false)]
        public void WellFormedXml_SemDtd(string value, bool valid) => Assert.Equal(valid, Run(value, b => b.WellFormedXml()));

        [Fact]
        public void WellFormedXml_Sobrecargas()
        {
            Check.Overloads<string?>("<a>", FormatErrorCodes.WellFormedXml, "O campo Value deve ser um XML bem formado.", (b, m, c) => b.WellFormedXml(m, c), (b, m, c) => b.WellFormedXml(m, c));
            Assert.True(Run(null, b => b.WellFormedXml()));
        }
    }
}
