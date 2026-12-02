using System;

namespace MaatLib.Rules.Internal
{
    /// <summary>Valores e verificação de enums, com as sobrecargas genéricas quando a plataforma as tem.</summary>
    internal static class EnumValues<TEnum>
        where TEnum : struct, Enum
    {
        internal static TEnum[] All { get; } =
#if NETSTANDARD2_0
            (TEnum[])Enum.GetValues(typeof(TEnum));
#else
            Enum.GetValues<TEnum>();
#endif

        internal static bool IsDefined(TEnum value) =>
#if NETSTANDARD2_0
            Enum.IsDefined(typeof(TEnum), value);
#else
            Enum.IsDefined(value);
#endif
    }
}
