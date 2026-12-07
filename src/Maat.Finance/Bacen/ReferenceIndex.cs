using System;

namespace MaatLib.Finance.Bacen
{
    /// <summary>Indicador de referência usado em contratos e na correção de valores.</summary>
    /// <remarks>
    /// SELIC (Copom, Resolução BCB 46/2020), CDI (B3), TR (Lei 8.177/1991 e Resolução CMN 4.624/2018), IPCA (IBGE) e PTAX (Circular BCB 3.506/2010).
    /// A série do SGS de cada indicador está em <see cref="ReferenceIndexes.SgsSeries"/>.
    /// </remarks>
    public enum ReferenceIndex
    {
        /// <summary>Taxa SELIC diária.</summary>
        Selic = 0,

        /// <summary>Taxa DI (CDI) diária.</summary>
        Cdi = 1,

        /// <summary>Taxa Referencial.</summary>
        Tr = 2,

        /// <summary>IPCA mensal.</summary>
        Ipca = 3,

        /// <summary>PTAX de venda do dólar.</summary>
        Ptax = 4,
    }

    /// <summary>Conversão dos indicadores de referência a partir do nome e da série do SGS do Banco Central.</summary>
    /// <remarks>Sistema Gerenciador de Séries Temporais (SGS) do Banco Central: SELIC 11, CDI 12, TR 226, IPCA 433 e PTAX de venda 1.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;ReferenceIndex&gt; index = ReferenceIndexes.Parse("ipca");
    /// int series = ReferenceIndexes.SgsSeries(index.Value); // 433
    /// </code>
    /// </example>
    public static class ReferenceIndexes
    {
        private static readonly string[] Names = { "SELIC", "CDI", "TR", "IPCA", "PTAX" };
        private static readonly int[] Series = { 11, 12, 226, 433, 1 };

        /// <summary>Converte o nome do indicador, sem diferenciar maiúsculas.</summary>
        /// <param name="name">Nome: SELIC, CDI, TR, IPCA ou PTAX.</param>
        /// <returns>Sucesso com o indicador; ou falha <see cref="BankErrorCodes.ReferenceIndex"/>.</returns>
        public static Result<ReferenceIndex> Parse(string? name)
        {
            var index = Array.IndexOf(Names, string.Concat(name, null).Trim().ToUpperInvariant());
            return index < 0
                ? Internal.Fail.NotFound<ReferenceIndex>(BankErrorCodes.ReferenceIndex, "indicador de referência", string.Concat(name, null))
                : Result.Success((ReferenceIndex)index);
        }

        /// <summary>Devolve o número da série do indicador no SGS do Banco Central.</summary>
        /// <param name="index">Indicador.</param>
        /// <returns>O número da série.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> não é um valor definido.</exception>
        public static int SgsSeries(ReferenceIndex index) =>
            index >= ReferenceIndex.Selic && index <= ReferenceIndex.Ptax ? Series[(int)index] : throw new ArgumentOutOfRangeException(nameof(index));

        /// <summary>Indica se o texto é o nome de um indicador.</summary>
        /// <param name="name">Nome.</param>
        /// <returns><see langword="true"/> quando <see cref="Parse"/> teria sucesso.</returns>
        public static bool IsValid(string? name) => Parse(name).IsSuccess;
    }
}
