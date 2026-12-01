using System;
using System.Collections.Generic;

namespace VeritasLib
{
    /// <summary><see cref="IMessageProvider"/> baseado em um dicionário de código para modelo de mensagem.</summary>
    /// <remarks>O dicionário é copiado na construção, e a busca usa comparação ordinal.</remarks>
    /// <example>
    /// <code>
    /// var provedor = new DictionaryMessageProvider(new Dictionary&lt;string, string&gt;
    /// {
    ///     ["VER.CPF.INVALID"] = "Confira o CPF digitado.",
    /// });
    /// var resultado = Veritas.For(employee, provedor).Field(x =&gt; x.Cpf).Cpf().Validate();
    /// </code>
    /// </example>
    public sealed class DictionaryMessageProvider : IMessageProvider
    {
        private readonly Dictionary<string, string> messages;

        /// <summary>Cria o provedor.</summary>
        /// <param name="messages">Modelos de mensagem por código.</param>
        /// <exception cref="ArgumentNullException"><paramref name="messages"/> é nulo.</exception>
        public DictionaryMessageProvider(IEnumerable<KeyValuePair<string, string>> messages)
        {
            if (messages is null)
            {
                throw new ArgumentNullException(nameof(messages));
            }

            this.messages = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var pair in messages)
            {
                this.messages[pair.Key] = pair.Value;
            }
        }

        /// <summary>Obtém o modelo de mensagem para o código.</summary>
        /// <param name="code">Código original da regra.</param>
        /// <returns>O modelo cadastrado, ou <see langword="null"/> quando o código não está no dicionário.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="code"/> é nulo.</exception>
        public string? GetMessage(string code)
        {
            if (code is null)
            {
                throw new ArgumentNullException(nameof(code));
            }

            return messages.TryGetValue(code, out var message) ? message : null;
        }
    }
}
