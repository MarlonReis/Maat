using System;
using System.Linq;
using MaatLib.Brazil;
using Xunit;

namespace MaatLib.Identity.Tests.Brazil
{
    public sealed class StateAndTimeZoneTests
    {
        [Theory]
        [InlineData("RO", 11, "Rondônia", BrazilianRegion.North, BrazilianTimeZone.Manaus)]
        [InlineData("AC", 12, "Acre", BrazilianRegion.North, BrazilianTimeZone.RioBranco)]
        [InlineData("AM", 13, "Amazonas", BrazilianRegion.North, BrazilianTimeZone.Manaus)]
        [InlineData("RR", 14, "Roraima", BrazilianRegion.North, BrazilianTimeZone.Manaus)]
        [InlineData("PA", 15, "Pará", BrazilianRegion.North, BrazilianTimeZone.Brasilia)]
        [InlineData("AP", 16, "Amapá", BrazilianRegion.North, BrazilianTimeZone.Brasilia)]
        [InlineData("TO", 17, "Tocantins", BrazilianRegion.North, BrazilianTimeZone.Brasilia)]
        [InlineData("MA", 21, "Maranhão", BrazilianRegion.Northeast, BrazilianTimeZone.Brasilia)]
        [InlineData("PI", 22, "Piauí", BrazilianRegion.Northeast, BrazilianTimeZone.Brasilia)]
        [InlineData("CE", 23, "Ceará", BrazilianRegion.Northeast, BrazilianTimeZone.Brasilia)]
        [InlineData("RN", 24, "Rio Grande do Norte", BrazilianRegion.Northeast, BrazilianTimeZone.Brasilia)]
        [InlineData("PB", 25, "Paraíba", BrazilianRegion.Northeast, BrazilianTimeZone.Brasilia)]
        [InlineData("PE", 26, "Pernambuco", BrazilianRegion.Northeast, BrazilianTimeZone.Brasilia)]
        [InlineData("AL", 27, "Alagoas", BrazilianRegion.Northeast, BrazilianTimeZone.Brasilia)]
        [InlineData("SE", 28, "Sergipe", BrazilianRegion.Northeast, BrazilianTimeZone.Brasilia)]
        [InlineData("BA", 29, "Bahia", BrazilianRegion.Northeast, BrazilianTimeZone.Brasilia)]
        [InlineData("MG", 31, "Minas Gerais", BrazilianRegion.Southeast, BrazilianTimeZone.Brasilia)]
        [InlineData("ES", 32, "Espírito Santo", BrazilianRegion.Southeast, BrazilianTimeZone.Brasilia)]
        [InlineData("RJ", 33, "Rio de Janeiro", BrazilianRegion.Southeast, BrazilianTimeZone.Brasilia)]
        [InlineData("SP", 35, "São Paulo", BrazilianRegion.Southeast, BrazilianTimeZone.Brasilia)]
        [InlineData("PR", 41, "Paraná", BrazilianRegion.South, BrazilianTimeZone.Brasilia)]
        [InlineData("SC", 42, "Santa Catarina", BrazilianRegion.South, BrazilianTimeZone.Brasilia)]
        [InlineData("RS", 43, "Rio Grande do Sul", BrazilianRegion.South, BrazilianTimeZone.Brasilia)]
        [InlineData("MS", 50, "Mato Grosso do Sul", BrazilianRegion.CentralWest, BrazilianTimeZone.Manaus)]
        [InlineData("MT", 51, "Mato Grosso", BrazilianRegion.CentralWest, BrazilianTimeZone.Manaus)]
        [InlineData("GO", 52, "Goiás", BrazilianRegion.CentralWest, BrazilianTimeZone.Brasilia)]
        [InlineData("DF", 53, "Distrito Federal", BrazilianRegion.CentralWest, BrazilianTimeZone.Brasilia)]
        public void FromAbbreviation_CadaUf_DevolveOsDados(string abbreviation, int code, string name, BrazilianRegion region, BrazilianTimeZone zone)
        {
            var state = BrazilianState.FromAbbreviation(abbreviation).Value;
            Assert.Equal(abbreviation, state.Abbreviation);
            Assert.Equal(code, state.IbgeCode);
            Assert.Equal(name, state.Name);
            Assert.Equal(region, state.Region);
            Assert.Equal(zone, state.TimeZone);
            Assert.Equal(abbreviation, state.ToString());
            Assert.Same(state, BrazilianState.FromIbgeCode(code).Value);
            Assert.Same(state, BrazilianState.FromAbbreviation(" " + char.ToLower(abbreviation[0], System.Globalization.CultureInfo.InvariantCulture) + abbreviation.Substring(1) + " ").Value);
            Assert.True(BrazilianState.IsValid(abbreviation));
        }

        [Fact]
        public void All_TemAs27UfsEmOrdemDeCodigo()
        {
            Assert.Equal(27, BrazilianState.All.Count);
            Assert.Equal(BrazilianState.All.OrderBy(s => s.IbgeCode), BrazilianState.All);
        }

        [Theory]
        [InlineData("XX")]
        [InlineData("EX")]
        [InlineData("")]
        [InlineData(null)]
        public void FromAbbreviation_SiglaInexistente_Falha(string? abbreviation)
        {
            var error = Assert.Single(BrazilianState.FromAbbreviation(abbreviation).Errors);
            Assert.Equal(new Error(BrazilErrorCodes.State, "A UF " + abbreviation + " não existe."), error);
            Assert.False(BrazilianState.IsValid(abbreviation));
        }

        [Theory]
        [InlineData(10)]
        [InlineData(18)]
        [InlineData(54)]
        [InlineData(0)]
        public void FromIbgeCode_CodigoInexistente_Falha(int code) =>
            Assert.Equal(new Error(BrazilErrorCodes.StateIbgeCode, "O código IBGE de UF " + code + " não existe."), Assert.Single(BrazilianState.FromIbgeCode(code).Errors));

        [Fact]
        public void Equals_ComparaPeloCodigo()
        {
            var sp = BrazilianState.FromAbbreviation("SP").Value;
            var rj = BrazilianState.FromAbbreviation("RJ").Value;
            Assert.True(sp.Equals(BrazilianState.FromIbgeCode(35).Value));
            Assert.False(sp.Equals(rj));
            Assert.False(sp.Equals((BrazilianState?)null));
            Assert.True(sp.Equals((object)sp));
            Assert.False(sp.Equals((object)"SP"));
            Assert.Equal(35, sp.GetHashCode());
        }

        [Theory]
        [InlineData(BrazilianTimeZone.Noronha, -2, "America/Noronha")]
        [InlineData(BrazilianTimeZone.Brasilia, -3, "America/Sao_Paulo")]
        [InlineData(BrazilianTimeZone.Manaus, -4, "America/Manaus")]
        [InlineData(BrazilianTimeZone.RioBranco, -5, "America/Rio_Branco")]
        public void TimeZones_DeslocamentoIanaEConversao(BrazilianTimeZone zone, int hours, string iana)
        {
            Assert.Equal(TimeSpan.FromHours(hours), BrazilianTimeZones.OffsetOf(zone));
            Assert.Equal(iana, BrazilianTimeZones.IanaId(zone));
            Assert.Equal(zone, BrazilianTimeZones.FromOffset(TimeSpan.FromHours(hours)).Value);
            var utc = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
            var local = BrazilianTimeZones.ToLocal(utc, zone);
            Assert.Equal(TimeSpan.FromHours(hours), local.Offset);
            Assert.Equal(12 + hours, local.Hour);
            Assert.Equal(utc, local);
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(-1, 0)]
        [InlineData(-6, 0)]
        [InlineData(-3, -30)]
        public void FromOffset_DeslocamentoForaDoBrasil_Falha(int hours, int minutes)
        {
            var offset = new TimeSpan(hours, minutes, 0);
            Assert.Equal(new Error(BrazilErrorCodes.TimeZone, "O deslocamento " + offset + " não é de um fuso horário oficial do Brasil."), Assert.Single(BrazilianTimeZones.FromOffset(offset).Errors));
        }

        [Theory]
        [InlineData(" 529.982.247-25 ", "52998224725")]
        [InlineData("12.abc.345/01de-35", "12ABC34501DE35")]
        [InlineData("(11) 9", "119")]
        public void ForDocument_RemoveMascaraEPoeEmMaiusculas(string value, string expected) => Assert.Equal(expected, BrazilNormalizer.ForDocument(value));

        [Theory]
        [InlineData("  São   Paulo ", "SAO PAULO")]
        [InlineData("Ação\tIndústria\n Ltda.", "ACAO INDUSTRIA LTDA.")]
        [InlineData("   ", "")]
        [InlineData("a", "A")]
        public void ForComparison_RemoveAcentosCaixaEEspacos(string value, string expected) => Assert.Equal(expected, BrazilNormalizer.ForComparison(value));

        [Fact]
        public void Normalizer_Nulo_Lanca()
        {
            Check.ThrowsNull("value", () => BrazilNormalizer.ForDocument(null!));
            Check.ThrowsNull("value", () => BrazilNormalizer.ForComparison(null!));
        }
    }
}
