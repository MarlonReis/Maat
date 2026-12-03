using System;
using MaatLib.Brazil;
using MaatLib.Tax.Internal;

namespace MaatLib.Tax.Confaz
{
    /// <summary>Apuração a que se refere o código de ajuste do ICMS (3º caractere).</summary>
    /// <remarks>Guia Prático da EFD ICMS/IPI, Tabela 5.1.1 (códigos de ajuste da apuração do ICMS).</remarks>
    /// <example>
    /// <code>
    /// bool st = IcmsAdjustmentCode.Create("SP110001").Value.Tax == IcmsAdjustmentTax.SubstitutionTax; // true
    /// </code>
    /// </example>
    public enum IcmsAdjustmentTax
    {
        /// <summary>0: ICMS próprio.</summary>
        Icms = 0,

        /// <summary>1: ICMS da substituição tributária.</summary>
        SubstitutionTax = 1,

        /// <summary>2: DIFAL e FCP.</summary>
        DifalAndPovertyFund = 2,
    }

    /// <summary>Código de ajuste da apuração do ICMS (8 caracteres: UF, apuração, tipo de ajuste e sequência de 4 dígitos).</summary>
    /// <remarks>
    /// Guia Prático da EFD ICMS/IPI, Tabela 5.1.1 (registros E111, E220 e E311), publicada por cada UF: posições 1 e 2 = UF;
    /// 3 = apuração (0 ICMS, 1 ICMS-ST, 2 DIFAL/FCP); 4 = tipo (0 outros débitos, 1 estorno de créditos, 2 outros créditos, 3 estorno de débitos,
    /// 4 deduções, 5 débitos especiais, 9 controle); 5 a 8 = sequência. A existência do código vem da tabela da UF, informada pelo ERP.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;IcmsAdjustmentCode&gt; code = IcmsAdjustmentCode.Create("SP020001");
    /// Maat.For(adjustment).Field(x =&gt; x.Code).IcmsAdjustmentCode(x =&gt; x.State).Validate();
    /// </code>
    /// </example>
    public sealed class IcmsAdjustmentCode : TaxCode<IcmsAdjustmentCode>
    {
        private const string Kinds = "0123459";

        private IcmsAdjustmentCode(string value)
            : base(value)
        {
        }

        /// <summary>UF que criou o código.</summary>
        public string State => Value.Substring(0, 2);

        /// <summary>Apuração a que se refere.</summary>
        public IcmsAdjustmentTax Tax => (IcmsAdjustmentTax)(Value[2] - '0');

        /// <summary>Tipo do ajuste (4º caractere, de 0 a 5 ou 9).</summary>
        public int Kind => Value[3] - '0';

        /// <summary>Valida o formato do código.</summary>
        /// <param name="text">Código de 8 caracteres.</param>
        /// <returns>O código; ou a falha <see cref="IcmsErrorCodes.AdjustmentCode"/>.</returns>
        public static Result<IcmsAdjustmentCode> Create(string? text)
        {
            var value = Chars.Clean(text);
            var valid = value.Length == 8
                && BrazilianState.IsValid(value.Substring(0, 2))
                && value[2] >= '0' && value[2] <= '2'
                && Chars.Contains(Kinds, value[3])
                && Chars.AreDigits(value.Substring(4), 4);
            return valid
                ? Result.Success(new IcmsAdjustmentCode(value))
                : Fail.Format<IcmsAdjustmentCode>(IcmsErrorCodes.AdjustmentCode, "código de ajuste do ICMS", text, "UF, apuração (0 a 2), tipo (0 a 5 ou 9) e 4 dígitos");
        }

        /// <summary>Indica se o texto é um código de ajuste bem formado.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Indica se o código é da UF informada.</summary>
        /// <param name="state">Sigla da UF.</param>
        /// <returns><see langword="true"/> quando o prefixo é a UF, sem diferenciar caixa.</returns>
        public bool IsFrom(string? state) => string.Equals(State, string.Concat(state, null).Trim(), StringComparison.OrdinalIgnoreCase);
    }
}
