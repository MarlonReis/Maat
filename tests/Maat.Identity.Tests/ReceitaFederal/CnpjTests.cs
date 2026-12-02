using MaatLib.Identity.ReceitaFederal;
using Xunit;

namespace MaatLib.Identity.Tests.ReceitaFederal
{
    public sealed class CnpjTests
    {
        [Theory]
        [InlineData("11.222.333/0001-81", "11222333000181", "11.222.333/0001-81", "11.222.333/****-**", "11222333", "0001", "81", true, false)]
        [InlineData("12.ABC.345/01DE-35", "12ABC34501DE35", "12.ABC.345/01DE-35", "12.ABC.345/****-**", "12ABC345", "01DE", "35", false, true)]
        [InlineData("12abc34501de35", "12ABC34501DE35", "12.ABC.345/01DE-35", "12.ABC.345/****-**", "12ABC345", "01DE", "35", false, true)]
        [InlineData("11222333000262", "11222333000262", "11.222.333/0002-62", "11.222.333/****-**", "11222333", "0002", "62", false, false)]
        public void Create_CnpjValido(string text, string value, string format, string mask, string root, string branch, string digits, bool headOffice, bool alphanumeric)
        {
            var cnpj = Cnpj.Create(text).Value;
            Assert.Equal(value, cnpj.Value);
            Assert.Equal(format, cnpj.Format());
            Assert.Equal(mask, cnpj.Mask());
            Assert.Equal(root, cnpj.Root);
            Assert.Equal(branch, cnpj.Branch);
            Assert.Equal(digits, cnpj.CheckDigits);
            Assert.Equal(headOffice, cnpj.IsHeadOffice);
            Assert.Equal(alphanumeric, cnpj.IsAlphanumeric);
            Assert.True(Cnpj.IsValid(text));
        }

        [Theory]
        [InlineData("1122233300018")]
        [InlineData("112223330001811")]
        [InlineData("11.222.333/0001-8A")]
        [InlineData("11.222.333/0001-A1")]
        [InlineData("11.222.333/000@-81")]
        [InlineData("11.222.333/000[-81")]
        [InlineData("11.222.333/000:-81")]
        [InlineData("11.222.333/000ç-81")]
        [InlineData("")]
        [InlineData(null)]
        public void Create_FormatoInvalido_FalhaComFormat(string? text) =>
            Assert.Equal(new Error(CnpjErrorCodes.Format, "O CNPJ " + text + " não está no formato esperado (12 letras ou dígitos e 2 dígitos)."), Assert.Single(Cnpj.Create(text).Errors));

        [Theory]
        [InlineData("00.000.000/0000-00")]
        [InlineData("11111111111111")]
        public void Create_SequenciaRepetida_FalhaComRepeatedDigits(string text) =>
            Assert.Equal(new Error(CnpjErrorCodes.RepeatedDigits, "O CNPJ " + text + " não pode ter todos os caracteres iguais."), Assert.Single(Cnpj.Create(text).Errors));

        [Theory]
        [InlineData("11.222.333/0001-80")]
        [InlineData("11.222.333/0001-91")]
        [InlineData("12.ABC.345/01DE-36")]
        [InlineData("12.ABD.345/01DE-35")]
        public void Create_DigitoErrado_FalhaComCheckDigit(string text) =>
            Assert.Equal(new Error(CnpjErrorCodes.CheckDigit, "Os dígitos verificadores do CNPJ " + text + " não conferem."), Assert.Single(Cnpj.Create(text).Errors));

        [Fact]
        public void Create_NumericOnly_RecusaAlfanumerico()
        {
            Assert.Equal(new Error(CnpjErrorCodes.NumericOnly, "O CNPJ 12.ABC.345/01DE-35 tem letras, mas o formato exigido é só numérico."), Assert.Single(Cnpj.Create("12.ABC.345/01DE-35", CnpjFormat.NumericOnly).Errors));
            Assert.True(Cnpj.Create("11.222.333/0001-81", CnpjFormat.NumericOnly).IsSuccess);
            Assert.True(Cnpj.IsValid("12.ABC.345/01DE-35", CnpjFormat.Alphanumeric));
            Assert.False(Cnpj.IsValid("12.ABC.345/01DE-35", CnpjFormat.NumericOnly));
            Assert.Equal(CnpjErrorCodes.CheckDigit, Cnpj.Create("11.222.333/0001-80", CnpjFormat.NumericOnly).Errors[0].Code);
        }

        [Theory]
        [InlineData("100000000000", "64")]
        [InlineData("010000000000", "73")]
        [InlineData("001000000000", "82")]
        [InlineData("000100000000", "91")]
        [InlineData("000010000000", "25")]
        [InlineData("000001000000", "37")]
        [InlineData("000000100000", "46")]
        [InlineData("000000010000", "55")]
        [InlineData("000000001000", "64")]
        [InlineData("000000000100", "73")]
        [InlineData("000000000010", "82")]
        [InlineData("000000000001", "91")]
        [InlineData("Z00000000000", "01")]
        [InlineData("0Z0000000000", "85")]
        [InlineData("00Z000000000", "67")]
        [InlineData("000Z00000000", "49")]
        [InlineData("0000Z0000000", "71")]
        [InlineData("00000Z000000", "58")]
        [InlineData("000000Z00000", "30")]
        [InlineData("0000000Z0000", "11")]
        [InlineData("00000000Z000", "01")]
        [InlineData("000000000Z00", "85")]
        [InlineData("0000000000Z0", "67")]
        [InlineData("00000000000Z", "49")]
        [InlineData("12.ABC.345/01DE", "35")]
        [InlineData("11.222.333/0001", "81")]
        [InlineData("AAAAAAAAAAAA", "45")]
        public void ComputeCheckDigits_UmPesoPorPosicao(string root, string expected)
        {
            Assert.Equal(expected, Cnpj.ComputeCheckDigits(root).Value);
            Assert.True(Cnpj.IsValid(root + expected));
        }

        [Theory]
        [InlineData("12ABC34501D")]
        [InlineData("12ABC34501DEF")]
        [InlineData("12ABC34501D#")]
        [InlineData(null)]
        public void ComputeCheckDigits_BaseInvalida_FalhaComFormat(string? root) =>
            Assert.Equal(new Error(CnpjErrorCodes.Format, "O base do CNPJ " + root + " não está no formato esperado (12 letras ou dígitos)."), Assert.Single(Cnpj.ComputeCheckDigits(root).Errors));
    }
}
