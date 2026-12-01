using System;
using VeritasLib.Time;
using Xunit;

namespace VeritasLib.Tests.Time
{
    public sealed class TimeTests
    {
        private static readonly DateTime Jan1 = new DateTime(2026, 1, 1);
        private static readonly DateTime Dec31 = new DateTime(2026, 12, 31);

        [Fact]
        public void SystemClock_Instancia_LeRelogioDoSistema()
        {
            IClock clock = SystemClock.Instance;
            var before = DateTimeOffset.Now;
            var now = clock.Now;
            Assert.InRange(now, before, DateTimeOffset.Now);
            Assert.Equal(DateTime.Today, clock.Today);
            Assert.Same(SystemClock.Instance, SystemClock.Instance);
        }

        [Fact]
        public void Validity_Construtor_DescartaHora()
        {
            var validity = new Validity(Jan1.AddHours(15), Dec31.AddHours(23));
            Assert.Equal(Jan1, validity.Start);
            Assert.Equal(Dec31, validity.End);
            Assert.Null(new Validity(Jan1).End);
        }

        [Fact]
        public void Validity_FimIgualInicio_Aceito() => Assert.Equal(Jan1, new Validity(Jan1, Jan1.AddHours(1)).End);

        [Fact]
        public void Validity_FimAntesDoInicio_LancaArgumentException() =>
            Support.ThrowsArgument("end", "O fim da vigência (2025-12-31) não pode ser anterior ao início (2026-01-01).", () => new Validity(Jan1, Jan1.AddDays(-1)));

        [Theory]
        [InlineData(2025, 12, 31, false)]
        [InlineData(2026, 1, 1, true)]
        [InlineData(2026, 6, 15, true)]
        [InlineData(2026, 12, 31, true)]
        [InlineData(2027, 1, 1, false)]
        public void Contains_PeriodoFechado_LimitesInclusivos(int year, int month, int day, bool expected) =>
            Assert.Equal(expected, new Validity(Jan1, Dec31).Contains(new DateTime(year, month, day, 23, 59, 0)));

        [Fact]
        public void Contains_SemFim_ValeParaSempre()
        {
            Assert.True(new Validity(Jan1).Contains(new DateTime(2099, 1, 1)));
            Assert.False(new Validity(Jan1).Contains(Jan1.AddDays(-1)));
        }

        [Theory]
        [InlineData(2026, 12, 31, true)]
        [InlineData(2027, 1, 1, false)]
        [InlineData(2025, 1, 1, true)]
        public void Overlaps_OutraVigencia_IndicaSobreposicao(int year, int month, int day, bool expected)
        {
            var current = new Validity(Jan1, Dec31);
            var other = year == 2025 ? new Validity(new DateTime(2025, 1, 1), new DateTime(2026, 1, 1)) : new Validity(new DateTime(year, month, day));
            Assert.Equal(expected, current.Overlaps(other));
            Assert.Equal(expected, other.Overlaps(current));
        }

        [Fact]
        public void Overlaps_Contida_Verdadeiro() =>
            Assert.True(new Validity(Jan1, Dec31).Overlaps(new Validity(Jan1.AddDays(10), Jan1.AddDays(20))));

        [Fact]
        public void Overlaps_Nulo_LancaArgumentNullException() => Support.ThrowsNull("other", () => new Validity(Jan1).Overlaps(null!));

        [Fact]
        public void Validity_Igualdade_PorValor()
        {
            var left = new Validity(Jan1, Dec31);
            Assert.True(left.Equals(new Validity(Jan1, Dec31)));
            Assert.True(left.Equals((object)new Validity(Jan1, Dec31)));
            Assert.True(left == new Validity(Jan1, Dec31));
            Assert.False(left != new Validity(Jan1, Dec31));
            Assert.False(left.Equals(new Validity(Jan1)));
            Assert.False(left.Equals(new Validity(Jan1.AddDays(1), Dec31)));
            Assert.False(left.Equals(null));
            Assert.True(left != new Validity(Jan1));
            Assert.False(left == new Validity(Jan1));
            Assert.Equal(Jan1.GetHashCode(), left.GetHashCode());
        }

        [Fact]
        public void Validity_ToString_FormatoIso()
        {
            Assert.Equal("2026-01-01..2026-12-31", new Validity(Jan1, Dec31).ToString());
            Assert.Equal("2026-01-01..", new Validity(Jan1).ToString());
        }

        [Fact]
        public void VersionedEntry_Valores_PreenchePropriedades()
        {
            var entry = new VersionedEntry<string, decimal>("IBS", new Validity(Jan1), 0.1m);
            Assert.Equal("IBS", entry.Key);
            Assert.Equal(new Validity(Jan1), entry.Validity);
            Assert.Equal(0.1m, entry.Value);
        }

        [Fact]
        public void VersionedEntry_Nulos_LancaArgumentNullException()
        {
            Support.ThrowsNull("key", () => new VersionedEntry<string, string>(null!, new Validity(Jan1), "v"));
            Support.ThrowsNull("validity", () => new VersionedEntry<string, string>("k", null!, "v"));
            Support.ThrowsNull("value", () => new VersionedEntry<string, string>("k", new Validity(Jan1), null!));
        }

        [Fact]
        public void VersionedTable_Get_EscolheVersaoVigente()
        {
            var table = Table(
                Entry("IBS", 2025, 2025, 1m),
                Entry("IBS", 2026, 2026, 2m),
                Entry("CBS", 2026, null, 9m));
            Assert.Equal(1m, table.Get("IBS", new DateTime(2025, 6, 1)).Value);
            Assert.Equal(2m, table.Get("IBS", new DateTime(2026, 6, 1)).Value);
            Assert.Equal(9m, table.Get("CBS", new DateTime(2030, 6, 1)).Value);
        }

        [Fact]
        public void VersionedTable_SemVigencia_FalhaVigenciaNaoEncontrada()
        {
            var table = Table(Entry("IBS", 2026, 2026, 2m));
            var error = Support.SingleError(table.Get("IBS", new DateTime(2027, 1, 1)));
            Assert.Equal(new Error("VER.VALIDITY.NOT_FOUND", "Nenhum valor vigente para a chave IBS em 2027-01-01."), error);
            Support.AssertFailure(table.Get("CBS", new DateTime(2026, 1, 1)), "VER.VALIDITY.NOT_FOUND");
        }

        [Fact]
        public void VersionedTable_Comparador_Usado() =>
            Assert.Equal(2m, new VersionedTable<string, decimal>(new[] { Entry("IBS", 2026, 2026, 2m) }, StringComparer.OrdinalIgnoreCase).Get("ibs", Jan1).Value);

        [Fact]
        public void VersionedTable_Sobreposicao_LancaArgumentException()
        {
            Support.ThrowsArgument(
                "entries",
                "A chave IBS tem vigências sobrepostas: 2025-01-01..2026-12-31 e 2026-01-01...",
                () => Table(Entry("IBS", 2025, 2026, 1m), Entry("CBS", 2026, null, 1m), Entry("IBS", 2026, null, 2m)));
            Support.ThrowsArgument(
                "entries",
                "A chave IBS tem vigências sobrepostas: 2024-01-01..2024-12-31 e 2024-01-01..2025-12-31.",
                () => Table(Entry("IBS", 2024, 2024, 1m), Entry("IBS", 2026, 2026, 1m), Entry("IBS", 2024, 2025, 2m)));
        }

        [Fact]
        public void VersionedTable_Nulos_LancaArgumentNullException()
        {
            Support.ThrowsNull("entries", () => new VersionedTable<string, decimal>(null!));
            Support.ThrowsNull("entries", () => Table(Entry("IBS", 2026, 2026, 1m), null!));
            Support.ThrowsNull("key", () => Table().Get(null!, Jan1));
        }

        private static VersionedTable<string, decimal> Table(params VersionedEntry<string, decimal>[] entries) =>
            new VersionedTable<string, decimal>(entries);

        private static VersionedEntry<string, decimal> Entry(string key, int startYear, int? endYear, decimal value) =>
            new VersionedEntry<string, decimal>(
                key,
                new Validity(new DateTime(startYear, 1, 1), endYear.HasValue ? new DateTime(endYear.Value, 12, 31) : (DateTime?)null),
                value);
    }
}
