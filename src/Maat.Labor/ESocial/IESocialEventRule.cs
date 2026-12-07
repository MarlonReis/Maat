namespace MaatLib.Labor.ESocial
{
    /// <summary>Regra de ordem ou dependência entre eventos do eSocial, conferida sobre o histórico dos eventos já aceitos.</summary>
    /// <remarks>
    /// Cada regra oficial do leiaute S-1.3 (<c>REGRA_*</c>) é uma classe própria, com o nome oficial no código de erro. Novas regras entram como
    /// novas classes registradas em <see cref="ESocialEventSequence"/>, sem editar as existentes.
    /// </remarks>
    /// <example>
    /// <code>
    /// var sequence = new ESocialEventSequence(ESocialEventSequence.DefaultRules(clock).Concat(new[] { minhaRegra }));
    /// </code>
    /// </example>
    public interface IESocialEventRule
    {
        /// <summary>Código de erro estável (ex.: <c>MAAT.ESOCIAL.REGRA_EXISTE_INFO_EMPREGADOR</c>).</summary>
        string Code { get; }

        /// <summary>Mensagem padrão em pt-BR; <c>{0}</c> recebe o código do evento e <c>{1}</c> a posição na sequência.</summary>
        string DefaultMessage { get; }

        /// <summary>Indica se o evento pode ser aceito depois dos eventos do histórico.</summary>
        /// <param name="current">Evento conferido.</param>
        /// <param name="history">Eventos já aceitos.</param>
        /// <returns><see langword="true"/> quando a regra é atendida ou não se aplica ao evento.</returns>
        bool Accepts(ESocialEvent current, ESocialHistory history);
    }
}
