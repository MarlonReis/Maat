using System;
using MaatLib.Identity;
using MaatLib.Identity.Internal;

namespace MaatLib
{
    /// <summary>Regras dos outros cadastros da Receita Federal: CAEPF, CNO, CIB e CNAE.</summary>
    /// <remarks>Namespace <c>MaatLib.Identity.RfbRegistries</c>. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado.</remarks>
    public static class RfbRegistryRules
    {
        /// <summary>Exige CAEPF válido (14 dígitos e DV).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CaepfErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CaepfErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>IN RFB 1.828/2018. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(employer).Field(x => x.Caepf).Caepf().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Caepf<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, CaepfRule<T>(), message, code);

        /// <summary>Exige CAEPF válido (14 dígitos e DV).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CaepfErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CaepfErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>IN RFB 1.828/2018. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(employer).Field(x => x.Caepf).Caepf().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Caepf<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, CaepfRule<T>(), message, code);

        /// <summary>Exige CNO (ou matrícula CEI) válido (12 dígitos e DV).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnoErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnoErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>IN RFB 1.845/2018. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(work).Field(x => x.Cno).Cno().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cno<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, CnoRule<T>(), message, code);

        /// <summary>Exige CNO (ou matrícula CEI) válido (12 dígitos e DV).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnoErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnoErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>IN RFB 1.845/2018. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(work).Field(x => x.Cno).Cno().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cno<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, CnoRule<T>(), message, code);

        /// <summary>Exige CIB (antigo NIRF) do imóvel rural válido (8 dígitos e DV).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CibErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CibErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>CAFIR da Receita Federal. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(property).Field(x => x.Cib).Cib().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cib<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, CibRule<T>(), message, code);

        /// <summary>Exige CIB (antigo NIRF) do imóvel rural válido (8 dígitos e DV).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CibErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CibErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>CAFIR da Receita Federal. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(property).Field(x => x.Cib).Cib().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cib<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, CibRule<T>(), message, code);

        /// <summary>Exige subclasse CNAE 2.3 existente, com ou sem máscara (<c>6201-5/01</c>).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnaeErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnaeErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>CNAE 2.3 (CONCLA/IBGE). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x => x.MainActivity).Required().Cnae().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cnae<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, CnaeRule<T>(), message, code);

        /// <summary>Exige subclasse CNAE 2.3 existente, com ou sem máscara (<c>6201-5/01</c>).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CnaeErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CnaeErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>CNAE 2.3 (CONCLA/IBGE). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x => x.MainActivity).Required().Cnae().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cnae<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, CnaeRule<T>(), message, code);

        private static TextRule<T> CaepfRule<T>()
            => new TextRule<T>(CaepfErrorCodes.Invalid, () => IdentityMessages.CaepfInvalid, Identity.RfbRegistries.Caepf.IsValid);

        private static TextRule<T> CnoRule<T>()
            => new TextRule<T>(CnoErrorCodes.Invalid, () => IdentityMessages.CnoInvalid, Identity.RfbRegistries.Cno.IsValid);

        private static TextRule<T> CibRule<T>()
            => new TextRule<T>(CibErrorCodes.Invalid, () => IdentityMessages.CibInvalid, Identity.RfbRegistries.Cib.IsValid);

        private static TextRule<T> CnaeRule<T>()
            => new TextRule<T>(CnaeErrorCodes.Invalid, () => IdentityMessages.CnaeInvalid, value => Identity.RfbRegistries.Cnae.IsValid(value));
    }
}
