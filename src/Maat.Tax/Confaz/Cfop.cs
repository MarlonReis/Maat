using MaatLib.Tax.Internal;
using MaatLib.Text;

namespace MaatLib.Tax.Confaz
{
    /// <summary>Abrangência do CFOP, dada pelo primeiro dígito, e destino da operação na NF-e (<c>idDest</c>).</summary>
    /// <remarks>Ajuste SINIEF 07/2001: 1 e 5 operações internas; 2 e 6 interestaduais; 3 e 7 com o exterior. MOC da NF-e: <c>idDest</c> 1, 2 e 3.</remarks>
    /// <example>
    /// <code>
    /// bool interstate = Cfop.Create("6102").Value.Scope == OperationScope.Interstate; // true
    /// </code>
    /// </example>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1008:Enums should have zero value", Justification = "Os valores são os do campo idDest da NF-e (1 a 3).")]
    public enum OperationScope
    {
        /// <summary>1: operação interna (dentro da UF).</summary>
        Internal = 1,

        /// <summary>2: operação interestadual.</summary>
        Interstate = 2,

        /// <summary>3: operação com o exterior.</summary>
        Foreign = 3,
    }

    /// <summary>Código Fiscal de Operações e Prestações (CFOP, 4 dígitos) existente na tabela, com sentido e abrangência.</summary>
    /// <remarks>
    /// Convênio s/nº de 1970, Anexo, na redação do Ajuste SINIEF 07/2001 e alterações: 1, 2 e 3 para entradas; 5, 6 e 7 para saídas.
    /// A coerência com o destino (CFOP × UF) é conferida pela regra <c>CompatibleWithDestination</c>.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Cfop&gt; cfop = Cfop.Create("5.102"); // venda de mercadoria adquirida de terceiros
    /// Maat.For(item).Field(x =&gt; x.Cfop).Cfop().CompatibleWithDestination(x =&gt; x.IssuerState, x =&gt; x.DestinationState).Validate();
    /// </code>
    /// </example>
    public sealed class Cfop : TaxCode<Cfop>
    {
        internal Cfop(string value, string description)
            : base(value) => Description = description;

        /// <summary>Descrição oficial.</summary>
        public string Description { get; }

        /// <summary>Sentido: entrada (1, 2 e 3) ou saída (5, 6 e 7).</summary>
        public OperationDirection Direction => Value[0] < '5' ? OperationDirection.Entry : OperationDirection.Exit;

        /// <summary>Abrangência: interna, interestadual ou com o exterior.</summary>
        public OperationScope Scope => Value[0] == '1' || Value[0] == '5' ? OperationScope.Internal : Value[0] == '2' || Value[0] == '6' ? OperationScope.Interstate : OperationScope.Foreign;

        /// <summary>Valida o CFOP nas tabelas embutidas.</summary>
        /// <param name="text">Código com ou sem ponto, como <c>5.102</c>.</param>
        /// <returns>O CFOP; ou a falha <see cref="CfopErrorCodes.Format"/> (não tem 4 dígitos) ou <see cref="CfopErrorCodes.NotFound"/>.</returns>
        public static Result<Cfop> Create(string? text) => Create(text, TaxTables.Embedded);

        /// <summary>Valida o CFOP nas tabelas informadas.</summary>
        /// <param name="text">Código com ou sem ponto.</param>
        /// <param name="tables">Tabelas a consultar.</param>
        /// <returns>O CFOP; ou a falha <see cref="CfopErrorCodes.Format"/>, <see cref="CfopErrorCodes.NotFound"/> ou a do provedor de tabelas.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        public static Result<Cfop> Create(string? text, TaxTables tables)
        {
            Guard.NotNull(tables, nameof(tables));
            var value = Chars.Clean(text);
            return Chars.AreDigits(value, 4) ? tables.FindCfop(value) : Fail.Format<Cfop>(CfopErrorCodes.Format, "CFOP", text, "4 dígitos");
        }

        /// <summary>Indica se o texto é um CFOP existente.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string)"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>CFOP com ponto.</summary>
        /// <returns>Texto no formato <c>0.000</c>.</returns>
        public string Format() => Masker.Apply(Value, "0.000").Value;

        /// <summary>Indica se a abrangência do CFOP corresponde ao destino da operação.</summary>
        /// <param name="destination">Destino da operação (<c>idDest</c>).</param>
        /// <returns><see langword="true"/> quando <see cref="Scope"/> é igual a <paramref name="destination"/>.</returns>
        public bool IsCompatibleWith(OperationScope destination) => Scope == destination;
    }
}
