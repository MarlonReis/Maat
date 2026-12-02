namespace MaatLib.Identity.Address
{
    /// <summary>Município da tabela do IBGE.</summary>
    /// <remarks>Divisão Territorial Brasileira (DTB) do IBGE. Obtido por <see cref="IdentityTables.FindCity"/>.</remarks>
    public sealed class IbgeCity
    {
        internal IbgeCity(string code, string name, string state)
        {
            Code = code;
            Name = name;
            State = state;
        }

        /// <summary>Código IBGE com 7 dígitos.</summary>
        public string Code { get; }

        /// <summary>Nome oficial do município.</summary>
        public string Name { get; }

        /// <summary>Sigla da UF.</summary>
        public string State { get; }

        /// <summary>Nome e UF.</summary>
        /// <returns>Texto como <c>São Paulo/SP</c>.</returns>
        public override string ToString() => Name + "/" + State;
    }
}
