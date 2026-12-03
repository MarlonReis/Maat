using System;
using MaatLib.Tax.SimplesNacional;
using Xunit;

namespace MaatLib.Tax.Tests.Extensions
{
    public class SimplesNacionalRulesTests
    {
        private static readonly FixedClock Today = new FixedClock(new DateTime(2026, 12, 3));

        private static readonly FixedClock BeforeTables = new FixedClock(new DateTime(2017, 12, 31));

        [Fact]
        public void WithinSimplesNacionalLimit_ReceitaAnual_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value ultrapassa o limite de receita bruta do Simples Nacional (4800000.00).";
            Check.Valid(4800000m, b => b.WithinSimplesNacionalLimit());
            Check.Valid(4800000m, b => b.WithinSimplesNacionalLimit(Today));
            Check.Valid<decimal?>(null, b => b.WithinSimplesNacionalLimit());
            Check.Valid(9e9m, b => b.WithinSimplesNacionalLimit(BeforeTables));
            Check.Overloads(4800000.01m, SimplesNacionalErrorCodes.Limit, message, (b, m, c) => b.WithinSimplesNacionalLimit(m, c), (b, m, c) => b.WithinSimplesNacionalLimit(m, c));
            Check.Overloads(4800000.01m, SimplesNacionalErrorCodes.Limit, message, (b, m, c) => b.WithinSimplesNacionalLimit(Today, m, c), (b, m, c) => b.WithinSimplesNacionalLimit(Today, m, c));
            Check.Overloads<decimal?>(4800000.01m, SimplesNacionalErrorCodes.Limit, message, (b, m, c) => b.WithinSimplesNacionalLimit(m, c), (b, m, c) => b.WithinSimplesNacionalLimit(m, c));
            Check.Overloads<decimal?>(4800000.01m, SimplesNacionalErrorCodes.Limit, message, (b, m, c) => b.WithinSimplesNacionalLimit(Today, m, c), (b, m, c) => b.WithinSimplesNacionalLimit(Today, m, c));
            Check.ThrowsNull("clock", () => Maat.For(new Box<decimal>(1m)).Field(x => x.Value).WithinSimplesNacionalLimit((MaatLib.Time.IClock)null!));
            Check.ThrowsNull("clock", () => Maat.For(new Box<decimal?>(1m)).Field(x => x.Value).WithinSimplesNacionalLimit(null!, _ => "m"));
        }

        [Fact]
        public void WithinStateSublimit_ReceitaAnual_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value ultrapassa o sublimite estadual e municipal do Simples Nacional (3600000.00).";
            Check.Valid(3600000m, b => b.WithinStateSublimit());
            Check.Valid<decimal?>(3600000m, b => b.WithinStateSublimit(Today));
            Check.Valid(9e9m, b => b.WithinStateSublimit(BeforeTables));
            Check.Overloads(3600000.01m, SimplesNacionalErrorCodes.Sublimit, message, (b, m, c) => b.WithinStateSublimit(m, c), (b, m, c) => b.WithinStateSublimit(m, c));
            Check.Overloads(3600000.01m, SimplesNacionalErrorCodes.Sublimit, message, (b, m, c) => b.WithinStateSublimit(Today, m, c), (b, m, c) => b.WithinStateSublimit(Today, m, c));
            Check.Overloads<decimal?>(3600000.01m, SimplesNacionalErrorCodes.Sublimit, message, (b, m, c) => b.WithinStateSublimit(m, c), (b, m, c) => b.WithinStateSublimit(m, c));
            Check.Overloads<decimal?>(3600000.01m, SimplesNacionalErrorCodes.Sublimit, message, (b, m, c) => b.WithinStateSublimit(Today, m, c), (b, m, c) => b.WithinStateSublimit(Today, m, c));
        }

        [Fact]
        public void WithinMeiLimit_ReceitaAnual_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value ultrapassa o limite de receita bruta do MEI (81000.00).";
            Check.Valid(81000m, b => b.WithinMeiLimit());
            Check.Valid<decimal?>(81000m, b => b.WithinMeiLimit(Today));
            Check.Valid(9e9m, b => b.WithinMeiLimit(BeforeTables));
            Check.Overloads(81000.01m, SimplesNacionalErrorCodes.MeiLimit, message, (b, m, c) => b.WithinMeiLimit(m, c), (b, m, c) => b.WithinMeiLimit(m, c));
            Check.Overloads(81000.01m, SimplesNacionalErrorCodes.MeiLimit, message, (b, m, c) => b.WithinMeiLimit(Today, m, c), (b, m, c) => b.WithinMeiLimit(Today, m, c));
            Check.Overloads<decimal?>(81000.01m, SimplesNacionalErrorCodes.MeiLimit, message, (b, m, c) => b.WithinMeiLimit(m, c), (b, m, c) => b.WithinMeiLimit(m, c));
            Check.Overloads<decimal?>(81000.01m, SimplesNacionalErrorCodes.MeiLimit, message, (b, m, c) => b.WithinMeiLimit(Today, m, c), (b, m, c) => b.WithinMeiLimit(Today, m, c));
        }

        [Fact]
        public void AllowedInSimplesNacional_Cnae_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("4711-3/02", b => b.AllowedInSimplesNacional());
            Check.Valid<string?>("8299799", b => b.AllowedInSimplesNacional());
            Check.Valid<string?>("0000-0/00", b => b.AllowedInSimplesNacional());
            Check.Valid<string?>(null, b => b.AllowedInSimplesNacional());
            Check.Overloads<string?>("1220-4/01", SimplesNacionalErrorCodes.ImpedingActivity, "O campo Value é uma atividade impeditiva ao Simples Nacional.", (b, m, c) => b.AllowedInSimplesNacional(m, c), (b, m, c) => b.AllowedInSimplesNacional(m, c));
        }

        [Theory]
        [InlineData(0, "102", true)]
        [InlineData(10, "101", true)]
        [InlineData(10, "201", true)]
        [InlineData(10, "900", true)]
        [InlineData(10, "102", false)]
        [InlineData(0.01, "500", false)]
        [InlineData(10, "999", true)]
        [InlineData(10, null, true)]
        public void AllowsIcmsCredit_CreditoECsosn_ConfereOsCodigosComCredito(double credit, string? csosn, bool valid)
        {
            Assert.Equal(valid, Check.Run((decimal)credit, b => b.AllowsIcmsCredit(_ => csosn)).IsSuccess);
            Assert.Equal(valid, Check.Run<decimal?>((decimal)credit, b => b.AllowsIcmsCredit(_ => csosn)).IsSuccess);
        }

        [Fact]
        public void AllowsIcmsCredit_Sobrecargas_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value só pode ter crédito de ICMS com os CSOSN 101, 201 ou 900 (CSOSN 102).";
            Check.Valid<decimal?>(null, b => b.AllowsIcmsCredit(_ => "102"));
            Check.Overloads(10m, CsosnErrorCodes.Credit, message, (b, m, c) => b.AllowsIcmsCredit(_ => "102", m, c), (b, m, c) => b.AllowsIcmsCredit(_ => "102", m, c));
            Check.Overloads<decimal?>(10m, CsosnErrorCodes.Credit, message, (b, m, c) => b.AllowsIcmsCredit(_ => "102", m, c), (b, m, c) => b.AllowsIcmsCredit(_ => "102", m, c));
            Check.ThrowsNull("csosn", () => Maat.For(new Box<decimal>(1m)).Field(x => x.Value).AllowsIcmsCredit(null!));
            Check.ThrowsNull("csosn", () => Maat.For(new Box<decimal?>(1m)).Field(x => x.Value).AllowsIcmsCredit(null!, _ => "m"));
        }

        [Theory]
        [InlineData(SimplesNacionalAnnex.III, 280000.0, 1000000.0, true)]
        [InlineData(SimplesNacionalAnnex.V, 280000.0, 1000000.0, false)]
        [InlineData(SimplesNacionalAnnex.V, 279000.0, 1000000.0, true)]
        [InlineData(SimplesNacionalAnnex.III, 279000.0, 1000000.0, false)]
        [InlineData(SimplesNacionalAnnex.I, 279000.0, 1000000.0, true)]
        [InlineData(SimplesNacionalAnnex.II, 279000.0, 1000000.0, true)]
        [InlineData(SimplesNacionalAnnex.IV, 280000.0, 1000000.0, true)]
        [InlineData(SimplesNacionalAnnex.V, null, 1000000.0, true)]
        [InlineData(SimplesNacionalAnnex.V, 280000.0, null, true)]
        [InlineData(SimplesNacionalAnnex.V, 280000.0, 0.0, true)]
        public void MatchesFactorR_AnexoEFatorR_ConfereIIIOuV(SimplesNacionalAnnex annex, double? payroll, double? rbt12, bool valid)
        {
            Assert.Equal(valid, Check.Run(annex, b => b.MatchesFactorR(_ => (decimal?)payroll, _ => (decimal?)rbt12, Today)).IsSuccess);
            Assert.Equal(valid, Check.Run<SimplesNacionalAnnex?>(annex, b => b.MatchesFactorR(_ => (decimal?)payroll, _ => (decimal?)rbt12)).IsSuccess);
        }

        [Fact]
        public void MatchesFactorR_Sobrecargas_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value não corresponde ao Fator R da empresa (anexo III).";
            Check.Valid(SimplesNacionalAnnex.V, b => b.MatchesFactorR(_ => 280000m, _ => 1000000m, BeforeTables));
            Check.Valid<SimplesNacionalAnnex?>(null, b => b.MatchesFactorR(_ => 280000m, _ => 1000000m));
            Check.Overloads(SimplesNacionalAnnex.V, SimplesNacionalErrorCodes.FactorR, message, (b, m, c) => b.MatchesFactorR(_ => 280000m, _ => 1000000m, m, c), (b, m, c) => b.MatchesFactorR(_ => 280000m, _ => 1000000m, m, c));
            Check.Overloads(SimplesNacionalAnnex.V, SimplesNacionalErrorCodes.FactorR, message, (b, m, c) => b.MatchesFactorR(_ => 280000m, _ => 1000000m, Today, m, c), (b, m, c) => b.MatchesFactorR(_ => 280000m, _ => 1000000m, Today, m, c));
            Check.Overloads<SimplesNacionalAnnex?>(SimplesNacionalAnnex.V, SimplesNacionalErrorCodes.FactorR, message, (b, m, c) => b.MatchesFactorR(_ => 280000m, _ => 1000000m, m, c), (b, m, c) => b.MatchesFactorR(_ => 280000m, _ => 1000000m, m, c));
            Check.Overloads<SimplesNacionalAnnex?>(SimplesNacionalAnnex.V, SimplesNacionalErrorCodes.FactorR, message, (b, m, c) => b.MatchesFactorR(_ => 280000m, _ => 1000000m, Today, m, c), (b, m, c) => b.MatchesFactorR(_ => 280000m, _ => 1000000m, Today, m, c));
            var builder = Maat.For(new Box<SimplesNacionalAnnex>(SimplesNacionalAnnex.III)).Field(x => x.Value);
            Check.ThrowsNull("payroll", () => builder.MatchesFactorR(null!, _ => 1m));
            Check.ThrowsNull("rbt12", () => builder.MatchesFactorR(_ => 1m, null!));
            Check.ThrowsNull("clock", () => builder.MatchesFactorR(_ => 1m, _ => 1m, (MaatLib.Time.IClock)null!));
        }

        [Theory]
        [InlineData(2026, 12, 21, 23, true)]
        [InlineData(2026, 12, 18, 0, true)]
        [InlineData(2026, 12, 22, 0, false)]
        public void OnOrBeforePgdasDeadline_DataDaEntrega_ConfereOPrazo(int year, int month, int day, int hour, bool valid)
        {
            var date = new DateTime(year, month, day, hour, 0, 0);

            Assert.Equal(valid, Check.Run(date, b => b.OnOrBeforePgdasDeadline(_ => new DateTime(2026, 11, 1))).IsSuccess);
            Assert.Equal(valid, Check.Run<DateTime?>(date, b => b.OnOrBeforePgdasDeadline(_ => new DateTime(2026, 11, 30))).IsSuccess);
        }

        [Fact]
        public void OnOrBeforePgdasDeadline_Sobrecargas_ValidaCodigoMensagemECampo()
        {
            const string message = "O campo Value é posterior ao prazo do PGDAS-D (21/12/2026).";
            var late = new DateTime(2026, 12, 22);
            Check.Valid(late, b => b.OnOrBeforePgdasDeadline(_ => null));
            Check.Valid<DateTime?>(null, b => b.OnOrBeforePgdasDeadline(_ => new DateTime(2026, 11, 1)));
            Check.Overloads(late, SimplesNacionalErrorCodes.Deadline, message, (b, m, c) => b.OnOrBeforePgdasDeadline(_ => new DateTime(2026, 11, 1), m, c), (b, m, c) => b.OnOrBeforePgdasDeadline(_ => new DateTime(2026, 11, 1), m, c));
            Check.Overloads<DateTime?>(late, SimplesNacionalErrorCodes.Deadline, message, (b, m, c) => b.OnOrBeforePgdasDeadline(_ => new DateTime(2026, 11, 1), m, c), (b, m, c) => b.OnOrBeforePgdasDeadline(_ => new DateTime(2026, 11, 1), m, c));
            Check.ThrowsNull("period", () => Maat.For(new Box<DateTime>(late)).Field(x => x.Value).OnOrBeforePgdasDeadline(null!));
            Check.ThrowsNull("period", () => Maat.For(new Box<DateTime?>(late)).Field(x => x.Value).OnOrBeforePgdasDeadline(null!, _ => "m"));
        }
    }
}
