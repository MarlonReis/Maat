# Maat.Identity

Cadastros e identificação da Maat: tudo o que um ERP precisa para aceitar um cadastro de pessoa, empresa, endereço ou produto sem deixar passar um número errado. O módulo valida e formata CPF, CNPJ (inclusive o alfanumérico), CAEPF, CNO, CIB, CNAE, título de eleitor, CEP, código de município do IBGE, código de país, Cartão Nacional de Saúde (CNS) e GTIN, e traz a base comum do Brasil: UFs, feriados e dias úteis, telefones com DDD, valores em reais e fusos horários. Ele estende a API fluente do [Maat.Core](../../README.md) (`Maat.For(this).Field(...)`) e se apoia no [Maat.Rules](../Maat.Rules/README.md).

- Alvos: `netstandard2.0` e `net8.0`, compilado em C# 8.
- Zero dependências: só a BCL, o `Maat.Core` e o `Maat.Rules`.
- 100% de cobertura de linha, branch e método e 100% de mutantes mortos (Stryker.NET, nível `Complete`).
- 12 identificadores imutáveis com `Create`, `IsValid`, `Format()` e `Mask()`, 41 regras fluentes (contando as variantes por tipo de campo) e 66 códigos de erro estáveis `MAAT.<AREA>.<MOTIVO>`.
- Tabelas oficiais embutidas no assembly (municípios do IBGE, países do BACEN, CNAE 2.3 e naturezas jurídicas), trocáveis por `ITableProvider`.
- Consultas externas (situação do CPF e do CNPJ, título de eleitor, vínculo CNS–CPF, cadastro GTIN) são portas: interfaces que o seu sistema implementa.

## Sumário

1. [Instalação](#1-instalação)
2. [Primeiro uso, passo a passo](#2-primeiro-uso-passo-a-passo)
3. [Conceitos](#3-conceitos)
4. [Catálogo de regras](#4-catálogo-de-regras)
5. [Personalização](#5-personalização)
6. [Cenários comuns](#6-cenários-comuns)
7. [Demais recursos do módulo](#7-demais-recursos-do-módulo)
8. [Arquitetura](#8-arquitetura)
9. [Qualidade e build](#9-qualidade-e-build)
10. [Normas e referências](#10-normas-e-referências)
11. [Perguntas frequentes](#11-perguntas-frequentes)

## 1. Instalação

Referencie o pacote (ele traz o `Maat.Core` e o `Maat.Rules` junto):

```bash
dotnet add package Maat.Identity
```

Dentro deste repositório, use a referência de projeto:

```xml
<ProjectReference Include="..\..\src\Maat.Identity\Maat.Identity.csproj" />
```

Um único `using MaatLib;` traz `Maat.For` e todas as regras fluentes deste módulo, porque as classes de extensão ficam no namespace `MaatLib`, junto com as do Núcleo. Os identificadores e tipos de apoio ficam em namespaces por área:

| Namespace | Tipos |
|---|---|
| `MaatLib.Identity` | `Identifier<TSelf>`, `IdentityTables` e todos os códigos de erro (`CpfErrorCodes`, `CnpjErrorCodes`...) |
| `MaatLib.Brazil` | `BrazilianState`, `BrazilianRegion`, `BrazilianTimeZone(s)`, `BusinessCalendar`, `IHolidayProvider`, `NationalHolidayProvider`, `Holiday`, `Easter`, `BrazilianPhone`, `BrazilianCurrency`, `BrazilNormalizer` |
| `MaatLib.Identity.ReceitaFederal` | `Cpf`, `CpfFiscalRegion`, `CpfStatus`, `ICpfStatusQuery`, `Cnpj`, `CnpjFormat`, `CnpjStatus`, `CompanySize`, `LegalNature`, `ICnpjStatusQuery` |
| `MaatLib.Identity.RfbRegistries` | `Caepf`, `Cno`, `Cib`, `Cnae` |
| `MaatLib.Identity.Electoral` | `VoterId`, `VoterStatus`, `VoterRegistration`, `IVoterStatusQuery` |
| `MaatLib.Identity.Address` | `Cep`, `IbgeCityCode`, `IbgeCity`, `Country`, `AddressConsistency` |
| `MaatLib.Identity.Health` | `Cns`, `CnsType`, `ICnsRegistryQuery`, `CnsCpfLink` |
| `MaatLib.Identity.Gs1` | `Gtin`, `GtinType`, `GtinRegistration`, `IGtinRegistryQuery` |

> **Por que `MaatLib` e não `Maat`?** Para `Maat.For(this)` compilar, nenhum namespace pode se chamar `Maat`: o C# encontraria o namespace antes da classe. O pacote e o assembly continuam se chamando `Maat.Identity`.
>
> **Por que os identificadores ficam em subnamespaces (`MaatLib.Identity.ReceitaFederal`) e não direto em `MaatLib.Identity`?** Porque as regras fluentes têm o mesmo nome dos tipos (`Cpf()`, `Cnpj()`, `Cep()`...). Separar evita que `Cpf` signifique ao mesmo tempo a classe e o método no mesmo escopo.

## 2. Primeiro uso, passo a passo

### Passo 1: descreva as regras do objeto

Um cadastro de cliente com CPF, celular, UF, CEP, município e título de eleitor opcional:

```csharp
using MaatLib;

public sealed class Customer : IValidatable<Customer>
{
    public string? Cpf { get; set; }
    public string? Mobile { get; set; }
    public string? ZipCode { get; set; }
    public string? State { get; set; }
    public string? CityCode { get; set; }
    public string? VoterId { get; set; }

    public Result<Customer> Validate() =>
        Maat.For(this)
            .Field(x => x.Cpf).Required().Cpf()
            .Field(x => x.Mobile).Required().MobilePhone()
            .Field(x => x.State).Required().State()
            .Field(x => x.ZipCode).Required().Cep().MatchesState(x => x.State)
            .Field(x => x.CityCode).Required().IbgeCityCode().CityInState(x => x.State)
            .Field(x => x.VoterId).VoterId()
            .Validate();
}
```

O que cada linha faz:

- `Required` e `Cpf` vêm do Núcleo; as demais vêm deste módulo. Todas se encadeiam do mesmo jeito.
- `MatchesState(x => x.State)` e `CityInState(x => x.State)` comparam o campo com outro campo do mesmo objeto.
- `VoterId()` sem `Required()`: o título é opcional. Todas as regras do módulo consideram `null` válido.

### Passo 2: valide e leia o resultado

`Validate()` devolve um `Result<Customer>`: ou o próprio objeto (sucesso), ou a lista de erros (falha).

```csharp
var customer = new Customer
{
    Cpf = "529.982.247-26",
    Mobile = "(11) 3456-7890",
    State = "RJ",
    ZipCode = "01310-100",
    CityCode = "3550308",
    VoterId = "1023 8501 0575",
};

foreach (var error in customer.Validate().Errors)
{
    Console.WriteLine(error);
}
```

Saída:

```text
[MAAT.CPF.INVALID] Cpf: O CPF 529.982.247-26 não é válido.
[MAAT.BRAZIL.MOBILE_PHONE] Mobile: O campo Mobile deve ser um celular brasileiro com DDD e 9 dígitos começando por 9.
[MAAT.CEP.STATE_MISMATCH] ZipCode: O CEP 01310-100 não pertence à UF RJ.
[MAAT.IBGE.CITY_STATE_MISMATCH] CityCode: O município 3550308 não pertence à UF RJ.
[MAAT.VOTERID.INVALID] VoterId: O campo VoterId deve ser um título de eleitor válido.
```

Com dados corretos (`Cpf = "529.982.247-25"`, `Mobile = "(11) 91234-5678"`, `State = "SP"`, `VoterId = "1023 8501 0574"`), use `Match` para tratar os dois casos:

```csharp
var message = customer.Validate().Match(
    ok => "Cliente válido.",
    errors => string.Join(Environment.NewLine, errors.Select(e => e.Message)));
// Cliente válido.
```

## 3. Conceitos

**`Result<T>` (Either).** Um valor que é uma de duas coisas: sucesso com o objeto, ou falha com os erros. Nada aqui lança exceção por dado inválido; exceção só aparece em erro de programação, como passar `null` para uma porta.

**`Error`.** Código estável (`MAAT.CPF.CHECK_DIGIT`), mensagem em pt-BR e, na validação fluente, o caminho do campo (`Cpf`, `Address.ZipCode`).

**Identificador (objeto de valor).** Cada documento é uma classe imutável que só existe se for válida: `Cpf.Create(texto)` devolve `Result<Cpf>`. Quem recebe um `Cpf` não precisa validar de novo ("parse, don't validate"). Todos herdam de `Identifier<TSelf>` e seguem o mesmo contrato:

| Membro | O que faz |
|---|---|
| `Create(string?)` | Normaliza (tira máscara e espaços, põe em maiúsculas) e valida. Erros específicos: `FORMAT`, `REPEATED_DIGITS`, `CHECK_DIGIT` e outros por documento |
| `IsValid(string?)` | Atalho para `Create(texto).IsSuccess` |
| `Value` | Só os caracteres significativos, como `52998224725` |
| `Format()` | Com a máscara oficial, como `529.982.247-25`. É também o `ToString()` |
| `Mask()` | Versão para exibir sem expor o dado inteiro (LGPD), como `***.982.247-**` |
| `==`, `Equals`, `GetHashCode` | Igualdade pelo `Value`, comparação ordinal |

**Regra fluente.** Método de extensão sobre `IRuleBuilder<T, TField>` que acrescenta uma validação ao campo. Na regra fluente o erro é sempre o código geral do documento (`MAAT.CEP.INVALID`); o motivo detalhado está no `Create`.

**Porta.** Interface para algo que a biblioteca não pode fazer sozinha, como consultar a Receita. A regra recebe a porta; o seu sistema decide como implementá-la (serviço contratado, cache, banco).

### Fluxo da validação de um identificador

```mermaid
flowchart TD
    A["Texto digitado<br/>529.982.247-25"] --> B["Normaliza<br/>tira máscara, maiúsculas"]
    B --> C{"Tamanho e<br/>caracteres ok?"}
    C -- não --> E1["Falha FORMAT"]
    C -- sim --> D{"Todos iguais?"}
    D -- sim --> E2["Falha REPEATED_DIGITS"]
    D -- não --> F{"Regra própria<br/>(UF, faixa, tipo, tabela)"}
    F -- falha --> E3["Falha STATE, RANGE,<br/>TYPE, NOT_FOUND..."]
    F -- ok --> G{"Dígito verificador<br/>confere?"}
    G -- não --> E4["Falha CHECK_DIGIT"]
    G -- sim --> H["Sucesso: Cpf imutável<br/>Value, Format(), Mask()"]
```

### Identificadores

```mermaid
classDiagram
    class Identifier~TSelf~ {
        <<abstract>>
        +string Value
        +Format() string
        +Mask() string
        +Equals(TSelf) bool
    }
    Identifier <|-- Cpf
    Identifier <|-- Cnpj
    Identifier <|-- Caepf
    Identifier <|-- Cno
    Identifier <|-- Cib
    Identifier <|-- Cnae
    Identifier <|-- VoterId
    Identifier <|-- Cep
    Identifier <|-- IbgeCityCode
    Identifier <|-- Cns
    Identifier <|-- Gtin
    Identifier <|-- BrazilianPhone
    class Cpf {
        +CpfFiscalRegion FiscalRegion
        +ComputeCheckDigits(string) Result~string~
    }
    class Cnpj {
        +string Root
        +string Branch
        +bool IsAlphanumeric
        +ComputeCheckDigits(string) Result~string~
    }
```

## 4. Catálogo de regras

Todas as regras ficam no namespace `MaatLib`, consideram `null` válido (combine com `Required()` para exigir o campo) e têm duas sobrecargas: `(string? message = null, string? code = null)` e `(Func<T, string> message, string? code = null)`. Nas mensagens, `{field}` vira o nome do campo, `{value}` o valor e `{compare}` o outro campo comparado.

> CPF e CNPJ "qualquer formato" já existem no Núcleo: `.Cpf()` (`MAAT.CPF.INVALID`) e `.Cnpj()` (`MAAT.CNPJ.INVALID`, aceita o alfanumérico). Este módulo acrescenta formato, situação e natureza jurídica.

### Base Brasil (`BrazilRules`)

| Regra | Campo | Exemplo | Código | Mensagem padrão |
|---|---|---|---|---|
| `State()` | `string?` | `.Field(x => x.State).State()` | `MAAT.BRAZIL.STATE` | O campo {field} deve ser a sigla de uma UF brasileira. |
| `StateIbgeCode()` | `int`, `int?` | `.Field(x => x.StateCode).StateIbgeCode()` | `MAAT.BRAZIL.STATE_IBGE_CODE` | O campo {field} deve ser o código IBGE de uma UF (11 a 53). |
| `Phone()` | `string?` | `.Field(x => x.Phone).Phone()` | `MAAT.BRAZIL.PHONE` | O campo {field} deve ser um telefone brasileiro com DDD válido. |
| `MobilePhone()` | `string?` | `.Field(x => x.Mobile).MobilePhone()` | `MAAT.BRAZIL.MOBILE_PHONE` | O campo {field} deve ser um celular brasileiro com DDD e 9 dígitos começando por 9. |
| `AreaCode()` | `string?` | `.Field(x => x.Ddd).AreaCode()` | `MAAT.BRAZIL.AREA_CODE` | O campo {field} deve ser um DDD válido. |
| `Currency()` | `string?` | `.Field(x => x.AmountText).Currency()` | `MAAT.BRAZIL.CURRENCY` | O campo {field} deve ser um valor em reais com até duas casas decimais, como 1.234,56. |
| `BusinessDay()` | `DateTime`, `DateTime?` | `.Field(x => x.DueDate).BusinessDay()` | `MAAT.BRAZIL.BUSINESS_DAY` | O campo {field} deve ser um dia útil. |
| `BusinessDay(calendar)` | `DateTime`, `DateTime?` | `.Field(x => x.DueDate).BusinessDay(cityCalendar)` | `MAAT.BRAZIL.BUSINESS_DAY` | O campo {field} deve ser um dia útil. |
| `BrazilianOffset()` | `DateTimeOffset`, `DateTimeOffset?` | `.Field(x => x.IssuedAt).BrazilianOffset()` | `MAAT.BRAZIL.TIME_ZONE` | O campo {field} deve estar em um fuso horário oficial do Brasil (UTC-2 a UTC-5). |

### Receita Federal (`ReceitaFederalRules`)

| Regra | Campo | Exemplo | Código | Mensagem padrão |
|---|---|---|---|---|
| `Cnpj(format)` | `string?` | `.Field(x => x.Cnpj).Cnpj(CnpjFormat.NumericOnly)` | `MAAT.CNPJ.INVALID` | O campo {field} deve ser um CNPJ válido. (com `NumericOnly`: O campo {field} deve ser um CNPJ numérico válido.) |
| `Regular()` | `CpfStatus`, `CpfStatus?` | `.Field(x => x.CpfStatus).Regular()` | `MAAT.CPF.STATUS` | O campo {field} deve indicar um CPF em situação regular. |
| `RegularCpf(query)` | `string?` (assíncrona) | `.Field(x => x.Cpf).Cpf().RegularCpf(cpfQuery)` | `MAAT.CPF.STATUS` | O campo {field} deve indicar um CPF em situação regular. |
| `Active()` | `CnpjStatus`, `CnpjStatus?` | `.Field(x => x.Status).Active()` | `MAAT.CNPJ.STATUS` | O campo {field} deve indicar um CNPJ ativo. |
| `ActiveCnpj(query)` | `string?` (assíncrona) | `.Field(x => x.Cnpj).Cnpj().ActiveCnpj(cnpjQuery)` | `MAAT.CNPJ.STATUS` | O campo {field} deve indicar um CNPJ ativo. |
| `LegalNature()` | `string?` | `.Field(x => x.LegalNature).LegalNature()` | `MAAT.CNPJ.LEGAL_NATURE` | O campo {field} deve ser um código de natureza jurídica válido. |

As regras assíncronas só rodam em `ValidateAsync`. Valor nulo ou documento inválido não chega à porta (a regra de formato acusa o erro); falha da porta conta como erro.

### Outros cadastros da Receita (`RfbRegistryRules`)

| Regra | Campo | Exemplo | Código | Mensagem padrão |
|---|---|---|---|---|
| `Caepf()` | `string?` | `.Field(x => x.Caepf).Caepf()` | `MAAT.CAEPF.INVALID` | O campo {field} deve ser um CAEPF válido. |
| `Cno()` | `string?` | `.Field(x => x.Cno).Cno()` | `MAAT.CNO.INVALID` | O campo {field} deve ser um CNO válido. |
| `Cib()` | `string?` | `.Field(x => x.Cib).Cib()` | `MAAT.CIB.INVALID` | O campo {field} deve ser um CIB válido. |
| `Cnae()` | `string?` | `.Field(x => x.MainActivity).Cnae()` | `MAAT.CNAE.INVALID` | O campo {field} deve ser uma subclasse CNAE 2.3 válida. |

### Título de eleitor (`VoterIdRules`)

| Regra | Campo | Exemplo | Código | Mensagem padrão |
|---|---|---|---|---|
| `VoterId()` | `string?` | `.Field(x => x.VoterId).VoterId()` | `MAAT.VOTERID.INVALID` | O campo {field} deve ser um título de eleitor válido. |
| `ElectoralZone()` | `string?` | `.Field(x => x.Zone).ElectoralZone()` | `MAAT.VOTERID.ZONE` | O campo {field} deve ser uma zona eleitoral com até 4 dígitos. |
| `ElectoralSection()` | `string?` | `.Field(x => x.Section).ElectoralSection()` | `MAAT.VOTERID.SECTION` | O campo {field} deve ser uma seção eleitoral com até 4 dígitos. |
| `Regular()` | `VoterStatus`, `VoterStatus?` | `.Field(x => x.VoterStatus).Regular()` | `MAAT.VOTERID.STATUS` | O campo {field} deve indicar um título de eleitor em situação regular. |
| `ElectoralClearance()` | `VoterRegistration?` | `.Field(x => x.Registration).ElectoralClearance()` | `MAAT.VOTERID.CLEARANCE` | O campo {field} deve indicar um eleitor quite com a Justiça Eleitoral. |

### Endereço (`AddressRules`)

| Regra | Campo | Exemplo | Código | Mensagem padrão |
|---|---|---|---|---|
| `Cep()` | `string?` | `.Field(x => x.ZipCode).Cep()` | `MAAT.CEP.INVALID` | O campo {field} deve ser um CEP válido. |
| `MatchesState(state)` | `string?` | `.Field(x => x.ZipCode).MatchesState(x => x.State)` | `MAAT.CEP.STATE_MISMATCH` | O CEP {value} não pertence à UF {compare}. |
| `MatchesCity(cityCode)` | `string?` | `.Field(x => x.ZipCode).MatchesCity(x => x.CityCode)` | `MAAT.CEP.CITY_MISMATCH` | O CEP {value} não pertence à UF do município {compare}. |
| `IbgeCityCode()` | `string?` | `.Field(x => x.CityCode).IbgeCityCode()` | `MAAT.IBGE.CITY` | O campo {field} deve ser um código de município do IBGE válido. |
| `CityInState(state)` | `string?` | `.Field(x => x.CityCode).CityInState(x => x.State)` | `MAAT.IBGE.CITY_STATE_MISMATCH` | O município {value} não pertence à UF {compare}. |
| `CountryCode()` | `string?` | `.Field(x => x.CountryCode).CountryCode()` | `MAAT.IBGE.COUNTRY` | O campo {field} deve ser um código de país da tabela do BACEN. |

Nas regras de comparação, valor inválido ou outro campo nulo não é conferido: use `Cep()`, `IbgeCityCode()` e `Required()` antes.

### Saúde e GS1 (`CnsRules`, `GtinRules`)

| Regra | Campo | Exemplo | Código | Mensagem padrão |
|---|---|---|---|---|
| `Cns()` | `string?` | `.Field(x => x.Cns).Cns()` | `MAAT.CNS.INVALID` | O campo {field} deve ser um Cartão Nacional de Saúde válido. |
| `Gtin()` | `string?` | `.Field(x => x.Barcode).Gtin()` | `MAAT.GTIN.INVALID` | O campo {field} deve ser um GTIN válido. |
| `NfeGtin()` | `string?` | `.Field(x => x.Cean).NfeGtin()` | `MAAT.GTIN.NFE` | O campo {field} deve ser um GTIN válido ou SEM GTIN. |
| `NfeTaxableGtin(cean)` | `string?` | `.Field(x => x.CeanTrib).NfeTaxableGtin(x => x.Cean)` | `MAAT.GTIN.TAXABLE_MISMATCH` | O campo {field} deve ser coerente com o cEAN {compare}: SEM GTIN nos dois ou GTIN nos dois. |

### Todos os códigos de erro

Os códigos específicos aparecem no `Create` dos identificadores e nos serviços; os gerais (`INVALID`) nas regras fluentes.

| Classe | Códigos |
|---|---|
| `BrazilErrorCodes` | `MAAT.BRAZIL.STATE`, `STATE_IBGE_CODE`, `PHONE`, `MOBILE_PHONE`, `AREA_CODE`, `CURRENCY`, `CURRENCY_RANGE`, `BUSINESS_DAY`, `TIME_ZONE` |
| `CpfErrorCodes` | `MAAT.CPF.INVALID`, `FORMAT`, `REPEATED_DIGITS`, `CHECK_DIGIT`, `STATUS` |
| `CnpjErrorCodes` | `MAAT.CNPJ.INVALID`, `FORMAT`, `REPEATED_DIGITS`, `CHECK_DIGIT`, `NUMERIC_ONLY`, `STATUS`, `LEGAL_NATURE` |
| `CaepfErrorCodes` | `MAAT.CAEPF.INVALID`, `FORMAT`, `REPEATED_DIGITS`, `CHECK_DIGIT` |
| `CnoErrorCodes` | `MAAT.CNO.INVALID`, `FORMAT`, `REPEATED_DIGITS`, `CHECK_DIGIT` |
| `CibErrorCodes` | `MAAT.CIB.INVALID`, `FORMAT`, `REPEATED_DIGITS`, `CHECK_DIGIT` |
| `CnaeErrorCodes` | `MAAT.CNAE.INVALID`, `FORMAT`, `NOT_FOUND` |
| `VoterIdErrorCodes` | `MAAT.VOTERID.INVALID`, `FORMAT`, `STATE`, `CHECK_DIGIT`, `ZONE`, `SECTION`, `STATUS`, `CLEARANCE` |
| `CepErrorCodes` | `MAAT.CEP.INVALID`, `FORMAT`, `RANGE`, `STATE_MISMATCH`, `CITY_MISMATCH` |
| `IbgeErrorCodes` | `MAAT.IBGE.CITY`, `CITY_FORMAT`, `CITY_STATE`, `CITY_CHECK_DIGIT`, `CITY_NOT_FOUND`, `CITY_STATE_MISMATCH`, `COUNTRY` |
| `CnsErrorCodes` | `MAAT.CNS.INVALID`, `FORMAT`, `TYPE`, `CHECK_DIGIT`, `CPF_MISMATCH` |
| `GtinErrorCodes` | `MAAT.GTIN.INVALID`, `FORMAT`, `CHECK_DIGIT`, `NFE`, `TAXABLE_MISMATCH` |

Na tabela, os códigos depois do primeiro repetem o prefixo da linha (`FORMAT` é `MAAT.CPF.FORMAT`).

## 5. Personalização

Cada regra aceita mensagem e código próprios, com os marcadores do Núcleo (`{field}`, `{value}`, `{compare}`):

```csharp
Maat.For(customer)
    .Field(x => x.ZipCode).Cep("Confira o CEP {value}.", "CRM.CEP")
    .Field(x => x.CityCode).CityInState(x => x.State, x => $"O município não é de {x.State}.")
    .Validate();
```

Também valem os modificadores do Núcleo depois da regra: `WithMessage`, `WithCode`, `WithSeverity` e `WithName`, além de um `IMessageProvider` para trocar as mensagens de todo o sistema. Os detalhes estão no [README do Núcleo](../../README.md#6-personalizando-mensagens-e-códigos).

## 6. Cenários comuns

### Situação cadastral por porta (assíncrona)

```csharp
public sealed class CnpjQuery : ICnpjStatusQuery
{
    public Task<Result<CnpjStatus>> QueryStatusAsync(Cnpj cnpj, CancellationToken cancellationToken) =>
        /* chame aqui o serviço de consulta que a empresa contratou */;
}

var result = await Maat.For(supplier)
    .Field(x => x.Cnpj).Required().Cnpj().ActiveCnpj(new CnpjQuery())
    .ValidateAsync();
// Se a porta disser que o CNPJ está baixado:
// [MAAT.CNPJ.STATUS] Cnpj: O campo Cnpj deve indicar um CNPJ ativo.
```

A porta recebe o `Cnpj` já validado e o `CancellationToken` de `ValidateAsync`. `ICpfStatusQuery`, `IVoterStatusQuery`, `ICnsRegistryQuery` e `IGtinRegistryQuery` seguem o mesmo desenho.

### Item de NF-e: cEAN e cEANTrib

```csharp
public sealed class InvoiceItem : IValidatable<InvoiceItem>
{
    public string? Cean { get; set; }
    public string? CeanTrib { get; set; }

    public Result<InvoiceItem> Validate() =>
        Maat.For(this)
            .Field(x => x.Cean).Required().NfeGtin()
            .Field(x => x.CeanTrib).Required().NfeGtin().NfeTaxableGtin(x => x.Cean)
            .Validate();
}

new InvoiceItem { Cean = "SEM GTIN", CeanTrib = "7891000315507" }.Validate();
// [MAAT.GTIN.TAXABLE_MISMATCH] CeanTrib: O campo CeanTrib deve ser coerente com o cEAN SEM GTIN: SEM GTIN nos dois ou GTIN nos dois.
```

### CEP, município e UF de uma vez

Fora da API fluente, `AddressConsistency.Check` confere os três e junta os erros com `Result.Combine`:

```csharp
var result = AddressConsistency.Check("01310-100", "3304557", "SP");
// [MAAT.IBGE.CITY_STATE_MISMATCH] O município 3304557 não pertence à UF SP.
```

### Dia útil com feriados locais

```csharp
public sealed class CityHolidays : IHolidayProvider
{
    public IEnumerable<Holiday> GetHolidays(int year)
    {
        yield return new Holiday(new DateTime(year, 1, 25), "Aniversário de São Paulo", HolidayKind.Municipal);
    }
}

var calendar = new BusinessCalendar(NationalHolidayProvider.Instance, new CityHolidays());
Maat.For(invoice).Field(x => x.DueDate).BusinessDay(calendar).Validate();
```

`BusinessCalendar.National` só tem os feriados nacionais. Carnaval e Corpus Christi são pontos facultativos (`HolidayKind.Optional`) e contam como dia sem expediente; passe `optionalDaysOff: false` ao construtor para tratá-los como dia útil.

### CNPJ só numérico

Sistemas que ainda não aceitam o CNPJ alfanumérico podem recusá-lo de forma explícita:

```csharp
Maat.For(company).Field(x => x.Cnpj).Required().Cnpj(CnpjFormat.NumericOnly).Validate();
Cnpj.Create("12.ABC.345/01DE-35", CnpjFormat.NumericOnly);
// Falha MAAT.CNPJ.NUMERIC_ONLY
```

## 7. Demais recursos do módulo

### Identificadores (`Create`, `Format`, `Mask`)

```csharp
var cpf = Cpf.Create("52998224725").Value;
cpf.Format();                  // 529.982.247-25
cpf.Mask();                    // ***.982.247-**
cpf.FiscalRegion.ToString();   // ES, RJ (9º dígito = 7)

var cnpj = Cnpj.Create("12.abc.345/01de-35").Value;
cnpj.Value;                    // 12ABC34501DE35
cnpj.IsAlphanumeric;           // true
Cnpj.ComputeCheckDigits("12ABC34501DE").Value;  // 35

Cpf.Create("111.111.111-11").Errors[0].ToString();
// [MAAT.CPF.REPEATED_DIGITS] O CPF 111.111.111-11 não pode ter todos os caracteres iguais.
```

| Tipo | Regra | Formato | Máscara (LGPD) |
|---|---|---|---|
| `Cpf` | 11 dígitos, módulo 11 com pesos 10..2 e 11..2 | `529.982.247-25` | `***.982.247-**` |
| `Cnpj` | 14 caracteres; raiz e filial alfanuméricas, DV numérico (valor ASCII − 48, módulo 11 com pesos 2..9) | `12.ABC.345/01DE-35` | `12.ABC.345/****-**` |
| `Caepf` | 14 dígitos: CPF base + estabelecimento + DV (DV do CNPJ sobre a base, somado a 12, módulo 100) | `529.982.247/001-25` | `***.982.247/001-**` |
| `Cno` | 12 dígitos, pesos 7,4,1,8,5,2,1,6,3,7,4 (mesmo algoritmo da matrícula CEI) | `11.111.11111/18` | `11.***.*****/18` |
| `Cib` | 8 dígitos, módulo 11 com pesos 8..2 | `1.234.567-9` | `*.***.567-9` |
| `Cnae` | 7 dígitos existentes na CNAE 2.3, com seção, divisão, grupo e classe | `6201-5/01` | `6201-5/01` |
| `VoterId` | 12 dígitos: sequencial + UF (01 a 28) + 2 DVs; SP e MG trocam DV 0 por 1 | `1023 8501 0574` | `**** **** 0574` |
| `Cep` | 8 dígitos dentro da faixa de uma UF | `01310-100` | `01310-***` |
| `IbgeCityCode` | 7 dígitos, UF válida, DV módulo 10 (com as exceções oficiais) e presença na tabela | `3550308` | `3550308` |
| `Cns` | 15 dígitos; 1 ou 2 (definitivo), 7, 8 ou 9 (provisório); soma com pesos 15..1 múltipla de 11 | `700 0000 0000 0005` | `*** **** **** 0005` |
| `Gtin` | 8, 12, 13 ou 14 dígitos, DV módulo 10 GS1; `IsBrazilian` para prefixo 789 ou 790 | `7891000315507` | `7891000315507` |
| `BrazilianPhone` | DDD existente; fixo com 8 dígitos (2 a 5) ou celular com 9 (começa por 9); aceita +55 | `(11) 91234-5678` | `(11) *****-5678` |

### Base Brasil

```csharp
BusinessCalendar.National.AddBusinessDays(new DateTime(2026, 12, 24), 1);     // 28/12/2026 (25/12 é Natal)
BusinessCalendar.National.AdjustToBusinessDay(new DateTime(2027, 2, 8));      // 10/02/2027 (8 e 9 são Carnaval)
BrazilianCurrency.Format(1234.5m);                                            // R$ 1.234,50
BrazilianCurrency.Parse("R$ 1.234,56").Value;                                 // 1234.56
BrazilianCurrency.ToWords(1234.56m).Value;   // mil duzentos e trinta e quatro reais e cinquenta e seis centavos
BrazilianPhone.Create("+55 (11) 91234-5678").Value.ToE164();                  // +5511912345678
BrazilianState.FromIbgeCode(35).Value.Abbreviation;                           // SP
```

- `BrazilianState`: as 27 UFs com sigla, nome, código IBGE, região (`BrazilianRegion`) e fuso (`BrazilianTimeZone`).
- `BrazilianTimeZones`: deslocamentos fixos desde 2019 (sem horário de verão), `IanaId` (`America/Sao_Paulo`...), `ToLocal` e `FromOffset`.
- `Easter.Sunday(ano)` e `NationalHolidayProvider`: feriados fixos, Sexta-feira Santa, Carnaval, Corpus Christi e Consciência Negra (a partir de 2024).
- `BrazilianCurrency.Round` arredonda para 2 casas pelo critério bancário (metade para o par).
- `BrazilNormalizer.ForDocument` e `ForComparison` para limpar texto antes de comparar.

### Tabelas embutidas (`IdentityTables`)

```csharp
IdentityTables.Embedded.FindCity("3550308").Value.ToString();         // São Paulo/SP
IdentityTables.Embedded.FindCountry("1058").Value.ToString();         // 1058 BRASIL
IdentityTables.Embedded.FindCnae("6201501").Value;                    // DESENVOLVIMENTO DE PROGRAMAS DE COMPUTADOR SOB ENCOMENDA
IdentityTables.Embedded.FindLegalNature("2062").Value.ToString();     // 206-2 Sociedade Empresária Limitada
```

As tabelas são carregadas uma vez, sob demanda e de forma thread-safe. Para usar uma versão mais nova sem esperar uma release, crie `new IdentityTables(provider)` com o seu `ITableProvider` e passe-o a `Cnae.Create`, `IbgeCityCode.Create` ou `AddressConsistency.Check`.

| Tabela | Fonte | Registros | Data |
|---|---|---|---|
| `municipios.csv` | IBGE, Divisão Territorial Brasileira | 5.571 | 02/12/2026 |
| `paises.csv` | Tabela de Países do BACEN (cPais da NF-e) | 253 | 20/09/2026 |
| `cnae.csv` | IBGE/CONCLA, CNAE 2.3 subclasses | 1.332 | 20/09/2026 |
| `natureza-juridica.csv` | Receita Federal, naturezas jurídicas (CONCLA 2021) | 89 | 20/09/2026 |

### Vínculo CNS–CPF

```csharp
var result = await CnsCpfLink.VerifyAsync(cnsRegistry, cns, cpf);
// Falha MAAT.CNS.CPF_MISMATCH quando o CNS pertence a outro CPF.
```

## 8. Arquitetura

```mermaid
flowchart LR
    subgraph Identity["Maat.Identity"]
        direction TB
        Ext["MaatLib<br/>regras fluentes"]
        Br["MaatLib.Brazil<br/>UF, calendário, telefone, moeda, fuso"]
        RF["ReceitaFederal<br/>CPF, CNPJ, situação"]
        Reg["RfbRegistries<br/>CAEPF, CNO, CIB, CNAE"]
        El["Electoral<br/>título de eleitor"]
        Ad["Address<br/>CEP, IBGE, país"]
        He["Health<br/>CNS"]
        Gs["Gs1<br/>GTIN"]
        Tb["IdentityTables<br/>CSV embutidos"]
        Ext --> Br & RF & Reg & El & Ad & He & Gs
        Ad --> Tb
        Reg --> Tb
    end
    Identity --> Rules["Maat.Rules"]
    Identity --> Core["Maat.Core<br/>Result, Modulo11, Masker, tabelas"]
    Tax["Maat.Tax<br/>IE, CFOP, NCM, Simples..."] --> Identity
    Labor["Maat.Labor<br/>eSocial, INSS, FGTS, MTE"] --> Identity
    Next["Próximos módulos<br/>BACEN, saúde, transportes..."] --> Identity
```

Os módulos de domínio reaproveitam o que já está aqui em vez de repetir as regras: o [Maat.Tax](../Maat.Tax/README.md) usa as UFs de `MaatLib.Brazil` na Inscrição Estadual, nas alíquotas do ICMS e nos códigos de benefício fiscal, e o calendário de dias úteis nos prazos do Simples Nacional; o [Maat.Labor](../Maat.Labor/README.md) usa `Cpf` e `Cnpj` nos eventos do eSocial e o `BusinessCalendar` nos prazos do eSocial e no vencimento do FGTS. Os próximos módulos seguem o mesmo caminho.

Roteiro para uma regra nova neste módulo:

1. Se for um documento, crie o identificador em `<Area>/<Nome>.cs`, herdando de `Identifier<TSelf>`, com `Create`, `IsValid`, `Format` e `Mask`. Reaproveite `Modulo11`, `Modulo10` e `Masker` do Núcleo.
2. Acrescente os códigos em `ErrorCodes/<Area>ErrorCodes.cs` e as mensagens em `Resources/IdentityMessages.resx`.
3. Crie a extensão fluente nas duas sobrecargas, em `Extensions/<Area>Rules.cs`, com XML doc completo.
4. Escreva os testes: um por peso ou posição do DV, os casos de erro com código e mensagem, o contrato comum em `IdentifierContractTests` e as sobrecargas com `Check.Overloads`.
5. Rode cobertura e Stryker até 100%.

## 9. Qualidade e build

Build da solução:

```bash
dotnet build Maat.sln -c Release
```

Testes com cobertura mínima de 100%:

```bash
dotnet test tests/Maat.Identity.Tests -p:CollectCoverage=true -p:Threshold=100 -p:ThresholdType=line%2cbranch%2cmethod
```

Teste de mutação (Stryker.NET):

```bash
cd tests/Maat.Identity.Tests && dotnet tool restore && dotnet stryker
```

O relatório fica em `tests/Maat.Identity.Tests/StrykerOutput/<data>/reports/mutation-report.html`. O `build.sh`, o `build.ps1` e o `ci.yml` rodam os três passos para todos os módulos. Os exemplos deste README são testados em `tests/Maat.Identity.Tests/Documentation/`.

## 10. Normas e referências

| Assunto | Norma ou fonte | Versão considerada |
|---|---|---|
| CPF | IN RFB 1.548/2015 | vigente em 12/2026 |
| Regiões fiscais do CPF | Portaria MF 284/2020 | vigente em 12/2026 |
| CNPJ e situação cadastral | IN RFB 2.119/2022 | vigente em 12/2026 |
| CNPJ alfanumérico | IN RFB 2.229/2024 | vigente em 12/2026 |
| CAEPF | IN RFB 1.828/2018 | vigente em 12/2026 |
| CNO | IN RFB 1.845/2018 | vigente em 12/2026 |
| CIB (antigo NIRF) | CAFIR, Receita Federal | algoritmo de DV de uso corrente (veja a FAQ) |
| CNAE | CNAE 2.3, IBGE/CONCLA | tabela de 20/09/2026 |
| Natureza jurídica | Tabela de Natureza Jurídica 2021, CONCLA | tabela de 20/09/2026 |
| Título de eleitor | Resolução TSE 21.538/2003 e Resolução TSE 23.659/2021; Código Eleitoral, art. 7º | vigentes em 12/2026 |
| Municípios e UFs | Divisão Territorial Brasileira (DTB), IBGE | tabela de 02/12/2026 |
| Países | Tabela de Países do BACEN (NF-e) | tabela de 20/09/2026 |
| CEP | Faixas de CEP por UF dos Correios | vigentes em 12/2026 |
| CNS | Portaria GM/MS 940/2011 | vigente em 12/2026 |
| GTIN | GS1 General Specifications; MOC da NF-e (cEAN, cEANTrib) | vigentes em 12/2026 |
| Feriados nacionais | Lei 662/1949, Lei 6.802/1980, Lei 9.093/1995, Lei 10.607/2002, Lei 14.759/2023 | vigentes em 12/2026 |
| Fusos horários | Lei 11.662/2008, Lei 12.876/2013, Decreto 9.772/2019 | vigentes em 12/2026 |
| Telefonia | Regulamento Geral de Numeração da Anatel (DDDs e nono dígito) | vigente em 12/2026 |
| Máscaras | Lei 13.709/2018 (LGPD) | vigente em 12/2026 |

## 11. Perguntas frequentes

**Por que `Cpf.Create` tem vários códigos e a regra `.Cpf()` só um?** A regra fluente responde "é válido ou não" para o usuário final. Quando o sistema precisa saber o motivo (para uma mensagem mais precisa ou para uma integração), use `Create` e leia `Errors[0].Code`.

**O CNPJ alfanumérico já é aceito por padrão?** Sim. `Cnpj.Create` e `.Cnpj()` aceitam os dois formatos. Use `CnpjFormat.NumericOnly` onde o sistema ainda não suporta letras.

**Como consulto a situação na Receita?** A biblioteca não faz chamadas de rede. Implemente `ICpfStatusQuery` ou `ICnpjStatusQuery` chamando o serviço que a sua empresa usa e passe a implementação a `RegularCpf` ou `ActiveCnpj`. Se você já tem a situação gravada, use `Regular()` ou `Active()` no campo do enum.

**O CEP existe de verdade?** O módulo confere a faixa da UF, não o logradouro. Para saber se o CEP existe, consulte a base dos Correios ou um serviço de CEP.

**Qual a garantia do DV do CIB?** O algoritmo (módulo 11, pesos 8 a 2) é o de uso corrente em sistemas e validadores públicos, mas a Receita não publica a especificação em norma. Por isso a regra é isolada em `Cib` e pode ser trocada sem mexer no resto.

**Por que a máscara do CPF mostra o meio do número?** É o padrão adotado pelo governo federal para publicar CPFs em conformidade com a LGPD (`***.456.789-**`): identifica o registro para quem já conhece o número, sem expô-lo inteiro.

**Carnaval é dia útil?** Não é feriado nacional, é ponto facultativo. O `BusinessCalendar` o trata como dia sem expediente por padrão; crie o calendário com `optionalDaysOff: false` para mudar.

**Como atualizo a tabela de municípios?** Gere um CSV com as colunas `codigo;nome;uf` e entregue por um `ITableProvider` próprio a `new IdentityTables(provider)`. As regras fluentes usam a tabela embutida; para outra tabela, use os identificadores com o parâmetro `tables`.
