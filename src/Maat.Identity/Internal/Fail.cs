namespace MaatLib.Identity.Internal
{
    /// <summary>Monta as falhas das fábricas dos objetos de valor.</summary>
    internal static class Fail
    {
        internal static Result<T> With<T>(string code, string template, params object?[] arguments) =>
            Result.Failure<T>(code, IdentityMessages.Format(template, arguments));

        /// <summary>Falha de formato: <c>O {documento} {valor} não está no formato esperado ({formato}).</c></summary>
        internal static Result<T> Format<T>(string code, string document, string value, string expected) =>
            With<T>(code, IdentityMessages.DocumentFormat, document, value, expected);

        /// <summary>Falha de sequência repetida.</summary>
        internal static Result<T> Repeated<T>(string code, string document, string value) =>
            With<T>(code, IdentityMessages.DocumentRepeated, document, value);

        /// <summary>Falha de dígito verificador.</summary>
        internal static Result<T> CheckDigit<T>(string code, string document, string value) =>
            With<T>(code, IdentityMessages.DocumentCheckDigit, document, value);
    }
}
