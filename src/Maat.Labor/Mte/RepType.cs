namespace MaatLib.Labor.Mte
{
    /// <summary>Tipo de registrador eletrônico de ponto (REP) da Portaria MTP 671/2021.</summary>
    /// <remarks>Portaria MTP 671/2021, art. 75: REP-C (convencional, equipamento certificado), REP-A (alternativo, autorizado em acordo coletivo) e REP-P (programa).</remarks>
    /// <example>
    /// <code>
    /// Result&lt;int&gt; markings = AfdFile.Validate(content, RepType.RepC);
    /// </code>
    /// </example>
    public enum RepType
    {
        /// <summary>REP-C: registrador convencional, que grava registros de marcação do tipo 3 com CRC-16.</summary>
        RepC = 0,

        /// <summary>REP-A: registrador alternativo, autorizado por acordo ou convenção coletiva, com registros de marcação do tipo 3.</summary>
        RepA = 1,

        /// <summary>REP-P: registrador via programa, com registros de marcação do tipo 7 e hash SHA-256.</summary>
        RepP = 2,
    }
}
