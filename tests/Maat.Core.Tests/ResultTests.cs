using System;
using System.Collections.Generic;
using System.Globalization;
using Xunit;

namespace MaatLib.Tests
{
    public sealed class ResultTests
    {
        private static readonly Result<int> Ok = Result.Success(5);
        private static readonly Result<int> Fail = Result.Failure<int>(Support.ErrorA);

        public static IEnumerable<object[]> MembrosDoResult()
        {
            Action<Result<int>>[] actions =
            {
                r => _ = r.IsSuccess,
                r => _ = r.IsFailure,
                r => _ = r.Value,
                r => _ = r.Errors,
                r => r.Match(v => v, e => 0),
                r => r.Switch(v => { }, e => { }),
                r => r.Map(v => v),
                r => r.Bind(v => Result.Success(v)),
                r => r.MapErrors(e => e),
                r => r.GetValueOrDefault(1),
                r => r.TryGetValue(out _),
                r => r.TryGetErrors(out _),
                r => Result.Combine(r, Ok, (a, b) => a),
                r => Result.Combine(r.Map(_ => Unit.Value)),
            };
            foreach (var action in actions)
            {
                yield return new object[] { action };
            }
        }

        [Fact]
        public void Success_ValorValido_EhSucessoComValor()
        {
            Assert.True(Ok.IsSuccess);
            Assert.False(Ok.IsFailure);
            Assert.Equal(5, Ok.Value);
        }

        [Fact]
        public void Success_ValorNulo_LancaArgumentNullException() =>
            Support.ThrowsNull("value", () => Result.Success<string>(null!));

        [Fact]
        public void Success_SemValor_DevolveUnit()
        {
            var result = Result.Success();
            Assert.True(result.IsSuccess);
            Assert.Equal(Unit.Value, result.Value);
        }

        [Fact]
        public void Failure_Colecao_EhFalhaComErros()
        {
            var errors = new ErrorCollection(Support.ErrorA, Support.ErrorB);
            var result = Result.Failure<int>(errors);
            Assert.True(result.IsFailure);
            Assert.False(result.IsSuccess);
            Assert.Same(errors, result.Errors);
        }

        [Fact]
        public void Failure_ColecaoNula_LancaArgumentNullException() =>
            Support.ThrowsNull("errors", () => Result.Failure<int>((ErrorCollection)null!));

        [Fact]
        public void Failure_ErroUnico_EhFalhaComUmErro() => Assert.Same(Support.ErrorA, Support.SingleError(Fail));

        [Fact]
        public void Failure_ErroNulo_LancaArgumentNullException() =>
            Support.ThrowsNull("error", () => Result.Failure<int>((Error)null!));

        [Fact]
        public void Failure_CodigoMensagemCampo_CriaErro()
        {
            Assert.Equal(new Error("MAAT.X", "Mensagem", "Campo"), Support.SingleError(Result.Failure<int>("MAAT.X", "Mensagem", "Campo")));
            Assert.Equal(new Error("MAAT.X", "Mensagem"), Support.SingleError(Result.Failure<int>("MAAT.X", "Mensagem")));
        }

        [Theory]
        [MemberData(nameof(MembrosDoResult))]
        public void Membro_ResultNaoInicializado_LancaInvalidOperationException(Action<Result<int>> action) =>
            Support.ThrowsInvalidOperation(Support.Uninitialized, () => action(default));

        [Fact]
        public void Value_Falha_LancaInvalidOperationException() =>
            Support.ThrowsInvalidOperation("O Result é uma falha e não possui valor. Verifique IsSuccess antes de ler Value.", () => _ = Fail.Value);

        [Fact]
        public void Errors_Sucesso_LancaInvalidOperationException() =>
            Support.ThrowsInvalidOperation("O Result é um sucesso e não possui erros. Verifique IsFailure antes de ler Errors.", () => _ = Ok.Errors);

        [Fact]
        public void Match_Sucesso_ExecutaFuncaoDeSucesso() => Assert.Equal("ok 5", Ok.Match(v => "ok " + v, e => "erro"));

        [Fact]
        public void Match_Falha_ExecutaFuncaoDeFalha() => Assert.Equal("MAAT.A", Fail.Match(v => "ok", e => e[0].Code));

        [Fact]
        public void Match_FuncoesNulas_LancaArgumentNullException()
        {
            Support.ThrowsNull("onSuccess", () => Ok.Match(null!, e => 0));
            Support.ThrowsNull("onFailure", () => Ok.Match(v => 0, null!));
        }

        [Fact]
        public void Switch_Sucesso_ExecutaSoAcaoDeSucesso()
        {
            var calls = new List<string>();
            Ok.Switch(v => calls.Add("ok" + v), e => calls.Add("erro"));
            Assert.Equal(new[] { "ok5" }, calls);
        }

        [Fact]
        public void Switch_Falha_ExecutaSoAcaoDeFalha()
        {
            var calls = new List<string>();
            Fail.Switch(v => calls.Add("ok"), e => calls.Add(e[0].Code));
            Assert.Equal(new[] { "MAAT.A" }, calls);
        }

        [Fact]
        public void Switch_AcoesNulas_LancaArgumentNullException()
        {
            Support.ThrowsNull("onSuccess", () => Ok.Switch(null!, e => { }));
            Support.ThrowsNull("onFailure", () => Ok.Switch(v => { }, null!));
        }

        [Fact]
        public void Map_Sucesso_TransformaValor() => Assert.Equal("5!", Ok.Map(v => v + "!").Value);

        [Fact]
        public void Map_Falha_PropagaErrosSemChamarFuncao()
        {
            var result = Fail.Map<string>(v => throw new InvalidOperationException());
            Assert.Same(Fail.Errors, result.Errors);
        }

        [Fact]
        public void Map_FuncaoNula_LancaArgumentNullException() => Support.ThrowsNull("map", () => Ok.Map<int>(null!));

        [Fact]
        public void Map_FuncaoDevolveNulo_LancaArgumentNullException() => Support.ThrowsNull("value", () => Ok.Map<string>(v => null!));

        [Fact]
        public void Bind_Sucesso_DevolveResultadoDaFuncao()
        {
            Assert.Equal(6, Ok.Bind(v => Result.Success(v + 1)).Value);
            Assert.Equal(Fail.Errors, Ok.Bind(v => Result.Failure<int>(Support.ErrorA)).Errors);
        }

        [Fact]
        public void Bind_Falha_PropagaErrosSemChamarFuncao()
        {
            var result = Fail.Bind<string>(v => throw new InvalidOperationException());
            Assert.Same(Fail.Errors, result.Errors);
        }

        [Fact]
        public void Bind_FuncaoNula_LancaArgumentNullException() => Support.ThrowsNull("bind", () => Ok.Bind<int>(null!));

        [Fact]
        public void MapErrors_Falha_TransformaErros()
        {
            var result = Fail.MapErrors(e => e.Concat(new ErrorCollection(Support.ErrorB)));
            Support.AssertFailure(result, "MAAT.A", "MAAT.B");
        }

        [Fact]
        public void MapErrors_Sucesso_DevolveMesmoSucessoSemChamarFuncao() =>
            Assert.Equal(Ok, Ok.MapErrors(e => throw new InvalidOperationException()));

        [Fact]
        public void MapErrors_FuncaoNula_LancaArgumentNullException() => Support.ThrowsNull("map", () => Fail.MapErrors(null!));

        [Fact]
        public void MapErrors_FuncaoDevolveNulo_LancaArgumentNullException() => Support.ThrowsNull("errors", () => Fail.MapErrors(e => null!));

        [Fact]
        public void GetValueOrDefault_Sucesso_DevolveValor() => Assert.Equal(5, Ok.GetValueOrDefault(9));

        [Fact]
        public void GetValueOrDefault_Falha_DevolvePadrao() => Assert.Equal(9, Fail.GetValueOrDefault(9));

        [Fact]
        public void TryGetValue_Sucesso_VerdadeiroComValor()
        {
            Assert.True(Ok.TryGetValue(out var value));
            Assert.Equal(5, value);
        }

        [Fact]
        public void TryGetValue_Falha_FalsoComPadrao()
        {
            Assert.False(Fail.TryGetValue(out var value));
            Assert.Equal(0, value);
        }

        [Fact]
        public void TryGetErrors_Falha_VerdadeiroComErros()
        {
            Assert.True(Fail.TryGetErrors(out var errors));
            Assert.Same(Fail.Errors, errors);
        }

        [Fact]
        public void TryGetErrors_Sucesso_FalsoSemErros()
        {
            Assert.False(Ok.TryGetErrors(out var errors));
            Assert.Null(errors);
        }

        [Fact]
        public void Equals_MesmoSucesso_Iguais()
        {
            Assert.True(Ok.Equals(Result.Success(5)));
            Assert.True(Ok == Result.Success(5));
            Assert.False(Ok != Result.Success(5));
            Assert.True(Ok.Equals((object)Result.Success(5)));
        }

        [Fact]
        public void Equals_MesmaFalha_Iguais()
        {
            Assert.True(Fail.Equals(Result.Failure<int>(new Error("MAAT.A", "Erro A", "CampoA"))));
            Assert.True(default(Result<int>).Equals(default));
        }

        [Fact]
        public void Equals_EstadosOuConteudosDiferentes_Diferentes()
        {
            Assert.False(Ok.Equals(Result.Success(6)));
            Assert.True(Ok != Result.Success(6));
            Assert.False(Ok == Result.Success(6));
            Assert.False(Fail.Equals(Result.Failure<int>(Support.ErrorB)));
            Assert.False(Result.Success(0).Equals(default));
            Assert.False(Result.Success(0).Equals(Result.Failure<int>(Support.ErrorA)));
            Assert.False(Result.Failure<int>(Support.ErrorA).Equals(default));
            Assert.False(Ok.Equals((object)5));
            Assert.False(Ok.Equals(null));
        }

        [Fact]
        public void GetHashCode_Sucesso_HashDoValor() => Assert.Equal(EqualityComparer<string>.Default.GetHashCode("abc"), Result.Success("abc").GetHashCode());

        [Fact]
        public void GetHashCode_Falha_HashDosErros() => Assert.Equal(Fail.Errors.GetHashCode(), Fail.GetHashCode());

        [Fact]
        public void GetHashCode_NaoInicializado_Zero() => Assert.Equal(0, default(Result<string>).GetHashCode());

        [Fact]
        public void ToString_Sucesso_CulturaInvariante()
        {
            var previous = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = new CultureInfo("pt-BR");
            try
            {
                Assert.Equal("Success(1.5)", Result.Success(1.5m).ToString());
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        }

        [Fact]
        public void ToString_Falha_ListaErros() => Assert.Equal("Failure([MAAT.A] CampoA: Erro A)", Fail.ToString());

        [Fact]
        public void ToString_NaoInicializado_Uninitialized() => Assert.Equal("Uninitialized", default(Result<int>).ToString());

        [Fact]
        public void LeiMap_Identidade_MesmoResultado()
        {
            Assert.Equal(Ok, Ok.Map(v => v));
            Assert.Equal(Fail, Fail.Map(v => v));
        }

        [Fact]
        public void LeiMap_Composicao_EquivaleAMapsEncadeados()
        {
            Func<int, int> f = v => v + 1;
            Func<int, string> g = v => "#" + v;
            Assert.Equal(Ok.Map(f).Map(g), Ok.Map(v => g(f(v))));
            Assert.Equal(Fail.Map(f).Map(g), Fail.Map(v => g(f(v))));
        }

        [Fact]
        public void LeiBind_IdentidadeEsquerda_IgualAFuncao()
        {
            Func<int, Result<string>> f = v => Result.Success("#" + v);
            Assert.Equal(f(5), Result.Success(5).Bind(f));
        }

        [Fact]
        public void LeiBind_IdentidadeDireita_MesmoResultado()
        {
            Assert.Equal(Ok, Ok.Bind(Result.Success));
            Assert.Equal(Fail, Fail.Bind(Result.Success));
        }

        [Fact]
        public void LeiBind_Associatividade_MesmoResultado()
        {
            Func<int, Result<int>> f = v => Result.Success(v * 2);
            Func<int, Result<string>> g = v => v > 5 ? Result.Success("#" + v) : Result.Failure<string>(Support.ErrorB);
            Assert.Equal(Ok.Bind(f).Bind(g), Ok.Bind(v => f(v).Bind(g)));
            Assert.Equal(Result.Success(1).Bind(f).Bind(g), Result.Success(1).Bind(v => f(v).Bind(g)));
        }
    }
}
