using System.Collections.Generic;
using Xunit;

namespace VeritasLib.Tests
{
    public sealed class MessageProviderTests
    {
        [Fact]
        public void GetMessage_CodigoCadastrado_DevolveModelo()
        {
            var provider = new DictionaryMessageProvider(new[]
            {
                new KeyValuePair<string, string>("VER.A", "primeira"),
                new KeyValuePair<string, string>("VER.A", "segunda"),
                new KeyValuePair<string, string>("VER.B", "b"),
            });
            Assert.Equal("segunda", provider.GetMessage("VER.A"));
            Assert.Equal("b", provider.GetMessage("VER.B"));
        }

        [Fact]
        public void GetMessage_CodigoAusenteOuOutraCaixa_Nulo()
        {
            var provider = new DictionaryMessageProvider(new Dictionary<string, string> { ["VER.A"] = "a" });
            Assert.Null(provider.GetMessage("VER.X"));
            Assert.Null(provider.GetMessage("ver.a"));
        }

        [Fact]
        public void Construtor_Nulo_LancaArgumentNullException() =>
            Support.ThrowsNull("messages", () => new DictionaryMessageProvider(null!));

        [Fact]
        public void GetMessage_CodigoNulo_LancaArgumentNullException() =>
            Support.ThrowsNull("code", () => new DictionaryMessageProvider(new Dictionary<string, string>()).GetMessage(null!));
    }
}
