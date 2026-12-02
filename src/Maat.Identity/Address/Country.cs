namespace MaatLib.Identity.Address
{
    /// <summary>País da Tabela de Países do BACEN, usada na NF-e (cPais).</summary>
    /// <remarks>Obtido por <see cref="IdentityTables.FindCountry"/>. O Brasil é o código <c>1058</c>.</remarks>
    public sealed class Country
    {
        /// <summary>Código do Brasil na tabela do BACEN.</summary>
        public const string BrazilCode = "1058";

        internal Country(string code, string name)
        {
            Code = code;
            Name = name;
        }

        /// <summary>Código com 4 dígitos.</summary>
        public string Code { get; }

        /// <summary>Nome do país, em maiúsculas e sem acentos, como na tabela oficial.</summary>
        public string Name { get; }

        /// <summary>Código e nome.</summary>
        /// <returns>Texto como <c>1058 BRASIL</c>.</returns>
        public override string ToString() => Code + " " + Name;
    }
}
