using System;
using MaatLib.Identity;
using MaatLib.Identity.Internal;

namespace MaatLib
{
    /// <summary>Regras de endereço: CEP, município do IBGE, país e coerência entre CEP, município e UF.</summary>
    /// <remarks>Namespace <c>MaatLib.Identity.Address</c>. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado.</remarks>
    public static class AddressRules
    {
        /// <summary>Exige CEP válido: 8 dígitos dentro da faixa de uma UF.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CepErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CepErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Faixas de CEP dos Correios. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(address).Field(x => x.ZipCode).Required().Cep().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cep<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, CepRule<T>(), message, code);

        /// <summary>Exige CEP válido: 8 dígitos dentro da faixa de uma UF.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CepErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CepErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Faixas de CEP dos Correios. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(address).Field(x => x.ZipCode).Required().Cep().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cep<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, CepRule<T>(), message, code);

        /// <summary>Exige que o CEP pertença à UF de outro campo. CEP inválido não é conferido (use <c>Cep()</c> antes).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="state">Função que obtém a sigla da UF do objeto, como <c>x => x.State</c>. UF nula não é conferida.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CepErrorCodes.StateMismatch"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CepErrorCodes.StateMismatch"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="state"/> é nulo.</exception>
        /// <remarks>Faixas de CEP dos Correios. A UF vai para o marcador <c>{compare}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(address).Field(x => x.ZipCode).Cep().MatchesState(x => x.State).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MatchesState<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> state, string? message = null, string? code = null)
            => Apply.Rule(builder, MatchesStateRule<T>(state), message, code);

        /// <summary>Exige que o CEP pertença à UF de outro campo. CEP inválido não é conferido (use <c>Cep()</c> antes).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="state">Função que obtém a sigla da UF do objeto, como <c>x => x.State</c>. UF nula não é conferida.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CepErrorCodes.StateMismatch"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CepErrorCodes.StateMismatch"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="state"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Faixas de CEP dos Correios. A UF vai para o marcador <c>{compare}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(address).Field(x => x.ZipCode).Cep().MatchesState(x => x.State).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MatchesState<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> state, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, MatchesStateRule<T>(state), message, code);

        /// <summary>Exige que o CEP seja da mesma UF do município de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="cityCode">Função que obtém o código IBGE do município, como <c>x => x.CityCode</c>. Código nulo ou inválido não é conferido.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CepErrorCodes.CityMismatch"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CepErrorCodes.CityMismatch"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="cityCode"/> é nulo.</exception>
        /// <remarks>Faixas de CEP dos Correios e DTB/IBGE. O código do município vai para o marcador <c>{compare}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(address).Field(x => x.ZipCode).Cep().MatchesCity(x => x.CityCode).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MatchesCity<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> cityCode, string? message = null, string? code = null)
            => Apply.Rule(builder, MatchesCityRule<T>(cityCode), message, code);

        /// <summary>Exige que o CEP seja da mesma UF do município de outro campo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="cityCode">Função que obtém o código IBGE do município, como <c>x => x.CityCode</c>. Código nulo ou inválido não é conferido.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CepErrorCodes.CityMismatch"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CepErrorCodes.CityMismatch"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="cityCode"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Faixas de CEP dos Correios e DTB/IBGE. O código do município vai para o marcador <c>{compare}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(address).Field(x => x.ZipCode).Cep().MatchesCity(x => x.CityCode).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> MatchesCity<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> cityCode, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, MatchesCityRule<T>(cityCode), message, code);

        /// <summary>Exige código de município do IBGE válido e existente na tabela embutida.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbgeErrorCodes.City"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbgeErrorCodes.City"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Divisão Territorial Brasileira (DTB) do IBGE. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(address).Field(x => x.CityCode).Required().IbgeCityCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IbgeCityCode<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, IbgeCityCodeRule<T>(), message, code);

        /// <summary>Exige código de município do IBGE válido e existente na tabela embutida.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbgeErrorCodes.City"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbgeErrorCodes.City"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Divisão Territorial Brasileira (DTB) do IBGE. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(address).Field(x => x.CityCode).Required().IbgeCityCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> IbgeCityCode<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, IbgeCityCodeRule<T>(), message, code);

        /// <summary>Exige que o município pertença à UF de outro campo. Código inválido não é conferido (use <c>IbgeCityCode()</c> antes).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="state">Função que obtém a sigla da UF do objeto, como <c>x => x.State</c>. UF nula não é conferida.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbgeErrorCodes.CityStateMismatch"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbgeErrorCodes.CityStateMismatch"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="state"/> é nulo.</exception>
        /// <remarks>DTB/IBGE. A UF vai para o marcador <c>{compare}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(address).Field(x => x.CityCode).IbgeCityCode().CityInState(x => x.State).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> CityInState<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> state, string? message = null, string? code = null)
            => Apply.Rule(builder, CityInStateRule<T>(state), message, code);

        /// <summary>Exige que o município pertença à UF de outro campo. Código inválido não é conferido (use <c>IbgeCityCode()</c> antes).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="state">Função que obtém a sigla da UF do objeto, como <c>x => x.State</c>. UF nula não é conferida.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbgeErrorCodes.CityStateMismatch"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbgeErrorCodes.CityStateMismatch"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="state"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>DTB/IBGE. A UF vai para o marcador <c>{compare}</c>. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(address).Field(x => x.CityCode).IbgeCityCode().CityInState(x => x.State).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> CityInState<T>(this IRuleBuilder<T, string?> builder, Func<T, string?> state, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, CityInStateRule<T>(state), message, code);

        /// <summary>Exige código de país da tabela do BACEN (cPais), como <c>1058</c> para o Brasil.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbgeErrorCodes.Country"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbgeErrorCodes.Country"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Tabela de Países do BACEN usada na NF-e. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(address).Field(x => x.CountryCode).Required().CountryCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> CountryCode<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, CountryCodeRule<T>(), message, code);

        /// <summary>Exige código de país da tabela do BACEN (cPais), como <c>1058</c> para o Brasil.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="IbgeErrorCodes.Country"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="IbgeErrorCodes.Country"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Tabela de Países do BACEN usada na NF-e. Nulo é considerado válido; combine com <c>Required</c> para exigir o campo.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(address).Field(x => x.CountryCode).Required().CountryCode().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> CountryCode<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, CountryCodeRule<T>(), message, code);

        private static TextRule<T> CepRule<T>()
            => new TextRule<T>(CepErrorCodes.Invalid, () => IdentityMessages.CepInvalid, Identity.Address.Cep.IsValid);

        private static CompareTextRule<T> MatchesStateRule<T>(Func<T, string?> state)
            => new CompareTextRule<T>(CepErrorCodes.StateMismatch, () => IdentityMessages.CepStateMismatch, Guard.NotNull(state, nameof(state)), (cep, uf) => Identity.Address.Cep.Create(cep).Map(value => value.BelongsTo(uf)).GetValueOrDefault(true));

        private static CompareTextRule<T> MatchesCityRule<T>(Func<T, string?> cityCode)
            => new CompareTextRule<T>(CepErrorCodes.CityMismatch, () => IdentityMessages.CepCityMismatch, Guard.NotNull(cityCode, nameof(cityCode)), (cep, city) => Identity.Address.Cep.Create(cep).Bind(value => Identity.Address.IbgeCityCode.Create(city).Map(found => value.BelongsTo(found.State))).GetValueOrDefault(true));

        private static TextRule<T> IbgeCityCodeRule<T>()
            => new TextRule<T>(IbgeErrorCodes.City, () => IdentityMessages.IbgeCity, Identity.Address.IbgeCityCode.IsValid);

        private static CompareTextRule<T> CityInStateRule<T>(Func<T, string?> state)
            => new CompareTextRule<T>(IbgeErrorCodes.CityStateMismatch, () => IdentityMessages.IbgeCityStateMismatch, Guard.NotNull(state, nameof(state)), (city, uf) => Identity.Address.IbgeCityCode.Create(city).Map(found => string.Equals(found.State, uf.Trim(), StringComparison.OrdinalIgnoreCase)).GetValueOrDefault(true));

        private static TextRule<T> CountryCodeRule<T>()
            => new TextRule<T>(IbgeErrorCodes.Country, () => IdentityMessages.IbgeCountry, value => IdentityTables.Embedded.FindCountry(Chars.Clean(value)).IsSuccess);
    }
}
