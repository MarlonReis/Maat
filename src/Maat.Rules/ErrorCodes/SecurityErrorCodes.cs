namespace MaatLib.Rules
{
    /// <summary>Códigos de erro estáveis da área Segurança de entrada (<c>MAAT.SECURITY.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class SecurityErrorCodes
    {
        /// <summary><c>MAAT.SECURITY.STRONG_PASSWORD</c>: Senha que não atende à política.</summary>
        /// <remarks>Mensagem padrão: <c>A senha em {field} é fraca: {reason}</c></remarks>
        public const string StrongPassword = "MAAT.SECURITY.STRONG_PASSWORD";

        /// <summary><c>MAAT.SECURITY.NO_HTML</c>: Texto com marcação HTML.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não pode conter HTML.</c></remarks>
        public const string NoHtml = "MAAT.SECURITY.NO_HTML";

        /// <summary><c>MAAT.SECURITY.NO_SCRIPT</c>: Texto com script ou manipulador de eventos.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não pode conter scripts.</c></remarks>
        public const string NoScript = "MAAT.SECURITY.NO_SCRIPT";

        /// <summary><c>MAAT.SECURITY.NO_INVISIBLE_CHARS</c>: Texto com caractere invisível ou bidirecional (Trojan Source).</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não pode ter caracteres invisíveis ou de controle de direção.</c></remarks>
        public const string NoInvisibleChars = "MAAT.SECURITY.NO_INVISIBLE_CHARS";

        /// <summary><c>MAAT.SECURITY.SAFE_FILE_NAME</c>: Nome de arquivo com caminho, caractere inválido ou nome reservado.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ser um nome de arquivo seguro.</c></remarks>
        public const string SafeFileName = "MAAT.SECURITY.SAFE_FILE_NAME";

        /// <summary><c>MAAT.SECURITY.FILE_SIGNATURE</c>: Bytes iniciais que não correspondem aos tipos aceitos.</summary>
        /// <remarks>Mensagem padrão: <c>O conteúdo de {field} não é de um destes tipos: {compare}.</c></remarks>
        public const string FileSignature = "MAAT.SECURITY.FILE_SIGNATURE";

        /// <summary><c>MAAT.SECURITY.MAX_SIZE</c>: Conteúdo maior que o limite.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ter no máximo {max} bytes; tem {length}.</c></remarks>
        public const string MaxSize = "MAAT.SECURITY.MAX_SIZE";
    }
}
