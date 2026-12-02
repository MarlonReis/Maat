using System;
using MaatLib.Identity;
using MaatLib.Identity.Internal;

namespace MaatLib
{
    /// <summary>Regras de GTIN, inclusive os campos cEAN e cEANTrib da NF-e.</summary>
    /// <remarks>Namespace <c>MaatLib.Identity.Gs1</c>. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado.</remarks>
    public static class GtinRules
    {
        /// <summary>Exige GTIN-8, 12, 13 ou 14 com dígito verificador correto.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="GtinErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="GtinErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>GS1 General Specifications. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(product).Field(x => x.Barcode).Gtin().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Gtin<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, GtinRule<T>(), message, code);

        /// <summary>Exige GTIN-8, 12, 13 ou 14 com dígito verificador correto.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="GtinErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="GtinErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>GS1 General Specifications. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(product).Field(x => x.Barcode).Gtin().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Gtin<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, GtinRule<T>(), message, code);

        /// <summary>Exige GTIN válido ou o literal <c>SEM GTIN</c>, como nos campos cEAN e cEANTrib da NF-e.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="GtinErrorCodes.Nfe"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="GtinErrorCodes.Nfe"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Regras de validação do MOC da NF-e. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x => x.Cean).Required().NfeGtin().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NfeGtin<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, NfeGtinRule<T>(), message, code);

        /// <summary>Exige GTIN válido ou o literal <c>SEM GTIN</c>, como nos campos cEAN e cEANTrib da NF-e.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="GtinErrorCodes.Nfe"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="GtinErrorCodes.Nfe"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Regras de validação do MOC da NF-e. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x => x.Cean).Required().NfeGtin().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NfeGtin<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, NfeGtinRule<T>(), message, code);

        /// <summary>Exige cEANTrib coerente com o cEAN: <c>SEM GTIN</c> nos dois ou GTIN nos dois.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="cean">Função que obtém o cEAN do item, como <c>x => x.Cean</c>. cEAN nulo não é conferido.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="GtinErrorCodes.TaxableMismatch"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="GtinErrorCodes.TaxableMismatch"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="cean"/> é nulo.</exception>
        /// <remarks>Regras de validação do MOC da NF-e. O cEAN vai para o marcador <c>{compare}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x => x.CeanTrib).NfeGtin().NfeTaxableGtin(x => x.Cean).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NfeTaxableGtin<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> cean, string? message = null, string? code = null)
            => Apply.Rule(builder, NfeTaxableGtinRule<T>(cean), message, code);

        /// <summary>Exige cEANTrib coerente com o cEAN: <c>SEM GTIN</c> nos dois ou GTIN nos dois.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="cean">Função que obtém o cEAN do item, como <c>x => x.Cean</c>. cEAN nulo não é conferido.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="GtinErrorCodes.TaxableMismatch"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="GtinErrorCodes.TaxableMismatch"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="cean"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Regras de validação do MOC da NF-e. O cEAN vai para o marcador <c>{compare}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x => x.CeanTrib).NfeGtin().NfeTaxableGtin(x => x.Cean).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NfeTaxableGtin<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> cean, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, NfeTaxableGtinRule<T>(cean), message, code);

        private static TextRule<T> GtinRule<T>()
            => new TextRule<T>(GtinErrorCodes.Invalid, () => IdentityMessages.GtinInvalid, Identity.Gs1.Gtin.IsValid);

        private static TextRule<T> NfeGtinRule<T>()
            => new TextRule<T>(GtinErrorCodes.Nfe, () => IdentityMessages.GtinNfe, Identity.Gs1.Gtin.IsValidForNfe);

        private static CompareTextRule<T> NfeTaxableGtinRule<T>(Func<T, string?> cean)
            => new CompareTextRule<T>(GtinErrorCodes.TaxableMismatch, () => IdentityMessages.GtinTaxableMismatch, Guard.NotNull(cean, nameof(cean)), (taxable, ean) => string.Equals(taxable, Identity.Gs1.Gtin.NoGtin, StringComparison.Ordinal) == string.Equals(ean, Identity.Gs1.Gtin.NoGtin, StringComparison.Ordinal));
    }
}
