using MaatLib.Identity.Internal;
using MaatLib.Text;

namespace MaatLib.Identity.Health
{
    /// <summary>Tipo do Cartão Nacional de Saúde, indicado pelo primeiro dígito.</summary>
    public enum CnsType
    {
        /// <summary>Definitivo: começa com 1 ou 2.</summary>
        Definitive = 0,

        /// <summary>Provisório: começa com 7, 8 ou 9.</summary>
        Provisional = 1,
    }

    /// <summary>CNS (Cartão Nacional de Saúde): 15 dígitos cuja soma ponderada (pesos 15 a 1) é múltipla de 11.</summary>
    /// <remarks>
    /// Portaria GM/MS 940/2011 (Sistema Cartão Nacional de Saúde) e o algoritmo de validação publicado pelo DATASUS.
    /// O número definitivo começa com 1 ou 2 (derivado do PIS) e o provisório com 7, 8 ou 9.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Cns&gt; cns = Cns.Create("700 0000 0000 0005"); // provisório
    /// Maat.For(patient).Field(x =&gt; x.Cns).Cns().Validate();
    /// </code>
    /// </example>
    public sealed class Cns : Identifier<Cns>
    {
        private const string Name = "CNS";

        private Cns(string value)
            : base(value)
        {
        }

        /// <summary>Tipo do cartão.</summary>
        public CnsType Type => Value[0] <= '2' ? CnsType.Definitive : CnsType.Provisional;

        /// <summary>Valida e cria o CNS.</summary>
        /// <param name="text">CNS com ou sem espaços.</param>
        /// <returns>
        /// O CNS; ou a falha <see cref="CnsErrorCodes.Format"/> (não tem 15 dígitos), <see cref="CnsErrorCodes.Type"/>
        /// (primeiro dígito diferente de 1, 2, 7, 8 e 9) ou <see cref="CnsErrorCodes.CheckDigit"/> (soma não é múltipla de 11).
        /// </returns>
        public static Result<Cns> Create(string? text)
        {
            var value = Chars.Clean(text);
            if (!Chars.AreDigits(value, 15))
            {
                return Fail.Format<Cns>(CnsErrorCodes.Format, Name, text!, "15 dígitos");
            }

            if (Chars.IndexOf("12789", value[0]) < 0)
            {
                return Fail.With<Cns>(CnsErrorCodes.Type, IdentityMessages.CnsTypeCreate, text);
            }

            var sum = 0;
            for (var index = 0; index < 14; index++)
            {
                sum += Chars.Digit(value, index) * (15 - index);
            }

            // Soma de todos os 15 dígitos (pesos 15 a 1) múltipla de 11 equivale a: último dígito = (11 − soma dos 14 primeiros mod 11) mod 11.
            return Chars.Digit(value, 14) == (11 - (sum % 11)) % 11 ? Result.Success(new Cns(value)) : Fail.CheckDigit<Cns>(CnsErrorCodes.CheckDigit, Name, text!);
        }

        /// <summary>Indica se o texto é um CNS válido.</summary>
        /// <param name="text">CNS com ou sem espaços.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>CNS agrupado como no cartão.</summary>
        /// <returns>Texto no formato <c>000 0000 0000 0000</c>.</returns>
        public override string Format() => Masker.Apply(Value, "000 0000 0000 0000").Value;

        /// <summary>CNS com tudo oculto, exceto os quatro últimos dígitos.</summary>
        /// <returns>Texto como <c>*** **** **** 0005</c>.</returns>
        public override string Mask() => "*** **** **** " + Value.Substring(11);
    }
}
