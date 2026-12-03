namespace MaatLib.Tax.SimplesNacional
{
    /// <summary>Anexo da LC 123/2006 em que a atividade é tributada.</summary>
    /// <remarks>LC 123/2006, art. 18, e Anexos I (comércio), II (indústria), III, IV e V (serviços), na redação da LC 155/2016.</remarks>
    /// <example>
    /// <code>
    /// decimal rate = new SimplesNacionalCalculator().EffectiveRate(SimplesNacionalAnnex.III, 500000m, DateTime.Today).Value;
    /// </code>
    /// </example>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1008:Enums should have zero value", Justification = "Os valores são os números dos anexos (1 a 5).")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Não há sublinhados; os nomes são os algarismos romanos dos anexos.")]
    public enum SimplesNacionalAnnex
    {
        /// <summary>Anexo I: comércio.</summary>
        I = 1,

        /// <summary>Anexo II: indústria.</summary>
        II = 2,

        /// <summary>Anexo III: serviços (inclusive os sujeitos ao Fator R com folha de 28% ou mais).</summary>
        III = 3,

        /// <summary>Anexo IV: serviços com CPP fora do DAS (construção, vigilância, limpeza, advocacia).</summary>
        IV = 4,

        /// <summary>Anexo V: serviços sujeitos ao Fator R com folha abaixo de 28%.</summary>
        V = 5,
    }

    /// <summary>Situação de uma atividade (subclasse CNAE) perante o Simples Nacional.</summary>
    /// <remarks>
    /// Resolução CGSN 140/2018, art. 8º: Anexo VI lista as atividades impeditivas; Anexo VII, as ambíguas (CNAE que abrange atividade impeditiva
    /// e permitida; a empresa pode optar declarando que exerce só a permitida).
    /// </remarks>
    /// <example>
    /// <code>
    /// SimplesNacionalActivity status = TaxTables.Embedded.FindSimplesNacionalActivity("6911701").Value; // Allowed
    /// </code>
    /// </example>
    public enum SimplesNacionalActivity
    {
        /// <summary>Permitida.</summary>
        Allowed = 0,

        /// <summary>Ambígua (Anexo VII): permitida mediante declaração de que só exerce a parte permitida.</summary>
        Ambiguous = 1,

        /// <summary>Impeditiva (Anexo VI).</summary>
        Impeding = 2,
    }

    /// <summary>Faixa de receita bruta de um anexo do Simples Nacional.</summary>
    /// <remarks>LC 123/2006, Anexos I a V: limite superior da RBT12, alíquota nominal e parcela a deduzir.</remarks>
    /// <example>
    /// <code>
    /// SimplesNacionalBracket first = TaxTables.Embedded.FindSimplesNacionalBrackets(SimplesNacionalAnnex.I, DateTime.Today).Value[0];
    /// </code>
    /// </example>
    public sealed class SimplesNacionalBracket
    {
        internal SimplesNacionalBracket(decimal upperLimit, decimal rate, decimal deduction)
        {
            UpperLimit = upperLimit;
            Rate = rate;
            Deduction = deduction;
        }

        /// <summary>Limite superior da receita bruta dos últimos 12 meses (RBT12), em reais.</summary>
        public decimal UpperLimit { get; }

        /// <summary>Alíquota nominal, em percentual.</summary>
        public decimal Rate { get; }

        /// <summary>Parcela a deduzir, em reais.</summary>
        public decimal Deduction { get; }
    }

    /// <summary>Limites de receita bruta do Simples Nacional vigentes em uma data.</summary>
    /// <remarks>
    /// LC 123/2006: art. 3º, II (EPP até R$ 4.800.000,00); arts. 19 e 20 (sublimite estadual de R$ 3.600.000,00 para ICMS e ISS);
    /// art. 18-A, §1º (MEI até R$ 81.000,00); art. 18, §5º-J (Fator R de 28%). No ano de início, os limites são proporcionais aos meses de atividade.
    /// </remarks>
    /// <example>
    /// <code>
    /// SimplesNacionalLimits limits = TaxTables.Embedded.FindSimplesNacionalLimits(DateTime.Today).Value;
    /// decimal meiFirstYear = SimplesNacionalLimits.Proportional(limits.Mei, 6); // 40.500,00
    /// </code>
    /// </example>
    public sealed class SimplesNacionalLimits
    {
        internal SimplesNacionalLimits(decimal grossRevenue, decimal stateSublimit, decimal mei, decimal factorR)
        {
            GrossRevenue = grossRevenue;
            StateSublimit = stateSublimit;
            Mei = mei;
            FactorR = factorR;
        }

        /// <summary>Limite anual de receita bruta do Simples Nacional (EPP).</summary>
        public decimal GrossRevenue { get; }

        /// <summary>Sublimite estadual e municipal para recolher ICMS e ISS no DAS.</summary>
        public decimal StateSublimit { get; }

        /// <summary>Limite anual do MEI.</summary>
        public decimal Mei { get; }

        /// <summary>Percentual mínimo do Fator R para tributar pelo Anexo III.</summary>
        public decimal FactorR { get; }

        /// <summary>Limite proporcional ao número de meses de atividade no ano de início (art. 3º, §2º, e art. 18-A, §2º).</summary>
        /// <param name="annualLimit">Limite anual.</param>
        /// <param name="months">Meses de atividade, de 1 a 12 (fração de mês conta como mês inteiro).</param>
        /// <returns>O limite proporcional, em 2 casas.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="months"/> fora de 1 a 12.</exception>
        public static decimal Proportional(decimal annualLimit, int months)
        {
            if (months < 1 || months > 12)
            {
                throw new System.ArgumentOutOfRangeException(nameof(months), months, Internal.TaxMessages.MonthsOutOfRange);
            }

            return Internal.Money.Round(annualLimit * months / 12m);
        }
    }
}
