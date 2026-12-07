using System;
using MaatLib.Labor.Fgts;
using Xunit;

namespace MaatLib.Labor.Tests.Extensions
{
    public class FgtsRulesTests
    {
        [Fact]
        public void FgtsIncidence_CodigoENatureza_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("11", b => b.FgtsIncidence(x => x.Other), "1000");
            Check.Valid<string?>("11", b => b.FgtsIncidence(x => x.Other), "1.000");
            Check.Valid<string?>("11", b => b.FgtsIncidence(x => x.Other), null);
            Check.Valid<string?>(null, b => b.FgtsIncidence(x => x.Other), "1000");
            Check.InvalidWithOther<string?>("13", b => b.FgtsIncidence(x => x.Other), FgtsErrorCodes.Incidence, null);
            Check.Overloads<string?>(
                "12",
                FgtsErrorCodes.Incidence,
                "O campo Value deve ser um código de incidência do FGTS compatível com a natureza da rubrica 1000.",
                (b, m, c) => b.FgtsIncidence(x => x.Other, m, c),
                (b, m, c) => b.FgtsIncidence(x => x.Other, m, c),
                "1000");
            Check.ThrowsNull("nature", () => Maat.For(new Box<string?>("11")).Field(x => x.Value).FgtsIncidence(null!));
            Check.ThrowsNull("nature", () => Maat.For(new Box<string?>("11")).Field(x => x.Value).FgtsIncidence(null!, _ => "m"));
        }

        [Fact]
        public void FgtsDeposit_Deposito_ValidaCodigoMensagemECampo()
        {
            Check.Valid(80m, b => b.FgtsDeposit(x => x.Other, _ => "101"), 1000m);
            Check.Valid(20m, b => b.FgtsDeposit(x => x.Other, _ => "103"), 1000m);
            Check.Valid(1m, b => b.FgtsDeposit(x => x.Other, _ => "999"), 1000m);
            Check.Valid(1m, b => b.FgtsDeposit(x => x.Other, _ => null), 1000m);
            Check.Overloads(
                81m,
                FgtsErrorCodes.Deposit,
                "O campo Value deve ser o depósito do FGTS calculado (80).",
                (b, m, c) => b.FgtsDeposit(x => x.Other, _ => "101", m, c),
                (b, m, c) => b.FgtsDeposit(x => x.Other, _ => "101", m, c),
                1000m);
            Check.ThrowsNull("fgtsBase", () => Maat.For(new Box<decimal>(1m)).Field(x => x.Value).FgtsDeposit(null!, _ => "101"));
            Check.ThrowsNull("category", () => Maat.For(new Box<decimal>(1m)).Field(x => x.Value).FgtsDeposit(x => x.Other, null!));
            Check.ThrowsNull("fgtsBase", () => Maat.For(new Box<decimal>(1m)).Field(x => x.Value).FgtsDeposit(null!, _ => "101", _ => "m"));
        }

        [Fact]
        public void TerminationFine_Multa_ValidaCodigoMensagemECampo()
        {
            Check.Valid(4000m, b => b.TerminationFine(x => x.Other, _ => FgtsTerminationType.WithoutCause), 10000m);
            Check.Valid(2000m, b => b.TerminationFine(x => x.Other, _ => FgtsTerminationType.Agreement), 10000m);
            Check.Valid(1m, b => b.TerminationFine(x => x.Other, _ => FgtsTerminationType.Agreement), -1m);
            Check.Overloads(
                3999m,
                FgtsErrorCodes.TerminationFine,
                "O campo Value deve ser a multa rescisória do FGTS calculada (4000).",
                (b, m, c) => b.TerminationFine(x => x.Other, _ => FgtsTerminationType.WithoutCause, m, c),
                (b, m, c) => b.TerminationFine(x => x.Other, _ => FgtsTerminationType.WithoutCause, m, c),
                10000m);
            Check.ThrowsNull("balance", () => Maat.For(new Box<decimal>(1m)).Field(x => x.Value).TerminationFine(null!, _ => FgtsTerminationType.WithoutCause));
            Check.ThrowsNull("type", () => Maat.For(new Box<decimal>(1m)).Field(x => x.Value).TerminationFine(x => x.Other, null!));
            Check.ThrowsNull("balance", () => Maat.For(new Box<decimal>(1m)).Field(x => x.Value).TerminationFine(null!, _ => FgtsTerminationType.WithoutCause, _ => "m"));
        }

        [Fact]
        public void GfdPaidInTime_DataDoPagamento_ValidaCodigoMensagemECampo()
        {
            var november = new DateTime(2026, 11, 1);

            Check.Valid<DateTime?>(new DateTime(2026, 12, 18, 23, 0, 0), b => b.GfdPaidInTime(_ => november));
            Check.Valid<DateTime?>(new DateTime(2026, 12, 1), b => b.GfdPaidInTime(_ => november));
            Check.Valid<DateTime?>(null, b => b.GfdPaidInTime(_ => november));
            Check.Overloads<DateTime?>(
                new DateTime(2026, 12, 19),
                FgtsErrorCodes.DueDate,
                "O campo Value deve ser uma data de pagamento até o vencimento da guia do FGTS (18/12/2026).",
                (b, m, c) => b.GfdPaidInTime(_ => november, m, c),
                (b, m, c) => b.GfdPaidInTime(_ => november, m, c));
            Check.ThrowsNull("competence", () => Maat.For(new Box<DateTime?>(null)).Field(x => x.Value).GfdPaidInTime(null!));
            Check.ThrowsNull("competence", () => Maat.For(new Box<DateTime?>(null)).Field(x => x.Value).GfdPaidInTime(null!, _ => "m"));
        }

        [Fact]
        public void GfdPaidByPix_MeioDePagamento_ValidaCodigoMensagemECampo()
        {
            Check.Valid(GfdPaymentMethod.Pix, b => b.GfdPaidByPix());
            Check.InvalidWithOther(GfdPaymentMethod.Other, b => b.GfdPaidByPix(), FgtsErrorCodes.PaymentMethod, GfdPaymentMethod.Pix);
            Check.Overloads(
                GfdPaymentMethod.BankSlip,
                FgtsErrorCodes.PaymentMethod,
                "O campo Value deve indicar pagamento por Pix, o único meio aceito na guia do FGTS Digital.",
                (b, m, c) => b.GfdPaidByPix(m, c),
                (b, m, c) => b.GfdPaidByPix(m, c));
        }
    }
}
