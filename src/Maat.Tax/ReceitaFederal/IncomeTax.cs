using System;
using System.Collections.Generic;
using MaatLib.Tax.Internal;

namespace MaatLib.Tax.ReceitaFederal
{
    /// <summary>Faixa da tabela progressiva mensal do IRRF.</summary>
    /// <remarks>Lei 11.482/2007, art. 1º. A última faixa não tem limite superior.</remarks>
    /// <example>
    /// <code>
    /// IncomeTaxBracket first = TaxTables.Embedded.FindIncomeTaxTable(new DateTime(2026, 1, 1)).Value[0]; // isenta até 2.428,80
    /// </code>
    /// </example>
    public sealed class IncomeTaxBracket
    {
        internal IncomeTaxBracket(decimal? upperLimit, decimal rate, decimal deduction)
            => (UpperLimit, Rate, Deduction) = (upperLimit, rate, deduction);

        /// <summary>Limite superior da base de cálculo, em reais; <see langword="null"/> na última faixa.</summary>
        public decimal? UpperLimit { get; }

        /// <summary>Alíquota em percentual.</summary>
        public decimal Rate { get; }

        /// <summary>Parcela a deduzir, em reais.</summary>
        public decimal Deduction { get; }
    }

    /// <summary>Parâmetros da redução mensal do IRRF criada pela Lei 15.270/2025.</summary>
    /// <remarks>
    /// Lei 9.250/1995, art. 3º-A (incluído pela Lei 15.270/2025), a partir de 01/01/2026: rendimentos tributáveis até R$ 5.000,00 têm redução de até
    /// R$ 312,89 (imposto zerado); de R$ 5.000,01 a R$ 7.350,00, a redução é R$ 978,62 − 0,133145 × rendimentos; acima, não há redução.
    /// </remarks>
    /// <example>
    /// <code>
    /// IncomeTaxReduction reduction = TaxTables.Embedded.FindIncomeTaxReduction(new DateTime(2026, 1, 1)).Value;
    /// </code>
    /// </example>
    public sealed class IncomeTaxReduction
    {
        internal IncomeTaxReduction(decimal fullLimit, decimal maximum, decimal partialLimit, decimal constant, decimal coefficient)
            => (FullLimit, Maximum, PartialLimit, Constant, Coefficient) = (fullLimit, maximum, partialLimit, constant, coefficient);

        /// <summary>Rendimento até o qual a redução zera o imposto (R$ 5.000,00).</summary>
        public decimal FullLimit { get; }

        /// <summary>Redução máxima (R$ 312,89).</summary>
        public decimal Maximum { get; }

        /// <summary>Rendimento até o qual há redução parcial (R$ 7.350,00).</summary>
        public decimal PartialLimit { get; }

        /// <summary>Constante da redução parcial (R$ 978,62).</summary>
        public decimal Constant { get; }

        /// <summary>Coeficiente da redução parcial (0,133145).</summary>
        public decimal Coefficient { get; }

        /// <summary>Redução, antes do limite ao imposto apurado, para o rendimento informado.</summary>
        /// <param name="income">Rendimentos tributáveis do mês.</param>
        /// <returns>A redução em reais (2 casas); zero acima de <see cref="PartialLimit"/>.</returns>
        public decimal For(decimal income)
        {
            if (income <= FullLimit)
            {
                return Maximum;
            }

            return income <= PartialLimit ? Money.Round(Constant - (Coefficient * income)) : 0m;
        }
    }

    /// <summary>Resultado do cálculo mensal do IRRF.</summary>
    /// <remarks>Imposto = base × alíquota − parcela a deduzir − redução da Lei 15.270/2025, nunca negativo.</remarks>
    /// <example>
    /// <code>
    /// IncomeTaxCalculation irrf = new IncomeTaxCalculator().Monthly(6000m, 0m, new DateTime(2026, 1, 5)).Value;
    /// </code>
    /// </example>
    public sealed class IncomeTaxCalculation
    {
        internal IncomeTaxCalculation(decimal taxBase, decimal grossTax, decimal reduction)
            => (TaxBase, GrossTax, Reduction) = (taxBase, grossTax, reduction);

        /// <summary>Base de cálculo (rendimentos menos deduções).</summary>
        public decimal TaxBase { get; }

        /// <summary>Imposto pela tabela progressiva, antes da redução.</summary>
        public decimal GrossTax { get; }

        /// <summary>Redução aplicada, limitada ao imposto apurado.</summary>
        public decimal Reduction { get; }

        /// <summary>Imposto devido (<see cref="GrossTax"/> menos <see cref="Reduction"/>).</summary>
        public decimal Tax => GrossTax - Reduction;
    }

    /// <summary>Cálculo do IRRF mensal sobre rendimentos do trabalho pela tabela progressiva vigente na data.</summary>
    /// <remarks>
    /// Lei 11.482/2007 (tabela progressiva, atualizada pelas Leis 14.848/2024 e 15.191/2025) e Lei 15.270/2025 (redução a partir de 2026).
    /// A tabela e a redução vêm de <see cref="TaxTables"/> e são escolhidas pela data do pagamento. Valores arredondados com
    /// <see cref="MidpointRounding.AwayFromZero"/> em 2 casas.
    /// </remarks>
    /// <example>
    /// <code>
    /// var calculator = new IncomeTaxCalculator();
    /// decimal tax = calculator.Monthly(5000m, 0m, new DateTime(2026, 3, 5)).Value.Tax; // 0,00
    /// </code>
    /// </example>
    public sealed class IncomeTaxCalculator
    {
        private readonly TaxTables tables;

        /// <summary>Cria o calculador com as tabelas embutidas.</summary>
        public IncomeTaxCalculator()
            : this(TaxTables.Embedded)
        {
        }

        /// <summary>Cria o calculador com as tabelas informadas.</summary>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <exception cref="ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public IncomeTaxCalculator(TaxTables tables) => this.tables = Guard.NotNull(tables, nameof(tables));

        /// <summary>Calcula o IRRF do mês.</summary>
        /// <param name="income">Rendimentos tributáveis do mês, maiores ou iguais a zero.</param>
        /// <param name="deductions">Deduções legais (INSS, dependentes, pensão ou desconto simplificado), maiores ou iguais a zero.</param>
        /// <param name="paymentDate">Data do pagamento, que escolhe a tabela.</param>
        /// <returns>
        /// O cálculo; ou a falha <see cref="ReceitaFederalErrorCodes.Amount"/> (valor negativo) ou <see cref="ReceitaFederalErrorCodes.IncomeTaxTable"/>
        /// (não há tabela vigente na data).
        /// </returns>
        public Result<IncomeTaxCalculation> Monthly(decimal income, decimal deductions, DateTime paymentDate)
        {
            if (income < 0m)
            {
                return Fail.Amount<IncomeTaxCalculation>(ReceitaFederalErrorCodes.Amount, nameof(income), income);
            }

            if (deductions < 0m)
            {
                return Fail.Amount<IncomeTaxCalculation>(ReceitaFederalErrorCodes.Amount, nameof(deductions), deductions);
            }

            var taxBase = Math.Max(0m, income - deductions);
            var reduction = tables.FindIncomeTaxReduction(paymentDate).Match(found => found.For(income), _ => 0m);
            return tables.FindIncomeTaxTable(paymentDate).Map(brackets => Calculate(brackets, taxBase, reduction));
        }

        private static IncomeTaxCalculation Calculate(IReadOnlyList<IncomeTaxBracket> brackets, decimal taxBase, decimal reduction)
        {
            var bracket = brackets[brackets.Count - 1];
            foreach (var candidate in brackets)
            {
                if (taxBase <= candidate.UpperLimit)
                {
                    bracket = candidate;
                    break;
                }
            }

            var grossTax = Math.Max(0m, Money.Round((taxBase * bracket.Rate / 100m) - bracket.Deduction));
            return new IncomeTaxCalculation(taxBase, grossTax, Math.Min(grossTax, reduction));
        }
    }
}
