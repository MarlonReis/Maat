namespace MaatLib.Rules
{
    /// <summary>Códigos de erro estáveis da área Presença (<c>MAAT.PRESENCE.*</c>). O ERP decide pelo código, nunca pelo texto.</summary>
    public static class PresenceErrorCodes
    {
        /// <summary><c>MAAT.PRESENCE.NOT_DEFAULT</c>: Valor igual a <c>default(T)</c>, como 0, <c>Guid.Empty</c> ou <c>DateTime.MinValue</c>.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} não pode ter o valor padrão.</c></remarks>
        public const string NotDefault = "MAAT.PRESENCE.NOT_DEFAULT";

        /// <summary><c>MAAT.PRESENCE.HAS_VALUE</c>: <c>Nullable&lt;T&gt;</c> sem valor.</summary>
        /// <remarks>Mensagem padrão: <c>O campo {field} deve ter um valor.</c></remarks>
        public const string HasValue = "MAAT.PRESENCE.HAS_VALUE";
    }
}
