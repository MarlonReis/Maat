# Maat.Labor

Trabalhista e previdenciário da Maat: as validações e os cálculos que um ERP brasileiro faz antes de admitir um empregado, fechar a folha, recolher o FGTS ou transmitir um evento ao eSocial. O módulo cobre o eSocial no leiaute S-1.3 (validação dos 50 eventos pelos XSD oficiais, assinatura XMLDSig por porta, Id do evento de 36 posições, prazos e as 13 regras oficiais de ordem e dependência entre eventos), as tabelas 01, 03, 18, 19 e 24, a qualificação cadastral, o MTE (CBO 2002, jornada e trabalho noturno da CLT, AFD e AEJ do ponto eletrônico, NR-1 e NR-7, cotas de aprendizes e de pessoas com deficiência, salário mínimo, pisos estaduais, férias e 13º), o INSS (NIS, tabela progressiva com teto, patronal com RAT × FAP e terceiros, FPAS, contribuinte individual e retenção de 11%) e o FGTS Digital (depósito de 8%, 2% ou 11,2%, multa rescisória, vencimento no dia 20 e incidência por natureza da rubrica). Ele estende a API fluente do [Maat.Core](../../README.md) (`Maat.For(this).Field(...)`) e se apoia no [Maat.Rules](../Maat.Rules/README.md) e no [Maat.Identity](../Maat.Identity/README.md).

- Alvos: `netstandard2.0` e `net8.0`, compilado em C# 8.
- Zero dependências: só a BCL e os módulos `Maat.Core`, `Maat.Rules` e `Maat.Identity`. Nenhum `PackageReference` na biblioteca.
- 100% de cobertura de linha, branch e método e 100% de mutantes mortos (Stryker.NET, nível `Complete`), sem supressões.
- 40 regras fluentes (84 sobrecargas, contando as duas formas de mensagem e as variantes com relógio) e 67 códigos de erro estáveis `MAAT.<AREA>.<MOTIVO>`.
- Cada regra oficial do eSocial (`REGRA_*`) é uma classe própria, com o nome oficial no código de erro (`MAAT.ESOCIAL.REGRA_EXISTE_VINCULO`).
- 52 XSD do leiaute S-1.3 e 9 tabelas oficiais embutidos no assembly; as tabelas que mudam no tempo têm vigência e são trocáveis por `ITableProvider`.
- Consultas externas (assinatura do XML e qualificação cadastral) são portas: interfaces que o seu sistema implementa, sem HTTP dentro da biblioteca.

## Sumário

1. [Instalação](#1-instalação)
2. [Primeiro uso](#2-primeiro-uso)
3. [Conceitos](#3-conceitos)
4. [Catálogo de regras](#4-catálogo-de-regras)
5. [eSocial: XSD, assinatura e ordem dos eventos](#5-esocial-xsd-assinatura-e-ordem-dos-eventos)
6. [Objetos de valor e cálculos](#6-objetos-de-valor-e-cálculos)
7. [Tabelas embutidas e vigência](#7-tabelas-embutidas-e-vigência)
8. [Personalização](#8-personalização)
9. [Códigos de erro](#9-códigos-de-erro)
10. [Qualidade e build](#10-qualidade-e-build)
11. [Normas e fontes](#11-normas-e-fontes)
12. [Arquitetura](#12-arquitetura)
13. [Perguntas frequentes](#13-perguntas-frequentes)

## 1. Instalação

```bash
dotnet add package Maat.Labor
```

Dentro deste repositório, use a referência de projeto:

```xml
<ProjectReference Include="..\..\src\Maat.Labor\Maat.Labor.csproj" />
```

Um único `using MaatLib;` traz `Maat.For` e todas as regras fluentes, porque as classes de extensão (`InssRules`, `FgtsRules`, `MteRules` e `ESocialRules`) ficam no namespace `MaatLib`. Os tipos ficam em namespaces por área:

| Namespace | Tipos |
|---|---|
| `MaatLib.Labor` | `LaborTables`, `LaborCode<TSelf>` e todos os códigos de erro (`NisErrorCodes`, `InssErrorCodes`, `FgtsErrorCodes`, `CboErrorCodes`, `CltErrorCodes`, `ESocialErrorCodes`) |
| `MaatLib.Labor.Inss` | `Nis`, `EmployeeContribution`, `InssBracket`, `EmployerContribution`, `Fpas`, `ThirdPartyCode`, `ThirdPartyEntity`, `IndividualContribution`, `IndividualPlan`, `ServiceWithholding` |
| `MaatLib.Labor.Fgts` | `FgtsCalculator`, `FgtsTerminationType`, `FgtsDueDate`, `FgtsIncidence`, `GfdPaymentMethod` |
| `MaatLib.Labor.Mte` | `Cbo`, `WorkShift`, `WorkJourney`, `JourneySummary`, `NightWork`, `NightWorkKind`, `AfdFile`, `AejFile`, `RepType`, `OccupationalHealth`, `Quotas`, `Vacation`, `ThirteenthSalary` |
| `MaatLib.Labor.ESocial` | `ESocialEventId`, `ESocialEventType`, `ESocialEventGroup`, `ESocialSchemaValidator`, `ESocialDocumentValidator`, `ESocialEvent`, `ESocialEventSequence`, `ESocialHistory`, `IESocialEventRule`, `OfficialESocialRule`, `ESocialDeadlines`, `WorkerCategory`, `LeaveReason`, `TerminationReason`, `RubricNature`, `HarmfulAgent`, `WorkerQualification`, `IQualificationQuery` |
| `MaatLib.Labor.ESocial.Rules` | `RegraExisteInfoEmpregador` a `RegraReaberturaValidaPeriodoApuracao`, uma classe por regra oficial |

## 2. Primeiro uso

Uma admissão com as regras do trabalhador, do contrato e do prazo do S-2200:

```csharp
using MaatLib;

public sealed class Admission
{
    public string? Cpf { get; set; }
    public string? Nis { get; set; }
    public string? Cbo { get; set; }
    public string? Category { get; set; }
    public decimal Salary { get; set; }
    public string State { get; set; } = "SP";
    public int WageBand { get; set; } = 1;
    public DateTime Start { get; set; }
    public DateTime? SentAt { get; set; }

    public Result<Admission> Validate() =>
        Maat.For(this)
            .Field(x => x.Cpf).Required().Cpf()
            .Field(x => x.Nis).Required().Nis()
            .Field(x => x.Cbo).Required().Cbo()
            .Field(x => x.Category).Required().WorkerCategory()
            .Field(x => x.Salary).AtLeastMinimumWage(x => x.Start).AtLeastStateWageFloor(x => x.State, x => x.WageBand, x => x.Start)
            .Field(x => x.SentAt).AdmissionSentInTime(x => x.Start)
            .Validate();
}
```

O resultado é um `Result<T>`: sucesso com o próprio objeto, ou falha com a lista de `Error` (código, mensagem em pt-BR e caminho do campo):

```csharp
var result = admission.Validate();
result.Match(
    ok => Transmitir(ok),
    errors => Rejeitar(errors.Select(e => $"{e.Field}: [{e.Code}] {e.Message}")));
// Salary: [MAAT.CLT.MINIMUM_WAGE] O campo Salary não pode ser menor que o salário mínimo (1621.00).
```

## 3. Conceitos

- **Nulo é válido.** Toda regra deste módulo aceita o campo nulo; combine com `Required()` do Núcleo para exigir o campo. As regras que dependem de outro campo (`AtLeastMinimumWage(x => x.Inicio)`, `FgtsIncidence(x => x.Natureza)`...) também aceitam quando não há como calcular a referência (tabela sem vigência na data, categoria inexistente), porque a falta dela é assunto da regra daquele campo.
- **Duas sobrecargas por regra.** Uma recebe a mensagem como texto opcional com marcadores (`{field}`, `{compare}`) e um código opcional; a outra recebe uma função que monta a mensagem a partir do objeto validado. Valores em `{compare}` saem com ponto decimal (`1621.00`) e datas em `dd/MM/yyyy`.
- **Regras que dependem de hoje** (`PeriodicExamUpToDate`, `RiskProgramUpToDate` e as regras `REGRA_VALIDA_DT_FUTURA` e `REGRA_VALIDA_PERIODO_APURACAO`) recebem um `IClock`, para teste e para reprocessar uma data passada. Sem relógio, usam `SystemClock.Instance`.
- **Objetos de valor** (`Nis`, `Cbo`, `Fpas`, `ThirdPartyCode`, `WorkerCategory`, `RubricNature`, `HarmfulAgent`, `ESocialEventId`...) são imutáveis, comparam por valor e têm `Create(texto)` (que devolve `Result<T>` com o motivo da falha) e `IsValid(texto)`. `Create` aceita o texto com máscara e espaços.
- **Cálculos** devolvem `Result<decimal>` com arredondamento `MidpointRounding.AwayFromZero` em 2 casas (o RAT ajustado pelo FAP em 4). Valores negativos ou fora do intervalo viram falha com código, nunca exceção.
- **Portas.** A biblioteca não faz HTTP nem acessa certificado: `IXmlSignatureVerifier` (do Núcleo) confere a assinatura XMLDSig e `IQualificationQuery` consulta a qualificação cadastral. O ERP implementa as duas (certificado A1/A3, webservice, cache local).

## 4. Catálogo de regras

### INSS (`InssRules`)

| Regra | Campo | O que confere | Código |
|---|---|---|---|
| `Nis()` | `string?` | NIT/PIS/PASEP/NIS com 11 dígitos e DV módulo 11 | `MAAT.NIS.INVALID` |
| `Fpas()` | `string?` | código FPAS com DV e existente na tabela | `MAAT.INSS.FPAS` |
| `ThirdPartyCode()` | `string?` | código de terceiros (soma dos códigos das entidades) | `MAAT.INSS.THIRD_PARTY` |
| `RatRate()` | `decimal` | RAT de 1%, 2% ou 3% | `MAAT.INSS.RAT_RATE` |
| `Fap()` | `decimal` | FAP de 0,5000 a 2,0000, com até 4 casas | `MAAT.INSS.FAP` |
| `WithinInssCeiling(x => x.Competencia)` | `decimal` | salário de contribuição até o teto da competência | `MAAT.INSS.CEILING` |
| `InssContribution(x => x.Salario, x => x.Competencia)` | `decimal` | desconto do empregado igual ao da tabela progressiva | `MAAT.INSS.CONTRIBUTION` |

### FGTS (`FgtsRules`)

| Regra | Campo | O que confere | Código |
|---|---|---|---|
| `FgtsIncidence(x => x.Natureza)` | `string?` | código de incidência do FGTS (`codIncFGTS`) compatível com a natureza da rubrica | `MAAT.FGTS.INCIDENCE` |
| `FgtsDeposit(x => x.Base, x => x.Categoria)` | `decimal` | depósito de 8% (2% aprendiz, 11,2% doméstico) | `MAAT.FGTS.DEPOSIT` |
| `TerminationFine(x => x.Saldo, x => x.Tipo)` | `decimal` | multa de 40% ou 20% conforme o tipo de rescisão | `MAAT.FGTS.TERMINATION_FINE` |
| `GfdPaidInTime(x => x.Competencia)` | `DateTime?` | pagamento da GFD até o vencimento (dia 20, antecipado para dia útil) | `MAAT.FGTS.DUE_DATE` |
| `GfdPaidByPix()` | `GfdPaymentMethod` | GFD paga por Pix | `MAAT.FGTS.PAYMENT_METHOD` |

### MTE e CLT (`MteRules`)

| Regra | Campo | O que confere | Código |
|---|---|---|---|
| `Cbo()` | `string?` | ocupação de 6 dígitos da CBO 2002 | `MAAT.CBO.INVALID` |
| `CboAllowedFor(x => x.Cargo.Cbos)` | `string?` | CBO entre as admitidas para o cargo | `MAAT.CBO.INCOMPATIBLE` |
| `AtLeastMinimumWage(x => x.Competencia)` | `decimal` | salário mensal de pelo menos o mínimo vigente | `MAAT.CLT.MINIMUM_WAGE` |
| `AtLeastStateWageFloor(x => x.Uf, x => x.Faixa, x => x.Competencia)` | `decimal` | salário de pelo menos o piso estadual da faixa | `MAAT.CLT.STATE_WAGE_FLOOR` |
| `ApprenticeQuota(x => x.Funcoes)` | `int` | aprendizes entre 5% e 15% das funções que demandam formação | `MAAT.CLT.APPRENTICE_QUOTA` |
| `DisabilityQuota(x => x.Empregados)` | `int` | pessoas com deficiência na cota de 2% a 5% (a partir de 100 empregados) | `MAAT.CLT.DISABILITY_QUOTA` |
| `WithinDailyLimit()` | `IEnumerable<WorkShift>?` | até 8 horas mais 2 extras por dia | `MAAT.CLT.DAILY_LIMIT` |
| `WithinWeeklyLimit()` | `IEnumerable<WorkShift>?` | até 44 horas normais por semana (segunda a domingo) | `MAAT.CLT.WEEKLY_LIMIT` |
| `RestBetweenShifts()` | `IEnumerable<WorkShift>?` | 11 horas entre duas jornadas | `MAAT.CLT.REST_BETWEEN_SHIFTS` |
| `AfdFile(RepType.RepC)` | `string?` | AFD do REP-C, REP-A ou REP-P (NSR, tipos, CPF, CRC-16 ou hash) | `MAAT.CLT.TIME_CLOCK_FILE` |
| `AejFile()` | `string?` | AEJ com registros 01 a 99 em ordem | `MAAT.CLT.JOURNEY_FILE` |
| `PeriodicExamUpToDate(x => x.ExpostoARiscos[, clock])` | `DateTime?` | exame periódico em dia (anual com risco, bienal sem) | `MAAT.CLT.MEDICAL_EXAM` |
| `RiskProgramUpToDate(x => x.GestaoCertificada[, clock])` | `DateTime?` | PGR revisado a cada 2 anos (3 com gestão certificada) | `MAAT.CLT.RISK_PROGRAM` |
| `VacationDays(x => x.Faltas)` | `int` | dias de férias até o direito do art. 130 | `MAAT.CLT.VACATION` |
| `VacationSplit()` | `IEnumerable<int>?` | até 3 períodos, um com 14 dias ou mais e os demais com 5 ou mais | `MAAT.CLT.VACATION_SPLIT` |

### eSocial (`ESocialRules`)

| Regra | Campo | O que confere | Código |
|---|---|---|---|
| `ESocialEventId()` | `string?` | Id de 36 posições (`ID` + inscrição + data e hora + sequencial) | `MAAT.ESOCIAL.EVENT_ID` |
| `WorkerCategory()` | `string?` | categoria da Tabela 01 | `MAAT.ESOCIAL.CATEGORY` |
| `LeaveReason()` | `string?` | motivo de afastamento da Tabela 18 | `MAAT.ESOCIAL.LEAVE_REASON` |
| `TerminationReason()` | `string?` | motivo de desligamento da Tabela 19 que implica rescisão | `MAAT.ESOCIAL.TERMINATION_REASON` |
| `RubricNature()` | `string?` | natureza da rubrica de 4 dígitos (Tabela 03) | `MAAT.ESOCIAL.RUBRIC_NATURE` |
| `HarmfulAgents()` | `IEnumerable<string>?` | códigos de agente nocivo da Tabela 24 | `MAAT.ESOCIAL.HARMFUL_AGENT` |
| `HarmfulAgentAbsenceExclusive()` | `IEnumerable<string>?` | `09.01.001` (ausência) sozinho | `MAAT.ESOCIAL.HARMFUL_AGENT_ABSENCE` |
| `ESocialSchema(tipo)` | `string?` | XML válido pelo XSD do evento no S-1.3 | `MAAT.ESOCIAL.SCHEMA` |
| `AdmissionSentInTime(x => x.Inicio)` | `DateTime?` | S-2200 até o dia anterior ao início | `MAAT.ESOCIAL.ADMISSION_DEADLINE` |
| `PeriodicSentInTime(x => x.Periodo)` | `DateTime?` | periódicos até o dia 15 do mês seguinte (antecipado para dia útil) | `MAAT.ESOCIAL.PERIODIC_DEADLINE` |
| `CatSentInTime(x => x.Acidente, x => x.Obito)` | `DateTime?` | S-2210 até o 1º dia útil seguinte, ou no mesmo dia em caso de óbito | `MAAT.ESOCIAL.CAT_DEADLINE` |
| `OccupationalHealthSentInTime(x => x.Data)` | `DateTime?` | S-2220 e S-2240 até o dia 15 do mês seguinte | `MAAT.ESOCIAL.SST_DEADLINE` |
| `QualifiedRegistration(query, x => x.Nis, x => x.Nome, x => x.Nascimento)` | `string?` (CPF) | qualificação cadastral aprovada (assíncrona) | `MAAT.ESOCIAL.QUALIFICATION` |

## 5. eSocial: XSD, assinatura e ordem dos eventos

**XSD.** Os 52 XSD do leiaute S-1.3 (os 50 eventos, `tipos.xsd` e o `xmldsig-core-schema.xsd`) ficam embutidos no assembly e são resolvidos por um `XmlResolver` interno, sem disco nem rede. `ESocialSchemaValidator` implementa `IXmlSchemaValidator` do Núcleo e devolve um erro por violação, com linha e coluna; um XML de outro namespace também é recusado.

```csharp
var tipo = ESocialEventType.Find("S-2200").Value;  // ou Find("evtAdmissao")
tipo.Namespace;  // "http://www.esocial.gov.br/schema/evt/evtAdmissao/v_S_01_03_00"
new ESocialSchemaValidator(tipo).Validate(xml);   // Result<Unit>
```

**Assinatura.** `ESocialDocumentValidator` identifica o evento pelo namespace da raiz, valida o XSD e confere a assinatura pela porta `IXmlSignatureVerifier`, que o ERP implementa com o certificado (por exemplo, `SignedXml` do .NET com o A1):

```csharp
var validador = new ESocialDocumentValidator(new MeuVerificadorXmlDsig());
Result<ESocialEventType> resultado = validador.Validate(xml); // MAAT.ESOCIAL.SCHEMA, MALFORMED, EVENT_TYPE ou SIGNATURE
```

**Ordem e dependências.** `ESocialEventSequence` percorre os eventos de um lote, na ordem de envio, e aplica as regras oficiais do manual de orientação. Cada regra é uma classe em `MaatLib.Labor.ESocial.Rules`, com o nome oficial no código de erro e o campo `Events[i]` apontando o evento:

| Regra oficial | O que recusa |
|---|---|
| `REGRA_EXISTE_INFO_EMPREGADOR` | qualquer evento antes do S-1000 |
| `REGRA_VALIDA_ID_EVENTO` | Id com inscrição diferente da do empregador do S-1000 |
| `REGRA_CONTROLE_DUPLICIDADE` | Id repetido |
| `REGRA_VALIDA_TRABALHADOR_BASE_CPF` | CPF do trabalhador inválido |
| `REGRA_EXISTE_VINCULO` | S-2205, S-2206, S-2230 ou S-2299 sem a admissão (S-2200) |
| `REGRA_VINCULO_ATIVO_NA_DTEVENTO` | evento do vínculo com data posterior ao desligamento |
| `REGRA_EXISTE_EVENTO_DESLIGAMENTO` | reintegração (S-2298) sem desligamento |
| `REGRA_EVENTO_POSTERIOR_CAT_OBITO` | evento posterior ao óbito informado na CAT (exceto S-2299 e S-3000) |
| `REGRA_VALIDA_DT_FUTURA` | S-2210, S-2220 ou S-2240 com data futura |
| `REGRA_VALIDA_PERIODO_APURACAO` | período de apuração futuro ou anterior ao início do empregador |
| `REGRA_ENVIO_PROC_FECHAMENTO` | evento periódico de período fechado (S-1299) e não reaberto |
| `REGRA_VALIDA_FECHAMENTO_FOPAG` | S-1299 de período já fechado |
| `REGRA_REABERTURA_VALIDA_PERIODO_APURACAO` | S-1298 de período que não está fechado |

```csharp
var empregador = ESocialEventId.Generate("11.222.333/0001-81", DateTime.Now, 1).Value;
var eventos = new[]
{
    new ESocialEvent(ESocialEventType.Find("S-1000").Value, empregador, date: new DateTime(2026, 1, 1)),
    new ESocialEvent(ESocialEventType.Find("S-2206").Value, workerCpf: "529.982.247-25", date: new DateTime(2026, 3, 1)),
};
var resultado = new ESocialEventSequence().Validate(eventos);
// Events[1]: [MAAT.ESOCIAL.REGRA_EXISTE_VINCULO] O evento S-2206 (posição 2) exige a admissão (S-2200) do trabalhador enviada antes.
```

Quando o lote é válido, o resultado traz o `ESocialHistory` (empregador, Ids enviados, admitidos, desligados, óbitos e períodos fechados). Para validar só parte das regras, ou acrescentar uma regra própria, passe a lista: `new ESocialEventSequence(ESocialEventSequence.DefaultRules(clock).Concat(new[] { minhaRegra }))`. Uma regra própria implementa `IESocialEventRule`; a mensagem recebe `{0}` (código do evento) e `{1}` (posição).

## 6. Objetos de valor e cálculos

```csharp
// INSS
Nis.Create("120.50503.73-5").Value.Format();                          // "120.50503.73-5"
EmployeeContribution.Calculate(3000m, new DateTime(2026, 6, 1));      // 248,60 (tabela progressiva)
EmployeeContribution.Ceiling(new DateTime(2026, 6, 1));               // 8.475,55
var patronal = EmployerContribution.Calculate(10000m, ratRate: 2m, fap: 1.5m, thirdPartyRate: 5.8m).Value;
patronal.Company; patronal.AdjustedRat; patronal.Rat; patronal.ThirdParties; // 2.000; 3; 300; 580
ThirdPartyCode.Create("0115").Value.Rate;                             // 5,8 (salário-educação, INCRA, SENAC, SESC e SEBRAE)
Fpas.IsValid("515");                                                  // true
IndividualContribution.Calculate(3000m, IndividualPlan.Simplified, new DateTime(2026, 6, 1)); // 178,31 (11% do mínimo)
ServiceWithholding.Calculate(10000m, deductions: 2000m, payrollRelief: false);              // 880

// FGTS
FgtsCalculator.Deposit(1000m, WorkerCategory.Create("103").Value);    // 20 (aprendiz, 2%)
FgtsCalculator.TerminationFine(10000m, FgtsTerminationType.Agreement); // 2.000 (20%, art. 484-A da CLT)
FgtsDueDate.For(new DateTime(2026, 11, 1));                           // 18/12/2026 (dia 20 cai no domingo)
FgtsIncidence.IsCompatible("12", "5001");                              // true (13º salário)

// MTE e CLT
Cbo.Create("2124-05").Value.Title;                                    // "Analista de desenvolvimento de sistemas"
var turno = WorkShift.Create(new DateTime(2026, 3, 2, 22, 0, 0), new DateTime(2026, 3, 3, 5, 0, 0)).Value;
NightWork.Hours(turno, NightWorkKind.Urban);                          // 7 horas
NightWork.ReducedHours(turno);                                        // 8 horas (hora de 52min30s)
WorkJourney.Check(turnos);                                            // Result<JourneySummary>: total, extras e noturno
AfdFile.Validate(conteudo, RepType.RepC);                             // Result<int> com o número de marcações
Quotas.MinimumApprentices(101); Quotas.RequiredDisabledEmployees(201); // 6; 7
Vacation.EntitledDays(10); Vacation.Pay(3000m, 30);                  // 24; 4.000 (com o terço)
ThirteenthSalary.Months(2026, new DateTime(2026, 3, 17), null);       // 10
OccupationalHealth.PeriodicExamDue(new DateTime(2026, 3, 10), exposedToRisks: true); // 10/03/2027

// eSocial
ESocialEventId.Generate("11.222.333/0001-81", new DateTime(2026, 12, 7, 8, 0, 0), 1).Value.Value;
// "ID1112223330000002026120708000000001"
ESocialDeadlines.Periodic(new DateTime(2026, 2, 1));                  // 13/03/2026 (dia 15 cai no domingo)
ESocialDeadlines.Cat(new DateTime(2026, 4, 2), death: false);         // 06/04/2026 (Sexta-feira Santa no meio)
HarmfulAgent.Create("01.01.001").Value.Group;                         // 1
TerminationReason.Create("11").Value.EndsContract;                    // false (transferência)
```

## 7. Tabelas embutidas e vigência

As tabelas ficam em `Resources/Tables/*.csv` (separador `;`, cabeçalho de metadados com `#`), lidas sob demanda e guardadas em memória por `LaborTables`. As que mudam no tempo têm as colunas `inicio` e `fim` e são consultadas por data (`VersionedTable` do Núcleo).

| Tabela | Conteúdo | Vigência |
|---|---|---|
| `cbo` | 2.782 ocupações da CBO 2002 com o título | atual |
| `esocial-categorias` | Tabela 01, categorias de trabalhadores | atual |
| `esocial-motivos-afastamento` | Tabela 18, motivos de afastamento | atual |
| `esocial-motivos-desligamento` | Tabela 19, com a marca dos motivos que não implicam rescisão | atual |
| `fpas` | 26 códigos FPAS | atual |
| `terceiros` | 13 entidades e fundos com o código e a alíquota | atual |
| `inss-empregado` | tabela progressiva de 2024, 2025 e 2026, com o teto | por data |
| `salario-minimo` | R$ 1.412 (2024), R$ 1.518 (2025) e R$ 1.621 (2026) | por data |
| `pisos-estaduais` | pisos de PR, RS, SC e SP em 2026, por faixa | por data |

Data de referência dos dados: 07/12/2026. A Tabela 03 (natureza das rubricas) e a Tabela 24 (agentes nocivos) são conferidas pelo formato e pelo grupo, sem a lista completa: o ERP que precisar da lista fechada pode acrescentá-la com uma regra própria. Para atualizar uma tabela sem nova versão da biblioteca, entregue o CSV pelo seu provedor:

```csharp
var provider = new FallbackTableProvider(new MeuProvedorDeBanco(), LaborTables.EmbeddedProvider);
var tables = new LaborTables(provider);
EmployeeContribution.Calculate(3000m, DateTime.Today, tables);
tables.FindStateWageFloor("RJ", 1, DateTime.Today);
```

## 8. Personalização

**Mensagens e códigos.** Toda regra aceita mensagem e código próprios:

```csharp
.Field(x => x.Nis).Nis("NIS {field} inválido", "ERP.NIS")
.Field(x => x.Salario).AtLeastMinimumWage(x => x.Competencia, x => $"Salário de {x.Nome} abaixo do mínimo")
```

As mensagens padrão ficam em `Resources/LaborMessages.resx` (pt-BR, cultura neutra do assembly). Um satélite `LaborMessages.en.resx` no seu projeto traduz todas de uma vez.

**Portas.** Implemente as consultas externas uma vez e passe a instância:

```csharp
public sealed class QualificacaoCadastral : IQualificationQuery
{
    public async Task<Result<bool>> QualifyAsync(WorkerQualification worker, CancellationToken token = default)
    {
        var retorno = await webserviceQualificacao.ConsultarAsync(worker.Cpf, worker.Nis, worker.Name, worker.BirthDate, token);
        return Result.Success(retorno.Aprovado);
    }
}

var result = await Maat.For(trabalhador)
    .Field(x => x.Cpf).QualifiedRegistration(new QualificacaoCadastral(), x => x.Nis, x => x.Nome, x => x.Nascimento)
    .ValidateAsync(token);
```

Uma falha da porta (`Result.Failure`) é tratada como não qualificado: a regra prefere recusar a aceitar sem confirmação.

**Regras do eSocial.** `ESocialEventSequence` recebe qualquer lista de `IESocialEventRule`; as 13 regras oficiais são públicas e podem ser combinadas com as suas.

## 9. Códigos de erro

Os códigos são constantes estáveis: troque a mensagem à vontade, mas trate o erro pelo código.

| Código | Constante | Significado |
|---|---|---|
| `MAAT.CBO.INVALID` | `CboErrorCodes.Invalid` | CBO inválida (regra fluente). |
| `MAAT.CBO.FORMAT` | `CboErrorCodes.Format` | CBO sem 6 dígitos. |
| `MAAT.CBO.NOT_FOUND` | `CboErrorCodes.NotFound` | CBO inexistente na tabela da CBO 2002. |
| `MAAT.CBO.INCOMPATIBLE` | `CboErrorCodes.Incompatible` | CBO incompatível com o cargo. |
| `MAAT.CLT.AMOUNT` | `CltErrorCodes.Amount` | Valor fora do intervalo aceito por um cálculo trabalhista. |
| `MAAT.CLT.SHIFT` | `CltErrorCodes.Shift` | Turno de trabalho inválido (fim antes do início, mais de 24 horas ou sobreposto a outro). |
| `MAAT.CLT.DAILY_LIMIT` | `CltErrorCodes.DailyLimit` | Jornada diária acima de 8 horas mais 2 horas extras. |
| `MAAT.CLT.WEEKLY_LIMIT` | `CltErrorCodes.WeeklyLimit` | Jornada semanal normal acima de 44 horas. |
| `MAAT.CLT.REST_BETWEEN_SHIFTS` | `CltErrorCodes.RestBetweenShifts` | Intervalo entre jornadas menor que 11 horas. |
| `MAAT.CLT.TIME_CLOCK_FILE` | `CltErrorCodes.TimeClockFile` | Arquivo AFD fora do leiaute da Portaria MTP 671/2021. |
| `MAAT.CLT.JOURNEY_FILE` | `CltErrorCodes.JourneyFile` | Arquivo AEJ fora do leiaute da Portaria MTP 671/2021. |
| `MAAT.CLT.MEDICAL_EXAM` | `CltErrorCodes.MedicalExam` | Exame médico ocupacional (ASO) vencido ou fora do prazo da NR-7. |
| `MAAT.CLT.RISK_PROGRAM` | `CltErrorCodes.RiskProgram` | PGR sem revisão no prazo da NR-1. |
| `MAAT.CLT.APPRENTICE_QUOTA` | `CltErrorCodes.ApprenticeQuota` | Número de aprendizes fora da cota de 5% a 15%. |
| `MAAT.CLT.DISABILITY_QUOTA` | `CltErrorCodes.DisabilityQuota` | Número de pessoas com deficiência abaixo da cota de 2% a 5%. |
| `MAAT.CLT.MINIMUM_WAGE` | `CltErrorCodes.MinimumWage` | Salário abaixo do salário mínimo nacional. |
| `MAAT.CLT.STATE_WAGE_FLOOR` | `CltErrorCodes.StateWageFloor` | Salário abaixo do piso salarial estadual. |
| `MAAT.CLT.WAGE_TABLE_NOT_FOUND` | `CltErrorCodes.WageTableNotFound` | Não há salário mínimo ou piso vigente na data. |
| `MAAT.CLT.VACATION` | `CltErrorCodes.Vacation` | Férias acima dos dias a que o empregado tem direito. |
| `MAAT.CLT.VACATION_SPLIT` | `CltErrorCodes.VacationSplit` | Fracionamento de férias fora do art. 134 da CLT. |
| `MAAT.ESOCIAL.EVENT_ID` | `ESocialErrorCodes.EventId` | Id do evento fora do formato de 36 posições. |
| `MAAT.ESOCIAL.EVENT_TYPE` | `ESocialErrorCodes.EventType` | Código ou leiaute de evento inexistente no S-1.3. |
| `MAAT.ESOCIAL.SCHEMA` | `ESocialErrorCodes.Schema` | XML do evento fora do XSD do leiaute S-1.3. |
| `MAAT.ESOCIAL.MALFORMED` | `ESocialErrorCodes.Malformed` | XML do evento malformado. |
| `MAAT.ESOCIAL.SIGNATURE` | `ESocialErrorCodes.Signature` | Assinatura XMLDSig do evento inválida. |
| `MAAT.ESOCIAL.CATEGORY` | `ESocialErrorCodes.Category` | Categoria do trabalhador inexistente na Tabela 01. |
| `MAAT.ESOCIAL.LEAVE_REASON` | `ESocialErrorCodes.LeaveReason` | Motivo de afastamento inexistente na Tabela 18. |
| `MAAT.ESOCIAL.TERMINATION_REASON` | `ESocialErrorCodes.TerminationReason` | Motivo de desligamento inexistente na Tabela 19 ou que não implica rescisão. |
| `MAAT.ESOCIAL.RUBRIC_NATURE` | `ESocialErrorCodes.RubricNature` | Natureza da rubrica fora do formato da Tabela 03. |
| `MAAT.ESOCIAL.HARMFUL_AGENT` | `ESocialErrorCodes.HarmfulAgent` | Código de agente nocivo fora da Tabela 24. |
| `MAAT.ESOCIAL.HARMFUL_AGENT_ABSENCE` | `ESocialErrorCodes.HarmfulAgentAbsence` | Código 09.01.001 (ausência de agente nocivo) informado com outros agentes. |
| `MAAT.ESOCIAL.QUALIFICATION` | `ESocialErrorCodes.Qualification` | CPF, NIS, nome e data de nascimento divergentes do CNIS na qualificação cadastral. |
| `MAAT.ESOCIAL.ADMISSION_DEADLINE` | `ESocialErrorCodes.AdmissionDeadline` | Admissão (S-2200) enviada depois do dia anterior ao início. |
| `MAAT.ESOCIAL.PERIODIC_DEADLINE` | `ESocialErrorCodes.PeriodicDeadline` | Evento periódico enviado depois do dia 15 do mês seguinte. |
| `MAAT.ESOCIAL.CAT_DEADLINE` | `ESocialErrorCodes.CatDeadline` | CAT (S-2210) enviada fora do prazo. |
| `MAAT.ESOCIAL.SST_DEADLINE` | `ESocialErrorCodes.SstDeadline` | Evento de SST (S-2220 ou S-2240) enviado depois do dia 15 do mês seguinte. |
| `MAAT.ESOCIAL.REGRA_EXISTE_INFO_EMPREGADOR` | `ESocialErrorCodes.RegraExisteInfoEmpregador` | Evento enviado antes do S-1000 (informações do empregador). |
| `MAAT.ESOCIAL.REGRA_VALIDA_ID_EVENTO` | `ESocialErrorCodes.RegraValidaIdEvento` | Id do evento com inscrição diferente da do empregador do S-1000. |
| `MAAT.ESOCIAL.REGRA_CONTROLE_DUPLICIDADE` | `ESocialErrorCodes.RegraControleDuplicidade` | Id do evento repetido. |
| `MAAT.ESOCIAL.REGRA_VALIDA_TRABALHADOR_BASE_CPF` | `ESocialErrorCodes.RegraValidaTrabalhadorBaseCpf` | CPF do trabalhador inválido. |
| `MAAT.ESOCIAL.REGRA_EXISTE_VINCULO` | `ESocialErrorCodes.RegraExisteVinculo` | Evento do vínculo sem a admissão (S-2200) do trabalhador. |
| `MAAT.ESOCIAL.REGRA_VINCULO_ATIVO_NA_DTEVENTO` | `ESocialErrorCodes.RegraVinculoAtivoNaDtevento` | Vínculo desligado (S-2299) antes da data do evento. |
| `MAAT.ESOCIAL.REGRA_EXISTE_EVENTO_DESLIGAMENTO` | `ESocialErrorCodes.RegraExisteEventoDesligamento` | Reintegração (S-2298) sem desligamento (S-2299) anterior. |
| `MAAT.ESOCIAL.REGRA_EVENTO_POSTERIOR_CAT_OBITO` | `ESocialErrorCodes.RegraEventoPosteriorCatObito` | Evento posterior à data do óbito informada na CAT (S-2210). |
| `MAAT.ESOCIAL.REGRA_VALIDA_DT_FUTURA` | `ESocialErrorCodes.RegraValidaDtFutura` | Data do evento posterior à data atual. |
| `MAAT.ESOCIAL.REGRA_VALIDA_PERIODO_APURACAO` | `ESocialErrorCodes.RegraValidaPeriodoApuracao` | Período de apuração futuro ou anterior ao início das informações do empregador. |
| `MAAT.ESOCIAL.REGRA_ENVIO_PROC_FECHAMENTO` | `ESocialErrorCodes.RegraEnvioProcFechamento` | Evento periódico de um período já fechado (S-1299) e não reaberto (S-1298). |
| `MAAT.ESOCIAL.REGRA_VALIDA_FECHAMENTO_FOPAG` | `ESocialErrorCodes.RegraValidaFechamentoFopag` | Fechamento (S-1299) de um período já fechado. |
| `MAAT.ESOCIAL.REGRA_REABERTURA_VALIDA_PERIODO_APURACAO` | `ESocialErrorCodes.RegraReaberturaValidaPeriodoApuracao` | Reabertura (S-1298) de um período que não está fechado. |
| `MAAT.FGTS.AMOUNT` | `FgtsErrorCodes.Amount` | Valor fora do intervalo aceito por um cálculo do FGTS. |
| `MAAT.FGTS.DEPOSIT` | `FgtsErrorCodes.Deposit` | Depósito do FGTS diferente do calculado. |
| `MAAT.FGTS.TERMINATION_FINE` | `FgtsErrorCodes.TerminationFine` | Multa rescisória do FGTS diferente da calculada. |
| `MAAT.FGTS.DUE_DATE` | `FgtsErrorCodes.DueDate` | Guia do FGTS Digital (GFD) paga depois do vencimento. |
| `MAAT.FGTS.PAYMENT_METHOD` | `FgtsErrorCodes.PaymentMethod` | Guia do FGTS Digital (GFD) paga por meio diferente de Pix. |
| `MAAT.FGTS.INCIDENCE` | `FgtsErrorCodes.Incidence` | Código de incidência do FGTS inválido ou incompatível com a natureza da rubrica. |
| `MAAT.INSS.AMOUNT` | `InssErrorCodes.Amount` | Valor fora do intervalo aceito por um cálculo do INSS. |
| `MAAT.INSS.TABLE_NOT_FOUND` | `InssErrorCodes.TableNotFound` | Não há tabela do INSS vigente na data. |
| `MAAT.INSS.CONTRIBUTION` | `InssErrorCodes.Contribution` | Contribuição do empregado diferente da calculada pela tabela progressiva. |
| `MAAT.INSS.CEILING` | `InssErrorCodes.Ceiling` | Salário de contribuição acima do teto. |
| `MAAT.INSS.RAT_RATE` | `InssErrorCodes.RatRate` | Alíquota RAT diferente de 1%, 2% ou 3%. |
| `MAAT.INSS.FAP` | `InssErrorCodes.Fap` | FAP fora do intervalo de 0,5000 a 2,0000. |
| `MAAT.INSS.FPAS` | `InssErrorCodes.Fpas` | Código FPAS inválido ou inexistente. |
| `MAAT.INSS.THIRD_PARTY` | `InssErrorCodes.ThirdParty` | Código de terceiros inválido. |
| `MAAT.NIS.INVALID` | `NisErrorCodes.Invalid` | NIS inválido (regra fluente). |
| `MAAT.NIS.FORMAT` | `NisErrorCodes.Format` | NIS sem 11 dígitos. |
| `MAAT.NIS.REPEATED_DIGITS` | `NisErrorCodes.RepeatedDigits` | NIS com todos os dígitos iguais. |
| `MAAT.NIS.CHECK_DIGIT` | `NisErrorCodes.CheckDigit` | Dígito verificador do NIS não confere. |

## 10. Qualidade e build

```bash
dotnet build Maat.sln -c Release
dotnet test tests/Maat.Labor.Tests -c Release /p:CollectCoverage=true /p:Threshold=100 /p:ThresholdType=line%2Cbranch%2Cmethod
cd tests/Maat.Labor.Tests && dotnet stryker
```

- 658 testes, nomeados `Metodo_Cenario_ResultadoEsperado`, sem paralelismo (para o Stryker atribuir a cobertura de cada mutante ao teste certo).
- XSD: um XML mínimo válido de cada um dos 50 eventos, gerado a partir dos próprios XSD, e testes que mudam um campo por vez.
- Cada regra oficial do eSocial é testada isolada, na sequência completa e nos limites de data (mesmo dia aceito, dia seguinte recusado).
- Cada regra fluente é testada nas duas sobrecargas: mensagem padrão, mensagem fixa com marcadores, mensagem dinâmica, código próprio, `When`, caminho em contrato aninhado e argumentos nulos.
- `TreatWarningsAsErrors` com `AnalysisLevel` `latest-all`; documentação XML em português, com `<remarks>` citando a norma e `<example>`.

## 11. Normas e fontes

| Área | Normas | Fonte dos dados |
|---|---|---|
| eSocial | Leiaute S-1.3 (NT até 08/2026), Manual de Orientação do eSocial (regras de validação) | XSD do pacote de comunicação S-1.3 (espelho público `nfephp-org/sped-esocial`, `v_S_01_03_00`) |
| Tabelas do eSocial | Tabelas 01, 03, 18, 19 e 24 do leiaute S-1.3 | transcritas dos anexos do leiaute; 03 e 24 conferidas por formato e grupo |
| NIS | Lei 8.212/1991 e roteiro de cálculo do DV da Caixa (módulo 11, pesos 3,2,9,8,7,6,5,4,3,2) | |
| INSS | Lei 8.212/1991, arts. 20 a 23 e 30; EC 103/2019, art. 28; Lei 8.212/1991, art. 31 (retenção de 11%); Decreto 3.048/1999, Anexo V (RAT); Portarias Interministeriais MPS/MF de 2024, 2025 e 2026 | portarias de reajuste |
| FPAS e terceiros | IN RFB 2.110/2022, Anexos | códigos da GPS e da Tabela 04 do eSocial |
| FGTS | Lei 8.036/1990, arts. 15 e 18; Lei 14.438/2022 e Portaria MTE 240/2024 (FGTS Digital, GFD por Pix, vencimento no dia 20); CLT, art. 484-A | |
| CBO | Portaria MTE 397/2002 | arquivo `CBO2002.CNV` do DATASUS (TabWin) |
| Jornada | CF, art. 7º, XIII; CLT, arts. 59, 66 e 73; Lei 5.889/1973, art. 7º (rural) | |
| Ponto eletrônico | Portaria MTP 671/2021, Anexos V (AFD) e VIII (AEJ) | |
| NR-1 e NR-7 | NR-1 (PGR, item 1.5.4.4.6) e NR-7 (PCMSO, itens 7.5.8 e 7.5.11) | |
| Cotas | CLT, art. 429 (aprendizes); Lei 8.213/1991, art. 93 (pessoas com deficiência) | |
| Salário mínimo e pisos | CF, art. 7º, IV; Decretos 11.864/2023, 12.342/2024 e 12.797/2025; LC 103/2000 e leis estaduais citadas no CSV | |
| Férias e 13º | CLT, arts. 130, 134 e 142 a 145; CF, art. 7º, XVII; Lei 4.090/1962 e Lei 4.749/1965 | |

As tabelas foram geradas a partir das fontes acima, conferidas em 07/12/2026. Cada CSV traz a fonte e a data no cabeçalho `#`. Os pisos estaduais vêm das leis e decretos de 2026 citados no CSV; confira o valor da sua faixa antes de usar em produção, ou entregue a sua tabela pelo `ITableProvider`.

## 12. Arquitetura

```mermaid
flowchart LR
    subgraph Labor["Maat.Labor"]
        direction TB
        Ext["MaatLib<br/>ESocialRules, InssRules,<br/>FgtsRules, MteRules"]
        ES["MaatLib.Labor.ESocial<br/>Id do evento, tipos, XSD,<br/>assinatura, prazos, tabelas"]
        ESR["MaatLib.Labor.ESocial.Rules<br/>uma classe por REGRA_*"]
        Inss["MaatLib.Labor.Inss<br/>NIS, progressiva, patronal,<br/>FPAS, terceiros, retenção"]
        Fgts["MaatLib.Labor.Fgts<br/>depósito, multa, vencimento,<br/>incidência"]
        Mte["MaatLib.Labor.Mte<br/>CBO, jornada, AFD, AEJ,<br/>NR-1, NR-7, cotas, férias, 13º"]
        Tab["LaborTables<br/>9 CSV embutidos"]
        Ext --> ES & Inss & Fgts & Mte
        ES --> ESR
        ES & Inss & Mte --> Tab
    end
    Labor --> Identity["Maat.Identity<br/>CPF, CNPJ, BusinessCalendar"]
    Labor --> Rules["Maat.Rules"]
    Labor --> Core["Maat.Core<br/>Result, XmlSchemaValidator,<br/>VersionedTable, IClock"]
    ERP["ERP"] -- "implementa as portas<br/>IXmlSignatureVerifier,<br/>IQualificationQuery" --> Labor
```

- **Um namespace por área** (`ESocial`, `Inss`, `Fgts`, `Mte`), com os objetos de valor, as tabelas e os cálculos daquela área. As extensões fluentes ficam no namespace `MaatLib`, para que um único `using MaatLib;` traga todas as regras, e os códigos de erro em `MaatLib.Labor`.
- **Uma classe por regra oficial do eSocial.** Cada `REGRA_*` do manual de orientação é uma classe em `MaatLib.Labor.ESocial.Rules`, com o nome oficial no código de erro. `ESocialEventSequence` recebe a lista de `IESocialEventRule`, então uma regra nova ou própria do ERP entra sem alterar as existentes.
- **XSD sem disco nem rede.** `ESocialSchemaValidator` reaproveita o `IXmlSchemaValidator` do Núcleo, com os 52 XSD embutidos e resolvidos internamente.
- **Sem E/S nem certificado.** A assinatura XMLDSig e a qualificação cadastral são portas que o ERP implementa.

Para criar uma regra nova, siga o roteiro de [docs/architecture.md](../../docs/architecture.md#8-roteiro-para-criar-um-módulo): o código vai na classe `*ErrorCodes` da área, a mensagem em `Resources/LaborMessages.resx`, a regra em uma classe `internal sealed` e as duas sobrecargas na classe de extensão da área. Uma regra oficial do eSocial nova deriva de `OfficialESocialRule`, como as 13 existentes, e entra em `ESocialEventSequence.DefaultRules`.

## 13. Perguntas frequentes

**Preciso instalar o `Maat.Identity` e o `Maat.Rules` separadamente?**
Não. O pacote `Maat.Labor` já depende deles e do `Maat.Core`, e o `using MaatLib;` traz as regras de todos.

**A biblioteca assina ou transmite os eventos do eSocial?**
Não. Ela valida o XML pelo XSD, confere a assinatura pela porta `IXmlSignatureVerifier` (que você implementa com o seu certificado A1 ou A3) e verifica a ordem dos eventos. A assinatura e o envio ficam com o ERP.

**Posso validar só algumas das regras oficiais de ordem dos eventos?**
Sim. Passe a lista que quiser para `ESocialEventSequence`, partindo de `ESocialEventSequence.DefaultRules(clock)`, e acrescente as suas regras implementando `IESocialEventRule`.

**Por que a Tabela 03 (natureza das rubricas) e a Tabela 24 (agentes nocivos) não estão completas?**
Elas são conferidas pelo formato e pelo grupo. Se o seu ERP precisa da lista fechada, acrescente uma regra própria ou entregue a tabela pelo `ITableProvider`.

**O salário mínimo, o piso estadual ou a tabela do INSS mudaram. Preciso esperar uma nova versão?**
Não. Essas tabelas têm vigência e podem ser entregues pelo seu provedor com `new FallbackTableProvider(seuProvedor, LaborTables.EmbeddedProvider)`.

**Onde ficam as retenções de IRRF e CSRF e o Simples Nacional?**
No [Maat.Tax](../Maat.Tax/README.md). O `Maat.Labor` cobre a retenção de 11% do INSS sobre serviços.
