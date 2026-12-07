namespace MaatLib.Labor.Mte
{
    /// <summary>Tipo de trabalho noturno: urbano, com hora reduzida, ou rural, sem redução.</summary>
    /// <remarks>CLT, art. 73 (urbano: 22h às 5h, hora de 52 min 30 s); Lei 5.889/1973, art. 7º (rural: 21h às 5h na lavoura e 20h às 4h na pecuária).</remarks>
    /// <example>
    /// <code>
    /// TimeSpan night = NightWork.Hours(shift, NightWorkKind.Urban);
    /// </code>
    /// </example>
    public enum NightWorkKind
    {
        /// <summary>Trabalho urbano: das 22h às 5h, com hora noturna reduzida.</summary>
        Urban = 0,

        /// <summary>Lavoura: das 21h às 5h, sem hora reduzida.</summary>
        Agriculture = 1,

        /// <summary>Pecuária: das 20h às 4h, sem hora reduzida.</summary>
        Livestock = 2,
    }
}
