using System;
using VeritasLib.Xml;
using Xunit;

namespace VeritasLib.Tests.Xml
{
    public sealed class XmlSchemaValidatorTests
    {
        private const string Schema = "VeritasLib.Tests.Resources.pessoa.xsd";

        private static readonly XmlSchemaValidator Validator = new XmlSchemaValidator(typeof(XmlSchemaValidatorTests).Assembly, Schema);

        [Fact]
        public void Validate_XmlValido_Sucesso() =>
            Assert.True(Validator.Validate("<pessoa xmlns=\"urn:veritas:teste\"><nome>Ana</nome><idade>30</idade></pessoa>").IsSuccess);

        [Fact]
        public void Validate_ViolacoesDeEsquema_UmErroPorViolacaoComLinhaEColuna()
        {
            var result = Validator.Validate("<pessoa xmlns=\"urn:veritas:teste\">\n<nome>Ana</nome>\n<idade>abc</idade>\n<altura>x</altura>\n</pessoa>");
            Support.AssertFailure(result, "VER.XML.SCHEMA_VIOLATION", "VER.XML.SCHEMA_VIOLATION");
            Assert.StartsWith("Linha 3, coluna 13: ", result.Errors[0].Message, StringComparison.Ordinal);
            Assert.StartsWith("Linha 4, coluna 12: ", result.Errors[1].Message, StringComparison.Ordinal);
            Assert.True(result.Errors[0].Message.Length > "Linha 3, coluna 13: ".Length);
        }

        [Fact]
        public void Validate_AtributoXmlLang_Aceito() =>
            Assert.True(Validator.Validate("<pessoa xml:lang=\"pt\" xmlns=\"urn:veritas:teste\"><nome>Ana</nome><idade>30</idade></pessoa>").IsSuccess);

        [Fact]
        public void Validate_RestricaoDeUnicidade_Verificada()
        {
            var xml = "<pessoa xmlns=\"urn:veritas:teste\"><nome>Ana</nome><idade>30</idade><telefone>1</telefone><telefone>1</telefone></pessoa>";
            Support.AssertFailure(Validator.Validate(xml), "VER.XML.SCHEMA_VIOLATION");
        }

        [Fact]
        public void Schemas_PrimeiroAcesso_CompiladosUmaVez()
        {
            var validator = new XmlSchemaValidator(typeof(XmlSchemaValidatorTests).Assembly, Schema);
            Assert.True(validator.Schemas.IsCompiled);
            Assert.Same(validator.Schemas, validator.Schemas);
        }

        [Fact]
        public void Validate_NamespaceDesconhecido_FalhaPorAviso()
        {
            var result = Validator.Validate("<pessoa xmlns=\"urn:outro\"><nome>Ana</nome></pessoa>");
            Assert.Equal("VER.XML.SCHEMA_VIOLATION", result.Errors[0].Code);
        }

        [Fact]
        public void Validate_XmlMalformado_FalhaComPosicao()
        {
            var error = Support.SingleError(Validator.Validate("<pessoa xmlns=\"urn:veritas:teste\">\n<nome>Ana</nome>"));
            Assert.Equal("VER.XML.MALFORMED", error.Code);
            Assert.StartsWith("XML malformado na linha 2, coluna 17: ", error.Message, StringComparison.Ordinal);
        }

        [Fact]
        public void Validate_Dtd_RecusadoComoMalformado()
        {
            var error = Support.SingleError(Validator.Validate("<!DOCTYPE pessoa [<!ENTITY x \"y\">]><pessoa xmlns=\"urn:veritas:teste\"/>"));
            Assert.Equal("VER.XML.MALFORMED", error.Code);
        }

        [Fact]
        public void Validate_XsdAusente_LancaInvalidOperationException() =>
            Support.ThrowsInvalidOperation(
                "O esquema XSD embutido nao.xsd não foi encontrado.",
                () => new XmlSchemaValidator(typeof(XmlSchemaValidatorTests).Assembly, Schema, "nao.xsd").Validate("<a/>"));

        [Fact]
        public void Validate_XmlNulo_LancaArgumentNullException() => Support.ThrowsNull("xml", () => Validator.Validate(null!));

        [Fact]
        public void Construtor_ArgumentosInvalidos_LancaExcecao()
        {
            Support.ThrowsNull("assembly", () => new XmlSchemaValidator(null!, Schema));
            Support.ThrowsNull("resourceNames", () => new XmlSchemaValidator(typeof(XmlSchemaValidatorTests).Assembly, null!));
            Support.ThrowsArgument("resourceNames", "Informe ao menos um recurso.", () => new XmlSchemaValidator(typeof(XmlSchemaValidatorTests).Assembly));
        }

        [Fact]
        public void Construtor_ArrayAlterado_NaoAfetaValidador()
        {
            var names = new[] { Schema };
            var validator = new XmlSchemaValidator(typeof(XmlSchemaValidatorTests).Assembly, names);
            names[0] = "nao.xsd";
            Assert.True(validator.Validate("<pessoa xmlns=\"urn:veritas:teste\"><nome>Ana</nome><idade>30</idade></pessoa>").IsSuccess);
        }
    }
}
