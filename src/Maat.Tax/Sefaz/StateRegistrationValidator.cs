using System;
using System.Globalization;
using System.Linq;
using MaatLib.Algorithms;
using MaatLib.Tax.Internal;
using MaatLib.Text;

namespace MaatLib.Tax.Sefaz
{
    /// <summary>
    /// Base das estratégias de Inscrição Estadual: confere os caracteres e o tamanho, os prefixos aceitos e, por fim, os dígitos verificadores.
    /// </summary>
    /// <remarks>
    /// Roteiro de crítica da IE publicado pelo SINTEGRA (Convênio ICMS 57/1995) e pelas SEFAZ de cada UF.
    /// As subclasses informam os tamanhos, os prefixos, a máscara e o cálculo dos dígitos. Para uma UF que mudar de regra,
    /// crie uma nova subclasse e registre-a em <see cref="StateRegistrationValidators"/>.
    /// </remarks>
    /// <example>
    /// <code>
    /// var registry = StateRegistrationValidators.Default.With(new MyNewSpRule());
    /// Maat.For(customer).Field(x =&gt; x.StateRegistration).StateRegistration(x =&gt; x.State, registry).Validate();
    /// </code>
    /// </example>
    public abstract class StateRegistrationValidator : IStateRegistrationValidator
    {
        private readonly int[] lengths;
        private readonly string[] prefixes;

        /// <summary>Inicializa a estratégia.</summary>
        /// <param name="state">Sigla da UF.</param>
        /// <param name="lengths">Tamanhos aceitos, em dígitos.</param>
        /// <param name="prefixes">Prefixos aceitos; vazio quando a UF não restringe o início.</param>
        /// <exception cref="ArgumentNullException">Algum argumento é nulo.</exception>
        protected StateRegistrationValidator(string state, int[] lengths, params string[] prefixes)
        {
            State = Guard.NotNull(state, nameof(state));
            this.lengths = Guard.NotNull(lengths, nameof(lengths));
            this.prefixes = Guard.NotNull(prefixes, nameof(prefixes));
        }

        /// <inheritdoc/>
        public string State { get; }

        /// <summary>Descrição dos formatos aceitos, usada na mensagem de erro (por exemplo, <c>8 ou 9 dígitos</c>).</summary>
        protected virtual string ExpectedFormat =>
            string.Join(" ou ", lengths.Select(length => length.ToString(CultureInfo.InvariantCulture))) + " dígitos";

        /// <inheritdoc/>
        /// <exception cref="ArgumentNullException"><paramref name="registration"/> é nulo.</exception>
        public Result<string> Validate(string registration)
        {
            var value = Chars.Clean(Guard.NotNull(registration, nameof(registration)));
            if (!HasValidLength(value))
            {
                return Fail.With<string>(StateRegistrationErrorCodes.Format, TaxMessages.StateRegistrationFormatCreate, registration, State, ExpectedFormat);
            }

            if (!HasValidPrefix(value))
            {
                return Fail.With<string>(StateRegistrationErrorCodes.Prefix, TaxMessages.StateRegistrationPrefixCreate, registration, State, string.Join(", ", prefixes));
            }

            return HasValidCheckDigits(value)
                ? Result.Success(value)
                : Fail.With<string>(StateRegistrationErrorCodes.CheckDigit, TaxMessages.StateRegistrationCheckDigitCreate, registration, State);
        }

        /// <inheritdoc/>
        /// <exception cref="ArgumentNullException"><paramref name="registration"/> é nulo.</exception>
        public string Format(string registration)
        {
            var value = Guard.NotNull(registration, nameof(registration));
            return Masker.Apply(value, MaskFor(value)).Match(masked => masked, _ => value);
        }

        /// <summary>Indica se o valor tem só dígitos e um dos tamanhos aceitos.</summary>
        private protected virtual bool HasValidLength(string value) => Array.IndexOf(lengths, value.Length) >= 0 && value.All(Chars.IsDigit);

        /// <summary>Indica se o valor começa com um dos prefixos aceitos (ou se a UF não restringe o início).</summary>
        private protected virtual bool HasValidPrefix(string value) =>
            prefixes.Length == 0 || prefixes.Any(prefix => value.StartsWith(prefix, StringComparison.Ordinal));

        /// <summary>Confere os dígitos verificadores.</summary>
        /// <param name="value">Valor com tamanho e prefixo já conferidos.</param>
        /// <returns><see langword="true"/> quando os dígitos conferem.</returns>
        protected abstract bool HasValidCheckDigits(string value);

        /// <summary>Máscara do Core (<c>0</c> dígito, <c>A</c> letra) para o valor informado.</summary>
        /// <param name="value">Valor normalizado.</param>
        /// <returns>A máscara.</returns>
        protected abstract string MaskFor(string value);

        /// <summary>Confere o dígito na posição informada (base zero), calculado sobre os dígitos anteriores pelo módulo 11 do Core.</summary>
        private protected static bool Matches(string value, int position, WeightSequence weights, Modulo11Policy policy) =>
            value[position] == Modulo11.ComputeDigit(value.Substring(0, position), weights, policy).Value;

        /// <summary>Converte um trecho do valor (só dígitos) em número inteiro.</summary>
        private protected static int Number(string value, int start, int length) =>
            int.Parse(value.Substring(start, length), NumberStyles.None, CultureInfo.InvariantCulture);

        /// <summary>Pesos de 2 a 9 a partir da direita (o ciclo usual do módulo 11).</summary>
        private protected static WeightSequence TwoToNine { get; } = WeightSequence.Cyclic(2, 9);

        /// <summary>Política usual: 11 menos o resto; restos 0 e 1 dão dígito 0.</summary>
        private protected static Modulo11Policy Usual { get; } = Modulo11Policy.Complement();
    }
}
