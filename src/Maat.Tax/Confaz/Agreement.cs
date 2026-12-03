using MaatLib.Time;

namespace MaatLib.Tax.Confaz
{
    /// <summary>Convênio, protocolo ou ajuste SINIEF a que uma UF aderiu, com a vigência da adesão.</summary>
    /// <remarks>
    /// LC 24/1975 (convênios do CONFAZ) e Regimento do CONFAZ (protocolos entre UFs e ajustes SINIEF). A adesão de cada UF muda com frequência:
    /// a tabela <c>convenios</c> (<c>codigo;uf;inicio;fim;descricao</c>) vem do ERP por <see cref="Tables.ITableProvider"/>; a embutida está vazia.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Agreement&gt; protocol = tables.FindAgreement("PROTOCOLO ICMS 41/2008", "SP", DateTime.Today);
    /// </code>
    /// </example>
    public sealed class Agreement
    {
        internal Agreement(string code, string state, Validity validity, string description)
        {
            Code = code;
            State = state;
            Validity = validity;
            Description = description;
        }

        /// <summary>Identificação do ato (por exemplo, <c>CONVÊNIO ICMS 142/2018</c>).</summary>
        public string Code { get; }

        /// <summary>UF que aderiu.</summary>
        public string State { get; }

        /// <summary>Vigência da adesão.</summary>
        public Validity Validity { get; }

        /// <summary>Descrição ou objeto do ato.</summary>
        public string Description { get; }
    }
}
