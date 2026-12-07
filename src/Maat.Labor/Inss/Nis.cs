using System;
using MaatLib.Algorithms;
using MaatLib.Labor.Internal;
using MaatLib.Text;

namespace MaatLib.Labor.Inss
{
    /// <summary>NIT, PIS, PASEP ou NIS: número de identificação do trabalhador, com 11 dígitos e DV módulo 11.</summary>
    /// <remarks>
    /// O NIT (INSS), o PIS (Caixa), o PASEP (Banco do Brasil) e o NIS (Cadastro Único) compartilham a mesma numeração e o mesmo cálculo:
    /// os 10 primeiros dígitos recebem os pesos 3, 2, 9, 8, 7, 6, 5, 4, 3 e 2, o resto da soma por 11 é subtraído de 11, e os resultados 10 e 11
    /// viram 0 (Lei 7.998/1990, Decreto 3.048/1999, art. 18). No eSocial o número vai em <c>nisTrab</c> (S-2200, S-2300) e é conferido na
    /// qualificação cadastral contra o CNIS.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Nis&gt; nis = Nis.Create("120.50503.73-5");
    /// string formatted = nis.Value.Format(); // "120.50503.73-5"
    /// </code>
    /// </example>
    public sealed class Nis : IEquatable<Nis>
    {
        private const string Name = "NIS";
        private static readonly WeightSequence Weights = WeightSequence.Explicit(3, 2, 9, 8, 7, 6, 5, 4, 3, 2);
        private static readonly Modulo11Policy Policy = Modulo11Policy.Complement();

        private Nis(string value) => Value = value;

        /// <summary>Os 11 dígitos, sem máscara.</summary>
        public string Value { get; }

        /// <summary>Compara dois números pelo valor.</summary>
        /// <param name="left">Primeiro número.</param>
        /// <param name="right">Segundo número.</param>
        /// <returns><see langword="true"/> quando os dois têm o mesmo valor ou são nulos.</returns>
        public static bool operator ==(Nis? left, Nis? right) => left is null ? right is null : left.Equals(right);

        /// <summary>Compara dois números pelo valor.</summary>
        /// <param name="left">Primeiro número.</param>
        /// <param name="right">Segundo número.</param>
        /// <returns><see langword="true"/> quando os valores diferem.</returns>
        public static bool operator !=(Nis? left, Nis? right) => !(left == right);

        /// <summary>Cria o NIS a partir do texto, com ou sem máscara.</summary>
        /// <param name="text">Texto com 11 dígitos; pontos, hífen e espaços são ignorados.</param>
        /// <returns>
        /// Sucesso com o NIS; ou falha <see cref="NisErrorCodes.Format"/> (não tem 11 dígitos), <see cref="NisErrorCodes.RepeatedDigits"/>
        /// (todos os dígitos iguais) ou <see cref="NisErrorCodes.CheckDigit"/> (DV não confere).
        /// </returns>
        /// <remarks>Decreto 3.048/1999, art. 18; leiaute do eSocial S-1.3, campo <c>nisTrab</c>.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(worker).Field(x =&gt; x.Nis).Nis().Validate();
        /// </code>
        /// </example>
        public static Result<Nis> Create(string? text)
        {
            var value = Chars.Clean(text);
            if (!Chars.AreDigits(value, 11))
            {
                return Fail.Format<Nis>(NisErrorCodes.Format, Name, text, "11 dígitos");
            }

            if (Normalizer.IsRepeatedSequence(value))
            {
                return Fail.Repeated<Nis>(NisErrorCodes.RepeatedDigits, Name, text);
            }

            return CheckDigit(value.Substring(0, 10)) == value[10]
                ? Result.Success(new Nis(value))
                : Fail.CheckDigit<Nis>(NisErrorCodes.CheckDigit, Name, text);
        }

        /// <summary>Indica se o texto é um NIS válido.</summary>
        /// <param name="text">Texto com ou sem máscara.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Calcula o dígito verificador dos 10 primeiros dígitos.</summary>
        /// <param name="baseDigits">Os 10 primeiros dígitos, com ou sem máscara.</param>
        /// <returns>Sucesso com o DV, ou falha <see cref="NisErrorCodes.Format"/> quando a base não tem 10 dígitos.</returns>
        public static Result<char> ComputeCheckDigit(string? baseDigits)
        {
            var value = Chars.Clean(baseDigits);
            return Chars.AreDigits(value, 10)
                ? Result.Success(CheckDigit(value))
                : Fail.Format<char>(NisErrorCodes.Format, "número-base do " + Name, baseDigits, "10 dígitos");
        }

        /// <summary>Formata com a máscara usual <c>000.00000.00-0</c>.</summary>
        /// <returns>O número formatado.</returns>
        public string Format() => Masker.Apply(Value, "000.00000.00-0").Value;

        /// <summary>Compara com outro NIS pelo valor.</summary>
        /// <param name="other">Outro NIS.</param>
        /// <returns><see langword="true"/> quando os valores são iguais.</returns>
        public bool Equals(Nis? other) => other is not null && string.Equals(Value, other.Value, StringComparison.Ordinal);

        /// <inheritdoc/>
        public override bool Equals(object? obj) => Equals(obj as Nis);

        /// <inheritdoc/>
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);

        /// <summary>Devolve o número formatado.</summary>
        /// <returns>O mesmo que <see cref="Format"/>.</returns>
        public override string ToString() => Format();

        private static char CheckDigit(string ten) => Modulo11.ComputeDigit(ten, Weights, Policy).Value;
    }
}
