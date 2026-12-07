namespace MaatLib.Finance
{
    /// <summary>Códigos de erro estáveis de arquivos CNAB 240 e 400 (<c>MAAT.CNAB.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class CnabErrorCodes
    {
        /// <summary><c>MAAT.CNAB.EMPTY</c>: Arquivo sem registros.</summary>
        public const string Empty = "MAAT.CNAB.EMPTY";

        /// <summary><c>MAAT.CNAB.LENGTH</c>: Registro com tamanho diferente do leiaute.</summary>
        public const string Length = "MAAT.CNAB.LENGTH";

        /// <summary><c>MAAT.CNAB.RECORD</c>: Registro não reconhecido pelo leiaute.</summary>
        public const string Record = "MAAT.CNAB.RECORD";

        /// <summary><c>MAAT.CNAB.NUMERIC</c>: Campo numérico com caractere não numérico.</summary>
        public const string Numeric = "MAAT.CNAB.NUMERIC";

        /// <summary><c>MAAT.CNAB.ORDER</c>: Registro fora da ordem (header, lotes, trailer).</summary>
        public const string Order = "MAAT.CNAB.ORDER";

        /// <summary><c>MAAT.CNAB.COUNT</c>: Total do trailer diferente do arquivo.</summary>
        public const string Count = "MAAT.CNAB.COUNT";

        /// <summary><c>MAAT.CNAB.SEQUENCE</c>: Sequencial fora de ordem.</summary>
        public const string Sequence = "MAAT.CNAB.SEQUENCE";

        /// <summary><c>MAAT.CNAB.OCCURRENCE</c>: Código de ocorrência inexistente para o banco.</summary>
        public const string Occurrence = "MAAT.CNAB.OCCURRENCE";
    }
}
