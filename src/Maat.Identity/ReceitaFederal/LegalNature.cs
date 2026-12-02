namespace MaatLib.Identity.ReceitaFederal
{
    /// <summary>Natureza jurídica da tabela CONCLA usada no CNPJ.</summary>
    /// <remarks>Tabela de Natureza Jurídica 2021 (CONCLA/IBGE), com 4 dígitos: 3 de código e 1 verificador. Obtida por <see cref="IdentityTables.FindLegalNature"/>.</remarks>
    /// <example>
    /// <code>
    /// LegalNature ltda = IdentityTables.Embedded.FindLegalNature("2062").Value; // "206-2 Sociedade Empresária Limitada"
    /// </code>
    /// </example>
    public sealed class LegalNature
    {
        internal LegalNature(string code, string description)
        {
            Code = code;
            Description = description;
        }

        /// <summary>Código com 4 dígitos, sem máscara.</summary>
        public string Code { get; }

        /// <summary>Descrição oficial.</summary>
        public string Description { get; }

        /// <summary>Código com máscara.</summary>
        /// <returns>Texto no formato <c>000-0</c>, como <c>206-2</c>.</returns>
        public string Format() => Code.Substring(0, 3) + "-" + Code.Substring(3);

        /// <summary>Código com máscara e descrição.</summary>
        /// <returns>Texto como <c>206-2 Sociedade Empresária Limitada</c>.</returns>
        public override string ToString() => Format() + " " + Description;
    }
}
