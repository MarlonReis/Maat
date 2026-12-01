using System;
using System.Globalization;
using VeritasLib.Internal;

namespace VeritasLib.Time
{
    /// <summary>Período de vigência de uma norma, alíquota ou tabela, com início e fim opcional, ambos inclusivos.</summary>
    /// <remarks>Só a parte de data é considerada; a hora é descartada. Imutável, com igualdade por valor.</remarks>
    /// <example>
    /// <code>
    /// var vigencia = new Validity(new DateTime(2026, 1, 1), new DateTime(2026, 12, 31));
    /// bool vale = vigencia.Contains(new DateTime(2026, 7, 1)); // true
    /// </code>
    /// </example>
    public sealed class Validity : IEquatable<Validity>
    {
        /// <summary>Cria a vigência.</summary>
        /// <param name="start">Primeiro dia de vigência.</param>
        /// <param name="end">Último dia de vigência, ou <see langword="null"/> para vigência sem fim.</param>
        /// <exception cref="ArgumentException"><paramref name="end"/> é anterior a <paramref name="start"/>.</exception>
        public Validity(DateTime start, DateTime? end = null)
        {
            Start = start.Date;
            End = end?.Date;
            if (End < Start)
            {
                throw new ArgumentException(CoreMessages.Format(CoreMessages.ValidityEndBeforeStart, Start, End), nameof(end));
            }
        }

        /// <summary>Primeiro dia de vigência.</summary>
        public DateTime Start { get; }

        /// <summary>Último dia de vigência, ou <see langword="null"/> quando não há fim.</summary>
        public DateTime? End { get; }

        /// <summary>Compara duas vigências por valor.</summary>
        /// <param name="left">Primeira vigência.</param>
        /// <param name="right">Segunda vigência.</param>
        /// <returns><see langword="true"/> quando início e fim são iguais.</returns>
        public static bool operator ==(Validity? left, Validity? right) => Equals(left, right);

        /// <summary>Compara duas vigências por valor.</summary>
        /// <param name="left">Primeira vigência.</param>
        /// <param name="right">Segunda vigência.</param>
        /// <returns><see langword="true"/> quando início ou fim diferem.</returns>
        public static bool operator !=(Validity? left, Validity? right) => !Equals(left, right);

        /// <summary>Indica se a data está dentro da vigência.</summary>
        /// <param name="date">Data a verificar; a hora é ignorada.</param>
        /// <returns><see langword="true"/> quando a data está entre o início e o fim, inclusive.</returns>
        public bool Contains(DateTime date) => date.Date >= Start && !(date.Date > End);

        /// <summary>Indica se as duas vigências têm ao menos um dia em comum.</summary>
        /// <param name="other">Outra vigência.</param>
        /// <returns><see langword="true"/> quando há sobreposição.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="other"/> é nulo.</exception>
        public bool Overlaps(Validity other)
        {
            if (other is null)
            {
                throw new ArgumentNullException(nameof(other));
            }

            return Contains(other.Start) || other.Contains(Start);
        }

        /// <summary>Indica se esta vigência é igual a outra.</summary>
        /// <param name="other">Vigência a comparar.</param>
        /// <returns><see langword="true"/> quando início e fim são iguais.</returns>
        public bool Equals(Validity? other) => other is object && Start == other.Start && End == other.End;

        /// <summary>Indica se o objeto é uma <see cref="Validity"/> igual a esta.</summary>
        /// <param name="obj">Objeto a comparar.</param>
        /// <returns><see langword="true"/> quando são iguais.</returns>
        public override bool Equals(object? obj) => Equals(obj as Validity);

        /// <summary>Código de hash baseado no início.</summary>
        /// <returns>O código de hash.</returns>
        public override int GetHashCode() => Start.GetHashCode();

        /// <summary>Representação no formato <c>2026-01-01..2026-12-31</c>, ou <c>2026-01-01..</c> sem fim.</summary>
        /// <returns>O texto da vigência.</returns>
        public override string ToString() =>
            Start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".." + End?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }
}
