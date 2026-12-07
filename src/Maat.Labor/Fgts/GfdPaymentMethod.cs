namespace MaatLib.Labor.Fgts
{
    /// <summary>Meio de pagamento da guia do FGTS Digital (GFD).</summary>
    /// <remarks>Portaria MTE 240/2024: a GFD é paga exclusivamente por Pix (QR Code ou copia e cola).</remarks>
    /// <example>
    /// <code>
    /// Maat.For(guide).Field(x =&gt; x.Method).GfdPaidByPix().Validate();
    /// </code>
    /// </example>
    public enum GfdPaymentMethod
    {
        /// <summary>Pix, o único meio aceito.</summary>
        Pix = 0,

        /// <summary>Boleto bancário (não aceito na GFD).</summary>
        BankSlip = 1,

        /// <summary>Débito em conta ou outro meio (não aceito na GFD).</summary>
        Other = 2,
    }
}
