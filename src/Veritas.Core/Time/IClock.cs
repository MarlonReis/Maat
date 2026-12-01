using System;

namespace VeritasLib.Time
{
    /// <summary>Porta para a data e a hora atuais, permitindo testar regras dependentes de vigência.</summary>
    /// <remarks>Receba um <see cref="IClock"/> no construtor (inversão de dependência) em vez de ler <see cref="DateTime.Now"/>.</remarks>
    public interface IClock
    {
        /// <summary>Data atual, sem hora.</summary>
        DateTime Today { get; }

        /// <summary>Data e hora atuais, com deslocamento de fuso.</summary>
        DateTimeOffset Now { get; }
    }
}
