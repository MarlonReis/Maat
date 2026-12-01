using System;
using System.Collections.Generic;
using Xunit;

namespace VeritasLib.Tests.Rules
{
    /// <summary>Garante que toda sobrecarga de regra aceita mensagem (texto ou função) e código personalizados.</summary>
    public sealed class OverloadTests
    {
        public static IEnumerable<object[]> Sobrecargas()
        {
            var rules = new Func<IContractBuilder<RuleModel>, IContractBuilder<RuleModel>>[]
            {
                b => b.Field(x => x.Blank).Required("msg {field}", "C"),
                b => b.Field(x => x.Blank).Required(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Address).Required("msg {field}", "C"),
                b => b.Field(x => x.Address).Required(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.OptionalCount).Required("msg {field}", "C"),
                b => b.Field(x => x.OptionalCount).Required(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Address).NotNull("msg {field}", "C"),
                b => b.Field(x => x.Address).NotNull(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.OptionalCount).NotNull("msg {field}", "C"),
                b => b.Field(x => x.OptionalCount).NotNull(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Home).Null("msg {field}", "C"),
                b => b.Field(x => x.Home).Null(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.OptionalAmount).Null("msg {field}", "C"),
                b => b.Field(x => x.OptionalAmount).Null(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.NullText).NotEmpty("msg {field}", "C"),
                b => b.Field(x => x.NullText).NotEmpty(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Items).NotEmpty("msg {field}", "C"),
                b => b.Field(x => x.Items).NotEmpty(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Text).Empty("msg {field}", "C"),
                b => b.Field(x => x.Text).Empty(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.FullItems).Empty("msg {field}", "C"),
                b => b.Field(x => x.FullItems).Empty(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Amount).GreaterThan(10m, "msg {field}", "C"),
                b => b.Field(x => x.Amount).GreaterThan(10m, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.OptionalAmount).GreaterThan(10m, "msg {field}", "C"),
                b => b.Field(x => x.OptionalAmount).GreaterThan(10m, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Amount).GreaterThan(x => x.Ten, "msg {field}", "C"),
                b => b.Field(x => x.Amount).GreaterThan(x => x.Ten, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.OptionalAmount).GreaterThan(x => x.Ten, "msg {field}", "C"),
                b => b.Field(x => x.OptionalAmount).GreaterThan(x => x.Ten, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Amount).GreaterThanOrEqual(10m, "msg {field}", "C"),
                b => b.Field(x => x.Amount).GreaterThanOrEqual(10m, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.OptionalAmount).GreaterThanOrEqual(10m, "msg {field}", "C"),
                b => b.Field(x => x.OptionalAmount).GreaterThanOrEqual(10m, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Amount).GreaterThanOrEqual(x => x.Ten, "msg {field}", "C"),
                b => b.Field(x => x.Amount).GreaterThanOrEqual(x => x.Ten, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.OptionalAmount).GreaterThanOrEqual(x => x.Ten, "msg {field}", "C"),
                b => b.Field(x => x.OptionalAmount).GreaterThanOrEqual(x => x.Ten, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Amount).LessThan(1m, "msg {field}", "C"),
                b => b.Field(x => x.Amount).LessThan(1m, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.OptionalAmount).LessThan(1m, "msg {field}", "C"),
                b => b.Field(x => x.OptionalAmount).LessThan(1m, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Amount).LessThan(x => x.One, "msg {field}", "C"),
                b => b.Field(x => x.Amount).LessThan(x => x.One, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.OptionalAmount).LessThan(x => x.One, "msg {field}", "C"),
                b => b.Field(x => x.OptionalAmount).LessThan(x => x.One, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Amount).LessThanOrEqual(1m, "msg {field}", "C"),
                b => b.Field(x => x.Amount).LessThanOrEqual(1m, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.OptionalAmount).LessThanOrEqual(1m, "msg {field}", "C"),
                b => b.Field(x => x.OptionalAmount).LessThanOrEqual(1m, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Amount).LessThanOrEqual(x => x.One, "msg {field}", "C"),
                b => b.Field(x => x.Amount).LessThanOrEqual(x => x.One, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.OptionalAmount).LessThanOrEqual(x => x.One, "msg {field}", "C"),
                b => b.Field(x => x.OptionalAmount).LessThanOrEqual(x => x.One, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Amount).Equal(10m, "msg {field}", "C"),
                b => b.Field(x => x.Amount).Equal(10m, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Amount).Equal(x => x.Ten, "msg {field}", "C"),
                b => b.Field(x => x.Amount).Equal(x => x.Ten, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Amount).NotEqual(5m, "msg {field}", "C"),
                b => b.Field(x => x.Amount).NotEqual(5m, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Amount).NotEqual(x => x.Amount, "msg {field}", "C"),
                b => b.Field(x => x.Amount).NotEqual(x => x.Amount, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Amount).Between(6m, 10m, "msg {field}", "C"),
                b => b.Field(x => x.Amount).Between(6m, 10m, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.OptionalAmount).Between(6m, 10m, "msg {field}", "C"),
                b => b.Field(x => x.OptionalAmount).Between(6m, 10m, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Minus).Positive("msg {field}", "C"),
                b => b.Field(x => x.Minus).Positive(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.OptionalMinus).Positive("msg {field}", "C"),
                b => b.Field(x => x.OptionalMinus).Positive(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Minus).PositiveOrZero("msg {field}", "C"),
                b => b.Field(x => x.Minus).PositiveOrZero(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.OptionalMinus).PositiveOrZero("msg {field}", "C"),
                b => b.Field(x => x.OptionalMinus).PositiveOrZero(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Amount).Negative("msg {field}", "C"),
                b => b.Field(x => x.Amount).Negative(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.OptionalAmount).Negative("msg {field}", "C"),
                b => b.Field(x => x.OptionalAmount).Negative(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Text).IsNumber("msg {field}", "C"),
                b => b.Field(x => x.Text).IsNumber(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Text).Length(5, 10, "msg {field}", "C"),
                b => b.Field(x => x.Text).Length(5, 10, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Text).Length(5, "msg {field}", "C"),
                b => b.Field(x => x.Text).Length(5, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Text).MinLength(5, "msg {field}", "C"),
                b => b.Field(x => x.Text).MinLength(5, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Text).MaxLength(2, "msg {field}", "C"),
                b => b.Field(x => x.Text).MaxLength(2, m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Text).Email("msg {field}", "C"),
                b => b.Field(x => x.Text).Email(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Text).Matches("^x$", "msg {field}", "C"),
                b => b.Field(x => x.Text).Matches("^x$", m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Text).Cpf("msg {field}", "C"),
                b => b.Field(x => x.Text).Cpf(m => "fn " + m.Text, "C"),
                b => b.Field(x => x.Text).Cnpj("msg {field}", "C"),
                b => b.Field(x => x.Text).Cnpj(m => "fn " + m.Text, "C"),
            };
            for (var index = 0; index < rules.Length; index++)
            {
                yield return new object[] { index, rules[index] };
            }
        }

        [Theory]
        [MemberData(nameof(Sobrecargas))]
        public void Regra_MensagemECodigoPersonalizados_UsadosNoErro(int index, Func<IContractBuilder<RuleModel>, IContractBuilder<RuleModel>> rule)
        {
            var error = Support.SingleError(rule(Veritas.For(new RuleModel())).Validate());
            Assert.Equal("C", error.Code);
            Assert.Equal(index % 2 == 0 ? "msg " + error.Field : "fn abc", error.Message);
        }
    }
}
