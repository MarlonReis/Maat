namespace MaatLib.Rules
{
    /// <summary>Códigos de erro estáveis da área Composição (<c>MAAT.COMPOSITION.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class CompositionErrorCodes
    {
        /// <summary><c>MAAT.COMPOSITION.NOT</c>: Valor que atende às regras negadas.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não pode atender à regra {compare}.</c></remarks>
        public const string Not = "MAAT.COMPOSITION.NOT";

        /// <summary><c>MAAT.COMPOSITION.OR</c>: Valor que não atende a nenhuma das alternativas.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve atender a pelo menos uma das alternativas.</c></remarks>
        public const string Or = "MAAT.COMPOSITION.OR";
    }
}
