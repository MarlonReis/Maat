using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.Inss
{
    /// <summary>Código de terceiros (outras entidades e fundos) da folha: 4 dígitos, soma dos códigos das entidades.</summary>
    /// <remarks>
    /// eSocial S-1.3, Tabela 04, campos <c>codTercs</c> e <c>codTercsSusp</c> do S-1020; Lei 8.212/1991, art. 94. Exemplo: FPAS 515 tem o código
    /// cheio 0115 = salário-educação (0001) + INCRA (0002) + SENAC (0016) + SESC (0032) + SEBRAE (0064), com 5,8% de alíquota somada.
    /// O código 0000 (sem terceiros) é válido.
    /// </remarks>
    /// <example>
    /// <code>
    /// decimal rate = ThirdPartyCode.Create("0115").Value.Rate; // 5.8
    /// </code>
    /// </example>
    public sealed class ThirdPartyCode : LaborCode<ThirdPartyCode>
    {
        private const int Bits = 13;

        private ThirdPartyCode(string value, IReadOnlyList<ThirdPartyEntity> entities)
            : base(value) => Entities = entities;

        /// <summary>Entidades que compõem o código, em ordem crescente de código.</summary>
        public IReadOnlyList<ThirdPartyEntity> Entities { get; }

        /// <summary>Alíquota total em percentual: a soma das alíquotas das entidades.</summary>
        public decimal Rate => Entities.Sum(entity => entity.Rate);

        /// <summary>Cria o código a partir do texto, consultando a tabela embutida de entidades.</summary>
        /// <param name="text">Código de 4 dígitos.</param>
        /// <returns>Sucesso com o código; falha <see cref="InssErrorCodes.ThirdParty"/> quando não tem 4 dígitos ou soma entidades inexistentes.</returns>
        /// <remarks>eSocial S-1.3, Tabela 04.</remarks>
        public static Result<ThirdPartyCode> Create(string? text) => Create(text, LaborTables.Embedded);

        /// <summary>Cria o código a partir do texto, consultando as tabelas informadas.</summary>
        /// <param name="text">Código de 4 dígitos.</param>
        /// <param name="tables">Tabelas do módulo.</param>
        /// <returns>Sucesso com o código; falha <see cref="InssErrorCodes.ThirdParty"/>; ou a falha do provedor.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        /// <remarks>eSocial S-1.3, Tabela 04.</remarks>
        public static Result<ThirdPartyCode> Create(string? text, LaborTables tables)
        {
            Guard.NotNull(tables, nameof(tables));
            var value = Chars.Clean(text);
            if (!Chars.AreDigits(value, 4))
            {
                return Fail.Format<ThirdPartyCode>(InssErrorCodes.ThirdParty, "código de terceiros", text, "4 dígitos");
            }

            var number = int.Parse(value, NumberStyles.None, CultureInfo.InvariantCulture);
            var entities = new List<ThirdPartyEntity>();
            for (var bit = 0; bit < Bits; bit++)
            {
                var code = 1 << bit;
                if ((number & code) != 0)
                {
                    var found = tables.FindThirdPartyEntity(code);
                    if (found.IsFailure)
                    {
                        return Result.Failure<ThirdPartyCode>(found.Errors);
                    }

                    entities.Add(found.Value);
                }
            }

            return number >> Bits == 0
                ? Result.Success(new ThirdPartyCode(value, entities))
                : Fail.NotFound<ThirdPartyCode>(InssErrorCodes.ThirdParty, "código de terceiros", value);
        }

        /// <summary>Indica se o texto é um código de terceiros válido.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string?)"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Indica se todas as entidades deste código também estão no código informado (ex.: o código com convênio dentro do código cheio do FPAS).</summary>
        /// <param name="other">Código que deve conter este.</param>
        /// <returns><see langword="true"/> quando este código é parte de <paramref name="other"/>.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="other"/> é nulo.</exception>
        public bool IsPartOf(ThirdPartyCode other) => (Number(this) & ~Number(Guard.NotNull(other, nameof(other)))) == 0;

        private static int Number(ThirdPartyCode code) => int.Parse(code.Value, NumberStyles.None, CultureInfo.InvariantCulture);
    }
}
