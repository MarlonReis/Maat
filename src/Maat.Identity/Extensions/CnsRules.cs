using System;
using MaatLib.Identity;
using MaatLib.Identity.Internal;

namespace MaatLib
{
    /// <summary>Regras do Cartão Nacional de Saúde.</summary>
    /// <remarks>Namespace <c>MaatLib.Identity.Health</c>. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado.</remarks>
    public static class CnsRules
    {
        /// <summary>Exige CNS válido: 15 dígitos, tipo definitivo ou provisório e soma ponderada múltipla de 11.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnsErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnsErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Portaria GM/MS 940/2011. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(patient).Field(x => x.Cns).Cns().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cns<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, CnsRule<T>(), message, code);

        /// <summary>Exige CNS válido: 15 dígitos, tipo definitivo ou provisório e soma ponderada múltipla de 11.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnsErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnsErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Portaria GM/MS 940/2011. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(patient).Field(x => x.Cns).Cns().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cns<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, CnsRule<T>(), message, code);

        private static TextRule<T> CnsRule<T>()
            => new TextRule<T>(CnsErrorCodes.Invalid, () => IdentityMessages.CnsInvalid, Identity.Health.Cns.IsValid);
    }
}
