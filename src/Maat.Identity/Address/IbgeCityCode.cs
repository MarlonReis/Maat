using System;
using MaatLib.Algorithms;
using MaatLib.Brazil;
using MaatLib.Identity.Internal;

namespace MaatLib.Identity.Address
{
    /// <summary>Código de município do IBGE: 2 dígitos da UF, 4 do município e 1 verificador, existente na tabela do IBGE.</summary>
    /// <remarks>
    /// Divisão Territorial Brasileira (DTB) do IBGE, usada na NF-e (cMun), no eSocial e na NFS-e. O DV é módulo 10 com pesos 1 e 2
    /// alternados sobre os 6 primeiros dígitos (produtos maiores que 9 têm os algarismos somados). Nove municípios criados depois
    /// da regra têm DV fora do cálculo e são aceitos como exceções conhecidas: 2201919, 2201988, 2202251, 2611533, 3117836,
    /// 3152131, 4305871, 5203939 e 5203962.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;IbgeCityCode&gt; city = IbgeCityCode.Create("3550308"); // city.Value.Name == "São Paulo"
    /// Maat.For(address).Field(x =&gt; x.CityCode).IbgeCityCode().CityInState(x =&gt; x.State).Validate();
    /// </code>
    /// </example>
    public sealed class IbgeCityCode : Identifier<IbgeCityCode>
    {
        private const string Document = "código de município IBGE";

        private static readonly string[] CheckDigitExceptions =
        {
            "2201919", "2201988", "2202251", "2611533", "3117836", "3152131", "4305871", "5203939", "5203962",
        };

        private IbgeCityCode(IbgeCity city)
            : base(city.Code)
        {
            Name = city.Name;
            State = city.State;
        }

        /// <summary>Nome do município.</summary>
        public string Name { get; }

        /// <summary>Sigla da UF.</summary>
        public string State { get; }

        /// <summary>Valida o código e confere a existência nas tabelas embutidas.</summary>
        /// <param name="text">Código com 7 dígitos.</param>
        /// <returns>
        /// O município; ou a falha <see cref="IbgeErrorCodes.CityFormat"/>, <see cref="IbgeErrorCodes.CityState"/> (prefixo não é código de UF),
        /// <see cref="IbgeErrorCodes.CityCheckDigit"/> ou <see cref="IbgeErrorCodes.CityNotFound"/>.
        /// </returns>
        public static Result<IbgeCityCode> Create(string? text) => Create(text, IdentityTables.Embedded);

        /// <summary>Valida o código e confere a existência nas tabelas informadas.</summary>
        /// <param name="text">Código com 7 dígitos.</param>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <returns>O município; ou as falhas de <see cref="Create(string)"/> e a do provedor de tabelas.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<IbgeCityCode> Create(string? text, IdentityTables tables)
        {
            if (tables is null)
            {
                throw new ArgumentNullException(nameof(tables));
            }

            var value = Chars.Clean(text);
            if (!Chars.AreDigits(value, 7))
            {
                return Fail.Format<IbgeCityCode>(IbgeErrorCodes.CityFormat, Document, text!, "7 dígitos");
            }

            if (BrazilianState.FromIbgeCode((Chars.Digit(value, 0) * 10) + Chars.Digit(value, 1)).IsFailure)
            {
                return Fail.With<IbgeCityCode>(IbgeErrorCodes.CityState, IdentityMessages.IbgeStateCreate, text);
            }

            if (Modulo10.ComputeDigit(value.Substring(0, 6)).Value != value[6] && Array.IndexOf(CheckDigitExceptions, value) < 0)
            {
                return Fail.CheckDigit<IbgeCityCode>(IbgeErrorCodes.CityCheckDigit, Document, text!);
            }

            return tables.FindCity(value).Map(city => new IbgeCityCode(city));
        }

        /// <summary>Indica se o texto é um código de município existente nas tabelas embutidas.</summary>
        /// <param name="text">Código com 7 dígitos.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>O código, que não tem máscara oficial.</summary>
        /// <returns>Os 7 dígitos.</returns>
        public override string Format() => Value;

        /// <summary>O código de município é dado público: devolve o mesmo que <see cref="Format"/>.</summary>
        /// <returns>Os 7 dígitos.</returns>
        public override string Mask() => Value;
    }
}
