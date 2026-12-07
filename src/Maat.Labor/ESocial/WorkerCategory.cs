using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial
{
    /// <summary>Categoria do trabalhador do eSocial (Tabela 01): 3 dígitos, cujo primeiro indica o grupo.</summary>
    /// <remarks>
    /// Leiaute S-1.3, Tabela 01 (consolidada até a NT 08/2026), campo <c>codCateg</c>. Grupos: 1 empregado, 2 avulso, 3 agente público,
    /// 4 cessão, 5 segurado especial, 7 contribuinte individual e 9 bolsistas.
    /// </remarks>
    /// <example>
    /// <code>
    /// bool apprentice = WorkerCategory.Create("103").Value.IsApprentice; // true
    /// </code>
    /// </example>
    public sealed class WorkerCategory : LaborCode<WorkerCategory>
    {
        internal WorkerCategory(string value, string description)
            : base(value) => Description = description;

        /// <summary>Descrição oficial.</summary>
        public string Description { get; }

        /// <summary>Grupo da categoria: o primeiro dígito (1 empregado, 2 avulso, 3 agente público, 4 cessão, 5 segurado especial, 7 contribuinte individual, 9 bolsistas).</summary>
        public int Group => Value[0] - '0';

        /// <summary>Indica empregado (grupo 1), inclusive aprendiz, doméstico, temporário e intermitente.</summary>
        public bool IsEmployee => Group == 1;

        /// <summary>Indica aprendiz (código 103).</summary>
        public bool IsApprentice => Value == "103";

        /// <summary>Indica empregado doméstico (código 104).</summary>
        public bool IsDomestic => Value == "104";

        /// <summary>Cria a categoria a partir do código, consultando a tabela embutida.</summary>
        /// <param name="text">Código de 3 dígitos.</param>
        /// <returns>Sucesso com a categoria; falha <see cref="ESocialErrorCodes.Category"/> quando o código não tem 3 dígitos ou não existe na Tabela 01.</returns>
        /// <remarks>Leiaute S-1.3, Tabela 01.</remarks>
        public static Result<WorkerCategory> Create(string? text) => Create(text, LaborTables.Embedded);

        /// <summary>Cria a categoria a partir do código, consultando as tabelas informadas.</summary>
        /// <param name="text">Código de 3 dígitos.</param>
        /// <param name="tables">Tabelas do módulo.</param>
        /// <returns>Sucesso com a categoria; falha <see cref="ESocialErrorCodes.Category"/> ou a falha do provedor.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        /// <remarks>Leiaute S-1.3, Tabela 01.</remarks>
        public static Result<WorkerCategory> Create(string? text, LaborTables tables)
        {
            Guard.NotNull(tables, nameof(tables));
            var value = Chars.Clean(text);
            return Chars.AreDigits(value, 3) ? tables.FindCategory(value) : Fail.Format<WorkerCategory>(ESocialErrorCodes.Category, "código de categoria", text, "3 dígitos");
        }

        /// <summary>Indica se o texto é uma categoria da Tabela 01.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string?)"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;
    }
}
