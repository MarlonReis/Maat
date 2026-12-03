using System.Collections.Generic;
using MaatLib.Tax.Internal;

namespace MaatLib.Tax.ReceitaFederal
{
    /// <summary>Código de Situação Tributária do PIS/Pasep e da COFINS (2 dígitos, de 01 a 99).</summary>
    /// <remarks>
    /// IN RFB 1.009/2010 e Tabela 4.3.3 da EFD-Contribuições. Os CST 02 a 09 exigem a natureza da receita das Tabelas 4.3.10 a 4.3.17
    /// (<see cref="NatureOfRevenueTables"/>).
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;PisCofinsCst&gt; cst = PisCofinsCst.Create("06"); // alíquota zero
    /// Maat.For(item).Field(x =&gt; x.NatureOfRevenue).NatureOfRevenue(x =&gt; x.PisCst).Validate();
    /// </code>
    /// </example>
    public sealed class PisCofinsCst : TaxCode<PisCofinsCst>
    {
        private static readonly string[] None = System.Array.Empty<string>();

        private static readonly Dictionary<string, string[]> Tables = new Dictionary<string, string[]>(System.StringComparer.Ordinal)
        {
            ["02"] = new[] { "4.3.10", "4.3.17" },
            ["03"] = new[] { "4.3.11" },
            ["04"] = new[] { "4.3.10", "4.3.11" },
            ["05"] = new[] { "4.3.12" },
            ["06"] = new[] { "4.3.13" },
            ["07"] = new[] { "4.3.14" },
            ["08"] = new[] { "4.3.15" },
            ["09"] = new[] { "4.3.16" },
        };

        internal PisCofinsCst(string value, OperationDirection direction, string description)
            : base(value)
        {
            Direction = direction;
            Description = description;
        }

        /// <summary>Sentido da operação a que o CST se aplica.</summary>
        public OperationDirection Direction { get; }

        /// <summary>Descrição oficial.</summary>
        public string Description { get; }

        /// <summary>Tabelas da EFD-Contribuições com a natureza da receita exigida por este CST; vazia quando não se exige.</summary>
        public IReadOnlyList<string> NatureOfRevenueTables => Tables.TryGetValue(Value, out var tables) ? tables : None;

        /// <summary>Valida o CST nas tabelas embutidas.</summary>
        /// <param name="text">Código de 2 dígitos.</param>
        /// <returns>O CST; ou a falha <see cref="CstErrorCodes.PisCofins"/>.</returns>
        public static Result<PisCofinsCst> Create(string? text) => Create(text, TaxTables.Embedded);

        /// <summary>Valida o CST nas tabelas informadas.</summary>
        /// <param name="text">Código de 2 dígitos.</param>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <returns>O CST; ou a falha <see cref="CstErrorCodes.PisCofins"/> ou a do provedor de tabelas.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<PisCofinsCst> Create(string? text, TaxTables tables) =>
            Guard.NotNull(tables, nameof(tables)).FindPisCofinsCst(Chars.Clean(text));

        /// <summary>Indica se o texto é um CST do PIS/COFINS.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;
    }
}
