using System;
using MaatLib.Finance.Pix;
using Xunit;

namespace MaatLib.Finance.Tests.Extensions
{
    public class PixRulesTests
    {
        private const string Static = "00020126360014br.gov.bcb.pix0114+5511912345678520400005303986540510.505802BR5912Loja Exemplo6009SAO PAULO62130509PEDIDO12363044DE3";

        private static readonly DateTime Due = new DateTime(2026, 5, 20);

        [Fact]
        public void PixKey_Chave_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("a@b.com", b => b.PixKey());
            Check.Valid<string?>(null, b => b.PixKey());
            Check.Overloads<string?>("invalida", PixErrorCodes.Key, "O campo Value deve ser uma chave Pix válida (CPF, CNPJ, e-mail, celular ou aleatória).", (b, m, c) => b.PixKey(m, c), (b, m, c) => b.PixKey(m, c));
        }

        [Fact]
        public void PixKeyDoTipo_Chave_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("529.982.247-25", b => b.PixKey(PixKeyType.Cpf));
            Check.Valid<string?>(null, b => b.PixKey(PixKeyType.Cpf));
            Check.Overloads<string?>(
                "+5511912345678",
                PixErrorCodes.KeyOfType,
                "O campo Value deve ser uma chave Pix do tipo CPF.",
                (b, m, c) => b.PixKey(PixKeyType.Cpf, m, c),
                (b, m, c) => b.PixKey(PixKeyType.Cpf, m, c));
            Check.Invalid<string?>("a@b.com", b => b.PixKey(PixKeyType.Phone), PixErrorCodes.KeyOfType, "O campo Value deve ser uma chave Pix do tipo celular.");
            Check.ThrowsOutOfRange("type", () => Text().PixKey((PixKeyType)9));
            Check.ThrowsOutOfRange("type", () => Text().PixKey((PixKeyType)9, _ => "m"));
        }

        [Fact]
        public void BrCode_Payload_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>(Static, b => b.BrCode());
            Check.Valid<string?>(null, b => b.BrCode());
            Check.Overloads<string?>(Static.Replace("4DE3", "4DE4"), PixErrorCodes.BrCode, "O campo Value deve ser um BR Code do Pix válido.", (b, m, c) => b.BrCode(m, c), (b, m, c) => b.BrCode(m, c));
        }

        [Fact]
        public void EndToEndId_Identificador_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("E9040088820260115143012345abcdeF", b => b.EndToEndId());
            Check.Valid<string?>(null, b => b.EndToEndId());
            Check.Overloads<string?>("X9040088820260115143012345abcdeF", PixErrorCodes.EndToEndId, "O campo Value deve ser um EndToEndId de 32 caracteres.", (b, m, c) => b.EndToEndId(m, c), (b, m, c) => b.EndToEndId(m, c));
        }

        [Fact]
        public void StaticTxId_Identificador_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("PEDIDO123", b => b.StaticTxId());
            Check.Valid<string?>(null, b => b.StaticTxId());
            Check.Overloads<string?>(new string('A', 26), PixErrorCodes.StaticTxId, "O campo Value deve ser um txid de 1 a 25 letras ou dígitos.", (b, m, c) => b.StaticTxId(m, c), (b, m, c) => b.StaticTxId(m, c));
        }

        [Fact]
        public void DynamicTxId_Identificador_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>(new string('A', 26), b => b.DynamicTxId());
            Check.Valid<string?>(null, b => b.DynamicTxId());
            Check.Overloads<string?>("PEDIDO123", PixErrorCodes.DynamicTxId, "O campo Value deve ser um txid de 26 a 35 letras ou dígitos.", (b, m, c) => b.DynamicTxId(m, c), (b, m, c) => b.DynamicTxId(m, c));
        }

        [Fact]
        public void WithinNightLimit_Valor_ValidaCodigoMensagemECampo()
        {
            var night = new DateTime(2026, 5, 20, 21, 0, 0);
            Check.Valid(1000m, b => b.WithinNightLimit(_ => night, x => x.Other), 1000m);
            Check.Valid(5000m, b => b.WithinNightLimit(_ => night.AddHours(-2), x => x.Other), 1000m);
            Check.Overloads(
                1000.01m,
                PixErrorCodes.NightLimit,
                "O campo Value passa do limite noturno do Pix (1000).",
                (b, m, c) => b.WithinNightLimit(_ => night, x => x.Other, m, c),
                (b, m, c) => b.WithinNightLimit(_ => night, x => x.Other, m, c),
                1000m);
            Check.ThrowsNull("moment", () => Amount().WithinNightLimit(null!, _ => 1m));
            Check.ThrowsNull("limit", () => Amount().WithinNightLimit(_ => night, null!));
            Check.ThrowsNull("moment", () => Amount().WithinNightLimit(null!, _ => 1m, _ => "m"));
        }

        [Fact]
        public void MedRequestInTime_Data_ValidaCodigoMensagemECampo()
        {
            var transaction = new DateTime(2026, 1, 1, 15, 0, 0);
            Check.Valid<DateTime?>(new DateTime(2026, 3, 22, 23, 0, 0), b => b.MedRequestInTime(_ => transaction));
            Check.Valid<DateTime?>(null, b => b.MedRequestInTime(_ => transaction));
            Check.Overloads<DateTime?>(
                new DateTime(2026, 3, 23),
                PixErrorCodes.MedDeadline,
                "O campo Value deve ser até 22/03/2026, o prazo para pedir a devolução pelo MED.",
                (b, m, c) => b.MedRequestInTime(_ => transaction, m, c),
                (b, m, c) => b.MedRequestInTime(_ => transaction, m, c));
            Check.ThrowsNull("transactionDate", () => Date().MedRequestInTime(null!));
            Check.ThrowsNull("transactionDate", () => Date().MedRequestInTime(null!, _ => "m"));
        }

        [Fact]
        public void MedContestationInTime_Data_ValidaCodigoMensagemECampo()
        {
            var before = new DateTime(2026, 1, 1);
            var after = new DateTime(2026, 9, 1);
            Check.Valid<DateTime?>(new DateTime(2026, 1, 31), b => b.MedContestationInTime(_ => before));
            Check.Valid<DateTime?>(new DateTime(2026, 11, 20), b => b.MedContestationInTime(_ => after));
            Check.Valid<DateTime?>(null, b => b.MedContestationInTime(_ => after));
            Check.Overloads<DateTime?>(
                new DateTime(2026, 2, 1),
                PixErrorCodes.MedContestation,
                "O campo Value deve ser até 31/01/2026, o prazo para contestar a devolução do MED.",
                (b, m, c) => b.MedContestationInTime(_ => before, m, c),
                (b, m, c) => b.MedContestationInTime(_ => before, m, c));
            Check.Invalid<DateTime?>(new DateTime(2026, 11, 21), b => b.MedContestationInTime(_ => after), PixErrorCodes.MedContestation, "O campo Value deve ser até 20/11/2026, o prazo para contestar a devolução do MED.");
            Check.ThrowsNull("returnDate", () => Date().MedContestationInTime(null!));
            Check.ThrowsNull("returnDate", () => Date().MedContestationInTime(null!, _ => "m"));
        }

        [Fact]
        public void AutomaticPixWindow_Data_ValidaCodigoMensagemECampo()
        {
            Check.Valid<DateTime?>(new DateTime(2026, 5, 18, 23, 0, 0), b => b.AutomaticPixWindow(_ => Due));
            Check.Valid<DateTime?>(new DateTime(2026, 5, 10), b => b.AutomaticPixWindow(_ => Due));
            Check.Valid<DateTime?>(null, b => b.AutomaticPixWindow(_ => Due));
            Check.Invalid<DateTime?>(new DateTime(2026, 5, 9), b => b.AutomaticPixWindow(_ => Due), PixErrorCodes.AutomaticWindow);
            Check.Overloads<DateTime?>(
                new DateTime(2026, 5, 19),
                PixErrorCodes.AutomaticWindow,
                "O campo Value deve ficar entre 10 e 2 dias antes do pagamento do Pix Automático.",
                (b, m, c) => b.AutomaticPixWindow(_ => Due, m, c),
                (b, m, c) => b.AutomaticPixWindow(_ => Due, m, c));
            Check.ThrowsNull("dueDate", () => Date().AutomaticPixWindow(null!));
            Check.ThrowsNull("dueDate", () => Date().AutomaticPixWindow(null!, _ => "m"));
        }

        [Fact]
        public void ScheduledPix_Data_ValidaCodigoMensagemECampo()
        {
            var clock = new FixedClock(new DateTime(2026, 12, 7));
            Check.Valid<DateTime?>(new DateTime(2026, 12, 8), b => b.ScheduledPix(clock));
            Check.Valid<DateTime?>(null, b => b.ScheduledPix(clock));
            Check.Overloads<DateTime?>(
                new DateTime(2026, 12, 7, 23, 0, 0),
                PixErrorCodes.Schedule,
                "O campo Value deve ser uma data futura para o Pix Agendado.",
                (b, m, c) => b.ScheduledPix(clock, m, c),
                (b, m, c) => b.ScheduledPix(clock, m, c));
            Check.ThrowsNull("clock", () => Date().ScheduledPix(null!));
            Check.ThrowsNull("clock", () => Date().ScheduledPix(null!, _ => "m"));
        }

        [Fact]
        public void PixRecurrence_Periodicidade_ValidaCodigoMensagemECampo()
        {
            Check.Valid<string?>("MENSAL", b => b.PixRecurrence());
            Check.Valid<string?>(null, b => b.PixRecurrence());
            Check.Overloads<string?>("DIARIA", PixErrorCodes.Recurrence, "O campo Value deve ser SEMANAL, MENSAL, TRIMESTRAL, SEMESTRAL ou ANUAL.", (b, m, c) => b.PixRecurrence(m, c), (b, m, c) => b.PixRecurrence(m, c));
        }

        [Fact]
        public void ValidDueCharge_Condicoes_ValidaCodigoMensagemECampo()
        {
            Check.Valid<DueChargeTerms?>(new DueChargeTerms(150m, Due), b => b.ValidDueCharge());
            Check.Valid<DueChargeTerms?>(null, b => b.ValidDueCharge());
            Check.Overloads<DueChargeTerms?>(
                new DueChargeTerms(150m, Due, discount: new ChargeComponent(DueChargeTerms.FixedModality, 10m)),
                PixErrorCodes.DueCharge,
                "O campo Value tem condições de cobrança com vencimento inválidas.",
                (b, m, c) => b.ValidDueCharge(m, c),
                (b, m, c) => b.ValidDueCharge(m, c));
        }

        private static IRuleBuilder<Box<string?>, string?> Text() => Maat.For(new Box<string?>(null)).Field(x => x.Value);

        private static IRuleBuilder<Box<decimal>, decimal> Amount() => Maat.For(new Box<decimal>(1m)).Field(x => x.Value);

        private static IRuleBuilder<Box<DateTime?>, DateTime?> Date() => Maat.For(new Box<DateTime?>(null)).Field(x => x.Value);
    }
}
