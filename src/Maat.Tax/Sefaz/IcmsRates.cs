using System;
using MaatLib.Brazil;
using MaatLib.Tax.Internal;

namespace MaatLib.Tax.Sefaz
{
    /// <summary>Alíquota modal interna do ICMS de uma UF, com o adicional do fundo de combate à pobreza (FCP) cobrado em geral.</summary>
    /// <remarks>Leis estaduais do ICMS e ADCT, art. 82 (FCP). Produtos com alíquota própria (combustíveis, energia, bebidas...) vêm da tabela do ERP.</remarks>
    /// <example>
    /// <code>
    /// InternalIcmsRate rj = new IcmsRates().Internal("RJ", new DateTime(2026, 6, 1)).Value; // 20% + 2% de FECP
    /// </code>
    /// </example>
    public sealed class InternalIcmsRate
    {
        internal InternalIcmsRate(string state, decimal rate, decimal povertyFund)
            => (State, Rate, PovertyFund) = (state, rate, povertyFund);

        /// <summary>UF.</summary>
        public string State { get; }

        /// <summary>Alíquota modal, em percentual.</summary>
        public decimal Rate { get; }

        /// <summary>Adicional geral do FCP, em percentual (zero quando a UF não cobra em geral).</summary>
        public decimal PovertyFund { get; }

        /// <summary>Carga total (<see cref="Rate"/> mais <see cref="PovertyFund"/>).</summary>
        public decimal Total => Rate + PovertyFund;
    }

    /// <summary>Alíquotas do ICMS: a modal interna de cada UF, por vigência, e a interestadual de 4%, 7% ou 12%.</summary>
    /// <remarks>
    /// Resolução do Senado 22/1989 (7% das regiões Sul e Sudeste, exceto o Espírito Santo, para Norte, Nordeste, Centro-Oeste e Espírito Santo;
    /// 12% nos demais casos) e Resolução do Senado 13/2012 (4% para as origens 1, 2, 3 e 8). As alíquotas internas vêm de <see cref="TaxTables"/>.
    /// </remarks>
    /// <example>
    /// <code>
    /// decimal rate = IcmsRates.Interstate("SP", "BA", IcmsOrigin.National).Value; // 7
    /// decimal imported = IcmsRates.Interstate("SP", "RJ", IcmsOrigin.ForeignDirectImport).Value; // 4
    /// </code>
    /// </example>
    public sealed class IcmsRates
    {
        private readonly TaxTables tables;

        /// <summary>Cria a consulta com as tabelas embutidas.</summary>
        public IcmsRates()
            : this(TaxTables.Embedded)
        {
        }

        /// <summary>Cria a consulta com as tabelas informadas.</summary>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <exception cref="ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public IcmsRates(TaxTables tables) => this.tables = Guard.NotNull(tables, nameof(tables));

        /// <summary>Devolve a alíquota interestadual da operação.</summary>
        /// <param name="origin">UF de origem.</param>
        /// <param name="destination">UF de destino.</param>
        /// <param name="productOrigin">Origem da mercadoria.</param>
        /// <returns>4, 7 ou 12; ou a falha <see cref="IcmsErrorCodes.InterstateRate"/> quando alguma UF é inválida ou as duas são iguais.</returns>
        public static Result<decimal> Interstate(string? origin, string? destination, IcmsOrigin productOrigin)
        {
            if (!BrazilianState.FromAbbreviation(origin).TryGetValue(out var from) || !BrazilianState.FromAbbreviation(destination).TryGetValue(out var to))
            {
                return Fail.With<decimal>(IcmsErrorCodes.InterstateRate, TaxMessages.IcmsInterstateCreate, origin, destination);
            }

            return from.Equals(to)
                ? Fail.With<decimal>(IcmsErrorCodes.InterstateRate, TaxMessages.IcmsInternalOperationCreate, from)
                : Result.Success(RateFor(from, to, productOrigin));
        }

        /// <summary>Indica se a origem da mercadoria leva à alíquota interestadual de 4% (Resolução do Senado 13/2012).</summary>
        /// <param name="productOrigin">Origem da mercadoria.</param>
        /// <returns><see langword="true"/> para as origens 1, 2, 3 e 8.</returns>
        public static bool IsImported(IcmsOrigin productOrigin) =>
            productOrigin == IcmsOrigin.ForeignDirectImport || productOrigin == IcmsOrigin.ForeignDomesticPurchase
            || productOrigin == IcmsOrigin.NationalImportContentAbove40 || productOrigin == IcmsOrigin.NationalImportContentAbove70;

        /// <summary>Devolve a alíquota modal interna da UF vigente na data.</summary>
        /// <param name="state">Sigla da UF.</param>
        /// <param name="date">Data da operação.</param>
        /// <returns>A alíquota; ou a falha <see cref="IcmsErrorCodes.InternalRate"/> quando não há alíquota vigente para a UF na data.</returns>
        public Result<InternalIcmsRate> Internal(string? state, DateTime date) =>
            tables.FindInternalIcmsRate(string.Concat(state, null).Trim().ToUpperInvariant(), date);

        private static decimal RateFor(BrazilianState from, BrazilianState to, IcmsOrigin productOrigin)
        {
            if (IsImported(productOrigin))
            {
                return 4m;
            }

            return IsSouthOrSoutheastExceptEspiritoSanto(from) && !IsSouthOrSoutheastExceptEspiritoSanto(to) ? 7m : 12m;
        }

        private static bool IsSouthOrSoutheastExceptEspiritoSanto(BrazilianState state) =>
            (state.Region == BrazilianRegion.South || state.Region == BrazilianRegion.Southeast) && state.Abbreviation != "ES";
    }
}
