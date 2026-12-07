using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial
{
    /// <summary>Motivo de afastamento temporário do eSocial (Tabela 18), informado em <c>codMotAfast</c> no S-2230.</summary>
    /// <remarks>Leiaute S-1.3, Tabela 18 (consolidada até a NT 08/2026).</remarks>
    /// <example>
    /// <code>
    /// Result&lt;LeaveReason&gt; reason = LeaveReason.Create("01"); // Acidente/Doença do trabalho
    /// </code>
    /// </example>
    public sealed class LeaveReason : LaborCode<LeaveReason>
    {
        internal LeaveReason(string value, string description)
            : base(value) => Description = description;

        /// <summary>Descrição oficial.</summary>
        public string Description { get; }

        /// <summary>Indica afastamento por acidente ou doença (códigos 01 e 03), que conta para o exame de retorno ao trabalho da NR-7.</summary>
        public bool IsSickness => Value == "01" || Value == "03";

        /// <summary>Cria o motivo a partir do código, consultando a tabela embutida.</summary>
        /// <param name="text">Código de 2 dígitos.</param>
        /// <returns>Sucesso com o motivo; falha <see cref="ESocialErrorCodes.LeaveReason"/> quando não tem 2 dígitos ou não existe na Tabela 18.</returns>
        /// <remarks>Leiaute S-1.3, Tabela 18.</remarks>
        public static Result<LeaveReason> Create(string? text) => Create(text, LaborTables.Embedded);

        /// <summary>Cria o motivo a partir do código, consultando as tabelas informadas.</summary>
        /// <param name="text">Código de 2 dígitos.</param>
        /// <param name="tables">Tabelas do módulo.</param>
        /// <returns>Sucesso com o motivo; falha <see cref="ESocialErrorCodes.LeaveReason"/> ou a falha do provedor.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        /// <remarks>Leiaute S-1.3, Tabela 18.</remarks>
        public static Result<LeaveReason> Create(string? text, LaborTables tables)
        {
            Guard.NotNull(tables, nameof(tables));
            var value = Chars.Clean(text);
            return Chars.AreDigits(value, 2) ? tables.FindLeaveReason(value) : Fail.Format<LeaveReason>(ESocialErrorCodes.LeaveReason, "motivo de afastamento", text, "2 dígitos");
        }

        /// <summary>Indica se o texto é um motivo da Tabela 18.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string?)"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;
    }
}
