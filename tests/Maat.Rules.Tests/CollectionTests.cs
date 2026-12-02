using System;
using System.Collections;
using System.Collections.Generic;
using MaatLib.Rules.Collections;
using Xunit;

namespace MaatLib.Rules.Tests
{
    public sealed class CollectionTests
    {
        [Theory]
        [InlineData(0, false)]
        [InlineData(1, true)]
        [InlineData(3, true)]
        [InlineData(4, false)]
        public void Count_ForaDoIntervalo_Falha(int size, bool valid)
        {
            Assert.Equal(valid, Check.Run(new int[size], b => b.Count(1, 3)).IsSuccess);
            Assert.Equal(valid, Check.Run<IEnumerable?>(new ArrayList(new int[size]), b => b.Count(1, 3)).IsSuccess);
        }

        [Fact]
        public void Count_SobrecargasEArgumentos()
        {
            Check.Overloads(new int[4], CollectionErrorCodes.Count, "O campo Value deve ter entre 1 e 3 itens; tem 4.", (b, m, c) => b.Count(1, 3, m, c), (b, m, c) => b.Count(1, 3, m, c));
            Check.Overloads(new int[0], CollectionErrorCodes.MinCount, "O campo Value deve ter pelo menos 2 itens; tem 0.", (b, m, c) => b.MinCount(2, m, c), (b, m, c) => b.MinCount(2, m, c));
            Check.Overloads(new int[3], CollectionErrorCodes.MaxCount, "O campo Value deve ter no máximo 2 itens; tem 3.", (b, m, c) => b.MaxCount(2, m, c), (b, m, c) => b.MaxCount(2, m, c));
            Check.Valid(new int[2], b => b.Count(2, 2).MinCount(2).MaxCount(2).MinCount(0).MaxCount(int.MaxValue));
            Check.Invalid(new int[1], b => b.MinCount(2), CollectionErrorCodes.MinCount);
            Check.Invalid(new int[3], b => b.MaxCount(2), CollectionErrorCodes.MaxCount);
            Check.Valid<int[]?>(null, b => b.Count(1, 2).MinCount(1).MaxCount(0));
            Check.ThrowsOutOfRange("min", () => Check.Run(new int[0], b => b.Count(-1, 2)));
            Check.ThrowsOutOfRange("max", () => Check.Run(new int[0], b => b.Count(2, 1)));
            Check.ThrowsOutOfRange("min", () => Check.Run(new int[0], b => b.MinCount(-1)));
            Check.ThrowsOutOfRange("max", () => Check.Run(new int[0], b => b.MaxCount(-1)));
            Check.Valid(new int[0], b => b.Count(0, 0));
        }

        [Fact]
        public void NoNullItems_ItemNulo_Falha()
        {
            Check.Valid(new[] { "a", "b" }, b => b.NoNullItems());
            Check.Valid(new string[0], b => b.NoNullItems());
            Check.Valid<string?[]?>(null, b => b.NoNullItems());
            Check.Overloads(new[] { "a", null }, CollectionErrorCodes.NoNullItems, "O campo Value não pode ter itens nulos.", (b, m, c) => b.NoNullItems(m, c), (b, m, c) => b.NoNullItems(m, c));
        }

        [Fact]
        public void Unique_ChaveRepetida_FalhaComPrimeiraRepetida()
        {
            Check.Valid(new[] { 1, 2, 3 }, b => b.Unique());
            Check.Valid(new int[0], b => b.Unique());
            Check.Valid<int[]?>(null, b => b.Unique());
            Check.Invalid(new[] { 1, 2, 2, 3, 3 }, b => b.Unique(), CollectionErrorCodes.Unique, "O campo Value não pode ter itens repetidos (2).");
            Check.Valid(new[] { "a", "bb" }, b => b.Unique(x => x.Length));
            Check.Invalid(new[] { "a", "bb", "cc", "d" }, b => b.Unique(x => x.Length), CollectionErrorCodes.Unique, "O campo Value não pode ter itens repetidos (2).");
            Check.Overloads(new[] { 1, 1 }, CollectionErrorCodes.Unique, "O campo Value não pode ter itens repetidos (1).", (b, m, c) => b.Unique(m, c), (b, m, c) => b.Unique(m, c));
            Check.Overloads(new[] { 1, 3 }, CollectionErrorCodes.Unique, "O campo Value não pode ter itens repetidos (1).", (b, m, c) => b.Unique(x => x % 2, m, c), (b, m, c) => b.Unique(x => x % 2, m, c));
            Check.ThrowsNull("key", () => Check.Run(new[] { 1 }, b => b.Unique((Func<int, int>)null!)));
        }

        [Fact]
        public void ContainsItem_PresencaDoItem()
        {
            Check.Valid(new[] { 1, 2 }, b => b.ContainsItem(2).NotContainsItem(3));
            Check.Valid<int[]?>(null, b => b.ContainsItem(2).NotContainsItem(2));
            Check.Invalid(new int[0], b => b.ContainsItem(2), CollectionErrorCodes.ContainsItem);
            Check.Overloads(new[] { 1 }, CollectionErrorCodes.ContainsItem, "O campo Value deve conter 2.", (b, m, c) => b.ContainsItem(2, m, c), (b, m, c) => b.ContainsItem(2, m, c));
            Check.Overloads(new[] { 1, 2 }, CollectionErrorCodes.NotContainsItem, "O campo Value não pode conter 2.", (b, m, c) => b.NotContainsItem(2, m, c), (b, m, c) => b.NotContainsItem(2, m, c));
            Check.Valid(new string?[] { null }, b => b.ContainsItem(null));
        }

        [Theory]
        [InlineData(new int[0], true, false, true)]
        [InlineData(new[] { 2, 4 }, true, true, false)]
        [InlineData(new[] { 1, 3 }, false, false, true)]
        [InlineData(new[] { 1, 2 }, false, true, false)]
        [InlineData(new[] { 2, 1 }, false, true, false)]
        public void Quantificadores_ConformePredicado(int[] items, bool all, bool any, bool none)
        {
            Func<int, bool> even = x => x % 2 == 0;
            Assert.Equal(all, Check.Run(items, b => b.All(even)).IsSuccess);
            Assert.Equal(any, Check.Run(items, b => b.Any(even)).IsSuccess);
            Assert.Equal(none, Check.Run(items, b => b.None(even)).IsSuccess);
        }

        [Fact]
        public void Quantificadores_SobrecargasEArgumentos()
        {
            Func<int, bool> even = x => x % 2 == 0;
            Check.Overloads(new[] { 1 }, CollectionErrorCodes.All, "Todos os itens de Value devem atender à condição.", (b, m, c) => b.All(even, m, c), (b, m, c) => b.All(even, m, c));
            Check.Overloads(new[] { 1 }, CollectionErrorCodes.Any, "Pelo menos um item de Value deve atender à condição.", (b, m, c) => b.Any(even, m, c), (b, m, c) => b.Any(even, m, c));
            Check.Overloads(new[] { 2 }, CollectionErrorCodes.None, "Nenhum item de Value pode atender à condição.", (b, m, c) => b.None(even, m, c), (b, m, c) => b.None(even, m, c));
            Check.Valid<int[]?>(null, b => b.All(even).Any(even).None(_ => true));
            Check.ThrowsNull("predicate", () => Check.Run(new[] { 1 }, b => b.All(null!)));
            Check.ThrowsNull("predicate", () => Check.Run(new[] { 1 }, b => b.Any(null!)));
            Check.ThrowsNull("predicate", () => Check.Run(new[] { 1 }, b => b.None(null!)));
        }

        [Theory]
        [InlineData(new int[0], true, true)]
        [InlineData(new[] { 1 }, true, true)]
        [InlineData(new[] { 1, 1, 2 }, true, false)]
        [InlineData(new[] { 3, 2, 2 }, false, true)]
        [InlineData(new[] { 1, 3, 2 }, false, false)]
        [InlineData(new[] { 2, 1, 3 }, false, false)]
        public void Ordered_ConformeDirecao(int[] items, bool ascending, bool descending)
        {
            Assert.Equal(ascending, Check.Run(items, b => b.Ordered(SortDirection.Ascending)).IsSuccess);
            Assert.Equal(descending, Check.Run(items, b => b.Ordered(SortDirection.Descending)).IsSuccess);
            Assert.Equal(descending, Check.Run(items, b => b.Ordered(Comparer<int>.Create((x, y) => y.CompareTo(x)), SortDirection.Ascending)).IsSuccess);
        }

        [Fact]
        public void Ordered_SobrecargasEArgumentos()
        {
            var ignoreCase = StringComparer.OrdinalIgnoreCase;
            Check.Valid(new[] { "a", "B", "c" }, b => b.Ordered(ignoreCase, SortDirection.Ascending));
            Check.Invalid(new[] { "a", "B", "c" }, b => b.Ordered(StringComparer.Ordinal, SortDirection.Ascending), CollectionErrorCodes.Ordered);
            Check.ThrowsNull("comparer", () => Check.Run(new[] { "a" }, b => b.Ordered(null!, SortDirection.Descending)));
            Check.Overloads(new[] { 2, 1 }, CollectionErrorCodes.Ordered, "Os itens de Value devem estar em ordem crescente.", (b, m, c) => b.Ordered(SortDirection.Ascending, m, c), (b, m, c) => b.Ordered(SortDirection.Ascending, m, c));
            Check.Overloads(new[] { 1, 2 }, CollectionErrorCodes.Ordered, "Os itens de Value devem estar em ordem decrescente.", (b, m, c) => b.Ordered(SortDirection.Descending, m, c), (b, m, c) => b.Ordered(SortDirection.Descending, m, c));
            Check.Overloads(new[] { "b", "A" }, CollectionErrorCodes.Ordered, "Os itens de Value devem estar em ordem crescente.", (b, m, c) => b.Ordered(ignoreCase, SortDirection.Ascending, m, c), (b, m, c) => b.Ordered(ignoreCase, SortDirection.Ascending, m, c));
            Check.Valid<int[]?>(null, b => b.Ordered(SortDirection.Ascending));
        }

        [Fact]
        public void ForEach_ItemInvalido_ErroComIndiceNoCaminho()
        {
            var order = new Order { Items = new[] { new Item(1), null, new Item(2), new Item(-1), new Item(0) } };
            var result = Maat.For(order).Field(x => x.Items).ForEach(new ItemContract()).Validate();
            Assert.Equal(
                new[]
                {
                    new Error(CoreErrorCodes.GreaterThan, "O campo Price deve ser maior que 0.", "Items[3].Price"),
                    new Error(CoreErrorCodes.GreaterThan, "O campo Price deve ser maior que 0.", "Items[4].Price"),
                },
                result.Errors);

            Assert.True(Maat.For(new Order { Items = new[] { new Item(1) } }).Field(x => x.Items).ForEach(new ItemContract()).Validate().IsSuccess);
            Assert.True(Maat.For(new Order()).Field(x => x.Items).ForEach(new ItemContract()).Validate().IsSuccess);
        }

        [Fact]
        public void ForEach_ErroSemCampo_UsaSoIndice()
        {
            var result = Maat.For(new Order { Items = new[] { new Item(1), new Item(2) } }).Field(x => x.Items).ForEach(new RejectAll()).Validate();
            Assert.Equal(new[] { new Error("X", "m", "Items[0]"), new Error("X", "m", "Items[1]") }, result.Errors);
        }

        [Fact]
        public void ForEach_ArgumentosNulos_Lancam()
        {
            Check.ThrowsNull("contract", () => Maat.For(new Order()).Field(x => x.Items).ForEach<Order, Item?, Item?>(null!));
            Check.ThrowsNull("builder", () => CollectionRules.ForEach((IRuleBuilder<Order, IEnumerable<Item?>?>)null!, new ItemContract()));
        }

        [Fact]
        public void NullBuilder_TodasAsExtensoes_Lancam()
        {
            IRuleBuilder<Order, IEnumerable?> plain = null!;
            IRuleBuilder<Order, IEnumerable<int>?> typed = null!;
            Check.ThrowsNull("builder", () => plain.Count(0, 1));
            Check.ThrowsNull("builder", () => plain.MinCount(0, _ => "m"));
            Check.ThrowsNull("builder", () => typed.Unique(x => x, _ => "m"));
            Check.ThrowsNull("builder", () => typed.Ordered(Comparer<int>.Default, SortDirection.Ascending, _ => "m"));
        }

        public sealed class Item
        {
            public Item(decimal price) => Price = price;

            public decimal Price { get; }
        }

        public sealed class Order
        {
            public IReadOnlyList<Item?>? Items { get; set; }
        }

        private sealed class ItemContract : Contract<Item?>
        {
            protected override IContractBuilder<Item?> Define(IContractBuilder<Item?> contract) =>
                contract.Field(x => x!.Price).GreaterThan(0m);
        }

        private sealed class RejectAll : IValidator<Item?, Item?>
        {
            public Result<Item?> Validate(Item? input) => Result.Failure<Item?>(new ErrorCollection(new[] { new Error("X", "m", null) }));
        }
    }
}
