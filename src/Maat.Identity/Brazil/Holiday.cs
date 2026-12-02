using System;

namespace MaatLib.Brazil
{
    /// <summary>Tipo de feriado.</summary>
    public enum HolidayKind
    {
        /// <summary>Feriado nacional por lei federal.</summary>
        National = 0,

        /// <summary>Ponto facultativo nacional (Carnaval e Corpus Christi), tratado como dia não útil pelo calendário bancário.</summary>
        Optional = 1,

        /// <summary>Feriado estadual, informado por um <see cref="IHolidayProvider"/> do ERP.</summary>
        State = 2,

        /// <summary>Feriado municipal, informado por um <see cref="IHolidayProvider"/> do ERP.</summary>
        Municipal = 3,
    }

    /// <summary>Um feriado ou ponto facultativo em uma data.</summary>
    /// <remarks>Imutável. Criado pelos provedores de feriados (<see cref="IHolidayProvider"/>).</remarks>
    public sealed class Holiday : IEquatable<Holiday>
    {
        /// <summary>Cria um feriado.</summary>
        /// <param name="date">Data (a hora é descartada).</param>
        /// <param name="name">Nome, como <c>Tiradentes</c>.</param>
        /// <param name="kind">Tipo do feriado.</param>
        /// <exception cref="ArgumentNullException"><paramref name="name"/> é nulo.</exception>
        public Holiday(DateTime date, string name, HolidayKind kind)
        {
            Date = date.Date;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Kind = kind;
        }

        /// <summary>Data do feriado, sem hora.</summary>
        public DateTime Date { get; }

        /// <summary>Nome do feriado.</summary>
        public string Name { get; }

        /// <summary>Tipo do feriado.</summary>
        public HolidayKind Kind { get; }

        /// <summary>Compara data, nome e tipo.</summary>
        /// <param name="other">Outro feriado.</param>
        /// <returns><see langword="true"/> quando os três são iguais.</returns>
        public bool Equals(Holiday? other) =>
            other is object && Date == other.Date && string.Equals(Name, other.Name, StringComparison.Ordinal) && Kind == other.Kind;

        /// <summary>Compara com outro objeto.</summary>
        /// <param name="obj">Outro objeto.</param>
        /// <returns><see langword="true"/> quando é um feriado igual.</returns>
        public override bool Equals(object? obj) => Equals(obj as Holiday);

        /// <summary>Código de hash.</summary>
        /// <returns>O hash da data.</returns>
        public override int GetHashCode() => Date.GetHashCode();

        /// <summary>Data e nome.</summary>
        /// <returns>Texto como <c>2026-04-21 Tiradentes</c>.</returns>
        public override string ToString() => Date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) + " " + Name;
    }
}
