using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace VeritasLib.Tests
{
    public sealed class ErrorCollectionTests
    {
        [Fact]
        public void Construtor_ErrosValidos_PreservaOrdem()
        {
            var errors = new ErrorCollection(Support.ErrorA, Support.ErrorB);
            Assert.Equal(2, errors.Count);
            Assert.Same(Support.ErrorA, errors[0]);
            Assert.Same(Support.ErrorB, errors[1]);
            Assert.Equal(new[] { Support.ErrorA, Support.ErrorB }, errors.ToArray());
        }

        [Fact]
        public void Construtor_Enumeravel_CopiaDefensiva()
        {
            var source = new List<Error> { Support.ErrorA };
            var errors = new ErrorCollection(source);
            source.Add(Support.ErrorB);
            Assert.Single(errors);
        }

        [Fact]
        public void Construtor_Nulo_LancaArgumentNullException() =>
            Support.ThrowsNull("errors", () => new ErrorCollection((IEnumerable<Error>)null!));

        [Fact]
        public void Construtor_Vazio_LancaArgumentException() =>
            Support.ThrowsArgument("errors", "A coleção de erros precisa ter ao menos um erro.", () => new ErrorCollection());

        [Fact]
        public void Construtor_ItemNulo_LancaArgumentException() =>
            Support.ThrowsArgument("errors", "A coleção não pode conter itens nulos.", () => new ErrorCollection(Support.ErrorA, null!));

        [Fact]
        public void GetEnumerator_NaoGenerico_PercorreTodos()
        {
            var errors = new ErrorCollection(Support.ErrorA, Support.ErrorB);
            var items = new List<object>();
            foreach (var item in (IEnumerable)errors)
            {
                items.Add(item);
            }

            Assert.Equal(new object[] { Support.ErrorA, Support.ErrorB }, items);
        }

        [Fact]
        public void Concat_OutraColecao_AcrescentaNoFim()
        {
            var result = new ErrorCollection(Support.ErrorA).Concat(new ErrorCollection(Support.ErrorB, Support.ErrorA));
            Assert.Equal(new[] { Support.ErrorA, Support.ErrorB, Support.ErrorA }, result.ToArray());
        }

        [Fact]
        public void Concat_Nulo_LancaArgumentNullException() =>
            Support.ThrowsNull("other", () => new ErrorCollection(Support.ErrorA).Concat(null!));

        [Fact]
        public void Equals_MesmosErrosMesmaOrdem_Iguais()
        {
            var left = new ErrorCollection(Support.ErrorA, Support.ErrorB);
            var right = new ErrorCollection(new Error("VER.A", "Erro A", "CampoA"), Support.ErrorB);
            Assert.True(left.Equals(right));
            Assert.True(left.Equals((object)right));
            Assert.True(left == right);
            Assert.False(left != right);
            Assert.Equal(left.GetHashCode(), right.GetHashCode());
        }

        [Fact]
        public void Equals_OrdemDiferente_Diferentes()
        {
            var left = new ErrorCollection(Support.ErrorA, Support.ErrorB);
            var right = new ErrorCollection(Support.ErrorB, Support.ErrorA);
            Assert.False(left.Equals(right));
            Assert.True(left != right);
            Assert.False(left == right);
        }

        [Fact]
        public void Equals_NuloOuOutroTipo_Falso()
        {
            var errors = new ErrorCollection(Support.ErrorA);
            Assert.False(errors.Equals(null));
            Assert.False(errors.Equals((object)Support.ErrorA));
            Assert.False(errors == null);
        }

        [Fact]
        public void GetHashCode_PrimeiroErro_IgualAoHashDoPrimeiro() =>
            Assert.Equal(Support.ErrorB.GetHashCode(), new ErrorCollection(Support.ErrorB, Support.ErrorA).GetHashCode());

        [Fact]
        public void ToString_VariosErros_SeparadosPorPontoEVirgula() =>
            Assert.Equal("[VER.A] CampoA: Erro A; [VER.B] Erro B", new ErrorCollection(Support.ErrorA, Support.ErrorB).ToString());
    }
}
