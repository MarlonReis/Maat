using System;
using MaatLib.Identity.Internal;
using MaatLib.Text;

namespace MaatLib.Identity.Address
{
    /// <summary>CEP (Código de Endereçamento Postal): 8 dígitos dentro da faixa de uma UF.</summary>
    /// <remarks>
    /// Faixas de CEP por UF dos Correios (ECT). Algumas UFs têm duas faixas (AM: 69000-000 a 69299-999 e 69400-000 a 69899-999;
    /// DF: 70000-000 a 72799-999 e 73000-000 a 73699-999; GO: 72800-000 a 72999-999 e 73700-000 a 76799-999).
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;Cep&gt; cep = Cep.Create("01310-100"); // cep.Value.State == "SP"
    /// Maat.For(address).Field(x =&gt; x.ZipCode).Cep().MatchesState(x =&gt; x.State).Validate();
    /// </code>
    /// </example>
    public sealed class Cep : Identifier<Cep>
    {
        private const string Name = "CEP";

        private static readonly (int Start, int End, string State)[] Ranges =
        {
            (1000, 19999, "SP"), (20000, 28999, "RJ"), (29000, 29999, "ES"), (30000, 39999, "MG"), (40000, 48999, "BA"),
            (49000, 49999, "SE"), (50000, 56999, "PE"), (57000, 57999, "AL"), (58000, 58999, "PB"), (59000, 59999, "RN"),
            (60000, 63999, "CE"), (64000, 64999, "PI"), (65000, 65999, "MA"), (66000, 68899, "PA"), (68900, 68999, "AP"),
            (69000, 69299, "AM"), (69300, 69399, "RR"), (69400, 69899, "AM"), (69900, 69999, "AC"), (70000, 72799, "DF"),
            (72800, 72999, "GO"), (73000, 73699, "DF"), (73700, 76799, "GO"), (76800, 76999, "RO"), (77000, 77999, "TO"),
            (78000, 78899, "MT"), (79000, 79999, "MS"), (80000, 87999, "PR"), (88000, 89999, "SC"), (90000, 99999, "RS"),
        };

        private Cep(string value, string state)
            : base(value) => State = state;

        /// <summary>Sigla da UF da faixa do CEP.</summary>
        public string State { get; }

        /// <summary>Valida e cria o CEP.</summary>
        /// <param name="text">CEP com ou sem hífen e ponto.</param>
        /// <returns>O CEP; ou a falha <see cref="CepErrorCodes.Format"/> (não tem 8 dígitos) ou <see cref="CepErrorCodes.Range"/> (fora das faixas das UFs).</returns>
        public static Result<Cep> Create(string? text)
        {
            var value = Chars.Clean(text);
            if (!Chars.AreDigits(value, 8))
            {
                return Fail.Format<Cep>(CepErrorCodes.Format, Name, text!, "8 dígitos");
            }

            var prefix = int.Parse(value.Substring(0, 5), System.Globalization.CultureInfo.InvariantCulture);
            foreach (var range in Ranges)
            {
                if (prefix >= range.Start && prefix <= range.End)
                {
                    return Result.Success(new Cep(value, range.State));
                }
            }

            return Fail.With<Cep>(CepErrorCodes.Range, IdentityMessages.CepRangeCreate, text);
        }

        /// <summary>Indica se o texto é um CEP válido.</summary>
        /// <param name="text">CEP com ou sem máscara.</param>
        /// <returns><see langword="true"/> quando <see cref="Create"/> tem sucesso.</returns>
        public static bool IsValid(string? text) => Create(text).IsSuccess;

        /// <summary>Indica se o CEP pertence à UF.</summary>
        /// <param name="state">Sigla da UF, em qualquer caixa.</param>
        /// <returns><see langword="true"/> quando a faixa do CEP é da UF.</returns>
        public bool BelongsTo(string? state) => string.Equals(State, state?.Trim(), StringComparison.OrdinalIgnoreCase);

        /// <summary>CEP com máscara.</summary>
        /// <returns>Texto no formato <c>00000-000</c>.</returns>
        public override string Format() => Masker.Apply(Value, "00000-000").Value;

        /// <summary>CEP com o sufixo oculto, que identifica o logradouro.</summary>
        /// <returns>Texto como <c>01310-***</c>.</returns>
        public override string Mask() => Value.Substring(0, 5) + "-***";
    }
}
