namespace VeritasLib.Algorithms
{
    /// <summary>Como o dígito verificador é obtido a partir do resto da soma ponderada.</summary>
    public enum CheckDigitMode
    {
        /// <summary>O dígito é o próprio resto.</summary>
        Remainder = 0,

        /// <summary>O dígito é o complemento do resto em relação ao módulo (módulo menos o resto).</summary>
        Complement = 1,
    }
}
