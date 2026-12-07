namespace MaatLib.Labor.ESocial
{
    /// <summary>Grupo do evento do eSocial, que define a ordem de envio.</summary>
    /// <remarks>
    /// Manual de Orientação do eSocial (MOS), S-1.3: primeiro o empregador (S-1000), depois as tabelas (S-1005 a S-1070), os eventos não periódicos
    /// (trabalhador), os periódicos (remuneração e pagamentos) e o fechamento (S-1299). Os totalizadores (S-5xxx) são devolvidos pelo ambiente nacional.
    /// </remarks>
    /// <example>
    /// <code>
    /// ESocialEventGroup group = ESocialEventType.Find("S-1200").Value.Group; // Periodic
    /// </code>
    /// </example>
    public enum ESocialEventGroup
    {
        /// <summary>Informações do empregador (S-1000).</summary>
        Employer = 0,

        /// <summary>Eventos de tabela (S-1005, S-1010, S-1020 e S-1070).</summary>
        Table = 1,

        /// <summary>Eventos não periódicos: trabalhador, SST, benefícios e processos trabalhistas.</summary>
        NonPeriodic = 2,

        /// <summary>Eventos periódicos da folha, inclusive a reabertura (S-1298) e o fechamento (S-1299).</summary>
        Periodic = 3,

        /// <summary>Exclusão de eventos (S-3000 e S-3500).</summary>
        Exclusion = 4,

        /// <summary>Totalizadores devolvidos pelo ambiente nacional (S-5xxx).</summary>
        Totalizer = 5,
    }
}
