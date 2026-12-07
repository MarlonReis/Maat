# Maat.Tax

Fiscal e tributário da Maat: as validações e os cálculos que um ERP brasileiro faz antes de emitir uma NF-e, escriturar uma apuração ou aceitar um fornecedor. O módulo cobre a Inscrição Estadual das 27 UFs, CFOP, CST e CSOSN, NCM e TIPI (com Ex-TIPI), CEST, enquadramento do IPI, natureza da receita do PIS/COFINS, DARF, retenções federais e IRRF, alíquotas do ICMS (interna, interestadual, DIFAL, FCP e ST), Simples Nacional (faixas, Fator R, limites e prazos), PGFN (dívida ativa, certidão e parcelamento) e a reforma tributária (CST e `cClassTrib` do IBS e da CBS, alíquotas da transição e Imposto Seletivo). Ele estende a API fluente do [Maat.Core](../../README.md) (`Maat.For(this).Field(...)`) e se apoia no [Maat.Rules](../Maat.Rules/README.md) e no [Maat.Identity](../Maat.Identity/README.md).

- Alvos: `netstandard2.0` e `net8.0`, compilado em C# 8.
- Zero dependências: só a BCL e os módulos `Maat.Core`, `Maat.Rules` e `Maat.Identity`.
- 100% de cobertura de linha, branch e método e 100% de mutantes mortos (Stryker.NET, nível `Complete`).
- 47 regras fluentes (150 sobrecargas, contando as duas formas de mensagem, os campos anuláveis e as variantes com relógio) e 65 códigos de erro estáveis `MAAT.<AREA>.<MOTIVO>`.
- Uma classe de estratégia por UF para a Inscrição Estadual, trocável por UF pelo ERP.
- 22 tabelas oficiais embutidas no assembly, com vigência quando o valor muda no tempo, trocáveis por `ITableProvider`.
- Consultas externas (cadastro de contribuintes da SEFAZ, certidão RFB/PGFN e dívida ativa) são portas assíncronas: interfaces que o seu sistema implementa, sem HTTP dentro da biblioteca.

## Sumário

1. [Instalação](#1-instalação)
2. [Primeiro uso](#2-primeiro-uso)
3. [Conceitos](#3-conceitos)
4. [Catálogo de regras](#4-catálogo-de-regras)
5. [Objetos de valor e cálculos](#5-objetos-de-valor-e-cálculos)
6. [Tabelas embutidas e vigência](#6-tabelas-embutidas-e-vigência)
7. [Personalização](#7-personalização)
8. [Códigos de erro](#8-códigos-de-erro)
9. [Qualidade e build](#9-qualidade-e-build)
10. [Normas e fontes](#10-normas-e-fontes)
11. [Arquitetura](#11-arquitetura)
12. [Perguntas frequentes](#12-perguntas-frequentes)

## 1. Instalação

```bash
dotnet add package Maat.Tax
```

Dentro deste repositório, use a referência de projeto:

```xml
<ProjectReference Include="..\..\src\Maat.Tax\Maat.Tax.csproj" />
```

Um único `using MaatLib;` traz `Maat.For` e todas as regras fluentes, porque as classes de extensão (`SefazRules`, `ConfazRules`, `ReceitaFederalTaxRules`, `SimplesNacionalRules`, `PgfnRules` e `TaxReformRules`) ficam no namespace `MaatLib`. Os tipos ficam em namespaces por área:

| Namespace | Tipos |
|---|---|
| `MaatLib.Tax` | `TaxTables`, `TaxCode<TSelf>`, `OperationDirection` e todos os códigos de erro (`StateRegistrationErrorCodes`, `CfopErrorCodes`...) |
| `MaatLib.Tax.Sefaz` | `StateRegistration`, `StateRegistrationValidator`, `StateRegistrationValidators`, `IStateRegistrationValidator`, `TaxpayerIndicator`, `IcmsOrigin`, `TaxRegimeCode`, `IcmsCst`, `Csosn`, `IcmsRates`, `InternalIcmsRate`, `Difal`, `DifalBase`, `SubstitutionTax`, `TaxBenefitCode`, `ITaxpayerRegistryQuery` |
| `MaatLib.Tax.Sefaz.StateRegistrations` | `StateRegistrationAc` a `StateRegistrationTo`, uma classe por UF |
| `MaatLib.Tax.Confaz` | `Cfop`, `OperationScope`, `Cest`, `ImportContentSheet` (FCI), `IcmsAdjustmentCode`, `Agreement` |
| `MaatLib.Tax.ReceitaFederal` | `Ncm`, `ExTipi`, `IpiCst`, `IpiLegalFramework`, `PisCofinsCst`, `NatureOfRevenue`, `DarfRevenueCode`, `FederalWithholding`, `IncomeTaxCalculator`, `TaxRegime` |
| `MaatLib.Tax.SimplesNacional` | `SimplesNacionalAnnex`, `SimplesNacionalCalculator`, `SimplesNacionalLimits`, `SimplesNacionalBracket`, `SimplesNacionalActivity` |
| `MaatLib.Tax.Pgfn` | `DebtInscriptionNumber`, `TaxClearanceCertificate`, `Installments`, `ITaxClearanceQuery`, `IEnrolledDebtQuery` |
| `MaatLib.Tax.TaxReform` | `IbsCbsCst`, `ClassTrib`, `TaxReformRates`, `IbsCbsRates`, `TaxReformTribute`, `IbsCbsGroup`, `GroupRequirement` |

## 2. Primeiro uso

Um item de NF-e com as regras do emitente, do produto e da reforma tributária:

```csharp
using MaatLib;
using MaatLib.Tax.Sefaz;
using MaatLib.Tax.TaxReform;

public sealed class NfeItem
{
    public string EmitterState { get; set; } = "SP";
    public string RecipientState { get; set; } = "BA";
    public string? RecipientIe { get; set; }
    public TaxpayerIndicator Indicator { get; set; }
    public TaxRegimeCode Crt { get; set; }
    public string? Cfop { get; set; }
    public string? Ncm { get; set; }
    public string? Cest { get; set; }
    public string? IcmsCode { get; set; }
    public IcmsOrigin Origin { get; set; }
    public decimal InterstateRate { get; set; }
    public string? Fci { get; set; }
    public string? IbsCbsCst { get; set; }
    public string? ClassTrib { get; set; }
    public decimal CbsRate { get; set; }
    public DateTime IssueDate { get; set; }

    public Result<NfeItem> Validate() =>
        Maat.For(this)
            .Field(x => x.RecipientIe).StateRegistrationOrExempt(x => x.RecipientState)
            .Field(x => x.Indicator).MatchesStateRegistration(x => x.RecipientIe)
            .Field(x => x.Cfop).Required().Cfop().CompatibleWithDestination(x => x.EmitterState, x => x.RecipientState)
            .Field(x => x.Ncm).Required().Ncm()
            .Field(x => x.Cest).Cest().MatchesNcm(x => x.Ncm)
            .Field(x => x.IcmsCode).Required().MatchesTaxRegime(x => x.Crt)
            .Field(x => x.InterstateRate).InterstateIcmsRate(x => x.EmitterState, x => x.RecipientState, x => x.Origin)
            .Field(x => x.Fci).ImportContentSheet().RequiredForOrigin(x => x.Origin)
            .Field(x => x.IbsCbsCst).IbsCbsCst()
            .Field(x => x.ClassTrib).ClassTrib().MatchesCst(x => x.IbsCbsCst).AllowedInDocument(55)
            .Field(x => x.CbsRate).LegalRate(TaxReformTribute.Cbs, x => x.IssueDate)
            .Validate();
}
```

O resultado é um `Result<T>`: sucesso com o próprio objeto, ou falha com a lista de `Error` (código, mensagem em pt-BR e caminho do campo):

```csharp
var result = item.Validate();
result.Match(
    ok => Emitir(ok),
    errors => Rejeitar(errors.Select(e => $"{e.Field}: [{e.Code}] {e.Message}")));
// Cfop: [MAAT.CFOP.DESTINATION] O campo Cfop deve ser um CFOP compatível com o destino da operação (interestadual).
```

## 3. Conceitos

- **Nulo é válido.** Toda regra deste módulo aceita o campo nulo; combine com `Required()` do Núcleo para exigir o campo. As regras que comparam com outro campo (`StateRegistration(x => x.Uf)`, `MatchesNcm(x => x.Ncm)`...) também aceitam quando o outro campo é nulo, porque a falta dele é assunto da regra daquele campo.
- **Duas sobrecargas por regra.** Uma recebe a mensagem como texto opcional com marcadores (`{field}`, `{compare}`) e um código opcional; a outra recebe uma função que monta a mensagem a partir do objeto validado. Os campos de tipo de valor (`decimal`, `int`, enums, `DateTime`) têm também a variante anulável.
- **Regras que dependem de hoje** (`ValidCertificate`, `WithinSimplesNacionalLimit`, `AdmitsRevenue`, `MatchesFactorR`, `RegularTaxStatus`) têm uma variante com `IClock`, para teste e para reprocessar uma data passada. Sem relógio, usam `SystemClock.Instance`.
- **Objetos de valor** (`Cfop`, `Ncm`, `IcmsCst`, `ClassTrib`...) são imutáveis, comparam por valor e têm `Create(texto)` (que devolve `Result<T>` com o motivo da falha) e `IsValid(texto)`. `Create` aceita o texto com máscara e espaços.
- **Cálculos** devolvem `Result<decimal>` com arredondamento `MidpointRounding.AwayFromZero` em 2 casas (alíquotas efetivas e Fator R em 4 casas). Valores negativos ou fora do intervalo viram falha com código, nunca exceção.
- **Portas assíncronas.** A biblioteca não faz HTTP: `ITaxpayerRegistryQuery`, `ITaxClearanceQuery` e `IEnrolledDebtQuery` são implementadas pelo ERP (webservice da SEFAZ, API da PGFN, cache local). As regras que as usam rodam só em `ValidateAsync`, recebem o `CancellationToken` e não capturam o contexto de sincronização.

## 4. Catálogo de regras

### SEFAZ (`SefazRules`)

| Regra | Campo | O que confere | Código |
|---|---|---|---|
| `StateRegistration(x => x.Uf[, validators])` | `string?` | IE válida para a UF do outro campo (tamanho, prefixo e dígitos) | `MAAT.IE.INVALID` |
| `StateRegistrationOrExempt(x => x.Uf)` | `string?` | IE válida ou o literal `ISENTO` | `MAAT.IE.INVALID` |
| `MatchesStateRegistration(x => x.Ie)` | `TaxpayerIndicator` | `indIEDest`: 1 exige IE, 2 não a informa, 9 aceita tudo | `MAAT.IE.INDICATOR` |
| `IcmsCst()` | `string?` | código da Tabela B | `MAAT.CST.ICMS` |
| `Csosn()` | `string?` | CSOSN existente | `MAAT.CSOSN.INVALID` |
| `IcmsOrigin()` | `int` | origem de 0 a 8 (Tabela A) | `MAAT.CST.ORIGIN` |
| `MatchesTaxRegime(x => x.Crt)` | `string?` | CSOSN para CRT 1 e 4; CST para CRT 2 e 3 | `MAAT.CST.REGIME` |
| `InterstateIcmsRate(origem, destino, origemDaMercadoria)` | `decimal` | 4%, 7% ou 12% da Resolução do Senado | `MAAT.ICMS.INTERSTATE_RATE` |
| `TaxBenefitCode(x => x.Uf)` | `string?` | `cBenef` com prefixo da UF | `MAAT.ICMS.BENEFIT_CODE` |
| `EnabledTaxpayer(query, x => x.Uf)` | `string?` | IE habilitada no cadastro da SEFAZ (assíncrona) | `MAAT.IE.NOT_ENABLED` |

### CONFAZ (`ConfazRules`)

| Regra | Campo | O que confere | Código |
|---|---|---|---|
| `Cfop()` | `string?` | CFOP existente | `MAAT.CFOP.INVALID` |
| `CompatibleWithDestination(origem, destino)` ou `(x => x.IdDest)` | `string?` | primeiro dígito do CFOP coerente com operação interna, interestadual ou exterior (`EX`) | `MAAT.CFOP.DESTINATION` |
| `Cest()` | `string?` | CEST do Convênio ICMS 142/2018 | `MAAT.CEST.INVALID` |
| `MatchesNcm(x => x.Ncm)` | `string?` | CEST vinculado à NCM do item | `MAAT.CEST.NCM_MISMATCH` |
| `ImportContentSheet()` | `string?` | número da FCI no formato GUID em maiúsculas | `MAAT.ICMS.FCI` |
| `RequiredForOrigin(x => x.Origem)` | `string?` | FCI obrigatória nas origens 3, 5 e 8 | `MAAT.ICMS.FCI_REQUIRED` |
| `IcmsAdjustmentCode(x => x.Uf)` | `string?` | código de ajuste da apuração (Tabela 5.1.1 da EFD) da UF | `MAAT.ICMS.ADJUSTMENT_CODE` |

### Receita Federal (`ReceitaFederalTaxRules`)

| Regra | Campo | O que confere | Código |
|---|---|---|---|
| `Ncm()` | `string?` | NCM de 8 dígitos existente na TIPI | `MAAT.NCM.INVALID` |
| `ExTipi(x => x.Ncm)` | `string?` | Ex-TIPI existente para a NCM | `MAAT.NCM.EX_TIPI` |
| `IpiCst()` | `string?` | CST do IPI | `MAAT.CST.IPI` |
| `IpiLegalFramework()` | `string?` | `cEnq` existente | `MAAT.CST.IPI_FRAMEWORK` |
| `MatchesIpiCst(x => x.CstIpi)` | `string?` | `cEnq` compatível com o CST (imunidade 04/54, suspensão 05/55, isenção 02/52) | `MAAT.CST.IPI_FRAMEWORK_MISMATCH` |
| `PisCofinsCst()` | `string?` | CST do PIS/COFINS | `MAAT.CST.PIS_COFINS` |
| `NatureOfRevenue(x => x.CstPis)` | `string?` | natureza da receita nas tabelas 4.3.10 a 4.3.17 exigidas pelo CST | `MAAT.CST.NATURE_OF_REVENUE` |
| `DarfRevenueCode()` | `string?` | código de receita do DARF | `MAAT.RFB.DARF_CODE` |
| `DarfPayable()` | `decimal` | total de pelo menos R$ 10,00 | `MAAT.RFB.DARF_MINIMUM` |
| `AdmitsRevenue(x => x.ReceitaAnual[, clock])` | `TaxRegime` | lucro presumido até R$ 78 milhões; Simples até o limite vigente | `MAAT.RFB.REGIME` |

### Simples Nacional (`SimplesNacionalRules`)

| Regra | Campo | O que confere | Código |
|---|---|---|---|
| `WithinSimplesNacionalLimit([clock])` | `decimal` | receita bruta até R$ 4,8 milhões | `MAAT.SIMPLES.LIMIT` |
| `WithinStateSublimit([clock])` | `decimal` | receita bruta até R$ 3,6 milhões | `MAAT.SIMPLES.SUBLIMIT` |
| `WithinMeiLimit([clock])` | `decimal` | receita bruta até R$ 81 mil | `MAAT.SIMPLES.MEI_LIMIT` |
| `AllowedInSimplesNacional()` | `string?` | CNAE que não é impeditivo (os ambíguos passam) | `MAAT.SIMPLES.IMPEDING_ACTIVITY` |
| `AllowsIcmsCredit(x => x.Csosn)` | `decimal` | crédito de ICMS só com CSOSN 101, 201 ou 900 | `MAAT.CSOSN.CREDIT` |
| `MatchesFactorR(folha, rbt12[, clock])` | `SimplesNacionalAnnex` | anexo III com Fator R de pelo menos 28%, V abaixo | `MAAT.SIMPLES.FACTOR_R` |
| `OnOrBeforePgdasDeadline(x => x.Periodo)` | `DateTime` | entrega até o dia 20 do mês seguinte (próximo dia útil) | `MAAT.SIMPLES.DEADLINE` |

### PGFN (`PgfnRules`)

| Regra | Campo | O que confere | Código |
|---|---|---|---|
| `DebtInscriptionNumber()` | `string?` | inscrição em dívida ativa (`80 N AA SSSSSS-CC`) | `MAAT.PGFN.INSCRIPTION` |
| `ValidCertificate([clock])` | `TaxClearanceCertificate?` | CND ou CPEN dentro da validade | `MAAT.PGFN.CERTIFICATE` |
| `RegularTaxStatus(query[, clock])` | `string?` | CNPJ ou CPF com certidão válida (assíncrona) | `MAAT.PGFN.CERTIFICATE` |
| `NoEnrolledDebts(query)` | `string?` | sem dívida ativa nem protesto (assíncrona) | `MAAT.PGFN.DEBTS` |

### Reforma tributária (`TaxReformRules`)

| Regra | Campo | O que confere | Código |
|---|---|---|---|
| `IbsCbsCst()` | `string?` | CST do IBS e da CBS | `MAAT.IBSCBS.CST` |
| `ClassTrib()` | `string?` | `cClassTrib` existente | `MAAT.IBSCBS.CLASS_TRIB` |
| `MatchesCst(x => x.Cst)` | `string?` | `cClassTrib` começa pelo CST | `MAAT.IBSCBS.CLASS_TRIB_MISMATCH` |
| `AllowedInDocument(modelo)` | `string?` | `cClassTrib` aceito no modelo (55, 65, 57, 91...) | `MAAT.IBSCBS.DOCUMENT` |
| `LegalRate(tributo, x => x.Data)` | `decimal` | alíquota fixada em lei para a data (2026: CBS 0,9%, IBS 0,1%) | `MAAT.IBSCBS.RATE` |
| `MatchesClassTribReduction(x => x.ClassTrib, tributo)` | `decimal` | percentual de redução da classificação | `MAAT.IBSCBS.REDUCTION` |
| `MatchesComputedAmount(base, aliquota, reducao)` | `decimal` | valor igual a base × alíquota × (1 − redução) | `MAAT.IBSCBS.AMOUNT` |
| `GroupRequiredByCst(x => x.Cst, grupo)` | qualquer | grupo `gRed`, `gDif`, `gIBSCBSMono` ou `gTransfCred` presente quando obrigatório e ausente quando vedado | `MAAT.IBSCBS.GROUP` |
| `RequiredForSelectiveTax(x => x.Ncm, x => x.Data)` | qualquer | grupo do Imposto Seletivo presente para NCM sujeita ao IS | `MAAT.IBSCBS.SELECTIVE_TAX` |

## 5. Objetos de valor e cálculos

```csharp
// Inscrição Estadual: uma estratégia por UF
StateRegistration ie = StateRegistration.Create("110.042.490.114", "SP").Value;
ie.Format();                                   // "110.042.490.114"
StateRegistration.Create("P-01100424.3/002", "SP"); // produtor rural de SP
StateRegistration.IsExempt("isento");          // true

// Códigos com tabela oficial
Cfop cfop = Cfop.Create("6.102").Value;        // Direction = Exit, Scope = Interstate
Ncm ncm = Ncm.Create("8471.30.12").Value;      // IpiRate = 15 (nulo quando NT)
Cest.Create("01.001.00").Value.MatchesNcm("38151210"); // true
ClassTrib.Create("011001").Value.ReductionFor(TaxReformTribute.Cbs); // 60

// ICMS
IcmsRates.Interstate("SP", "BA", IcmsOrigin.National);              // 7
new IcmsRates().Internal("AL", new DateTime(2026, 5, 1)).Value.Rate; // 20,5
Difal.Compute(1000m, 12m, 18m, DifalBase.DoubleBase);               // 73,17
SubstitutionTax.AdjustedMva(40m, 12m, 18m);                         // 50,24

// IRRF com a redução da Lei 15.270/2025
new IncomeTaxCalculator().Monthly(5000m, 607.20m, new DateTime(2026, 1, 5)).Value.Tax; // 0

// Simples Nacional
var simples = new SimplesNacionalCalculator();
simples.EffectiveRate(SimplesNacionalAnnex.III, 500000m, new DateTime(2026, 11, 1)); // 9,972
simples.AnnexByFactorR(280000m, 1000000m, new DateTime(2026, 11, 1));               // III
simples.PgdasDeadline(new DateTime(2026, 11, 1));                                    // 21/12/2026

// PGFN
Installments.Ordinary(12000m, 60, DebtorProfile.Individual); // 200,00
Installments.SettlementMaximum(DebtorProfile.Company, socialSecurity: false); // 120

// Reforma tributária
TaxReformRates.Compute(1000m, 0.9m, 60m);                         // 3,60
new TaxReformRates().TransitionRate(18m, new DateTime(2030, 1, 1)); // 14,4 (fator 0,8 do ICMS)
```

## 6. Tabelas embutidas e vigência

As tabelas ficam em `Resources/Tables/*.csv` (separador `;`, cabeçalho de metadados com `#`, aspas para textos com `;`), lidas sob demanda e guardadas em memória por `TaxTables`. As que mudam no tempo têm as colunas `inicio` e `fim` e são consultadas por data (`VersionedTable` do Núcleo).

| Tabela | Conteúdo | Vigência |
|---|---|---|
| `ncm` | 10.932 NCM com a alíquota da TIPI (`NT` = não tributado) | atual |
| `tipi-ex` | 610 Ex-TIPI | atual |
| `cest` | 1.043 CEST com as NCM vinculadas | atual |
| `cfop` | 619 CFOP | atual |
| `cst-icms`, `csosn` | Tabela B e CSOSN (com crédito em 101, 201 e 900) | atual |
| `cst-ipi`, `ipi-enquadramento` | CST do IPI e 129 `cEnq` com o grupo e os CST compatíveis | atual |
| `cst-pis-cofins`, `natureza-receita` | CST e as tabelas 4.3.10 a 4.3.17 | por código |
| `darf` | códigos de receita mais comuns, com a periodicidade | atual |
| `irrf-tabela`, `irrf-reducao` | tabela progressiva (fev/2024 e maio/2025) e redução de 2026 | por data |
| `icms-interna` | alíquota modal e FCP por UF em 2026 | por data |
| `convenios` | adesões de UF a convênios e protocolos (vazia: preencha com `ITableProvider`) | por data |
| `simples-anexos`, `simples-limites`, `simples-cnae` | Anexos I a V, limites e CNAE impeditivos ou ambíguos | por data |
| `ibscbs-cst`, `ibscbs-classtrib` | CST e `cClassTrib` com reduções e modelos de documento | por código |
| `ibscbs-aliquotas`, `transicao-icms-iss`, `is-ncm` | alíquotas de teste de 2026 a 2028, fator do ICMS e do ISS de 2029 a 2033 e NCM do Imposto Seletivo | por data |

Data de referência dos dados: 03/12/2026. Para atualizar uma tabela sem nova versão da biblioteca, entregue o CSV pelo seu provedor:

```csharp
var provider = new FallbackTableProvider(new MeuProvedorDeBanco(), TaxTables.EmbeddedProvider);
var tables = new TaxTables(provider);
Ncm.Create("84713012", tables);
new IcmsRates(tables).Internal("SP", DateTime.Today);
```

## 7. Personalização

**Uma UF com regra própria.** Cada UF é uma classe derivada de `StateRegistrationValidator` (tamanhos, prefixos, máscara e dígitos). Para trocar a regra de uma UF, registre a sua estratégia; a última registrada vence:

```csharp
public sealed class MinhaRegraSp : StateRegistrationValidator
{
    public MinhaRegraSp() : base("SP", new[] { 12 }) { }
    protected override bool HasValidCheckDigits(string value) => /* ... */ true;
    protected override string MaskFor(string value) => "000.000.000.000";
}

var validators = StateRegistrationValidators.Default.With(new MinhaRegraSp());
StateRegistration.Create("110042490114", "SP", validators);
Maat.For(cliente).Field(x => x.Ie).StateRegistration(x => x.Uf, validators).Validate();
```

**Mensagens e códigos.** Toda regra aceita mensagem e código próprios:

```csharp
.Field(x => x.Cfop).Cfop("CFOP {field} inválido", "ERP.CFOP")
.Field(x => x.Ncm).Ncm(x => $"NCM do item {x.Item} não existe na TIPI")
```

As mensagens padrão ficam em `Resources/TaxMessages.resx` (pt-BR, cultura neutra do assembly). Um satélite `TaxMessages.en.resx` no seu projeto traduz todas de uma vez.

**Portas.** Implemente as consultas externas uma vez e passe a instância para as regras:

```csharp
public sealed class SefazCadastro : ITaxpayerRegistryQuery
{
    public async Task<Result<TaxpayerSituation>> QueryAsync(StateRegistration ie, CancellationToken token = default)
    {
        var situacao = await consultaCadastroSefaz.ConsultarAsync(ie.State, ie.Value, token);
        return Result.Success(situacao.Habilitada ? TaxpayerSituation.Enabled : TaxpayerSituation.NotEnabled);
    }
}

var result = await Maat.For(cliente).Field(x => x.Ie).EnabledTaxpayer(new SefazCadastro(), x => x.Uf).ValidateAsync(token);
```

Uma falha da porta (`Result.Failure`) é tratada como não habilitado: a regra prefere recusar a aceitar sem confirmação.

## 8. Códigos de erro

Os códigos são constantes estáveis: troque a mensagem à vontade, mas trate o erro pelo código.

| Código | Constante | Significado |
|---|---|---|
| `MAAT.CEST.INVALID` | `CestErrorCodes.Invalid` | CEST inválido na regra fluente `Cest()`. |
| `MAAT.CEST.FORMAT` | `CestErrorCodes.Format` | CEST sem 7 dígitos. |
| `MAAT.CEST.NOT_FOUND` | `CestErrorCodes.NotFound` | CEST inexistente no Convênio ICMS 142/2018. |
| `MAAT.CEST.NCM_MISMATCH` | `CestErrorCodes.NcmMismatch` | CEST não vinculado à NCM do item. |
| `MAAT.CFOP.INVALID` | `CfopErrorCodes.Invalid` | CFOP inválido na regra fluente `Cfop()`. |
| `MAAT.CFOP.FORMAT` | `CfopErrorCodes.Format` | CFOP sem 4 dígitos. |
| `MAAT.CFOP.NOT_FOUND` | `CfopErrorCodes.NotFound` | CFOP inexistente na tabela do Ajuste SINIEF 07/2001. |
| `MAAT.CFOP.DESTINATION` | `CfopErrorCodes.Destination` | CFOP incompatível com o destino da operação (interna, interestadual ou exterior). |
| `MAAT.CSOSN.INVALID` | `CsosnErrorCodes.Invalid` | CSOSN inexistente. |
| `MAAT.CSOSN.CREDIT` | `CsosnErrorCodes.Credit` | Crédito de ICMS informado com CSOSN que não o permite (art. 23 da LC 123/2006). |
| `MAAT.CST.ICMS` | `CstErrorCodes.Icms` | Código de tributação do ICMS inexistente (Tabela B). |
| `MAAT.CST.ORIGIN` | `CstErrorCodes.Origin` | Origem da mercadoria fora de 0 a 8 (Tabela A). |
| `MAAT.CST.REGIME` | `CstErrorCodes.Regime` | CST ou CSOSN incompatível com o CRT do emitente. |
| `MAAT.CST.IPI` | `CstErrorCodes.Ipi` | CST do IPI inexistente. |
| `MAAT.CST.IPI_FRAMEWORK` | `CstErrorCodes.IpiLegalFramework` | Código de enquadramento legal do IPI (`cEnq`) inexistente. |
| `MAAT.CST.IPI_FRAMEWORK_MISMATCH` | `CstErrorCodes.IpiFrameworkMismatch` | Enquadramento legal do IPI incompatível com o CST do IPI. |
| `MAAT.CST.PIS_COFINS` | `CstErrorCodes.PisCofins` | CST do PIS/COFINS inexistente. |
| `MAAT.CST.NATURE_OF_REVENUE` | `CstErrorCodes.NatureOfRevenue` | Natureza da receita inexistente nas tabelas exigidas pelo CST do PIS/COFINS. |
| `MAAT.IBSCBS.CST` | `IbsCbsErrorCodes.Cst` | CST do IBS e da CBS inexistente. |
| `MAAT.IBSCBS.CLASS_TRIB` | `IbsCbsErrorCodes.ClassTrib` | Código de classificação tributária (`cClassTrib`) inexistente. |
| `MAAT.IBSCBS.CLASS_TRIB_MISMATCH` | `IbsCbsErrorCodes.ClassTribMismatch` | `cClassTrib` que não começa pelo CST informado. |
| `MAAT.IBSCBS.DOCUMENT` | `IbsCbsErrorCodes.Document` | `cClassTrib` não aceito no modelo de documento. |
| `MAAT.IBSCBS.RATE` | `IbsCbsErrorCodes.Rate` | Alíquota diferente da fixada em lei para a data, ou sem alíquota fixada em lei. |
| `MAAT.IBSCBS.REDUCTION` | `IbsCbsErrorCodes.Reduction` | Percentual de redução diferente do previsto para o `cClassTrib`. |
| `MAAT.IBSCBS.AMOUNT` | `IbsCbsErrorCodes.Amount` | Valor fora do intervalo em um cálculo, ou diferente do calculado. |
| `MAAT.IBSCBS.GROUP` | `IbsCbsErrorCodes.Group` | Grupo do leiaute informado ou ausente em desacordo com o CST. |
| `MAAT.IBSCBS.SELECTIVE_TAX` | `IbsCbsErrorCodes.SelectiveTax` | Grupo do Imposto Seletivo ausente para NCM sujeita ao IS. |
| `MAAT.ICMS.INTERNAL_RATE` | `IcmsErrorCodes.InternalRate` | Não há alíquota interna vigente para a UF na data. |
| `MAAT.ICMS.INTERSTATE_RATE` | `IcmsErrorCodes.InterstateRate` | Alíquota interestadual diferente da devida, ou operação sem UFs distintas e válidas. |
| `MAAT.ICMS.AMOUNT` | `IcmsErrorCodes.Amount` | Valor ou alíquota fora do intervalo em um cálculo de DIFAL, FCP ou ST. |
| `MAAT.ICMS.BENEFIT_CODE` | `IcmsErrorCodes.BenefitCode` | Código de benefício fiscal (`cBenef`) malformado ou de outra UF. |
| `MAAT.ICMS.ADJUSTMENT_CODE` | `IcmsErrorCodes.AdjustmentCode` | Código de ajuste da apuração do ICMS malformado ou de outra UF. |
| `MAAT.ICMS.FCI` | `IcmsErrorCodes.ImportContentSheet` | Número da FCI malformado. |
| `MAAT.ICMS.FCI_REQUIRED` | `IcmsErrorCodes.ImportContentSheetRequired` | FCI ausente para mercadoria de origem 3, 5 ou 8. |
| `MAAT.ICMS.AGREEMENT` | `IcmsErrorCodes.Agreement` | UF sem adesão vigente ao convênio, protocolo ou ajuste. |
| `MAAT.NCM.INVALID` | `NcmErrorCodes.Invalid` | NCM inválida na regra fluente `Ncm()`. |
| `MAAT.NCM.FORMAT` | `NcmErrorCodes.Format` | NCM sem 8 dígitos. |
| `MAAT.NCM.NOT_FOUND` | `NcmErrorCodes.NotFound` | NCM inexistente na TIPI. |
| `MAAT.NCM.EX_TIPI` | `NcmErrorCodes.ExTipi` | Ex-TIPI inexistente para a NCM. |
| `MAAT.PGFN.INSCRIPTION` | `PgfnErrorCodes.Inscription` | Número de inscrição em dívida ativa malformado. |
| `MAAT.PGFN.CERTIFICATE` | `PgfnErrorCodes.Certificate` | Certidão RFB/PGFN positiva, vencida ou inválida. |
| `MAAT.PGFN.DEBTS` | `PgfnErrorCodes.Debts` | Há débitos inscritos em dívida ativa ou protesto. |
| `MAAT.PGFN.INSTALLMENTS` | `PgfnErrorCodes.Installments` | Número de parcelas fora do permitido. |
| `MAAT.PGFN.MINIMUM_INSTALLMENT` | `PgfnErrorCodes.MinimumInstallment` | Parcela abaixo do valor mínimo. |
| `MAAT.PGFN.AMOUNT` | `PgfnErrorCodes.Amount` | Valor fora do intervalo em um cálculo de parcelamento ou de juros. |
| `MAAT.RFB.DARF_CODE` | `ReceitaFederalErrorCodes.DarfCode` | Código de receita do DARF inexistente. |
| `MAAT.RFB.DARF_MINIMUM` | `ReceitaFederalErrorCodes.DarfMinimum` | DARF abaixo de R$ 10,00. |
| `MAAT.RFB.AMOUNT` | `ReceitaFederalErrorCodes.Amount` | Valor ou alíquota fora do intervalo em um cálculo de retenção ou de IRRF. |
| `MAAT.RFB.INCOME_TAX_TABLE` | `ReceitaFederalErrorCodes.IncomeTaxTable` | Não há tabela do IRRF vigente na data. |
| `MAAT.RFB.REGIME` | `ReceitaFederalErrorCodes.Regime` | Regime de apuração que não admite a receita bruta informada. |
| `MAAT.SIMPLES.LIMIT` | `SimplesNacionalErrorCodes.Limit` | Receita bruta acima do limite do Simples Nacional. |
| `MAAT.SIMPLES.SUBLIMIT` | `SimplesNacionalErrorCodes.Sublimit` | Receita bruta acima do sublimite estadual e municipal. |
| `MAAT.SIMPLES.MEI_LIMIT` | `SimplesNacionalErrorCodes.MeiLimit` | Receita bruta acima do limite do MEI. |
| `MAAT.SIMPLES.REVENUE` | `SimplesNacionalErrorCodes.Revenue` | Receita ou folha negativa (ou RBT12 zero no Fator R) em um cálculo do Simples Nacional. |
| `MAAT.SIMPLES.TABLE` | `SimplesNacionalErrorCodes.Table` | Não há tabela do Simples Nacional vigente na data. |
| `MAAT.SIMPLES.IMPEDING_ACTIVITY` | `SimplesNacionalErrorCodes.ImpedingActivity` | Atividade (CNAE) impeditiva ao Simples Nacional. |
| `MAAT.SIMPLES.FACTOR_R` | `SimplesNacionalErrorCodes.FactorR` | Anexo III ou V incompatível com o Fator R. |
| `MAAT.SIMPLES.DEADLINE` | `SimplesNacionalErrorCodes.Deadline` | Entrega do PGDAS-D depois do prazo. |
| `MAAT.IE.INVALID` | `StateRegistrationErrorCodes.Invalid` | Inscrição Estadual inválida para a UF na regra fluente `StateRegistration()`. |
| `MAAT.IE.FORMAT` | `StateRegistrationErrorCodes.Format` | Inscrição Estadual com tamanho ou caracteres fora do leiaute da UF. |
| `MAAT.IE.PREFIX` | `StateRegistrationErrorCodes.Prefix` | Inscrição Estadual sem um prefixo aceito pela UF. |
| `MAAT.IE.CHECK_DIGIT` | `StateRegistrationErrorCodes.CheckDigit` | Dígitos verificadores da Inscrição Estadual não conferem. |
| `MAAT.IE.STATE` | `StateRegistrationErrorCodes.State` | UF sem estratégia de Inscrição Estadual registrada. |
| `MAAT.IE.INDICATOR` | `StateRegistrationErrorCodes.Indicator` | Indicador da IE do destinatário (`indIEDest`) incompatível com a inscrição informada. |
| `MAAT.IE.NOT_ENABLED` | `StateRegistrationErrorCodes.NotEnabled` | Inscrição Estadual não habilitada no cadastro da SEFAZ. |

## 9. Qualidade e build

```bash
dotnet build Maat.sln -c Release
dotnet test tests/Maat.Tax.Tests -c Release /p:CollectCoverage=true /p:Threshold=100 /p:ThresholdType=line%2Cbranch%2Cmethod
cd tests/Maat.Tax.Tests && dotnet stryker
```

- 1.206 testes, nomeados `Metodo_Cenario_ResultadoEsperado`, sem paralelismo (para o Stryker atribuir a cobertura de cada mutante ao teste certo).
- Inscrição Estadual: 353 amostras reais por UF (válidas e inválidas) e cerca de 200 casos de borda montados com uma implementação independente do roteiro do SINTEGRA (cada prefixo, as faixas do AP e de GO, os dois módulos da BA, os restos 10 e 11 de RO e PE, o produtor rural de SP, os tipos de empresa de TO e cada dígito verificador errado em separado).
- Simples Nacional: as bordas de cada faixa dos cinco anexos, inclusive a descontinuidade entre a 5ª e a 6ª faixa.
- Cada regra fluente é testada nas duas sobrecargas: mensagem padrão, mensagem fixa com marcadores, mensagem dinâmica, código próprio, `When`, caminho em contrato aninhado e argumentos nulos.
- `TreatWarningsAsErrors` com `AnalysisLevel` `latest-all`; documentação XML em português, com `<remarks>` citando a norma e `<example>`.

## 10. Normas e fontes

| Área | Normas | Fonte dos dados |
|---|---|---|
| Inscrição Estadual | Convênio ICMS 57/1995 (SINTEGRA) e roteiros de crítica das SEFAZ | roteiro do SINTEGRA |
| CFOP, CST, CSOSN, origem | Ajuste SINIEF 07/2001 e Convênio SINIEF s/n.º de 1970 (Tabelas A e B) | Manual de Orientação do Contribuinte da NF-e |
| CEST | Convênio ICMS 142/2018 | anexos do convênio |
| NCM, TIPI e Ex-TIPI | Decreto 11.158/2022 e alterações | TIPI da RFB |
| IPI (`cEnq`) | IN RFB 1.443/2014 e NT 2015.002 | tabela de enquadramento da NF-e |
| PIS/COFINS | Guia Prático da EFD-Contribuições | tabelas 4.3.10 a 4.3.17 |
| DIFAL e FCP | LC 87/1996 na redação da LC 190/2022; EC 87/2015; ADCT, art. 82 | |
| Alíquota interestadual | Resoluções do Senado 22/1989 e 13/2012 | |
| ICMS-ST | Convênio ICMS 142/2018 (MVA ajustada) | |
| IRRF e retenções | Lei 11.482/2007 (tabela), Lei 15.270/2025 (redução), Lei 10.833/2003, arts. 30 a 36 (CSRF) | |
| Simples Nacional | LC 123/2006 na redação da LC 155/2016; Resolução CGSN 140/2018 | anexos da LC 123 |
| PGFN | Lei 10.522/2002 (parcelamento), Lei 13.988/2020 (transação), Portaria Conjunta RFB/PGFN 1.751/2014 (certidão) | |
| Reforma tributária | EC 132/2023, LC 214/2025 e NT 2025.002 da NF-e | tabelas oficiais de CST e `cClassTrib` da calculadora da RFB |

As tabelas foram geradas a partir das fontes acima, conferidas em 03/12/2026. Cada CSV traz a fonte e a data no cabeçalho `#`.

## 11. Arquitetura

```mermaid
flowchart LR
    subgraph Tax["Maat.Tax"]
        direction TB
        Ext["MaatLib<br/>SefazRules, ConfazRules, ReceitaFederalTaxRules,<br/>SimplesNacionalRules, PgfnRules, TaxReformRules"]
        Sefaz["MaatLib.Tax.Sefaz<br/>IE (uma estratégia por UF), CST, CSOSN,<br/>ICMS, DIFAL, ST"]
        Confaz["MaatLib.Tax.Confaz<br/>CFOP, CEST, ajustes"]
        RF["MaatLib.Tax.ReceitaFederal<br/>NCM, TIPI, IPI, PIS/COFINS, IRRF, DARF"]
        SN["MaatLib.Tax.SimplesNacional<br/>faixas, Fator R, limites"]
        Pgfn["MaatLib.Tax.Pgfn<br/>dívida ativa, certidão, parcelamento"]
        Ref["MaatLib.Tax.TaxReform<br/>IBS, CBS, cClassTrib, IS"]
        Tab["TaxTables<br/>22 CSV embutidos"]
        Ext --> Sefaz & Confaz & RF & SN & Pgfn & Ref
        Sefaz & Confaz & RF & SN & Ref --> Tab
    end
    Tax --> Identity["Maat.Identity<br/>UF, calendário"]
    Tax --> Rules["Maat.Rules"]
    Tax --> Core["Maat.Core<br/>Result, VersionedTable,<br/>ITableProvider, IClock"]
    ERP["ERP"] -- "implementa as portas<br/>ITaxpayerRegistryQuery,<br/>ITaxClearanceQuery, IEnrolledDebtQuery" --> Tax
```

- **Um namespace por órgão** (`Sefaz`, `Confaz`, `ReceitaFederal`, `SimplesNacional`, `Pgfn`, `TaxReform`), com os objetos de valor, as tabelas e os cálculos daquele órgão. As extensões fluentes ficam no namespace `MaatLib`, para que um único `using MaatLib;` traga todas as regras, e os códigos de erro em `MaatLib.Tax`.
- **Inscrição Estadual por estratégia.** Cada UF é uma classe derivada de `StateRegistrationValidator`; `StateRegistrationValidators.Default.With(...)` troca a regra de uma UF sem mexer nas outras (veja [Personalização](#7-personalização)).
- **Tabelas trocáveis.** `TaxTables` lê os CSV embutidos sob demanda; um `ITableProvider` do ERP, combinado com `FallbackTableProvider`, entrega versões mais novas sem atualizar o pacote.
- **Sem E/S.** Consultas à SEFAZ e à PGFN são portas assíncronas que o ERP implementa; a biblioteca não faz HTTP.

Para criar uma regra nova, siga o roteiro de [docs/architecture.md](../../docs/architecture.md#8-roteiro-para-criar-um-módulo): o código vai na classe `*ErrorCodes` da área, a mensagem em `Resources/TaxMessages.resx`, a regra em uma classe `internal sealed` e as duas sobrecargas na classe de extensão do órgão.

## 12. Perguntas frequentes

**Preciso instalar o `Maat.Identity` e o `Maat.Rules` separadamente?**
Não. O pacote `Maat.Tax` já depende deles e do `Maat.Core`, e o `using MaatLib;` traz as regras de todos.

**A regra de Inscrição Estadual da minha UF mudou. Preciso esperar uma nova versão?**
Não. Escreva uma classe derivada de `StateRegistrationValidator` para a UF e registre-a com `StateRegistrationValidators.Default.With(...)`; a última registrada vence.

**As tabelas (NCM, CEST, CFOP, alíquotas) ficam desatualizadas?**
Elas trazem a data de referência no cabeçalho de cada CSV. Para usar uma versão mais nova sem atualizar o pacote, entregue o CSV pelo seu `ITableProvider` com `new FallbackTableProvider(seuProvedor, TaxTables.EmbeddedProvider)`.

**Como valido a situação cadastral do contribuinte na SEFAZ?**
Implemente `ITaxpayerRegistryQuery` (webservice da SEFAZ ou cache local) e use a regra `EnabledTaxpayer` com `ValidateAsync`. Uma falha da sua porta é tratada como não habilitado.

**Como reprocesso um cálculo ou uma regra numa data passada?**
As regras que dependem de hoje têm uma variante com `IClock`, e os cálculos com vigência recebem a data de referência (por exemplo, `EffectiveRate(..., new DateTime(2026, 11, 1))`).

**Onde ficam as validações trabalhistas, como a retenção de 11% do INSS?**
No [Maat.Labor](../Maat.Labor/README.md). O `Maat.Tax` cobre as retenções federais de IRRF e CSRF.
