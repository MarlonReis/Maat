using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Xml;
using System.Xml.Schema;
using MaatLib.Labor.Internal;
using MaatLib.Xml;

namespace MaatLib.Labor.ESocial
{
    /// <summary>Validação estrutural do XML de um evento do eSocial contra o XSD oficial do leiaute S-1.3, embutido na biblioteca.</summary>
    /// <remarks>
    /// Implementa a porta <see cref="IXmlSchemaValidator"/> do Core com <c>System.Xml.Schema</c>. Os XSD do evento, o <c>tipos.xsd</c> e o
    /// <c>xmldsig-core-schema.xsd</c> são lidos dos recursos embutidos (sem disco nem rede) e o conjunto compilado é guardado na instância, de forma
    /// thread-safe: crie um validador por evento e reaproveite. O XSD exige o elemento <c>ds:Signature</c>; a verificação criptográfica da assinatura
    /// fica com a porta <see cref="IXmlSignatureVerifier"/> (ver <see cref="ESocialDocumentValidator"/>).
    /// </remarks>
    /// <example>
    /// <code>
    /// var validator = new ESocialSchemaValidator(ESocialEventType.Find("S-2200").Value);
    /// Result&lt;Unit&gt; result = validator.Validate(xml);
    /// </code>
    /// </example>
    public sealed class ESocialSchemaValidator : IXmlSchemaValidator
    {
        private readonly Lazy<XmlSchemaSet> schemas;

        /// <summary>Cria o validador do evento.</summary>
        /// <param name="eventType">Evento do leiaute S-1.3.</param>
        /// <exception cref="ArgumentNullException"><paramref name="eventType"/> é nulo.</exception>
        public ESocialSchemaValidator(ESocialEventType eventType)
        {
            EventType = Guard.NotNull(eventType, nameof(eventType));
            schemas = new Lazy<XmlSchemaSet>(() => Load(eventType.Layout), LazyThreadSafetyMode.ExecutionAndPublication);
        }

        /// <summary>Evento validado.</summary>
        public ESocialEventType EventType { get; }

        /// <summary>Valida o XML contra o XSD do evento.</summary>
        /// <param name="xml">XML completo do evento, com o elemento raiz <c>eSocial</c>.</param>
        /// <returns>
        /// Sucesso; ou falha <see cref="ESocialErrorCodes.Malformed"/> (XML malformado) ou <see cref="ESocialErrorCodes.Schema"/>, com um erro por
        /// violação do XSD, citando linha, coluna e a mensagem do validador.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="xml"/> é nulo.</exception>
        /// <remarks>XSD oficiais do leiaute S-1.3 do eSocial, consolidados até a NT 08/2026.</remarks>
        public Result<Unit> Validate(string xml)
        {
            Guard.NotNull(xml, nameof(xml));
            var errors = new List<Error>();
            // Os avisos também contam: sem eles, um XML de outro namespace passaria sem validação nenhuma.
            var settings = new XmlReaderSettings { ValidationType = ValidationType.Schema, Schemas = schemas.Value, ValidationFlags = XmlSchemaValidationFlags.ReportValidationWarnings };
            settings.ValidationEventHandler += (sender, args) => errors.Add(new Error(
                ESocialErrorCodes.Schema,
                LaborMessages.Format(LaborMessages.SchemaViolation, args.Exception.LineNumber, args.Exception.LinePosition, args.Message)));
            try
            {
                using (var reader = XmlReader.Create(new StringReader(xml), settings))
                {
                    while (reader.Read())
                    {
                    }
                }
            }
            catch (XmlException exception)
            {
                return Result.Failure<Unit>(
                    ESocialErrorCodes.Malformed,
                    LaborMessages.Format(LaborMessages.XmlMalformed, exception.LineNumber, exception.LinePosition, exception.Message));
            }

            return errors.Count == 0 ? Result.Success() : Result.Failure<Unit>(new ErrorCollection(errors));
        }

        private static XmlSchemaSet Load(string layout)
        {
            var set = new XmlSchemaSet { XmlResolver = EmbeddedSchemaResolver.Instance };
            var file = layout + ".xsd";
            using (var reader = XmlReader.Create(EmbeddedSchemaResolver.Open(file), new XmlReaderSettings(), EmbeddedSchemaResolver.BaseUri + file))
            {
                set.Add(null, reader);
            }

            // Sem Compile aqui: o XmlReader compila o conjunto no primeiro uso, sob o lock interno do XmlSchemaSet.
            return set;
        }
    }
}
