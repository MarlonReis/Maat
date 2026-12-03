using System;
using MaatLib.Tax.Internal;

namespace MaatLib.Tax.TaxReform
{
    /// <summary>Alíquotas do IBS e da CBS fixadas em lei para um período da transição.</summary>
    /// <remarks>
    /// LC 214/2025, arts. 343 a 346: em 2026 (ano-teste), CBS de 0,9% e IBS estadual de 0,1%, destacados e compensáveis com PIS/COFINS;
    /// em 2027 e 2028, IBS de 0,05% estadual e 0,05% municipal. A CBS a partir de 2027 depende da alíquota de referência fixada pelo Senado
    /// (<see cref="Cbs"/> nulo).
    /// </remarks>
    /// <example>
    /// <code>
    /// IbsCbsRates rates = new TaxReformRates().For(new DateTime(2026, 7, 1)).Value; // CBS 0,9; IBS UF 0,1; IBS município 0
    /// </code>
    /// </example>
    public sealed class IbsCbsRates
    {
        internal IbsCbsRates(decimal? cbs, decimal ibsState, decimal ibsCity)
            => (Cbs, IbsState, IbsCity) = (cbs, ibsState, ibsCity);

        /// <summary>Alíquota da CBS em percentual; <see langword="null"/> quando ainda não fixada em lei.</summary>
        public decimal? Cbs { get; }

        /// <summary>Alíquota do IBS estadual em percentual.</summary>
        public decimal IbsState { get; }

        /// <summary>Alíquota do IBS municipal em percentual.</summary>
        public decimal IbsCity { get; }

        /// <summary>Alíquota do tributo.</summary>
        /// <param name="tribute">CBS, IBS estadual ou IBS municipal.</param>
        /// <returns>A alíquota em percentual, ou nula quando a CBS não tem alíquota fixada em lei para o ano.</returns>
        public decimal? RateFor(TaxReformTribute tribute) => tribute == TaxReformTribute.Cbs ? Cbs : tribute == TaxReformTribute.IbsState ? IbsState : IbsCity;
    }

    /// <summary>Alíquotas da transição da reforma tributária e cálculo do IBS e da CBS com redução e diferimento.</summary>
    /// <remarks>
    /// EC 132/2023 e LC 214/2025: ano-teste em 2026 (arts. 343 a 346), redução do ICMS e do ISS de 2029 a 2032 (para 90%, 80%, 70% e 60% das
    /// alíquotas) e extinção em 2033 (ADCT, art. 128, e LC 214/2025, arts. 361 e 362); Imposto Seletivo desde 2027; split payment (arts. 31 a 35)
    /// com início definido em regulamento. Valores em 2 casas, com <see cref="MidpointRounding.AwayFromZero"/>.
    /// </remarks>
    /// <example>
    /// <code>
    /// var reform = new TaxReformRates();
    /// decimal factor = reform.IcmsIssFactor(new DateTime(2030, 1, 1)).Value; // 0,8
    /// decimal cbs = TaxReformRates.Compute(1000m, 0.9m, 60m).Value;            // 3,60
    /// </code>
    /// </example>
    public sealed class TaxReformRates
    {
        private readonly TaxTables tables;

        /// <summary>Cria a consulta com as tabelas embutidas.</summary>
        public TaxReformRates()
            : this(TaxTables.Embedded)
        {
        }

        /// <summary>Cria a consulta com as tabelas informadas.</summary>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <exception cref="ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public TaxReformRates(TaxTables tables) => this.tables = Guard.NotNull(tables, nameof(tables));

        /// <summary>Calcula o tributo: base × alíquota × (1 − redução).</summary>
        /// <param name="taxBase">Base de cálculo, maior ou igual a zero.</param>
        /// <param name="rate">Alíquota em percentual, de 0 a 100.</param>
        /// <param name="reduction">Percentual de redução da alíquota, de 0 a 100.</param>
        /// <returns>O valor em 2 casas; ou a falha <see cref="IbsCbsErrorCodes.Amount"/>.</returns>
        public static Result<decimal> Compute(decimal taxBase, decimal rate, decimal reduction)
        {
            if (taxBase < 0m)
            {
                return Fail.Amount<decimal>(IbsCbsErrorCodes.Amount, nameof(taxBase), taxBase);
            }

            if (rate < 0m || rate > 100m)
            {
                return Fail.Amount<decimal>(IbsCbsErrorCodes.Amount, nameof(rate), rate);
            }

            return reduction < 0m || reduction > 100m
                ? Fail.Amount<decimal>(IbsCbsErrorCodes.Amount, nameof(reduction), reduction)
                : Result.Success(Money.Round(taxBase * rate / 100m * (100m - reduction) / 100m));
        }

        /// <summary>Calcula o valor diferido do tributo.</summary>
        /// <param name="tax">Tributo calculado, maior ou igual a zero.</param>
        /// <param name="deferral">Percentual de diferimento, de 0 a 100.</param>
        /// <returns>O valor diferido em 2 casas; ou a falha <see cref="IbsCbsErrorCodes.Amount"/>.</returns>
        public static Result<decimal> Deferred(decimal tax, decimal deferral)
        {
            if (tax < 0m)
            {
                return Fail.Amount<decimal>(IbsCbsErrorCodes.Amount, nameof(tax), tax);
            }

            return deferral < 0m || deferral > 100m ? Fail.Amount<decimal>(IbsCbsErrorCodes.Amount, nameof(deferral), deferral) : Result.Success(Money.Percent(tax, deferral));
        }

        /// <summary>Devolve as alíquotas fixadas em lei para a data.</summary>
        /// <param name="date">Data do fato gerador.</param>
        /// <returns>As alíquotas; ou a falha <see cref="IbsCbsErrorCodes.Rate"/> quando a lei não fixa alíquota para a data.</returns>
        public Result<IbsCbsRates> For(DateTime date) => tables.FindIbsCbsRates(date);

        /// <summary>Fator aplicado às alíquotas do ICMS e do ISS na transição.</summary>
        /// <param name="date">Data do fato gerador.</param>
        /// <returns>1 até 2028; 0,9, 0,8, 0,7 e 0,6 de 2029 a 2032; 0 a partir de 2033.</returns>
        public Result<decimal> IcmsIssFactor(DateTime date) => tables.FindTransitionFactor(date);

        /// <summary>Aplica o fator da transição a uma alíquota do ICMS ou do ISS.</summary>
        /// <param name="rate">Alíquota vigente em 2028, em percentual.</param>
        /// <param name="date">Data do fato gerador.</param>
        /// <returns>A alíquota reduzida, com 4 casas.</returns>
        public Result<decimal> TransitionRate(decimal rate, DateTime date) =>
            IcmsIssFactor(date).Map(factor => Math.Round(rate * factor, 4, MidpointRounding.AwayFromZero));

        /// <summary>Indica se a NCM está sujeita ao Imposto Seletivo na data.</summary>
        /// <param name="ncm">NCM com ou sem máscara.</param>
        /// <param name="date">Data do fato gerador.</param>
        /// <returns><see langword="true"/> quando alguma NCM/SH da lista do IS é prefixo da NCM e está vigente.</returns>
        /// <remarks>LC 214/2025, arts. 409 a 434 e Anexos XVII e XVIII (veículos, embarcações, aeronaves, fumo, bebidas alcoólicas e açucaradas, bens minerais).</remarks>
        public Result<bool> IsSubjectToSelectiveTax(string? ncm, DateTime date) => tables.IsSubjectToSelectiveTax(Chars.Clean(ncm), date);
    }
}
