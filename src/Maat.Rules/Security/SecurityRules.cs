using System;
using System.Collections.Generic;
using MaatLib.Fluent;
using MaatLib.Rules.Internal;
using MaatLib.Rules.Strings;

namespace MaatLib.Rules.Security
{
    /// <summary>Exige senha forte conforme <see cref="PasswordOptions"/>. O primeiro problema encontrado vai para <c>{reason}</c>.</summary>
    internal sealed class StrongPasswordRule<T> : Rule<T, string?>
    {
        private readonly PasswordOptions options;
        private readonly Func<T, string?> user;

        internal StrongPasswordRule(PasswordOptions options, Func<T, string?> user)
        {
            this.options = Guard.NotNull(options, nameof(options));
            this.user = Guard.NotNull(user, nameof(user));
        }

        public override string Code => SecurityErrorCodes.StrongPassword;

        public override string DefaultMessage => RuleMessages.SecurityStrongPassword;

        protected override bool IsValid(T instance, string? value) => Problem(instance, value!) is null;

        protected override RuleOutcome Describe(T instance, string? value) =>
            RuleOutcome.Invalid().WithArgument("reason", Problem(instance, value!)).WithArgument("min", options.MinLength);

        private string? Problem(T instance, string password)
        {
            if (password.Length < options.MinLength)
            {
                return RuleMessages.Format(RuleMessages.PasswordTooShort, options.MinLength);
            }

            if (options.RequireUppercase && !Has(password, char.IsUpper))
            {
                return RuleMessages.PasswordMissingUpper;
            }

            if (options.RequireLowercase && !Has(password, char.IsLower))
            {
                return RuleMessages.PasswordMissingLower;
            }

            if (options.RequireDigit && !Has(password, Chars.IsDigit))
            {
                return RuleMessages.PasswordMissingDigit;
            }

            if (options.RequireSymbol && !Has(password, IsSymbol))
            {
                return RuleMessages.PasswordMissingSymbol;
            }

            if (options.MaxSequenceLength > 0 && Sequences.Longest(password) > options.MaxSequenceLength)
            {
                return RuleMessages.PasswordSequence;
            }

            var name = user(instance);
            return !string.IsNullOrWhiteSpace(name) && TextSearch.Contains(password, name!.Trim(), StringComparison.OrdinalIgnoreCase)
                ? RuleMessages.PasswordContainsUser
                : null;
        }

        private static bool IsSymbol(char character) => !char.IsLetterOrDigit(character) && !char.IsWhiteSpace(character);

        private static bool Has(string text, Func<char, bool> predicate)
        {
            foreach (var character in text)
            {
                if (predicate(character))
                {
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>Detecção de sequências: caracteres repetidos (<c>aaa</c>) ou consecutivos, crescentes ou decrescentes (<c>123</c>, <c>cba</c>).</summary>
    internal static class Sequences
    {
        /// <summary>Tamanho da maior sequência; texto vazio ou de um caractere tem sequência 1.</summary>
        internal static int Longest(string text)
        {
            var longest = 1;
            var run = 1;
            var step = 0;
            for (var index = 1; index < text.Length; index++)
            {
                var difference = char.ToLowerInvariant(text[index]) - char.ToLowerInvariant(text[index - 1]);
                run = difference >= -1 && difference <= 1 ? (difference == step ? run + 1 : 2) : 1;
                step = difference;
                longest = Math.Max(longest, run);
            }

            return longest;
        }
    }

    /// <summary>Exige texto sem marcação HTML: abertura de tag (<c>&lt;a</c>, <c>&lt;/</c>, <c>&lt;!</c>, <c>&lt;?</c>).</summary>
    internal sealed class NoHtmlRule<T> : Rule<T, string?>
    {
        internal static NoHtmlRule<T> Instance { get; } = new NoHtmlRule<T>();

        public override string Code => SecurityErrorCodes.NoHtml;

        public override string DefaultMessage => RuleMessages.SecurityNoHtml;

        protected override bool IsValid(T instance, string? value)
        {
            var text = value!;
            for (var index = 1; index < text.Length; index++)
            {
                if (text[index - 1] == '<' && IsTagStart(text[index]))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsTagStart(char character) =>
            Chars.IsAsciiLetter(character) || character == '/' || character == '!' || character == '?';
    }

    /// <summary>Exige texto sem script: tag <c>script</c>, esquemas <c>javascript:</c>, <c>vbscript:</c> e <c>data:text/html</c> e atributos <c>on...=</c>.</summary>
    /// <remarks>Espaços e caracteres de controle são ignorados na busca, para pegar <c>java script:</c> e variações.</remarks>
    internal sealed class NoScriptRule<T> : Rule<T, string?>
    {
        private static readonly string[] Markers = { "<script", "javascript:", "vbscript:", "data:text/html" };

        internal static NoScriptRule<T> Instance { get; } = new NoScriptRule<T>();

        public override string Code => SecurityErrorCodes.NoScript;

        public override string DefaultMessage => RuleMessages.SecurityNoScript;

        protected override bool IsValid(T instance, string? value)
        {
            var compact = Compact(value!);
            foreach (var marker in Markers)
            {
                if (TextSearch.Contains(compact, marker, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            return !HasEventHandler(value!);
        }

        private static string Compact(string text)
        {
            var builder = new System.Text.StringBuilder(text.Length);
            foreach (var character in text)
            {
                if (!char.IsWhiteSpace(character) && !char.IsControl(character))
                {
                    builder.Append(character);
                }
            }

            return builder.ToString();
        }

        /// <summary>
        /// Procura <c>on</c> + letras + <c>=</c> no início do texto ou logo após espaço, aspas, barra ou <c>&lt;</c>, como em
        /// <c>&lt;img onerror=</c> ou em um valor <c>onload=...</c> que acabaria dentro de um atributo sem aspas.
        /// </summary>
        private static bool HasEventHandler(string text)
        {
            var index = -1;
            while ((index = text.IndexOf("on", index + 1, StringComparison.OrdinalIgnoreCase)) != -1)
            {
                if ((index == 0 || IsBoundary(text[index - 1])) && IsHandler(text, index + 2))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsBoundary(char character) => char.IsWhiteSpace(character) || character == '"' || character == '\'' || character == '/' || character == '<';

        private static bool IsHandler(string text, int start)
        {
            var index = start;
            while (index < text.Length && char.IsLetter(text[index]))
            {
                index++;
            }

            while (index < text.Length && char.IsWhiteSpace(text[index]))
            {
                index++;
            }

            return index > start && index < text.Length && text[index] == '=';
        }
    }

    /// <summary>Exige texto sem caracteres invisíveis: formatação Unicode (Cf, inclusive os de direção usados no Trojan Source, CVE-2021-42574) e controles, exceto tabulação e quebras de linha.</summary>
    internal sealed class NoInvisibleCharsRule<T> : CharacterRule<T>
    {
        internal static NoInvisibleCharsRule<T> Instance { get; } = new NoInvisibleCharsRule<T>();

        public override string Code => SecurityErrorCodes.NoInvisibleChars;

        public override string DefaultMessage => RuleMessages.SecurityNoInvisibleChars;

        protected override bool Accepts(char character) =>
            character == '\t' || character == '\n' || character == '\r'
            || (!char.IsControl(character) && char.GetUnicodeCategory(character) != System.Globalization.UnicodeCategory.Format);
    }

    /// <summary>Exige nome de arquivo seguro em qualquer sistema: sem caminho, sem <c>..</c>, sem caracteres inválidos do Windows e sem nomes reservados.</summary>
    internal sealed class SafeFileNameRule<T> : Rule<T, string?>
    {
        private const string InvalidCharacters = "<>:\"/\\|?*";

        private static readonly HashSet<string> Reserved = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "CON", "PRN", "AUX", "NUL",
            "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
            "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9",
        };

        internal static SafeFileNameRule<T> Instance { get; } = new SafeFileNameRule<T>();

        public override string Code => SecurityErrorCodes.SafeFileName;

        public override string DefaultMessage => RuleMessages.SecuritySafeFileName;

        protected override bool IsValid(T instance, string? value)
        {
            var name = value!;
            if (name.Length == 0 || name.Length > 255 || TextSearch.Contains(name, "..", StringComparison.Ordinal) || name[name.Length - 1] == '.' || char.IsWhiteSpace(name[name.Length - 1]))
            {
                return false;
            }

            foreach (var character in name)
            {
                if (char.IsControl(character) || TextSearch.Contains(InvalidCharacters, character))
                {
                    return false;
                }
            }

            return !Reserved.Contains(name.Split('.')[0]);
        }
    }

    /// <summary>Exige que os bytes iniciais correspondam a um dos tipos de arquivo aceitos.</summary>
    internal sealed class FileSignatureRule<T> : Rule<T, byte[]?>
    {
        private readonly FileType types;
        private readonly FileSignature[] signatures;

        internal FileSignatureRule(FileType types)
        {
            if ((types & FileType.All) == FileType.None)
            {
                throw new ArgumentException(RuleMessages.EmptyList, nameof(types));
            }

            this.types = types;
            signatures = FileSignatures.For(types);
        }

        public override string Code => SecurityErrorCodes.FileSignature;

        public override string DefaultMessage => RuleMessages.SecurityFileSignature;

        protected override bool IsValid(T instance, byte[]? value)
        {
            foreach (var signature in signatures)
            {
                if (signature.Matches(value!))
                {
                    return true;
                }
            }

            return false;
        }

        protected override RuleOutcome Describe(T instance, byte[]? value) => RuleOutcome.Invalid().WithArgument("compare", (types & FileType.All).ToString());
    }

    /// <summary>Assinatura (número mágico) de um tipo de arquivo.</summary>
    internal sealed class FileSignature
    {
        private readonly byte[][] prefixes;

        internal FileSignature(FileType type, params byte[][] prefixes)
        {
            Type = type;
            this.prefixes = prefixes;
        }

        internal FileType Type { get; }

        internal bool Matches(byte[] content)
        {
            foreach (var prefix in prefixes)
            {
                if (StartsWith(content, prefix))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool StartsWith(byte[] content, byte[] prefix)
        {
            if (content.Length < prefix.Length)
            {
                return false;
            }

            for (var index = 0; index < prefix.Length; index++)
            {
                if (content[index] != prefix[index])
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>Assinaturas conhecidas, pela especificação de cada formato.</summary>
    internal static class FileSignatures
    {
        /// <summary>Assinaturas dos tipos pedidos. Montadas a cada regra criada, não em campo estático.</summary>
        internal static FileSignature[] For(FileType types)
        {
            var all = new[]
            {
                new FileSignature(FileType.Pdf, new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D }),
                new FileSignature(FileType.Png, new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
                new FileSignature(FileType.Jpeg, new byte[] { 0xFF, 0xD8, 0xFF }),
                new FileSignature(FileType.Zip, new byte[] { 0x50, 0x4B, 0x03, 0x04 }, new byte[] { 0x50, 0x4B, 0x05, 0x06 }),
                new FileSignature(FileType.Xml, new byte[] { 0x3C, 0x3F, 0x78, 0x6D, 0x6C }, new byte[] { 0xEF, 0xBB, 0xBF, 0x3C, 0x3F, 0x78, 0x6D, 0x6C }),
            };
            var selected = new List<FileSignature>();
            foreach (var signature in all)
            {
                if ((types & signature.Type) == signature.Type)
                {
                    selected.Add(signature);
                }
            }

            return selected.ToArray();
        }
    }

    /// <summary>Exige conteúdo com no máximo <c>max</c> bytes.</summary>
    internal sealed class MaxSizeRule<T> : Rule<T, byte[]?>
    {
        private readonly long max;

        internal MaxSizeRule(long max) => this.max = max < 0 ? throw new ArgumentOutOfRangeException(nameof(max), max, RuleMessages.NegativeArgument) : max;

        public override string Code => SecurityErrorCodes.MaxSize;

        public override string DefaultMessage => RuleMessages.SecurityMaxSize;

        protected override bool IsValid(T instance, byte[]? value) => value!.Length <= max;

        protected override RuleOutcome Describe(T instance, byte[]? value) => RuleOutcome.Invalid().WithArgument("max", max).WithArgument("length", value!.Length);
    }
}
