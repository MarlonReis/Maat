using System;
using System.Linq;
using MaatLib.Tax.ReceitaFederal;
using Xunit;

namespace MaatLib.Tax.Tests.ReceitaFederal
{
    public class NcmTests
    {
        [Fact]
        public void Create_NcmTributada_GuardaAliquotaECapitulo()
        {
            var ncm = Ncm.Create("8471.30.12").Value;

            Assert.Equal("84713012", ncm.Value);
            Assert.Equal(15m, ncm.IpiRate);
            Assert.Equal("84", ncm.Chapter);
            Assert.Equal("8471", ncm.Heading);
            Assert.Equal("8471.30.12", ncm.Format());
            Assert.True(Ncm.IsValid("84713012"));
        }

        [Fact]
        public void Create_NcmNaoTributada_DevolveAliquotaNula()
        {
            Assert.Null(Ncm.Create("01012100").Value.IpiRate);
            Assert.Equal(5.27m, Ncm.Create("87032100").Value.IpiRate);
        }

        [Theory]
        [InlineData("8471301", NcmErrorCodes.Format, "O código NCM 8471301 não está no formato esperado (8 dígitos).")]
        [InlineData("847130120", NcmErrorCodes.Format, "O código NCM 847130120 não está no formato esperado (8 dígitos).")]
        [InlineData("8471301A", NcmErrorCodes.Format, "O código NCM 8471301A não está no formato esperado (8 dígitos).")]
        [InlineData("84713099", NcmErrorCodes.NotFound, "O código NCM 84713099 não existe na tabela oficial.")]
        public void Create_NcmInvalida_DevolveErro(string text, string code, string message)
        {
            Assert.Equal(new Error(code, message), Assert.Single(Ncm.Create(text).Errors));
            Assert.False(Ncm.IsValid(text));
        }

        [Fact]
        public void Create_TabelasNulas_LancaExcecao() => Check.ThrowsNull("tables", () => Ncm.Create("84713012", null!));
    }

    public class IpiTests
    {
        [Theory]
        [InlineData("00", OperationDirection.Entry, "Entrada com recuperação de crédito")]
        [InlineData("49", OperationDirection.Entry, "Outras entradas")]
        [InlineData("50", OperationDirection.Exit, "Saída tributada")]
        [InlineData("99", OperationDirection.Exit, "Outras saídas")]
        public void IpiCstCreate_Codigo_InformaSentido(string code, OperationDirection direction, string description)
        {
            var cst = IpiCst.Create(code).Value;

            Assert.Equal(direction, cst.Direction);
            Assert.Equal(description, cst.Description);
            Assert.True(IpiCst.IsValid(code));
        }

        [Fact]
        public void IpiCstCreate_CodigoInexistente_DevolveErro()
        {
            Assert.Equal(new Error(CstErrorCodes.Ipi, "O CST do IPI 06 não existe na tabela oficial."), Assert.Single(IpiCst.Create("06").Errors));
            Assert.False(IpiCst.IsValid(null));
            Check.ThrowsNull("tables", () => IpiCst.Create("50", null!));
        }

        [Theory]
        [InlineData("001", IpiLegalFrameworkGroup.Immunity, "04", "54")]
        [InlineData("101", IpiLegalFrameworkGroup.Suspension, "05", "55")]
        [InlineData("301", IpiLegalFrameworkGroup.Exemption, "02", "52")]
        [InlineData("601", IpiLegalFrameworkGroup.Reduction, "", "")]
        [InlineData("999", IpiLegalFrameworkGroup.Other, "", "")]
        public void LegalFrameworkCreate_Codigo_GuardaGrupoECsts(string code, IpiLegalFrameworkGroup group, string entry, string exit)
        {
            var framework = IpiLegalFramework.Create(code).Value;

            Assert.Equal(group, framework.Group);
            Assert.Equal(entry, framework.EntryCst);
            Assert.Equal(exit, framework.ExitCst);
            Assert.True(IpiLegalFramework.IsValid(code));
        }

        [Fact]
        public void LegalFrameworkCreate_DescricaoComAspas_LeOTextoInteiro() =>
            Assert.Equal("Tributação normal IPI; Outros;", IpiLegalFramework.Create("999").Value.Description);

        [Fact]
        public void Allows_Cst_ConfereEntradaESaida()
        {
            var immunity = IpiLegalFramework.Create("001").Value;
            var other = IpiLegalFramework.Create("999").Value;

            Assert.True(immunity.Allows("04"));
            Assert.True(immunity.Allows("54"));
            Assert.False(immunity.Allows("50"));
            Assert.False(immunity.Allows("4"));
            Assert.True(other.Allows("50"));
            Check.ThrowsNull("cst", () => immunity.Allows(null!));
        }

        [Fact]
        public void LegalFrameworkCreate_CodigoInexistente_DevolveErro()
        {
            Assert.Equal(new Error(CstErrorCodes.IpiLegalFramework, "O enquadramento legal do IPI 000 não existe na tabela oficial."), Assert.Single(IpiLegalFramework.Create("000").Errors));
            Assert.False(IpiLegalFramework.IsValid("000"));
            Check.ThrowsNull("tables", () => IpiLegalFramework.Create("999", null!));
        }
    }

    public class PisCofinsTests
    {
        [Theory]
        [InlineData("01", OperationDirection.Exit, "")]
        [InlineData("02", OperationDirection.Exit, "4.3.10 4.3.17")]
        [InlineData("03", OperationDirection.Exit, "4.3.11")]
        [InlineData("04", OperationDirection.Exit, "4.3.10 4.3.11")]
        [InlineData("05", OperationDirection.Exit, "4.3.12")]
        [InlineData("06", OperationDirection.Exit, "4.3.13")]
        [InlineData("07", OperationDirection.Exit, "4.3.14")]
        [InlineData("08", OperationDirection.Exit, "4.3.15")]
        [InlineData("09", OperationDirection.Exit, "4.3.16")]
        [InlineData("50", OperationDirection.Entry, "")]
        public void Create_Cst_InformaSentidoETabelasDaNatureza(string code, OperationDirection direction, string tables)
        {
            var cst = PisCofinsCst.Create(code).Value;

            Assert.Equal(direction, cst.Direction);
            Assert.Equal(tables, string.Join(" ", cst.NatureOfRevenueTables));
            Assert.True(PisCofinsCst.IsValid(code));
        }

        [Fact]
        public void Create_CstInexistente_DevolveErro()
        {
            Assert.Equal("Operação Tributável com Alíquota Básica", PisCofinsCst.Create("01").Value.Description);
            Assert.Equal(new Error(CstErrorCodes.PisCofins, "O CST do PIS/COFINS 10 não existe na tabela oficial."), Assert.Single(PisCofinsCst.Create("10").Errors));
            Assert.False(PisCofinsCst.IsValid("10"));
            Check.ThrowsNull("tables", () => PisCofinsCst.Create("01", null!));
        }

        [Fact]
        public void FindNatureOfRevenue_CodigoComVigencia_InformaSeVigora()
        {
            var nature = TaxTables.Embedded.FindNatureOfRevenue("4.3.13", "227").Value;

            Assert.Equal("4.3.13", nature.Table);
            Assert.Equal("227", nature.Value);
            Assert.StartsWith("As receitas decorrentes da atividade de transporte aéreo", nature.Description, StringComparison.Ordinal);
            Assert.Equal(new DateTime(2023, 1, 1), nature.Validity.Start);
            Assert.True(nature.IsInForceOn(new DateTime(2026, 12, 31)));
            Assert.False(nature.IsInForceOn(new DateTime(2027, 1, 1)));
            Assert.False(nature.IsInForceOn(new DateTime(2022, 12, 31)));
        }

        [Fact]
        public void FindNatureOfRevenue_CodigoInexistente_DevolveErro() =>
            Assert.Equal(
                new Error(CstErrorCodes.NatureOfRevenue, "A natureza da receita 998 não existe na Tabela 4.3.13 da EFD-Contribuições."),
                Assert.Single(TaxTables.Embedded.FindNatureOfRevenue("4.3.13", "998").Errors));
    }

    public class DarfTests
    {
        [Theory]
        [InlineData("0561", DarfPeriodicity.Monthly)]
        [InlineData("2089", DarfPeriodicity.Quarterly)]
        [InlineData("5952", DarfPeriodicity.Monthly)]
        public void Create_CodigoDeReceita_InformaPeriodicidade(string code, DarfPeriodicity periodicity)
        {
            Assert.Equal(periodicity, DarfRevenueCode.Create(code).Value.Periodicity);
            Assert.True(DarfRevenueCode.IsValid(code));
        }

        [Fact]
        public void Create_CodigoInexistente_DevolveErro()
        {
            Assert.Equal("IRRF - Rendimentos do trabalho assalariado", DarfRevenueCode.Create("0561").Value.Description);
            Assert.Equal(new Error(ReceitaFederalErrorCodes.DarfCode, "O código de receita do DARF 9999 não existe na tabela oficial."), Assert.Single(DarfRevenueCode.Create("9999").Errors));
            Assert.False(DarfRevenueCode.IsValid(null));
            Check.ThrowsNull("tables", () => DarfRevenueCode.Create("0561", null!));
        }
    }

    public class FederalWithholdingTests
    {
        [Fact]
        public void Csrf_Valor_Retem465PorCento()
        {
            var csrf = FederalWithholding.Csrf(10000m).Value;

            Assert.Equal(65m, csrf.Pis);
            Assert.Equal(300m, csrf.Cofins);
            Assert.Equal(100m, csrf.Csll);
            Assert.Equal(465m, csrf.Total);
        }

        [Fact]
        public void Csrf_ArredondamentoEZero_ArredondaParaCima()
        {
            var csrf = FederalWithholding.Csrf(1250m).Value;

            Assert.Equal(8.13m, csrf.Pis);
            Assert.Equal(37.5m, csrf.Cofins);
            Assert.Equal(12.5m, csrf.Csll);
            Assert.Equal(0m, FederalWithholding.Csrf(0m).Value.Total);
            Assert.Equal(new Error(ReceitaFederalErrorCodes.Amount, "O valor -0.01 informado em amount está fora do intervalo aceito."), Assert.Single(FederalWithholding.Csrf(-0.01m).Errors));
        }

        [Fact]
        public void IncomeTax_ValorEAliquota_CalculaARetencao()
        {
            Assert.Equal(15m, FederalWithholding.IncomeTax(1000m, 1.5m).Value);
            Assert.Equal(0.02m, FederalWithholding.IncomeTax(1m, 1.5m).Value);
            Assert.Equal(0m, FederalWithholding.IncomeTax(0m, 0m).Value);
            Assert.Equal(1000m, FederalWithholding.IncomeTax(1000m, 100m).Value);
            Assert.Contains("amount", FederalWithholding.IncomeTax(-0.01m, 1.5m).Errors[0].Message, StringComparison.Ordinal);
            Assert.Contains("rate", FederalWithholding.IncomeTax(1000m, -0.01m).Errors[0].Message, StringComparison.Ordinal);
            Assert.Contains("rate", FederalWithholding.IncomeTax(1000m, 100.01m).Errors[0].Message, StringComparison.Ordinal);
            Assert.Equal(ReceitaFederalErrorCodes.Amount, FederalWithholding.IncomeTax(1000m, 100.01m).Errors[0].Code);
        }

        [Theory]
        [InlineData(9.99, false)]
        [InlineData(10, true)]
        [InlineData(10.01, true)]
        public void IsPayable_Total_ExigeDezReais(double total, bool expected)
        {
            Assert.Equal(expected, FederalWithholding.IsPayable((decimal)total));
            Assert.Equal(10m, FederalWithholding.MinimumDarf);
        }
    }

    public class IncomeTaxTests
    {
        private static readonly DateTime Year2026 = new DateTime(2026, 6, 5);

        [Theory]
        [InlineData(2428.80, 0, 0)]
        [InlineData(2428.81, 0, 0.00)]
        [InlineData(2826.65, 0, 29.84)]
        [InlineData(3751.05, 0, 168.50)]
        [InlineData(4664.68, 0, 374.06)]
        [InlineData(4664.69, 0, 374.06)]
        [InlineData(10000, 0, 1841.27)]
        [InlineData(10000, 607.20, 1674.29)]
        public void Monthly_Faixas2025_CalculaOImpostoBruto(double income, double deductions, double gross)
        {
            var calculation = new IncomeTaxCalculator().Monthly((decimal)income, (decimal)deductions, new DateTime(2025, 6, 5)).Value;

            Assert.Equal((decimal)gross, calculation.GrossTax);
            Assert.Equal(0m, calculation.Reduction);
            Assert.Equal((decimal)gross, calculation.Tax);
            Assert.Equal((decimal)(income - deductions), calculation.TaxBase);
        }

        [Fact]
        public void Monthly_TabelaDe2024_UsaAVigenciaDoPagamento()
        {
            Assert.Equal(42.56m, new IncomeTaxCalculator().Monthly(2826.65m, 0m, new DateTime(2025, 4, 30)).Value.GrossTax);
            Assert.Equal(29.84m, new IncomeTaxCalculator().Monthly(2826.65m, 0m, new DateTime(2025, 5, 1)).Value.GrossTax);
        }

        [Fact]
        public void Monthly_RendaAte5000Em2026_ZeraOImpostoComARedução()
        {
            var calculation = new IncomeTaxCalculator().Monthly(5000m, 607.20m, Year2026).Value;

            Assert.Equal(4392.80m, calculation.TaxBase);
            Assert.Equal(312.89m, calculation.GrossTax);
            Assert.Equal(312.89m, calculation.Reduction);
            Assert.Equal(0m, calculation.Tax);
        }

        [Fact]
        public void Monthly_RedutorMaiorQueOImposto_LimitaAoImposto()
        {
            var calculation = new IncomeTaxCalculator().Monthly(3000m, 0m, Year2026).Value;

            Assert.Equal(55.84m, calculation.GrossTax);
            Assert.Equal(55.84m, calculation.Reduction);
            Assert.Equal(0m, calculation.Tax);
        }

        [Fact]
        public void Monthly_RendaEntre5000E7350_AplicaARedućãoParcial()
        {
            var calculation = new IncomeTaxCalculator().Monthly(6000m, 0m, Year2026).Value;

            Assert.Equal(741.27m, calculation.GrossTax);
            Assert.Equal(179.75m, calculation.Reduction);
            Assert.Equal(561.52m, calculation.Tax);
        }

        [Fact]
        public void Monthly_RendaAcimaDe7350_SemRedução()
        {
            var calculation = new IncomeTaxCalculator().Monthly(7350.01m, 0m, Year2026).Value;

            Assert.Equal(0m, calculation.Reduction);
            Assert.Equal(1112.52m, calculation.Tax);
        }

        [Fact]
        public void Monthly_DeducoesMaioresQueARenda_BaseZero()
        {
            var calculation = new IncomeTaxCalculator().Monthly(1000m, 2000m, Year2026).Value;

            Assert.Equal(0m, calculation.TaxBase);
            Assert.Equal(0m, calculation.Tax);
            Assert.Equal(0m, new IncomeTaxCalculator(TaxTables.Embedded).Monthly(0m, 0m, Year2026).Value.Tax);
        }

        [Fact]
        public void Monthly_ValoresNegativosOuDataSemTabela_DevolveErro()
        {
            var calculator = new IncomeTaxCalculator();

            Assert.Equal(new Error(ReceitaFederalErrorCodes.Amount, "O valor -1 informado em income está fora do intervalo aceito."), Assert.Single(calculator.Monthly(-1m, 0m, Year2026).Errors));
            Assert.Equal(new Error(ReceitaFederalErrorCodes.Amount, "O valor -1 informado em deductions está fora do intervalo aceito."), Assert.Single(calculator.Monthly(1m, -1m, Year2026).Errors));
            Assert.Equal(new Error(ReceitaFederalErrorCodes.IncomeTaxTable, "Não há tabela do IRRF vigente em 31/01/2024."), Assert.Single(calculator.Monthly(1m, 0m, new DateTime(2024, 1, 31)).Errors));
            Check.ThrowsNull("tables", () => new IncomeTaxCalculator(null!));
        }

        [Theory]
        [InlineData(4999.99, 312.89)]
        [InlineData(5000, 312.89)]
        [InlineData(5000.01, 312.89)]
        [InlineData(5000.04, 312.89)]
        [InlineData(6000, 179.75)]
        [InlineData(7350, 0)]
        [InlineData(7349.96, 0.01)]
        [InlineData(7350.01, 0)]
        public void ReductionFor_Renda_SegueALei15270(double income, double expected)
        {
            var reduction = TaxTables.Embedded.FindIncomeTaxReduction(Year2026).Value;

            Assert.Equal((decimal)expected, reduction.For((decimal)income));
            Assert.Equal(5000m, reduction.FullLimit);
            Assert.Equal(312.89m, reduction.Maximum);
            Assert.Equal(7350m, reduction.PartialLimit);
            Assert.Equal(978.62m, reduction.Constant);
            Assert.Equal(0.133145m, reduction.Coefficient);
        }

        [Fact]
        public void FindIncomeTaxTable_Vigencia2025_TemCincoFaixas()
        {
            var brackets = TaxTables.Embedded.FindIncomeTaxTable(Year2026).Value;

            Assert.Equal(5, brackets.Count);
            Assert.Equal(2428.80m, brackets[0].UpperLimit);
            Assert.Null(brackets[4].UpperLimit);
            Assert.Equal(new[] { 0m, 7.5m, 15m, 22.5m, 27.5m }, brackets.Select(b => b.Rate));
            Assert.Equal(908.73m, brackets[4].Deduction);
            Assert.Equal("Não há redução do IRRF vigente em 31/12/2025.", TaxTables.Embedded.FindIncomeTaxReduction(new DateTime(2025, 12, 31)).Errors[0].Message);
        }
    }
}
