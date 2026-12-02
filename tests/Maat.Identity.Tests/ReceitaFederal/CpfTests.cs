using System.Linq;
using MaatLib.Identity.ReceitaFederal;
using Xunit;

namespace MaatLib.Identity.Tests.ReceitaFederal
{
    public sealed class CpfTests
    {
        [Theory]
        [InlineData("529.982.247-25", "52998224725", "529.982.247-25", "***.982.247-**")]
        [InlineData("52998224725", "52998224725", "529.982.247-25", "***.982.247-**")]
        [InlineData(" 123 456 789 09 ", "12345678909", "123.456.789-09", "***.456.789-**")]
        [InlineData("000.000.001-91", "00000000191", "000.000.001-91", "***.000.001-**")]
        public void Create_CpfValido(string text, string value, string format, string mask)
        {
            var cpf = Cpf.Create(text).Value;
            Assert.Equal(value, cpf.Value);
            Assert.Equal(format, cpf.Format());
            Assert.Equal(format, cpf.ToString());
            Assert.Equal(mask, cpf.Mask());
            Assert.True(Cpf.IsValid(text));
        }

        [Theory]
        [InlineData("5299822472")]
        [InlineData("529982247251")]
        [InlineData("5299822472A")]
        [InlineData("529982247:25")]
        [InlineData("")]
        [InlineData(null)]
        public void Create_SemOnzeDigitos_FalhaComFormat(string? text) =>
            Assert.Equal(new Error(CpfErrorCodes.Format, "O CPF " + text + " não está no formato esperado (11 dígitos)."), Assert.Single(Cpf.Create(text).Errors));

        [Theory]
        [InlineData("000.000.000-00")]
        [InlineData("111.111.111-11")]
        [InlineData("99999999999")]
        public void Create_SequenciaRepetida_FalhaComRepeatedDigits(string text) =>
            Assert.Equal(new Error(CpfErrorCodes.RepeatedDigits, "O CPF " + text + " não pode ter todos os caracteres iguais."), Assert.Single(Cpf.Create(text).Errors));

        [Theory]
        [InlineData("529.982.247-24")]
        [InlineData("529.982.247-35")]
        [InlineData("529.982.248-25")]
        public void Create_DigitoErrado_FalhaComCheckDigit(string text)
        {
            Assert.Equal(new Error(CpfErrorCodes.CheckDigit, "Os dígitos verificadores do CPF " + text + " não conferem."), Assert.Single(Cpf.Create(text).Errors));
            Assert.False(Cpf.IsValid(text));
        }

        [Theory]
        [InlineData("100000000", "19")]
        [InlineData("010000000", "28")]
        [InlineData("001000000", "37")]
        [InlineData("000100000", "46")]
        [InlineData("000010000", "55")]
        [InlineData("000001000", "64")]
        [InlineData("000000100", "73")]
        [InlineData("000000010", "82")]
        [InlineData("000000001", "91")]
        [InlineData("529.982.247", "25")]
        public void ComputeCheckDigits_UmPesoPorPosicao(string baseDigits, string expected)
        {
            Assert.Equal(expected, Cpf.ComputeCheckDigits(baseDigits).Value);
            Assert.True(Cpf.IsValid(baseDigits + expected));
        }

        [Theory]
        [InlineData("12345678")]
        [InlineData("1234567890")]
        [InlineData("12345678A")]
        [InlineData(null)]
        public void ComputeCheckDigits_BaseInvalida_FalhaComFormat(string? baseDigits) =>
            Assert.Equal(new Error(CpfErrorCodes.Format, "O base do CPF " + baseDigits + " não está no formato esperado (9 dígitos)."), Assert.Single(Cpf.ComputeCheckDigits(baseDigits).Errors));

        [Theory]
        [InlineData(0, "RS")]
        [InlineData(1, "DF, GO, MS, MT, TO")]
        [InlineData(2, "AC, AM, AP, PA, RO, RR")]
        [InlineData(3, "CE, MA, PI")]
        [InlineData(4, "AL, PB, PE, RN")]
        [InlineData(5, "BA, SE")]
        [InlineData(6, "MG")]
        [InlineData(7, "ES, RJ")]
        [InlineData(8, "SP")]
        [InlineData(9, "PR, SC")]
        public void FiscalRegion_NonoDigito(int digit, string states)
        {
            var baseDigits = "12345678" + digit;
            var cpf = Cpf.Create(baseDigits + Cpf.ComputeCheckDigits(baseDigits).Value).Value;
            Assert.Equal(digit, cpf.FiscalRegion.Digit);
            Assert.Equal(states, cpf.FiscalRegion.ToString());
            Assert.Equal(states.Split(", "), cpf.FiscalRegion.States);
            Assert.Same(CpfFiscalRegion.All[digit], cpf.FiscalRegion);
        }

        [Fact]
        public void FiscalRegion_TodasAsUfsUmaVez()
        {
            var states = CpfFiscalRegion.All.SelectMany(r => r.States).ToArray();
            Assert.Equal(27, states.Length);
            Assert.Equal(27, states.Distinct().Count());
            Assert.Equal(Enumerable.Range(0, 10), CpfFiscalRegion.All.Select(r => r.Digit));
        }
    }
}
