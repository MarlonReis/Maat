using MaatLib.Identity.RfbRegistries;
using Xunit;

namespace MaatLib.Identity.Tests.Registries
{
    public sealed class RegistryTests
    {
        [Theory]
        [InlineData("529.982.247/001-25", "52998224700125", "529.982.247/001-25", "***.982.247/001-**", "529982247", "001")]
        [InlineData("12345678900100", "12345678900100", "123.456.789/001-00", "***.456.789/001-**", "123456789", "001")]
        public void Caepf_Valido(string text, string value, string format, string mask, string cpfBase, string establishment)
        {
            var caepf = Caepf.Create(text).Value;
            Assert.Equal(value, caepf.Value);
            Assert.Equal(format, caepf.Format());
            Assert.Equal(mask, caepf.Mask());
            Assert.Equal(cpfBase, caepf.CpfBase);
            Assert.Equal(establishment, caepf.Establishment);
            Assert.True(Caepf.IsValid(text));
        }

        [Theory]
        [InlineData("5299822470012", CaepfErrorCodes.Format, "O CAEPF 5299822470012 não está no formato esperado (14 dígitos).")]
        [InlineData("5299822470012A", CaepfErrorCodes.Format, "O CAEPF 5299822470012A não está no formato esperado (14 dígitos).")]
        [InlineData(null, CaepfErrorCodes.Format, "O CAEPF  não está no formato esperado (14 dígitos).")]
        [InlineData("00000000000000", CaepfErrorCodes.RepeatedDigits, "O CAEPF 00000000000000 não pode ter todos os caracteres iguais.")]
        [InlineData("52998224700113", CaepfErrorCodes.CheckDigit, "Os dígitos verificadores do CAEPF 52998224700113 não conferem.")]
        [InlineData("52998224700126", CaepfErrorCodes.CheckDigit, "Os dígitos verificadores do CAEPF 52998224700126 não conferem.")]
        public void Caepf_Invalido(string? text, string code, string message)
        {
            Assert.Equal(new Error(code, message), Assert.Single(Caepf.Create(text).Errors));
            Assert.False(Caepf.IsValid(text));
        }

        [Theory]
        [InlineData("100000000000", "76")]
        [InlineData("010000000000", "85")]
        [InlineData("001000000000", "94")]
        [InlineData("000100000000", "03")]
        [InlineData("000010000000", "37")]
        [InlineData("000001000000", "49")]
        [InlineData("000000100000", "58")]
        [InlineData("000000010000", "67")]
        [InlineData("000000001000", "76")]
        [InlineData("000000000100", "85")]
        [InlineData("000000000010", "94")]
        [InlineData("000000000001", "03")]
        public void Caepf_ComputeCheckDigits_UmPesoPorPosicao(string baseDigits, string expected) => Assert.Equal(expected, Caepf.ComputeCheckDigits(baseDigits).Value);

        [Fact]
        public void Caepf_ComputeCheckDigits_BaseInvalida() =>
            Assert.Equal(new Error(CaepfErrorCodes.Format, "O base do CAEPF 12345 não está no formato esperado (12 dígitos)."), Assert.Single(Caepf.ComputeCheckDigits("12345").Errors));

        [Theory]
        [InlineData("11.111.11111/18", "111111111118", "11.111.11111/18", "11.***.*****/18")]
        [InlineData("123456789010", "123456789010", "12.345.67890/10", "12.***.*****/10")]
        [InlineData("39.002.00000/12", "390020000012", "39.002.00000/12", "39.***.*****/12")]
        public void Cno_Valido(string text, string value, string format, string mask)
        {
            var cno = Cno.Create(text).Value;
            Assert.Equal(value, cno.Value);
            Assert.Equal(format, cno.Format());
            Assert.Equal(mask, cno.Mask());
            Assert.True(Cno.IsValid(text));
        }

        [Theory]
        [InlineData("11111111111", CnoErrorCodes.Format, "O CNO 11111111111 não está no formato esperado (12 dígitos).")]
        [InlineData("11111111111A", CnoErrorCodes.Format, "O CNO 11111111111A não está no formato esperado (12 dígitos).")]
        [InlineData("000000000000", CnoErrorCodes.RepeatedDigits, "O CNO 000000000000 não pode ter todos os caracteres iguais.")]
        [InlineData("111111111117", CnoErrorCodes.CheckDigit, "Os dígitos verificadores do CNO 111111111117 não conferem.")]
        public void Cno_Invalido(string text, string code, string message)
        {
            Assert.Equal(new Error(code, message), Assert.Single(Cno.Create(text).Errors));
            Assert.False(Cno.IsValid(text));
        }

        [Theory]
        [InlineData("10000000000", '3')]
        [InlineData("01000000000", '6')]
        [InlineData("00100000000", '9')]
        [InlineData("00010000000", '2')]
        [InlineData("00001000000", '5')]
        [InlineData("00000100000", '8')]
        [InlineData("00000010000", '9')]
        [InlineData("00000001000", '4')]
        [InlineData("00000000100", '7')]
        [InlineData("00000000010", '3')]
        [InlineData("00000000001", '6')]
        [InlineData("99999999999", '5')]
        [InlineData("00000000055", '0')]
        public void Cno_ComputeCheckDigit_UmPesoPorPosicao(string baseDigits, char expected) => Assert.Equal(expected, Cno.ComputeCheckDigit(baseDigits).Value);

        [Fact]
        public void Cno_ComputeCheckDigit_BaseInvalida() =>
            Assert.Equal(new Error(CnoErrorCodes.Format, "O base do CNO 1234567890 não está no formato esperado (11 dígitos)."), Assert.Single(Cno.ComputeCheckDigit("1234567890").Errors));

        [Theory]
        [InlineData("1.234.567-9", "12345679", "1.234.567-9", "*.***.567-9")]
        [InlineData("00112232", "00112232", "0.011.223-2", "*.***.223-2")]
        [InlineData("76543218", "76543218", "7.654.321-8", "*.***.321-8")]
        public void Cib_Valido(string text, string value, string format, string mask)
        {
            var cib = Cib.Create(text).Value;
            Assert.Equal(value, cib.Value);
            Assert.Equal(format, cib.Format());
            Assert.Equal(mask, cib.Mask());
            Assert.True(Cib.IsValid(text));
        }

        [Theory]
        [InlineData("1234567", CibErrorCodes.Format, "O CIB 1234567 não está no formato esperado (8 dígitos).")]
        [InlineData("1234567X", CibErrorCodes.Format, "O CIB 1234567X não está no formato esperado (8 dígitos).")]
        [InlineData("11111111", CibErrorCodes.RepeatedDigits, "O CIB 11111111 não pode ter todos os caracteres iguais.")]
        [InlineData("12345678", CibErrorCodes.CheckDigit, "Os dígitos verificadores do CIB 12345678 não conferem.")]
        public void Cib_Invalido(string text, string code, string message)
        {
            Assert.Equal(new Error(code, message), Assert.Single(Cib.Create(text).Errors));
            Assert.False(Cib.IsValid(text));
        }

        [Theory]
        [InlineData("1000000", '3')]
        [InlineData("0100000", '4')]
        [InlineData("0010000", '5')]
        [InlineData("0001000", '6')]
        [InlineData("0000100", '7')]
        [InlineData("0000010", '8')]
        [InlineData("0000001", '9')]
        [InlineData("0000006", '0')]
        [InlineData("0000000", '0')]
        public void Cib_ComputeCheckDigit_UmPesoPorPosicao(string baseDigits, char expected) => Assert.Equal(expected, Cib.ComputeCheckDigit(baseDigits).Value);

        [Fact]
        public void Cib_ComputeCheckDigit_BaseInvalida() =>
            Assert.Equal(new Error(CibErrorCodes.Format, "O base do CIB 123 não está no formato esperado (7 dígitos)."), Assert.Single(Cib.ComputeCheckDigit("123").Errors));

        [Theory]
        [InlineData("6201-5/01", "6201501", "6201-5/01", 'J', "62", "620", "62015", "DESENVOLVIMENTO DE PROGRAMAS DE COMPUTADOR SOB ENCOMENDA")]
        [InlineData("0111301", "0111301", "0111-3/01", 'A', "01", "011", "01113", "CULTIVO DE ARROZ")]
        [InlineData("0500301", "0500301", "0500-3/01", 'B', "05", "050", "05003", "EXTRAÇÃO DE CARVÃO MINERAL")]
        [InlineData("9700500", "9700500", "9700-5/00", 'T', "97", "970", "97005", "SERVIÇOS DOMÉSTICOS")]
        [InlineData("9900800", "9900800", "9900-8/00", 'U', "99", "990", "99008", "ORGANISMOS INTERNACIONAIS E OUTRAS INSTITUIÇÕES EXTRATERRITORIAIS")]
        public void Cnae_Valido(string text, string value, string format, char section, string division, string group, string @class, string description)
        {
            var cnae = Cnae.Create(text).Value;
            Assert.Equal(value, cnae.Value);
            Assert.Equal(format, cnae.Format());
            Assert.Equal(format, cnae.Mask());
            Assert.Equal(section, cnae.Section);
            Assert.Equal(division, cnae.Division);
            Assert.Equal(group, cnae.Group);
            Assert.Equal(@class, cnae.Class);
            Assert.Equal(description, cnae.Description);
            Assert.True(Cnae.IsValid(text));
        }

        [Theory]
        [InlineData("620150", CnaeErrorCodes.Format, "O código CNAE 620150 não está no formato esperado (7 dígitos).")]
        [InlineData("620150A", CnaeErrorCodes.Format, "O código CNAE 620150A não está no formato esperado (7 dígitos).")]
        [InlineData("6201599", CnaeErrorCodes.NotFound, "A subclasse CNAE 6201599 não está na tabela CNAE 2.3.")]
        public void Cnae_Invalido(string text, string code, string message)
        {
            Assert.Equal(new Error(code, message), Assert.Single(Cnae.Create(text).Errors));
            Assert.False(Cnae.IsValid(text));
        }

        [Fact]
        public void Cnae_SecaoDeCadaDivisao()
        {
            var expected = new System.Collections.Generic.Dictionary<char, int[]>
            {
                ['A'] = new[] { 1, 3 }, ['B'] = new[] { 5, 9 }, ['C'] = new[] { 10, 33 }, ['D'] = new[] { 35, 35 }, ['E'] = new[] { 36, 39 },
                ['F'] = new[] { 41, 43 }, ['G'] = new[] { 45, 47 }, ['H'] = new[] { 49, 53 }, ['I'] = new[] { 55, 56 }, ['J'] = new[] { 58, 63 },
                ['K'] = new[] { 64, 66 }, ['L'] = new[] { 68, 68 }, ['M'] = new[] { 69, 75 }, ['N'] = new[] { 77, 82 }, ['O'] = new[] { 84, 84 },
                ['P'] = new[] { 85, 85 }, ['Q'] = new[] { 86, 88 }, ['R'] = new[] { 90, 93 }, ['S'] = new[] { 94, 96 }, ['T'] = new[] { 97, 97 },
                ['U'] = new[] { 99, 99 },
            };
            var table = IdentityTables.EmbeddedProvider.GetTable("cnae").Value;
            Assert.Equal(1332, table.Rows.Count);
            foreach (var row in table.Rows)
            {
                var cnae = Cnae.Create(row[0]).Value;
                var range = expected[cnae.Section];
                var division = int.Parse(cnae.Division, System.Globalization.CultureInfo.InvariantCulture);
                Assert.InRange(division, range[0], range[1]);
            }
        }

        [Fact]
        public void Cnae_TabelasDoErp()
        {
            var tables = new IdentityTables(new FakeTableProvider("cnae", "subclasse;descricao\n6201501;Programas sob encomenda\n"));
            Assert.Equal("Programas sob encomenda", Cnae.Create("6201-5/01", tables).Value.Description);
            Assert.Equal(CnaeErrorCodes.NotFound, Cnae.Create("0111301", tables).Errors[0].Code);
            Check.ThrowsNull("tables", () => Cnae.Create("6201501", null!));
        }
    }
}
