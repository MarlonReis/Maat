using System;
using VeritasLib.Rules;

namespace VeritasLib
{
    /// <summary>Regras de documentos de cadastro da Receita Federal.</summary>
    /// <remarks>
    /// Toda regra aceita a mensagem como parâmetro opcional, com os marcadores <c>{field}</c>, <c>{value}</c>, <c>{compare}</c>,
    /// <c>{min}</c> e <c>{max}</c>, ou uma função que monta a mensagem a partir do objeto, e um código opcional que substitui o padrão.
    /// </remarks>
    public static class DocumentRuleExtensions
    {
        /// <summary>Exige CPF válido, com ou sem máscara, como <c>529.982.247-25</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Cpf"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>IN RFB 2.172/2024: 11 dígitos, sem todos iguais, com os dois dígitos verificadores do módulo 11 (pesos 10 a 2 e 11 a 2). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> Cpf<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule<T, string?>(builder, CpfRule<T>.Instance, message, code);

        /// <summary>Exige CPF válido, com ou sem máscara, como <c>529.982.247-25</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Cpf"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>IN RFB 2.172/2024: 11 dígitos, sem todos iguais, com os dois dígitos verificadores do módulo 11 (pesos 10 a 2 e 11 a 2). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> Cpf<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule<T, string?>(builder, CpfRule<T>.Instance, message, code);

        /// <summary>Exige CNPJ válido, numérico ou alfanumérico, com ou sem máscara, como <c>12.ABC.345/01DE-35</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Cnpj"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>IN RFB 2.119/2022 e IN RFB 2.229/2024 (CNPJ alfanumérico, a partir de julho de 2026): 12 caracteres alfanuméricos e 2 dígitos verificadores do módulo 11 (pesos 2 a 9), com cada caractere valendo seu código ASCII menos 48. Letras minúsculas são aceitas. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> Cnpj<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule<T, string?>(builder, CnpjRule<T>.Instance, message, code);

        /// <summary>Exige CNPJ válido, numérico ou alfanumérico, com ou sem máscara, como <c>12.ABC.345/01DE-35</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CoreErrorCodes.Cnpj"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>IN RFB 2.119/2022 e IN RFB 2.229/2024 (CNPJ alfanumérico, a partir de julho de 2026): 12 caracteres alfanuméricos e 2 dígitos verificadores do módulo 11 (pesos 2 a 9), com cada caractere valendo seu código ASCII menos 48. Letras minúsculas são aceitas. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        public static IRuleBuilder<T, string?> Cnpj<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule<T, string?>(builder, CnpjRule<T>.Instance, message, code);
    }
}
