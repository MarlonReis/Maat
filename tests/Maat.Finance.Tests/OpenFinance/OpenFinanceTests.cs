using System;
using System.Collections.Generic;
using System.Linq;
using MaatLib.Finance.OpenFinance;
using Xunit;

namespace MaatLib.Finance.Tests.OpenFinance
{
    public class ConsentRulesTests
    {
        private static readonly DateTime Created = new DateTime(2026, 1, 31, 10, 0, 0);

        [Fact]
        public void IsExpirationValid_Datas_AteDozeMeses()
        {
            Assert.False(ConsentRules.IsExpirationValid(Created, Created));
            Assert.True(ConsentRules.IsExpirationValid(Created, Created.AddSeconds(1)));
            Assert.True(ConsentRules.IsExpirationValid(Created, Created.AddMonths(12)));
            Assert.False(ConsentRules.IsExpirationValid(Created, Created.AddMonths(12).AddSeconds(1)));
        }

        [Theory]
        [InlineData("AWAITING_AUTHORISATION", ConsentStatus.AwaitingAuthorisation)]
        [InlineData("AUTHORISED", ConsentStatus.Authorised)]
        [InlineData("REJECTED", ConsentStatus.Rejected)]
        [InlineData("CONSUMED", ConsentStatus.Consumed)]
        public void ParseStatus_Codigo_DevolveSituacao(string code, ConsentStatus expected) => Assert.Equal(expected, ConsentRules.ParseStatus(code).Value);

        [Fact]
        public void ParseStatus_Inexistente_DevolveErro()
        {
            Assert.Equal(new Error(OpenFinanceErrorCodes.ConsentStatus, "O situação de consentimento REVOKED não existe na tabela oficial."), Assert.Single(ConsentRules.ParseStatus("REVOKED").Errors));
            Assert.True(ConsentRules.ParseStatus(null).IsFailure);
        }

        [Theory]
        [InlineData(ConsentStatus.AwaitingAuthorisation, ConsentStatus.Authorised, true)]
        [InlineData(ConsentStatus.AwaitingAuthorisation, ConsentStatus.Rejected, true)]
        [InlineData(ConsentStatus.AwaitingAuthorisation, ConsentStatus.Consumed, false)]
        [InlineData(ConsentStatus.AwaitingAuthorisation, ConsentStatus.AwaitingAuthorisation, false)]
        [InlineData(ConsentStatus.Authorised, ConsentStatus.Consumed, true)]
        [InlineData(ConsentStatus.Authorised, ConsentStatus.Rejected, true)]
        [InlineData(ConsentStatus.Authorised, ConsentStatus.AwaitingAuthorisation, false)]
        [InlineData(ConsentStatus.Authorised, ConsentStatus.Authorised, false)]
        [InlineData(ConsentStatus.Rejected, ConsentStatus.Authorised, false)]
        [InlineData(ConsentStatus.Consumed, ConsentStatus.Rejected, false)]
        public void CanTransition_Situacoes_SegueMaquina(ConsentStatus from, ConsentStatus to, bool expected) => Assert.Equal(expected, ConsentRules.CanTransition(from, to));

        [Fact]
        public void ValidatePermissions_Lista_ExigeResourcesReadSemRepeticao()
        {
            Assert.Equal(new[] { "ACCOUNTS_READ", "RESOURCES_READ" }, ConsentRules.ValidatePermissions(new[] { "ACCOUNTS_READ", "RESOURCES_READ" }).Value);
            Assert.True(ConsentRules.ValidatePermissions(new[] { "RESOURCES_READ", "EXCHANGES_READ", "LOANS_WARRANTIES_READ" }).IsSuccess);
            var error = new Error(OpenFinanceErrorCodes.ConsentPermissions, "As permissões do consentimento devem ser conhecidas, sem repetição e incluir RESOURCES_READ.");
            Assert.Equal(error, Assert.Single(ConsentRules.ValidatePermissions(new[] { "ACCOUNTS_READ" }).Errors));
            Assert.Equal(error, Assert.Single(ConsentRules.ValidatePermissions(new[] { "RESOURCES_READ", "RESOURCES_READ" }).Errors));
            Assert.Equal(error, Assert.Single(ConsentRules.ValidatePermissions(new[] { "RESOURCES_READ", "accounts_read" }).Errors));
            Assert.Equal(error, Assert.Single(ConsentRules.ValidatePermissions(Array.Empty<string>()).Errors));
            Assert.Equal(error, Assert.Single(ConsentRules.ValidatePermissions(null).Errors));
        }
    }

    public class FapiSecurityTests
    {
        [Theory]
        [InlineData("PS256", true)]
        [InlineData("ps256", false)]
        [InlineData("RS256", false)]
        [InlineData(null, false)]
        public void IsSigningAlgorithmAllowed_Algoritmo_SoPs256(string? algorithm, bool expected) => Assert.Equal(expected, FapiSecurity.IsSigningAlgorithmAllowed(algorithm));

        [Theory]
        [InlineData("TLSv1.2", true)]
        [InlineData("tlsv1.3", true)]
        [InlineData("1.2", true)]
        [InlineData("1.3", true)]
        [InlineData("TLSv1.1", false)]
        [InlineData("1.1", false)]
        [InlineData(null, false)]
        public void IsTlsVersionAllowed_Versao_DozeOuTreze(string? version, bool expected) => Assert.Equal(expected, FapiSecurity.IsTlsVersionAllowed(version));

        [Theory]
        [InlineData("abc", "abc", true)]
        [InlineData("abc", "ABC", false)]
        [InlineData("", "", false)]
        [InlineData(null, null, false)]
        [InlineData("abc", null, false)]
        public void IsCertificateBound_Impressoes_Iguais(string? token, string? certificate, bool expected) => Assert.Equal(expected, FapiSecurity.IsCertificateBound(token, certificate));
    }

    public class PaymentInitiationTests
    {
        private const string Static = "00020126360014br.gov.bcb.pix0114+5511912345678520400005303986540510.505802BR5912Loja Exemplo6009SAO PAULO62130509PEDIDO12363044DE3";

        private const string Dynamic = "00020101021226520014br.gov.bcb.pix2530pix.example.com/qr/v2/9d36b84f5204000053039865802BR5912Loja Exemplo6009SAO PAULO62070503***6304DE6D";

        public static IEnumerable<object?[]> Cases()
        {
            yield return new object?[] { new PaymentInitiation(LocalInstrument.Manual), new string[0] };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.Manual, proxy: "a@b.com"), new[] { OpenFinanceErrorCodes.PaymentProxy } };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.Manual, qrCode: Static), new[] { OpenFinanceErrorCodes.PaymentQrCode } };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.Dict, proxy: "a@b.com"), new string[0] };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.Dict), new[] { OpenFinanceErrorCodes.PaymentProxy } };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.Dict, proxy: "invalida"), new[] { OpenFinanceErrorCodes.PaymentProxy } };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.ReceiverInitiated, proxy: "a@b.com", qrCode: Static), new[] { OpenFinanceErrorCodes.PaymentQrCode } };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.StaticQrCode, proxy: "+5511912345678", qrCode: Static), new string[0] };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.StaticQrCode, proxy: "a@b.com", qrCode: Static), new[] { OpenFinanceErrorCodes.PaymentQrCode } };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.StaticQrCode, proxy: "+5511912345678"), new[] { OpenFinanceErrorCodes.PaymentQrCode } };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.StaticQrCode, proxy: "+5511912345678", qrCode: Dynamic), new[] { OpenFinanceErrorCodes.PaymentQrCode } };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.StaticQrCode, proxy: "x", qrCode: Static), new[] { OpenFinanceErrorCodes.PaymentProxy, OpenFinanceErrorCodes.PaymentQrCode } };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.DynamicQrCode, proxy: "a@b.com", qrCode: Dynamic), new string[0] };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.DynamicQrCode, proxy: "a@b.com", qrCode: Static), new[] { OpenFinanceErrorCodes.PaymentQrCode } };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.DynamicQrCode, proxy: "a@b.com", qrCode: "invalido"), new[] { OpenFinanceErrorCodes.PaymentQrCode } };
            yield return new object?[] { new PaymentInitiation((LocalInstrument)(-1)), new[] { OpenFinanceErrorCodes.PaymentInstrument } };
            yield return new object?[] { new PaymentInitiation((LocalInstrument)5, proxy: "a@b.com"), new[] { OpenFinanceErrorCodes.PaymentInstrument } };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.Dict, proxy: "a@b.com", withoutRedirect: true), new[] { OpenFinanceErrorCodes.PaymentEnrollment } };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.Dict, proxy: "a@b.com", enrollmentId: "", withoutRedirect: true), new[] { OpenFinanceErrorCodes.PaymentEnrollment } };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.Dict, proxy: "a@b.com", enrollmentId: "urn:enrollment:1", withoutRedirect: true), new string[0] };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.Dict, proxy: "a@b.com", automatic: true), new[] { OpenFinanceErrorCodes.PaymentRecurring } };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.Dict, proxy: "a@b.com", recurringConsentId: "", automatic: true), new[] { OpenFinanceErrorCodes.PaymentRecurring } };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.Dict, proxy: "a@b.com", recurringConsentId: "urn:rec:1", automatic: true), new string[0] };
            yield return new object?[] { new PaymentInitiation(LocalInstrument.Dict, enrollmentId: "e", recurringConsentId: "r"), new[] { OpenFinanceErrorCodes.PaymentProxy } };
        }

        [Theory]
        [MemberData(nameof(Cases))]
        public void Validate_Pedido_DevolveCodigosEsperados(PaymentInitiation payment, string[] codes)
        {
            var result = payment.Validate();
            Assert.Equal(codes, result.Match(_ => new string[0], errors => errors.Select(error => error.Code).ToArray()));
            if (codes.Length == 0)
            {
                Assert.Same(payment, result.Value);
            }
        }

        [Fact]
        public void Validate_TodosOsErros_MensagensEmPortugues()
        {
            var errors = new PaymentInitiation(LocalInstrument.Manual, "a@b.com", Static, null, null, true, true).Validate().Errors;
            Assert.Equal("A chave Pix do recebedor deve ser válida, e não pode ser informada na iniciação manual (MANU).", errors[0].Message);
            Assert.Equal("O QR Code deve ser informado e válido em QRES e QRDN, do mesmo tipo e com a mesma chave, e não pode ser informado nas demais formas.", errors[1].Message);
            Assert.Equal("A jornada sem redirecionamento exige o vínculo de dispositivo (enrollmentId).", errors[2].Message);
            Assert.Equal("O Pix Automático exige o consentimento recorrente (recurringConsentId).", errors[3].Message);
            Assert.Equal("A forma de iniciação do pagamento não existe.", new PaymentInitiation((LocalInstrument)9).Validate().Errors[0].Message);
            var payment = new PaymentInitiation(LocalInstrument.Dict, "p", "q", "e", "r", true, true);
            Assert.Equal(LocalInstrument.Dict, payment.Instrument);
            Assert.Equal("p", payment.Proxy);
            Assert.Equal("q", payment.QrCode);
            Assert.Equal("e", payment.EnrollmentId);
            Assert.Equal("r", payment.RecurringConsentId);
            Assert.True(payment.WithoutRedirect);
            Assert.True(payment.Automatic);
        }
    }
}
