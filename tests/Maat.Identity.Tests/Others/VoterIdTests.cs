using MaatLib.Identity.Electoral;
using Xunit;

namespace MaatLib.Identity.Tests.Others
{
    public sealed class VoterIdTests
    {
        [Theory]
        [InlineData("1023 8501 0574", "102385010574", "10238501", "05", "BA", "1023 8501 0574", "**** **** 0574")]
        [InlineData("000000000116", "000000000116", "00000000", "01", "SP", "0000 0000 0116", "**** **** 0116")]
        [InlineData("000000140213", "000000140213", "00000014", "02", "MG", "0000 0014 0213", "**** **** 0213")]
        [InlineData("1234.5678.2895", "123456782895", "12345678", "28", "ZZ", "1234 5678 2895", "**** **** 2895")]
        public void Create_TituloValido(string text, string value, string sequence, string stateCode, string state, string format, string mask)
        {
            var voter = VoterId.Create(text).Value;
            Assert.Equal(value, voter.Value);
            Assert.Equal(sequence, voter.Sequence);
            Assert.Equal(stateCode, voter.StateCode);
            Assert.Equal(state, voter.State);
            Assert.Equal(format, voter.Format());
            Assert.Equal(mask, voter.Mask());
            Assert.True(VoterId.IsValid(text));
        }

        [Theory]
        [InlineData("10238501057", VoterIdErrorCodes.Format, "O título de eleitor 10238501057 não está no formato esperado (12 dígitos).")]
        [InlineData("10238501057A", VoterIdErrorCodes.Format, "O título de eleitor 10238501057A não está no formato esperado (12 dígitos).")]
        [InlineData("102385012974", VoterIdErrorCodes.State, "O título de eleitor 10238501 tem o código de UF 29, que não existe (01 a 28).")]
        [InlineData("102385010074", VoterIdErrorCodes.State, "O título de eleitor 10238501 tem o código de UF 00, que não existe (01 a 28).")]
        [InlineData("102385010575", VoterIdErrorCodes.CheckDigit, "Os dígitos verificadores do título de eleitor 102385010575 não conferem.")]
        [InlineData("102385010584", VoterIdErrorCodes.CheckDigit, "Os dígitos verificadores do título de eleitor 102385010584 não conferem.")]
        public void Create_TituloInvalido(string text, string code, string message)
        {
            Assert.Equal(new Error(code, message), Assert.Single(VoterId.Create(text).Errors));
            Assert.False(VoterId.IsValid(text));
        }

        [Theory]
        [InlineData("10000000", "05", "23")]
        [InlineData("01000000", "05", "31")]
        [InlineData("00100000", "05", "40")]
        [InlineData("00010000", "05", "58")]
        [InlineData("00001000", "05", "66")]
        [InlineData("00000100", "05", "74")]
        [InlineData("00000010", "05", "82")]
        [InlineData("00000001", "05", "90")]
        [InlineData("00000000", "01", "16")]
        [InlineData("00000000", "02", "13")]
        [InlineData("00000000", "03", "02")]
        [InlineData("00000000", "09", "06")]
        [InlineData("00000000", "10", "07")]
        [InlineData("00000000", "27", "04")]
        [InlineData("00000000", "28", "01")]
        [InlineData("00000014", "01", "16")]
        [InlineData("00000014", "05", "07")]
        [InlineData("00000006", "05", "07")]
        [InlineData("00000001", "01", "91")]
        [InlineData("00000007", "02", "81")]
        [InlineData("00000009", "05", "40")]
        public void ComputeCheckDigits_PesosRestoDezEExcecaoDeSpEMg(string sequence, string state, string expected) =>
            Assert.Equal(expected, VoterId.ComputeCheckDigits(sequence, state).Value);

        [Theory]
        [InlineData("1234567", "05")]
        [InlineData("12345678", "5")]
        [InlineData("1234567A", "05")]
        [InlineData(null, null)]
        public void ComputeCheckDigits_BaseInvalida_FalhaComFormat(string? sequence, string? state) =>
            Assert.Equal(VoterIdErrorCodes.Format, Assert.Single(VoterId.ComputeCheckDigits(sequence, state).Errors).Code);

        [Fact]
        public void ComputeCheckDigits_MensagemDeFormato() =>
            Assert.Equal("O base do título de eleitor 123456705 não está no formato esperado (8 dígitos e 2 de UF).", VoterId.ComputeCheckDigits("1234567", "05").Errors[0].Message);

        [Fact]
        public void VoterRegistration_Quitacao()
        {
            Assert.True(new VoterRegistration(VoterStatus.Regular, true).IsClear);
            Assert.False(new VoterRegistration(VoterStatus.Regular, false).IsClear);
            Assert.False(new VoterRegistration(VoterStatus.Suspended, true).IsClear);
            var registration = new VoterRegistration(VoterStatus.Canceled, true);
            Assert.Equal(VoterStatus.Canceled, registration.Status);
            Assert.True(registration.HasClearance);
        }

        [Fact]
        public void State_TodosOsCodigosDeUf_NaOrdemDoTse()
        {
            var expected = new[]
            {
                "SP", "MG", "RJ", "RS", "BA", "PR", "CE", "PE", "SC", "GO", "MA", "PB", "PA", "ES", "PI", "RN", "AL", "MT", "MS", "DF",
                "SE", "AM", "RO", "AC", "AP", "RR", "TO", "ZZ",
            };
            for (var code = 1; code <= expected.Length; code++)
            {
                var state = code.ToString("00", System.Globalization.CultureInfo.InvariantCulture);
                var voterId = VoterId.Create("00000001" + state + VoterId.ComputeCheckDigits("00000001", state).Value).Value;
                Assert.Equal(expected[code - 1], voterId.State);
            }
        }
    }
}
