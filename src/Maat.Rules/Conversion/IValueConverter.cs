namespace MaatLib.Rules.Conversion
{
    /// <summary>Converte texto em um valor de <typeparamref name="TTarget"/>, sempre com cultura e formatos explícitos.</summary>
    /// <typeparam name="TTarget">Tipo de destino.</typeparam>
    /// <remarks>
    /// Implementações devem ser imutáveis e thread-safe e nunca usar a cultura da thread. Para um tipo novo, implemente esta
    /// interface (princípio aberto/fechado) e use-a em <c>ConvertTo</c>. Os conversores prontos estão em <see cref="Converters"/>.
    /// </remarks>
    public interface IValueConverter<TTarget>
    {
        /// <summary>Nome do tipo de destino, usado no marcador <c>{compare}</c>, como <c>Int32</c>.</summary>
        string TargetName { get; }

        /// <summary>Converte o texto.</summary>
        /// <param name="text">Texto a converter.</param>
        /// <returns>O valor convertido; ou a falha <see cref="ConversionErrorCodes.Invalid"/> quando o texto não converte.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="text"/> é nulo.</exception>
        Result<TTarget> Convert(string text);
    }
}
