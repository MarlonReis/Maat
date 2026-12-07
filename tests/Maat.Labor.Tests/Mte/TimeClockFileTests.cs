using System.Globalization;
using System.Linq;
using MaatLib.Algorithms;
using MaatLib.Labor.Mte;
using Xunit;

namespace MaatLib.Labor.Tests.Mte
{
    public class TimeClockFileTests
    {
        internal const string Header = "0000000001112223330001810000000000000000000000000000000000";

        internal const string Trailer = "9999999990000000000000000000000000000000";

        internal const string Moment = "2026-03-02T08:00:00-0300";

        internal const string Cpf = "052998224725";

        internal const string Hash = "0123456789abcdefABCDEF0123456789abcdefABCDEF0123456789abcdef0123";

        internal static string Nsr(int number) => number.ToString("D9", CultureInfo.InvariantCulture);

        internal static string Marking(int number, string moment = Moment, string cpf = Cpf)
        {
            var body = Nsr(number) + "3" + moment + cpf;
            return body + Crc16Ccitt.ComputeHex(body);
        }

        internal static string RepPMarking(int number, string moment = Moment, string cpf = Cpf, string recorded = Moment, string hash = Hash) =>
            Nsr(number) + "7" + moment + cpf + recorded + "001" + hash;

        internal static string Afd(params string[] records) => string.Join("\n", new[] { Header }.Concat(records).Concat(new[] { Trailer }));

        private static Error AfdError(string message) => new Error(CltErrorCodes.TimeClockFile, message);

        [Fact]
        public void Validate_RepC_ContaAsMarcacoes()
        {
            var content = Afd(Nsr(1) + "2alteracao de empresa", Marking(2), Marking(3), Nsr(4) + "6evento");

            Assert.Equal(2, AfdFile.Validate(content, RepType.RepC).Value);
        }

        [Fact]
        public void Validate_FinalDeLinhaWindowsELinhasVaziasNoFim_Aceita() =>
            Assert.Equal(1, AfdFile.Validate(Afd(Marking(1)).Replace("\n", "\r\n") + "\r\n\r\n", RepType.RepC).Value);

        [Fact]
        public void Validate_RepA_DispensaOCrc()
        {
            var marking = Marking(1).Remove(46) + "ZZZZ";

            Assert.Equal(1, AfdFile.Validate(Afd(marking), RepType.RepA).Value);
            Assert.Equal(AfdError("Linha 2: a marcação de ponto está fora do leiaute do registrador (tamanho, data e hora, CPF, CRC-16 ou hash)."), Assert.Single(AfdFile.Validate(Afd(marking), RepType.RepC).Errors));
        }

        [Fact]
        public void Validate_RepP_AceitaSoOTipo7()
        {
            Assert.Equal(1, AfdFile.Validate(Afd(RepPMarking(1)), RepType.RepP).Value);
            Assert.Equal(CltErrorCodes.TimeClockFile, Assert.Single(AfdFile.Validate(Afd(Marking(1)), RepType.RepP).Errors).Code);
            Assert.Single(AfdFile.Validate(Afd(RepPMarking(1)), RepType.RepC).Errors);
            Assert.Single(AfdFile.Validate(Afd(RepPMarking(1)), RepType.RepA).Errors);
        }

        [Theory]
        [InlineData("")]
        [InlineData(Header)]
        [InlineData("0000000002\n" + Trailer)]
        [InlineData(Header + "\n0000000010")]
        public void Validate_SemCabecalhoOuTrailer_Falha(string content) =>
            Assert.Equal(AfdError("Linha 1: o AFD deve começar pelo cabeçalho (000000000 tipo 1) e terminar pelo trailer (999999999)."), Assert.Single(AfdFile.Validate(content, RepType.RepC).Errors));

        [Fact]
        public void Validate_SoCabecalhoETrailer_NaoTemMarcacoes() => Assert.Equal(0, AfdFile.Validate(Afd(), RepType.RepC).Value);

        [Theory]
        [InlineData("0000000023")]
        [InlineData("000000001")]
        [InlineData("00000000A2")]
        public void Validate_NsrForaDaSequencia_Falha(string record) =>
            Assert.Equal(AfdError("Linha 2: o NSR deve ter 9 dígitos e seguir a sequência do arquivo."), Assert.Single(AfdFile.Validate(Afd(record), RepType.RepC).Errors));

        [Fact]
        public void Validate_NsrErradoEmMarcacao_SoApontaASequencia()
        {
            var result = AfdFile.Validate(Afd(Nsr(9) + "3invalida", Marking(2)), RepType.RepC);

            Assert.Equal(AfdError("Linha 2: o NSR deve ter 9 dígitos e seguir a sequência do arquivo."), Assert.Single(result.Errors));
        }

        [Theory]
        [InlineData('1')]
        [InlineData('8')]
        [InlineData('A')]
        public void Validate_TipoDesconhecido_Falha(char type) =>
            Assert.Equal(AfdError("Linha 2: o tipo de registro deve ser de 2 a 7."), Assert.Single(AfdFile.Validate(Afd(Nsr(1) + type), RepType.RepC).Errors));

        [Theory]
        [InlineData('2')]
        [InlineData('4')]
        [InlineData('5')]
        [InlineData('6')]
        public void Validate_TipoSemMarcacao_Aceita(char type) => Assert.Equal(0, AfdFile.Validate(Afd(Nsr(1) + type), RepType.RepC).Value);

        [Theory]
        [InlineData("2026-02-30T08:00:00-0300", Cpf)]
        [InlineData("2026-03-02 08:00:00-0300", Cpf)]
        [InlineData("2026-03-02T08:00:00*0300", Cpf)]
        [InlineData("2026-03-02T08:00:00-03A0", Cpf)]
        [InlineData(Moment, "152998224725")]
        [InlineData(Moment, "052998224726")]
        public void Validate_MarcacaoForaDoLeiaute_Falha(string moment, string cpf) =>
            Assert.Equal(CltErrorCodes.TimeClockFile, Assert.Single(AfdFile.Validate(Afd(Marking(1, moment, cpf)), RepType.RepC).Errors).Code);

        [Fact]
        public void Validate_FusoPositivo_Aceita() => Assert.Equal(1, AfdFile.Validate(Afd(Marking(1, "2026-03-02T08:00:00+0100")), RepType.RepC).Value);

        [Fact]
        public void Validate_TamanhoErrado_Falha()
        {
            Assert.Single(AfdFile.Validate(Afd(Marking(1) + "0"), RepType.RepC).Errors);
            Assert.Single(AfdFile.Validate(Afd(Marking(1) + "0"), RepType.RepA).Errors);
            Assert.Single(AfdFile.Validate(Afd(RepPMarking(1) + "0"), RepType.RepP).Errors);
        }

        [Theory]
        [InlineData("2026-02-30T08:00:00-0300", Cpf, Moment)]
        [InlineData(Moment, "052998224726", Moment)]
        [InlineData(Moment, Cpf, "2026-03-02T08:00:00*0300")]
        public void Validate_RepPForaDoLeiaute_Falha(string moment, string cpf, string recorded) =>
            Assert.Single(AfdFile.Validate(Afd(RepPMarking(1, moment, cpf, recorded)), RepType.RepP).Errors);

        [Theory]
        [InlineData('g')]
        [InlineData('G')]
        [InlineData('`')]
        [InlineData('@')]
        [InlineData('/')]
        [InlineData(':')]
        public void Validate_HashComCaractereInvalido_Falha(char invalid) =>
            Assert.Single(AfdFile.Validate(Afd(RepPMarking(1, hash: Hash.Remove(63) + invalid)), RepType.RepP).Errors);

        [Fact]
        public void Validate_VariosErros_ApontaCadaLinha()
        {
            var result = AfdFile.Validate(Afd(Nsr(1) + "9", Nsr(7) + "2", Marking(3, cpf: "152998224725")), RepType.RepC);

            Assert.Equal(new[] { "Linha 2", "Linha 3", "Linha 4" }, result.Errors.Select(error => error.Message.Substring(0, 7)));
        }

        [Fact]
        public void Validate_Nulo_Lanca()
        {
            Check.ThrowsNull("content", () => AfdFile.Validate(null!, RepType.RepC));
            Check.ThrowsNull("content", () => AejFile.Validate(null!));
        }

        [Fact]
        public void Aej_ArquivoValido_ContaOsRegistros()
        {
            Assert.Equal(5, AejFile.Validate("01|1|11222333000181\n02|1|REP\n03|1|52998224725\n03|2|11144477735\n99|5").Value);
            Assert.Equal(2, AejFile.Validate("01|cabecalho\r\n99|2\r\n\r\n").Value);
        }

        [Theory]
        [InlineData("01|a")]
        [InlineData("02|a\n99|2")]
        [InlineData("01|a\n98|2")]
        [InlineData("")]
        [InlineData("01\n99|1")]
        public void Aej_SemRegistros01E99_Falha(string content) =>
            Assert.Equal(new Error(CltErrorCodes.JourneyFile, "Linha 1: o AEJ deve começar pelo registro 01 e terminar pelo registro 99."), Assert.Single(AejFile.Validate(content).Errors));

        [Theory]
        [InlineData("01|a\n05\n03|b\n99|4", 2)]
        [InlineData("01|a\n3A|b\n99|3", 2)]
        [InlineData("01|a\n3|b\n99|3", 2)]
        [InlineData("01|a\n03|b\n02|c\n99|4", 3)]
        [InlineData("01|a\n00|b\n99|3", 2)]
        public void Aej_RegistroInvalido_ApontaALinha(string content, int line) =>
            Assert.Equal(
                new Error(CltErrorCodes.JourneyFile, "Linha " + line.ToString(CultureInfo.InvariantCulture) + ": o registro deve ter tipo de 2 dígitos, em ordem, e ao menos um campo separado por |."),
                Assert.Single(AejFile.Validate(content).Errors));

        [Fact]
        public void Aej_VariosErros_ApontaCadaLinha() =>
            Assert.Equal(2, AejFile.Validate("01|a\nxx|b\n03\n99|4").Errors.Count);
    }
}
