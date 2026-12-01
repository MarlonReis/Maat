using System.Text;
using VeritasLib.Algorithms;
using Xunit;

namespace VeritasLib.Tests.Algorithms
{
    public sealed class OtherAlgorithmsTests
    {
        [Theory]
        [InlineData("7992739871", '3')]
        [InlineData("3028037833100", '5')]
        [InlineData("1009", '0')]
        [InlineData("5", '9')]
        [InlineData("09", '1')]
        [InlineData("90", '1')]
        public void Luhn_VetoresConhecidos_Digito(string digits, char expected)
        {
            Assert.Equal(expected, Luhn.ComputeDigit(digits).Value);
            Assert.Equal(expected, Modulo10.ComputeDigit(digits).Value);
        }

        [Theory]
        [InlineData("789835741001", '5')]
        [InlineData("9638507", '4')]
        [InlineData("400638133393", '1')]
        [InlineData("1003", '0')]
        public void ComputeGtinDigit_VetoresConhecidos_Digito(string digits, char expected) =>
            Assert.Equal(expected, Modulo10.ComputeGtinDigit(digits).Value);

        [Fact]
        public void Modulo10_EntradasInvalidas_Falham()
        {
            Support.AssertFailure(Modulo10.ComputeDigit(string.Empty), "VER.ALGORITHM.EMPTY_INPUT");
            Support.AssertFailure(Modulo10.ComputeGtinDigit("12x"), "VER.ALGORITHM.NON_DIGIT");
            Support.AssertFailure(Luhn.ComputeDigit("x"), "VER.ALGORITHM.NON_DIGIT");
            Support.ThrowsNull("digits", () => Modulo10.ComputeDigit(null!));
            Support.ThrowsNull("digits", () => Modulo10.ComputeGtinDigit(null!));
        }

        [Theory]
        [InlineData("1234567", CheckDigitMode.Remainder, '1')]
        [InlineData("1234567", CheckDigitMode.Complement, '6')]
        [InlineData("2468", CheckDigitMode.Remainder, '4')]
        [InlineData("2468", CheckDigitMode.Complement, '3')]
        [InlineData("1001", CheckDigitMode.Remainder, '0')]
        [InlineData("1001", CheckDigitMode.Complement, '0')]
        public void Modulo7_VetoresConhecidos_Digito(string digits, CheckDigitMode mode, char expected) =>
            Assert.Equal(expected, Modulo7.ComputeDigit(digits, WeightSequence.Cyclic(2, 7), mode).Value);

        [Fact]
        public void Modulo7_EntradasInvalidas_Falham()
        {
            Support.AssertFailure(Modulo7.ComputeDigit(string.Empty, WeightSequence.Cyclic(2, 7), CheckDigitMode.Remainder), "VER.ALGORITHM.EMPTY_INPUT");
            Support.ThrowsNull("digits", () => Modulo7.ComputeDigit(null!, WeightSequence.Cyclic(2, 7), CheckDigitMode.Remainder));
            Support.ThrowsNull("weights", () => Modulo7.ComputeDigit("1", null!, CheckDigitMode.Remainder));
        }

        [Theory]
        [InlineData("123456789", 0x29B1, "29B1")]
        [InlineData("A", 0xB915, "B915")]
        [InlineData("", 0xFFFF, "FFFF")]
        [InlineData("ç", 0x9B05, "9B05")]
        public void Crc16Ccitt_VetoresConhecidos_Crc(string text, int expected, string hex)
        {
            Assert.Equal(expected, Crc16Ccitt.Compute(text));
            Assert.Equal(expected, Crc16Ccitt.Compute(Encoding.UTF8.GetBytes(text)));
            Assert.Equal(hex, Crc16Ccitt.ComputeHex(text));
        }

        [Fact]
        public void Crc16Ccitt_Nulo_LancaArgumentNullException()
        {
            Support.ThrowsNull("data", () => Crc16Ccitt.Compute((byte[])null!));
            Support.ThrowsNull("text", () => Crc16Ccitt.Compute((string)null!));
            Support.ThrowsNull("text", () => Crc16Ccitt.ComputeHex(null!));
        }
    }
}
