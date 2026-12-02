using System;
using MaatLib.Identity.Internal;
using MaatLib.Text;

namespace MaatLib.Identity.RfbRegistries
{
    /// <summary>Subclasse da CNAE 2.3 (7 dígitos), com seção, divisão, grupo, classe e descrição.</summary>
    /// <remarks>
    /// CNAE 2.3 (CONCLA/IBGE), usada no CNPJ para a atividade principal e as secundárias. Estrutura: seção (letra), divisão (2 dígitos),
    /// grupo (3), classe (5, com dígito verificador) e subclasse (7). A existência é conferida na tabela de <see cref="IdentityTables"/>.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Cnae&gt; cnae = Cnae.Create("6201-5/01"); // seção J, "DESENVOLVIMENTO DE PROGRAMAS DE COMPUTADOR SOB ENCOMENDA"
    /// Maat.For(company).Field(x =&gt; x.MainActivity).Required().Cnae().Validate();
    /// </code>
    /// </example>
    public sealed class Cnae : Identifier<Cnae>
    {
        private const string Sections = "AAA-BBBBBCCCCCCCCCCCCCCCCCCCCCCCC-DEEEE-FFF-GGG-HHHHH-II-JJJJJJKKK-LMMMMMMM-NNNNNN-OPQQQ-RRRRSSST-U";

        private Cnae(string value, string description)
            : base(value) => Description = description;

        /// <summary>Descrição oficial da subclasse.</summary>
        public string Description { get; }

        /// <summary>Seção (letra de A a U).</summary>
        public char Section => Sections[int.Parse(Division, System.Globalization.CultureInfo.InvariantCulture) - 1];

        /// <summary>Divisão (2 dígitos).</summary>
        public string Division => Value.Substring(0, 2);

        /// <summary>Grupo (3 dígitos).</summary>
        public string Group => Value.Substring(0, 3);

        /// <summary>Classe (5 dígitos, o último verificador).</summary>
        public string Class => Value.Substring(0, 5);

        /// <summary>Valida a subclasse nas tabelas embutidas.</summary>
        /// <param name="text">Subclasse com ou sem máscara, como <c>6201-5/01</c>.</param>
        /// <returns>A subclasse; ou a falha <see cref="CnaeErrorCodes.Format"/> (não tem 7 dígitos) ou <see cref="CnaeErrorCodes.NotFound"/>.</returns>
        public static Result<Cnae> Create(string? text) => Create(text, IdentityTables.Embedded);

        /// <summary>Valida a subclasse nas tabelas informadas.</summary>
        /// <param name="text">Subclasse com ou sem máscara.</param>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <returns>A subclasse; ou a falha <see cref="CnaeErrorCodes.Format"/>, <see cref="CnaeErrorCodes.NotFound"/> ou a do provedor de tabelas.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<Cnae> Create(string? text, IdentityTables tables)
        {
            if (tables is null)
            {
                throw new ArgumentNullException(nameof(tables));
            }

            var value = Chars.Clean(text);
            return Chars.AreDigits(value, 7)
                ? tables.FindCnae(value).Map(description => new Cnae(value, description))
                : Fail.Format<Cnae>(CnaeErrorCodes.Format, "código CNAE", text!, "7 dígitos");
        }

        /// <summary>Indica se o texto é uma subclasse CNAE existente nas tabelas embutidas.</summary>
        /// <param name="text">Subclasse com ou sem máscara.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Subclasse com máscara.</summary>
        /// <returns>Texto no formato <c>0000-0/00</c>.</returns>
        public override string Format() => Masker.Apply(Value, "0000-0/00").Value;

        /// <summary>A CNAE é dado público: devolve o mesmo que <see cref="Format"/>.</summary>
        /// <returns>Texto no formato <c>0000-0/00</c>.</returns>
        public override string Mask() => Format();
    }
}
