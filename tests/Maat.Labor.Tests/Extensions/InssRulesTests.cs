using System;
using Xunit;

namespace MaatLib.Labor.Tests.Extensions
{
    public class InssRulesTests
    {
        private static readonly DateTime June2026 = new DateTime(2026, 6, 10);

        private static readonly DateTime June2023 = new DateTime(2023, 6, 1);

        [Fact]
        public void Nis_Numero_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("120.50503.73-5", b => b.Nis());
            Check.Valid<string?>(null, b => b.Nis());
            Check.Overloads<string?>("12050503736", NisErrorCodes.Invalid, "O campo Value deve ser um NIT/PIS/PASEP/NIS válido.", (b, m, c) => b.Nis(m, c), (b, m, c) => b.Nis(m, c));
        }

        [Fact]
        public void Fpas_Codigo_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("507", b => b.Fpas());
            Check.Valid<string?>(null, b => b.Fpas());
            Check.Overloads<string?>("508", InssErrorCodes.Fpas, "O campo Value deve ser um código FPAS válido.", (b, m, c) => b.Fpas(m, c), (b, m, c) => b.Fpas(m, c));
        }

        [Fact]
        public void ThirdPartyCode_Codigo_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("0115", b => b.ThirdPartyCode());
            Check.Valid<string?>(null, b => b.ThirdPartyCode());
            Check.Overloads<string?>("8192", InssErrorCodes.ThirdParty, "O campo Value deve ser um código de terceiros válido (soma dos códigos das entidades).", (b, m, c) => b.ThirdPartyCode(m, c), (b, m, c) => b.ThirdPartyCode(m, c));
        }

        [Fact]
        public void RatRate_Aliquota_ValidaCodigoMensagemECampo()
        {
            Check.Valid(2m, b => b.RatRate());
            Check.Overloads(4m, InssErrorCodes.RatRate, "O campo Value deve ser uma alíquota RAT de 1%, 2% ou 3%.", (b, m, c) => b.RatRate(m, c), (b, m, c) => b.RatRate(m, c));
        }

        [Fact]
        public void Fap_Fator_ValidaCodigoMensagemECampo()
        {
            Check.Valid(1.5m, b => b.Fap());
            Check.Overloads(2.5m, InssErrorCodes.Fap, "O campo Value deve ser um FAP entre 0,5000 e 2,0000.", (b, m, c) => b.Fap(m, c), (b, m, c) => b.Fap(m, c));
        }

        [Fact]
        public void WithinInssCeiling_SalarioDeContribuicao_ValidaCodigoMensagemECampo()
        {
            Check.Valid(8475.55m, b => b.WithinInssCeiling(_ => June2026));
            Check.Valid(100000m, b => b.WithinInssCeiling(_ => June2023));
            Check.Overloads(8475.56m, InssErrorCodes.Ceiling, "O campo Value não pode passar do teto do INSS (8475.55).", (b, m, c) => b.WithinInssCeiling(_ => June2026, m, c), (b, m, c) => b.WithinInssCeiling(_ => June2026, m, c));
            Check.ThrowsNull("competence", () => Maat.For(new Box<decimal>(1m)).Field(x => x.Value).WithinInssCeiling(null!));
            Check.ThrowsNull("competence", () => Maat.For(new Box<decimal>(1m)).Field(x => x.Value).WithinInssCeiling(null!, _ => "m"));
        }

        [Fact]
        public void InssContribution_Desconto_ValidaCodigoMensagemECampo()
        {
            Check.Valid(248.60m, b => b.InssContribution(x => x.Other, _ => June2026), 3000m);
            Check.Valid(1m, b => b.InssContribution(x => x.Other, _ => June2023), 3000m);
            Check.Valid(1m, b => b.InssContribution(x => x.Other, _ => June2026), -1m);
            Check.Overloads(
                248.61m,
                InssErrorCodes.Contribution,
                "O campo Value deve ser a contribuição do INSS calculada pela tabela progressiva (248.60).",
                (b, m, c) => b.InssContribution(x => x.Other, _ => June2026, m, c),
                (b, m, c) => b.InssContribution(x => x.Other, _ => June2026, m, c),
                3000m);
            Check.ThrowsNull("salary", () => Maat.For(new Box<decimal>(1m)).Field(x => x.Value).InssContribution(null!, _ => June2026));
            Check.ThrowsNull("competence", () => Maat.For(new Box<decimal>(1m)).Field(x => x.Value).InssContribution(x => x.Other, null!));
            Check.ThrowsNull("salary", () => Maat.For(new Box<decimal>(1m)).Field(x => x.Value).InssContribution(null!, _ => June2026, _ => "m"));
        }
    }
}
