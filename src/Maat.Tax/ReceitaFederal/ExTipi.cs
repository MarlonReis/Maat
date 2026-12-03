namespace MaatLib.Tax.ReceitaFederal
{
    /// <summary>Exceção da TIPI (Ex-TIPI): alíquota do IPI própria para parte dos produtos de uma NCM.</summary>
    /// <remarks>Decreto 11.158/2022 (TIPI) e alterações; o número do Ex vem no campo <c>EXTIPI</c> da NF-e.</remarks>
    /// <example>
    /// <code>
    /// decimal? ipi = TaxTables.Embedded.FindExTipi("03057100", "01").Value.IpiRate; // 3,25
    /// </code>
    /// </example>
    public sealed class ExTipi
    {
        internal ExTipi(string ncm, string number, decimal? ipiRate)
            => (Ncm, Number, IpiRate) = (ncm, number, ipiRate);

        /// <summary>NCM da exceção, sem máscara.</summary>
        public string Ncm { get; }

        /// <summary>Número do Ex, com 2 ou 3 dígitos.</summary>
        public string Number { get; }

        /// <summary>Alíquota do IPI em percentual, ou nula quando o produto é não tributado (NT).</summary>
        public decimal? IpiRate { get; }
    }
}
