using MaatLib.Tax.Internal;

namespace MaatLib.Tax.ReceitaFederal
{
    /// <summary>Periodicidade de apuração de um código de receita do DARF.</summary>
    /// <remarks>Manual do DARF e tabela do Sicalc da Receita Federal.</remarks>
    /// <example>
    /// <code>
    /// bool quarterly = DarfRevenueCode.Create("2089").Value.Periodicity == DarfPeriodicity.Quarterly; // true
    /// </code>
    /// </example>
    public enum DarfPeriodicity
    {
        /// <summary>Mensal.</summary>
        Monthly = 0,

        /// <summary>Trimestral.</summary>
        Quarterly = 1,

        /// <summary>Anual.</summary>
        Annual = 2,
    }

    /// <summary>Código de receita do DARF (4 dígitos), com descrição e periodicidade.</summary>
    /// <remarks>
    /// IN RFB 1.932/2020 (DARF) e tabela de códigos do Sicalc. A tabela embutida traz os códigos mais usados pelo ERP
    /// (IRRF, CSRF, PIS, COFINS, IRPJ e CSLL); passe um <see cref="Tables.ITableProvider"/> com a tabela completa quando precisar de outros.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;DarfRevenueCode&gt; code = DarfRevenueCode.Create("5952"); // CSRF
    /// Maat.For(payment).Field(x =&gt; x.RevenueCode).DarfRevenueCode().Validate();
    /// </code>
    /// </example>
    public sealed class DarfRevenueCode : TaxCode<DarfRevenueCode>
    {
        internal DarfRevenueCode(string value, DarfPeriodicity periodicity, string description)
            : base(value)
        {
            Periodicity = periodicity;
            Description = description;
        }

        /// <summary>Periodicidade de apuração.</summary>
        public DarfPeriodicity Periodicity { get; }

        /// <summary>Descrição do código.</summary>
        public string Description { get; }

        /// <summary>Valida o código nas tabelas embutidas.</summary>
        /// <param name="text">Código de 4 dígitos.</param>
        /// <returns>O código; ou a falha <see cref="ReceitaFederalErrorCodes.DarfCode"/>.</returns>
        public static Result<DarfRevenueCode> Create(string? text) => Create(text, TaxTables.Embedded);

        /// <summary>Valida o código nas tabelas informadas.</summary>
        /// <param name="text">Código de 4 dígitos.</param>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <returns>O código; ou a falha <see cref="ReceitaFederalErrorCodes.DarfCode"/> ou a do provedor de tabelas.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<DarfRevenueCode> Create(string? text, TaxTables tables) =>
            Guard.NotNull(tables, nameof(tables)).FindDarfRevenueCode(Chars.Clean(text));

        /// <summary>Indica se o texto é um código de receita conhecido.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;
    }
}
