using System.Collections.Generic;
using VeritasLib.Tests.Fluent;

namespace VeritasLib.Tests.Rules
{
    public sealed class RuleModel
    {
        public string? Text { get; set; } = "abc";

        public string? Blank { get; set; } = " ";

        public string? NullText { get; set; }

        public decimal Amount { get; set; } = 5m;

        public decimal? OptionalAmount { get; set; } = 5m;

        public decimal Minus { get; set; } = -1m;

        public decimal? OptionalMinus { get; set; } = -1m;

        public decimal Ten { get; set; } = 10m;

        public decimal One { get; set; } = 1m;

        public int? OptionalCount { get; set; }

        public Address? Address { get; set; }

        public Address? Home { get; set; } = new Address();

        public IEnumerable<int>? Items { get; set; } = new int[0];

        public IEnumerable<int>? FullItems { get; set; } = new[] { 1 };
    }
}
