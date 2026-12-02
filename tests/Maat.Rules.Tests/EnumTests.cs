using System;
using System.Collections.Generic;
using MaatLib.Tables;
using Xunit;

#pragma warning disable CA1008, CA2217 // Enums de teste: sem membro zero e com bit de sinal, de propósito.

namespace MaatLib.Rules.Tests
{
    public enum Status
    {
        Ativo = 1,
        Inativo = 2,
    }

    [Flags]
    public enum Access
    {
        None = 0,
        Read = 1,
        Write = 2,
        Execute = 8,
        ReadWrite = Read | Write,
    }

    [Flags]
#pragma warning disable CA1028 // Testa enum com tipo subjacente ulong.
    public enum Wide : ulong
#pragma warning restore CA1028
    {
        None = 0,
        Low = 1,
        High = 1UL << 63,
    }

    [Flags]
    public enum Negative
    {
        None = 0,
        Low = 1,
        Sign = int.MinValue,
    }

    public enum Situacao
    {
        Ação,
        Pendente,
    }

    public sealed class EnumTests
    {
        [Theory]
        [InlineData(1, true)]
        [InlineData(2, true)]
        [InlineData(0, false)]
        [InlineData(99, false)]
        public void IsInEnum_ValorNaoDefinido_Falha(int value, bool valid)
        {
            Assert.Equal(valid, Check.Run((Status)value, b => b.IsInEnum()).IsSuccess);
            Assert.Equal(valid, Check.Run<Status?>((Status)value, b => b.IsInEnum()).IsSuccess);
        }

        [Fact]
        public void IsInEnum_Sobrecargas()
        {
            const string Message = "O campo Value deve ser um valor de Status.";
            Check.Overloads((Status)99, EnumErrorCodes.InEnum, Message, (b, m, c) => b.IsInEnum(m, c), (b, m, c) => b.IsInEnum(m, c));
            Check.Overloads<Status?>((Status)99, EnumErrorCodes.InEnum, Message, (b, m, c) => b.IsInEnum(m, c), (b, m, c) => b.IsInEnum(m, c));
            Check.Valid<Status?>(null, b => b.IsInEnum());
        }

        [Theory]
        [InlineData(0, true)]
        [InlineData(1, true)]
        [InlineData(11, true)]
        [InlineData(4, false)]
        [InlineData(13, false)]
        [InlineData(-1, false)]
        public void ValidFlags_BitNaoDefinido_Falha(int value, bool valid)
        {
            Assert.Equal(valid, Check.Run((Access)value, b => b.ValidFlags()).IsSuccess);
            Assert.Equal(valid, Check.Run<Access?>((Access)value, b => b.ValidFlags()).IsSuccess);
        }

        [Fact]
        public void ValidFlags_TiposSubjacentes()
        {
            Check.Valid(Wide.High | Wide.Low, b => b.ValidFlags());
            Check.Invalid((Wide)(1UL << 62), b => b.ValidFlags(), EnumErrorCodes.ValidFlags, "O campo Value tem bits não definidos em Wide.");
            Check.Valid(Negative.Sign | Negative.Low, b => b.ValidFlags());
            Check.Invalid((Negative)2, b => b.ValidFlags(), EnumErrorCodes.ValidFlags);
        }

        [Fact]
        public void ValidFlags_Sobrecargas()
        {
            const string Message = "O campo Value tem bits não definidos em Access.";
            Check.Overloads((Access)4, EnumErrorCodes.ValidFlags, Message, (b, m, c) => b.ValidFlags(m, c), (b, m, c) => b.ValidFlags(m, c));
            Check.Overloads<Access?>((Access)4, EnumErrorCodes.ValidFlags, Message, (b, m, c) => b.ValidFlags(m, c), (b, m, c) => b.ValidFlags(m, c));
            Check.Valid<Access?>(null, b => b.ValidFlags());
        }

        [Theory]
        [InlineData("Ativo", true)]
        [InlineData("inativo", true)]
        [InlineData("ATIVO", true)]
        [InlineData("Átivo", true)]
        [InlineData("1", false)]
        [InlineData("", false)]
        [InlineData("Ativos", false)]
        [InlineData(" Ativo", false)]
        public void IsEnumName_SemDiferenciarCaixaEAcentos(string value, bool valid) =>
            Assert.Equal(valid, Check.Run<string?>(value, b => b.IsEnumName(typeof(Status))).IsSuccess);

        [Theory]
        [InlineData("Ação")]
        [InlineData("acao")]
        [InlineData("AÇAO")]
        public void IsEnumName_NomeComAcento_AceitaSemAcento(string value) =>
            Check.Valid<string?>(value, b => b.IsEnumName(typeof(Situacao)));

        [Fact]
        public void IsEnumName_SobrecargasEArgumentos()
        {
            Check.Overloads<string?>("x", EnumErrorCodes.EnumName, "O campo Value deve ser um nome de Status.", (b, m, c) => b.IsEnumName(typeof(Status), m, c), (b, m, c) => b.IsEnumName(typeof(Status), m, c));
            Check.Valid<string?>(null, b => b.IsEnumName(typeof(Status)));
            Check.ThrowsNull("enumType", () => Check.Run<string?>("x", b => b.IsEnumName(null!)));
            Check.ThrowsNull("enumType", () => Check.Run<string?>("x", b => b.IsEnumName(null!, _ => "m")));
            Check.ThrowsArgument("enumType", () => Check.Run<string?>("x", b => b.IsEnumName(typeof(string))));
        }

        [Fact]
        public void InTable_ChaveAusente_Falha()
        {
            var table = new InMemoryTable<string, string>(new[] { new KeyValuePair<string, string>("SP", "São Paulo") });
            Check.Valid<string?>("SP", b => b.InTable(table));
            Check.Valid<string?>(null, b => b.InTable(table));
            Check.Invalid<string?>("RJ", b => b.InTable(table), EnumErrorCodes.InTable, "O campo Value não existe na tabela de domínio.");
            Check.Overloads<string?>("RJ", EnumErrorCodes.InTable, "O campo Value não existe na tabela de domínio.", (b, m, c) => b.InTable(table, m, c), (b, m, c) => b.InTable(table, m, c));
            Check.ThrowsNull("table", () => Check.Run<string?>("x", b => b.InTable((IDomainTable<string, string>)null!)));
            Check.ThrowsNull("table", () => Check.Run<string?>("x", b => b.InTable((IDomainTable<string, string>)null!, _ => "m")));
            Check.Valid("SP", b => b.InTable(table));
        }

        [Fact]
        public void InTable_ChaveDeTipoValor()
        {
            var table = new InMemoryTable<int, string>(new[] { new KeyValuePair<int, string>(5102, "Venda") });
            const string Message = "O campo Value não existe na tabela de domínio.";
            Check.Valid(5102, b => b.InTable(table));
            Check.Valid<int?>(5102, b => b.InTable(table));
            Check.Valid<int?>(null, b => b.InTable(table));
            Check.Overloads(5101, EnumErrorCodes.InTable, Message, (b, m, c) => b.InTable(table, m, c), (b, m, c) => b.InTable(table, m, c));
            Check.Overloads<int?>(5101, EnumErrorCodes.InTable, Message, (b, m, c) => b.InTable(table, m, c), (b, m, c) => b.InTable(table, m, c));
            Check.ThrowsNull("table", () => Check.Run(1, b => b.InTable((IDomainTable<int, string>)null!)));
            Check.ThrowsNull("table", () => Check.Run<int?>(1, b => b.InTable((IDomainTable<int, string>)null!)));
        }
    }
}
