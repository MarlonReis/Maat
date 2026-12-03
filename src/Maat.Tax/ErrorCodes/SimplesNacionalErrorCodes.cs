namespace MaatLib.Tax
{
    /// <summary>Códigos de erro estáveis da área Simples Nacional (<c>MAAT.SIMPLES.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class SimplesNacionalErrorCodes
    {
        /// <summary><c>MAAT.SIMPLES.LIMIT</c>: Receita bruta acima do limite do Simples Nacional.</summary>
        public const string Limit = "MAAT.SIMPLES.LIMIT";

        /// <summary><c>MAAT.SIMPLES.SUBLIMIT</c>: Receita bruta acima do sublimite estadual e municipal.</summary>
        public const string Sublimit = "MAAT.SIMPLES.SUBLIMIT";

        /// <summary><c>MAAT.SIMPLES.MEI_LIMIT</c>: Receita bruta acima do limite do MEI.</summary>
        public const string MeiLimit = "MAAT.SIMPLES.MEI_LIMIT";

        /// <summary><c>MAAT.SIMPLES.REVENUE</c>: Receita ou folha negativa (ou RBT12 zero no Fator R) em um cálculo do Simples Nacional.</summary>
        public const string Revenue = "MAAT.SIMPLES.REVENUE";

        /// <summary><c>MAAT.SIMPLES.TABLE</c>: Não há tabela do Simples Nacional vigente na data.</summary>
        public const string Table = "MAAT.SIMPLES.TABLE";

        /// <summary><c>MAAT.SIMPLES.IMPEDING_ACTIVITY</c>: Atividade (CNAE) impeditiva ao Simples Nacional.</summary>
        public const string ImpedingActivity = "MAAT.SIMPLES.IMPEDING_ACTIVITY";

        /// <summary><c>MAAT.SIMPLES.FACTOR_R</c>: Anexo III ou V incompatível com o Fator R.</summary>
        public const string FactorR = "MAAT.SIMPLES.FACTOR_R";

        /// <summary><c>MAAT.SIMPLES.DEADLINE</c>: Entrega do PGDAS-D depois do prazo.</summary>
        public const string Deadline = "MAAT.SIMPLES.DEADLINE";
    }
}
