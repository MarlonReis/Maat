using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Xml;
using System.Xml.Schema;
using VeritasLib.Internal;

namespace VeritasLib.Xml
{
    /// <summary><see cref="IXmlSchemaValidator"/> baseado em <see cref="XmlSchemaSet"/>, com os XSD lidos de recursos embutidos.</summary>
    /// <remarks>
    /// <para>Os esquemas são carregados e compilados uma única vez, na primeira validação, de forma thread-safe.
    /// Depois disso a instância pode ser compartilhada entre threads.</para>
    /// <para>Por segurança, DTDs são proibidos (padrão do <see cref="XmlReaderSettings"/>), o leitor não processa
    /// <c>schemaLocation</c> e o <see cref="XmlSchemaSet"/> não resolve recursos externos (padrão desde o .NET Framework 4.5.2).
    /// Por isso os XSD devem ser embutidos completos, um recurso por arquivo. Avisos de validação, como elementos sem esquema
    /// conhecido, também são reportados como erro.</para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var validador = new XmlSchemaValidator(typeof(Nfe).Assembly, "Veritas.Fiscal.Schemas.nfe_v4.00.xsd");
    /// Result&lt;Unit&gt; resultado = validador.Validate(xml);
    /// </code>
    /// </example>
    public sealed class XmlSchemaValidator : IXmlSchemaValidator
    {
        private readonly Lazy<XmlSchemaSet> schemas;

        /// <summary>Cria o validador.</summary>
        /// <param name="assembly">Assembly que contém os XSD.</param>
        /// <param name="resourceNames">Nomes completos dos recursos XSD, com ao menos um item.</param>
        /// <exception cref="ArgumentNullException"><paramref name="assembly"/> ou <paramref name="resourceNames"/> é nulo.</exception>
        /// <exception cref="ArgumentException"><paramref name="resourceNames"/> é vazio.</exception>
        public XmlSchemaValidator(Assembly assembly, params string[] resourceNames)
        {
            if (assembly is null)
            {
                throw new ArgumentNullException(nameof(assembly));
            }

            if (resourceNames is null)
            {
                throw new ArgumentNullException(nameof(resourceNames));
            }

            if (resourceNames.Length == 0)
            {
                throw new ArgumentException(CoreMessages.ResourceNamesEmpty, nameof(resourceNames));
            }

            var names = resourceNames.ToArray();
            schemas = new Lazy<XmlSchemaSet>(() => Load(assembly, names), LazyThreadSafetyMode.ExecutionAndPublication);
        }

        /// <summary>Valida o XML contra os esquemas.</summary>
        /// <param name="xml">Conteúdo do documento XML.</param>
        /// <returns>
        /// Um sucesso; ou a falha <see cref="CoreErrorCodes.XmlMalformed"/> quando o XML não pode ser lido,
        /// ou uma falha <see cref="CoreErrorCodes.XmlSchemaViolation"/> para cada violação, com linha e coluna.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="xml"/> é nulo.</exception>
        /// <exception cref="InvalidOperationException">Algum recurso XSD não existe no assembly.</exception>
        public Result<Unit> Validate(string xml)
        {
            if (xml is null)
            {
                throw new ArgumentNullException(nameof(xml));
            }

            var errors = new List<Error>();
            var settings = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema,
                ValidationFlags = XmlSchemaValidationFlags.ProcessIdentityConstraints
                    | XmlSchemaValidationFlags.AllowXmlAttributes
                    | XmlSchemaValidationFlags.ReportValidationWarnings,
                Schemas = Schemas,
            };
            settings.ValidationEventHandler += (sender, args) => errors.Add(new Error(
                CoreErrorCodes.XmlSchemaViolation,
                CoreMessages.Format(CoreMessages.XmlSchemaViolation, args.Exception.LineNumber, args.Exception.LinePosition, args.Message)));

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
                    CoreErrorCodes.XmlMalformed,
                    CoreMessages.Format(CoreMessages.XmlMalformed, exception.LineNumber, exception.LinePosition, exception.Message));
            }

            return errors.Count == 0 ? Result.Success() : Result.Failure<Unit>(new ErrorCollection(errors));
        }

        internal XmlSchemaSet Schemas => schemas.Value;

        private static XmlSchemaSet Load(Assembly assembly, string[] resourceNames)
        {
            var set = new XmlSchemaSet();
            foreach (var name in resourceNames)
            {
                using (var stream = assembly.GetManifestResourceStream(name)
                    ?? throw new InvalidOperationException(CoreMessages.Format(CoreMessages.XmlSchemaResourceNotFound, name)))
                using (var reader = XmlReader.Create(stream, new XmlReaderSettings()))
                {
                    set.Add(null, reader);
                }
            }

            set.Compile();
            return set;
        }
    }
}
