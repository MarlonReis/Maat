using System;
using System.IO;
using System.Xml;

namespace MaatLib.Labor.Internal
{
    /// <summary>
    /// Resolve os <c>xs:include</c> e <c>xs:import</c> dos XSD do eSocial (<c>tipos.xsd</c> e <c>xmldsig-core-schema.xsd</c>) a partir dos recursos
    /// embutidos, sem acesso a disco nem a rede.
    /// </summary>
    internal sealed class EmbeddedSchemaResolver : XmlUrlResolver
    {
        internal const string BaseUri = "maat://esocial/";

        internal static readonly EmbeddedSchemaResolver Instance = new EmbeddedSchemaResolver();

        public override object GetEntity(Uri absoluteUri, string? role, Type? ofObjectToReturn) => Open(Path.GetFileName(absoluteUri.AbsolutePath));

        internal static Stream Open(string fileName) =>
            typeof(EmbeddedSchemaResolver).Assembly.GetManifestResourceStream("MaatLib.Labor.Schemas." + fileName)!;
    }
}
