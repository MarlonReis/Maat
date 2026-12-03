using MaatLib.Tax.Internal;
using MaatLib.Tax.Sefaz;

namespace MaatLib.Tax.Confaz
{
    /// <summary>Número da Ficha de Conteúdo de Importação (FCI), no formato GUID em maiúsculas (<c>nFCI</c> da NF-e).</summary>
    /// <remarks>
    /// Ajuste SINIEF 19/2012, cláusula sétima, e Resolução do Senado 13/2012: a FCI é exigida nas saídas de mercadoria com origem 3, 5 ou 8
    /// (conteúdo de importação calculado). Formato do campo <c>nFCI</c>: 8-4-4-4-12 caracteres hexadecimais em maiúsculas.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;ImportContentSheet&gt; fci = ImportContentSheet.Create("B01F70AF-10BF-4B1F-848C-65FF57F616FE");
    /// Maat.For(item).Field(x =&gt; x.Fci).RequiredForOrigin(x =&gt; x.Origin).ImportContentSheet().Validate();
    /// </code>
    /// </example>
    public sealed class ImportContentSheet : TaxCode<ImportContentSheet>
    {
        private const string Mask = "XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX";

        private ImportContentSheet(string value)
            : base(value)
        {
        }

        /// <summary>Valida o formato do número da FCI.</summary>
        /// <param name="text">Número com hífens, em maiúsculas.</param>
        /// <returns>A FCI; ou a falha <see cref="IcmsErrorCodes.ImportContentSheet"/>.</returns>
        public static Result<ImportContentSheet> Create(string? text)
        {
            var value = string.Concat(text, null);
            return HasFormat(value)
                ? Result.Success(new ImportContentSheet(value))
                : Fail.Format<ImportContentSheet>(IcmsErrorCodes.ImportContentSheet, "número da FCI", text, Mask);
        }

        /// <summary>Indica se o texto é um número de FCI bem formado.</summary>
        /// <param name="text">Número.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Indica se a origem da mercadoria exige FCI (origens 3, 5 e 8).</summary>
        /// <param name="origin">Origem da mercadoria.</param>
        /// <returns><see langword="true"/> para as origens com conteúdo de importação calculado.</returns>
        public static bool IsRequiredFor(IcmsOrigin origin) =>
            origin == IcmsOrigin.NationalImportContentAbove40 || origin == IcmsOrigin.NationalImportContentUpTo40 || origin == IcmsOrigin.NationalImportContentAbove70;

        private static bool HasFormat(string value)
        {
            if (value.Length != Mask.Length)
            {
                return false;
            }

            for (var index = 0; index < Mask.Length; index++)
            {
                var character = value[index];
                var valid = Mask[index] == '-' ? character == '-' : Chars.IsDigit(character) || (character >= 'A' && character <= 'F');
                if (!valid)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
