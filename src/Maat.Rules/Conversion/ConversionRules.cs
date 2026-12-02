using MaatLib.Fluent;
using MaatLib.Rules.Internal;

namespace MaatLib.Rules.Conversion
{
    /// <summary>Exige valor lógico: <c>true</c>/<c>false</c>, <c>sim</c>/<c>não</c>, <c>S</c>/<c>N</c> ou <c>1</c>/<c>0</c>.</summary>
    internal sealed class IsBooleanRule<T> : Rule<T, string?>
    {
        internal static IsBooleanRule<T> Instance { get; } = new IsBooleanRule<T>();

        public override string Code => ConversionErrorCodes.Boolean;

        public override string DefaultMessage => RuleMessages.ConversionBoolean;

        protected override bool IsValid(T instance, string? value) => Converters.Boolean.Convert(value!).IsSuccess;
    }

    /// <summary>Exige texto conversível pelo conversor informado.</summary>
    internal sealed class ConvertibleRule<T, TTarget> : Rule<T, string?>
    {
        private readonly IValueConverter<TTarget> converter;

        internal ConvertibleRule(IValueConverter<TTarget> converter) => this.converter = converter;

        public override string Code => ConversionErrorCodes.Invalid;

        public override string DefaultMessage => RuleMessages.ConversionInvalid;

        protected override bool IsValid(T instance, string? value) => converter.Convert(value!).IsSuccess;

        protected override RuleOutcome Describe(T instance, string? value) => RuleOutcome.Invalid().WithArgument("compare", converter.TargetName);
    }

    /// <summary>
    /// Aplica uma regra do tipo de destino ao valor convertido. Texto nulo é válido aqui. Texto não conversível não chega a esta regra:
    /// o <see cref="ConvertibleRule{T, TTarget}"/> vem antes no mesmo campo e interrompe o campo quando falha.
    /// </summary>
    internal sealed class ConvertedRule<T, TTarget> : IFieldRule<T, string?>
    {
        private readonly IValueConverter<TTarget> converter;
        private readonly IFieldRule<T, TTarget> inner;

        internal ConvertedRule(IValueConverter<TTarget> converter, IFieldRule<T, TTarget> inner)
        {
            this.converter = converter;
            this.inner = Guard.NotNull(inner, "rule");
        }

        public string Code => inner.Code;

        public string DefaultMessage => inner.DefaultMessage;

        public RuleOutcome Evaluate(T instance, string? value) =>
            value is null ? RuleOutcome.Valid : inner.Evaluate(instance, converter.Convert(value).Value);
    }
}
