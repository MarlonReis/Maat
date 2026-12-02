using MaatLib.Fluent;

namespace MaatLib.Rules.Internal
{
    /// <summary>Aplica uma regra de outro tipo depois de converter o valor sem perda, como <c>int</c> para <c>long</c>.</summary>
    internal sealed class MappedRule<T, TFrom, TTo> : IFieldRule<T, TFrom>
    {
        private readonly IFieldRule<T, TTo> inner;
        private readonly System.Func<TFrom, TTo> map;

        internal MappedRule(IFieldRule<T, TTo> inner, System.Func<TFrom, TTo> map)
        {
            this.inner = inner;
            this.map = map;
        }

        public string Code => inner.Code;

        public string DefaultMessage => inner.DefaultMessage;

        public RuleOutcome Evaluate(T instance, TFrom value) => inner.Evaluate(instance, map(value));
    }
}
