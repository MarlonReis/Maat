using MaatLib.Tax.Internal;

namespace MaatLib.Tax.ReceitaFederal
{
    /// <summary>Código de Situação Tributária do IPI (2 dígitos): 00 a 05 e 49 nas entradas, 50 a 55 e 99 nas saídas.</summary>
    /// <remarks>IN RFB 1.009/2010, Anexo II, e campo <c>CST</c> do grupo <c>IPI</c> da NF-e.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;IpiCst&gt; cst = IpiCst.Create("50"); // Saída tributada
    /// Maat.For(item).Field(x =&gt; x.IpiCst).IpiCst().Validate();
    /// </code>
    /// </example>
    public sealed class IpiCst : TaxCode<IpiCst>
    {
        internal IpiCst(string value, OperationDirection direction, string description)
            : base(value)
            => (Direction, Description) = (direction, description);

        /// <summary>Sentido da operação a que o CST se aplica.</summary>
        public OperationDirection Direction { get; }

        /// <summary>Descrição oficial.</summary>
        public string Description { get; }

        /// <summary>Valida o CST nas tabelas embutidas.</summary>
        /// <param name="text">Código de 2 dígitos.</param>
        /// <returns>O CST; ou a falha <see cref="CstErrorCodes.Ipi"/>.</returns>
        public static Result<IpiCst> Create(string? text) => Create(text, TaxTables.Embedded);

        /// <summary>Valida o CST nas tabelas informadas.</summary>
        /// <param name="text">Código de 2 dígitos.</param>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <returns>O CST; ou a falha <see cref="CstErrorCodes.Ipi"/> ou a do provedor de tabelas.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<IpiCst> Create(string? text, TaxTables tables) => Guard.NotNull(tables, nameof(tables)).FindIpiCst(Chars.Clean(text));

        /// <summary>Indica se o texto é um CST do IPI.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;
    }
}
