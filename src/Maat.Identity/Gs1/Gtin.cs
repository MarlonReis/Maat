using System;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Algorithms;
using MaatLib.Identity.Internal;

namespace MaatLib.Identity.Gs1
{
    /// <summary>Tipos de GTIN pelo tamanho.</summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1008:Enums should have zero value", Justification = "Os valores são a quantidade de dígitos do GTIN.")]
    public enum GtinType
    {
        /// <summary>GTIN-8 (EAN-8).</summary>
        Gtin8 = 8,

        /// <summary>GTIN-12 (UPC-A).</summary>
        Gtin12 = 12,

        /// <summary>GTIN-13 (EAN-13).</summary>
        Gtin13 = 13,

        /// <summary>GTIN-14 (DUN-14), para embalagens.</summary>
        Gtin14 = 14,
    }

    /// <summary>GTIN (Global Trade Item Number) com 8, 12, 13 ou 14 dígitos e dígito verificador módulo 10 (pesos 3 e 1).</summary>
    /// <remarks>
    /// GS1 General Specifications, seção 7.9 (cálculo do dígito verificador). Na NF-e, os campos cEAN e cEANTrib aceitam o GTIN ou o
    /// literal <c>SEM GTIN</c> quando o produto não tem código (notas técnicas da NF-e e regras de validação do MOC). Os prefixos 789 e 790 são da GS1 Brasil.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Gtin&gt; gtin = Gtin.Create("7891000315507"); // GTIN-13 brasileiro
    /// Maat.For(item).Field(x =&gt; x.Cean).NfeGtin().Field(x =&gt; x.CeanTrib).NfeGtin().NfeTaxableGtin(x =&gt; x.Cean).Validate();
    /// </code>
    /// </example>
    public sealed class Gtin : Identifier<Gtin>
    {
        /// <summary>Literal usado na NF-e quando o produto não tem GTIN.</summary>
        public const string NoGtin = "SEM GTIN";

        private const string Name = "GTIN";

        private Gtin(string value)
            : base(value)
        {
        }

        /// <summary>Tipo do GTIN pelo tamanho.</summary>
        public GtinType Type => (GtinType)Value.Length;

        /// <summary>Indica se o prefixo GS1 é do Brasil (789 ou 790) em GTIN-13 e GTIN-14.</summary>
        public bool IsBrazilian
        {
            get
            {
                var prefix = Value.Length == 14 ? Value.Substring(1, 3) : Value.Substring(0, 3);
                return Value.Length >= 13 && (prefix == "789" || prefix == "790");
            }
        }

        /// <summary>Valida e cria o GTIN.</summary>
        /// <param name="text">GTIN só com dígitos (espaços e hífens são removidos).</param>
        /// <returns>O GTIN; ou a falha <see cref="GtinErrorCodes.Format"/> (tamanho diferente de 8, 12, 13 e 14) ou <see cref="GtinErrorCodes.CheckDigit"/>.</returns>
        public static Result<Gtin> Create(string? text)
        {
            var value = Chars.Clean(text);
            if (!(value.Length == 8 || value.Length == 12 || value.Length == 13 || value.Length == 14) || !Chars.AreDigits(value, value.Length))
            {
                return Fail.Format<Gtin>(GtinErrorCodes.Format, Name, text!, "8, 12, 13 ou 14 dígitos");
            }

            return Modulo10.ComputeGtinDigit(value.Substring(0, value.Length - 1)).Value == value[value.Length - 1]
                ? Result.Success(new Gtin(value))
                : Fail.CheckDigit<Gtin>(GtinErrorCodes.CheckDigit, Name, text!);
        }

        /// <summary>Indica se o texto é um GTIN válido.</summary>
        /// <param name="text">GTIN.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Indica se o texto é válido para cEAN e cEANTrib da NF-e: um GTIN válido ou o literal <see cref="NoGtin"/>.</summary>
        /// <param name="text">Conteúdo do campo.</param>
        /// <returns><see langword="true"/> para GTIN válido ou <c>SEM GTIN</c> (exatamente, em maiúsculas).</returns>
        public static bool IsValidForNfe(string? text) => string.Equals(text, NoGtin, StringComparison.Ordinal) || IsValid(text);

        /// <summary>O GTIN, que não tem máscara.</summary>
        /// <returns>Os dígitos.</returns>
        public override string Format() => Value;

        /// <summary>O GTIN é dado público: devolve o mesmo que <see cref="Format"/>.</summary>
        /// <returns>Os dígitos.</returns>
        public override string Mask() => Value;
    }

    /// <summary>Produto encontrado no Cadastro Centralizado de GTIN (CCG).</summary>
    public sealed class GtinRegistration
    {
        /// <summary>Cria o resultado da consulta.</summary>
        /// <param name="gtin">GTIN consultado.</param>
        /// <param name="description">Descrição do produto.</param>
        /// <param name="ncm">NCM do produto, com 8 dígitos.</param>
        /// <exception cref="ArgumentNullException">Algum argumento é nulo.</exception>
        public GtinRegistration(Gtin gtin, string description, string ncm)
        {
            Gtin = Guard.NotNull(gtin, nameof(gtin));
            Description = Guard.NotNull(description, nameof(description));
            Ncm = Guard.NotNull(ncm, nameof(ncm));
        }

        /// <summary>GTIN consultado.</summary>
        public Gtin Gtin { get; }

        /// <summary>Descrição do produto.</summary>
        public string Description { get; }

        /// <summary>NCM do produto.</summary>
        public string Ncm { get; }
    }

    /// <summary>Porta de consulta ao Cadastro Centralizado de GTIN (CCG), usado pela SEFAZ na autorização da NF-e.</summary>
    /// <remarks>Notas técnicas da NF-e sobre a validação do GTIN no CCG da GS1 Brasil. Sem implementação HTTP na biblioteca.</remarks>
    public interface IGtinRegistryQuery
    {
        /// <summary>Consulta o GTIN no CCG.</summary>
        /// <param name="gtin">GTIN já validado.</param>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        /// <returns>O produto; ou a falha com o motivo (GTIN não cadastrado, serviço indisponível...).</returns>
        Task<Result<GtinRegistration>> QueryAsync(Gtin gtin, CancellationToken cancellationToken = default);
    }
}
