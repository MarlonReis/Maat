namespace VeritasLib.Xml
{
    /// <summary>Valida documentos XML contra esquemas XSD, como os leiautes de NF-e, CT-e, MDF-e e eSocial.</summary>
    public interface IXmlSchemaValidator
    {
        /// <summary>Valida o XML.</summary>
        /// <param name="xml">Conteúdo do documento XML.</param>
        /// <returns>
        /// Um sucesso; ou a falha <see cref="CoreErrorCodes.XmlMalformed"/> quando o XML não pode ser lido,
        /// ou uma falha <see cref="CoreErrorCodes.XmlSchemaViolation"/> para cada violação do esquema, com linha e coluna.
        /// </returns>
        Result<Unit> Validate(string xml);
    }
}
