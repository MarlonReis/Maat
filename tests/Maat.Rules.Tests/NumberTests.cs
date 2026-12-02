using System.Globalization;
using MaatLib.Rules.Numbers;
using Xunit;

namespace MaatLib.Rules.Tests
{
    public sealed class NumberTests
    {
        [Theory]
        [InlineData("123", true)]
        [InlineData("-123", true)]
        [InlineData("+7", true)]
        [InlineData("0", true)]
        [InlineData("-", false)]
        [InlineData("", false)]
        [InlineData("1.0", false)]
        [InlineData("1,0", false)]
        [InlineData(" 1", false)]
        [InlineData("1a", false)]
        public void IsInteger_CulturaInvariante(string value, bool valid) =>
            Cultures.Each(() => Assert.Equal(valid, Check.Run<string?>(value, b => b.IsInteger()).IsSuccess));

        [Fact]
        public void IsInteger_CulturaInformada_UsaSinaisDaCultura()
        {
            var custom = (CultureInfo)CultureInfo.InvariantCulture.Clone();
            custom.NumberFormat.NegativeSign = "~";
            custom.NumberFormat.PositiveSign = "#";
            Cultures.Each(() =>
            {
                Check.Valid<string?>("~12", b => b.IsInteger(custom));
                Check.Valid<string?>("#12", b => b.IsInteger(custom));
                Check.Invalid<string?>("-12", b => b.IsInteger(custom), NumberErrorCodes.IsInteger);
                Check.Valid<string?>("-12", b => b.IsInteger(Cultures.Brazil));
            });
            Check.Overloads<string?>("x", NumberErrorCodes.IsInteger, "O campo Value deve ser um número inteiro.", (b, m, c) => b.IsInteger(m, c), (b, m, c) => b.IsInteger(m, c));
            Check.Overloads<string?>("x", NumberErrorCodes.IsInteger, "O campo Value deve ser um número inteiro.", (b, m, c) => b.IsInteger(Cultures.Brazil, m, c), (b, m, c) => b.IsInteger(Cultures.Brazil, m, c));
            Check.ThrowsNull("culture", () => Check.Run<string?>("1", b => b.IsInteger((CultureInfo)null!)));
        }

        [Theory]
        [InlineData("1.234,56", "pt-BR", true)]
        [InlineData("1234,5", "pt-BR", true)]
        [InlineData("-0,5", "pt-BR", true)]
        [InlineData("1234.56", "pt-BR", false)]
        [InlineData("1,234.56", "en-US", true)]
        [InlineData("1234,56", "en-US", false)]
        [InlineData("1,23,456", "en-US", false)]
        [InlineData("1234,567", "en-US", false)]
        [InlineData("1234,567.5", "en-US", false)]
        [InlineData("12,345.6", "en-US", true)]
        [InlineData("123.456,7", "pt-BR", true)]
        [InlineData("123.456", "pt-BR", true)]
        [InlineData("1234.567", "pt-BR", false)]
        [InlineData("1.5.5", "en-US", false)]
        [InlineData("1.", "en-US", false)]
        [InlineData(".5", "en-US", false)]
        [InlineData("1.x", "en-US", false)]
        [InlineData("+1.5", "en-US", true)]
        [InlineData("abc", "en-US", false)]
        [InlineData("1e3", "en-US", false)]
        [InlineData(" 1", "en-US", false)]
        [InlineData("(1)", "en-US", false)]
        [InlineData("$1", "en-US", false)]
        public void IsDecimal_CulturaInformada(string value, string culture, bool valid) =>
            Cultures.Each(() => Assert.Equal(valid, Check.Run<string?>(value, b => b.IsDecimal(CultureInfo.GetCultureInfo(culture))).IsSuccess));

        [Fact]
        public void IsDecimal_PadraoInvariante()
        {
            Cultures.Each(() =>
            {
                Check.Valid<string?>("1234.56", b => b.IsDecimal());
                Check.Invalid<string?>("1,5x", b => b.IsDecimal(), NumberErrorCodes.IsDecimal);
            });
            Check.Overloads<string?>("x", NumberErrorCodes.IsDecimal, "O campo Value deve ser um número decimal.", (b, m, c) => b.IsDecimal(m, c), (b, m, c) => b.IsDecimal(m, c));
            Check.Overloads<string?>("x", NumberErrorCodes.IsDecimal, "O campo Value deve ser um número decimal.", (b, m, c) => b.IsDecimal(Cultures.Brazil, m, c), (b, m, c) => b.IsDecimal(Cultures.Brazil, m, c));
            Check.ThrowsNull("culture", () => Check.Run<string?>("1", b => b.IsDecimal((CultureInfo)null!)));
        }

        [Fact]
        public void ZeroENotZero_LimitesDeZero()
        {
            Check.Valid(0m, b => b.Zero());
            Check.Invalid(0.01m, b => b.Zero(), NumberErrorCodes.Zero);
            Check.Invalid(-0.01m, b => b.Zero(), NumberErrorCodes.Zero);
            Check.Valid(1, b => b.NotZero());
            Check.Valid(-1, b => b.NotZero());
            Check.Valid<int?>(null, b => b.Zero().NotZero());
            Check.Overloads(1, NumberErrorCodes.Zero, "O campo Value deve ser zero.", (b, m, c) => b.Zero(m, c), (b, m, c) => b.Zero(m, c));
            Check.Overloads<int?>(1, NumberErrorCodes.Zero, "O campo Value deve ser zero.", (b, m, c) => b.Zero(m, c), (b, m, c) => b.Zero(m, c));
            Check.Overloads(0d, NumberErrorCodes.NotZero, "O campo Value não pode ser zero.", (b, m, c) => b.NotZero(m, c), (b, m, c) => b.NotZero(m, c));
            Check.Overloads<double?>(0d, NumberErrorCodes.NotZero, "O campo Value não pode ser zero.", (b, m, c) => b.NotZero(m, c), (b, m, c) => b.NotZero(m, c));
        }

        [Theory]
        [InlineData(12, true)]
        [InlineData(0, true)]
        [InlineData(-6, true)]
        [InlineData(11, false)]
        [InlineData(13, false)]
        public void MultipleOf_Inteiros(int value, bool valid)
        {
            Assert.Equal(valid, Check.Run(value, b => b.MultipleOf(6)).IsSuccess);
            Assert.Equal(valid, Check.Run<int?>(value, b => b.MultipleOf(6)).IsSuccess);
            Assert.Equal(valid, Check.Run((long)value, b => b.MultipleOf(6L)).IsSuccess);
            Assert.Equal(valid, Check.Run<long?>(value, b => b.MultipleOf(6L)).IsSuccess);
            Assert.Equal(valid, Check.Run((decimal)value, b => b.MultipleOf(6m)).IsSuccess);
            Assert.Equal(valid, Check.Run<decimal?>(value, b => b.MultipleOf(6m)).IsSuccess);
        }

        [Fact]
        public void MultipleOf_Decimal_PassoDeCentavos()
        {
            Check.Valid(1.25m, b => b.MultipleOf(0.05m));
            Check.Invalid(1.26m, b => b.MultipleOf(0.05m), NumberErrorCodes.MultipleOf, "O campo Value deve ser múltiplo de 0.05.");
            Check.Overloads(7, NumberErrorCodes.MultipleOf, "O campo Value deve ser múltiplo de 6.", (b, m, c) => b.MultipleOf(6, m, c), (b, m, c) => b.MultipleOf(6, m, c));
            Check.Overloads<int?>(7, NumberErrorCodes.MultipleOf, "O campo Value deve ser múltiplo de 6.", (b, m, c) => b.MultipleOf(6, m, c), (b, m, c) => b.MultipleOf(6, m, c));
            Check.Overloads(7L, NumberErrorCodes.MultipleOf, "O campo Value deve ser múltiplo de 6.", (b, m, c) => b.MultipleOf(6L, m, c), (b, m, c) => b.MultipleOf(6L, m, c));
            Check.Overloads<long?>(7L, NumberErrorCodes.MultipleOf, "O campo Value deve ser múltiplo de 6.", (b, m, c) => b.MultipleOf(6L, m, c), (b, m, c) => b.MultipleOf(6L, m, c));
            Check.Overloads(7m, NumberErrorCodes.MultipleOf, "O campo Value deve ser múltiplo de 6.", (b, m, c) => b.MultipleOf(6m, m, c), (b, m, c) => b.MultipleOf(6m, m, c));
            Check.Overloads<decimal?>(7m, NumberErrorCodes.MultipleOf, "O campo Value deve ser múltiplo de 6.", (b, m, c) => b.MultipleOf(6m, m, c), (b, m, c) => b.MultipleOf(6m, m, c));
            Check.ThrowsOutOfRange("divisor", () => Check.Run(1, b => b.MultipleOf(0)));
            Check.ThrowsOutOfRange("divisor", () => Check.Run(1m, b => b.MultipleOf(0m)));
        }

        [Theory]
        [InlineData(-3, false)]
        [InlineData(-2, true)]
        [InlineData(0, true)]
        [InlineData(1, false)]
        [InlineData(2, true)]
        [InlineData(int.MaxValue, false)]
        [InlineData(int.MinValue, true)]
        public void EvenOdd_Paridade(int value, bool even)
        {
            Assert.Equal(even, Check.Run(value, b => b.Even()).IsSuccess);
            Assert.Equal(!even, Check.Run(value, b => b.Odd()).IsSuccess);
            Assert.Equal(even, Check.Run<int?>(value, b => b.Even()).IsSuccess);
            Assert.Equal(!even, Check.Run<long?>(value, b => b.Odd()).IsSuccess);
            Assert.Equal(even, Check.Run((long)value, b => b.Even()).IsSuccess);
        }

        [Fact]
        public void EvenOdd_Sobrecargas_SeguemAConvencao()
        {
            Check.Overloads(1, NumberErrorCodes.Even, "O campo Value deve ser um número par.", (b, m, c) => b.Even(m, c), (b, m, c) => b.Even(m, c));
            Check.Overloads<int?>(1, NumberErrorCodes.Even, "O campo Value deve ser um número par.", (b, m, c) => b.Even(m, c), (b, m, c) => b.Even(m, c));
            Check.Overloads(1L, NumberErrorCodes.Even, "O campo Value deve ser um número par.", (b, m, c) => b.Even(m, c), (b, m, c) => b.Even(m, c));
            Check.Overloads<long?>(1L, NumberErrorCodes.Even, "O campo Value deve ser um número par.", (b, m, c) => b.Even(m, c), (b, m, c) => b.Even(m, c));
            Check.Overloads(2, NumberErrorCodes.Odd, "O campo Value deve ser um número ímpar.", (b, m, c) => b.Odd(m, c), (b, m, c) => b.Odd(m, c));
            Check.Overloads<int?>(2, NumberErrorCodes.Odd, "O campo Value deve ser um número ímpar.", (b, m, c) => b.Odd(m, c), (b, m, c) => b.Odd(m, c));
            Check.Overloads(2L, NumberErrorCodes.Odd, "O campo Value deve ser um número ímpar.", (b, m, c) => b.Odd(m, c), (b, m, c) => b.Odd(m, c));
            Check.Overloads<long?>(2L, NumberErrorCodes.Odd, "O campo Value deve ser um número ímpar.", (b, m, c) => b.Odd(m, c), (b, m, c) => b.Odd(m, c));
        }

        [Theory]
        [InlineData("1.5", 1, true)]
        [InlineData("1.50", 1, true)]
        [InlineData("1.55", 1, false)]
        [InlineData("10", 0, true)]
        [InlineData("10.0", 0, true)]
        [InlineData("0.001", 2, false)]
        [InlineData("0.001", 3, true)]
        [InlineData("-0.12", 2, true)]
        public void MaxDecimalPlaces_IgnoraZerosADireita(string value, int max, bool valid)
        {
            var number = decimal.Parse(value, CultureInfo.InvariantCulture);
            Assert.Equal(valid, Check.Run(number, b => b.MaxDecimalPlaces(max)).IsSuccess);
            Assert.Equal(valid, Check.Run<decimal?>(number, b => b.MaxDecimalPlaces(max)).IsSuccess);
        }

        [Fact]
        public void MaxDecimalPlaces_Sobrecargas()
        {
            Check.Overloads(1.234m, NumberErrorCodes.MaxDecimalPlaces, "O campo Value deve ter no máximo 2 casas decimais.", (b, m, c) => b.MaxDecimalPlaces(2, m, c), (b, m, c) => b.MaxDecimalPlaces(2, m, c));
            Check.Overloads<decimal?>(1.234m, NumberErrorCodes.MaxDecimalPlaces, "O campo Value deve ter no máximo 2 casas decimais.", (b, m, c) => b.MaxDecimalPlaces(2, m, c), (b, m, c) => b.MaxDecimalPlaces(2, m, c));
            Check.ThrowsOutOfRange("max", () => Check.Run(1m, b => b.MaxDecimalPlaces(-1)));
            Check.Valid(1m, b => b.MaxDecimalPlaces(0));
        }

        [Theory]
        [InlineData("999.99", true)]
        [InlineData("-999.99", true)]
        [InlineData("1000.00", false)]
        [InlineData("1000", false)]
        [InlineData("99.999", false)]
        [InlineData("0.5", true)]
        [InlineData("0", true)]
        [InlineData("100", true)]
        public void PrecisionScale_Decimal5Virgula2(string value, bool valid)
        {
            var number = decimal.Parse(value, CultureInfo.InvariantCulture);
            Assert.Equal(valid, Check.Run(number, b => b.PrecisionScale(5, 2)).IsSuccess);
            Assert.Equal(valid, Check.Run<decimal?>(number, b => b.PrecisionScale(5, 2)).IsSuccess);
        }

        [Fact]
        public void PrecisionScale_LimitesEArgumentos()
        {
            Check.Valid(9m, b => b.PrecisionScale(1, 0));
            Check.Invalid(10m, b => b.PrecisionScale(1, 0), NumberErrorCodes.PrecisionScale);
            Check.Valid(0.9m, b => b.PrecisionScale(1, 1));
            Check.Invalid(1m, b => b.PrecisionScale(1, 1), NumberErrorCodes.PrecisionScale);
            Check.Overloads(1000m, NumberErrorCodes.PrecisionScale, "O campo Value deve ter no máximo 5 dígitos, com até 2 casas decimais.", (b, m, c) => b.PrecisionScale(5, 2, m, c), (b, m, c) => b.PrecisionScale(5, 2, m, c));
            Check.Overloads<decimal?>(1000m, NumberErrorCodes.PrecisionScale, "O campo Value deve ter no máximo 5 dígitos, com até 2 casas decimais.", (b, m, c) => b.PrecisionScale(5, 2, m, c), (b, m, c) => b.PrecisionScale(5, 2, m, c));
            Check.ThrowsOutOfRange("precision", () => Check.Run(1m, b => b.PrecisionScale(0, 0)));
            Check.ThrowsOutOfRange("scale", () => Check.Run(1m, b => b.PrecisionScale(2, 3)));
            Check.ThrowsOutOfRange("scale", () => Check.Run(1m, b => b.PrecisionScale(2, -1)));
            Check.Valid(1m, b => b.When(_ => false).PrecisionScale(1, 1));
        }

        [Theory]
        [InlineData(double.NaN, false)]
        [InlineData(double.PositiveInfinity, false)]
        [InlineData(double.NegativeInfinity, false)]
        [InlineData(double.MaxValue, true)]
        [InlineData(0d, true)]
        public void Finite_DoubleEFloat(double value, bool valid)
        {
            Assert.Equal(valid, Check.Run(value, b => b.Finite()).IsSuccess);
            Assert.Equal(valid, Check.Run<double?>(value, b => b.Finite()).IsSuccess);
            Assert.Equal(valid, Check.Run((float)value, b => b.Finite()).IsSuccess || value == double.MaxValue);
            Assert.Equal(valid, Check.Run<float?>((float)value, b => b.Finite()).IsSuccess || value == double.MaxValue);
        }

        [Fact]
        public void Finite_Sobrecargas()
        {
            Check.Overloads(double.NaN, NumberErrorCodes.Finite, "O campo Value deve ser um número finito.", (b, m, c) => b.Finite(m, c), (b, m, c) => b.Finite(m, c));
            Check.Overloads<double?>(double.NaN, NumberErrorCodes.Finite, "O campo Value deve ser um número finito.", (b, m, c) => b.Finite(m, c), (b, m, c) => b.Finite(m, c));
            Check.Overloads(float.NaN, NumberErrorCodes.Finite, "O campo Value deve ser um número finito.", (b, m, c) => b.Finite(m, c), (b, m, c) => b.Finite(m, c));
            Check.Overloads<float?>(float.PositiveInfinity, NumberErrorCodes.Finite, "O campo Value deve ser um número finito.", (b, m, c) => b.Finite(m, c), (b, m, c) => b.Finite(m, c));
        }

        [Theory]
        [InlineData(-1, false)]
        [InlineData(0, true)]
        [InlineData(1, true)]
        [InlineData(99, true)]
        [InlineData(100, true)]
        [InlineData(101, false)]
        public void Percentage_LimitesInclusivos(int value, bool valid)
        {
            Assert.Equal(valid, Check.Run(value, b => b.Percentage()).IsSuccess);
            Assert.Equal(valid, Check.Run<int?>(value, b => b.Percentage()).IsSuccess);
            Assert.Equal(valid, Check.Run((decimal)value, b => b.Percentage()).IsSuccess);
            Assert.Equal(valid, Check.Run<decimal?>(value, b => b.Percentage()).IsSuccess);
            Assert.Equal(valid, Check.Run((double)value, b => b.Percentage()).IsSuccess);
            Assert.Equal(valid, Check.Run<double?>(value, b => b.Percentage()).IsSuccess);
        }

        [Fact]
        public void Percentage_FracoesENaN()
        {
            Check.Valid(99.99m, b => b.Percentage());
            Check.Invalid(100.01m, b => b.Percentage(), NumberErrorCodes.Percentage);
            Check.Invalid(-0.01m, b => b.Percentage(), NumberErrorCodes.Percentage);
            Check.Invalid(100.000001d, b => b.Percentage(), NumberErrorCodes.Percentage);
            Check.Invalid(-0.000001d, b => b.Percentage(), NumberErrorCodes.Percentage);
            Check.Invalid(double.NaN, b => b.Percentage(), NumberErrorCodes.Percentage);
            const string Message = "O campo Value deve ser um percentual entre 0 e 100.";
            Check.Overloads(101, NumberErrorCodes.Percentage, Message, (b, m, c) => b.Percentage(m, c), (b, m, c) => b.Percentage(m, c));
            Check.Overloads<int?>(101, NumberErrorCodes.Percentage, Message, (b, m, c) => b.Percentage(m, c), (b, m, c) => b.Percentage(m, c));
            Check.Overloads(101m, NumberErrorCodes.Percentage, Message, (b, m, c) => b.Percentage(m, c), (b, m, c) => b.Percentage(m, c));
            Check.Overloads<decimal?>(101m, NumberErrorCodes.Percentage, Message, (b, m, c) => b.Percentage(m, c), (b, m, c) => b.Percentage(m, c));
            Check.Overloads(101d, NumberErrorCodes.Percentage, Message, (b, m, c) => b.Percentage(m, c), (b, m, c) => b.Percentage(m, c));
            Check.Overloads<double?>(101d, NumberErrorCodes.Percentage, Message, (b, m, c) => b.Percentage(m, c), (b, m, c) => b.Percentage(m, c));
        }

        [Fact]
        public void FitsIn_LimitesDosTipos()
        {
            Check.Valid((long)int.MaxValue, b => b.FitsIn(IntegerType.Int32));
            Check.Valid((long)int.MinValue, b => b.FitsIn(IntegerType.Int32));
            Check.Invalid(int.MaxValue + 1L, b => b.FitsIn(IntegerType.Int32), NumberErrorCodes.FitsIn, "O campo Value deve estar entre -2147483648 e 2147483647 para caber em Int32.");
            Check.Invalid(int.MinValue - 1L, b => b.FitsIn(IntegerType.Int32), NumberErrorCodes.FitsIn);
            Check.Valid(255m, b => b.FitsIn(IntegerType.Byte));
            Check.Invalid(256m, b => b.FitsIn(IntegerType.Byte), NumberErrorCodes.FitsIn);
            Check.Invalid(-1m, b => b.FitsIn(IntegerType.Byte), NumberErrorCodes.FitsIn);
            Check.Valid(0m, b => b.FitsIn(IntegerType.Byte));
            Check.Invalid(1.5m, b => b.FitsIn(IntegerType.Int64), NumberErrorCodes.FitsIn);
            Check.Valid(32767m, b => b.FitsIn(IntegerType.Int16));
            Check.Invalid(32768m, b => b.FitsIn(IntegerType.Int16), NumberErrorCodes.FitsIn);
            Check.Invalid(-32769m, b => b.FitsIn(IntegerType.Int16), NumberErrorCodes.FitsIn);
            Check.Valid((decimal)long.MaxValue, b => b.FitsIn(IntegerType.Int64));
            Check.Invalid((decimal)long.MaxValue + 1, b => b.FitsIn(IntegerType.Int64), NumberErrorCodes.FitsIn);
            Check.Invalid((decimal)long.MinValue - 1, b => b.FitsIn(IntegerType.Int64), NumberErrorCodes.FitsIn);
            Check.Valid<long?>(null, b => b.FitsIn(IntegerType.Byte));
            Assert.Equal("Int32", IntegerType.Int32.ToString());
            const string Message = "O campo Value deve estar entre 0 e 255 para caber em Byte.";
            Check.Overloads(256m, NumberErrorCodes.FitsIn, Message, (b, m, c) => b.FitsIn(IntegerType.Byte, m, c), (b, m, c) => b.FitsIn(IntegerType.Byte, m, c));
            Check.Overloads<decimal?>(256m, NumberErrorCodes.FitsIn, Message, (b, m, c) => b.FitsIn(IntegerType.Byte, m, c), (b, m, c) => b.FitsIn(IntegerType.Byte, m, c));
            Check.Overloads(256L, NumberErrorCodes.FitsIn, Message, (b, m, c) => b.FitsIn(IntegerType.Byte, m, c), (b, m, c) => b.FitsIn(IntegerType.Byte, m, c));
            Check.Overloads<long?>(256L, NumberErrorCodes.FitsIn, Message, (b, m, c) => b.FitsIn(IntegerType.Byte, m, c), (b, m, c) => b.FitsIn(IntegerType.Byte, m, c));
            Check.ThrowsNull("type", () => Check.Run(1L, b => b.FitsIn(null!)));
        }
    }
}
