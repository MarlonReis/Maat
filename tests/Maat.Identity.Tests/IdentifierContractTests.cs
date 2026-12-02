using System;
using MaatLib.Identity.Address;
using MaatLib.Brazil;
using MaatLib.Identity.Electoral;
using MaatLib.Identity.Gs1;
using MaatLib.Identity.Health;
using MaatLib.Identity.ReceitaFederal;
using MaatLib.Identity.RfbRegistries;
using Xunit;

namespace MaatLib.Identity.Tests
{
    /// <summary>
    /// Contrato comum a todos os identificadores (LSP): qualquer <see cref="Identifier{TSelf}"/> se comporta igual quanto a criação,
    /// normalização, formatação, igualdade e representação em texto.
    /// </summary>
    public class IdentifierContractTests
    {
        [Fact]
        public void Cpf_CumpreOContrato() => Contract(Cpf.Create, Cpf.IsValid, "529.982.247-25", "111.444.777-35");

        [Fact]
        public void Cnpj_CumpreOContrato() => Contract(text => Cnpj.Create(text), text => Cnpj.IsValid(text), "11.222.333/0001-81", "12.ABC.345/01DE-35");

        [Fact]
        public void Caepf_CumpreOContrato() => Contract(Caepf.Create, Caepf.IsValid, "529.982.247/001-25", "123.456.789/001-00");

        [Fact]
        public void Cno_CumpreOContrato() => Contract(Cno.Create, Cno.IsValid, "11.111.11111/18", "12.345.67890/10");

        [Fact]
        public void Cib_CumpreOContrato() => Contract(Cib.Create, Cib.IsValid, "1.234.567-9", "7.654.321-8");

        [Fact]
        public void Cnae_CumpreOContrato() => Contract(text => Cnae.Create(text), text => Cnae.IsValid(text), "6201-5/01", "6202-3/00");

        [Fact]
        public void VoterId_CumpreOContrato() => Contract(VoterId.Create, VoterId.IsValid, "1023 8501 0574", "0000 0014 0213");

        [Fact]
        public void Cep_CumpreOContrato() => Contract(Cep.Create, Cep.IsValid, "01310-100", "20040-002");

        [Fact]
        public void IbgeCityCode_CumpreOContrato() => Contract(text => IbgeCityCode.Create(text), IbgeCityCode.IsValid, "3550308", "3304557");

        [Fact]
        public void Cns_CumpreOContrato() => Contract(Cns.Create, Cns.IsValid, "700 0000 0000 0005", "800 0000 0000 0001");

        [Fact]
        public void Gtin_CumpreOContrato() => Contract(Gtin.Create, Gtin.IsValid, "7891000315507", "78900004");

        [Fact]
        public void BrazilianPhone_CumpreOContrato() => Contract(BrazilianPhone.Create, BrazilianPhone.IsValid, "(11) 91234-5678", "(21) 3456-7890");

        [Fact]
        public void Operadores_ComNulo_SeguemAIgualdadeDeReferencia()
        {
            var cpf = Cpf.Create("52998224725").Value;
            Cpf? none = null;
            Assert.True(none == null);
            Assert.False(none != null);
            Assert.False(cpf == none);
            Assert.False(none == cpf);
            Assert.True(cpf != none);
            Assert.True(none != cpf);
            Assert.False(cpf.Equals((Cpf?)null));
            Assert.False(cpf.Equals((object?)null));
            Assert.False(cpf.Equals("52998224725"));
        }

        private static void Contract<TId>(Func<string, Result<TId>> create, Func<string, bool> isValid, string text, string otherText)
            where TId : Identifier<TId>
        {
            var first = create(text).Value;
            var same = create(first.Value).Value;
            var formatted = create(first.Format()).Value;
            var other = create(otherText).Value;

            Assert.True(isValid(text));
            Assert.True(isValid(first.Value));
            Assert.True(isValid(first.Format()));
            Assert.Equal(first.Format(), first.ToString());
            Assert.Equal(first.Value, formatted.Value);
            Assert.Equal(first.Mask(), same.Mask());
            Assert.NotEqual(first.Value, other.Value);

            Assert.True(first == same);
            Assert.False(first != same);
            Assert.True(first.Equals(same));
            Assert.True(first.Equals((object)same));
            Assert.Equal(first.GetHashCode(), same.GetHashCode());
            Assert.True(first != other);
            Assert.False(first == other);
            Assert.False(first.Equals(other));
            Assert.False(first.Equals((object)other));
        }
    }
}
