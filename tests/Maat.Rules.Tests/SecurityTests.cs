using System;
using MaatLib.Rules.Security;
using Xunit;

namespace MaatLib.Rules.Tests
{
    public sealed class SecurityTests
    {
        private const string Weak = "A senha em Value é fraca: ";

        private static bool Text(string? value, Func<IRuleBuilder<Box<string?>, string?>, IContractBuilder<Box<string?>>> rule) =>
            Check.Run(value, rule).IsSuccess;

        [Theory]
        [InlineData("Abcx#1yz", null)]
        [InlineData("Ab#1xyz", "deve ter pelo menos 8 caracteres.")]
        [InlineData("abcx#1yz", "deve ter uma letra maiúscula.")]
        [InlineData("ABCX#1YZ", "deve ter uma letra minúscula.")]
        [InlineData("Abcx#yzw", "deve ter um dígito.")]
        [InlineData("Abcx1yzw", "deve ter um símbolo.")]
        [InlineData("Abcx 1yzw", "deve ter um símbolo.")]
        [InlineData("Abcd#1yz", "não pode ter sequências de caracteres repetidos ou consecutivos, como 1234 ou aaaa.")]
        [InlineData("Dcba#1yz", "não pode ter sequências de caracteres repetidos ou consecutivos, como 1234 ou aaaa.")]
        [InlineData("Aaaa#1yz", "não pode ter sequências de caracteres repetidos ou consecutivos, como 1234 ou aaaa.")]
        [InlineData("aBCd#1yz", "não pode ter sequências de caracteres repetidos ou consecutivos, como 1234 ou aaaa.")]
        [InlineData("Abc#1234", "não pode ter sequências de caracteres repetidos ou consecutivos, como 1234 ou aaaa.")]
        [InlineData("Abc#1yz9", null)]
        [InlineData("Aaab#1yz", null)]
        [InlineData("Abbc#1yz", null)]
        [InlineData("Abca#1y3", null)]
        public void StrongPassword_PoliticaPadrao_PrimeiroProblema(string password, string? reason)
        {
            var result = Check.Run<string?>(password, b => b.StrongPassword());
            if (reason is null)
            {
                Assert.True(result.IsSuccess);
            }
            else
            {
                Assert.Equal(new Error(SecurityErrorCodes.StrongPassword, Weak + reason, "Value"), Assert.Single(result.Errors));
            }
        }

        [Fact]
        public void StrongPassword_PoliticaPersonalizada()
        {
            var relaxed = new PasswordOptions(minLength: 4, requireUppercase: false, requireLowercase: false, requireDigit: false, requireSymbol: false, maxSequenceLength: 0);
            Assert.True(Text("aaaa", b => b.StrongPassword(relaxed)));
            Assert.False(Text("aaa", b => b.StrongPassword(relaxed)));
            Assert.True(Text("1234", b => b.StrongPassword(relaxed)));
            var single = new PasswordOptions(minLength: 1, requireUppercase: false, requireLowercase: false, requireDigit: false, requireSymbol: false, maxSequenceLength: 1);
            Assert.True(Text("a", b => b.StrongPassword(single)));
            Assert.True(Text("ac", b => b.StrongPassword(single)));
            Assert.False(Text("ab", b => b.StrongPassword(single)));
            Check.Invalid<string?>("ab", b => b.StrongPassword(new PasswordOptions(minLength: 12), "{min}|{reason}"), "MAAT.SECURITY.STRONG_PASSWORD", "12|deve ter pelo menos 12 caracteres.");
        }

        [Fact]
        public void StrongPassword_NaoPodeConterUsuario()
        {
            var box = new Box<string?>("Xana#9yz") { Name = " ANA " };
            var result = Maat.For(box).Field(x => x.Value).StrongPasswordExcludingUser(PasswordOptions.Default, x => x.Name).Validate();
            Assert.Equal(Weak + "não pode conter o nome do usuário.", Assert.Single(result.Errors).Message);

            Assert.True(Text("Xana#9yz", b => b.StrongPasswordExcludingUser(PasswordOptions.Default, _ => "joão")));
            Assert.True(Text("Xana#9yz", b => b.StrongPasswordExcludingUser(PasswordOptions.Default, _ => null)));
            Assert.True(Text("Xa a#9yz", b => b.StrongPasswordExcludingUser(PasswordOptions.Default, _ => "  ")));
            Assert.True(Text("Xana#9yz", b => b.StrongPasswordExcludingUser(PasswordOptions.Default, _ => string.Empty)));
        }

        [Fact]
        public void StrongPassword_SobrecargasEArgumentos()
        {
            const string Message = Weak + "deve ter pelo menos 8 caracteres.";
            Check.Overloads<string?>("x", SecurityErrorCodes.StrongPassword, Message, (b, m, c) => b.StrongPassword(m, c), (b, m, c) => b.StrongPassword(m, c));
            Check.Overloads<string?>("x", SecurityErrorCodes.StrongPassword, Message, (b, m, c) => b.StrongPassword(PasswordOptions.Default, m, c), (b, m, c) => b.StrongPassword(PasswordOptions.Default, m, c));
            Check.Overloads<string?>("x", SecurityErrorCodes.StrongPassword, Message, (b, m, c) => b.StrongPasswordExcludingUser(PasswordOptions.Default, x => x.Name, m, c), (b, m, c) => b.StrongPasswordExcludingUser(PasswordOptions.Default, x => x.Name, m, c));
            Assert.True(Text(null, b => b.StrongPassword()));
            Check.ThrowsNull("options", () => Text("x", b => b.StrongPassword((PasswordOptions)null!)));
            Check.ThrowsNull("options", () => Text("x", b => b.StrongPasswordExcludingUser(null!, x => x.Name)));
            Check.ThrowsNull("user", () => Text("x", b => b.StrongPasswordExcludingUser(PasswordOptions.Default, (Func<Box<string?>, string?>)null!)));
        }

        [Fact]
        public void PasswordOptions_PadraoEValidacao()
        {
            var options = PasswordOptions.Default;
            Assert.Equal(8, options.MinLength);
            Assert.True(options.RequireUppercase && options.RequireLowercase && options.RequireDigit && options.RequireSymbol);
            Assert.Equal(3, options.MaxSequenceLength);
            var custom = new PasswordOptions(1, false, false, false, false, 0);
            Assert.Equal(1, custom.MinLength);
            Assert.False(custom.RequireUppercase || custom.RequireLowercase || custom.RequireDigit || custom.RequireSymbol);
            Assert.Equal(0, custom.MaxSequenceLength);
            Check.ThrowsOutOfRange("minLength", () => new PasswordOptions(minLength: 0));
            Check.ThrowsOutOfRange("maxSequenceLength", () => new PasswordOptions(maxSequenceLength: -1));
        }

        [Theory]
        [InlineData("texto 1 < 2 e 3 > 2", true)]
        [InlineData("a<1", true)]
        [InlineData("<", true)]
        [InlineData("", true)]
        [InlineData("<é>", true)]
        [InlineData("<b>negrito</b>", false)]
        [InlineData("x <A href=1>", false)]
        [InlineData("<z>", false)]
        [InlineData("<Z>", false)]
        [InlineData("fim</", false)]
        [InlineData("<!-- c -->", false)]
        [InlineData("<?php", false)]
        [InlineData("<`", true)]
        [InlineData("<{", true)]
        [InlineData("<@", true)]
        [InlineData("<[", true)]
        public void NoHtml_AberturaDeTag(string value, bool valid) => Assert.Equal(valid, Text(value, b => b.NoHtml()));

        [Fact]
        public void NoHtml_Sobrecargas()
        {
            Check.Overloads<string?>("<b>", SecurityErrorCodes.NoHtml, "O campo Value não pode conter HTML.", (b, m, c) => b.NoHtml(m, c), (b, m, c) => b.NoHtml(m, c));
            Assert.True(Text(null, b => b.NoHtml()));
        }

        [Theory]
        [InlineData("texto comum", true)]
        [InlineData("", true)]
        [InlineData("on", true)]
        [InlineData("<SCRIPT>alert(1)</SCRIPT>", false)]
        [InlineData("< script>", false)]
        [InlineData("JavaScript:alert(1)", false)]
        [InlineData("java script:alert(1)", false)]
        [InlineData("java\tscript:alert(1)", false)]
        [InlineData("java\u0001script:alert(1)", false)]
        [InlineData("vbscript:msgbox", false)]
        [InlineData("data:text/html;base64,PHA+", false)]
        [InlineData("data:text/plain,oi", true)]
        [InlineData("<img src=x onerror=alert(1)>", false)]
        [InlineData("<img src=x ONLOAD =alert(1)>", false)]
        [InlineData("<svg/onload=alert(1)>", false)]
        [InlineData("<a \"onclick=\"x\">", false)]
        [InlineData("<a 'onclick='x'>", false)]
        [InlineData("<onx=1>", false)]
        [InlineData("onclick=x", false)]
        [InlineData("Onload =1", false)]
        [InlineData("Bonjour=1", true)]
        [InlineData("a on=1", true)]
        [InlineData("a one", true)]
        [InlineData("a onload", true)]
        [InlineData("a onload ", true)]
        [InlineData("a onload x=1", true)]
        [InlineData("a on1=1", true)]
        [InlineData("a on on onclick=1", false)]
        [InlineData("<img onerror=x> on", false)]
        [InlineData("x abc=1", true)]
        [InlineData("on x abc=1", true)]
        [InlineData("<a title=x>", true)]
        public void NoScript_Marcadores(string value, bool valid) => Assert.Equal(valid, Text(value, b => b.NoScript()));

        [Fact]
        public void NoScript_Sobrecargas()
        {
            Check.Overloads<string?>("<script>", SecurityErrorCodes.NoScript, "O campo Value não pode conter scripts.", (b, m, c) => b.NoScript(m, c), (b, m, c) => b.NoScript(m, c));
            Assert.True(Text(null, b => b.NoScript()));
        }

        [Theory]
        [InlineData("linha\tcom\ntab\re quebra", true)]
        [InlineData("ação", true)]
        [InlineData("", true)]
        [InlineData("a\u0000b", false)]
        [InlineData("a\u0007b", false)]
        [InlineData("a\u0085b", false)]
        [InlineData("a​b", false)]
        [InlineData("a‍b", false)]
        [InlineData("a‮b", false)]
        [InlineData("a⁦b", false)]
        [InlineData("a­b", false)]
        [InlineData("a﻿b", false)]
        public void NoInvisibleChars_ControleEFormatacao(string value, bool valid) => Assert.Equal(valid, Text(value, b => b.NoInvisibleChars()));

        [Theory]
        [InlineData("\t")]
        [InlineData("\n")]
        [InlineData("\r")]
        public void NoInvisibleChars_TabulacaoEQuebras_Validos(string value) => Assert.True(Text(value, b => b.NoInvisibleChars()));

        [Fact]
        public void NoInvisibleChars_Sobrecargas()
        {
            Check.Overloads<string?>("‮", SecurityErrorCodes.NoInvisibleChars, "O campo Value não pode ter caracteres invisíveis ou de controle de direção.", (b, m, c) => b.NoInvisibleChars(m, c), (b, m, c) => b.NoInvisibleChars(m, c));
            Assert.True(Text(null, b => b.NoInvisibleChars()));
        }

        [Theory]
        [InlineData("nota-fiscal_01.pdf", true)]
        [InlineData(".gitignore", true)]
        [InlineData("CONSOLE.txt", true)]
        [InlineData("a.b.c", true)]
        [InlineData("", false)]
        [InlineData("..", false)]
        [InlineData("a..b", false)]
        [InlineData("arquivo.", false)]
        [InlineData("arquivo ", false)]
        [InlineData("arquivo\t", false)]
        [InlineData("a\u0001b", false)]
        [InlineData("a<b", false)]
        [InlineData("a>b", false)]
        [InlineData("a:b", false)]
        [InlineData("a\"b", false)]
        [InlineData("a/b", false)]
        [InlineData("a\\b", false)]
        [InlineData("a|b", false)]
        [InlineData("a?b", false)]
        [InlineData("a*b", false)]
        public void SafeFileName_CaminhoECaracteres(string value, bool valid) => Assert.Equal(valid, Text(value, b => b.SafeFileName()));

        [Theory]
        [InlineData("CON")]
        [InlineData("PRN")]
        [InlineData("AUX")]
        [InlineData("NUL")]
        [InlineData("COM1")]
        [InlineData("COM2")]
        [InlineData("COM3")]
        [InlineData("COM4")]
        [InlineData("COM5")]
        [InlineData("COM6")]
        [InlineData("COM7")]
        [InlineData("COM8")]
        [InlineData("COM9")]
        [InlineData("LPT1")]
        [InlineData("LPT2")]
        [InlineData("LPT3")]
        [InlineData("LPT4")]
        [InlineData("LPT5")]
        [InlineData("LPT6")]
        [InlineData("LPT7")]
        [InlineData("LPT8")]
        [InlineData("LPT9")]
        public void SafeFileName_NomeReservado_Falha(string name)
        {
            Assert.False(Text(name, b => b.SafeFileName()));
            Assert.False(Text(name.Replace("O", "o", StringComparison.Ordinal).Replace("N", "n", StringComparison.Ordinal) + ".tar.gz", b => b.SafeFileName()));
        }

        [Fact]
        public void SafeFileName_LimiteDeTamanho()
        {
            Assert.True(Text(new string('a', 255), b => b.SafeFileName()));
            Assert.False(Text(new string('a', 256), b => b.SafeFileName()));
            Check.Overloads<string?>("a/b", SecurityErrorCodes.SafeFileName, "O campo Value deve ser um nome de arquivo seguro.", (b, m, c) => b.SafeFileName(m, c), (b, m, c) => b.SafeFileName(m, c));
            Assert.True(Text(null, b => b.SafeFileName()));
        }

        public static TheoryData<byte[], FileType> Signatures => new TheoryData<byte[], FileType>
        {
            { new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D }, FileType.Pdf },
            { new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D, 0x31, 0x2E, 0x37 }, FileType.Pdf },
            { new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00 }, FileType.Png },
            { new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }, FileType.Jpeg },
            { new byte[] { 0x50, 0x4B, 0x03, 0x04, 0x14 }, FileType.Zip },
            { new byte[] { 0x50, 0x4B, 0x05, 0x06 }, FileType.Zip },
            { new byte[] { 0x3C, 0x3F, 0x78, 0x6D, 0x6C, 0x20 }, FileType.Xml },
            { new byte[] { 0xEF, 0xBB, 0xBF, 0x3C, 0x3F, 0x78, 0x6D, 0x6C }, FileType.Xml },
        };

        [Theory]
        [MemberData(nameof(Signatures))]
        public void FileSignature_TipoAceitoESomenteEle(byte[] content, FileType type)
        {
            Check.Valid<byte[]?>(content, b => b.FileSignature(type));
            Check.Valid<byte[]?>(content, b => b.FileSignature(FileType.All));
            Check.Invalid<byte[]?>(content, b => b.FileSignature(FileType.All & ~type), SecurityErrorCodes.FileSignature);
        }

        [Theory]
        [InlineData(FileType.Pdf)]
        [InlineData(FileType.Png)]
        [InlineData(FileType.Jpeg)]
        [InlineData(FileType.Zip)]
        [InlineData(FileType.Xml)]
        public void FileSignature_ConteudoQualquer_Falha(FileType type)
        {
            Check.Invalid<byte[]?>(new byte[] { 0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08 }, b => b.FileSignature(type), SecurityErrorCodes.FileSignature);
            Check.Invalid<byte[]?>(Array.Empty<byte>(), b => b.FileSignature(type), SecurityErrorCodes.FileSignature);
        }

        [Fact]
        public void FileSignature_PrefixoIncompleto_Falha()
        {
            Check.Invalid<byte[]?>(new byte[] { 0x25, 0x50, 0x44, 0x46 }, b => b.FileSignature(FileType.Pdf), SecurityErrorCodes.FileSignature);
            Check.Invalid<byte[]?>(new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2E }, b => b.FileSignature(FileType.Pdf), SecurityErrorCodes.FileSignature);
        }

        [Fact]
        public void FileSignature_SobrecargasEArgumentos()
        {
            Check.Overloads<byte[]?>(new byte[] { 1 }, SecurityErrorCodes.FileSignature, "O conteúdo de Value não é de um destes tipos: Pdf, Png.", (b, m, c) => b.FileSignature(FileType.Pdf | FileType.Png, m, c), (b, m, c) => b.FileSignature(FileType.Pdf | FileType.Png, m, c));
            Check.Invalid<byte[]?>(new byte[] { 1 }, b => b.FileSignature(FileType.Jpeg | (FileType)32), SecurityErrorCodes.FileSignature, "O conteúdo de Value não é de um destes tipos: Jpeg.");
            Check.Valid<byte[]?>(null, b => b.FileSignature(FileType.Pdf));
            Check.ThrowsArgument("types", () => Check.Run<byte[]?>(null, b => b.FileSignature(FileType.None)));
            Check.ThrowsArgument("types", () => Check.Run<byte[]?>(null, b => b.FileSignature((FileType)32)));
        }

        [Theory]
        [InlineData(0, 0, true)]
        [InlineData(3, 3, true)]
        [InlineData(4, 3, false)]
        [InlineData(1, 0, false)]
        public void MaxSize_Limite(int length, long max, bool valid) =>
            Assert.Equal(valid, Check.Run<byte[]?>(new byte[length], b => b.MaxSize(max)).IsSuccess);

        [Fact]
        public void MaxSize_SobrecargasEArgumentos()
        {
            Check.Overloads<byte[]?>(new byte[5], SecurityErrorCodes.MaxSize, "O campo Value deve ter no máximo 4 bytes; tem 5.", (b, m, c) => b.MaxSize(4, m, c), (b, m, c) => b.MaxSize(4, m, c));
            Check.Valid<byte[]?>(null, b => b.MaxSize(0));
            Check.ThrowsOutOfRange("max", () => Check.Run<byte[]?>(null, b => b.MaxSize(-1)));
        }
    }
}
