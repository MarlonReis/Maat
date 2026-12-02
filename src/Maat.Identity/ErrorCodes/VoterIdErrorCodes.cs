namespace MaatLib.Identity
{
    /// <summary>Códigos de erro estáveis da área título de eleitor (<c>MAAT.VOTERID.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class VoterIdErrorCodes
    {
        /// <summary><c>MAAT.VOTERID.INVALID</c>: Título de eleitor inválido na regra fluente.</summary>
        public const string Invalid = "MAAT.VOTERID.INVALID";

        /// <summary><c>MAAT.VOTERID.FORMAT</c>: Título sem 12 dígitos.</summary>
        public const string Format = "MAAT.VOTERID.FORMAT";

        /// <summary><c>MAAT.VOTERID.STATE</c>: Código de UF do título fora de 01 a 28.</summary>
        public const string State = "MAAT.VOTERID.STATE";

        /// <summary><c>MAAT.VOTERID.CHECK_DIGIT</c>: Dígitos verificadores do título não conferem.</summary>
        public const string CheckDigit = "MAAT.VOTERID.CHECK_DIGIT";

        /// <summary><c>MAAT.VOTERID.ZONE</c>: Zona eleitoral sem 1 a 4 dígitos.</summary>
        public const string Zone = "MAAT.VOTERID.ZONE";

        /// <summary><c>MAAT.VOTERID.SECTION</c>: Seção eleitoral sem 1 a 4 dígitos.</summary>
        public const string Section = "MAAT.VOTERID.SECTION";

        /// <summary><c>MAAT.VOTERID.STATUS</c>: Situação do título diferente de regular.</summary>
        public const string Status = "MAAT.VOTERID.STATUS";

        /// <summary><c>MAAT.VOTERID.CLEARANCE</c>: Eleitor sem quitação eleitoral.</summary>
        public const string Clearance = "MAAT.VOTERID.CLEARANCE";
    }
}
