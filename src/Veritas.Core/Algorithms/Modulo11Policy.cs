namespace VeritasLib.Algorithms
{
    /// <summary>Política que converte a soma ponderada no dígito verificador do módulo 11.</summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item><description>CPF, CNPJ e chave de acesso NF-e/CT-e/MDF-e: <c>Complement()</c> (resto 0 ou 1 vira 0).</description></item>
    /// <item><description>Código de barras de boleto (FEBRABAN): <c>Complement('1', '1')</c>.</description></item>
    /// <item><description>ISBN-10 e outros: <c>Complement('X', '0')</c>.</description></item>
    /// <item><description>Título de eleitor e RENAVAM: <c>Remainder()</c> (resto 10 vira 0).</description></item>
    /// </list>
    /// </remarks>
    public sealed class Modulo11Policy
    {
        private const int Modulus = 11;

        private readonly CheckDigitMode mode;
        private readonly char whenTen;
        private readonly char whenEleven;

        private Modulo11Policy(CheckDigitMode mode, char whenTen, char whenEleven)
        {
            this.mode = mode;
            this.whenTen = whenTen;
            this.whenEleven = whenEleven;
        }

        /// <summary>Dígito igual a 11 menos o resto.</summary>
        /// <param name="whenTen">Caractere usado quando o complemento é 10 (resto 1).</param>
        /// <param name="whenEleven">Caractere usado quando o complemento é 11 (resto 0).</param>
        /// <returns>A política.</returns>
        public static Modulo11Policy Complement(char whenTen = '0', char whenEleven = '0') =>
            new Modulo11Policy(CheckDigitMode.Complement, whenTen, whenEleven);

        /// <summary>Dígito igual ao próprio resto.</summary>
        /// <param name="whenTen">Caractere usado quando o resto é 10.</param>
        /// <returns>A política.</returns>
        public static Modulo11Policy Remainder(char whenTen = '0') =>
            new Modulo11Policy(CheckDigitMode.Remainder, whenTen, '0');

        internal char DigitFor(int sum)
        {
            var remainder = sum % Modulus;
            var digit = mode == CheckDigitMode.Complement ? Modulus - remainder : remainder;
            if (digit == 10)
            {
                return whenTen;
            }

            return digit == Modulus ? whenEleven : (char)('0' + digit);
        }
    }
}
