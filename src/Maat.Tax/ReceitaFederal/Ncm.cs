using MaatLib.Tax.Internal;
using MaatLib.Text;

namespace MaatLib.Tax.ReceitaFederal
{
    /// <summary>Código da Nomenclatura Comum do Mercosul (NCM/SH) de 8 dígitos, vigente na tabela, com a alíquota da TIPI.</summary>
    /// <remarks>
    /// Resolução Gecex 272/2021 (NCM/SH 2022) e TIPI aprovada pelo Decreto 11.158/2022, com alterações.
    /// A existência e a alíquota do IPI vêm da tabela de <see cref="TaxTables"/>; produto "NT" (não tributado) tem <see cref="IpiRate"/> nulo.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Ncm&gt; ncm = Ncm.Create("8471.30.12"); // computadores portáteis
    /// Maat.For(product).Field(x =&gt; x.Ncm).Required().Ncm().Validate();
    /// </code>
    /// </example>
    public sealed class Ncm : TaxCode<Ncm>
    {
        internal Ncm(string value, decimal? ipiRate)
            : base(value) => IpiRate = ipiRate;

        /// <summary>Alíquota do IPI na TIPI, em percentual; <see langword="null"/> quando o produto é NT (não tributado).</summary>
        public decimal? IpiRate { get; }

        /// <summary>Capítulo (2 primeiros dígitos).</summary>
        public string Chapter => Value.Substring(0, 2);

        /// <summary>Posição (4 primeiros dígitos).</summary>
        public string Heading => Value.Substring(0, 4);

        /// <summary>Valida a NCM nas tabelas embutidas.</summary>
        /// <param name="text">Código com ou sem máscara, como <c>8471.30.12</c>.</param>
        /// <returns>A NCM; ou a falha <see cref="NcmErrorCodes.Format"/> (não tem 8 dígitos) ou <see cref="NcmErrorCodes.NotFound"/>.</returns>
        public static Result<Ncm> Create(string? text) => Create(text, TaxTables.Embedded);

        /// <summary>Valida a NCM nas tabelas informadas.</summary>
        /// <param name="text">Código com ou sem máscara.</param>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <returns>A NCM; ou a falha <see cref="NcmErrorCodes.Format"/>, <see cref="NcmErrorCodes.NotFound"/> ou a do provedor de tabelas.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<Ncm> Create(string? text, TaxTables tables)
        {
            Guard.NotNull(tables, nameof(tables));
            var value = Chars.Clean(text);
            return Chars.AreDigits(value, 8) ? tables.FindNcm(value) : Fail.Format<Ncm>(NcmErrorCodes.Format, "código NCM", text, "8 dígitos");
        }

        /// <summary>Indica se o texto é uma NCM existente nas tabelas embutidas.</summary>
        /// <param name="text">Código com ou sem máscara.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>NCM com a máscara oficial.</summary>
        /// <returns>Texto no formato <c>0000.00.00</c>.</returns>
        public string Format() => Masker.Apply(Value, "0000.00.00").Value;
    }
}
