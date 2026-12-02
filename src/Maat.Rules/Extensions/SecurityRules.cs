using System;
using MaatLib.Rules;
using MaatLib.Rules.Internal;
using MaatLib.Rules.Security;

namespace MaatLib
{
    /// <summary>Regras de segurança de entrada: senha forte, HTML e script em texto livre, caracteres invisíveis, nomes de arquivo e assinatura e tamanho de arquivos.</summary>
    /// <remarks>
    /// São uma camada de defesa na entrada; não substituem a codificação da saída nem as consultas parametrizadas.
    /// <para>Toda regra tem duas sobrecargas: mensagem opcional com marcadores (<c>{field}</c>, <c>{value}</c>, <c>{compare}</c>, <c>{min}</c>,
    /// <c>{max}</c>) e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são métodos de extensão
    /// tipados pelo campo: o compilador impede combinações erradas.</para>
    /// </remarks>
    public static class SecurityRules
    {
        /// <summary>Exige senha forte pela política padrão: 8 caracteres, maiúscula, minúscula, dígito, símbolo e sem sequências de 4 ou mais.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.StrongPassword"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.StrongPassword"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>O motivo da recusa fica em <c>{reason}</c> e o tamanho mínimo em <c>{min}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Password).Required().StrongPassword().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> StrongPassword<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, new StrongPasswordRule<T>(PasswordOptions.Default, _ => null), message, code);

        /// <summary>Exige senha forte pela política padrão: 8 caracteres, maiúscula, minúscula, dígito, símbolo e sem sequências de 4 ou mais.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.StrongPassword"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.StrongPassword"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>O motivo da recusa fica em <c>{reason}</c> e o tamanho mínimo em <c>{min}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Password).Required().StrongPassword().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> StrongPassword<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new StrongPasswordRule<T>(PasswordOptions.Default, _ => null), message, code);

        /// <summary>Exige senha forte conforme a política informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="options">Política de senha.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.StrongPassword"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.StrongPassword"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="options"/> é nulo.</exception>
        /// <remarks>O motivo da recusa fica em <c>{reason}</c> e o tamanho mínimo em <c>{min}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Password).StrongPassword(new PasswordOptions(minLength: 12)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> StrongPassword<T>(this IRuleBuilder<T, string?> builder, PasswordOptions options, string? message = null, string? code = null)
            => Apply.Rule(builder, new StrongPasswordRule<T>(options, _ => null), message, code);

        /// <summary>Exige senha forte conforme a política informada.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="options">Política de senha.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.StrongPassword"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.StrongPassword"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="options"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>O motivo da recusa fica em <c>{reason}</c> e o tamanho mínimo em <c>{min}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Password).StrongPassword(new PasswordOptions(minLength: 12)).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> StrongPassword<T>(this IRuleBuilder<T, string?> builder, PasswordOptions options, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new StrongPasswordRule<T>(options, _ => null), message, code);

        /// <summary>Exige senha forte conforme a política informada e sem conter o nome do usuário.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="options">Política de senha.</param>
        /// <param name="user">Função que lê o nome do usuário, que não pode aparecer na senha.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.StrongPassword"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.StrongPassword"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="options"/> ou <paramref name="user"/> é nulo.</exception>
        /// <remarks>O motivo da recusa fica em <c>{reason}</c> e o tamanho mínimo em <c>{min}</c>. A busca do usuário não diferencia maiúsculas e ignora espaços nas pontas. O nome é próprio (não é sobrecarga de <c>StrongPassword</c>) para não ficar ambíguo com a sobrecarga de mensagem dinâmica. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Password).StrongPasswordExcludingUser(PasswordOptions.Default, x =&gt; x.Login).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> StrongPasswordExcludingUser<T>(this IRuleBuilder<T, string?> builder, PasswordOptions options, Func<T, string?> user, string? message = null, string? code = null)
            => Apply.Rule(builder, new StrongPasswordRule<T>(options, user), message, code);

        /// <summary>Exige senha forte conforme a política informada e sem conter o nome do usuário.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="options">Política de senha.</param>
        /// <param name="user">Função que lê o nome do usuário, que não pode aparecer na senha.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.StrongPassword"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.StrongPassword"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="options"/>, <paramref name="user"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>O motivo da recusa fica em <c>{reason}</c> e o tamanho mínimo em <c>{min}</c>. A busca do usuário não diferencia maiúsculas e ignora espaços nas pontas. O nome é próprio (não é sobrecarga de <c>StrongPassword</c>) para não ficar ambíguo com a sobrecarga de mensagem dinâmica. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(user).Field(x =&gt; x.Password).StrongPasswordExcludingUser(PasswordOptions.Default, x =&gt; x.Login).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> StrongPasswordExcludingUser<T>(this IRuleBuilder<T, string?> builder, PasswordOptions options, Func<T, string?> user, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new StrongPasswordRule<T>(options, user), message, code);

        /// <summary>Exige texto sem marcação HTML, como <c>&lt;b&gt;</c>, <c>&lt;/p&gt;</c> ou <c>&lt;!--</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.NoHtml"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.NoHtml"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Não substitui a codificação da saída (encode) na hora de exibir o texto. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(upload).Field(x =&gt; x.Name).NoHtml().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NoHtml<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, NoHtmlRule<T>.Instance, message, code);

        /// <summary>Exige texto sem marcação HTML, como <c>&lt;b&gt;</c>, <c>&lt;/p&gt;</c> ou <c>&lt;!--</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.NoHtml"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.NoHtml"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Não substitui a codificação da saída (encode) na hora de exibir o texto. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(upload).Field(x =&gt; x.Name).NoHtml().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NoHtml<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, NoHtmlRule<T>.Instance, message, code);

        /// <summary>Exige texto sem script: tag <c>script</c>, esquemas <c>javascript:</c>, <c>vbscript:</c> e <c>data:text/html</c> e atributos <c>on...=</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.NoScript"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.NoScript"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Espaços e caracteres de controle são ignorados na busca, para pegar <c>java script:</c>. Não substitui a codificação da saída. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(upload).Field(x =&gt; x.Name).NoScript().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NoScript<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, NoScriptRule<T>.Instance, message, code);

        /// <summary>Exige texto sem script: tag <c>script</c>, esquemas <c>javascript:</c>, <c>vbscript:</c> e <c>data:text/html</c> e atributos <c>on...=</c>.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.NoScript"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.NoScript"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Espaços e caracteres de controle são ignorados na busca, para pegar <c>java script:</c>. Não substitui a codificação da saída. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(upload).Field(x =&gt; x.Name).NoScript().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NoScript<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, NoScriptRule<T>.Instance, message, code);

        /// <summary>Exige texto sem caracteres invisíveis nem de controle de direção Unicode (Trojan Source, CVE-2021-42574). Tabulação e quebras de linha são aceitas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.NoInvisibleChars"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.NoInvisibleChars"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(upload).Field(x =&gt; x.Name).NoInvisibleChars().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NoInvisibleChars<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, NoInvisibleCharsRule<T>.Instance, message, code);

        /// <summary>Exige texto sem caracteres invisíveis nem de controle de direção Unicode (Trojan Source, CVE-2021-42574). Tabulação e quebras de linha são aceitas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.NoInvisibleChars"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.NoInvisibleChars"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(upload).Field(x =&gt; x.Name).NoInvisibleChars().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> NoInvisibleChars<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, NoInvisibleCharsRule<T>.Instance, message, code);

        /// <summary>Exige nome de arquivo seguro: sem caminho, sem <c>..</c>, sem <c>&lt;&gt;:"/\|?*</c>, sem nomes reservados do Windows (CON, NUL, COM1...) e sem ponto ou espaço no fim.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.SafeFileName"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.SafeFileName"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(upload).Field(x =&gt; x.Name).SafeFileName().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> SafeFileName<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, SafeFileNameRule<T>.Instance, message, code);

        /// <summary>Exige nome de arquivo seguro: sem caminho, sem <c>..</c>, sem <c>&lt;&gt;:"/\|?*</c>, sem nomes reservados do Windows (CON, NUL, COM1...) e sem ponto ou espaço no fim.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.SafeFileName"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.SafeFileName"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(upload).Field(x =&gt; x.Name).SafeFileName().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> SafeFileName<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, SafeFileNameRule<T>.Instance, message, code);

        /// <summary>Exige que os bytes iniciais do arquivo correspondam a um dos tipos aceitos (PDF, PNG, JPEG, ZIP ou XML).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="types">Tipos aceitos, combináveis com <c>|</c>; vão para <c>{compare}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.FileSignature"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.FileSignature"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="types"/> não tem nenhum tipo.</exception>
        /// <remarks>Confere a assinatura real do conteúdo, não a extensão do nome, que o usuário controla. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(upload).Field(x =&gt; x.Content).FileSignature(FileType.Pdf | FileType.Png).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, byte[]?> FileSignature<T>(this IRuleBuilder<T, byte[]?> builder, FileType types, string? message = null, string? code = null)
            => Apply.Rule(builder, new FileSignatureRule<T>(types), message, code);

        /// <summary>Exige que os bytes iniciais do arquivo correspondam a um dos tipos aceitos (PDF, PNG, JPEG, ZIP ou XML).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="types">Tipos aceitos, combináveis com <c>|</c>; vão para <c>{compare}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.FileSignature"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.FileSignature"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="types"/> não tem nenhum tipo.</exception>
        /// <remarks>Confere a assinatura real do conteúdo, não a extensão do nome, que o usuário controla. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(upload).Field(x =&gt; x.Content).FileSignature(FileType.Pdf | FileType.Png).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, byte[]?> FileSignature<T>(this IRuleBuilder<T, byte[]?> builder, FileType types, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new FileSignatureRule<T>(types), message, code);

        /// <summary>Exige conteúdo com no máximo <paramref name="max"/> bytes.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="max">Tamanho máximo em bytes, no marcador <c>{max}</c>.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.MaxSize"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.MaxSize"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é negativo.</exception>
        /// <remarks>O tamanho atual fica no marcador <c>{length}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(upload).Field(x =&gt; x.Content).MaxSize(5 * 1024 * 1024).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, byte[]?> MaxSize<T>(this IRuleBuilder<T, byte[]?> builder, long max, string? message = null, string? code = null)
            => Apply.Rule(builder, new MaxSizeRule<T>(max), message, code);

        /// <summary>Exige conteúdo com no máximo <paramref name="max"/> bytes.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="max">Tamanho máximo em bytes, no marcador <c>{max}</c>.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="SecurityErrorCodes.MaxSize"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="SecurityErrorCodes.MaxSize"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="max"/> é negativo.</exception>
        /// <remarks>O tamanho atual fica no marcador <c>{length}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(upload).Field(x =&gt; x.Content).MaxSize(5 * 1024 * 1024).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, byte[]?> MaxSize<T>(this IRuleBuilder<T, byte[]?> builder, long max, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, new MaxSizeRule<T>(max), message, code);
    }
}
