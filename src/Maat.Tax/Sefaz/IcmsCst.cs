using MaatLib.Tax.Internal;

namespace MaatLib.Tax.Sefaz
{
    /// <summary>Código de tributação do ICMS (2 dígitos), segunda parte da CST do ICMS (Tabela B), usado pelos CRT 2 e 3.</summary>
    /// <remarks>
    /// Tabela B do Convênio s/nº de 1970, na redação do Ajuste SINIEF 03/2018, e CST 02, 15, 53 e 61 da tributação monofásica dos
    /// combustíveis (LC 192/2022 e NT 2023.001). A origem (Tabela A) é o campo <c>orig</c>, validado por <see cref="IcmsOrigin"/>.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;IcmsCst&gt; cst = IcmsCst.Create("60"); // ICMS cobrado anteriormente por ST
    /// Maat.For(item).Field(x =&gt; x.Cst).IcmsCst().MatchesTaxRegime(x =&gt; x.Crt).Validate();
    /// </code>
    /// </example>
    public sealed class IcmsCst : TaxCode<IcmsCst>
    {
        internal IcmsCst(string value, string description)
            : base(value) => Description = description;

        /// <summary>Descrição oficial.</summary>
        public string Description { get; }

        /// <summary>Compara este código com outro objeto.</summary>
        /// <param name="obj">Objeto a comparar.</param>
        /// <returns><see langword="true"/> quando representa o mesmo código.</returns>
        public override bool Equals(object? obj) => obj is IcmsCst other && base.Equals(other);

        /// <summary>Valida o código nas tabelas embutidas.</summary>
        /// <param name="text">Código de 2 dígitos.</param>
        /// <returns>O código; ou a falha <see cref="CstErrorCodes.Icms"/>.</returns>
        public static Result<IcmsCst> Create(string? text) => Create(text, TaxTables.Embedded);

        /// <summary>Valida o código nas tabelas informadas.</summary>
        /// <param name="text">Código de 2 dígitos.</param>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <returns>O código; ou a falha <see cref="CstErrorCodes.Icms"/> ou a do provedor de tabelas.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<IcmsCst> Create(string? text, TaxTables tables) => Guard.NotNull(tables, nameof(tables)).FindIcmsCst(Chars.Clean(text));

        /// <summary>Indica se o texto é um código de tributação do ICMS.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;
    }

    /// <summary>Código de Situação da Operação no Simples Nacional (CSOSN, 3 dígitos), usado pelos CRT 1 e 4.</summary>
    /// <remarks>
    /// Ajuste SINIEF 07/2005, Anexo (Tabela B-SN), e LC 123/2006, art. 23: só os CSOSN 101, 201 e 900 permitem destacar o crédito de ICMS
    /// (<see cref="AllowsCredit"/>), na alíquota efetiva do Simples informada no documento.
    /// </remarks>
    /// <example>
    /// <code>
    /// bool credit = Csosn.Create("101").Value.AllowsCredit; // true
    /// Maat.For(item).Field(x =&gt; x.CreditAmount).AllowsIcmsCredit(x =&gt; x.Csosn).Validate();
    /// </code>
    /// </example>
    public sealed class Csosn : TaxCode<Csosn>
    {
        internal Csosn(string value, bool allowsCredit, string description)
            : base(value)
        {
            AllowsCredit = allowsCredit;
            Description = description;
        }

        /// <summary>Indica se o CSOSN permite o crédito de ICMS pelo adquirente (art. 23 da LC 123/2006).</summary>
        public bool AllowsCredit { get; }

        /// <summary>Descrição oficial.</summary>
        public string Description { get; }

        /// <summary>Valida o código nas tabelas embutidas.</summary>
        /// <param name="text">Código de 3 dígitos.</param>
        /// <returns>O CSOSN; ou a falha <see cref="CsosnErrorCodes.Invalid"/>.</returns>
        public static Result<Csosn> Create(string? text) => Create(text, TaxTables.Embedded);

        /// <summary>Valida o código nas tabelas informadas.</summary>
        /// <param name="text">Código de 3 dígitos.</param>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <returns>O CSOSN; ou a falha <see cref="CsosnErrorCodes.Invalid"/> ou a do provedor de tabelas.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<Csosn> Create(string? text, TaxTables tables) => Guard.NotNull(tables, nameof(tables)).FindCsosn(Chars.Clean(text));

        /// <summary>Indica se o texto é um CSOSN.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;
    }
}
