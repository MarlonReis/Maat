namespace VeritasLib
{
    /// <summary>Fornece mensagens que substituem as mensagens padrão das regras, a partir do código do erro.</summary>
    /// <remarks>
    /// A mensagem de um erro é escolhida nesta ordem: a mensagem passada na própria regra (ou em <c>WithMessage</c>),
    /// a mensagem deste provedor e, por fim, a mensagem padrão da regra em pt-BR.
    /// Os modelos aceitam os marcadores <c>{field}</c>, <c>{value}</c>, <c>{compare}</c>, <c>{min}</c> e <c>{max}</c>.
    /// </remarks>
    public interface IMessageProvider
    {
        /// <summary>Obtém o modelo de mensagem para o código informado.</summary>
        /// <param name="code">Código original da regra, como <c>VER.CPF.INVALID</c>.</param>
        /// <returns>O modelo de mensagem, ou <see langword="null"/> para manter a mensagem padrão.</returns>
        string? GetMessage(string code);
    }
}
