#if NETSTANDARD2_0
namespace System.Diagnostics.CodeAnalysis
{
    /// <summary>Polyfill interno: o parâmetro de saída não é nulo quando o método retorna o valor informado.</summary>
    [AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
    internal sealed class NotNullWhenAttribute : Attribute
    {
        /// <summary>Cria o atributo.</summary>
        /// <param name="returnValue">Valor de retorno que garante o parâmetro não nulo.</param>
        public NotNullWhenAttribute(bool returnValue) => ReturnValue = returnValue;

        /// <summary>Valor de retorno que garante o parâmetro não nulo.</summary>
        public bool ReturnValue { get; }
    }

    /// <summary>Polyfill interno: o parâmetro de saída pode ser nulo quando o método retorna o valor informado.</summary>
    [AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
    internal sealed class MaybeNullWhenAttribute : Attribute
    {
        /// <summary>Cria o atributo.</summary>
        /// <param name="returnValue">Valor de retorno em que o parâmetro pode ser nulo.</param>
        public MaybeNullWhenAttribute(bool returnValue) => ReturnValue = returnValue;

        /// <summary>Valor de retorno em que o parâmetro pode ser nulo.</summary>
        public bool ReturnValue { get; }
    }
}
#endif
