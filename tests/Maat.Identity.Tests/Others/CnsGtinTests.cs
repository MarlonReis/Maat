using System.Threading;
using System.Threading.Tasks;
using MaatLib.Identity.Gs1;
using MaatLib.Identity.Health;
using MaatLib.Identity.ReceitaFederal;
using Xunit;

namespace MaatLib.Identity.Tests.Others
{
    public sealed class CnsGtinTests
    {
        [Theory]
        [InlineData("700 0000 0000 0005", "700000000000005", CnsType.Provisional, "700 0000 0000 0005", "*** **** **** 0005")]
        [InlineData("800000000000001", "800000000000001", CnsType.Provisional, "800 0000 0000 0001", "*** **** **** 0001")]
        [InlineData("900000000000008", "900000000000008", CnsType.Provisional, "900 0000 0000 0008", "*** **** **** 0008")]
        [InlineData("123456789000005", "123456789000005", CnsType.Definitive, "123 4567 8900 0005", "*** **** **** 0005")]
        [InlineData("200000000000003", "200000000000003", CnsType.Definitive, "200 0000 0000 0003", "*** **** **** 0003")]
        public void Cns_Valido(string text, string value, CnsType type, string format, string mask)
        {
            var cns = Cns.Create(text).Value;
            Assert.Equal(value, cns.Value);
            Assert.Equal(type, cns.Type);
            Assert.Equal(format, cns.Format());
            Assert.Equal(mask, cns.Mask());
            Assert.True(Cns.IsValid(text));
        }

        [Theory]
        [InlineData("70000000000000", CnsErrorCodes.Format, "O CNS 70000000000000 não está no formato esperado (15 dígitos).")]
        [InlineData("70000000000000A", CnsErrorCodes.Format, "O CNS 70000000000000A não está no formato esperado (15 dígitos).")]
        [InlineData("300000000000000", CnsErrorCodes.Type, "O CNS 300000000000000 deve começar com 1 ou 2 (definitivo) ou com 7, 8 ou 9 (provisório).")]
        [InlineData("000000000000000", CnsErrorCodes.Type, "O CNS 000000000000000 deve começar com 1 ou 2 (definitivo) ou com 7, 8 ou 9 (provisório).")]
        [InlineData("600000000000000", CnsErrorCodes.Type, "O CNS 600000000000000 deve começar com 1 ou 2 (definitivo) ou com 7, 8 ou 9 (provisório).")]
        [InlineData("700000000000004", CnsErrorCodes.CheckDigit, "Os dígitos verificadores do CNS 700000000000004 não conferem.")]
        [InlineData("700000000000015", CnsErrorCodes.CheckDigit, "Os dígitos verificadores do CNS 700000000000015 não conferem.")]
        public void Cns_Invalido(string text, string code, string message)
        {
            Assert.Equal(new Error(code, message), Assert.Single(Cns.Create(text).Errors));
            Assert.False(Cns.IsValid(text));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(5)]
        [InlineData(6)]
        [InlineData(7)]
        [InlineData(8)]
        [InlineData(9)]
        [InlineData(10)]
        [InlineData(11)]
        [InlineData(12)]
        [InlineData(13)]
        public void Cns_UmPesoPorPosicao(int position)
        {
            // Somar 11 ao dígito não é possível; troca-se o dígito da posição e compensa-se no último, que tem peso 1.
            var digits = "700000000000005".ToCharArray();
            digits[position] = (char)(digits[position] + 1);
            var weight = 15 - position;
            var last = (5 - weight % 11 + 22) % 11;
            digits[14] = (char)('0' + last);
            var text = new string(digits);
            Assert.Equal(last < 10, Cns.IsValid(text));
        }

        [Fact]
        public async Task CnsCpfLink_ConfereOVinculo()
        {
            var cns = Cns.Create("700000000000005").Value;
            var cpf = Cpf.Create("529.982.247-25").Value;
            Assert.True((await CnsCpfLink.VerifyAsync(new FakeCadsus(Result.Success(cpf)), cns, cpf)).IsSuccess);
            var other = Cpf.Create("123.456.789-09").Value;
            Assert.Equal(
                new Error(CnsErrorCodes.CpfMismatch, "O CNS 700 0000 0000 0005 não está vinculado ao CPF ***.982.247-**."),
                Assert.Single((await CnsCpfLink.VerifyAsync(new FakeCadsus(Result.Success(other)), cns, cpf)).Errors));
            Assert.Equal("CADSUS.DOWN", Assert.Single((await CnsCpfLink.VerifyAsync(new FakeCadsus(Result.Failure<Cpf>("CADSUS.DOWN", "Fora do ar.")), cns, cpf)).Errors).Code);
            using (var source = new CancellationTokenSource())
            {
                var cadsus = new FakeCadsus(Result.Success(cpf));
                await CnsCpfLink.VerifyAsync(cadsus, cns, cpf, source.Token);
                Assert.Equal(source.Token, cadsus.Token);
                Assert.Same(cns, cadsus.Cns);
            }

            await Assert.ThrowsAsync<System.ArgumentNullException>("query", () => CnsCpfLink.VerifyAsync(null!, cns, cpf));
            await Assert.ThrowsAsync<System.ArgumentNullException>("cns", () => CnsCpfLink.VerifyAsync(new FakeCadsus(Result.Success(cpf)), null!, cpf));
            await Assert.ThrowsAsync<System.ArgumentNullException>("cpf", () => CnsCpfLink.VerifyAsync(new FakeCadsus(Result.Success(cpf)), cns, null!));
        }

        [Fact]
        public async Task VerifyAsync_ContextoDeSincronizacao_NaoCapturado()
        {
            var cns = Cns.Create("700000000000005").Value;
            var cpf = Cpf.Create("529.982.247-25").Value;
            var pending = new TaskCompletionSource<Result<Cpf>>();
            var context = new MaatLib.Identity.Tests.Extensions.CountingContext();
            var previous = SynchronizationContext.Current;
            Task<Result<Unit>> verification;
            SynchronizationContext.SetSynchronizationContext(context);
            try
            {
                verification = CnsCpfLink.VerifyAsync(new PendingCadsus(pending.Task), cns, cpf);
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(previous);
            }

            await Task.Run(() => pending.SetResult(Result.Success(cpf)));
            Assert.True((await verification).IsSuccess);
            Assert.Equal(0, context.Posts);
        }

        private sealed class PendingCadsus : ICnsRegistryQuery
        {
            private readonly Task<Result<Cpf>> cpf;

            public PendingCadsus(Task<Result<Cpf>> cpf) => this.cpf = cpf;

            public Task<Result<Cpf>> FindCpfAsync(Cns cns, CancellationToken cancellationToken) => cpf;
        }

        [Theory]
        [InlineData("7891000315507", GtinType.Gtin13, true)]
        [InlineData("7901234567891", GtinType.Gtin13, true)]
        [InlineData("7880000000001", GtinType.Gtin13, false)]
        [InlineData("7910000000005", GtinType.Gtin13, false)]
        [InlineData("0789100031557", GtinType.Gtin13, false)]
        [InlineData("17891000315504", GtinType.Gtin14, true)]
        [InlineData("78910003155007", GtinType.Gtin14, false)]
        [InlineData("96385074", GtinType.Gtin8, false)]
        [InlineData("78900004", GtinType.Gtin8, false)]
        [InlineData("036000291452", GtinType.Gtin12, false)]
        [InlineData("789000000004", GtinType.Gtin12, false)]
        public void Gtin_Valido(string text, GtinType type, bool brazilian)
        {
            var gtin = Gtin.Create(text).Value;
            Assert.Equal(text, gtin.Value);
            Assert.Equal(type, gtin.Type);
            Assert.Equal(brazilian, gtin.IsBrazilian);
            Assert.Equal(text, gtin.Format());
            Assert.Equal(text, gtin.Mask());
            Assert.True(Gtin.IsValid(text));
            Assert.True(Gtin.IsValidForNfe(text));
        }

        [Theory]
        [InlineData("7891000315508", GtinErrorCodes.CheckDigit, "Os dígitos verificadores do GTIN 7891000315508 não conferem.")]
        [InlineData("17891000315505", GtinErrorCodes.CheckDigit, "Os dígitos verificadores do GTIN 17891000315505 não conferem.")]
        [InlineData("96385075", GtinErrorCodes.CheckDigit, "Os dígitos verificadores do GTIN 96385075 não conferem.")]
        [InlineData("036000291453", GtinErrorCodes.CheckDigit, "Os dígitos verificadores do GTIN 036000291453 não conferem.")]
        [InlineData("1234567", GtinErrorCodes.Format, "O GTIN 1234567 não está no formato esperado (8, 12, 13 ou 14 dígitos).")]
        [InlineData("123456789", GtinErrorCodes.Format, "O GTIN 123456789 não está no formato esperado (8, 12, 13 ou 14 dígitos).")]
        [InlineData("12345678901", GtinErrorCodes.Format, "O GTIN 12345678901 não está no formato esperado (8, 12, 13 ou 14 dígitos).")]
        [InlineData("123456789012345", GtinErrorCodes.Format, "O GTIN 123456789012345 não está no formato esperado (8, 12, 13 ou 14 dígitos).")]
        [InlineData("789100031550A", GtinErrorCodes.Format, "O GTIN 789100031550A não está no formato esperado (8, 12, 13 ou 14 dígitos).")]
        [InlineData("SEM GTIN", GtinErrorCodes.Format, "O GTIN SEM GTIN não está no formato esperado (8, 12, 13 ou 14 dígitos).")]
        public void Gtin_Invalido(string text, string code, string message)
        {
            Assert.Equal(new Error(code, message), Assert.Single(Gtin.Create(text).Errors));
            Assert.False(Gtin.IsValid(text));
        }

        [Theory]
        [InlineData("SEM GTIN", true)]
        [InlineData("sem gtin", false)]
        [InlineData("SEMGTIN", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void IsValidForNfe_SemGtinLiteral(string? text, bool expected) => Assert.Equal(expected, Gtin.IsValidForNfe(text));

        [Fact]
        public void GtinRegistration_GuardaOsDados()
        {
            var gtin = Gtin.Create("7891000315507").Value;
            var registration = new GtinRegistration(gtin, "Leite em pó", "04021010");
            Assert.Same(gtin, registration.Gtin);
            Assert.Equal("Leite em pó", registration.Description);
            Assert.Equal("04021010", registration.Ncm);
            Check.ThrowsNull("gtin", () => new GtinRegistration(null!, "a", "b"));
            Check.ThrowsNull("description", () => new GtinRegistration(gtin, null!, "b"));
            Check.ThrowsNull("ncm", () => new GtinRegistration(gtin, "a", null!));
        }

        private sealed class FakeCadsus : ICnsRegistryQuery
        {
            private readonly Result<Cpf> answer;

            public FakeCadsus(Result<Cpf> answer) => this.answer = answer;

            public CancellationToken Token { get; private set; }

            public Cns? Cns { get; private set; }

            public Task<Result<Cpf>> FindCpfAsync(Cns cns, CancellationToken cancellationToken = default)
            {
                Cns = cns;
                Token = cancellationToken;
                return Task.FromResult(answer);
            }
        }
    }
}
