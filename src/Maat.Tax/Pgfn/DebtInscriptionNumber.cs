using MaatLib.Tax.Internal;
using MaatLib.Text;

namespace MaatLib.Tax.Pgfn
{
    /// <summary>Número de inscrição em dívida ativa da União (13 dígitos: órgão 80, natureza, ano, sequência e controle).</summary>
    /// <remarks>
    /// Lei 6.830/1980, art. 2º, §5º, e padrão da PGFN no Regularize: <c>80 N AA SSSSSS-CC</c>, em que <c>80</c> identifica a PGFN,
    /// <c>N</c> a natureza do débito, <c>AA</c> o ano da inscrição e <c>CC</c> o controle. O controle não tem algoritmo publicado:
    /// a validação é de formato.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;DebtInscriptionNumber&gt; number = DebtInscriptionNumber.Create("80 6 23 012345-67");
    /// Maat.For(debt).Field(x =&gt; x.InscriptionNumber).DebtInscriptionNumber().Validate();
    /// </code>
    /// </example>
    public sealed class DebtInscriptionNumber : TaxCode<DebtInscriptionNumber>
    {
        private DebtInscriptionNumber(string value)
            : base(value)
        {
        }

        /// <summary>Dígito da natureza da dívida (3ª posição).</summary>
        public int Nature => Value[2] - '0';

        /// <summary>Ano da inscrição com 2 dígitos.</summary>
        public string Year => Value.Substring(3, 2);

        /// <summary>Valida o formato do número.</summary>
        /// <param name="text">Número com ou sem máscara.</param>
        /// <returns>O número; ou a falha <see cref="PgfnErrorCodes.Inscription"/>.</returns>
        public static Result<DebtInscriptionNumber> Create(string? text)
        {
            var value = Chars.Clean(text);
            return Chars.AreDigits(value, 13) && value.StartsWith("80", System.StringComparison.Ordinal)
                ? Result.Success(new DebtInscriptionNumber(value))
                : Fail.Format<DebtInscriptionNumber>(PgfnErrorCodes.Inscription, "número de inscrição em dívida ativa", text, "80 N AA SSSSSS-CC");
        }

        /// <summary>Indica se o texto é um número de inscrição bem formado.</summary>
        /// <param name="text">Número.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Número com máscara.</summary>
        /// <returns>Texto no formato <c>00 0 00 000000-00</c>.</returns>
        public string Format() => Masker.Apply(Value, "00 0 00 000000-00").Value;
    }
}
