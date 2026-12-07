namespace MaatLib.Labor.Fgts
{
    /// <summary>Tipo de término do contrato para a multa rescisória do FGTS.</summary>
    /// <remarks>Lei 8.036/1990, art. 18, §§ 1º e 2º; CLT, art. 484-A, § 1º, I, b (acordo); CLT, art. 502 (força maior).</remarks>
    /// <example>
    /// <code>
    /// decimal fine = FgtsCalculator.TerminationFine(10000m, FgtsTerminationType.WithoutCause).Value; // 4000.00
    /// </code>
    /// </example>
    public enum FgtsTerminationType
    {
        /// <summary>Término sem multa: pedido de demissão, justa causa, término do contrato a termo, aposentadoria, falecimento...</summary>
        NoFine = 0,

        /// <summary>Dispensa sem justa causa pelo empregador, inclusive rescisão antecipada de contrato a termo: multa de 40%.</summary>
        WithoutCause = 1,

        /// <summary>Rescisão indireta (CLT, art. 483): multa de 40%.</summary>
        Indirect = 2,

        /// <summary>Culpa recíproca reconhecida pela Justiça do Trabalho: multa de 20%.</summary>
        ReciprocalFault = 3,

        /// <summary>Força maior (CLT, art. 502): multa de 20%.</summary>
        ForceMajeure = 4,

        /// <summary>Acordo entre as partes (CLT, art. 484-A): multa de 20%.</summary>
        Agreement = 5,
    }
}
