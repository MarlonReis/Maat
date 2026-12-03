using System;
using System.Collections.Generic;
using System.Linq;
using MaatLib.Tax.Internal;
using MaatLib.Text;

namespace MaatLib.Tax.Confaz
{
    /// <summary>Código Especificador da Substituição Tributária (CEST, 7 dígitos), com o segmento e as NCM/SH a que se vincula.</summary>
    /// <remarks>
    /// Convênio ICMS 142/2018, cláusula sexta e Anexos II a XXVI: o CEST tem segmento (2 dígitos), item (3) e especificação (2), e só pode ser usado
    /// com as NCM/SH listadas no item (posições, subposições ou códigos completos). A coerência é conferida por <see cref="MatchesNcm"/>.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Cest&gt; cest = Cest.Create("01.001.00");
    /// Maat.For(item).Field(x =&gt; x.Cest).When(x =&gt; x.HasSt).Cest().MatchesNcm(x =&gt; x.Ncm).Validate();
    /// </code>
    /// </example>
    public sealed class Cest : TaxCode<Cest>
    {
        internal Cest(string value, IReadOnlyList<string> ncmPrefixes, string description)
            : base(value)
            => (NcmPrefixes, Description) = (ncmPrefixes, description);

        /// <summary>Segmento (2 primeiros dígitos).</summary>
        public string Segment => Value.Substring(0, 2);

        /// <summary>NCM/SH vinculadas ao CEST (prefixos de 4 a 8 dígitos).</summary>
        public IReadOnlyList<string> NcmPrefixes { get; }

        /// <summary>Descrição oficial.</summary>
        public string Description { get; }

        /// <summary>Valida o CEST nas tabelas embutidas.</summary>
        /// <param name="text">Código com ou sem máscara, como <c>01.001.00</c>.</param>
        /// <returns>O CEST; ou a falha <see cref="CestErrorCodes.Format"/> (não tem 7 dígitos) ou <see cref="CestErrorCodes.NotFound"/>.</returns>
        public static Result<Cest> Create(string? text) => Create(text, TaxTables.Embedded);

        /// <summary>Valida o CEST nas tabelas informadas.</summary>
        /// <param name="text">Código com ou sem máscara.</param>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <returns>O CEST; ou a falha <see cref="CestErrorCodes.Format"/>, <see cref="CestErrorCodes.NotFound"/> ou a do provedor de tabelas.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<Cest> Create(string? text, TaxTables tables)
        {
            Guard.NotNull(tables, nameof(tables));
            var value = Chars.Clean(text);
            return Chars.AreDigits(value, 7) ? tables.FindCest(value) : Fail.Format<Cest>(CestErrorCodes.Format, "CEST", text, "7 dígitos");
        }

        /// <summary>Indica se o texto é um CEST existente.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>CEST com máscara.</summary>
        /// <returns>Texto no formato <c>00.000.00</c>.</returns>
        public string Format() => Masker.Apply(Value, "00.000.00").Value;

        /// <summary>Indica se a NCM está entre as vinculadas ao CEST.</summary>
        /// <param name="ncm">NCM com ou sem máscara.</param>
        /// <returns><see langword="true"/> quando algum prefixo vinculado é início da NCM.</returns>
        public bool MatchesNcm(string? ncm)
        {
            var value = Chars.Clean(ncm);
            return NcmPrefixes.Any(prefix => value.StartsWith(prefix, StringComparison.Ordinal));
        }
    }
}
