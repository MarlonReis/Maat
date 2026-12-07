namespace MaatLib.Labor.Internal
{
    /// <summary>Monta as falhas das fábricas e dos cálculos do módulo.</summary>
    internal static class Fail
    {
        internal static Result<T> With<T>(string code, string template, params object?[] arguments) =>
            Result.Failure<T>(code, LaborMessages.Format(template, arguments));

        /// <summary>Falha de formato: <c>O {documento} {valor} não está no formato esperado ({formato}).</c></summary>
        internal static Result<T> Format<T>(string code, string document, string? value, string expected) =>
            With<T>(code, LaborMessages.DocumentFormat, document, value, expected);

        /// <summary>Falha de identificador com todos os dígitos iguais.</summary>
        internal static Result<T> Repeated<T>(string code, string document, string? value) =>
            With<T>(code, LaborMessages.DocumentRepeated, document, value);

        /// <summary>Falha de dígito verificador.</summary>
        internal static Result<T> CheckDigit<T>(string code, string document, string? value) =>
            With<T>(code, LaborMessages.DocumentCheckDigit, document, value);

        /// <summary>Falha de código inexistente na tabela: <c>O {documento} {valor} não existe na tabela oficial.</c></summary>
        internal static Result<T> NotFound<T>(string code, string document, string value) =>
            With<T>(code, LaborMessages.DocumentNotFound, document, value);

        /// <summary>Falha de valor fora do intervalo aceito por um cálculo.</summary>
        internal static Result<T> Amount<T>(string code, string parameter, decimal value) =>
            With<T>(code, LaborMessages.AmountInvalid, parameter, value);
    }
}
