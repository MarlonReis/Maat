using System;
using MaatLib.Tax.Internal;
using MaatLib.Time;

namespace MaatLib.Tax.TaxReform
{
    /// <summary>Exigência de um grupo do leiaute IBS/CBS para um CST.</summary>
    /// <remarks>Informe Técnico 2025.002 (tabela de CST): cada grupo do <c>gIBSCBS</c> é obrigatório, opcional ou vedado conforme o CST.</remarks>
    /// <example>
    /// <code>
    /// bool required = IbsCbsCst.Create("200").Value.Reduction == GroupRequirement.Required; // true
    /// </code>
    /// </example>
    public enum GroupRequirement
    {
        /// <summary>Vedado: o grupo não pode ser informado.</summary>
        Forbidden = 0,

        /// <summary>Opcional.</summary>
        Optional = 1,

        /// <summary>Obrigatório.</summary>
        Required = 2,
    }

    /// <summary>CST do IBS e da CBS (3 dígitos), com a exigência dos grupos do leiaute.</summary>
    /// <remarks>
    /// LC 214/2025 e Informe Técnico 2025.002 (v1.60), tabela de CST do IBS e da CBS, com vigência desde 01/01/2026. O código de classificação
    /// tributária (<see cref="ClassTrib"/>) começa pelo CST.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;IbsCbsCst&gt; cst = IbsCbsCst.Create("200"); // alíquota reduzida
    /// Maat.For(item).Field(x =&gt; x.IbsCbsCst).IbsCbsCst().Validate();
    /// </code>
    /// </example>
    public sealed class IbsCbsCst : TaxCode<IbsCbsCst>
    {
        internal IbsCbsCst(string value, Validity validity, string description, GroupRequirement reduction, GroupRequirement deferral, GroupRequirement monophasic, GroupRequirement creditTransfer)
            : base(value)
        {
            Validity = validity;
            Description = description;
            Reduction = reduction;
            Deferral = deferral;
            Monophasic = monophasic;
            CreditTransfer = creditTransfer;
        }

        /// <summary>Vigência do CST.</summary>
        public Validity Validity { get; }

        /// <summary>Descrição oficial.</summary>
        public string Description { get; }

        /// <summary>Exigência do grupo de redução de alíquota (<c>gRed</c>).</summary>
        public GroupRequirement Reduction { get; }

        /// <summary>Exigência do grupo de diferimento (<c>gDif</c>).</summary>
        public GroupRequirement Deferral { get; }

        /// <summary>Exigência do grupo de tributação monofásica (<c>gIBSCBSMono</c>).</summary>
        public GroupRequirement Monophasic { get; }

        /// <summary>Exigência do grupo de transferência de crédito (<c>gTransfCred</c>).</summary>
        public GroupRequirement CreditTransfer { get; }

        /// <summary>Valida o CST nas tabelas embutidas.</summary>
        /// <param name="text">Código de 3 dígitos.</param>
        /// <returns>O CST; ou a falha <see cref="IbsCbsErrorCodes.Cst"/>.</returns>
        public static Result<IbsCbsCst> Create(string? text) => Create(text, TaxTables.Embedded);

        /// <summary>Valida o CST nas tabelas informadas.</summary>
        /// <param name="text">Código de 3 dígitos.</param>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <returns>O CST; ou a falha <see cref="IbsCbsErrorCodes.Cst"/> ou a do provedor de tabelas.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<IbsCbsCst> Create(string? text, TaxTables tables) => Guard.NotNull(tables, nameof(tables)).FindIbsCbsCst(Chars.Clean(text));

        /// <summary>Indica se o texto é um CST do IBS e da CBS.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Exigência do grupo da NF-e para o CST.</summary>
        /// <param name="group">Grupo de redução, diferimento, monofasia ou transferência de crédito.</param>
        /// <returns>Se o grupo é obrigatório, opcional ou vedado.</returns>
        public GroupRequirement RequirementFor(IbsCbsGroup group) =>
            group == IbsCbsGroup.Reduction ? Reduction : group == IbsCbsGroup.Deferral ? Deferral : group == IbsCbsGroup.Monophasic ? Monophasic : CreditTransfer;
    }
}
