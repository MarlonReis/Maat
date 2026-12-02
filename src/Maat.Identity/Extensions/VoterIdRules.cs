using System;
using MaatLib.Identity;
using MaatLib.Identity.Internal;
using MaatLib.Identity.Electoral;

namespace MaatLib
{
    /// <summary>Regras do título de eleitor: número, zona, seção, situação e quitação.</summary>
    /// <remarks>Namespace <c>MaatLib.Identity.Electoral</c>. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado.</remarks>
    public static class VoterIdRules
    {
        /// <summary>Exige título de eleitor válido (12 dígitos, UF de 01 a 28 e DV).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="VoterIdErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="VoterIdErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Resolução TSE 21.538/2003. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(person).Field(x => x.VoterId).VoterId().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> VoterId<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, VoterIdRule<T>(), message, code);

        /// <summary>Exige título de eleitor válido (12 dígitos, UF de 01 a 28 e DV).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="VoterIdErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="VoterIdErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Resolução TSE 21.538/2003. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(person).Field(x => x.VoterId).VoterId().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> VoterId<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, VoterIdRule<T>(), message, code);

        /// <summary>Exige zona eleitoral com 1 a 4 dígitos, diferente de zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="VoterIdErrorCodes.Zone"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="VoterIdErrorCodes.Zone"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Cadastro Eleitoral do TSE. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(person).Field(x => x.Zone).ElectoralZone().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ElectoralZone<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, ElectoralZoneRule<T>(), message, code);

        /// <summary>Exige zona eleitoral com 1 a 4 dígitos, diferente de zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="VoterIdErrorCodes.Zone"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="VoterIdErrorCodes.Zone"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Cadastro Eleitoral do TSE. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(person).Field(x => x.Zone).ElectoralZone().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ElectoralZone<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, ElectoralZoneRule<T>(), message, code);

        /// <summary>Exige seção eleitoral com 1 a 4 dígitos, diferente de zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="VoterIdErrorCodes.Section"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="VoterIdErrorCodes.Section"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Cadastro Eleitoral do TSE. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(person).Field(x => x.Section).ElectoralSection().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ElectoralSection<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, ElectoralSectionRule<T>(), message, code);

        /// <summary>Exige seção eleitoral com 1 a 4 dígitos, diferente de zero.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="VoterIdErrorCodes.Section"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="VoterIdErrorCodes.Section"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Cadastro Eleitoral do TSE. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(person).Field(x => x.Section).ElectoralSection().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ElectoralSection<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, ElectoralSectionRule<T>(), message, code);

        /// <summary>Exige título de eleitor em situação regular.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="VoterIdErrorCodes.Status"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="VoterIdErrorCodes.Status"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Resolução TSE 23.659/2021. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(person).Field(x => x.VoterStatus).Regular().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, VoterStatus> Regular<T>(this IRuleBuilder<T, VoterStatus> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, RegularRule<T>(), message, code);

        /// <summary>Exige título de eleitor em situação regular.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="VoterIdErrorCodes.Status"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="VoterIdErrorCodes.Status"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Resolução TSE 23.659/2021. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(person).Field(x => x.VoterStatus).Regular().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, VoterStatus> Regular<T>(this IRuleBuilder<T, VoterStatus> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, RegularRule<T>(), message, code);

        /// <summary>Exige título de eleitor em situação regular.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="VoterIdErrorCodes.Status"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="VoterIdErrorCodes.Status"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Resolução TSE 23.659/2021. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(person).Field(x => x.VoterStatus).Regular().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, VoterStatus?> Regular<T>(this IRuleBuilder<T, VoterStatus?> builder, string? message = null, string? code = null)
            => Apply.Nullable(builder, RegularRule<T>(), message, code);

        /// <summary>Exige título de eleitor em situação regular.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="VoterIdErrorCodes.Status"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="VoterIdErrorCodes.Status"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Resolução TSE 23.659/2021. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(person).Field(x => x.VoterStatus).Regular().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, VoterStatus?> Regular<T>(this IRuleBuilder<T, VoterStatus?> builder, Func<T, string> message, string? code = null)
            => Apply.Nullable(builder, RegularRule<T>(), message, code);

        /// <summary>Exige título regular e eleitor quite com a Justiça Eleitoral.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="VoterIdErrorCodes.Clearance"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="VoterIdErrorCodes.Clearance"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Código Eleitoral, art. 7º. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(candidate).Field(x => x.Registration).Required().ElectoralClearance().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, VoterRegistration?> ElectoralClearance<T>(this IRuleBuilder<T, VoterRegistration?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, ElectoralClearanceRule<T>(), message, code);

        /// <summary>Exige título regular e eleitor quite com a Justiça Eleitoral.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="VoterIdErrorCodes.Clearance"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="VoterIdErrorCodes.Clearance"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Código Eleitoral, art. 7º. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(candidate).Field(x => x.Registration).Required().ElectoralClearance().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, VoterRegistration?> ElectoralClearance<T>(this IRuleBuilder<T, VoterRegistration?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, ElectoralClearanceRule<T>(), message, code);

        private static TextRule<T> VoterIdRule<T>()
            => new TextRule<T>(VoterIdErrorCodes.Invalid, () => IdentityMessages.VoterIdInvalid, Identity.Electoral.VoterId.IsValid);

        private static TextRule<T> ElectoralZoneRule<T>()
            => new TextRule<T>(VoterIdErrorCodes.Zone, () => IdentityMessages.VoterIdZone, IsElectoralNumber);

        private static TextRule<T> ElectoralSectionRule<T>()
            => new TextRule<T>(VoterIdErrorCodes.Section, () => IdentityMessages.VoterIdSection, IsElectoralNumber);

        private static ValueRule<T, VoterStatus> RegularRule<T>()
            => new ValueRule<T, VoterStatus>(VoterIdErrorCodes.Status, () => IdentityMessages.VoterIdStatus, status => status == VoterStatus.Regular);

        private static ClearanceRule<T> ElectoralClearanceRule<T>()
            => new ClearanceRule<T>();

        private static bool IsElectoralNumber(string value) =>
            value.Length >= 1 && value.Length <= 4 && Chars.AreDigits(value, value.Length) && value.Trim('0').Length > 0;
    }
}
