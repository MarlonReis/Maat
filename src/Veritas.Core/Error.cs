using System;
using VeritasLib.Internal;

namespace VeritasLib
{
    /// <summary>
    /// Erro de validação estruturado, com código estável, campo, mensagem e gravidade.
    /// </summary>
    /// <remarks>
    /// O <see cref="Code"/> é estável entre versões, no formato <c>VER.DOMINIO.MOTIVO</c> (por exemplo <c>VER.CPF.INVALID</c>),
    /// e deve ser usado pelo ERP para tratar o erro. A <see cref="Message"/> é texto para pessoas e pode mudar.
    /// A igualdade é por valor e usa comparação ordinal.
    /// </remarks>
    /// <example>
    /// <code>
    /// var erro = new Error("VER.CPF.INVALID", "O CPF informado não é válido.", "Cpf");
    /// </code>
    /// </example>
    public sealed class Error : IEquatable<Error>
    {
        /// <summary>Cria um erro.</summary>
        /// <param name="code">Código estável do erro. Não pode ser nulo, vazio nem só espaços.</param>
        /// <param name="message">Mensagem para pessoas, em pt-BR por padrão.</param>
        /// <param name="field">Caminho do campo que originou o erro, como <c>Endereco.Cep</c>, ou <see langword="null"/>.</param>
        /// <param name="severity">Gravidade do erro.</param>
        /// <exception cref="ArgumentNullException"><paramref name="code"/> ou <paramref name="message"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="code"/> é vazio ou só tem espaços.</exception>
        public Error(string code, string message, string? field = null, Severity severity = Severity.Error)
        {
            if (code is null)
            {
                throw new ArgumentNullException(nameof(code));
            }

            if (code.Trim().Length == 0)
            {
                throw new ArgumentException(CoreMessages.ErrorCodeRequired, nameof(code));
            }

            Message = message ?? throw new ArgumentNullException(nameof(message));
            Code = code;
            Field = field;
            Severity = severity;
        }

        /// <summary>Código estável do erro, como <c>VER.CPF.INVALID</c>.</summary>
        public string Code { get; }

        /// <summary>Mensagem para pessoas.</summary>
        public string Message { get; }

        /// <summary>Caminho do campo que originou o erro, ou <see langword="null"/> quando o erro não se refere a um campo.</summary>
        public string? Field { get; }

        /// <summary>Gravidade do erro.</summary>
        public Severity Severity { get; }

        /// <summary>Compara dois erros por valor.</summary>
        /// <param name="left">Primeiro erro.</param>
        /// <param name="right">Segundo erro.</param>
        /// <returns><see langword="true"/> quando código, mensagem, campo e gravidade são iguais.</returns>
        public static bool operator ==(Error? left, Error? right) => Equals(left, right);

        /// <summary>Compara dois erros por valor.</summary>
        /// <param name="left">Primeiro erro.</param>
        /// <param name="right">Segundo erro.</param>
        /// <returns><see langword="true"/> quando algum dos valores difere.</returns>
        public static bool operator !=(Error? left, Error? right) => !Equals(left, right);

        /// <summary>Cria uma cópia deste erro com outro campo.</summary>
        /// <param name="field">Novo caminho do campo, ou <see langword="null"/>.</param>
        /// <returns>Um novo <see cref="Error"/> com o mesmo código, mensagem e gravidade.</returns>
        public Error WithField(string? field) => new Error(Code, Message, field, Severity);

        /// <summary>Indica se este erro é igual a outro, por valor.</summary>
        /// <param name="other">Erro a comparar.</param>
        /// <returns><see langword="true"/> quando código, mensagem, campo e gravidade são iguais.</returns>
        public bool Equals(Error? other) =>
            other is object
            && string.Equals(Code, other.Code, StringComparison.Ordinal)
            && string.Equals(Message, other.Message, StringComparison.Ordinal)
            && string.Equals(Field, other.Field, StringComparison.Ordinal)
            && Severity == other.Severity;

        /// <summary>Indica se o objeto é um <see cref="Error"/> igual a este.</summary>
        /// <param name="obj">Objeto a comparar.</param>
        /// <returns><see langword="true"/> quando os valores são iguais.</returns>
        public override bool Equals(object? obj) => Equals(obj as Error);

        /// <summary>Código de hash baseado no <see cref="Code"/>.</summary>
        /// <returns>O código de hash.</returns>
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Code);

        /// <summary>Representação textual no formato <c>[CODIGO] Campo: Mensagem</c>.</summary>
        /// <returns>O texto do erro.</returns>
        public override string ToString() =>
            Field is null ? "[" + Code + "] " + Message : "[" + Code + "] " + Field + ": " + Message;
    }
}
