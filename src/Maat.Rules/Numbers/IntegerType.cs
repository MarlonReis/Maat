namespace MaatLib.Rules.Numbers
{
    /// <summary>Tipo inteiro de destino usado por <c>FitsIn</c>, com os limites do tipo do .NET.</summary>
    /// <remarks>Imutável. Use as instâncias estáticas, como <see cref="Int32"/>.</remarks>
    /// <example>
    /// <code>
    /// Maat.For(item).Field(x =&gt; x.Quantity).FitsIn(IntegerType.Int32).Validate();
    /// </code>
    /// </example>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1720:Identifier contains type name", Justification = "Os nomes seguem os tipos do .NET de propósito (Int32, Int64...).")]
    public sealed class IntegerType
    {
        private IntegerType(string name, decimal minValue, decimal maxValue)
        {
            Name = name;
            MinValue = minValue;
            MaxValue = maxValue;
        }

        /// <summary><see cref="byte"/>: de 0 a 255.</summary>
        public static IntegerType Byte { get; } = new IntegerType(nameof(System.Byte), byte.MinValue, byte.MaxValue);

        /// <summary><see cref="short"/>: de -32.768 a 32.767.</summary>
        public static IntegerType Int16 { get; } = new IntegerType(nameof(System.Int16), short.MinValue, short.MaxValue);

        /// <summary><see cref="int"/>: de -2.147.483.648 a 2.147.483.647.</summary>
        public static IntegerType Int32 { get; } = new IntegerType(nameof(System.Int32), int.MinValue, int.MaxValue);

        /// <summary><see cref="long"/>: de -9.223.372.036.854.775.808 a 9.223.372.036.854.775.807.</summary>
        public static IntegerType Int64 { get; } = new IntegerType(nameof(System.Int64), long.MinValue, long.MaxValue);

        /// <summary>Nome do tipo do .NET, como <c>Int32</c>, usado no marcador <c>{compare}</c>.</summary>
        public string Name { get; }

        /// <summary>Menor valor do tipo, no marcador <c>{min}</c>.</summary>
        public decimal MinValue { get; }

        /// <summary>Maior valor do tipo, no marcador <c>{max}</c>.</summary>
        public decimal MaxValue { get; }

        /// <summary>Devolve o nome do tipo.</summary>
        /// <returns>O nome, como <c>Int32</c>.</returns>
        public override string ToString() => Name;
    }
}
