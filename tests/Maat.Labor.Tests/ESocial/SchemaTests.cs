using System.Linq;
using MaatLib.Labor.ESocial;
using Xunit;

namespace MaatLib.Labor.Tests.ESocial
{
    public sealed class SchemaTests
    {
        private const string Closing = "evtFechaEvPer";

        public static TheoryData<string> Layouts()
        {
            var data = new TheoryData<string>();
            foreach (var type in ESocialEventType.All)
            {
                data.Add(type.Layout);
            }

            return data;
        }

        private static ESocialEventType Type(string code) => ESocialEventType.Find(code).Value;

        [Theory]
        [MemberData(nameof(Layouts))]
        public void Validate_AmostraMinimaDoEvento_Aceita(string layout)
        {
            var validator = new ESocialSchemaValidator(ESocialEventType.Find(layout).Value);

            var result = validator.Validate(Samples.Xml(layout));

            Assert.True(result.IsSuccess, result.IsSuccess ? string.Empty : string.Join(" | ", result.Errors.Select(e => e.Message)));
            Assert.Equal(layout, validator.EventType.Layout);
        }

        [Fact]
        public void Validate_ValorForaDoDominio_FalhaComLinhaEColuna()
        {
            var xml = Samples.Xml(Closing).Replace("<indApuracao>1</indApuracao>", "<indApuracao>7</indApuracao>");

            var error = Assert.Single(new ESocialSchemaValidator(Type("S-1299")).Validate(xml).Errors);

            Assert.Equal(ESocialErrorCodes.Schema, error.Code);
            Assert.StartsWith("Linha 5, coluna ", error.Message);
            Assert.Contains("indApuracao", error.Message);
        }

        [Fact]
        public void Validate_VariosCamposInvalidos_ReuneOsErros()
        {
            var xml = Samples.Xml(Closing).Replace("<indApuracao>1</indApuracao>", "<indApuracao>7</indApuracao>").Replace("<tpAmb>1</tpAmb>", "<tpAmb>3</tpAmb>");

            Assert.Equal(2, new ESocialSchemaValidator(Type("S-1299")).Validate(xml).Errors.Count);
        }

        [Fact]
        public void Validate_EventoDeOutroLeiaute_Falha() =>
            Assert.Equal(ESocialErrorCodes.Schema, new ESocialSchemaValidator(Type("S-2200")).Validate(Samples.Xml(Closing)).Errors[0].Code);

        [Fact]
        public void Validate_XmlMalformado_FalhaComMalformado()
        {
            var error = Assert.Single(new ESocialSchemaValidator(Type("S-1299")).Validate("<eSocial>\n<a></b></eSocial>").Errors);

            Assert.Equal(ESocialErrorCodes.Malformed, error.Code);
            Assert.StartsWith("XML malformado na linha 2, coluna ", error.Message);
        }

        [Fact]
        public void Validate_Nulos_Lanca()
        {
            Check.ThrowsNull("eventType", () => new ESocialSchemaValidator(null!));
            Check.ThrowsNull("xml", () => new ESocialSchemaValidator(Type("S-1299")).Validate(null!));
        }

        [Fact]
        public void Identify_Amostra_DevolveOEvento()
        {
            Assert.Equal("S-1299", ESocialDocumentValidator.Identify(Samples.Xml(Closing)).Value.Code);
            Assert.Equal("S-2200", ESocialDocumentValidator.Identify(Samples.Xml("evtAdmissao")).Value.Code);
        }

        [Theory]
        [InlineData("http://x")]
        [InlineData("http://www.esocial.gov.br/schema/evt/evtAdmissao/v_S_01_02_00")]
        [InlineData("http://www.esocial.gov.br/schema/xxx/evtAdmissao/v_S_01_03_00")]
        public void Identify_NamespaceDesconhecido_Falha(string space) =>
            Assert.Equal(
                new Error(ESocialErrorCodes.EventType, "O namespace de evento do eSocial " + space + " não existe na tabela oficial."),
                Assert.Single(ESocialDocumentValidator.Identify("<eSocial xmlns=\"" + space + "\"/>").Errors));

        [Fact]
        public void Identify_SemNamespace_Falha() =>
            Assert.Equal("O namespace de evento do eSocial  não existe na tabela oficial.", Assert.Single(ESocialDocumentValidator.Identify("<eSocial/>").Errors).Message);

        [Fact]
        public void Identify_LeiauteDesconhecido_Falha() =>
            Assert.Equal(
                new Error(ESocialErrorCodes.EventType, "O evento do eSocial evtFoo não existe na tabela oficial."),
                Assert.Single(ESocialDocumentValidator.Identify("<eSocial xmlns=\"http://www.esocial.gov.br/schema/evt/evtFoo/v_S_01_03_00\"/>").Errors));

        [Fact]
        public void Identify_XmlMalformado_Falha()
        {
            Assert.Equal(ESocialErrorCodes.Malformed, Assert.Single(ESocialDocumentValidator.Identify("<eSocial").Errors).Code);
            Check.ThrowsNull("xml", () => ESocialDocumentValidator.Identify(null!));
        }

        [Fact]
        public void Validate_AssinaturaValida_DevolveOEvento()
        {
            var verifier = new FakeSignatureVerifier(true);
            var validator = new ESocialDocumentValidator(verifier);

            Assert.Equal("S-1299", validator.Validate(Samples.Xml(Closing)).Value.Code);
            Assert.Equal("S-2200", validator.Validate(Samples.Xml("evtAdmissao")).Value.Code);
            Assert.Equal("S-1299", validator.Validate(Samples.Xml(Closing)).Value.Code);
            Assert.Equal(3, verifier.Calls);
        }

        [Fact]
        public void Validate_AssinaturaInvalida_FalhaComAssinatura() =>
            Assert.Equal(
                new Error(ESocialErrorCodes.Signature, "A assinatura XMLDSig do evento é inválida: certificado revogado"),
                Assert.Single(new ESocialDocumentValidator(new FakeSignatureVerifier(false)).Validate(Samples.Xml(Closing)).Errors));

        [Fact]
        public void Validate_SchemaInvalido_NaoConfereAAssinatura()
        {
            var verifier = new FakeSignatureVerifier(true);
            var xml = Samples.Xml(Closing).Replace("<tpAmb>1</tpAmb>", "<tpAmb>3</tpAmb>");

            Assert.Equal(ESocialErrorCodes.Schema, Assert.Single(new ESocialDocumentValidator(verifier).Validate(xml).Errors).Code);
            Assert.Equal(0, verifier.Calls);
        }

        [Fact]
        public void Validate_NamespaceDesconhecido_NaoConfereAAssinatura()
        {
            var verifier = new FakeSignatureVerifier(true);

            Assert.Equal(ESocialErrorCodes.EventType, Assert.Single(new ESocialDocumentValidator(verifier).Validate("<eSocial/>").Errors).Code);
            Assert.Equal(0, verifier.Calls);
        }

        [Fact]
        public void Constructor_VerificadorNulo_Lanca() => Check.ThrowsNull("verifier", () => new ESocialDocumentValidator(null!));
    }
}
