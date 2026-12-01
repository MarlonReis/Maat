namespace VeritasLib.Fluent
{
    /// <summary>Provedor que mantém sempre as mensagens padrão.</summary>
    internal sealed class EmptyMessageProvider : IMessageProvider
    {
        private EmptyMessageProvider()
        {
        }

        internal static EmptyMessageProvider Instance { get; } = new EmptyMessageProvider();

        public string? GetMessage(string code) => null;
    }
}
