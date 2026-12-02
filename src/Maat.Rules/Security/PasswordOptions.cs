using System;

namespace MaatLib.Rules.Security
{
    /// <summary>Política de senha forte usada por <c>StrongPassword</c>. Imutável.</summary>
    /// <remarks>O padrão segue as recomendações usuais (OWASP ASVS 2.1): 8 caracteres, quatro classes e sem sequências de 4 ou mais.</remarks>
    /// <example>
    /// <code>
    /// var policy = new PasswordOptions(minLength: 12, requireSymbol: false);
    /// Maat.For(user).Field(x =&gt; x.Password).Required().StrongPassword(policy, x =&gt; x.Login).Validate();
    /// </code>
    /// </example>
    public sealed class PasswordOptions
    {
        /// <summary>Cria a política.</summary>
        /// <param name="minLength">Tamanho mínimo, maior que zero.</param>
        /// <param name="requireUppercase">Exige letra maiúscula.</param>
        /// <param name="requireLowercase">Exige letra minúscula.</param>
        /// <param name="requireDigit">Exige dígito.</param>
        /// <param name="requireSymbol">Exige símbolo (nem letra, nem dígito, nem espaço).</param>
        /// <param name="maxSequenceLength">Maior sequência aceita de caracteres repetidos ou consecutivos, como <c>aaa</c> ou <c>123</c>. Zero desliga a verificação.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="minLength"/> não é positivo ou <paramref name="maxSequenceLength"/> é negativo.</exception>
        public PasswordOptions(int minLength = 8, bool requireUppercase = true, bool requireLowercase = true, bool requireDigit = true, bool requireSymbol = true, int maxSequenceLength = 3)
        {
            MinLength = minLength < 1 ? throw new ArgumentOutOfRangeException(nameof(minLength), minLength, Internal.RuleMessages.PositiveArgument) : minLength;
            MaxSequenceLength = maxSequenceLength < 0 ? throw new ArgumentOutOfRangeException(nameof(maxSequenceLength), maxSequenceLength, Internal.RuleMessages.NegativeArgument) : maxSequenceLength;
            RequireUppercase = requireUppercase;
            RequireLowercase = requireLowercase;
            RequireDigit = requireDigit;
            RequireSymbol = requireSymbol;
        }

        /// <summary>Política padrão: 8 caracteres, maiúscula, minúscula, dígito, símbolo e sequências de até 3.</summary>
        public static PasswordOptions Default { get; } = new PasswordOptions();

        /// <summary>Tamanho mínimo, no marcador <c>{min}</c>.</summary>
        public int MinLength { get; }

        /// <summary>Exige letra maiúscula.</summary>
        public bool RequireUppercase { get; }

        /// <summary>Exige letra minúscula.</summary>
        public bool RequireLowercase { get; }

        /// <summary>Exige dígito.</summary>
        public bool RequireDigit { get; }

        /// <summary>Exige símbolo.</summary>
        public bool RequireSymbol { get; }

        /// <summary>Maior sequência aceita de caracteres repetidos ou consecutivos. Zero desliga a verificação.</summary>
        public int MaxSequenceLength { get; }
    }
}
