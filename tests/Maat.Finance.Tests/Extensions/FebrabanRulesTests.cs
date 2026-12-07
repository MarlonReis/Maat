using Xunit;

namespace MaatLib.Finance.Tests.Extensions
{
    public class FebrabanRulesTests
    {
        private const string Barcode = "00191132700000150000000001234567890123456789";

        private const string Line = "00190000090123456789701234567897113270000015000";

        [Fact]
        public void BoletoBarcode_Codigo_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>(Barcode, b => b.BoletoBarcode());
            Check.Valid<string?>(null, b => b.BoletoBarcode());
            Check.Overloads<string?>("00192132700000150000000001234567890123456789", BoletoErrorCodes.Barcode, "O campo Value deve ser um código de barras de boleto válido.", (b, m, c) => b.BoletoBarcode(m, c), (b, m, c) => b.BoletoBarcode(m, c));
        }

        [Fact]
        public void BoletoLine_Linha_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>(Line, b => b.BoletoLine());
            Check.Valid<string?>("00190.00009 01234.567897 01234.567897 1 13270000015000", b => b.BoletoLine());
            Check.Valid<string?>(null, b => b.BoletoLine());
            Check.Overloads<string?>("00190000080123456789701234567897113270000015000", BoletoErrorCodes.Line, "O campo Value deve ser uma linha digitável de boleto válida.", (b, m, c) => b.BoletoLine(m, c), (b, m, c) => b.BoletoLine(m, c));
        }

        [Fact]
        public void CollectionCode_Codigo_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("81630000001500123455555555555555555555555555", b => b.CollectionCode());
            Check.Valid<string?>("818400000010500123455555555555555550555555555550", b => b.CollectionCode());
            Check.Valid<string?>(null, b => b.CollectionCode());
            Check.Overloads<string?>("81640000001500123455555555555555555555555555", BoletoErrorCodes.Collection, "O campo Value deve ser um código de arrecadação válido.", (b, m, c) => b.CollectionCode(m, c), (b, m, c) => b.CollectionCode(m, c));
        }

        [Fact]
        public void CnabOccurrence_Codigo_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("10", b => b.CnabOccurrence(x => x.Other), "341");
            Check.Valid<string?>("06", b => b.CnabOccurrence(x => x.Other), "001");
            Check.Valid<string?>("06", b => b.CnabOccurrence(x => x.Other), null);
            Check.Valid<string?>(null, b => b.CnabOccurrence(x => x.Other), "001");
            Check.Overloads<string?>(
                "10",
                CnabErrorCodes.Occurrence,
                "O campo Value deve ser um código de ocorrência CNAB do banco 001.",
                (b, m, c) => b.CnabOccurrence(x => x.Other, m, c),
                (b, m, c) => b.CnabOccurrence(x => x.Other, m, c),
                "001");
            Check.ThrowsNull("bankCode", () => Maat.For(new Box<string?>(null)).Field(x => x.Value).CnabOccurrence(null!));
            Check.ThrowsNull("bankCode", () => Maat.For(new Box<string?>(null)).Field(x => x.Value).CnabOccurrence(null!, _ => "m"));
        }
    }
}
