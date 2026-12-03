using System;
using MaatLib.Tax.Internal;

namespace MaatLib.Tax.ReceitaFederal
{
    /// <summary>Grupo do código de enquadramento legal do IPI.</summary>
    /// <remarks>NT 2015.002 da NF-e: 001 a 099 imunidade, 101 a 199 suspensão, 301 a 399 isenção, 401 a 499 redução, 601 a 699 e 999 outros.</remarks>
    /// <example>
    /// <code>
    /// bool immune = IpiLegalFramework.Create("001").Value.Group == IpiLegalFrameworkGroup.Immunity; // true
    /// </code>
    /// </example>
    public enum IpiLegalFrameworkGroup
    {
        /// <summary>Outros, inclusive a tributação normal (999).</summary>
        Other = 0,

        /// <summary>Imunidade.</summary>
        Immunity = 1,

        /// <summary>Suspensão.</summary>
        Suspension = 2,

        /// <summary>Isenção.</summary>
        Exemption = 3,

        /// <summary>Redução.</summary>
        Reduction = 4,
    }

    /// <summary>Código de enquadramento legal do IPI (<c>cEnq</c>, 3 dígitos), com o grupo e os CST de entrada e de saída compatíveis.</summary>
    /// <remarks>IN RFB 1.443/2014, Anexo XIV, e NT 2015.002 da NF-e (campo <c>cEnq</c>, obrigatório desde 01/01/2016).</remarks>
    /// <example>
    /// <code>
    /// Result&lt;IpiLegalFramework&gt; cEnq = IpiLegalFramework.Create("999"); // tributação normal
    /// Maat.For(item).Field(x =&gt; x.IpiFramework).IpiLegalFramework().MatchesIpiCst(x =&gt; x.IpiCst).Validate();
    /// </code>
    /// </example>
    public sealed class IpiLegalFramework : TaxCode<IpiLegalFramework>
    {
        internal IpiLegalFramework(string value, IpiLegalFrameworkGroup group, string entryCst, string exitCst, string description)
            : base(value)
        {
            Group = group;
            EntryCst = entryCst;
            ExitCst = exitCst;
            Description = description;
        }

        /// <summary>Grupo do enquadramento.</summary>
        public IpiLegalFrameworkGroup Group { get; }

        /// <summary>CST de entrada exigido pelo enquadramento; vazio quando não há restrição (tributação normal).</summary>
        public string EntryCst { get; }

        /// <summary>CST de saída exigido pelo enquadramento; vazio quando não há restrição (tributação normal).</summary>
        public string ExitCst { get; }

        /// <summary>Descrição oficial, com o dispositivo legal.</summary>
        public string Description { get; }

        /// <summary>Valida o código nas tabelas embutidas.</summary>
        /// <param name="text">Código de 3 dígitos.</param>
        /// <returns>O enquadramento; ou a falha <see cref="CstErrorCodes.IpiLegalFramework"/>.</returns>
        public static Result<IpiLegalFramework> Create(string? text) => Create(text, TaxTables.Embedded);

        /// <summary>Valida o código nas tabelas informadas.</summary>
        /// <param name="text">Código de 3 dígitos.</param>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <returns>O enquadramento; ou a falha <see cref="CstErrorCodes.IpiLegalFramework"/> ou a do provedor de tabelas.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<IpiLegalFramework> Create(string? text, TaxTables tables) =>
            Guard.NotNull(tables, nameof(tables)).FindIpiLegalFramework(Chars.Clean(text));

        /// <summary>Indica se o texto é um código de enquadramento existente.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Indica se o CST do IPI é compatível com o enquadramento.</summary>
        /// <param name="cst">CST do IPI de 2 dígitos.</param>
        /// <returns><see langword="true"/> quando o enquadramento não restringe o CST ou quando ele é o CST de entrada ou de saída exigido.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="cst"/> é nulo.</exception>
        public bool Allows(string cst)
        {
            Guard.NotNull(cst, nameof(cst));
            return EntryCst.Length == 0 || string.Equals(cst, EntryCst, StringComparison.Ordinal) || string.Equals(cst, ExitCst, StringComparison.Ordinal);
        }
    }
}
