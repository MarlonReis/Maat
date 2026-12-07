using System;

namespace MaatLib.Finance.OpenFinance
{
    /// <summary>Requisitos do perfil de segurança FAPI do Open Finance Brasil.</summary>
    /// <remarks>
    /// Perfil de segurança do Open Finance Brasil, baseado no FAPI 1.0 Advanced: assinatura só com <c>PS256</c>, TLS 1.2 ou superior,
    /// autenticação do cliente por mTLS com certificado ICP-Brasil emitido para o diretório de participantes e token de acesso vinculado ao
    /// certificado (<c>cnf.x5t#S256</c> igual à impressão digital SHA-256 do certificado do cliente, RFC 8705). A consulta ao diretório é a porta
    /// <see cref="IParticipantDirectory"/>.
    /// </remarks>
    /// <example>
    /// <code>
    /// bool ok = FapiSecurity.IsSigningAlgorithmAllowed("PS256") &amp;&amp; FapiSecurity.IsTlsVersionAllowed("TLSv1.3");
    /// </code>
    /// </example>
    public static class FapiSecurity
    {
        /// <summary>Único algoritmo de assinatura aceito.</summary>
        public const string SigningAlgorithm = "PS256";

        /// <summary>Indica se o algoritmo de assinatura (cabeçalho <c>alg</c>) é aceito.</summary>
        /// <param name="algorithm">Algoritmo.</param>
        /// <returns><see langword="true"/> somente para <c>PS256</c>.</returns>
        public static bool IsSigningAlgorithmAllowed(string? algorithm) => string.Equals(algorithm, SigningAlgorithm, StringComparison.Ordinal);

        /// <summary>Indica se a versão do TLS é aceita.</summary>
        /// <param name="version">Versão, como <c>TLSv1.2</c>, <c>TLSv1.3</c>, <c>1.2</c> ou <c>1.3</c>.</param>
        /// <returns><see langword="true"/> para TLS 1.2 e 1.3.</returns>
        public static bool IsTlsVersionAllowed(string? version)
        {
            var value = string.Concat(version, null).ToUpperInvariant();
            return value == "1.2" || value == "1.3" || value == "TLSV1.2" || value == "TLSV1.3";
        }

        /// <summary>Indica se o token de acesso está vinculado ao certificado do cliente (mTLS).</summary>
        /// <param name="tokenThumbprint">Valor de <c>cnf.x5t#S256</c> do token.</param>
        /// <param name="certificateThumbprint">Impressão digital SHA-256 (base64url) do certificado apresentado no TLS.</param>
        /// <returns><see langword="true"/> quando os dois são iguais e não vazios.</returns>
        public static bool IsCertificateBound(string? tokenThumbprint, string? certificateThumbprint) =>
            !string.IsNullOrEmpty(tokenThumbprint) && string.Equals(tokenThumbprint, certificateThumbprint, StringComparison.Ordinal);
    }
}
