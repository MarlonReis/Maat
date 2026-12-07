using System.Collections.Generic;
using MaatLib.Finance.Bacen;
using Xunit;

namespace MaatLib.Finance.Tests.Bacen
{
    public class BankAccountTests
    {
        [Theory]
        [InlineData("001", "0001-9/00012345-5", "001", "0001", '9', "00012345", '5')]
        [InlineData("001", "1/12345-5", "001", "0001", null, "00012345", '5')]
        [InlineData("001", "0006-x/6-x", "001", "0006", 'X', "00000006", 'X')]
        [InlineData("001", "0014-0/12345678-9", "001", "0014", '0', "12345678", '9')]
        [InlineData("237", "1234-3/0012345-5", "237", "1234", '3', "0012345", '5')]
        [InlineData("237", "1234/6-P", "237", "1234", null, "0000006", 'P')]
        [InlineData("341", "0057/12345-7", "341", "0057", null, "12345", '7')]
        [InlineData("260", "0001/12345678901234567890-1", "260", "0001", null, "12345678901234567890", '1')]
        [InlineData("260", "12345-6/1-a", "260", "12345", '6', "1", 'A')]
        public void Create_ContaValida_NormalizaCampos(string bank, string text, string bankCode, string agency, char? agencyDigit, string number, char digit)
        {
            var account = BankAccount.Create(bank, text).Value;
            Assert.Equal(bankCode, account.BankCode);
            Assert.Equal(agency, account.Agency);
            Assert.Equal(agencyDigit, account.AgencyDigit);
            Assert.Equal(number, account.Number);
            Assert.Equal(digit, account.Digit);
            Assert.True(BankAccount.IsValid(bank, text));
        }

        [Theory]
        [InlineData("01", "0001-9/12345-5", "MAAT.BANK.COMPE_FORMAT", "O código COMPE 01 não está no formato esperado (3 dígitos).")]
        [InlineData("001", "0001-9", "MAAT.BANK.ACCOUNT_FORMAT", "O agência e conta 0001-9 não está no formato esperado (agência/conta-DV).")]
        [InlineData("001", "0001/1/12345-5", "MAAT.BANK.ACCOUNT_FORMAT", "O agência e conta 0001/1/12345-5 não está no formato esperado (agência/conta-DV).")]
        [InlineData("001", "/12345-5", "MAAT.BANK.AGENCY_FORMAT", "O agência  não está no formato esperado (dígitos com DV opcional).")]
        [InlineData("001", "00001/12345-5", "MAAT.BANK.AGENCY_FORMAT", "O agência 00001 não está no formato esperado (dígitos com DV opcional).")]
        [InlineData("001", "0A01/12345-5", "MAAT.BANK.AGENCY_FORMAT", "O agência 0A01 não está no formato esperado (dígitos com DV opcional).")]
        [InlineData("001", "0001-/12345-5", "MAAT.BANK.AGENCY_FORMAT", "O agência 0001- não está no formato esperado (dígitos com DV opcional).")]
        [InlineData("001", "0001-99/12345-5", "MAAT.BANK.AGENCY_FORMAT", "O agência 0001-99 não está no formato esperado (dígitos com DV opcional).")]
        [InlineData("001", "0001-$/12345-5", "MAAT.BANK.AGENCY_FORMAT", "O agência 0001-$ não está no formato esperado (dígitos com DV opcional).")]
        [InlineData("001", "0001-8/12345-5", "MAAT.BANK.AGENCY_CHECK_DIGIT", "O dígito verificador do agência 0001-8 não confere.")]
        [InlineData("001", "0001-9/12345", "MAAT.BANK.ACCOUNT_FORMAT", "O conta 12345 não está no formato esperado (dígitos e DV).")]
        [InlineData("001", "0001-9/123456789-5", "MAAT.BANK.ACCOUNT_FORMAT", "O conta 123456789-5 não está no formato esperado (dígitos e DV).")]
        [InlineData("001", "0001-9/-5", "MAAT.BANK.ACCOUNT_FORMAT", "O conta -5 não está no formato esperado (dígitos e DV).")]
        [InlineData("001", "0001-9/12345-4", "MAAT.BANK.ACCOUNT_CHECK_DIGIT", "O dígito verificador do conta 12345-4 não confere.")]
        [InlineData("341", "0057-1/12345-7", "MAAT.BANK.AGENCY_FORMAT", "O agência 0057-1 não está no formato esperado (agência sem DV).")]
        [InlineData("341", "0057/12345-8", "MAAT.BANK.ACCOUNT_CHECK_DIGIT", "O dígito verificador do conta 12345-8 não confere.")]
        [InlineData("260", "123456/1-1", "MAAT.BANK.AGENCY_FORMAT", "O agência 123456 não está no formato esperado (dígitos com DV opcional).")]
        [InlineData("260", "0001/123456789012345678901-1", "MAAT.BANK.ACCOUNT_FORMAT", "O conta 123456789012345678901-1 não está no formato esperado (dígitos e DV).")]
        public void Create_ContaInvalida_DevolveErro(string bank, string text, string code, string message)
        {
            Assert.Equal(new Error(code, message), Assert.Single(BankAccount.Create(bank, text).Errors));
            Assert.False(BankAccount.IsValid(bank, text));
        }

        [Fact]
        public void Create_TextoNulo_DevolveFormato()
        {
            Assert.Equal(BankErrorCodes.AccountFormat, BankAccount.Create("001", null).Errors[0].Code);
            Assert.Equal(BankErrorCodes.AgencyFormat, BankAccount.Create("001", null, "1-9", AccountCheckDigits.Default).Errors[0].Code);
            Assert.Equal(BankErrorCodes.AccountFormat, BankAccount.Create("001", "0001", null, AccountCheckDigits.Default).Errors[0].Code);
            Assert.Equal(BankErrorCodes.CompeFormat, BankAccount.Create(null, "0001/1-9").Errors[0].Code);
            Check.ThrowsNull("registry", () => BankAccount.Create("001", "0001/1-9", null!));
            Check.ThrowsNull("registry", () => BankAccount.Create("001", "0001", "1-9", null!));
        }

        [Fact]
        public void Equals_MesmaConta_SaoIguais()
        {
            var first = BankAccount.Create("001", "1-9/12345-5").Value;
            var second = BankAccount.Create("001", "0001-9/00012345-5").Value;
            var withoutAgencyDigit = BankAccount.Create("001", "0001/00012345-5").Value;
            Assert.True(first == second);
            Assert.False(first != second);
            Assert.True(first != withoutAgencyDigit);
            Assert.True(first.Equals((object)second));
            Assert.False(first.Equals((object)"x"));
            Assert.False(first.Equals(null));
            Assert.True((BankAccount?)null == null);
            Assert.False(null == first);
            Assert.Equal(first.GetHashCode(), second.GetHashCode());
            Assert.Equal("001 0001-9/00012345-5", first.ToString());
            Assert.Equal("001 0001/00012345-5", withoutAgencyDigit.ToString());
        }

        [Fact]
        public void Registry_EstrategiaNova_SubstituiSemAlterarOriginal()
        {
            var custom = AccountCheckDigits.Default.With(new FixedCheckDigit("260"));
            Assert.True(BankAccount.IsValid("260", "0001/12345-7"));
            Assert.Equal(BankErrorCodes.AccountCheckDigit, BankAccount.Create("260", "0001/12345-7", custom).Errors[0].Code);
            Assert.True(BankAccount.Create("260", "1-1/12345-1", custom).IsSuccess);
            Assert.Equal("0001", BankAccount.Create("260", "1-1/12345-1", custom).Value.Agency);
            Assert.True(custom.TryGet("260", out var found));
            Assert.Equal("260", found.BankCode);
            Assert.False(AccountCheckDigits.Default.TryGet("260", out _));
            Assert.False(AccountCheckDigits.Default.TryGet(null!, out _));
            Assert.True(AccountCheckDigits.Default.TryGet("001", out _));
            Check.ThrowsNull("calculator", () => AccountCheckDigits.Default.With(null!));
            var replaced = AccountCheckDigits.Default.With(new FixedCheckDigit("001"));
            Assert.True(BankAccount.Create("001", "0001-1/1-1", replaced).IsSuccess);
        }

        [Theory]
        [MemberData(nameof(Calculators))]
        public void Calculators_Contrato_DevolvemDigitosDeTamanhoUm(IAccountCheckDigitCalculator calculator)
        {
            Assert.Equal(3, calculator.BankCode.Length);
            Assert.InRange(calculator.AgencyLength, 1, 5);
            Assert.InRange(calculator.AccountLength, 1, 20);
            var agency = new string('1', calculator.AgencyLength);
            var account = new string('2', calculator.AccountLength);
            var digit = calculator.ComputeAccountDigit(agency, account);
            Assert.True(char.IsLetterOrDigit(digit));
            Assert.True(BankAccount.IsValid(calculator.BankCode, agency + "/" + account + "-" + digit));
            var agencyDigit = calculator.ComputeAgencyDigit(agency);
            if (agencyDigit is char found)
            {
                Assert.True(BankAccount.IsValid(calculator.BankCode, agency + "-" + found + "/" + account + "-" + digit));
            }
        }

        public static IEnumerable<object[]> Calculators()
        {
            yield return new object[] { new BancoDoBrasilCheckDigit() };
            yield return new object[] { new BradescoCheckDigit() };
            yield return new object[] { new ItauCheckDigit() };
        }

        [Theory]
        [InlineData("0001", '9')]
        [InlineData("0006", 'X')]
        [InlineData("0014", '0')]
        public void BancoDoBrasil_Agencia_CalculaDv(string agency, char digit) => Assert.Equal(digit, new BancoDoBrasilCheckDigit().ComputeAgencyDigit(agency));

        [Theory]
        [InlineData("00012345", '5')]
        [InlineData("00000006", 'X')]
        [InlineData("12345678", '9')]
        [InlineData("00000010", '8')]
        public void BancoDoBrasil_Conta_CalculaDv(string account, char digit) => Assert.Equal(digit, new BancoDoBrasilCheckDigit().ComputeAccountDigit("0001", account));

        [Fact]
        public void Bradesco_AgenciaEConta_CalculaDv()
        {
            var calculator = new BradescoCheckDigit();
            Assert.Equal('3', calculator.ComputeAgencyDigit("1234"));
            Assert.Equal('5', calculator.ComputeAccountDigit("1234", "0012345"));
            Assert.Equal('P', calculator.ComputeAccountDigit("1234", "0000006"));
        }

        [Fact]
        public void Itau_Conta_CalculaDvSobreAgenciaEConta()
        {
            var calculator = new ItauCheckDigit();
            Assert.Null(calculator.ComputeAgencyDigit("0057"));
            Assert.Equal('7', calculator.ComputeAccountDigit("0057", "12345"));
        }

        private sealed class FixedCheckDigit : IAccountCheckDigitCalculator
        {
            public FixedCheckDigit(string bankCode) => BankCode = bankCode;

            public string BankCode { get; }

            public int AgencyLength => 4;

            public int AccountLength => 6;

            public char? ComputeAgencyDigit(string agency) => '1';

            public char ComputeAccountDigit(string agency, string account) => '1';
        }
    }
}
