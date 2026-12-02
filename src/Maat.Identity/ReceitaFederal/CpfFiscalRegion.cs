using System.Collections.Generic;

namespace MaatLib.Identity.ReceitaFederal
{
    /// <summary>Região fiscal da Receita Federal que emitiu o CPF, indicada pelo 9º dígito.</summary>
    /// <remarks>Divisão das Regiões Fiscais da RFB (Portaria MF 284/2020 e anteriores). O dígito indica onde o CPF foi emitido, não onde o titular mora.</remarks>
    /// <example>
    /// <code>
    /// CpfFiscalRegion region = Cpf.Create("529.982.247-25").Value.FiscalRegion; // 7ª região: ES e RJ
    /// </code>
    /// </example>
    public sealed class CpfFiscalRegion
    {
        private static readonly CpfFiscalRegion[] Regions =
        {
            new CpfFiscalRegion(0, "RS"),
            new CpfFiscalRegion(1, "DF", "GO", "MS", "MT", "TO"),
            new CpfFiscalRegion(2, "AC", "AM", "AP", "PA", "RO", "RR"),
            new CpfFiscalRegion(3, "CE", "MA", "PI"),
            new CpfFiscalRegion(4, "AL", "PB", "PE", "RN"),
            new CpfFiscalRegion(5, "BA", "SE"),
            new CpfFiscalRegion(6, "MG"),
            new CpfFiscalRegion(7, "ES", "RJ"),
            new CpfFiscalRegion(8, "SP"),
            new CpfFiscalRegion(9, "PR", "SC"),
        };

        private CpfFiscalRegion(int digit, params string[] states)
        {
            Digit = digit;
            States = states;
        }

        /// <summary>As dez regiões, na ordem do dígito (0 a 9).</summary>
        public static IReadOnlyList<CpfFiscalRegion> All => Regions;

        /// <summary>Dígito da região (9º dígito do CPF), de 0 a 9. O dígito 0 corresponde à 10ª Região Fiscal.</summary>
        public int Digit { get; }

        /// <summary>Siglas das UFs da região.</summary>
        public IReadOnlyList<string> States { get; }

        /// <summary>Siglas das UFs separadas por vírgula.</summary>
        /// <returns>Texto como <c>PR, SC</c>.</returns>
        public override string ToString() => string.Join(", ", States);
    }
}
