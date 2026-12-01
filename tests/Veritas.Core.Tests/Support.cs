using System;
using Xunit;

namespace VeritasLib.Tests
{
    internal static class Support
    {
        internal const string Uninitialized = "O Result não foi inicializado. Crie-o com Result.Success ou Result.Failure.";

        internal static readonly Error ErrorA = new Error("VER.A", "Erro A", "CampoA");

        internal static readonly Error ErrorB = new Error("VER.B", "Erro B");

        internal static readonly Error ErrorC = new Error("VER.C", "Erro C", "CampoC", Severity.Warning);

        internal static void ThrowsNull(string parameter, Action action)
        {
            var exception = Assert.Throws<ArgumentNullException>(action);
            Assert.Equal(parameter, exception.ParamName);
        }

        internal static void ThrowsArgument(string parameter, string message, Action action)
        {
            var exception = Assert.Throws<ArgumentException>(action);
            Assert.Equal(parameter, exception.ParamName);
            Assert.StartsWith(message, exception.Message, StringComparison.Ordinal);
        }

        internal static void ThrowsOutOfRange(string parameter, string message, Action action)
        {
            var exception = Assert.Throws<ArgumentOutOfRangeException>(action);
            Assert.Equal(parameter, exception.ParamName);
            Assert.StartsWith(message, exception.Message, StringComparison.Ordinal);
        }

        internal static void ThrowsInvalidOperation(string message, Action action)
        {
            var exception = Assert.Throws<InvalidOperationException>(action);
            Assert.Equal(message, exception.Message);
        }

        internal static void AssertFailure<T>(Result<T> result, params string[] codes)
        {
            Assert.True(result.IsFailure);
            Assert.Equal(codes, System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(result.Errors, e => e.Code)));
        }

        internal static Error SingleError<T>(Result<T> result) => Assert.Single(result.Errors);
    }
}
