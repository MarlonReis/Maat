using System;
using MaatLib.Fluent;

namespace MaatLib.Finance.Internal
{
    /// <summary>Regra definida por um predicado sobre o objeto e o valor; o argumento <c>{compare}</c> vem de uma função opcional.</summary>
    /// <remarks>O predicado decide também o tratamento do nulo, porque algumas regras do módulo (presença condicionada) precisam dele.</remarks>
    internal sealed class DelegateRule<T, TField> : IFieldRule<T, TField>
    {
        private readonly Func<string> message;
        private readonly Func<T, TField, bool> accepts;
        private readonly Func<T, object?> compare;

        internal DelegateRule(string code, Func<string> message, Func<T, TField, bool> accepts, Func<T, object?> compare)
        {
            Code = code;
            this.message = message;
            this.accepts = accepts;
            this.compare = compare;
        }

        public string Code { get; }

        public string DefaultMessage => message();

        public RuleOutcome Evaluate(T instance, TField value) =>
            accepts(instance, value) ? RuleOutcome.Valid : RuleOutcome.Invalid().WithArgument("compare", compare(instance));
    }

    /// <summary>Arredondamento monetário explícito do módulo: 2 casas, <see cref="MidpointRounding.AwayFromZero"/>.</summary>
    internal static class Money
    {
        internal static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

        internal static decimal Percent(decimal value, decimal percent) => Round(value * percent / 100m);
    }
}
