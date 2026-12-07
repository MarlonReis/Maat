using System;
using System.Collections.Concurrent;
using System.IO;
using System.Xml;
using MaatLib.Labor.Internal;
using MaatLib.Xml;

namespace MaatLib.Labor.ESocial
{
    /// <summary>Validação completa do XML de um evento do eSocial: identifica o evento pelo namespace, confere o XSD e verifica a assinatura XMLDSig.</summary>
    /// <remarks>
    /// Leiaute S-1.3: o elemento raiz <c>eSocial</c> traz o namespace do evento (<see cref="ESocialEventType.Namespace"/>) e a assinatura
    /// <c>ds:Signature</c>. A verificação criptográfica é a porta <see cref="IXmlSignatureVerifier"/> do Core, porque <c>System.Security.Cryptography.Xml</c>
    /// é pacote externo; o ERP fornece a implementação. Os validadores de XSD de cada evento são criados uma vez e reaproveitados (thread-safe).
    /// </remarks>
    /// <example>
    /// <code>
    /// var validator = new ESocialDocumentValidator(signatureVerifier);
    /// Result&lt;ESocialEventType&gt; result = validator.Validate(xml);
    /// </code>
    /// </example>
    public sealed class ESocialDocumentValidator
    {
        private const string NamespacePrefix = "http://www.esocial.gov.br/schema/evt/";

        private readonly IXmlSignatureVerifier verifier;
        private readonly ConcurrentDictionary<string, ESocialSchemaValidator> validators = new ConcurrentDictionary<string, ESocialSchemaValidator>(StringComparer.Ordinal);

        /// <summary>Cria o validador.</summary>
        /// <param name="verifier">Verificador da assinatura XMLDSig.</param>
        /// <exception cref="ArgumentNullException"><paramref name="verifier"/> é nulo.</exception>
        public ESocialDocumentValidator(IXmlSignatureVerifier verifier) => this.verifier = Guard.NotNull(verifier, nameof(verifier));

        /// <summary>Identifica o evento pelo namespace do elemento raiz.</summary>
        /// <param name="xml">XML do evento.</param>
        /// <returns>Sucesso com o evento; falha <see cref="ESocialErrorCodes.Malformed"/> ou <see cref="ESocialErrorCodes.EventType"/> (namespace que não é de um evento do S-1.3).</returns>
        /// <exception cref="ArgumentNullException"><paramref name="xml"/> é nulo.</exception>
        public static Result<ESocialEventType> Identify(string xml)
        {
            Guard.NotNull(xml, nameof(xml));
            string space;
            try
            {
                using (var reader = XmlReader.Create(new StringReader(xml)))
                {
                    reader.MoveToContent();
                    space = reader.NamespaceURI;
                }
            }
            catch (XmlException exception)
            {
                return Result.Failure<ESocialEventType>(
                    ESocialErrorCodes.Malformed,
                    LaborMessages.Format(LaborMessages.XmlMalformed, exception.LineNumber, exception.LinePosition, exception.Message));
            }

            var suffix = "/" + ESocialEventType.LayoutVersion;
            return space.StartsWith(NamespacePrefix, StringComparison.Ordinal) && space.EndsWith(suffix, StringComparison.Ordinal)
                ? ESocialEventType.Find(space.Substring(NamespacePrefix.Length, space.Length - NamespacePrefix.Length - suffix.Length))
                : Fail.NotFound<ESocialEventType>(ESocialErrorCodes.EventType, "namespace de evento do eSocial", space);
        }

        /// <summary>Identifica o evento, valida o XSD e, se o XSD passar, verifica a assinatura.</summary>
        /// <param name="xml">XML do evento.</param>
        /// <returns>
        /// Sucesso com o evento; ou falha com os erros de <see cref="Identify"/>, de <see cref="ESocialSchemaValidator.Validate"/> ou
        /// <see cref="ESocialErrorCodes.Signature"/> com a mensagem do verificador.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="xml"/> é nulo.</exception>
        public Result<ESocialEventType> Validate(string xml) => Identify(xml).Bind(type => Validate(type, xml));

        // Método próprio, e não lambda dentro da lambda, para o compilador não guardar o delegate em cache (ramo que nunca se repete).
        private Result<ESocialEventType> Validate(ESocialEventType type, string xml) =>
            validators.GetOrAdd(type.Code, _ => new ESocialSchemaValidator(type)).Validate(xml)
                .Bind(_ => Signature(xml))
                .Map(_ => type);

        private Result<Unit> Signature(string xml) =>
            verifier.Verify(xml).MapErrors(errors => new ErrorCollection(new Error(ESocialErrorCodes.Signature, LaborMessages.Format(LaborMessages.SignatureInvalid, errors[0].Message))));
    }
}
