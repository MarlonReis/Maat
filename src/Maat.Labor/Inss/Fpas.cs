using MaatLib.Algorithms;
using MaatLib.Labor.Internal;

namespace MaatLib.Labor.Inss
{
    /// <summary>Código FPAS (Fundo de Previdência e Assistência Social): 3 dígitos, o último DV módulo 11 com pesos 3 e 2.</summary>
    /// <remarks>
    /// IN RFB 2.110/2022 e eSocial, leiaute S-1.3, Tabela 04 (campo <c>fpas</c> do S-1020). O FPAS define a combinação de terceiros
    /// (outras entidades e fundos) devida sobre a folha; o código de terceiros informado deve ser compatível com ele.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Fpas&gt; fpas = Fpas.Create("515");
    /// </code>
    /// </example>
    public sealed class Fpas : LaborCode<Fpas>, System.IEquatable<Fpas>
    {
        private static readonly WeightSequence Weights = WeightSequence.Explicit(3, 2);
        private static readonly Modulo11Policy Policy = Modulo11Policy.Complement();

        internal Fpas(string value)
            : base(value)
        {
        }

        public bool Equals(Fpas? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return string.Equals(ToString(), other.ToString(), System.StringComparison.Ordinal);
        }

        public override bool Equals(object? obj) => obj is Fpas other && Equals(other);

        public override int GetHashCode() => ToString().GetHashCode();

        /// <summary>Cria o FPAS a partir do código, conferindo o DV e a tabela embutida.</summary>
        /// <param name="text">Código de 3 dígitos (ex.: <c>515</c> ou <c>51-5</c>).</param>
        /// <returns>Sucesso com o FPAS; ou falha <see cref="InssErrorCodes.Fpas"/> (formato, DV ou código inexistente).</returns>
        /// <remarks>IN RFB 2.110/2022; eSocial S-1.3, Tabela 04.</remarks>
        public static Result<Fpas> Create(string? text) => Create(text, LaborTables.Embedded);

        /// <summary>Cria o FPAS a partir do código, conferindo o DV e as tabelas informadas.</summary>
        /// <param name="text">Código de 3 dígitos.</param>
        /// <param name="tables">Tabelas do módulo.</param>
        /// <returns>Sucesso com o FPAS; falha <see cref="InssErrorCodes.Fpas"/>; ou a falha do provedor.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="tables"/> é nulo.</exception>
        /// <remarks>IN RFB 2.110/2022; eSocial S-1.3, Tabela 04.</remarks>
        public static Result<Fpas> Create(string? text, LaborTables tables)
        {
            Guard.NotNull(tables, nameof(tables));
            var value = Chars.Clean(text);
            if (!Chars.AreDigits(value, 3))
            {
                return Fail.Format<Fpas>(InssErrorCodes.Fpas, "código FPAS", text, "3 dígitos");
            }

            return Modulo11.ComputeDigit(value.Substring(0, 2), Weights, Policy).Value == value[2]
                ? tables.FindFpas(value)
                : Fail.CheckDigit<Fpas>(InssErrorCodes.Fpas, "código FPAS", text);
        }

        /// <summary>Indica se o texto é um FPAS válido.</summary>
        /// <param name="text">Código.</param>
        /// <returns><see langword="true"/> quando <see cref="Create(string?)"/> teria sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;
    }
}
