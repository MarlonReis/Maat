namespace VeritasLib.Internal
{
    /// <summary>Testes de caracteres ASCII, sem depender da cultura.</summary>
    internal static class AsciiChar
    {
        internal static bool IsDigit(char value) => value >= '0' && value <= '9';

        internal static bool IsUpperLetter(char value) => value >= 'A' && value <= 'Z';
    }
}
