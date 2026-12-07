using System;
using System.Collections.Generic;
using MaatLib.Labor;
using MaatLib.Labor.Internal;
using MaatLib.Labor.Mte;
using MaatLib.Time;

namespace MaatLib
{
    /// <summary>Regras do MTE e da CLT: CBO, jornada, ponto eletrônico, NR-1 e NR-7, cotas, salário mínimo, pisos e férias.</summary>
    /// <remarks>Módulo Maat.Labor. Toda regra tem duas sobrecargas: mensagem opcional com marcadores e código opcional, ou função que monta a mensagem a partir do objeto validado. As regras são registradas pela API pública <c>AddRule</c> do Core.</remarks>
    public static class MteRules
    {
        /// <summary>Exige ocupação de 6 dígitos existente na CBO 2002.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CboErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CboErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Portaria MTE 397/2002. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(job).Field(x =&gt; x.Cbo).Cbo().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cbo<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.Cbo<T>(), message, code);

        /// <summary>Exige ocupação de 6 dígitos existente na CBO 2002.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CboErrorCodes.Invalid"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CboErrorCodes.Invalid"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Portaria MTE 397/2002. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(job).Field(x =&gt; x.Cbo).Cbo().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> Cbo<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.Cbo<T>(), message, code);

        /// <summary>Exige CBO entre as admitidas para o cargo; <c>{compare}</c> recebe a lista.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="allowed">CBOs admitidas para o cargo; lista nula ou vazia não restringe.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CboErrorCodes.Incompatible"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CboErrorCodes.Incompatible"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="allowed"/> é nulo.</exception>
        /// <remarks>Portaria MTE 397/2002; eSocial S-1.3, S-2200 e S-2206 (<c>codCBO</c> compatível com o cargo). Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.Cbo).CboAllowedFor(x =&gt; x.Position.Cbos).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> CboAllowedFor<T>(this IRuleBuilder<T, string?> builder, Func<T, IEnumerable<string>?> allowed, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.CboAllowed<T>(allowed), message, code);

        /// <summary>Exige CBO entre as admitidas para o cargo; <c>{compare}</c> recebe a lista.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="allowed">CBOs admitidas para o cargo; lista nula ou vazia não restringe.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CboErrorCodes.Incompatible"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CboErrorCodes.Incompatible"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="allowed"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Portaria MTE 397/2002; eSocial S-1.3, S-2200 e S-2206 (<c>codCBO</c> compatível com o cargo). Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.Cbo).CboAllowedFor(x =&gt; x.Position.Cbos).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> CboAllowedFor<T>(this IRuleBuilder<T, string?> builder, Func<T, IEnumerable<string>?> allowed, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.CboAllowed<T>(allowed), message, code);

        /// <summary>Exige salário mensal de pelo menos o salário mínimo vigente; <c>{compare}</c> recebe o mínimo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="competence">Data de referência.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.MinimumWage"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.MinimumWage"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="competence"/> é nulo.</exception>
        /// <remarks>CF, art. 7º, IV; Decreto 12.797/2025 (R$ 1.621,00 em 2026). Sem tabela vigente, a regra não se aplica.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.Salary).AtLeastMinimumWage(x =&gt; x.Start).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> AtLeastMinimumWage<T>(this IRuleBuilder<T, decimal> builder, Func<T, DateTime> competence, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.AtLeastMinimumWage<T>(competence), message, code);

        /// <summary>Exige salário mensal de pelo menos o salário mínimo vigente; <c>{compare}</c> recebe o mínimo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="competence">Data de referência.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.MinimumWage"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.MinimumWage"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="competence"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>CF, art. 7º, IV; Decreto 12.797/2025 (R$ 1.621,00 em 2026). Sem tabela vigente, a regra não se aplica.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.Salary).AtLeastMinimumWage(x =&gt; x.Start).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> AtLeastMinimumWage<T>(this IRuleBuilder<T, decimal> builder, Func<T, DateTime> competence, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.AtLeastMinimumWage<T>(competence), message, code);

        /// <summary>Exige salário de pelo menos o piso estadual da faixa; <c>{compare}</c> recebe o piso.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="state">Sigla da UF.</param>
        /// <param name="band">Faixa, grupo ou inciso da lei estadual.</param>
        /// <param name="competence">Data de referência.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.StateWageFloor"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.StateWageFloor"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="state"/>, <paramref name="band"/> ou <paramref name="competence"/> é nulo.</exception>
        /// <remarks>LC 103/2000 e leis estaduais. Sem UF ou sem piso vigente, a regra não se aplica.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.Salary).AtLeastStateWageFloor(x =&gt; x.State, x =&gt; x.FloorBand, x =&gt; x.Start).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> AtLeastStateWageFloor<T>(this IRuleBuilder<T, decimal> builder, Func<T, string?> state, Func<T, int> band, Func<T, DateTime> competence, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.AtLeastStateWageFloor<T>(state, band, competence), message, code);

        /// <summary>Exige salário de pelo menos o piso estadual da faixa; <c>{compare}</c> recebe o piso.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="state">Sigla da UF.</param>
        /// <param name="band">Faixa, grupo ou inciso da lei estadual.</param>
        /// <param name="competence">Data de referência.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.StateWageFloor"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.StateWageFloor"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="state"/>, <paramref name="band"/>, <paramref name="competence"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>LC 103/2000 e leis estaduais. Sem UF ou sem piso vigente, a regra não se aplica.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(contract).Field(x =&gt; x.Salary).AtLeastStateWageFloor(x =&gt; x.State, x =&gt; x.FloorBand, x =&gt; x.Start).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, decimal> AtLeastStateWageFloor<T>(this IRuleBuilder<T, decimal> builder, Func<T, string?> state, Func<T, int> band, Func<T, DateTime> competence, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.AtLeastStateWageFloor<T>(state, band, competence), message, code);

        /// <summary>Exige número de aprendizes entre 5% (fração para cima) e 15% dos empregados; <c>{compare}</c> recebe a faixa.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="employees">Empregados em funções que demandam formação profissional.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.ApprenticeQuota"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.ApprenticeQuota"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="employees"/> é nulo.</exception>
        /// <remarks>CLT, art. 429.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Apprentices).ApprenticeQuota(x =&gt; x.EmployeesRequiringTraining).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> ApprenticeQuota<T>(this IRuleBuilder<T, int> builder, Func<T, int> employees, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.ApprenticeQuota<T>(employees), message, code);

        /// <summary>Exige número de aprendizes entre 5% (fração para cima) e 15% dos empregados; <c>{compare}</c> recebe a faixa.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="employees">Empregados em funções que demandam formação profissional.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.ApprenticeQuota"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.ApprenticeQuota"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="employees"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>CLT, art. 429.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.Apprentices).ApprenticeQuota(x =&gt; x.EmployeesRequiringTraining).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> ApprenticeQuota<T>(this IRuleBuilder<T, int> builder, Func<T, int> employees, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.ApprenticeQuota<T>(employees), message, code);

        /// <summary>Exige o mínimo de empregados com deficiência ou reabilitados (2% a 5% a partir de 100 empregados); <c>{compare}</c> recebe o mínimo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="employees">Total de empregados.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.DisabilityQuota"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.DisabilityQuota"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="employees"/> é nulo.</exception>
        /// <remarks>Lei 8.213/1991, art. 93.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.DisabledEmployees).DisabilityQuota(x =&gt; x.Employees).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> DisabilityQuota<T>(this IRuleBuilder<T, int> builder, Func<T, int> employees, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.DisabilityQuota<T>(employees), message, code);

        /// <summary>Exige o mínimo de empregados com deficiência ou reabilitados (2% a 5% a partir de 100 empregados); <c>{compare}</c> recebe o mínimo.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="employees">Total de empregados.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.DisabilityQuota"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.DisabilityQuota"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="employees"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Lei 8.213/1991, art. 93.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.DisabledEmployees).DisabilityQuota(x =&gt; x.Employees).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> DisabilityQuota<T>(this IRuleBuilder<T, int> builder, Func<T, int> employees, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.DisabilityQuota<T>(employees), message, code);

        /// <summary>Exige jornada diária de até 8 horas mais 2 horas extras.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.DailyLimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.DailyLimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>CF, art. 7º, XIII; CLT, art. 59. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(timesheet).Field(x =&gt; x.Shifts).WithinDailyLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<WorkShift>?> WithinDailyLimit<T>(this IRuleBuilder<T, IEnumerable<WorkShift>?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.DailyLimit<T>(), message, code);

        /// <summary>Exige jornada diária de até 8 horas mais 2 horas extras.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.DailyLimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.DailyLimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>CF, art. 7º, XIII; CLT, art. 59. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(timesheet).Field(x =&gt; x.Shifts).WithinDailyLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<WorkShift>?> WithinDailyLimit<T>(this IRuleBuilder<T, IEnumerable<WorkShift>?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.DailyLimit<T>(), message, code);

        /// <summary>Exige jornada semanal normal de até 44 horas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.WeeklyLimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.WeeklyLimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>CF, art. 7º, XIII. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(timesheet).Field(x =&gt; x.Shifts).WithinWeeklyLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<WorkShift>?> WithinWeeklyLimit<T>(this IRuleBuilder<T, IEnumerable<WorkShift>?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.WeeklyLimit<T>(), message, code);

        /// <summary>Exige jornada semanal normal de até 44 horas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.WeeklyLimit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.WeeklyLimit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>CF, art. 7º, XIII. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(timesheet).Field(x =&gt; x.Shifts).WithinWeeklyLimit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<WorkShift>?> WithinWeeklyLimit<T>(this IRuleBuilder<T, IEnumerable<WorkShift>?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.WeeklyLimit<T>(), message, code);

        /// <summary>Exige 11 horas consecutivas de descanso entre duas jornadas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.RestBetweenShifts"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.RestBetweenShifts"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>CLT, art. 66. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(timesheet).Field(x =&gt; x.Shifts).RestBetweenShifts().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<WorkShift>?> RestBetweenShifts<T>(this IRuleBuilder<T, IEnumerable<WorkShift>?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.RestBetweenShifts<T>(), message, code);

        /// <summary>Exige 11 horas consecutivas de descanso entre duas jornadas.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.RestBetweenShifts"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.RestBetweenShifts"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>CLT, art. 66. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(timesheet).Field(x =&gt; x.Shifts).RestBetweenShifts().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<WorkShift>?> RestBetweenShifts<T>(this IRuleBuilder<T, IEnumerable<WorkShift>?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.RestBetweenShifts<T>(), message, code);

        /// <summary>Exige conteúdo de AFD no leiaute da Portaria MTP 671/2021.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="rep">Tipo do registrador que gerou o arquivo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.TimeClockFile"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.TimeClockFile"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Portaria MTP 671/2021, Anexo V. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(upload).Field(x =&gt; x.Content).AfdFile(RepType.RepC).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> AfdFile<T>(this IRuleBuilder<T, string?> builder, RepType rep, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.AfdFile<T>(rep), message, code);

        /// <summary>Exige conteúdo de AFD no leiaute da Portaria MTP 671/2021.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="rep">Tipo do registrador que gerou o arquivo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.TimeClockFile"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.TimeClockFile"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Portaria MTP 671/2021, Anexo V. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(upload).Field(x =&gt; x.Content).AfdFile(RepType.RepC).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> AfdFile<T>(this IRuleBuilder<T, string?> builder, RepType rep, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.AfdFile<T>(rep), message, code);

        /// <summary>Exige conteúdo de AEJ no leiaute da Portaria MTP 671/2021.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.JourneyFile"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.JourneyFile"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>Portaria MTP 671/2021, Anexo VI. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(upload).Field(x =&gt; x.Content).AejFile().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> AejFile<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.AejFile<T>(), message, code);

        /// <summary>Exige conteúdo de AEJ no leiaute da Portaria MTP 671/2021.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.JourneyFile"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.JourneyFile"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>Portaria MTP 671/2021, Anexo VI. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(upload).Field(x =&gt; x.Content).AejFile().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, string?> AejFile<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.AejFile<T>(), message, code);

        /// <summary>Exige último exame clínico periódico dentro do prazo da NR-7 (anual para expostos, bienal para os demais).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="exposedToRisks">Exposição a risco ocupacional ou doença crônica (periodicidade anual).</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.MedicalExam"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.MedicalExam"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="exposedToRisks"/> é nulo.</exception>
        /// <remarks>NR-7, item 7.5.8 (Portaria SEPRT 6.734/2020). Nulo é considerado válido. A data de hoje vem do <see cref="SystemClock"/>.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(worker).Field(x =&gt; x.LastExam).PeriodicExamUpToDate(x =&gt; x.ExposedToRisks).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> PeriodicExamUpToDate<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, bool> exposedToRisks, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.PeriodicExamUpToDate<T>(exposedToRisks, SystemClock.Instance), message, code);

        /// <summary>Exige último exame clínico periódico dentro do prazo da NR-7 (anual para expostos, bienal para os demais).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="exposedToRisks">Exposição a risco ocupacional ou doença crônica (periodicidade anual).</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.MedicalExam"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.MedicalExam"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="exposedToRisks"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>NR-7, item 7.5.8 (Portaria SEPRT 6.734/2020). Nulo é considerado válido. A data de hoje vem do <see cref="SystemClock"/>.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(worker).Field(x =&gt; x.LastExam).PeriodicExamUpToDate(x =&gt; x.ExposedToRisks).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> PeriodicExamUpToDate<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, bool> exposedToRisks, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.PeriodicExamUpToDate<T>(exposedToRisks, SystemClock.Instance), message, code);

        /// <summary>Exige último exame clínico periódico dentro do prazo da NR-7 (anual para expostos, bienal para os demais).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="exposedToRisks">Exposição a risco ocupacional ou doença crônica (periodicidade anual).</param>
        /// <param name="clock">Relógio que dá a data de hoje.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.MedicalExam"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.MedicalExam"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="exposedToRisks"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>NR-7, item 7.5.8 (Portaria SEPRT 6.734/2020). Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(worker).Field(x =&gt; x.LastExam).PeriodicExamUpToDate(x =&gt; x.ExposedToRisks).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> PeriodicExamUpToDate<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, bool> exposedToRisks, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.PeriodicExamUpToDate<T>(exposedToRisks, clock), message, code);

        /// <summary>Exige último exame clínico periódico dentro do prazo da NR-7 (anual para expostos, bienal para os demais).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="exposedToRisks">Exposição a risco ocupacional ou doença crônica (periodicidade anual).</param>
        /// <param name="clock">Relógio que dá a data de hoje.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.MedicalExam"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.MedicalExam"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="exposedToRisks"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>NR-7, item 7.5.8 (Portaria SEPRT 6.734/2020). Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(worker).Field(x =&gt; x.LastExam).PeriodicExamUpToDate(x =&gt; x.ExposedToRisks).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> PeriodicExamUpToDate<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, bool> exposedToRisks, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.PeriodicExamUpToDate<T>(exposedToRisks, clock), message, code);

        /// <summary>Exige revisão do PGR no prazo da NR-1 (2 anos, ou 3 com gestão certificada).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="certifiedManagement">Sistema de gestão de SST certificado (revisão a cada 3 anos).</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.RiskProgram"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.RiskProgram"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="certifiedManagement"/> é nulo.</exception>
        /// <remarks>NR-1, item 1.5.4.4.6 (Portaria SEPRT 6.730/2020). Nulo é considerado válido. A data de hoje vem do <see cref="SystemClock"/>.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.PgrReviewedOn).RiskProgramUpToDate(x =&gt; x.Certified).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> RiskProgramUpToDate<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, bool> certifiedManagement, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.RiskProgramUpToDate<T>(certifiedManagement, SystemClock.Instance), message, code);

        /// <summary>Exige revisão do PGR no prazo da NR-1 (2 anos, ou 3 com gestão certificada).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="certifiedManagement">Sistema de gestão de SST certificado (revisão a cada 3 anos).</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.RiskProgram"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.RiskProgram"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="certifiedManagement"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>NR-1, item 1.5.4.4.6 (Portaria SEPRT 6.730/2020). Nulo é considerado válido. A data de hoje vem do <see cref="SystemClock"/>.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.PgrReviewedOn).RiskProgramUpToDate(x =&gt; x.Certified).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> RiskProgramUpToDate<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, bool> certifiedManagement, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.RiskProgramUpToDate<T>(certifiedManagement, SystemClock.Instance), message, code);

        /// <summary>Exige revisão do PGR no prazo da NR-1 (2 anos, ou 3 com gestão certificada).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="certifiedManagement">Sistema de gestão de SST certificado (revisão a cada 3 anos).</param>
        /// <param name="clock">Relógio que dá a data de hoje.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.RiskProgram"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.RiskProgram"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="certifiedManagement"/> ou <paramref name="clock"/> é nulo.</exception>
        /// <remarks>NR-1, item 1.5.4.4.6 (Portaria SEPRT 6.730/2020). Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.PgrReviewedOn).RiskProgramUpToDate(x =&gt; x.Certified).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> RiskProgramUpToDate<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, bool> certifiedManagement, IClock clock, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.RiskProgramUpToDate<T>(certifiedManagement, clock), message, code);

        /// <summary>Exige revisão do PGR no prazo da NR-1 (2 anos, ou 3 com gestão certificada).</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="certifiedManagement">Sistema de gestão de SST certificado (revisão a cada 3 anos).</param>
        /// <param name="clock">Relógio que dá a data de hoje.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.RiskProgram"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.RiskProgram"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="certifiedManagement"/>, <paramref name="clock"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>NR-1, item 1.5.4.4.6 (Portaria SEPRT 6.730/2020). Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(company).Field(x =&gt; x.PgrReviewedOn).RiskProgramUpToDate(x =&gt; x.Certified).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, DateTime?> RiskProgramUpToDate<T>(this IRuleBuilder<T, DateTime?> builder, Func<T, bool> certifiedManagement, IClock clock, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.RiskProgramUpToDate<T>(certifiedManagement, clock), message, code);

        /// <summary>Exige dias de férias até os de direito pelas faltas (30, 24, 18, 12 ou 0); <c>{compare}</c> recebe os dias de direito.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="absences">Faltas injustificadas no período aquisitivo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.Vacation"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.Vacation"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="absences"/> é nulo.</exception>
        /// <remarks>CLT, art. 130.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(vacation).Field(x =&gt; x.Days).VacationDays(x =&gt; x.Absences).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> VacationDays<T>(this IRuleBuilder<T, int> builder, Func<T, int> absences, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.VacationDays<T>(absences), message, code);

        /// <summary>Exige dias de férias até os de direito pelas faltas (30, 24, 18, 12 ou 0); <c>{compare}</c> recebe os dias de direito.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="absences">Faltas injustificadas no período aquisitivo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.Vacation"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.Vacation"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/>, <paramref name="absences"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>CLT, art. 130.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(vacation).Field(x =&gt; x.Days).VacationDays(x =&gt; x.Absences).Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, int> VacationDays<T>(this IRuleBuilder<T, int> builder, Func<T, int> absences, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.VacationDays<T>(absences), message, code);

        /// <summary>Exige fracionamento de férias em até três períodos, um com 14 dias ou mais e os demais com 5 ou mais.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Mensagem personalizada, com marcadores, ou <see langword="null"/> para a padrão.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.VacationSplit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.VacationSplit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> é nulo.</exception>
        /// <remarks>CLT, art. 134, § 1º. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(vacation).Field(x =&gt; x.Periods).VacationSplit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<int>?> VacationSplit<T>(this IRuleBuilder<T, IEnumerable<int>?> builder, string? message = null, string? code = null)
            => Apply.Rule(builder, LaborRules.VacationSplit<T>(), message, code);

        /// <summary>Exige fracionamento de férias em até três períodos, um com 14 dias ou mais e os demais com 5 ou mais.</summary>
        /// <typeparam name="T">Tipo do objeto validado.</typeparam>
        /// <param name="builder">Construtor do campo.</param>
        /// <param name="message">Função que monta a mensagem a partir do objeto validado.</param>
        /// <param name="code">Código personalizado, ou <see langword="null"/> para <see cref="CltErrorCodes.VacationSplit"/>.</param>
        /// <returns>O mesmo construtor, para encadear regras. Quando o valor é inválido, a validação devolve o erro <see cref="CltErrorCodes.VacationSplit"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> ou <paramref name="message"/> é nulo.</exception>
        /// <remarks>CLT, art. 134, § 1º. Nulo é considerado válido.</remarks>
        /// <example>
        /// <code>
        /// Maat.For(vacation).Field(x =&gt; x.Periods).VacationSplit().Validate();
        /// </code>
        /// </example>
        public static IRuleBuilder<T, IEnumerable<int>?> VacationSplit<T>(this IRuleBuilder<T, IEnumerable<int>?> builder, Func<T, string> message, string? code = null)
            => Apply.Rule(builder, LaborRules.VacationSplit<T>(), message, code);
    }
}
