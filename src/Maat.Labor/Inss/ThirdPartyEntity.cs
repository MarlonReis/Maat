namespace MaatLib.Labor.Inss
{
    /// <summary>Entidade ou fundo (terceiro) que recebe contribuição sobre a folha: salário-educação, INCRA, SENAI, SESI, SENAC, SESC, SEBRAE...</summary>
    /// <remarks>Cada entidade tem um código potência de 2 (0001, 0002, 0004...); o código de terceiros é a soma dos códigos das entidades.</remarks>
    /// <example>
    /// <code>
    /// foreach (ThirdPartyEntity entity in ThirdPartyCode.Create("0115").Value.Entities) { Console.WriteLine(entity.Name); }
    /// </code>
    /// </example>
    public sealed class ThirdPartyEntity
    {
        internal ThirdPartyEntity(int code, string name, decimal rate)
        {
            Code = code;
            Name = name;
            Rate = rate;
        }

        /// <summary>Código da entidade (potência de 2).</summary>
        public int Code { get; }

        /// <summary>Nome da entidade ou do fundo.</summary>
        public string Name { get; }

        /// <summary>Alíquota em percentual sobre a remuneração.</summary>
        public decimal Rate { get; }
    }
}
