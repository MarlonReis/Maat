using System;
using MaatLib.Time;

namespace MaatLib.Tax.ReceitaFederal
{
    /// <summary>Código da natureza da receita (3 dígitos) de uma das Tabelas 4.3.10 a 4.3.17 da EFD-Contribuições.</summary>
    /// <remarks>
    /// Guia Prático da EFD-Contribuições: registros M410/M810 e campo <c>NAT_BC_CRED</c>/<c>COD_NAT</c>; o mesmo código pode
    /// existir em mais de uma tabela, por isso a chave é a tabela mais o código. Consulte por <see cref="TaxTables.FindNatureOfRevenue"/>.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;NatureOfRevenue&gt; nature = TaxTables.Embedded.FindNatureOfRevenue("4.3.13", "101"); // adubos e fertilizantes
    /// </code>
    /// </example>
    public sealed class NatureOfRevenue : TaxCode<NatureOfRevenue>
    {
        internal NatureOfRevenue(string table, string value, Validity validity, string description)
            : base(value)
            => (Table, Validity, Description) = (table, validity, description);

        /// <summary>Tabela da EFD-Contribuições (de <c>4.3.10</c> a <c>4.3.17</c>).</summary>
        public string Table { get; }

        /// <summary>Vigência do código.</summary>
        public Validity Validity { get; }

        /// <summary>Descrição oficial.</summary>
        public string Description { get; }

        /// <summary>Indica se o código está vigente na data.</summary>
        /// <param name="date">Data de referência.</param>
        /// <returns><see langword="true"/> quando a data está na vigência.</returns>
        public bool IsInForceOn(DateTime date) => Validity.Contains(date);
    }
}
