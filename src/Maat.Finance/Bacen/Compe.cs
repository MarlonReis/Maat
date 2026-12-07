using System;
using MaatLib.Finance.Internal;

namespace MaatLib.Finance.Bacen
{
    /// <summary>Código COMPE: número de 3 dígitos que identifica a instituição na compensação e no STR.</summary>
    /// <remarks>Circular BCB 3.927/2019 e regulamento do STR; o código é atribuído pelo Banco Central e vale também nos boletos (posições 1 a 3).</remarks>
    /// <example>
    /// <code>
    /// Result&lt;Compe&gt; compe = Compe.Create("341");
    /// string name = compe.Value.Institution.Name; // "Itaú Unibanco S.A."
    /// </code>
    /// </example>
    public sealed class Compe : FinanceCode<Compe>
    {
        private Compe(string value, FinancialInstitution institution)
            : base(value) => Institution = institution;

        /// <summary>A instituição dona do código, segundo as tabelas embutidas.</summary>
        public FinancialInstitution Institution { get; }

        /// <summary>Cria o código a partir do texto e confere se existe nas tabelas embutidas.</summary>
        /// <param name="text">Texto com 3 dígitos.</param>
        /// <returns>Sucesso com o código; ou falha <see cref="BankErrorCodes.CompeFormat"/> (não tem 3 dígitos) ou <see cref="BankErrorCodes.CompeNotFound"/> (não existe na tabela).</returns>
        /// <remarks>Relação de participantes do STR, publicada pelo Banco Central.</remarks>
        public static Result<Compe> Create(string? text) => Create(text, FinanceTables.Embedded);

        /// <summary>Cria o código a partir do texto e confere se existe nas tabelas informadas.</summary>
        /// <param name="text">Texto com 3 dígitos.</param>
        /// <param name="tables">Tabelas do módulo, por exemplo com a relação completa do ERP.</param>
        /// <returns>Sucesso com o código; ou falha <see cref="BankErrorCodes.CompeFormat"/>, <see cref="BankErrorCodes.CompeNotFound"/> ou a falha do provedor.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<Compe> Create(string? text, FinanceTables tables)
        {
            Guard.NotNull(tables, nameof(tables));
            var value = Chars.Clean(text);
            return Chars.AreDigits(value, 3)
                ? tables.FindInstitution(value).Map(found => new Compe(value, found))
                : Fail.Format<Compe>(BankErrorCodes.CompeFormat, "código COMPE", text, "3 dígitos");
        }

        /// <summary>Indica se o texto é um código COMPE existente nas tabelas embutidas.</summary>
        /// <param name="text">Texto com 3 dígitos.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;
    }

    /// <summary>ISPB: identificador de 8 dígitos da instituição no Sistema de Pagamentos Brasileiro (SPB e Pix).</summary>
    /// <remarks>O ISPB é a raiz de 8 dígitos do CNPJ da instituição (Circular BCB 3.927/2019); é o código usado no Pix (EndToEndId, DICT) e no STR.</remarks>
    /// <example>
    /// <code>
    /// Result&lt;Ispb&gt; ispb = Ispb.Create("60701190");
    /// </code>
    /// </example>
    public sealed class Ispb : FinanceCode<Ispb>
    {
        private Ispb(string value)
            : base(value)
        {
        }

        /// <summary>Cria o ISPB a partir do texto, sem consultar tabelas: qualquer instituição autorizada pode ter um ISPB novo.</summary>
        /// <param name="text">Texto com 8 dígitos.</param>
        /// <returns>Sucesso com o ISPB; ou falha <see cref="BankErrorCodes.IspbFormat"/> quando o texto não tem 8 dígitos.</returns>
        /// <remarks>Regulamento do Pix (Resolução BCB 1/2020) e manual do DICT.</remarks>
        public static Result<Ispb> Create(string? text)
        {
            var value = Chars.Clean(text);
            return Chars.AreDigits(value, 8) ? Result.Success(new Ispb(value)) : Fail.Format<Ispb>(BankErrorCodes.IspbFormat, "ISPB", text, "8 dígitos");
        }

        /// <summary>Indica se o texto é um ISPB bem formado.</summary>
        /// <param name="text">Texto com 8 dígitos.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;
    }

    /// <summary>Instituição financeira ou de pagamento: código COMPE, ISPB e nome.</summary>
    /// <remarks>Relação de participantes do STR e do SPI, publicada pelo Banco Central.</remarks>
    public sealed class FinancialInstitution
    {
        internal FinancialInstitution(string compe, string ispb, string name)
        {
            Compe = compe;
            Ispb = ispb;
            Name = name;
        }

        /// <summary>Código COMPE de 3 dígitos.</summary>
        public string Compe { get; }

        /// <summary>ISPB de 8 dígitos.</summary>
        public string Ispb { get; }

        /// <summary>Nome da instituição.</summary>
        public string Name { get; }
    }
}
