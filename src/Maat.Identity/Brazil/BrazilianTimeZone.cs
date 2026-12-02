namespace MaatLib.Brazil
{
    /// <summary>Fusos horários oficiais do Brasil.</summary>
    /// <remarks>Lei 11.662/2008 (redução para quatro fusos), Lei 12.876/2013 (Acre e parte do Amazonas em UTC-5) e Decreto 9.772/2019, que encerrou o horário de verão: os deslocamentos são fixos desde 2019.</remarks>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1008:Enums should have zero value", Justification = "Os valores são o deslocamento em horas a oeste do UTC; não há fuso zero no Brasil.")]
    public enum BrazilianTimeZone
    {
        /// <summary>Fernando de Noronha e ilhas oceânicas, UTC-2 (<c>America/Noronha</c>).</summary>
        Noronha = 2,

        /// <summary>Horário de Brasília, UTC-3 (<c>America/Sao_Paulo</c>).</summary>
        Brasilia = 3,

        /// <summary>Amazonas (maior parte), Roraima, Rondônia, Mato Grosso e Mato Grosso do Sul, UTC-4 (<c>America/Manaus</c>).</summary>
        Manaus = 4,

        /// <summary>Acre e oeste do Amazonas, UTC-5 (<c>America/Rio_Branco</c>).</summary>
        RioBranco = 5,
    }
}
