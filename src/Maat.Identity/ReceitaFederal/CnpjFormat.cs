namespace MaatLib.Identity.ReceitaFederal
{
    /// <summary>Formatos de CNPJ aceitos.</summary>
    /// <remarks>IN RFB 2.229/2024: CNPJ alfanumérico atribuído a novas inscrições a partir de julho de 2026; os numéricos existentes continuam válidos.</remarks>
    public enum CnpjFormat
    {
        /// <summary>Aceita o numérico e o alfanumérico (padrão).</summary>
        Alphanumeric = 0,

        /// <summary>Aceita só o numérico, para sistemas que ainda não guardam letras.</summary>
        NumericOnly = 1,
    }
}
