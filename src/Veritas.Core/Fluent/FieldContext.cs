using System.Collections.Generic;

namespace VeritasLib.Fluent
{
    /// <summary>Dados do campo em avaliação, compartilhados pelos passos do campo.</summary>
    internal sealed class FieldContext
    {
        internal FieldContext(string path, string displayName, IMessageProvider messageProvider, List<Error> errors)
        {
            Path = path;
            DisplayName = displayName;
            MessageProvider = messageProvider;
            Errors = errors;
        }

        internal string Path { get; }

        internal string DisplayName { get; }

        internal IMessageProvider MessageProvider { get; }

        internal List<Error> Errors { get; }
    }
}
