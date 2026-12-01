using Xunit;

namespace MaatLib.Tests
{
    public sealed class CombineTests
    {
        private static readonly Result<int> One = Result.Success(1);
        private static readonly Result<int> FailA = Result.Failure<int>(Support.ErrorA);
        private static readonly Result<int> FailB = Result.Failure<int>(Support.ErrorB);

        [Fact]
        public void Combine_TodosSucesso_Sucesso() => Assert.True(Result.Combine(Result.Success(), Result.Success()).IsSuccess);

        [Fact]
        public void Combine_SemResultados_Sucesso() => Assert.True(Result.Combine().IsSuccess);

        [Fact]
        public void Combine_AlgumasFalhas_AcumulaErrosNaOrdem() =>
            Support.AssertFailure(
                Result.Combine(Result.Failure<Unit>(Support.ErrorA), Result.Success(), Result.Failure<Unit>(new ErrorCollection(Support.ErrorB, Support.ErrorC))),
                "MAAT.A", "MAAT.B", "MAAT.C");

        [Fact]
        public void Combine_Nulo_LancaArgumentNullException() => Support.ThrowsNull("results", () => Result.Combine(null!));

        [Fact]
        public void Combine2_TodosSucesso_Combina() => Assert.Equal(3, Result.Combine(One, Result.Success(2), (a, b) => a + b).Value);

        [Fact]
        public void Combine2_Falhas_AcumulaErros() => Support.AssertFailure(Result.Combine(FailA, FailB, (a, b) => a), "MAAT.A", "MAAT.B");

        [Fact]
        public void Combine2_FuncaoNula_LancaArgumentNullException() => Support.ThrowsNull("combine", () => Result.Combine<int, int, int>(One, One, null!));

        [Fact]
        public void Combine3_TodosSucesso_Combina() =>
            Assert.Equal("123", Result.Combine(One, Result.Success(2), Result.Success(3), (a, b, c) => $"{a}{b}{c}").Value);

        [Fact]
        public void Combine3_Falhas_AcumulaErros() => Support.AssertFailure(Result.Combine(FailA, One, FailB, (a, b, c) => a), "MAAT.A", "MAAT.B");

        [Fact]
        public void Combine3_FuncaoNula_LancaArgumentNullException() => Support.ThrowsNull("combine", () => Result.Combine<int, int, int, int>(One, One, One, null!));

        [Fact]
        public void Combine4_TodosSucesso_Combina() =>
            Assert.Equal("1234", Result.Combine(One, Result.Success(2), Result.Success(3), Result.Success(4), (a, b, c, d) => $"{a}{b}{c}{d}").Value);

        [Fact]
        public void Combine4_Falhas_AcumulaErros() => Support.AssertFailure(Result.Combine(FailA, One, One, FailB, (a, b, c, d) => a), "MAAT.A", "MAAT.B");

        [Fact]
        public void Combine4_FuncaoNula_LancaArgumentNullException() => Support.ThrowsNull("combine", () => Result.Combine<int, int, int, int, int>(One, One, One, One, null!));

        [Fact]
        public void Combine5_TodosSucesso_Combina() =>
            Assert.Equal("12345", Result.Combine(One, Result.Success(2), Result.Success(3), Result.Success(4), Result.Success(5), (a, b, c, d, e) => $"{a}{b}{c}{d}{e}").Value);

        [Fact]
        public void Combine5_Falhas_AcumulaErros() => Support.AssertFailure(Result.Combine(FailA, One, One, One, FailB, (a, b, c, d, e) => a), "MAAT.A", "MAAT.B");

        [Fact]
        public void Combine5_FuncaoNula_LancaArgumentNullException() => Support.ThrowsNull("combine", () => Result.Combine<int, int, int, int, int, int>(One, One, One, One, One, null!));

        [Fact]
        public void Combine6_TodosSucesso_Combina() =>
            Assert.Equal("123456", Result.Combine(One, Result.Success(2), Result.Success(3), Result.Success(4), Result.Success(5), Result.Success(6), (a, b, c, d, e, f) => $"{a}{b}{c}{d}{e}{f}").Value);

        [Fact]
        public void Combine6_Falhas_AcumulaErros() => Support.AssertFailure(Result.Combine(FailA, One, One, One, One, FailB, (a, b, c, d, e, f) => a), "MAAT.A", "MAAT.B");

        [Fact]
        public void Combine6_FuncaoNula_LancaArgumentNullException() => Support.ThrowsNull("combine", () => Result.Combine<int, int, int, int, int, int, int>(One, One, One, One, One, One, null!));

        [Fact]
        public void Combine7_TodosSucesso_Combina() =>
            Assert.Equal("1234567", Result.Combine(One, Result.Success(2), Result.Success(3), Result.Success(4), Result.Success(5), Result.Success(6), Result.Success(7), (a, b, c, d, e, f, g) => $"{a}{b}{c}{d}{e}{f}{g}").Value);

        [Fact]
        public void Combine7_Falhas_AcumulaErros() => Support.AssertFailure(Result.Combine(FailA, One, One, One, One, One, FailB, (a, b, c, d, e, f, g) => a), "MAAT.A", "MAAT.B");

        [Fact]
        public void Combine7_FuncaoNula_LancaArgumentNullException() => Support.ThrowsNull("combine", () => Result.Combine<int, int, int, int, int, int, int, int>(One, One, One, One, One, One, One, null!));

        [Fact]
        public void Combine8_TodosSucesso_Combina() =>
            Assert.Equal("12345678", Result.Combine(One, Result.Success(2), Result.Success(3), Result.Success(4), Result.Success(5), Result.Success(6), Result.Success(7), Result.Success(8), (a, b, c, d, e, f, g, h) => $"{a}{b}{c}{d}{e}{f}{g}{h}").Value);

        [Fact]
        public void Combine8_Falhas_AcumulaErros() => Support.AssertFailure(Result.Combine(FailA, One, One, One, One, One, One, FailB, (a, b, c, d, e, f, g, h) => a), "MAAT.A", "MAAT.B");

        [Fact]
        public void Combine8_FuncaoNula_LancaArgumentNullException() => Support.ThrowsNull("combine", () => Result.Combine<int, int, int, int, int, int, int, int, int>(One, One, One, One, One, One, One, One, null!));
    }
}
