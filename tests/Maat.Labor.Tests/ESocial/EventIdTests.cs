using System;
using System.Linq;
using MaatLib.Labor.ESocial;
using Xunit;

namespace MaatLib.Labor.Tests.ESocial
{
    public class EventIdTests
    {
        internal const string Valid = "ID1112223330000002026120708000000001";

        private static string Expected(string shown) => "O Id do evento " + shown + " não está no formato esperado (ID + tipo e número de inscrição + AAAAMMDDHHMMSS + sequencial, 36 posições).";

        [Fact]
        public void Create_IdDeCnpj_LeAsPartes()
        {
            var id = ESocialEventId.Create(Valid).Value;

            Assert.Equal(Valid, id.Value);
            Assert.Equal(1, id.InscriptionType);
            Assert.Equal("11222333", id.Inscription);
            Assert.Equal(new DateTime(2026, 12, 7, 8, 0, 0), id.GeneratedAt);
            Assert.Equal(1, id.Sequence);
            Assert.Equal(Valid, id.ToString());
            Assert.True(ESocialEventId.IsValid(Valid));
        }

        [Fact]
        public void Create_IdDeCpf_LeAsPartes()
        {
            var id = ESocialEventId.Create("ID2529982247250002026120723595999999").Value;

            Assert.Equal(2, id.InscriptionType);
            Assert.Equal("52998224725", id.Inscription);
            Assert.Equal(new DateTime(2026, 12, 7, 23, 59, 59), id.GeneratedAt);
            Assert.Equal(99999, id.Sequence);
        }

        [Theory]
        [InlineData(" id1112223330000002026120708000000001 ")]
        [InlineData("ID1AB12CD340000002026120708000000001")]
        [InlineData("ID1AZ12CDZ90000002026120708000000001")]
        public void Create_MinusculasERaizAlfanumerica_Aceita(string text) => Assert.True(ESocialEventId.IsValid(text));

        [Theory]
        [InlineData("ID111222333000000202612070800000001")]
        [InlineData("ID11122233300000020261207080000000011")]
        [InlineData("IX1112223330000002026120708000000001")]
        [InlineData("XD1112223330000002026120708000000001")]
        [InlineData("ID3112223330000002026120708000000001")]
        [InlineData("ID11122-3330000002026120708000000001")]
        [InlineData("ID1112223330000012026120708000000001")]
        [InlineData("ID1112223331000002026120708000000001")]
        [InlineData("ID2529982247250012026120708000000001")]
        [InlineData("ID2529982247251002026120708000000001")]
        [InlineData("ID2529982247260002026120708000000001")]
        [InlineData("ID1112223330000002026130708000000001")]
        [InlineData("ID1112223330000002026120708000000000")]
        [InlineData("ID111222333000000202612070800000000A")]
        public void Create_IdInvalido_Falha(string text)
        {
            Assert.Equal(new Error(ESocialErrorCodes.EventId, Expected(text)), Assert.Single(ESocialEventId.Create(text).Errors));
            Assert.False(ESocialEventId.IsValid(text));
        }

        [Fact]
        public void Create_Nulo_Falha() =>
            Assert.Equal(Expected(string.Empty), Assert.Single(ESocialEventId.Create(null).Errors).Message);

        [Fact]
        public void Generate_Cnpj_UsaARaiz() =>
            Assert.Equal(Valid, ESocialEventId.Generate("11.222.333/0001-81", new DateTime(2026, 12, 7, 8, 0, 0), 1).Value.Value);

        [Fact]
        public void Generate_Cpf_UsaOCpfCompleto() =>
            Assert.Equal("ID2529982247250002026120708000099999", ESocialEventId.Generate("529.982.247-25", new DateTime(2026, 12, 7, 8, 0, 0), 99999).Value.Value);

        [Theory]
        [InlineData("11.222.333/0001-81", 0, "0")]
        [InlineData("11.222.333/0001-81", 100000, "100000")]
        [InlineData("123", 1, "123")]
        [InlineData(null, 1, "")]
        public void Generate_EntradaInvalida_Falha(string? employer, int sequence, string shown) =>
            Assert.Equal(
                new Error(ESocialErrorCodes.EventId, Expected(shown)),
                Assert.Single(ESocialEventId.Generate(employer, new DateTime(2026, 12, 7), sequence).Errors));

        [Fact]
        public void Equals_MesmoId_SaoIguais()
        {
            var first = ESocialEventId.Create(Valid).Value;
            var second = ESocialEventId.Create(" " + Valid + " ").Value;
            var other = ESocialEventId.Create("ID1112223330000002026120708000000002").Value;

            Assert.True(first == second);
            Assert.False(first != second);
            Assert.True(first.Equals((object)second));
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
            Assert.False(first == other);
            Assert.True(first != other);
            Assert.False(first.Equals((object)Valid));
            Assert.False(first.Equals(null));
            Assert.False(first == null);
            Assert.False(null == first);
            Assert.True((ESocialEventId?)null == null);
        }

        [Fact]
        public void All_Catalogo_Tem50EventosUnicos()
        {
            Assert.Equal(50, ESocialEventType.All.Count);
            Assert.Equal(50, ESocialEventType.All.Select(type => type.Code).Distinct().Count());
            Assert.Equal(50, ESocialEventType.All.Select(type => type.Layout).Distinct().Count());
            Assert.Equal("v_S_01_03_00", ESocialEventType.LayoutVersion);
        }

        [Theory]
        [InlineData("S-2200")]
        [InlineData("2200")]
        [InlineData("s-2200")]
        [InlineData(" S-2200 ")]
        [InlineData("evtAdmissao")]
        public void Find_CodigoOuLeiaute_EncontraOEvento(string text)
        {
            var type = ESocialEventType.Find(text).Value;

            Assert.Equal("S-2200", type.Code);
            Assert.Equal("evtAdmissao", type.Layout);
            Assert.Equal(ESocialEventGroup.NonPeriodic, type.Group);
            Assert.Equal("Cadastramento Inicial do Vínculo e Admissão/Ingresso de Trabalhador", type.Description);
            Assert.Equal("http://www.esocial.gov.br/schema/evt/evtAdmissao/v_S_01_03_00", type.Namespace);
            Assert.Equal("S-2200 - Cadastramento Inicial do Vínculo e Admissão/Ingresso de Trabalhador", type.ToString());
        }

        [Theory]
        [InlineData("S-1000", ESocialEventGroup.Employer)]
        [InlineData("S-1010", ESocialEventGroup.Table)]
        [InlineData("S-1299", ESocialEventGroup.Periodic)]
        [InlineData("S-2240", ESocialEventGroup.NonPeriodic)]
        [InlineData("S-3000", ESocialEventGroup.Exclusion)]
        [InlineData("S-5001", ESocialEventGroup.Totalizer)]
        public void Find_Evento_TemOGrupoDoLeiaute(string code, ESocialEventGroup group) => Assert.Equal(group, ESocialEventType.Find(code).Value.Group);

        [Theory]
        [InlineData("S-9999", "S-9999")]
        [InlineData("evtadmissao", "evtadmissao")]
        [InlineData(null, "")]
        public void Find_Desconhecido_Falha(string? text, string shown) =>
            Assert.Equal(new Error(ESocialErrorCodes.EventType, "O evento do eSocial " + shown + " não existe na tabela oficial."), Assert.Single(ESocialEventType.Find(text).Errors));
    }
}
