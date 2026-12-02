using System;
using System.Collections.Generic;
using MaatLib.Identity;
using MaatLib.Identity.Internal;

namespace MaatLib.Brazil
{
    /// <summary>Unidade da Federação: sigla, código IBGE, nome, região e fuso horário principal.</summary>
    /// <remarks>
    /// Códigos e siglas da Divisão Territorial Brasileira do IBGE (27 UFs, códigos 11 a 53).
    /// O fuso principal segue a Lei 12.876/2013; algumas UFs têm municípios em outro fuso (Fernando de Noronha em PE e o oeste do AM).
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;BrazilianState&gt; sp = BrazilianState.FromAbbreviation("sp");   // São Paulo, código 35
    /// Maat.For(address).Field(x =&gt; x.State).Required().State().Validate();
    /// </code>
    /// </example>
    public sealed class BrazilianState : IEquatable<BrazilianState>
    {
        private static readonly BrazilianState[] States =
        {
            new BrazilianState("RO", 11, "Rondônia", BrazilianTimeZone.Manaus),
            new BrazilianState("AC", 12, "Acre", BrazilianTimeZone.RioBranco),
            new BrazilianState("AM", 13, "Amazonas", BrazilianTimeZone.Manaus),
            new BrazilianState("RR", 14, "Roraima", BrazilianTimeZone.Manaus),
            new BrazilianState("PA", 15, "Pará", BrazilianTimeZone.Brasilia),
            new BrazilianState("AP", 16, "Amapá", BrazilianTimeZone.Brasilia),
            new BrazilianState("TO", 17, "Tocantins", BrazilianTimeZone.Brasilia),
            new BrazilianState("MA", 21, "Maranhão", BrazilianTimeZone.Brasilia),
            new BrazilianState("PI", 22, "Piauí", BrazilianTimeZone.Brasilia),
            new BrazilianState("CE", 23, "Ceará", BrazilianTimeZone.Brasilia),
            new BrazilianState("RN", 24, "Rio Grande do Norte", BrazilianTimeZone.Brasilia),
            new BrazilianState("PB", 25, "Paraíba", BrazilianTimeZone.Brasilia),
            new BrazilianState("PE", 26, "Pernambuco", BrazilianTimeZone.Brasilia),
            new BrazilianState("AL", 27, "Alagoas", BrazilianTimeZone.Brasilia),
            new BrazilianState("SE", 28, "Sergipe", BrazilianTimeZone.Brasilia),
            new BrazilianState("BA", 29, "Bahia", BrazilianTimeZone.Brasilia),
            new BrazilianState("MG", 31, "Minas Gerais", BrazilianTimeZone.Brasilia),
            new BrazilianState("ES", 32, "Espírito Santo", BrazilianTimeZone.Brasilia),
            new BrazilianState("RJ", 33, "Rio de Janeiro", BrazilianTimeZone.Brasilia),
            new BrazilianState("SP", 35, "São Paulo", BrazilianTimeZone.Brasilia),
            new BrazilianState("PR", 41, "Paraná", BrazilianTimeZone.Brasilia),
            new BrazilianState("SC", 42, "Santa Catarina", BrazilianTimeZone.Brasilia),
            new BrazilianState("RS", 43, "Rio Grande do Sul", BrazilianTimeZone.Brasilia),
            new BrazilianState("MS", 50, "Mato Grosso do Sul", BrazilianTimeZone.Manaus),
            new BrazilianState("MT", 51, "Mato Grosso", BrazilianTimeZone.Manaus),
            new BrazilianState("GO", 52, "Goiás", BrazilianTimeZone.Brasilia),
            new BrazilianState("DF", 53, "Distrito Federal", BrazilianTimeZone.Brasilia),
        };

        private BrazilianState(string abbreviation, int ibgeCode, string name, BrazilianTimeZone timeZone)
            => (Abbreviation, IbgeCode, Name, TimeZone) = (abbreviation, ibgeCode, name, timeZone);

        /// <summary>As 27 UFs, na ordem do código IBGE.</summary>
        public static IReadOnlyList<BrazilianState> All => States;

        /// <summary>Sigla com duas letras maiúsculas, como <c>SP</c>.</summary>
        public string Abbreviation { get; }

        /// <summary>Código IBGE da UF, de 11 a 53.</summary>
        public int IbgeCode { get; }

        /// <summary>Nome oficial, como <c>São Paulo</c>.</summary>
        public string Name { get; }

        /// <summary>Grande região, dada pelo primeiro dígito do código IBGE.</summary>
        public BrazilianRegion Region => (BrazilianRegion)(IbgeCode / 10);

        /// <summary>Fuso horário principal da UF.</summary>
        public BrazilianTimeZone TimeZone { get; }

        /// <summary>Busca a UF pela sigla, ignorando caixa e espaços nas extremidades.</summary>
        /// <param name="abbreviation">Sigla, como <c>SP</c> ou <c>sp</c>.</param>
        /// <returns>A UF; ou a falha <see cref="BrazilErrorCodes.State"/> quando a sigla não existe.</returns>
        /// <remarks>Siglas da DTB/IBGE. <c>EX</c> (exterior) não é UF.</remarks>
        public static Result<BrazilianState> FromAbbreviation(string? abbreviation)
        {
            var key = abbreviation?.Trim().ToUpperInvariant();
            foreach (var state in States)
            {
                if (string.Equals(state.Abbreviation, key, StringComparison.Ordinal))
                {
                    return Result.Success(state);
                }
            }

            return Fail.With<BrazilianState>(BrazilErrorCodes.State, IdentityMessages.StateNotFoundCreate, abbreviation);
        }

        /// <summary>Busca a UF pelo código IBGE.</summary>
        /// <param name="ibgeCode">Código de 11 a 53.</param>
        /// <returns>A UF; ou a falha <see cref="BrazilErrorCodes.StateIbgeCode"/> quando o código não existe.</returns>
        /// <remarks>Códigos da DTB/IBGE. São os dois primeiros dígitos do código de município e da chave de acesso dos documentos fiscais (cUF).</remarks>
        public static Result<BrazilianState> FromIbgeCode(int ibgeCode)
        {
            foreach (var state in States)
            {
                if (state.IbgeCode == ibgeCode)
                {
                    return Result.Success(state);
                }
            }

            return Fail.With<BrazilianState>(BrazilErrorCodes.StateIbgeCode, IdentityMessages.StateIbgeNotFoundCreate, ibgeCode);
        }

        /// <summary>Indica se a sigla é de uma UF.</summary>
        /// <param name="abbreviation">Sigla.</param>
        /// <returns><see langword="true"/> quando <see cref="FromAbbreviation"/> encontra a UF.</returns>
        public static bool IsValid(string? abbreviation) => FromAbbreviation(abbreviation).IsSuccess;

        /// <summary>Compara pela sigla.</summary>
        /// <param name="other">Outra UF.</param>
        /// <returns><see langword="true"/> quando é a mesma UF.</returns>
        public bool Equals(BrazilianState? other) => other is object && IbgeCode == other.IbgeCode;

        /// <summary>Compara com outro objeto.</summary>
        /// <param name="obj">Outro objeto.</param>
        /// <returns><see langword="true"/> quando é a mesma UF.</returns>
        public override bool Equals(object? obj) => Equals(obj as BrazilianState);

        /// <summary>Código de hash.</summary>
        /// <returns>O código IBGE.</returns>
        public override int GetHashCode() => IbgeCode;

        /// <summary>A sigla da UF.</summary>
        /// <returns>A sigla, como <c>SP</c>.</returns>
        public override string ToString() => Abbreviation;
    }
}
