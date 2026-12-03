namespace MaatLib.Tax.Sefaz
{
    /// <summary>Estratégia de validação da Inscrição Estadual de uma UF: tamanho, prefixos e dígitos verificadores próprios.</summary>
    /// <remarks>
    /// Cada UF define o próprio leiaute da IE (Convênio ICMS 57/1995 e normas estaduais; roteiro de conferência do SINTEGRA).
    /// Uma UF nova ou uma regra nova entra como uma nova implementação registrada em <see cref="StateRegistrationValidators"/>,
    /// sem editar as existentes. Todas as implementações passam pelos mesmos testes de contrato.
    /// </remarks>
    /// <example>
    /// <code>
    /// IStateRegistrationValidator sp = StateRegistrationValidators.Default.For("SP").Value;
    /// Result&lt;string&gt; ie = sp.Validate("110.042.490.114"); // "110042490114"
    /// </code>
    /// </example>
    public interface IStateRegistrationValidator
    {
        /// <summary>Sigla da UF atendida, em maiúsculas (<c>SP</c>, <c>MG</c>...).</summary>
        string State { get; }

        /// <summary>Valida a inscrição e devolve o valor normalizado (sem máscara, em maiúsculas).</summary>
        /// <param name="registration">Inscrição com ou sem máscara.</param>
        /// <returns>
        /// O valor normalizado; ou a falha <see cref="StateRegistrationErrorCodes.Format"/> (tamanho ou caracteres),
        /// <see cref="StateRegistrationErrorCodes.Prefix"/> (prefixo da UF) ou <see cref="StateRegistrationErrorCodes.CheckDigit"/>.
        /// </returns>
        Result<string> Validate(string registration);

        /// <summary>Aplica a máscara usual da UF a uma inscrição já validada por <see cref="Validate"/>.</summary>
        /// <param name="registration">Valor normalizado devolvido por <see cref="Validate"/>.</param>
        /// <returns>A inscrição com máscara; o próprio valor quando ele não cabe na máscara.</returns>
        string Format(string registration);
    }
}
