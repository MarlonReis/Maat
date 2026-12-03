using MaatLib.Tax;
using MaatLib.Tax.Confaz;
using MaatLib.Tax.Internal;
using MaatLib.Tax.Sefaz;
using System;

namespace MaatLib
{
    /// <summary>Regras do CONFAZ: CFOP e coerência com o destino, CEST e NCM, FCI e códigos de ajuste da apuração do ICMS.</summary>
    /// <remarks>Módulo Maat.Tax. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado.</remarks>
    public static class ConfazRules
    {
        /// <summary>Exige CFOP existente na tabela (4 dígitos, com ou sem ponto).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CfopErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CfopErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Ajuste SINIEF 07/2001 e alterações. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Cfop).Cfop().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cfop<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.Cfop<T>(), message, code);

        /// <summary>Exige CFOP existente na tabela (4 dígitos, com ou sem ponto).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CfopErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CfopErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Ajuste SINIEF 07/2001 e alterações. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Cfop).Cfop().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cfop<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.Cfop<T>(), message, code);

        /// <summary>Exige CFOP cuja abrangência (1/5 interna, 2/6 interestadual, 3/7 exterior) corresponde às UFs da operação.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="origin">Função que devolve a UF do emitente.</param>
        /// <param name="destination">Função que devolve a UF do destinatário, ou <c>EX</c> para o exterior.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CfopErrorCodes.Destination"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CfopErrorCodes.Destination"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="origin"/> ou <paramref name="destination"/> é nulo.</exception>
        /// <remarks>Ajuste SINIEF 07/2001. UF de destino <c>EX</c> indica exterior; UFs iguais, operação interna. Quando alguma UF é nula, a regra não se aplica. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Cfop).Cfop().CompatibleWithDestination(x =&gt; x.IssuerState, x =&gt; x.RecipientState).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> CompatibleWithDestination<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> origin, Func<T, string?> destination, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.CfopDestination<T>(origin, destination), message, code);

        /// <summary>Exige CFOP cuja abrangência (1/5 interna, 2/6 interestadual, 3/7 exterior) corresponde às UFs da operação.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="origin">Função que devolve a UF do emitente.</param>
        /// <param name="destination">Função que devolve a UF do destinatário, ou <c>EX</c> para o exterior.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CfopErrorCodes.Destination"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CfopErrorCodes.Destination"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="origin"/>, <paramref name="destination"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Ajuste SINIEF 07/2001. UF de destino <c>EX</c> indica exterior; UFs iguais, operação interna. Quando alguma UF é nula, a regra não se aplica. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Cfop).Cfop().CompatibleWithDestination(x =&gt; x.IssuerState, x =&gt; x.RecipientState).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> CompatibleWithDestination<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> origin, Func<T, string?> destination, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.CfopDestination<T>(origin, destination), message, code);

        /// <summary>Exige CFOP cuja abrangência corresponde ao destino da operação (<c>idDest</c> da NF-e).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="destination">Função que devolve o destino da operação (<c>idDest</c>); quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CfopErrorCodes.Destination"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CfopErrorCodes.Destination"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="destination"/> é nulo.</exception>
        /// <remarks>Ajuste SINIEF 07/2001 e MOC da NF-e (regra de validação do CFOP × idDest). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Cfop).CompatibleWithDestination(x =&gt; x.Destination).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> CompatibleWithDestination<T>(this IRuleBuilder<T, string?> builder, Func<T, OperationScope?> destination, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.CfopDestination<T>(destination), message, code);

        /// <summary>Exige CFOP cuja abrangência corresponde ao destino da operação (<c>idDest</c> da NF-e).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="destination">Função que devolve o destino da operação (<c>idDest</c>); quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CfopErrorCodes.Destination"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CfopErrorCodes.Destination"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="destination"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Ajuste SINIEF 07/2001 e MOC da NF-e (regra de validação do CFOP × idDest). Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Cfop).CompatibleWithDestination(x =&gt; x.Destination).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> CompatibleWithDestination<T>(this IRuleBuilder<T, string?> builder, Func<T, OperationScope?> destination, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.CfopDestination<T>(destination), message, code);

        /// <summary>Exige CEST existente (7 dígitos, com ou sem máscara).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CestErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CestErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Convênio ICMS 142/2018, Anexos II a XXVI. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Cest).When(x =&gt; x.HasSt).Cest().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cest<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.Cest<T>(), message, code);

        /// <summary>Exige CEST existente (7 dígitos, com ou sem máscara).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CestErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CestErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Convênio ICMS 142/2018, Anexos II a XXVI. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Cest).When(x =&gt; x.HasSt).Cest().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cest<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.Cest<T>(), message, code);

        /// <summary>Exige CEST vinculado à NCM do item. CEST inexistente não é conferido aqui (combine com <c>Cest</c>).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="ncm">Função que devolve a NCM do item; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CestErrorCodes.NcmMismatch"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CestErrorCodes.NcmMismatch"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="ncm"/> é nulo.</exception>
        /// <remarks>Convênio ICMS 142/2018, cláusula sexta. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Cest).Cest().MatchesNcm(x =&gt; x.Ncm).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MatchesNcm<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> ncm, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.CestMatchesNcm<T>(ncm), message, code);

        /// <summary>Exige CEST vinculado à NCM do item. CEST inexistente não é conferido aqui (combine com <c>Cest</c>).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="ncm">Função que devolve a NCM do item; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CestErrorCodes.NcmMismatch"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CestErrorCodes.NcmMismatch"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="ncm"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Convênio ICMS 142/2018, cláusula sexta. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Cest).Cest().MatchesNcm(x =&gt; x.Ncm).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MatchesNcm<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> ncm, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.CestMatchesNcm<T>(ncm), message, code);

        /// <summary>Exige número de FCI no formato GUID em maiúsculas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IcmsErrorCodes.ImportContentSheet"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IcmsErrorCodes.ImportContentSheet"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Ajuste SINIEF 19/2012 e campo <c>nFCI</c> da NF-e. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Fci).ImportContentSheet().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ImportContentSheet<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.ImportContentSheet<T>(), message, code);

        /// <summary>Exige número de FCI no formato GUID em maiúsculas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IcmsErrorCodes.ImportContentSheet"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IcmsErrorCodes.ImportContentSheet"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Ajuste SINIEF 19/2012 e campo <c>nFCI</c> da NF-e. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Fci).ImportContentSheet().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> ImportContentSheet<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.ImportContentSheet<T>(), message, code);

        /// <summary>Exige o número da FCI quando a origem da mercadoria é 3, 5 ou 8 (conteúdo de importação calculado).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="origin">Função que devolve a origem da mercadoria.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IcmsErrorCodes.ImportContentSheetRequired"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IcmsErrorCodes.ImportContentSheetRequired"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="origin"/> é nulo.</exception>
        /// <remarks>Ajuste SINIEF 19/2012, cláusula sétima. Nulo, vazio ou só espaços contam como ausente.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Fci).RequiredForOrigin(x =&gt; x.Origin).ImportContentSheet().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> RequiredForOrigin<T>(this IRuleBuilder<T, string?> builder, Func<T, IcmsOrigin?> origin, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.FciRequiredForOrigin<T>(origin), message, code);

        /// <summary>Exige o número da FCI quando a origem da mercadoria é 3, 5 ou 8 (conteúdo de importação calculado).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="origin">Função que devolve a origem da mercadoria.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IcmsErrorCodes.ImportContentSheetRequired"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IcmsErrorCodes.ImportContentSheetRequired"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="origin"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Ajuste SINIEF 19/2012, cláusula sétima. Nulo, vazio ou só espaços contam como ausente.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(item).Field(x =&gt; x.Fci).RequiredForOrigin(x =&gt; x.Origin).ImportContentSheet().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> RequiredForOrigin<T>(this IRuleBuilder<T, string?> builder, Func<T, IcmsOrigin?> origin, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.FciRequiredForOrigin<T>(origin), message, code);

        /// <summary>Exige código de ajuste da apuração do ICMS bem formado e da UF informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="state">Função que devolve a sigla da UF; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IcmsErrorCodes.AdjustmentCode"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IcmsErrorCodes.AdjustmentCode"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="state"/> é nulo.</exception>
        /// <remarks>Guia Prático da EFD ICMS/IPI, Tabela 5.1.1. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(adjustment).Field(x =&gt; x.Code).IcmsAdjustmentCode(x =&gt; x.State).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IcmsAdjustmentCode<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> state, string? message = null, string? code = null)
            => Apply.Rule(builder, TaxRules.IcmsAdjustmentCode<T>(state), message, code);

        /// <summary>Exige código de ajuste da apuração do ICMS bem formado e da UF informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="state">Função que devolve a sigla da UF; quando ela devolve nulo, a regra não se aplica.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IcmsErrorCodes.AdjustmentCode"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IcmsErrorCodes.AdjustmentCode"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="state"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Guia Prático da EFD ICMS/IPI, Tabela 5.1.1. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(adjustment).Field(x =&gt; x.Code).IcmsAdjustmentCode(x =&gt; x.State).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IcmsAdjustmentCode<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> state, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, TaxRules.IcmsAdjustmentCode<T>(state), message, code);
    }
}
