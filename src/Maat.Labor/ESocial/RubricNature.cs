using MaatLib.Labor.Internal;

namespace MaatLib.Labor.ESocial
{
    /// <summary>Natureza da rubrica do eSocial (Tabela 03): 4 dígitos, de 1000 a 9999, cujo primeiro dígito indica o grupo.</summary>
    /// <remarks>
    /// Leiaute S-1.3, S-1010, campo <c>natRubr</c>, e Tabela 03. Grupos usados pelas regras do módulo: 1000 verbas salariais, 5000 13º salário,
    /// 6000 verbas rescisórias e 9000 descontos (9253 é o desconto do eConsignado). A existência do código na tabela é conferida pelo ambiente nacional.
    /// </remarks>
    /// <example>
    /// <code>
    /// bool thirteenth = RubricNature.Create("5001").Value.IsThirteenthSalary; // true
    /// </code>
    /// </example>
    public sealed class RubricNature : LaborCode<RubricNature>
    {
        private RubricNature(string value)
            : base(value)
        {
        }

        /// <summary>Indica natureza do grupo 5000 (13º salário).</summary>
        public bool IsThirteenthSalary => Value[0] == '5';

        /// <summary>Indica natureza do grupo 9000 (descontos).</summary>
        public bool IsDeduction => Value[0] == '9';

        /// <summary>Cria a natureza a partir do código.</summary>
        /// <param name="text">Código de 4 dígitos.</param>
        /// <returns>Sucesso com a natureza; falha <see cref="ESocialErrorCodes.RubricNature"/> quando não tem 4 dígitos ou começa por zero.</returns>
        /// <remarks>Leiaute S-1.3, Tabela 03.</remarks>
        public static Result<RubricNature> Create(string? text)
        {
            var value = Chars.Clean(text);
            return Chars.AreDigits(value, 4) && value[0] != '0'
                ? Result.Success(new RubricNature(value))
                : Fail.Format<RubricNature>(ESocialErrorCodes.RubricNature, "código de natureza da rubrica", text, "4 dígitos da Tabela 03");
        }

        /// <summary>Indica se o texto é uma natureza válida.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;
    }
}
