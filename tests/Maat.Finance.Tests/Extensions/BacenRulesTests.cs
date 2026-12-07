using Xunit;

namespace MaatLib.Finance.Tests.Extensions
{
    public class BacenRulesTests
    {
        [Fact]
        public void Compe_Codigo_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("341", b => b.Compe());
            Check.Valid<string?>(null, b => b.Compe());
            Check.Overloads<string?>("999", BankErrorCodes.Compe, "O campo Value deve ser um código COMPE de instituição existente.", (b, m, c) => b.Compe(m, c), (b, m, c) => b.Compe(m, c));
        }

        [Fact]
        public void Ispb_Codigo_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("60701190", b => b.Ispb());
            Check.Valid<string?>(null, b => b.Ispb());
            Check.Overloads<string?>("6070119", BankErrorCodes.Ispb, "O campo Value deve ser um ISPB com 8 dígitos.", (b, m, c) => b.Ispb(m, c), (b, m, c) => b.Ispb(m, c));
        }

        [Fact]
        public void BankAccount_AgenciaEConta_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("0001-9/00012345-5", b => b.BankAccount(x => x.Other), "001");
            Check.Valid<string?>(null, b => b.BankAccount(x => x.Other), "001");
            Check.InvalidWithOther<string?>("0001-9/00012345-5", b => b.BankAccount(x => x.Other), BankErrorCodes.Account, null);
            Check.Overloads<string?>(
                "0001-9/00012345-6",
                BankErrorCodes.Account,
                "O campo Value deve ser agência e conta válidas para o banco 001.",
                (b, m, c) => b.BankAccount(x => x.Other, m, c),
                (b, m, c) => b.BankAccount(x => x.Other, m, c),
                "001");
            Check.ThrowsNull("bankCode", () => Maat.For(new Box<string?>(null)).Field(x => x.Value).BankAccount(null!));
            Check.ThrowsNull("bankCode", () => Maat.For(new Box<string?>(null)).Field(x => x.Value).BankAccount(null!, _ => "m"));
        }

        [Fact]
        public void AccountType_Codigo_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("SVGS", b => b.AccountType());
            Check.Valid<string?>(null, b => b.AccountType());
            Check.Overloads<string?>("POUP", BankErrorCodes.AccountType, "O campo Value deve ser um tipo de conta: CACC, SVGS, TRAN ou SLRY.", (b, m, c) => b.AccountType(m, c), (b, m, c) => b.AccountType(m, c));
        }

        [Fact]
        public void ReferenceIndex_Indicador_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("ipca", b => b.ReferenceIndex());
            Check.Valid<string?>(null, b => b.ReferenceIndex());
            Check.Overloads<string?>("IGPM", BankErrorCodes.ReferenceIndex, "O campo Value deve ser um indicador de referência: SELIC, CDI, TR, IPCA ou PTAX.", (b, m, c) => b.ReferenceIndex(m, c), (b, m, c) => b.ReferenceIndex(m, c));
        }

        [Fact]
        public void FxPurpose_Codigo_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("12005", b => b.FxPurpose());
            Check.Valid<string?>(null, b => b.FxPurpose());
            Check.Overloads<string?>("99999", BankErrorCodes.FxPurpose, "O campo Value deve ser um código de finalidade de câmbio existente.", (b, m, c) => b.FxPurpose(m, c), (b, m, c) => b.FxPurpose(m, c));
        }

        [Fact]
        public void InformalExchangeLimit_Valor_ValidaCodigoMensagemECampo()
        {
            Check.Valid(500m, b => b.InformalExchangeLimit());
            Check.Invalid(0m, b => b.InformalExchangeLimit(), BankErrorCodes.InformalExchange);
            Check.Overloads(500.01m, BankErrorCodes.InformalExchange, "O campo Value deve ser positivo e de até US$ 500 na troca de moeda entre pessoas físicas.", (b, m, c) => b.InformalExchangeLimit(m, c), (b, m, c) => b.InformalExchangeLimit(m, c));
        }

        [Fact]
        public void CashDeclared_Valor_ValidaCodigoMensagemECampo()
        {
            Check.Valid(10000m, b => b.CashDeclared(_ => false));
            Check.Valid(10000.01m, b => b.CashDeclared(_ => true));
            Check.Overloads(
                10000.01m,
                BankErrorCodes.CashDeclaration,
                "O campo Value passa de US$ 10.000 e exige a declaração de porte de valores.",
                (b, m, c) => b.CashDeclared(_ => false, m, c),
                (b, m, c) => b.CashDeclared(_ => false, m, c));
            Check.ThrowsNull("declared", () => Maat.For(new Box<decimal>(1m)).Field(x => x.Value).CashDeclared(null!));
            Check.ThrowsNull("declared", () => Maat.For(new Box<decimal>(1m)).Field(x => x.Value).CashDeclared(null!, _ => "m"));
        }
    }
}
