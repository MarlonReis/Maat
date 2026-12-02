namespace MaatLib.Brazil
{
    /// <summary>Grandes regiões do Brasil definidas pelo IBGE.</summary>
    /// <remarks>Divisão regional do IBGE (1970, com a criação do Tocantins em 1988). O primeiro dígito do código IBGE da UF indica a região.</remarks>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1008:Enums should have zero value", Justification = "Os valores são o primeiro dígito do código IBGE da UF; não há região zero.")]
    public enum BrazilianRegion
    {
        /// <summary>Norte (códigos de UF 11 a 17).</summary>
        North = 1,

        /// <summary>Nordeste (códigos de UF 21 a 29).</summary>
        Northeast = 2,

        /// <summary>Sudeste (códigos de UF 31 a 35).</summary>
        Southeast = 3,

        /// <summary>Sul (códigos de UF 41 a 43).</summary>
        South = 4,

        /// <summary>Centro-Oeste (códigos de UF 50 a 53).</summary>
        CentralWest = 5,
    }
}
