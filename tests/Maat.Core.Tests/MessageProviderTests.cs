using System.Collections.Generic;
using Xunit;

namespace MaatLib.Tests
{
    public sealed class MessageProviderTests
    {
        [Fact]
        public void GetMessage_CodigoCadastrado_DevolveModelo()
        {
            var provider = new DictionaryMessageProvider(new[]
            {
                new KeyValuePair<string, string>("MAAT.A", "primeira"),
                new KeyValuePair<string, string>("MAAT.A", "segunda"),
                new KeyValuePair<string, string>("MAAT.B", "b"),
            });
            Assert.Equal("segunda", provider.GetMessage("MAAT.A"));
            Assert.Equal("b", provider.GetMessage("MAAT.B"));
        }

        [Fact]
        public void GetMessage_CodigoAusenteOuOutraCaixa_Nulo()
        {
            var provider = new DictionaryMessageProvider(new Dictionary<string, string> { ["MAAT.A"] = "a" });
            Assert.Null(provider.GetMessage("MAAT.X"));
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
