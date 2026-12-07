namespace MaatLib.Finance
{
    /// <summary>Códigos de erro estáveis de Open Finance Brasil: consentimento, segurança FAPI e iniciação de pagamento (<c>MAAT.OPENFINANCE.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class OpenFinanceErrorCodes
    {
        /// <summary><c>MAAT.OPENFINANCE.CONSENT_EXPIRATION</c>: Expiração do consentimento antes da criação ou após 12 meses.</summary>
        public const string ConsentExpiration = "MAAT.OPENFINANCE.CONSENT_EXPIRATION";

        /// <summary><c>MAAT.OPENFINANCE.CONSENT_STATUS</c>: Situação de consentimento inexistente.</summary>
        public const string ConsentStatus = "MAAT.OPENFINANCE.CONSENT_STATUS";

        /// <summary><c>MAAT.OPENFINANCE.CONSENT_TRANSITION</c>: Transição de situação não permitida.</summary>
        public const string ConsentTransition = "MAAT.OPENFINANCE.CONSENT_TRANSITION";

        /// <summary><c>MAAT.OPENFINANCE.CONSENT_PERMISSIONS</c>: Permissões vazias, repetidas, desconhecidas ou sem RESOURCES_READ.</summary>
        public const string ConsentPermissions = "MAAT.OPENFINANCE.CONSENT_PERMISSIONS";

        /// <summary><c>MAAT.OPENFINANCE.SIGNING_ALGORITHM</c>: Algoritmo de assinatura diferente de PS256.</summary>
        public const string SigningAlgorithm = "MAAT.OPENFINANCE.SIGNING_ALGORITHM";

        /// <summary><c>MAAT.OPENFINANCE.TLS_VERSION</c>: Versão de TLS abaixo de 1.2.</summary>
        public const string TlsVersion = "MAAT.OPENFINANCE.TLS_VERSION";

        /// <summary><c>MAAT.OPENFINANCE.CERTIFICATE_BINDING</c>: Token de acesso não vinculado ao certificado do cliente.</summary>
        public const string CertificateBinding = "MAAT.OPENFINANCE.CERTIFICATE_BINDING";

        /// <summary><c>MAAT.OPENFINANCE.PARTICIPANT</c>: Organização inativa ou ausente no diretório de participantes.</summary>
        public const string Participant = "MAAT.OPENFINANCE.PARTICIPANT";

        /// <summary><c>MAAT.OPENFINANCE.SCHEMA</c>: Payload fora do esquema OpenAPI.</summary>
        public const string Schema = "MAAT.OPENFINANCE.SCHEMA";

        /// <summary><c>MAAT.OPENFINANCE.PAYMENT</c>: Iniciação de pagamento inválida (regra fluente).</summary>
        public const string Payment = "MAAT.OPENFINANCE.PAYMENT";

        /// <summary><c>MAAT.OPENFINANCE.PAYMENT_INSTRUMENT</c>: Forma de iniciação inexistente.</summary>
        public const string PaymentInstrument = "MAAT.OPENFINANCE.PAYMENT_INSTRUMENT";

        /// <summary><c>MAAT.OPENFINANCE.PAYMENT_PROXY</c>: Chave Pix ausente, inválida ou informada no MANU.</summary>
        public const string PaymentProxy = "MAAT.OPENFINANCE.PAYMENT_PROXY";

        /// <summary><c>MAAT.OPENFINANCE.PAYMENT_QRCODE</c>: QR Code ausente, inválido, de outro tipo ou com outra chave.</summary>
        public const string PaymentQrCode = "MAAT.OPENFINANCE.PAYMENT_QRCODE";

        /// <summary><c>MAAT.OPENFINANCE.PAYMENT_ENROLLMENT</c>: Jornada sem redirecionamento sem vínculo de dispositivo.</summary>
        public const string PaymentEnrollment = "MAAT.OPENFINANCE.PAYMENT_ENROLLMENT";

        /// <summary><c>MAAT.OPENFINANCE.PAYMENT_RECURRING</c>: Pix Automático sem consentimento recorrente.</summary>
        public const string PaymentRecurring = "MAAT.OPENFINANCE.PAYMENT_RECURRING";
    }
}
