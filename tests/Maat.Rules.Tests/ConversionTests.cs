using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using MaatLib.Rules.Conversion;
using MaatLib.Rules.Dates;
using Xunit;

namespace MaatLib.Rules.Tests
{
    public sealed class ConversionTests
    {
        private static readonly IValueConverter<int> Int = Converters.Int32(CultureInfo.InvariantCulture);

        [Theory]
        [InlineData("true", true)]
        [InlineData("FALSE", true)]
        [InlineData("sim", true)]
        [InlineData("Não", true)]
        [InlineData("NAO", true)]
        [InlineData("s", true)]
        [InlineData("N", true)]
        [InlineData("1", true)]
        [InlineData("0", true)]
        [InlineData("yes", false)]
        [InlineData("2", false)]
        [InlineData("", false)]
        [InlineData(" sim", false)]
        public void IsBoolean_ValoresAceitos(string value, bool valid) =>
            Assert.Equal(valid, Check.Run<string?>(value, b => b.IsBoolean()).IsSuccess);

        [Fact]
        public void IsBoolean_Sobrecargas()
        {
            Check.Overloads<string?>("x", ConversionErrorCodes.Boolean, "O campo Value deve ser um valor lógico, como sim ou não.", (b, m, c) => b.IsBoolean(m, c), (b, m, c) => b.IsBoolean(m, c));
            Check.Valid<string?>(null, b => b.IsBoolean());
        }

        [Theory]
        [InlineData("true", true)]
        [InlineData("Sim", true)]
        [InlineData("S", true)]
        [InlineData("1", true)]
        [InlineData("false", false)]
        [InlineData("não", false)]
        [InlineData("n", false)]
        [InlineData("0", false)]
        public void Boolean_Converte(string text, bool expected) => Assert.Equal(Result.Success(expected), Converters.Boolean.Convert(text));

        [Fact]
        public void Converters_TextoInvalido_FalhaComCodigoENome()
        {
            Assert.Equal(Result.Failure<bool>(ConversionErrorCodes.Invalid, "O valor não pode ser convertido para Boolean."), Converters.Boolean.Convert("talvez"));
            Assert.Equal(Result.Failure<int>(ConversionErrorCodes.Invalid, "O valor não pode ser convertido para Int32."), Int.Convert("1.0"));
            Assert.Equal("Boolean", Converters.Boolean.TargetName);
            Assert.Equal("Guid", Converters.Guid.TargetName);
            Assert.Equal("Int32", Int.TargetName);
            Assert.Equal("Int64", Converters.Int64(CultureInfo.InvariantCulture).TargetName);
            Assert.Equal("Decimal", Converters.Decimal(CultureInfo.InvariantCulture).TargetName);
            Assert.Equal("DateTime", Converters.DateTime(new[] { DateFormats.IsoDate }).TargetName);
            Assert.Equal("Status", Converters.Enum<Status>().TargetName);
            Check.ThrowsNull("text", () => Int.Convert(null!));
        }

        [Theory]
        [InlineData("0f8fad5bd9cb469fa16570867728950e")]
        [InlineData("0f8fad5b-d9cb-469f-a165-70867728950e")]
        [InlineData("{0f8fad5b-d9cb-469f-a165-70867728950e}")]
        [InlineData("(0f8fad5b-d9cb-469f-a165-70867728950e)")]
        public void Guid_QuatroFormatos(string text) =>
            Assert.Equal(Result.Success(new Guid("0f8fad5b-d9cb-469f-a165-70867728950e")), Converters.Guid.Convert(text));

        [Fact]
        public void Guid_TextoInvalido_Falha() => Assert.True(Converters.Guid.Convert("0f8fad5b").IsFailure);

        [Theory]
        [InlineData("42", 42)]
        [InlineData("-7", -7)]
        [InlineData("+7", 7)]
        public void Int32_Converte(string text, int expected) => Assert.Equal(Result.Success(expected), Int.Convert(text));

        [Theory]
        [InlineData("1.000")]
        [InlineData("1,000")]
        [InlineData(" 1")]
        [InlineData("1 ")]
        [InlineData("2147483648")]
        [InlineData("")]
        public void Int32_TextoInvalido_Falha(string text) => Cultures.Each(() => Assert.True(Int.Convert(text).IsFailure));

        [Fact]
        public void Int64_Converte()
        {
            var converter = Converters.Int64(CultureInfo.InvariantCulture);
            Assert.Equal(Result.Success(9223372036854775807L), converter.Convert("9223372036854775807"));
            Assert.Equal(Result.Success(-1L), converter.Convert("-1"));
            Assert.True(converter.Convert("9223372036854775808").IsFailure);
            Assert.True(converter.Convert("1.0").IsFailure);
        }

        [Theory]
        [InlineData("pt-BR", "1.234,56", "1234.56")]
        [InlineData("pt-BR", "-1234,5", "-1234.5")]
        [InlineData("pt-BR", "+0,5", "0.5")]
        [InlineData("en-US", "1,234.56", "1234.56")]
        [InlineData("en-US", "12", "12")]
        public void Decimal_ConverteComACultura(string culture, string text, string expected) =>
            Cultures.Each(() => Assert.Equal(Result.Success(decimal.Parse(expected, CultureInfo.InvariantCulture)), Converters.Decimal(CultureInfo.GetCultureInfo(culture)).Convert(text)));

        [Theory]
        [InlineData("pt-BR", "1234.56")]
        [InlineData("pt-BR", "1.2.3")]
        [InlineData("pt-BR", "1,2,3")]
        [InlineData("en-US", "1.234,56")]
        [InlineData("en-US", "99999999999999999999999999999999")]
        [InlineData("en-US", "")]
        public void Decimal_TextoInvalido_Falha(string culture, string text) =>
            Assert.True(Converters.Decimal(CultureInfo.GetCultureInfo(culture)).Convert(text).IsFailure);

        [Fact]
        public void ConversoresNumericos_CulturaNula_Lanca()
        {
            Check.ThrowsNull("culture", () => Converters.Int32(null!));
            Check.ThrowsNull("culture", () => Converters.Int64(null!));
            Check.ThrowsNull("culture", () => Converters.Decimal(null!));
        }

        [Fact]
        public void DateTime_FormatosExatos()
        {
            var converter = Converters.DateTime(new[] { DateFormats.DayMonthYear, DateFormats.IsoDate });
            Cultures.Each(() =>
            {
                Assert.Equal(Result.Success(new DateTime(2024, 2, 29)), converter.Convert("29/02/2024"));
                Assert.Equal(Result.Success(new DateTime(2024, 2, 29)), converter.Convert("2024-02-29"));
                Assert.True(converter.Convert("29/02/2023").IsFailure);
                Assert.True(converter.Convert("02/29/2024").IsFailure);
            });
            Check.ThrowsNull("formats", () => Converters.DateTime(null!));
            Check.ThrowsArgument("formats", () => Converters.DateTime(Array.Empty<string>()));
            Check.ThrowsArgument("formats", () => Converters.DateTime(new[] { DateFormats.IsoDate, null! }));
        }

        [Theory]
        [InlineData("Ativo", Status.Ativo)]
        [InlineData("INATIVO", Status.Inativo)]
        [InlineData("Ínativo", Status.Inativo)]
        public void Enum_ConvertePeloNome(string text, Status expected) => Assert.Equal(Result.Success(expected), Converters.Enum<Status>().Convert(text));

        [Fact]
        public void Enum_NomeComAcentoENumero()
        {
            Assert.Equal(Result.Success(Situacao.Ação), Converters.Enum<Situacao>().Convert("acao"));
            Assert.Equal(Result.Success(Situacao.Ação), Converters.Enum<Situacao>().Convert("Ação"));
            Assert.True(Converters.Enum<Status>().Convert("1").IsFailure);
            Assert.True(Converters.Enum<Status>().Convert("Ativos").IsFailure);
        }

        [Fact]
        public void ConvertTo_TextoNaoConversivel_FalhaEInterrompeOCampo()
        {
            Check.Invalid<string?>("abc", b => b.ConvertTo(Int).GreaterThan(0), ConversionErrorCodes.Invalid, "O campo Value não pode ser convertido para Int32.");
            Check.Invalid<string?>("0", b => b.ConvertTo(Int).GreaterThan(0), CoreErrorCodes.GreaterThan, "O campo Value deve ser maior que 0.");
            Check.Valid<string?>("5", b => b.ConvertTo(Int).GreaterThan(0).LessThan(10));
            Check.Valid<string?>(null, b => b.ConvertTo(Int).GreaterThan(0));
        }

        [Fact]
        public void ConvertTo_Sobrecargas()
        {
            Check.Overloads<string?>("x", ConversionErrorCodes.Invalid, "O campo Value não pode ser convertido para Int32.", (b, m, c) => b.ConvertTo(Int, m, c), (b, m, c) => b.ConvertTo(Int, m, c));
            Check.Overloads<string?>("0", CoreErrorCodes.GreaterThan, "O campo Value deve ser maior que 0.", (b, m, c) => b.ConvertTo(Int).GreaterThan(0, m, c), (b, m, c) => b.ConvertTo(Int).GreaterThan(0, m, c));
            Check.ThrowsNull("converter", () => Check.Run<string?>("1", b => b.ConvertTo((IValueConverter<int>)null!)));
            Check.ThrowsNull("converter", () => Check.Run<string?>("1", b => b.ConvertTo((IValueConverter<int>)null!, _ => "m")));
            Check.ThrowsNull("rule", () => Check.Run<string?>("1", b => b.ConvertTo(Int).AddRule(null!)));
            Check.ThrowsNull("rule", () => Check.Run<string?>("1", b => b.ConvertTo(Int).AddRule(null!, _ => "m")));
        }

        [Fact]
        public void ConvertTo_ModificadoresDoConstrutor_ValemParaOCampoDeTexto()
        {
            var error = Check.Error<string?>("0", b => b.ConvertTo(Int).GreaterThan(0).WithMessage("{field} {value}").WithCode("X.1").WithSeverity(Severity.Warning).WithName("Quantidade"));
            Assert.Equal(new Error("X.1", "Quantidade 0", "Value", Severity.Warning), error);
            Check.Invalid<string?>("0", b => b.ConvertTo(Int).GreaterThan(0).WithMessage(x => "Dinâmica " + x.Name), CoreErrorCodes.GreaterThan, "Dinâmica Ana");
            Check.Valid<string?>("0", b => b.ConvertTo(Int).When(x => x.Name != "Ana").GreaterThan(0));
            Check.Invalid<string?>("0", b => b.ConvertTo(Int).When(x => x.Name == "Ana").GreaterThan(0), CoreErrorCodes.GreaterThan);
        }

        [Fact]
        public void ConvertTo_FieldEValidate_DelegamAoContrato()
        {
            var box = new Box<string?>("0") { Name = null };
            var result = Maat.For(box).Field(x => x.Value).ConvertTo(Int).GreaterThan(0).Field(x => x.Name).Required().Validate();
            Assert.Equal(new[] { "Value", "Name" }, new[] { result.Errors[0].Field, result.Errors[1].Field });

            var failFast = Maat.For(box).Field(x => x.Value).ConvertTo(Int).GreaterThan(0).Validate(ValidationMode.FailFast);
            Assert.Equal("Value", Assert.Single(failFast.Errors).Field);
        }

        [Fact]
        public async Task ConvertTo_ValidateAsync_DelegaAoContrato()
        {
            var box = new Box<string?>("0") { Name = null };
            using (var source = new CancellationTokenSource())
            {
                var all = await Maat.For(box).Field(x => x.Value).ConvertTo(Int).GreaterThan(0).Field(x => x.Name).Required().ValidateAsync(source.Token);
                Assert.Equal(2, all.Errors.Count);
                var failFast = await Maat.For(box).Field(x => x.Value).ConvertTo(Int).GreaterThan(0).ValidateAsync(ValidationMode.FailFast, source.Token);
                Assert.Single(failFast.Errors);
            }

            var defaults = await Maat.For(box).Field(x => x.Value).ConvertTo(Int).GreaterThan(0).ValidateAsync();
            Assert.Single(defaults.Errors);
            var defaultsFailFast = await Maat.For(box).Field(x => x.Value).ConvertTo(Int).GreaterThan(0).ValidateAsync(ValidationMode.FailFast);
            Assert.Single(defaultsFailFast.Errors);
        }

        [Fact]
        public void ConvertTo_Include_DelegaAoContrato()
        {
            var box = new Box<string?>("5") { Name = null };
            var names = new DelegateContract<Box<string?>>(c => c.Field(x => x.Name).Required());
            var result = Maat.For(box).Field(x => x.Value).ConvertTo(Int).GreaterThan(0).Include(names).Validate();
            Assert.Equal("Name", Assert.Single(result.Errors).Field);
        }

        [Theory]
        [InlineData("5", true)]
        [InlineData("0", false)]
        [InlineData(null, true)]
        public async Task ConvertTo_RegraAssincrona_RecebeOValorConvertido(string? value, bool valid)
        {
            var box = new Box<string?>(value);
            var plain = await Maat.For(box).Field(x => x.Value).ConvertTo(Int).MustAsync((v, _) => Task.FromResult(v > 0)).ValidateAsync();
            Assert.Equal(valid, plain.IsSuccess);
            var dynamic = await Maat.For(box).Field(x => x.Value).ConvertTo(Int).MustAsync((v, _) => Task.FromResult(v > 0), x => "m " + x.Name, "X.1").ValidateAsync();
            Assert.Equal(valid, dynamic.IsSuccess);
            if (!valid)
            {
                Assert.Equal(new Error(CoreErrorCodes.PredicateInvalid, "O campo Value é inválido.", "Value"), Assert.Single(plain.Errors));
                Assert.Equal(new Error("X.1", "m Ana", "Value"), Assert.Single(dynamic.Errors));
            }
        }

        [Fact]
        public void ConvertTo_RegraAssincronaEmValidate_Lanca()
        {
            Assert.Throws<InvalidOperationException>(() => Check.Run<string?>("1", b => b.ConvertTo(Int).MustAsync((v, _) => Task.FromResult(true))));
            Check.ThrowsNull("rule", () => Check.Run<string?>("1", b => b.ConvertTo(Int).AddAsyncRule(null!)));
            Check.ThrowsNull("rule", () => Check.Run<string?>("1", b => b.ConvertTo(Int).AddAsyncRule(null!, _ => "m")));
        }

        [Theory]
        [InlineData("5", true)]
        [InlineData("50", false)]
        [InlineData(null, true)]
        public void ConvertTo_AddContract_ValidaOValorConvertido(string? value, bool valid)
        {
            var result = Check.Run(value, b => b.ConvertTo(Int).AddContract(new AtMostTen()));
            Assert.Equal(valid, result.IsSuccess);
            if (!valid)
            {
                Assert.Equal(new Error("X.10", "m", "Value"), Assert.Single(result.Errors));
            }

            Check.ThrowsNull("contract", () => Check.Run<string?>("1", b => b.ConvertTo(Int).AddContract((IValidator<int, int>)null!)));
        }

        private sealed class AtMostTen : IValidator<int, int>
        {
            public Result<int> Validate(int input) => input <= 10 ? Result.Success(input) : Result.Failure<int>("X.10", "m");
        }
    }
}
