namespace MaatLib.Finance.Bacen
{
    /// <summary>Estratégia de dígito verificador de agência e conta de um banco, registrada pelo código COMPE.</summary>
    /// <remarks>
    /// Não há norma única: cada banco publica o próprio cálculo no manual de cobrança ou de integração. Um banco novo entra como nova classe
    /// registrada em <see cref="AccountCheckDigits"/>, sem alterar as existentes. Os métodos recebem a agência e a conta só com dígitos,
    /// já completadas com zeros à esquerda até <see cref="AgencyLength"/> e <see cref="AccountLength"/>.
    /// </remarks>
    /// <example>
    /// <code>
    /// var registry = AccountCheckDigits.Default.With(new MeuBancoCheckDigit());
    /// Result&lt;BankAccount&gt; account = BankAccount.Create("999", "1234", "56789-0", registry);
    /// </code>
    /// </example>
    public interface IAccountCheckDigitCalculator
    {
        /// <summary>Código COMPE do banco.</summary>
        string BankCode { get; }

        /// <summary>Quantidade de dígitos da agência, sem o DV.</summary>
        int AgencyLength { get; }

        /// <summary>Quantidade de dígitos da conta, sem o DV.</summary>
        int AccountLength { get; }

        /// <summary>Calcula o DV da agência.</summary>
        /// <param name="agency">Agência com <see cref="AgencyLength"/> dígitos.</param>
        /// <returns>O DV, ou <see langword="null"/> quando o banco não usa DV na agência.</returns>
        char? ComputeAgencyDigit(string agency);

        /// <summary>Calcula o DV da conta.</summary>
        /// <param name="agency">Agência com <see cref="AgencyLength"/> dígitos.</param>
        /// <param name="account">Conta com <see cref="AccountLength"/> dígitos.</param>
        /// <returns>O DV da conta.</returns>
        char ComputeAccountDigit(string agency, string account);
    }
}
