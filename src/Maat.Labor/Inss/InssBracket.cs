namespace MaatLib.Labor.Inss
{
    /// <summary>Faixa da tabela progressiva de contribuição do empregado ao INSS.</summary>
    /// <remarks>Lei 8.212/1991, art. 20, na redação da EC 103/2019, art. 28. O limite da última faixa é o teto do salário de contribuição.</remarks>
    /// <example>
    /// <code>
    /// IReadOnlyList&lt;InssBracket&gt; brackets = LaborTables.Embedded.FindInssBrackets(new DateTime(2026, 1, 1)).Value;
    /// decimal ceiling = brackets[brackets.Count - 1].Limit; // 8475.55
    /// </code>
    /// </example>
    public sealed class InssBracket
    {
        internal InssBracket(decimal limit, decimal rate)
        {
            Limit = limit;
            Rate = rate;
        }

        /// <summary>Limite superior da faixa, em reais.</summary>
        public decimal Limit { get; }

        /// <summary>Alíquota da faixa, em percentual.</summary>
        public decimal Rate { get; }
    }
}
