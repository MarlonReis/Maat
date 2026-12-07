using MaatLib.Finance.Pix;
using Xunit;

namespace MaatLib.Finance.Tests.Pix
{
    public class PixKeyTests
    {
        [Theory]
        [InlineData("529.982.247-25", PixKeyType.Cpf, "52998224725")]
        [InlineData("11.222.333/0001-81", PixKeyType.Cnpj, "11222333000181")]
        [InlineData("12ABC34501DE35", PixKeyType.Cnpj, "12ABC34501DE35")]
        [InlineData(" Fulano.Silva+pix@Exemplo.COM.br ", PixKeyType.Email, "fulano.silva+pix@exemplo.com.br")]
        [InlineData("a!#$&'*+/=?^_`{|}~-@x-1.y", PixKeyType.Email, "a!#$&'*+/=?^_`{|}~-@x-1.y")]
        [InlineData("+5511912345678", PixKeyType.Phone, "+5511912345678")]
        [InlineData("123E4567-E89B-12D3-A456-426614174000", PixKeyType.Random, "123e4567-e89b-12d3-a456-426614174000")]
        [InlineData("01234567-89ab-cdef-0123-456789abcdef", PixKeyType.Random, "01234567-89ab-cdef-0123-456789abcdef")]
        public void Create_Inferindo_DevolveTipoEValorNormalizado(string text, PixKeyType type, string value)
        {
            var key = PixKey.Create(text).Value;
            Assert.Equal(type, key.Type);
            Assert.Equal(value, key.Value);
            Assert.Equal(value, PixKey.Create(text, type).Value.Value);
            Assert.True(PixKey.IsValid(text));
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("1234567890")]
        [InlineData("123456789012")]
        [InlineData("1234567890123")]
        public void Create_SemFormato_DevolveTipoDesconhecido(string? text)
        {
            Assert.Equal(new Error(PixErrorCodes.KeyType, "O texto " + text + " não tem o formato de nenhum tipo de chave Pix."), Assert.Single(PixKey.Create(text).Errors));
            Assert.False(PixKey.IsValid(text));
        }

        [Theory]
        [InlineData("529.982.247-24", "CPF")]
        [InlineData("11.222.333/0001-80", "CNPJ")]
        [InlineData("@exemplo.com", "e-mail")]
        [InlineData("a@b@c", "e-mail")]
        [InlineData("a b@c.com", "e-mail")]
        [InlineData("a@c..com", "e-mail")]
        [InlineData("a@c.com.", "e-mail")]
        [InlineData("a@c_d.com", "e-mail")]
        [InlineData("a@", "e-mail")]
        [InlineData("+551191234567", "celular")]
        [InlineData("+55119123456789", "celular")]
        [InlineData("+5411912345678", "celular")]
        [InlineData("+5520912345678", "celular")]
        [InlineData("+5511812345678", "celular")]
        [InlineData("+55119123456a8", "celular")]
        [InlineData("+", "celular")]
        [InlineData("123e4567-e89b-12d3-a456-42661417400g", "aleatória")]
        [InlineData("123e4567-e89b-12d3-a456-42661417400!", "aleatória")]
        [InlineData("123e4567-e89b-12d3-a456_426614174000", "aleatória")]
        [InlineData("123e4567e-89b-12d3-a456-426614174000", "aleatória")]
        [InlineData("123e4567-e89b-12d3-a4560-26614174000", "aleatória")]
        [InlineData("-23e4567-e89b-12d3-a456-426614174000", "aleatória")]
        public void Create_TipoComValorInvalido_DevolveChaveInvalida(string text, string type)
        {
            Assert.Equal(new Error(PixErrorCodes.KeyInvalid, "A chave Pix " + text + " não é válida para o tipo " + type + "."), Assert.Single(PixKey.Create(text).Errors));
        }

        [Fact]
        public void Create_EmailNoLimite_Aceita77Caracteres()
        {
            var local = new string('a', 64);
            var email77 = local + "@" + new string('b', 8) + ".com";
            Assert.Equal(77, email77.Length);
            Assert.True(PixKey.IsValid(email77));
            Assert.False(PixKey.IsValid("a" + email77));
        }

        [Fact]
        public void Create_TipoForcado_ValidaSoAqueleTipo()
        {
            Assert.False(PixKey.Create("52998224725", PixKeyType.Phone).IsSuccess);
            Assert.False(PixKey.Create("+5511912345678", PixKeyType.Email).IsSuccess);
            Assert.False(PixKey.Create("abc", PixKeyType.Random).IsSuccess);
            Assert.False(PixKey.Create(null, PixKeyType.Cpf).IsSuccess);
            Check.ThrowsOutOfRange("type", () => PixKey.Create("x", (PixKeyType)9));
            Check.ThrowsOutOfRange("type", () => PixKey.Describe((PixKeyType)(-1)));
        }

        [Fact]
        public void Equals_MesmaChave_SaoIguais()
        {
            Assert.True(PixKey.Create("A@B.COM").Value == PixKey.Create("a@b.com").Value);
            Assert.Equal("a@b.com", PixKey.Create("A@B.COM").Value.ToString());
        }
    }

    public class TxIdTests
    {
        [Theory]
        [InlineData("A", false)]
        [InlineData("pedido123", false)]
        [InlineData("1234567890123456789012345", false)]
        [InlineData("12345678901234567890123456", true)]
        [InlineData("12345678901234567890123456789012345", true)]
        public void Create_Valido_IndicaSeDinamico(string text, bool dynamic)
        {
            var txId = TxId.Create(text).Value;
            Assert.Equal(text, txId.Value);
            Assert.Equal(dynamic, txId.IsDynamic);
            Assert.Equal(!dynamic, TxId.IsValidStatic(text));
            Assert.Equal(dynamic, TxId.IsValidDynamic(text));
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("123456789012345678901234567890123456")]
        [InlineData("pedido-123")]
        [InlineData("pedido 123")]
        [InlineData("pedidoç")]
        public void Create_Invalido_DevolveErro(string? text)
        {
            Assert.Equal(new Error(PixErrorCodes.TxId, "O txid " + text + " não está no formato esperado (1 a 35 letras ou dígitos)."), Assert.Single(TxId.Create(text).Errors));
            Assert.False(TxId.IsValidStatic(text));
            Assert.False(TxId.IsValidDynamic(text));
        }
    }

    public class EndToEndIdTests
    {
        [Fact]
        public void Create_Valido_ExpoeCampos()
        {
            var id = EndToEndId.Create("E9040088820260115143012345abcdeF").Value;
            Assert.False(id.IsReturn);
            Assert.Equal("90400888", id.Ispb);
            Assert.Equal(new System.DateTime(2026, 1, 15, 14, 30, 0, System.DateTimeKind.Utc), id.Timestamp);
            Assert.Equal(System.DateTimeKind.Utc, id.Timestamp.Kind);
            Assert.True(EndToEndId.Create("D9040088820260115143012345abcdeF").Value.IsReturn);
            Assert.True(EndToEndId.IsValid("E0000000020261231235900000000000"));
        }

        [Theory]
        [InlineData("E9040088820260115143012345abcde")]
        [InlineData("E9040088820260115143012345abcdeFG")]
        [InlineData("X9040088820260115143012345abcdeF")]
        [InlineData("e9040088820260115143012345abcdeF")]
        [InlineData("E904008A820260115143012345abcdeF")]
        [InlineData("E9040088820261315143012345abcdeF")]
        [InlineData("E9040088820260115243012345abcdeF")]
        [InlineData("E9040088820260115143012345abcde-")]
        [InlineData("E9040.88820260115143012345abcdeF")]
        [InlineData(null)]
        public void Create_Invalido_DevolveErro(string? text)
        {
            Assert.Equal(new Error(PixErrorCodes.EndToEndId, "O EndToEndId " + text + " não está no formato esperado (E ou D, ISPB, yyyyMMddHHmm e 11 caracteres)."), Assert.Single(EndToEndId.Create(text).Errors));
            Assert.False(EndToEndId.IsValid(text));
        }
    }
}
