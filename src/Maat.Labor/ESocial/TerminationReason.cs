using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial
{
    /// <summary>Motivo de desligamento do eSocial (Tabela 19), informado em <c>mtvDeslig</c> no S-2299.</summary>
    /// <remarks>
    /// Leiaute S-1.3, Tabela 19 (consolidada até a NT 08/2026). Os motivos 11, 12, 13, 25, 28, 29, 30, 34, 36, 43 e 44 não implicam rescisão do
    /// contrato e não podem ser informados no S-2299 (validação de <c>TS_mtvDeslig</c> no XSD).
    /// </remarks>
    /// <example>
    /// <code>
    /// bool ends = TerminationReason.Create("02").Value.EndsContract; // true
    /// </code>
    /// </example>
    public sealed class TerminationReason : LaborCode<TerminationReason>
    {
        internal TerminationReason(string value, bool endsContract, string description)
            : base(value)
        {
            EndsContract = endsContract;
            Description = description;
        }

        /// <summary>Indica que o motivo implica rescisão do contrato e pode ser informado no S-2299.</summary>
        public bool EndsContract { get; }

        /// <summary>Descrição oficial.</summary>
        public string Description { get; }

        /// <summary>Cria o motivo a partir do código, consultando a tabela embutida.</summary>
        /// <param name="text">Código de 2 dígitos.</param>
        /// <returns>Sucesso com o motivo; falha <see cref="ESocialErrorCodes.TerminationReason"/> quando não tem 2 dígitos ou não existe na Tabela 19.</returns>
        /// <remarks>Leiaute S-1.3, Tabela 19.</remarks>
        public static Result<TerminationReason> Create(string? text) => Create(text, LaborTables.Embedded);

        /// <summary>Cria o motivo a partir do código, consultando as tabelas informadas.</summary>
        /// <param name="text">Código de 2 dígitos.</param>
        /// <param name="tables">Tabelas do módulo.</param>
        /// <returns>Sucesso com o motivo; falha <see cref="ESocialErrorCodes.TerminationReason"/> ou a falha do provedor.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        /// <remarks>Leiaute S-1.3, Tabela 19.</remarks>
        public static Result<TerminationReason> Create(string? text, LaborTables tables)
        {
            Guard.NotNull(tables, nameof(tables));
            var value = Chars.Clean(text);
            return Chars.AreDigits(value, 2) ? tables.FindTerminationReason(value) : Fail.Format<TerminationReason>(ESocialErrorCodes.TerminationReason, "motivo de desligamento", text, "2 dígitos");
        }

        /// <summary>Indica se o texto é um motivo da Tabela 19.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string?)"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;
    }
}
