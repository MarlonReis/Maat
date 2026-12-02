using System;

namespace MaatLib.Rules.Security
{
    /// <summary>Tipos de arquivo reconhecidos por <c>FileSignature</c> pelos bytes iniciais, combináveis com <c>|</c>.</summary>
    [Flags]
    public enum FileType
    {
        /// <summary>Nenhum tipo. Não é aceito por <c>FileSignature</c>.</summary>
        None = 0,

        /// <summary>PDF: começa com <c>%PDF-</c> (ISO 32000).</summary>
        Pdf = 1,

        /// <summary>PNG: assinatura de 8 bytes <c>89 50 4E 47 0D 0A 1A 0A</c> (RFC 2083).</summary>
        Png = 2,

        /// <summary>JPEG: começa com <c>FF D8 FF</c> (ISO/IEC 10918).</summary>
        Jpeg = 4,

        /// <summary>ZIP (inclusive DOCX, XLSX e afins): <c>PK\x03\x04</c> ou arquivo vazio <c>PK\x05\x06</c>.</summary>
        Zip = 8,

        /// <summary>XML: começa com <c>&lt;?xml</c>, com ou sem BOM UTF-8.</summary>
        Xml = 16,

        /// <summary>Todos os tipos.</summary>
        All = Pdf | Png | Jpeg | Zip | Xml,
    }
}
