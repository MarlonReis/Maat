namespace VeritasLib.Xml
{
    /// <summary>Porta para verificar a assinatura digital XMLDSig de documentos fiscais.</summary>
    /// <remarks>
    /// Não há implementação no Núcleo porque <c>System.Security.Cryptography.Xml</c> é um pacote externo.
    /// O ERP ou um pacote complementar fornece a implementação (padrão ICP-Brasil, XMLDSig enveloped com RSA-SHA1/SHA256).
    /// </remarks>
    public interface IXmlSignatureVerifier
    {
        /// <summary>Verifica a assinatura do XML.</summary>
        /// <param name="xml">Conteúdo do documento XML assinado.</param>
        /// <returns>Um sucesso quando a assinatura é válida, ou a falha com o motivo.</returns>
        Result<Unit> Verify(string xml);
    }
}
