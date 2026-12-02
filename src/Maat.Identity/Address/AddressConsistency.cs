using System;
using MaatLib.Identity.Internal;

namespace MaatLib.Identity.Address
{
    /// <summary>Consistência entre CEP, município do IBGE e UF de um endereço.</summary>
    /// <remarks>
    /// Confere a faixa do CEP e a UF do município contra a UF informada, acumulando os erros (validação aplicativa).
    /// É a mesma verificação feita pela SEFAZ na NF-e (cMun coerente com a UF do emitente e do destinatário) e pelos Correios.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Unit&gt; ok = AddressConsistency.Check("01310-100", "3550308", "SP"); // sucesso
    /// </code>
    /// </example>
    public static class AddressConsistency
    {
        /// <summary>Confere CEP, município e UF nas tabelas embutidas.</summary>
        /// <param name="cep">CEP com ou sem máscara.</param>
        /// <param name="cityCode">Código de município do IBGE.</param>
        /// <param name="state">Sigla da UF.</param>
        /// <returns>
        /// Sucesso quando tudo é coerente; ou todas as falhas encontradas: as de <see cref="Cep.Create"/> e <see cref="IbgeCityCode.Create(string)"/>,
        /// <see cref="CepErrorCodes.StateMismatch"/> (CEP de outra UF) e <see cref="IbgeErrorCodes.CityStateMismatch"/> (município de outra UF).
        /// </returns>
        public static Result<Unit> Check(string? cep, string? cityCode, string? state) => Check(cep, cityCode, state, IdentityTables.Embedded);

        /// <summary>Confere CEP, município e UF nas tabelas informadas.</summary>
        /// <param name="cep">CEP com ou sem máscara.</param>
        /// <param name="cityCode">Código de município do IBGE.</param>
        /// <param name="state">Sigla da UF.</param>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <returns>Sucesso, ou todas as falhas encontradas.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<Unit> Check(string? cep, string? cityCode, string? state, IdentityTables tables)
        {
            var cepResult = Cep.Create(cep).Bind(value => value.BelongsTo(state)
                ? Result.Success()
                : Fail.With<Unit>(CepErrorCodes.StateMismatch, IdentityMessages.CepStateMismatchCreate, cep, state));
            var cityResult = IbgeCityCode.Create(cityCode, tables).Bind(city => string.Equals(city.State, state?.Trim(), StringComparison.OrdinalIgnoreCase)
                ? Result.Success()
                : Fail.With<Unit>(IbgeErrorCodes.CityStateMismatch, IdentityMessages.IbgeCityStateMismatchCreate, cityCode, state));
            return Result.Combine(cepResult, cityResult);
        }
    }
}
