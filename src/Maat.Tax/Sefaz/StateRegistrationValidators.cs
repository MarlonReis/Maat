using System;
using System.Collections.Generic;
using System.Linq;
using MaatLib.Tax.Internal;
using MaatLib.Tax.Sefaz.StateRegistrations;

namespace MaatLib.Tax.Sefaz
{
    /// <summary>Registro que escolhe a estratégia de Inscrição Estadual pela UF.</summary>
    /// <remarks>
    /// <see cref="Default"/> traz as 27 UFs. Para trocar ou acrescentar uma regra sem editar as existentes (aberto para extensão),
    /// use <see cref="With"/> ou o construtor: quando duas estratégias atendem a mesma UF, vale a última informada.
    /// O registro é imutável e thread-safe.
    /// </remarks>
    /// <example>
    /// <code>
    /// Result&lt;IStateRegistrationValidator&gt; mg = StateRegistrationValidators.Default.For("mg");
    /// var custom = StateRegistrationValidators.Default.With(new MyRuleForSp());
    /// </code>
    /// </example>
    public sealed class StateRegistrationValidators
    {
        private readonly Dictionary<string, IStateRegistrationValidator> validators;

        /// <summary>Cria o registro com as estratégias informadas.</summary>
        /// <param name="validators">Estratégias; para a mesma UF, vale a última.</param>
        /// <exception cref="ArgumentNullException"><paramref name="validators"/> ou algum item é nulo.</exception>
        public StateRegistrationValidators(IEnumerable<IStateRegistrationValidator> validators)
        {
            this.validators = new Dictionary<string, IStateRegistrationValidator>(StringComparer.Ordinal);
            foreach (var validator in Guard.NotNull(validators, nameof(validators)))
            {
                this.validators[Guard.NotNull(validator, nameof(validators)).State] = validator;
            }
        }

        /// <summary>Registro com as estratégias das 27 UFs.</summary>
        public static StateRegistrationValidators Default { get; } = new StateRegistrationValidators(new IStateRegistrationValidator[]
        {
            new StateRegistrationAc(), new StateRegistrationAl(), new StateRegistrationAm(), new StateRegistrationAp(), new StateRegistrationBa(),
            new StateRegistrationCe(), new StateRegistrationDf(), new StateRegistrationEs(), new StateRegistrationGo(), new StateRegistrationMa(),
            new StateRegistrationMg(), new StateRegistrationMs(), new StateRegistrationMt(), new StateRegistrationPa(), new StateRegistrationPb(),
            new StateRegistrationPe(), new StateRegistrationPi(), new StateRegistrationPr(), new StateRegistrationRj(), new StateRegistrationRn(),
            new StateRegistrationRo(), new StateRegistrationRr(), new StateRegistrationRs(), new StateRegistrationSc(), new StateRegistrationSe(),
            new StateRegistrationSp(), new StateRegistrationTo(),
        });

        /// <summary>UFs atendidas, em ordem alfabética.</summary>
        public IReadOnlyList<string> States => validators.Keys.OrderBy(state => state, StringComparer.Ordinal).ToList();

        /// <summary>Devolve a estratégia da UF.</summary>
        /// <param name="state">Sigla da UF, em qualquer caixa e com ou sem espaços nas pontas.</param>
        /// <returns>A estratégia; ou a falha <see cref="StateRegistrationErrorCodes.State"/> quando a UF não tem estratégia registrada.</returns>
        public Result<IStateRegistrationValidator> For(string? state)
        {
            var key = string.Concat(state, null).Trim().ToUpperInvariant();
            return validators.TryGetValue(key, out var validator)
                ? Result.Success(validator)
                : Fail.With<IStateRegistrationValidator>(StateRegistrationErrorCodes.State, TaxMessages.StateRegistrationStateCreate, state);
        }

        /// <summary>Devolve um novo registro com a estratégia acrescentada ou trocada.</summary>
        /// <param name="validator">Estratégia que passa a atender a UF dela.</param>
        /// <returns>Um novo registro; este não muda.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="validator"/> é nulo.</exception>
        public StateRegistrationValidators With(IStateRegistrationValidator validator) =>
            new StateRegistrationValidators(validators.Values.Concat(new[] { Guard.NotNull(validator, nameof(validator)) }));
    }
}
