using MaatLib.Labor.Internal;
using MaatLib.Text;

namespace MaatLib.Labor.Mte
{
    /// <summary>Ocupação da Classificação Brasileira de Ocupações (CBO 2002): 6 dígitos, dos quais os 4 primeiros formam a família.</summary>
    /// <remarks>
    /// Portaria MTE 397/2002. A CBO é informada no eSocial em <c>codCBO</c> (S-1030, S-2200, S-2206 e S-2300) e deve existir na tabela oficial.
    /// A tabela embutida tem as 2.782 ocupações de 6 dígitos.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Cbo&gt; cbo = Cbo.Create("2124-05");
    /// string family = cbo.Value.Family; // "2124"
    /// </code>
    /// </example>
    public sealed class Cbo : LaborCode<Cbo>
    {
        internal Cbo(string value, string title)
            : base(value) => Title = title;

        /// <summary>Título da ocupação, como na tabela oficial.</summary>
        public string Title { get; }

        /// <summary>Família ocupacional: os 4 primeiros dígitos.</summary>
        public string Family => Value.Substring(0, 4);

        /// <summary>Cria a ocupação a partir do código, com ou sem máscara, consultando a tabela embutida.</summary>
        /// <param name="text">Código de 6 dígitos (ex.: <c>2124-05</c>).</param>
        /// <returns>Sucesso com a ocupação; falha <see cref="CboErrorCodes.Format"/> (não tem 6 dígitos) ou <see cref="CboErrorCodes.NotFound"/> (não existe na tabela).</returns>
        /// <remarks>Portaria MTE 397/2002 (CBO 2002).</remarks>
        public static Result<Cbo> Create(string? text) => Create(text, LaborTables.Embedded);

        /// <summary>Cria a ocupação a partir do código, consultando as tabelas informadas.</summary>
        /// <param name="text">Código de 6 dígitos.</param>
        /// <param name="tables">Tabelas do módulo.</param>
        /// <returns>Sucesso com a ocupação; falha <see cref="CboErrorCodes.Format"/>, <see cref="CboErrorCodes.NotFound"/> ou a falha do provedor.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        /// <remarks>Portaria MTE 397/2002 (CBO 2002).</remarks>
        public static Result<Cbo> Create(string? text, LaborTables tables)
        {
            Guard.NotNull(tables, nameof(tables));
            var value = Chars.Clean(text);
            return Chars.AreDigits(value, 6) ? tables.FindCbo(value) : Fail.Format<Cbo>(CboErrorCodes.Format, "código CBO", text, "6 dígitos");
        }

        /// <summary>Indica se o texto é uma CBO existente na tabela embutida.</summary>
        /// <param name="text">Código com ou sem máscara.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string?)"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        public override bool Equals(object? obj) => obj is Cbo other && Value == other.Value;

        public override int GetHashCode() => Value.GetHashCode();

        /// <summary>Formata com a máscara <c>0000-00</c>.</summary>
        /// <returns>O código formatado.</returns>
        public string Format() => Masker.Apply(Value, "0000-00").Value;
    }
}
