using System;
using System.Collections.Generic;
using System.Linq;
using MaatLib.Tax.Internal;
using MaatLib.Time;

namespace MaatLib.Tax.TaxReform
{
    /// <summary>Código de classificação tributária do IBS e da CBS (<c>cClassTrib</c>, 6 dígitos), com as reduções e os documentos em que é aceito.</summary>
    /// <remarks>
    /// LC 214/2025 (reduções de 30%, 40%, 50%, 60%, 70%, 80% e 100%, regimes específicos e diferimento) e Informe Técnico 2025.002 (v1.60),
    /// tabela <c>cClassTrib</c>. Os 3 primeiros dígitos são o CST. Os percentuais de redução são por tributo: CBS, IBS da UF e IBS do município.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;ClassTrib&gt; code = ClassTrib.Create("200028"); // educação, redução de 60%
    /// Maat.For(item).Field(x =&gt; x.ClassTrib).ClassTrib().MatchesCst(x =&gt; x.Cst).Validate();
    /// </code>
    /// </example>
    public sealed class ClassTrib : TaxCode<ClassTrib>
    {
        internal ClassTrib(string value, Validity validity, decimal cbsReduction, decimal ibsStateReduction, decimal ibsCityReduction, IReadOnlyList<int> documentModels, string description)
            : base(value)
        {
            Validity = validity;
            CbsReduction = cbsReduction;
            IbsStateReduction = ibsStateReduction;
            IbsCityReduction = ibsCityReduction;
            DocumentModels = documentModels;
            Description = description;
        }

        /// <summary>CST do IBS e da CBS (3 primeiros dígitos).</summary>
        public string Cst => Value.Substring(0, 3);

        /// <summary>Vigência da classificação.</summary>
        public Validity Validity { get; }

        /// <summary>Percentual de redução da alíquota da CBS.</summary>
        public decimal CbsReduction { get; }

        /// <summary>Percentual de redução da alíquota do IBS estadual.</summary>
        public decimal IbsStateReduction { get; }

        /// <summary>Percentual de redução da alíquota do IBS municipal.</summary>
        public decimal IbsCityReduction { get; }

        /// <summary>Modelos de documento fiscal em que o código é aceito (55 NF-e, 65 NFC-e, 57 CT-e, 91 NFS-e...).</summary>
        public IReadOnlyList<int> DocumentModels { get; }

        /// <summary>Descrição oficial.</summary>
        public string Description { get; }

        /// <summary>Valida o código nas tabelas embutidas.</summary>
        /// <param name="text">Código de 6 dígitos.</param>
        /// <returns>A classificação; ou a falha <see cref="IbsCbsErrorCodes.ClassTrib"/>.</returns>
        public static Result<ClassTrib> Create(string? text) => Create(text, TaxTables.Embedded);

        /// <summary>Valida o código nas tabelas informadas.</summary>
        /// <param name="text">Código de 6 dígitos.</param>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <returns>A classificação; ou a falha <see cref="IbsCbsErrorCodes.ClassTrib"/> ou a do provedor de tabelas.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<ClassTrib> Create(string? text, TaxTables tables) => Guard.NotNull(tables, nameof(tables)).FindClassTrib(Chars.Clean(text));

        /// <summary>Indica se o texto é um código de classificação existente.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Indica se o código é aceito no modelo de documento.</summary>
        /// <param name="model">Modelo (55, 65, 57, 91...).</param>
        /// <returns><see langword="true"/> quando o modelo está em <see cref="DocumentModels"/>.</returns>
        public bool IsAllowedIn(int model) => DocumentModels.Contains(model);

        /// <summary>Percentual de redução de alíquota do tributo.</summary>
        /// <param name="tribute">CBS, IBS estadual ou IBS municipal.</param>
        /// <returns>O percentual de redução (0 a 100).</returns>
        public decimal ReductionFor(TaxReformTribute tribute) =>
            tribute == TaxReformTribute.Cbs ? CbsReduction : tribute == TaxReformTribute.IbsState ? IbsStateReduction : IbsCityReduction;
    }
}
