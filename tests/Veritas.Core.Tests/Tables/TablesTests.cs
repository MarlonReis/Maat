using System;
using System.Collections.Generic;
using System.Linq;
using VeritasLib.Tables;
using Xunit;

namespace VeritasLib.Tests.Tables
{
    public sealed class TablesTests
    {
        private const string Prefix = "VeritasLib.Tests.Resources";

        [Fact]
        public void InMemoryTable_Consultas_EncontraItens()
        {
            IDomainTable<string, string> table = new InMemoryTable<string, string>(new Dictionary<string, string> { ["SP"] = "São Paulo", ["RJ"] = "Rio" });
            Assert.True(table.Contains("SP"));
            Assert.False(table.Contains("MG"));
            Assert.Equal("São Paulo", table.Get("SP").Value);
            Assert.Equal(2, ((InMemoryTable<string, string>)table).Count);
        }

        [Fact]
        public void InMemoryTable_ChaveAusente_FalhaChaveNaoEncontrada()
        {
            var table = new InMemoryTable<string, string>(new Dictionary<string, string> { ["SP"] = "São Paulo" });
            Assert.Equal(new Error("VER.TABLE.KEY_NOT_FOUND", "A chave MG não existe na tabela."), Support.SingleError(table.Get("MG")));
        }

        [Fact]
        public void InMemoryTable_Comparador_Usado() =>
            Assert.True(new InMemoryTable<string, int>(new Dictionary<string, int> { ["SP"] = 1 }, StringComparer.OrdinalIgnoreCase).Contains("sp"));

        [Fact]
        public void InMemoryTable_Invalida_LancaExcecao()
        {
            Support.ThrowsNull("items", () => new InMemoryTable<string, string>(null!));
            Support.ThrowsNull("items", () => new InMemoryTable<string, string>(new[] { new KeyValuePair<string, string>("SP", null!) }));
            Assert.Throws<ArgumentException>(() => new InMemoryTable<string, int>(new[] { new KeyValuePair<string, int>("SP", 1), new KeyValuePair<string, int>("SP", 2) }));
        }

        [Fact]
        public void Parse_CsvCompleto_LeMetadadosColunasELinhas()
        {
            var table = EmbeddedCsvReader.Parse("# fonte:  IBGE \n# data: 2026-01-01\n#sem dois pontos\n#:vazio\n#  : branco\n# url: http://x:8080\nsigla;nome\nSP;São Paulo\nRJ;Rio\n").Value;
            Assert.Equal(new Dictionary<string, string> { ["fonte"] = "IBGE", ["data"] = "2026-01-01", ["url"] = "http://x:8080" }, table.Metadata);
            Assert.Equal(new[] { "sigla", "nome" }, table.Columns);
            Assert.Equal(new[] { new[] { "SP", "São Paulo" }, new[] { "RJ", "Rio" } }, table.Rows.Select(r => r.ToArray()).ToArray());
        }

        [Fact]
        public void Parse_FinalDeLinhaWindowsELinhasVazias_Ignora()
        {
            var table = EmbeddedCsvReader.Parse("\r\n\na;b\r\n\r\n1;2\r\n3;4").Value;
            Assert.Equal(new[] { "a", "b" }, table.Columns);
            Assert.Equal(new[] { new[] { "1", "2" }, new[] { "3", "4" } }, table.Rows.Select(r => r.ToArray()).ToArray());
        }

        [Fact]
        public void Parse_CamposEntreAspas_PreservaConteudo()
        {
            var table = EmbeddedCsvReader.Parse("a;b;c\n\"x;y\";\"diz \"\"oi\"\"\";\"linha1\r\nlinha2\"\n;\"\";\"\"\"\"").Value;
            Assert.Equal(new[] { "x;y", "diz \"oi\"", "linha1\r\nlinha2" }, table.Rows[0]);
            Assert.Equal(new[] { string.Empty, string.Empty, "\"" }, table.Rows[1]);
        }

        [Fact]
        public void Parse_MetadadoNaUltimaLinhaSemQuebra_Lido() =>
            Assert.Equal("x", EmbeddedCsvReader.Parse("a;b\n# fim: x").Value.Metadata["fim"]);

        [Fact]
        public void Parse_SomenteCabecalho_SemLinhas()
        {
            var table = EmbeddedCsvReader.Parse("a;b").Value;
            Assert.Equal(new[] { "a", "b" }, table.Columns);
            Assert.Empty(table.Rows);
            Assert.Empty(table.Metadata);
        }

        [Theory]
        [InlineData("")]
        [InlineData("\n\n")]
        [InlineData("# fonte: x\n")]
        public void Parse_SemCabecalho_FalhaCabecalhoAusente(string content) =>
            Assert.Equal(new Error("VER.CSV.MISSING_HEADER", "O CSV não possui linha de cabeçalho."), Support.SingleError(EmbeddedCsvReader.Parse(content)));

        [Fact]
        public void Parse_AspasNaoFechadas_FalhaComLinhaDoRegistro()
        {
            var error = Support.SingleError(EmbeddedCsvReader.Parse("# x: y\na;b\n\"aberta;1\n2"));
            Assert.Equal(new Error("VER.CSV.UNTERMINATED_QUOTE", "Linha 3: aspas não fechadas."), error);
        }

        [Fact]
        public void Parse_QuantidadeDeColunasDiferente_FalhaPorLinha()
        {
            var result = EmbeddedCsvReader.Parse("# x: y\na;b\n\"q\nq\";2\n1\n1;2;3\n1;2");
            Assert.Equal(
                new[]
                {
                    new Error("VER.CSV.COLUMN_COUNT_MISMATCH", "Linha 5: esperado 2 colunas, encontrado 1."),
                    new Error("VER.CSV.COLUMN_COUNT_MISMATCH", "Linha 6: esperado 2 colunas, encontrado 3."),
                },
                result.Errors);
        }

        [Fact]
        public void Parse_Nulo_LancaArgumentNullException() => Support.ThrowsNull("content", () => EmbeddedCsvReader.Parse(null!));

        [Fact]
        public void IndexOf_Coluna_DevolvePosicao()
        {
            var table = EmbeddedCsvReader.Parse("a;b;c").Value;
            Assert.Equal(0, table.IndexOf("a"));
            Assert.Equal(2, table.IndexOf("c"));
            Assert.Equal(-1, table.IndexOf("C"));
            Support.ThrowsNull("column", () => table.IndexOf(null!));
        }

        [Fact]
        public void Read_RecursoExistente_LeUtf8()
        {
            var table = EmbeddedCsvReader.Read(typeof(TablesTests).Assembly, Prefix + ".ufs.csv").Value;
            Assert.Equal("IBGE", table.Metadata["fonte"]);
            Assert.Equal(new[] { "SP", "São Paulo" }, table.Rows[0]);
        }

        [Fact]
        public void Read_RecursoAusente_FalhaRecursoNaoEncontrado() =>
            Assert.Equal(
                new Error("VER.CSV.RESOURCE_NOT_FOUND", "O recurso embutido x.csv não foi encontrado."),
                Support.SingleError(EmbeddedCsvReader.Read(typeof(TablesTests).Assembly, "x.csv")));

        [Fact]
        public void Read_Nulos_LancaArgumentNullException()
        {
            Support.ThrowsNull("assembly", () => EmbeddedCsvReader.Read(null!, "x"));
            Support.ThrowsNull("resourceName", () => EmbeddedCsvReader.Read(typeof(TablesTests).Assembly, null!));
        }

        [Fact]
        public void EmbeddedTableProvider_GetTable_LeRecursoPorNome()
        {
            var provider = new EmbeddedTableProvider(typeof(TablesTests).Assembly, Prefix);
            Assert.Equal(new[] { "sigla", "nome" }, provider.GetTable("ufs").Value.Columns);
            Assert.Equal(
                "O recurso embutido VeritasLib.Tests.Resources.cfop.csv não foi encontrado.",
                Support.SingleError(provider.GetTable("cfop")).Message);
        }

        [Fact]
        public void EmbeddedTableProvider_Nulos_LancaArgumentNullException()
        {
            Support.ThrowsNull("assembly", () => new EmbeddedTableProvider(null!, "x"));
            Support.ThrowsNull("resourcePrefix", () => new EmbeddedTableProvider(typeof(TablesTests).Assembly, null!));
            Support.ThrowsNull("name", () => new EmbeddedTableProvider(typeof(TablesTests).Assembly, "x").GetTable(null!));
        }

        [Fact]
        public void FallbackTableProvider_PrincipalComSucesso_NaoConsultaReserva()
        {
            var primary = new FakeProvider(EmbeddedCsvReader.Parse("p"));
            var fallback = new FakeProvider(EmbeddedCsvReader.Parse("f"));
            Assert.Equal("p", new FallbackTableProvider(primary, fallback).GetTable("t").Value.Columns[0]);
            Assert.Equal(0, fallback.Calls);
            Assert.Equal("t", primary.LastName);
        }

        [Fact]
        public void FallbackTableProvider_PrincipalFalha_UsaReserva()
        {
            var primary = new FakeProvider(EmbeddedCsvReader.Parse(string.Empty));
            var fallback = new FakeProvider(EmbeddedCsvReader.Parse("f"));
            Assert.Equal("f", new FallbackTableProvider(primary, fallback).GetTable("t").Value.Columns[0]);
            Assert.Equal("t", fallback.LastName);
        }

        [Fact]
        public void FallbackTableProvider_Nulos_LancaArgumentNullException()
        {
            var provider = new FakeProvider(EmbeddedCsvReader.Parse("f"));
            Support.ThrowsNull("primary", () => new FallbackTableProvider(null!, provider));
            Support.ThrowsNull("fallback", () => new FallbackTableProvider(provider, null!));
        }

        private sealed class FakeProvider : ITableProvider
        {
            private readonly Result<CsvTable> result;

            public FakeProvider(Result<CsvTable> result) => this.result = result;

            public int Calls { get; private set; }

            public string? LastName { get; private set; }

            public Result<CsvTable> GetTable(string name)
            {
                Calls++;
                LastName = name;
                return result;
            }
        }
    }
}
