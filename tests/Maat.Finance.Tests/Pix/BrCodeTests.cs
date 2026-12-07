using System.Linq;
using MaatLib.Algorithms;
using MaatLib.Finance.Pix;
using Xunit;

namespace MaatLib.Finance.Tests.Pix
{
    public class BrCodeTests
    {
        /// <summary>Exemplo do Manual de Padrões para Iniciação do Pix (Banco Central).</summary>
        private const string ManualExample = "00020126580014br.gov.bcb.pix0136123e4567-e12b-12d1-a456-4266554400005204000053039865802BR5913Fulano de Tal6008BRASILIA62070503***63041D3D";

        private const string Static = "00020126360014br.gov.bcb.pix0114+5511912345678520400005303986540510.505802BR5912Loja Exemplo6009SAO PAULO62130509PEDIDO12363044DE3";

        private const string Dynamic = "00020101021226520014br.gov.bcb.pix2530pix.example.com/qr/v2/9d36b84f5204000053039865802BR5912Loja Exemplo6009SAO PAULO62070503***6304DE6D";

        [Fact]
        public void Parse_ExemploDoManual_LeOsCampos()
        {
            var code = BrCode.Parse(ManualExample).Value;
            Assert.Equal(ManualExample, code.Payload);
            Assert.Equal("123e4567-e12b-12d1-a456-426655440000", code.Key);
            Assert.Null(code.Location);
            Assert.False(code.IsDynamic);
            Assert.Null(code.Description);
            Assert.Null(code.Amount);
            Assert.Equal("Fulano de Tal", code.MerchantName);
            Assert.Equal("BRASILIA", code.MerchantCity);
            Assert.Equal("***", code.TxId);
            Assert.True(BrCode.IsValid(ManualExample));
            Assert.True(BrCode.IsValid(ManualExample.Replace("1D3D", "1d3d")));
        }

        [Fact]
        public void Parse_EstaticoComValor_LeValorETxid()
        {
            var code = BrCode.Parse(Static).Value;
            Assert.Equal("+5511912345678", code.Key);
            Assert.Equal(10.50m, code.Amount);
            Assert.Equal("PEDIDO123", code.TxId);
        }

        [Fact]
        public void Parse_Dinamico_LeUrl()
        {
            var code = BrCode.Parse(Dynamic).Value;
            Assert.True(code.IsDynamic);
            Assert.Equal("pix.example.com/qr/v2/9d36b84f", code.Location);
            Assert.Null(code.Key);
        }

        [Fact]
        public void CreateStatic_Dados_GeraPayloadDoExemplo()
        {
            Assert.Equal(Static, BrCode.CreateStatic("+5511912345678", "Loja Exemplo", "SAO PAULO", 10.5m, "PEDIDO123").Value.Payload);
            var generated = BrCode.CreateStatic("123e4567-e12b-12d1-a456-426655440000", "Fulano de Tal", "BRASILIA").Value;
            Assert.Equal(ManualExample, generated.Payload);
            var described = BrCode.CreateStatic("a@b.com", "Loja", "RIO", description: "Mensalidade").Value;
            Assert.Equal("Mensalidade", described.Description);
            Assert.Equal(BrCode.NoTxId, described.TxId);
            Assert.Equal(PixErrorCodes.BrCodeField, BrCode.CreateStatic("a@b.com", new string('x', 26), "RIO").Errors[0].Code);
            Assert.Equal(PixErrorCodes.BrCodeKey, BrCode.CreateStatic("chave", "Loja", "RIO").Errors[0].Code);
            Check.ThrowsNull("key", () => BrCode.CreateStatic(null!, "a", "b"));
            Check.ThrowsNull("merchantName", () => BrCode.CreateStatic("a@b.com", null!, "b"));
            Check.ThrowsNull("merchantCity", () => BrCode.CreateStatic("a@b.com", "a", null!));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("6304")]
        [InlineData("00020163041D3E")]
        public void Parse_SemCrcValido_DevolveErroDeCrc(string? payload)
        {
            Assert.Equal(new Error(PixErrorCodes.BrCodeCrc, "O BR Code não termina com o campo 63 ou o CRC16 não confere."), Assert.Single(BrCode.Parse(payload).Errors));
        }

        [Fact]
        public void Parse_CrcDeOitoCaracteres_ConfereFimDoPayload()
        {
            Assert.True(BrCode.Parse(WithCrc(string.Empty)).IsFailure);
            Assert.Equal(PixErrorCodes.BrCodeFormat, BrCode.Parse(WithCrc(string.Empty)).Errors[0].Code);
            Assert.Equal(PixErrorCodes.BrCodeCrc, BrCode.Parse(ManualExample.Replace("6304", "6305")).Errors[0].Code);
            Assert.Equal(PixErrorCodes.BrCodeCrc, BrCode.Parse("X" + ManualExample).Errors[0].Code);
        }

        [Theory]
        [InlineData("000202")]
        [InlineData("010201")]
        [InlineData("0002")]
        [InlineData("00030")]
        [InlineData("000A01")]
        [InlineData("0002010A")]
        public void Parse_TlvMalformado_DevolveErroDeFormato(string body)
        {
            Assert.Equal(new Error(PixErrorCodes.BrCodeFormat, "O BR Code tem campos TLV malformados ou não começa com 000201."), Assert.Single(BrCode.Parse(WithCrc(body)).Errors));
        }

        [Theory]
        [InlineData("25", false)]
        [InlineData("26", true)]
        [InlineData("51", true)]
        [InlineData("52", false)]
        public void Parse_ContaNosIds26a51_SoAceitaNaFaixa(string id, bool valid)
        {
            var result = BrCode.Parse(Payload(Field(id, Field("00", "br.gov.bcb.pix") + Field("01", "a@b.com"))));
            Assert.Equal(valid, result.IsSuccess);
            Assert.Equal(valid ? 0 : 1, result.IsSuccess ? 0 : result.Errors.Count(error => error.Code == PixErrorCodes.BrCodeGui));
        }

        [Fact]
        public void Parse_ContaComOutroGui_DevolveErroDeGui()
        {
            Assert.Equal(new Error(PixErrorCodes.BrCodeGui, "O BR Code não tem conta com o identificador br.gov.bcb.pix."), Assert.Single(BrCode.Parse(Payload(Field("26", Field("00", "br.gov.bcb.xxx") + Field("01", "a@b.com")))).Errors));
            Assert.Equal(PixErrorCodes.BrCodeGui, BrCode.Parse(Payload(Field("26", "xx"))).Errors[0].Code);
            Assert.True(BrCode.Parse(Payload(Field("26", Field("00", "BR.GOV.BCB.PIX") + Field("01", "a@b.com")))).IsSuccess);
            Assert.True(BrCode.Parse(Payload(Field("27", Field("00", "outro") + Field("01", "x")) + Field("26", Field("00", "br.gov.bcb.pix") + Field("01", "a@b.com")))).IsSuccess);
        }

        [Fact]
        public void Parse_SemChaveOuComChaveInvalida_DevolveErroDeChave()
        {
            var error = new Error(PixErrorCodes.BrCodeKey, "O BR Code não tem chave Pix válida nem URL de cobrança.");
            Assert.Equal(error, Assert.Single(BrCode.Parse(Payload(Field("26", Field("00", "br.gov.bcb.pix")))).Errors));
            Assert.Equal(error, Assert.Single(BrCode.Parse(Payload(Field("26", Field("00", "br.gov.bcb.pix") + Field("01", "invalida")))).Errors));
            Assert.True(BrCode.Parse(Payload(Field("26", Field("00", "br.gov.bcb.pix") + Field("01", "a@b.com") + Field("25", "x.com/y")))).IsSuccess);
        }

        [Theory]
        [InlineData("52", null)]
        [InlineData("53", "840")]
        [InlineData("53", null)]
        [InlineData("54", "0.00")]
        [InlineData("54", "abc")]
        [InlineData("54", "-1")]
        [InlineData("58", "US")]
        [InlineData("58", null)]
        [InlineData("59", null)]
        [InlineData("59", "12345678901234567890123456")]
        [InlineData("60", null)]
        [InlineData("60", "1234567890123456")]
        [InlineData("62", null)]
        [InlineData("62", "0503**")]
        [InlineData("62", "0703***")]
        [InlineData("62", "05")]
        [InlineData("62", "0526ABCDEFGHIJKLMNOPQRSTUVWXYZ")]
        public void Parse_CampoInvalido_DevolveIdNaMensagem(string id, string? value)
        {
            var payload = Payload(Account, overrides: (id, value));
            Assert.Equal(new Error(PixErrorCodes.BrCodeField, "O campo " + id + " do BR Code está ausente ou inválido."), Assert.Single(BrCode.Parse(payload).Errors));
        }

        [Theory]
        [InlineData("59", "1234567890123456789012345")]
        [InlineData("60", "123456789012345")]
        [InlineData("62", "0525ABCDEFGHIJKLMNOPQRSTUVWXY")]
        [InlineData("54", "0.01")]
        [InlineData("54", "1234567890.12")]
        public void Parse_CampoNoLimite_Aceita(string id, string value) => Assert.True(BrCode.Parse(Payload(Account, overrides: (id, value))).IsSuccess);

        private static string Account => Field("26", Field("00", "br.gov.bcb.pix") + Field("01", "a@b.com"));

        private static string Field(string id, string value) => id + value.Length.ToString("00", System.Globalization.CultureInfo.InvariantCulture) + value;

        private static string WithCrc(string body) => body + "6304" + Crc16Ccitt.ComputeHex(body + "6304");

        private static string Payload(string account, (string Id, string? Value)? overrides = null)
        {
            var fields = new[] { ("00", "01"), ("26", (string?)null), ("52", "0000"), ("53", "986"), ("54", (string?)null), ("58", "BR"), ("59", "Loja"), ("60", "RIO"), ("62", "0503***") }
                .Select(pair => overrides.HasValue && overrides.Value.Id == pair.Item1 ? (pair.Item1, overrides.Value.Value) : pair);
            var body = string.Concat(fields.Select(pair => pair.Item1 == "26" ? account : pair.Item2 is null ? string.Empty : Field(pair.Item1, pair.Item2)));
            return WithCrc(body);
        }
    }
}
