using System;
using MaatLib.Rules;
using MaatLib.Rules.Conversion;
using MaatLib.Rules.Internal;

namespace MaatLib
{
    /// <summary>Regras de tipos e conversão: valor lógico em texto e conversão encadeada para outro tipo, sempre com cultura explícita.</summary>
    /// <remarks>
    /// Conversões nunca usam a cultura da thread: o conversor recebe a cultura ou os formatos (veja <see cref="Converters"/>).
    /// <para>Toda regra tem duas sobrecargas: mensagem opcional com marcadores (<c>{field}</c>, <c>{value}</c>, <c>{compare}</c>, <c>{min}</c>,
    /// <c>{max}</c>) e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são métodos de extensão
    /// tipados pelo campo: o compilador impede combinações erradas.</para>
    /// </remarks>
    public static class ConversionRules
    {
        /// <summary>Exige valor lógico: <c>true</c>/<c>false</c>, <c>sim</c>/<c>não</c>, <c>S</c>/<c>N</c> ou <c>1</c>/<c>0</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ConversionErrorCodes.Boolean"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ConversionErrorCodes.Boolean"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Não diferencia maiúsculas e acentos (<c>NAO</c> e <c>Não</c> valem). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(form).Field(x =&gt; x.Active).IsBoolean().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IsBoolean<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, IsBooleanRule<T>.Instance, message, code);

        /// <summary>Exige valor lógico: <c>true</c>/<c>false</c>, <c>sim</c>/<c>não</c>, <c>S</c>/<c>N</c> ou <c>1</c>/<c>0</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ConversionErrorCodes.Boolean"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="ConversionErrorCodes.Boolean"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Não diferencia maiúsculas e acentos (<c>NAO</c> e <c>Não</c> valem). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(form).Field(x =&gt; x.Active).IsBoolean().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IsBoolean<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, IsBooleanRule<T>.Instance, message, code);

        /// <summary>Exige texto conversível para <typeparamref name="TTarget"/> e aplica as regras seguintes ao valor convertido.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TTarget">Tipo de destino da conversão.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="converter">Conversor com cultura explícita, como <c>Converters.Int32(CultureInfo.InvariantCulture)</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ConversionErrorCodes.Invalid"/>.</param>
        /// <returns>Um construtor do tipo de destino para as regras seguintes. Quando o texto não converte, a validação devolve o erro <see cref="ConversionErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="converter"/> é nulo.</exception>
        /// <remarks>O nome do tipo de destino fica em <c>{compare}</c>. As regras seguintes são as do tipo de destino, como <c>GreaterThan</c> em um <c>int</c>; texto que não converte não chega até elas. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(form).Field(x =&gt; x.Quantity).ConvertTo(Converters.Int32(CultureInfo.InvariantCulture)).GreaterThan(0).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TTarget> ConvertTo<T, TTarget>(this IRuleBuilder<T, string?> builder, IValueConverter<TTarget> converter, string? message = null, string? code = null)
            => new ConvertedRuleBuilder<T, TTarget>(Apply.NotNull(builder).AddRule(new ConvertibleRule<T, TTarget>(Guard.NotNull(converter, nameof(converter))), message, code), converter);

        /// <summary>Exige texto conversível para <typeparamref name="TTarget"/> e aplica as regras seguintes ao valor convertido.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <typeparam name="TTarget">Tipo de destino da conversão.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="converter">Conversor com cultura explícita, como <c>Converters.Int32(CultureInfo.InvariantCulture)</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="ConversionErrorCodes.Invalid"/>.</param>
        /// <returns>Um construtor do tipo de destino para as regras seguintes. Quando o texto não converte, a validação devolve o erro <see cref="ConversionErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="converter"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>O nome do tipo de destino fica em <c>{compare}</c>. As regras seguintes são as do tipo de destino, como <c>GreaterThan</c> em um <c>int</c>; texto que não converte não chega até elas. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(form).Field(x =&gt; x.Quantity).ConvertTo(Converters.Int32(CultureInfo.InvariantCulture)).GreaterThan(0).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, TTarget> ConvertTo<T, TTarget>(this IRuleBuilder<T, string?> builder, IValueConverter<TTarget> converter, Func<T, string> message, string? code = null)
            => new ConvertedRuleBuilder<T, TTarget>(Apply.NotNull(builder).AddRule(new ConvertibleRule<T, TTarget>(Guard.NotNull(converter, nameof(converter))), message, code), converter);
    }
}
