using System;

namespace MaatLib.Rules.Formats
{
    /// <summary>Formatos de texto de GUID aceitos por <c>Guid()</c>, combináveis com <c>|</c>.</summary>
    /// <remarks>Os nomes seguem os especificadores de <see cref="System.Guid.ToString(string)"/>.</remarks>
    [Flags]
    public enum GuidFormats
    {
        /// <summary>Nenhum formato. Não é aceito por <c>Guid()</c>.</summary>
        None = 0,

        /// <summary>32 dígitos: <c>00000000000000000000000000000000</c>.</summary>
        N = 1,

        /// <summary>Com hifens: <c>00000000-0000-0000-0000-000000000000</c>.</summary>
        D = 2,

        /// <summary>Com hifens entre chaves: <c>{00000000-0000-0000-0000-000000000000}</c>.</summary>
        B = 4,

        /// <summary>Com hifens entre parênteses: <c>(00000000-0000-0000-0000-000000000000)</c>.</summary>
        P = 8,

        /// <summary>Todos os formatos.</summary>
        All = N | D | B | P,
    }
}
