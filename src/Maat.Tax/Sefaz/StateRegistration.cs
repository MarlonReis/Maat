using System;
using MaatLib.Tax.Internal;

namespace MaatLib.Tax.Sefaz
{
    /// <summary>Inscrição Estadual (IE) válida para uma UF, normalizada e com a máscara usual da UF.</summary>
    /// <remarks>
    /// Convênio ICMS 57/1995 (SINTEGRA) e normas de cada UF. Na NF-e, a IE do destinatário vai sem máscara no campo <c>IE</c>
    /// e o literal <c>ISENTO</c> não é mais aceito desde a versão 3.10: use o indicador <see cref="TaxpayerIndicator"/>.
    /// O literal <see cref="Exempt"/> continua aceito nos cadastros pela regra <c>StateRegistrationOrExempt</c>.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;StateRegistration&gt; ie = StateRegistration.Create("110.042.490.114", "SP");
    /// Maat.For(customer).Field(x =&gt; x.StateRegistration).StateRegistration(x =&gt; x.State).Validate();
    /// </code>
    /// </example>
    public sealed class StateRegistration : IEquatable<StateRegistration>
    {
        /// <summary>Literal usado nos cadastros para o contribuinte isento de inscrição.</summary>
        public const string Exempt = "ISENTO";

        private readonly IStateRegistrationValidator validator;

        private StateRegistration(IStateRegistrationValidator validator, string value)
        {
            this.validator = validator;
            Value = value;
        }

        /// <summary>UF da inscrição.</summary>
        public string State => validator.State;

        /// <summary>Valor normalizado, sem máscara.</summary>
        public string Value { get; }

        /// <summary>Compara duas inscrições pela UF e pelo valor.</summary>
        /// <param name="left">Primeira inscrição.</param>
        /// <param name="right">Segunda inscrição.</param>
        /// <returns><see langword="true"/> quando as duas são nulas ou iguais.</returns>
        public static bool operator ==(StateRegistration? left, StateRegistration? right) => left is null ? right is null : left.Equals(right);

        /// <summary>Compara duas inscrições pela UF e pelo valor.</summary>
        /// <param name="left">Primeira inscrição.</param>
        /// <param name="right">Segunda inscrição.</param>
        /// <returns><see langword="true"/> quando são diferentes.</returns>
        public static bool operator !=(StateRegistration? left, StateRegistration? right) => !(left == right);

        /// <summary>Valida a inscrição com as estratégias das 27 UFs.</summary>
        /// <param name="text">Inscrição com ou sem máscara.</param>
        /// <param name="state">Sigla da UF.</param>
        /// <returns>
        /// A inscrição; ou a falha <see cref="StateRegistrationErrorCodes.State"/>, <see cref="StateRegistrationErrorCodes.Format"/>,
        /// <see cref="StateRegistrationErrorCodes.Prefix"/> ou <see cref="StateRegistrationErrorCodes.CheckDigit"/>.
        /// </returns>
        public static Result<StateRegistration> Create(string? text, string? state) => Create(text, state, StateRegistrationValidators.Default);

        /// <summary>Valida a inscrição com o registro de estratégias informado.</summary>
        /// <param name="text">Inscrição com ou sem máscara.</param>
        /// <param name="state">Sigla da UF.</param>
        /// <param name="validators">Registro de estratégias.</param>
        /// <returns>A inscrição; ou as mesmas falhas de <see cref="Create(string, string)"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="validators"/> é nulo.</exception>
        public static Result<StateRegistration> Create(string? text, string? state, StateRegistrationValidators validators) =>
            Guard.NotNull(validators, nameof(validators)).For(state)
                .Bind(validator => validator.Validate(string.Concat(text, null)).Map(value => new StateRegistration(validator, value)));

        /// <summary>Indica se o texto é uma inscrição válida para a UF.</summary>
        /// <param name="text">Inscrição com ou sem máscara.</param>
        /// <param name="state">Sigla da UF.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string, string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text, string? state) => Create(text, state).IsSuccess;

        /// <summary>Indica se o texto é o literal <see cref="Exempt"/>, sem diferenciar caixa nem espaços nas pontas.</summary>
        /// <param name="text">Texto informado.</param>
        /// <returns><see langword="true"/> para <c>ISENTO</c>.</returns>
        public static bool IsExempt(string? text) => string.Equals(string.Concat(text, null).Trim(), Exempt, StringComparison.OrdinalIgnoreCase);

        /// <summary>Inscrição com a máscara usual da UF.</summary>
        /// <returns>Texto como <c>110.042.490.114</c>.</returns>
        public string Format() => validator.Format(Value);

        /// <summary>Compara com outra inscrição.</summary>
        /// <param name="other">Outra inscrição.</param>
        /// <returns><see langword="true"/> quando a UF e o valor são iguais.</returns>
        public bool Equals(StateRegistration? other) =>
            other is object && string.Equals(State, other.State, StringComparison.Ordinal) && string.Equals(Value, other.Value, StringComparison.Ordinal);

        /// <summary>Compara com outro objeto.</summary>
        /// <param name="obj">Outro objeto.</param>
        /// <returns><see langword="true"/> quando é uma inscrição igual.</returns>
        public override bool Equals(object? obj) => Equals(obj as StateRegistration);

        /// <summary>Código de hash do valor.</summary>
        /// <returns>O hash ordinal de <see cref="Value"/>.</returns>
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);

        /// <summary>Devolve a inscrição formatada.</summary>
        /// <returns>O mesmo que <see cref="Format"/>.</returns>
        public override string ToString() => Format();
    }
}
