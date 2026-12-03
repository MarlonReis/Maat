using System;
using MaatLib.Tax.Pgfn;
using Xunit;

namespace MaatLib.Tax.Tests.Pgfn
{
    public class DebtInscriptionNumberTests
    {
        [Fact]
        public void Create_NumeroComMascara_DecompoeNaturezaEAno()
        {
            var number = DebtInscriptionNumber.Create("80 6 24 123456-78").Value;

            Assert.Equal("8062412345678", number.Value);
            Assert.Equal(6, number.Nature);
            Assert.Equal("24", number.Year);
            Assert.Equal("80 6 24 123456-78", number.Format());
            Assert.True(DebtInscriptionNumber.IsValid("8072512345600"));
        }

        [Theory]
        [InlineData("8162412345678")]
        [InlineData("7062412345678")]
        [InlineData("806241234567")]
        [InlineData("80624123456789")]
        [InlineData("806241234567A")]
        [InlineData(null)]
        public void Create_NumeroInvalido_DevolveErro(string? text)
        {
            Assert.Equal(PgfnErrorCodes.Inscription, Assert.Single(DebtInscriptionNumber.Create(text).Errors).Code);
            Assert.False(DebtInscriptionNumber.IsValid(text));
        }

        [Fact]
        public void Create_NumeroInvalido_MontaAMensagem() =>
            Assert.Equal(
                "O número de inscrição em dívida ativa 81 não está no formato esperado (80 N AA SSSSSS-CC).",
                DebtInscriptionNumber.Create("81").Errors[0].Message);
    }

    public class TaxClearanceCertificateTests
    {
        private static readonly DateTime Issue = new DateTime(2026, 1, 10, 15, 30, 0);

        [Fact]
        public void Create_SemValidade_Usa180Dias()
        {
            var certificate = TaxClearanceCertificate.Create(TaxClearanceKind.Negative, Issue).Value;

            Assert.Equal(TaxClearanceKind.Negative, certificate.Kind);
            Assert.Equal(new DateTime(2026, 1, 10), certificate.IssueDate);
            Assert.Equal(new DateTime(2026, 7, 9), certificate.ExpirationDate);
            Assert.Equal(180, TaxClearanceCertificate.ValidityDays);
        }

        [Theory]
        [InlineData(TaxClearanceKind.Negative, 0, true)]
        [InlineData(TaxClearanceKind.PositiveWithNegativeEffects, 180, true)]
        [InlineData(TaxClearanceKind.Positive, 30, true)]
        [InlineData(TaxClearanceKind.Negative, 181, false)]
        [InlineData(TaxClearanceKind.Negative, -1, false)]
        [InlineData((TaxClearanceKind)3, 30, false)]
        [InlineData((TaxClearanceKind)(-1), 30, false)]
        public void Create_ValidadeEEspecie_ConfereOLimiteDe180Dias(TaxClearanceKind kind, int days, bool valid) =>
            Assert.Equal(valid, TaxClearanceCertificate.Create(kind, Issue, Issue.Date.AddDays(days).AddHours(23)).IsSuccess);

        [Fact]
        public void Create_ValidadeInvalida_MontaAMensagem() =>
            Assert.Equal(
                new Error(PgfnErrorCodes.Certificate, "A certidão Negative emitida em 10/01/2026 com validade até 09/01/2026 não é válida (validade máxima de 180 dias)."),
                Assert.Single(TaxClearanceCertificate.Create(TaxClearanceKind.Negative, Issue, new DateTime(2026, 1, 9)).Errors));

        [Theory]
        [InlineData(TaxClearanceKind.Negative, 2026, 1, 9, false)]
        [InlineData(TaxClearanceKind.Negative, 2026, 1, 10, true)]
        [InlineData(TaxClearanceKind.Negative, 2026, 7, 9, true)]
        [InlineData(TaxClearanceKind.Negative, 2026, 7, 10, false)]
        [InlineData(TaxClearanceKind.PositiveWithNegativeEffects, 2026, 3, 1, true)]
        [InlineData(TaxClearanceKind.Positive, 2026, 3, 1, false)]
        public void IsValidOn_Data_ExigeCndOuCpenNaVigencia(TaxClearanceKind kind, int year, int month, int day, bool expected)
        {
            var certificate = TaxClearanceCertificate.Create(kind, Issue).Value;

            Assert.Equal(expected, certificate.IsValidOn(new DateTime(year, month, day, 23, 59, 0)));
        }

        [Fact]
        public void EnrolledDebtSituation_Construtor_GuardaOsIndicadores()
        {
            var situation = new EnrolledDebtSituation(true, false);

            Assert.True(situation.HasEnrolledDebts);
            Assert.False(situation.HasProtest);
            Assert.True(new EnrolledDebtSituation(false, true).HasProtest);
        }
    }

    public class InstallmentsTests
    {
        [Theory]
        [InlineData(12000, 60, DebtorProfile.Individual, 200)]
        [InlineData(29999, 60, DebtorProfile.Individual, 499.98)]
        [InlineData(30000, 60, DebtorProfile.Company, 500)]
        [InlineData(30000, 60, DebtorProfile.SmallBusiness, 500)]
        [InlineData(15000000, 60, DebtorProfile.Company, 250000)]
        [InlineData(1000, 1, DebtorProfile.Company, 1000)]
        [InlineData(1000, 3, DebtorProfile.Individual, 333.33)]
        [InlineData(1001, 2, DebtorProfile.Individual, 500.5)]
        [InlineData(2000.05, 10, DebtorProfile.Individual, 200.01)]
        public void Ordinary_DividaEParcelas_CalculaAParcela(double debt, int count, DebtorProfile profile, double expected) =>
            Assert.Equal((decimal)expected, Installments.Ordinary((decimal)debt, count, profile).Value);

        [Theory]
        [InlineData(11999, 60, DebtorProfile.Individual, "A parcela de 199.98 é menor que o mínimo de 200.")]
        [InlineData(29999, 60, DebtorProfile.Company, "A parcela de 499.98 é menor que o mínimo de 500.")]
        [InlineData(29999, 60, DebtorProfile.SmallBusiness, "A parcela de 499.98 é menor que o mínimo de 500.")]
        public void Ordinary_ParcelaAbaixoDoMinimo_DevolveErro(double debt, int count, DebtorProfile profile, string message) =>
            Assert.Equal(new Error(PgfnErrorCodes.MinimumInstallment, message), Assert.Single(Installments.Ordinary((decimal)debt, count, profile).Errors));

        [Theory]
        [InlineData(0, 10, PgfnErrorCodes.Amount, "O valor 0 informado em debt está fora do intervalo aceito.")]
        [InlineData(-1, 10, PgfnErrorCodes.Amount, "O valor -1 informado em debt está fora do intervalo aceito.")]
        [InlineData(15000000.01, 60, PgfnErrorCodes.Amount, "O valor 15000000.01 informado em debt está fora do intervalo aceito.")]
        [InlineData(10000, 0, PgfnErrorCodes.Installments, "O número de parcelas 0 está fora do permitido (de 1 a 60).")]
        [InlineData(10000, 61, PgfnErrorCodes.Installments, "O número de parcelas 61 está fora do permitido (de 1 a 60).")]
        public void Ordinary_ValoresForaDoIntervalo_DevolveErro(double debt, int count, string code, string message) =>
            Assert.Equal(new Error(code, message), Assert.Single(Installments.Ordinary((decimal)debt, count, DebtorProfile.Individual).Errors));

        [Fact]
        public void Ordinary_DividaMinima_ChegaAoMinimoDaParcela() =>
            Assert.Equal(PgfnErrorCodes.MinimumInstallment, Installments.Ordinary(0.01m, 1, DebtorProfile.Individual).Errors[0].Code);

        [Fact]
        public void Constantes_ValoresDaPortaria() 
        {
            Assert.Equal(60, Installments.OrdinaryMaximum);
            Assert.Equal(15000000m, Installments.OrdinaryWithoutGuaranteeLimit);
        }

        [Theory]
        [InlineData(DebtorProfile.Individual, false, 145)]
        [InlineData(DebtorProfile.SmallBusiness, false, 145)]
        [InlineData(DebtorProfile.Company, false, 120)]
        [InlineData(DebtorProfile.Individual, true, 60)]
        [InlineData(DebtorProfile.Company, true, 60)]
        public void SettlementMaximum_PerfilEContribuicoes_DevolveOPrazoDaLei13988(DebtorProfile profile, bool socialSecurity, int expected) =>
            Assert.Equal(expected, Installments.SettlementMaximum(profile, socialSecurity));

        [Fact]
        public void SelicInterest_TaxasMensais_SomaMaisUmPorCento()
        {
            Assert.Equal(29m, Installments.SelicInterest(1000m, new[] { 1.0m, 0.9m }).Value);
            Assert.Equal(10m, Installments.SelicInterest(1000m, Array.Empty<decimal>()).Value);
            Assert.Equal(10m, Installments.SelicInterest(1000m, new[] { 0m }).Value);
            Assert.Equal(0m, Installments.SelicInterest(0m, new[] { 1m }).Value);
            Assert.Equal(0.02m, Installments.SelicInterest(1m, new[] { 0.5m }).Value);
            Assert.Equal(36.5m, Installments.SelicInterest(1000m, Check.LazyDecimals(0.85m, 0.88m, 0.92m, -0m)).Value);
        }

        [Fact]
        public void SelicInterest_ValoresNegativos_DevolveErro()
        {
            Assert.Equal(
                new Error(PgfnErrorCodes.Amount, "O valor -0.2 informado em monthlySelic está fora do intervalo aceito."),
                Assert.Single(Installments.SelicInterest(1000m, new[] { 1m, -0.2m, -0.3m }).Errors));
            Assert.Equal(
                new Error(PgfnErrorCodes.Amount, "O valor -0.2 informado em monthlySelic está fora do intervalo aceito."),
                Assert.Single(Installments.SelicInterest(1000m, new[] { 0m, -0.2m }).Errors));
            Assert.Equal(
                new Error(PgfnErrorCodes.Amount, "O valor -1 informado em principal está fora do intervalo aceito."),
                Assert.Single(Installments.SelicInterest(-1m, new[] { -1m }).Errors));
            Check.ThrowsNull("monthlySelic", () => Installments.SelicInterest(1m, null!));
        }
    }
}
