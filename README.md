<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="assets/maat-logo-dark.svg">
    <img src="assets/maat-logo-light.svg" alt="Maat: validação regulatória brasileira para .NET" width="480">
  </picture>
</p>

# Maat

[![CI](https://github.com/MarlonReis/Maat/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/MarlonReis/Maat/actions/workflows/ci.yml)
[![CodeQL](https://github.com/MarlonReis/Maat/actions/workflows/codeql.yml/badge.svg?branch=main)](https://github.com/MarlonReis/Maat/actions/workflows/codeql.yml)
[![Codecov](https://codecov.io/gh/MarlonReis/Maat/branch/main/graph/badge.svg)](https://codecov.io/gh/MarlonReis/Maat)
[![Mutation score](https://img.shields.io/endpoint?style=flat&url=https%3A%2F%2Fbadge-api.stryker-mutator.io%2Fgithub.com%2FMarlonReis%2FMaat%2Fmain)](https://dashboard.stryker-mutator.io/reports/github.com/MarlonReis/Maat/main)
[![NuGet](https://img.shields.io/nuget/v/Maat.Core.svg?logo=nuget)](https://www.nuget.org/packages/Maat.Core)
![Testes](https://img.shields.io/badge/testes-4427%20passando-brightgreen?logo=xunit)
![Cobertura](https://img.shields.io/badge/cobertura-100%25%20linha%20%7C%20branch%20%7C%20m%C3%A9todo-brightgreen)
![Mutação](https://img.shields.io/badge/muta%C3%A7%C3%A3o-100%25%20mortos-brightgreen?logo=stryker)
![Stryker](https://img.shields.io/badge/Stryker.NET-n%C3%ADvel%20Complete-e74c3c)
![Avisos](https://img.shields.io/badge/avisos%20de%20build-0-brightgreen)

![.NET Standard](https://img.shields.io/badge/.NET%20Standard-2.0-512BD4?logo=dotnet)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-8.0%2B-239120?logo=csharp)
![Dependências](https://img.shields.io/badge/depend%C3%AAncias-zero-brightgreen)
![CLS](https://img.shields.io/badge/CLS-compliant-blue)
![Licença](https://img.shields.io/badge/licen%C3%A7a-MIT-blue)
![Mensagens](https://img.shields.io/badge/mensagens-pt--BR-009c3b)

> Os badges da primeira linha leem dados ao vivo e passam a funcionar depois de publicar o repositório no GitHub, configurar o CI e publicar o pacote. Os das demais linhas mostram os resultados atuais medidos no build. Veja [Como ativar os badges](#como-ativar-os-badges).

**Maat** é uma biblioteca C# para validar dados de acordo com as regras brasileiras: CPF, CNPJ, e-mail, valores, datas, a Inscrição Estadual e os códigos fiscais da SEFAZ e da Receita Federal, os eventos do eSocial, o INSS e o FGTS e, nos próximos módulos, as exigências dos demais órgãos reguladores (BACEN, CVM, ANS, ANVISA e outros). Ela foi pensada para ser a camada de validação de um ERP, mas funciona em qualquer projeto .NET.

O nome vem de Maat, a deusa egípcia da verdade e da justiça. No julgamento dos mortos, a balança de Maat pesava o coração contra uma pena: é o que a biblioteca faz com os dados, pesando cada valor contra as regras.

Este repositório traz, por enquanto, cinco módulos. Cada um é um pacote NuGet separado, com a própria documentação e o próprio projeto de testes, e todos usam a mesma API fluente `Maat.For(this).Field(...)`. Instale só os que o seu sistema precisa: cada pacote já traz os que ele usa.

| Pacote | Área | O que cobre | Usa | Testes | Documentação |
|---|---|---|---|---|---|
| `Maat.Core` | Núcleo | `Result<T>` (Either), erros estruturados, a API fluente com as regras básicas (`Required`, `Cpf`, `Cnpj`, `Between`...), algoritmos de dígito verificador, texto e máscaras (LGPD), vigência, tabelas em CSV e validação de XML por XSD | nada | 599 | este README |
| `Maat.Rules` | Validações genéricas | cerca de 190 regras de presença, texto, números, datas, coleções, formatos, enums, conversão, segurança de entrada e composição (`Or`, `Not`, `MustAsync`, `ForEach`) | Core | 743 | [src/Maat.Rules/README.md](src/Maat.Rules/README.md) |
| `Maat.Identity` | Cadastros e identificação | CPF, CNPJ (inclusive o alfanumérico), CAEPF, CNO, CIB, CNAE, título de eleitor, CEP, município do IBGE, país, CNS e GTIN, e a base comum do Brasil (UFs, feriados e dias úteis, telefone, reais e fusos) | Core, Rules | 685 | [src/Maat.Identity/README.md](src/Maat.Identity/README.md) |
| `Maat.Tax` | Fiscal e tributário | Inscrição Estadual das 27 UFs, CFOP, CST e CSOSN, NCM e TIPI, CEST, enquadramento do IPI, natureza da receita, DIFAL, FCP, ICMS-ST, IRRF e retenções, Simples Nacional (faixas, Fator R e prazos), PGFN e a reforma tributária (CST e `cClassTrib` do IBS e da CBS, alíquotas da transição e Imposto Seletivo) | Core, Rules, Identity | 1.206 | [src/Maat.Tax/README.md](src/Maat.Tax/README.md) |
| `Maat.Labor` | Trabalhista e previdenciário | eSocial S-1.3 (XSD dos 50 eventos, assinatura XMLDSig por porta, Id do evento, prazos e as regras oficiais `REGRA_*` de ordem entre eventos), tabelas 01, 03, 18, 19 e 24, qualificação cadastral, MTE (CBO, jornada e hora noturna, AFD e AEJ, NR-1 e NR-7, cotas, salário mínimo, pisos, férias e 13º), INSS (NIS, tabela progressiva, patronal com RAT × FAP e terceiros) e FGTS Digital | Core, Rules, Identity | 658 | [src/Maat.Labor/README.md](src/Maat.Labor/README.md) |
| `Maat.Finance` | Financeiro e pagamentos | BACEN (COMPE, ISPB, agência e conta com o DV de cada banco, tipos de conta, indicadores e câmbio), CMN (CET, tetos do cheque especial e do rotativo, estágios da Resolução 4.966, consignado e correspondentes), Pix (chaves, BR Code, EndToEndId, txid, limite noturno, MED, Pix Automático, Agendado e cobrança com vencimento), Open Finance (consentimento, FAPI e iniciação de pagamento) e FEBRABAN (boleto com o novo fator de vencimento, arrecadação, CNAB 240 e 400) | Core, Rules, Identity | 536 | [src/Maat.Finance/README.md](src/Maat.Finance/README.md) |

Este README documenta o Núcleo, que é a base de todos os módulos: comece por aqui para entender `Maat.For`, `Result<T>` e os códigos de erro, e depois siga para o README do módulo que você vai usar. As convenções que todos os módulos seguem estão em [docs/architecture.md](docs/architecture.md).

O que o Núcleo garante:

- **Funciona em qualquer .NET moderno**: os alvos são `netstandard2.0` e `net8.0`, e o código é compilado em C# 8. Por isso ele roda no .NET Framework 4.6.1+, no .NET Core, no .NET 5+ e no .NET 8+.
- **Zero dependências**: só usa a biblioteca padrão do .NET.
- **Qualidade medida**: 100% de cobertura de testes (linha, branch e método) e 100% dos mutantes mortos no teste de mutação. O que isso significa está explicado em [Qualidade e build](#12-qualidade-e-build).
- **Mensagens em português**: a API é em inglês, como manda o padrão .NET, e as mensagens de erro já vêm em pt-BR.

## Sumário

1. [Instalação](#1-instalação)
2. [Primeiro uso, passo a passo](#2-primeiro-uso-passo-a-passo)
3. [Como ler o resultado](#3-como-ler-o-resultado)
4. [Conceitos](#4-conceitos)
5. [Catálogo de regras](#5-catálogo-de-regras)
6. [Personalizando mensagens e códigos](#6-personalizando-mensagens-e-códigos)
7. [Cenários comuns](#7-cenários-comuns)
8. [Algoritmos de dígito verificador](#8-algoritmos-de-dígito-verificador)
9. [Texto, máscaras e LGPD](#9-texto-máscaras-e-lgpd)
10. [Vigência, tabelas e XML](#10-vigência-tabelas-e-xml)
11. [Arquitetura](#11-arquitetura)
12. [Qualidade e build](#12-qualidade-e-build)
13. [Normas consideradas](#13-normas-consideradas)
14. [Perguntas frequentes](#14-perguntas-frequentes)

---

## 1. Instalação

Depois da primeira release, instale pelo NuGet:

```bash
dotnet add package Maat.Core
```

Os outros módulos se instalam do mesmo jeito, e cada um já traz os pacotes de que depende. Por exemplo, `Maat.Tax` instala junto `Maat.Core`, `Maat.Rules` e `Maat.Identity`:

```bash
dotnet add package Maat.Rules
```

```bash
dotnet add package Maat.Identity
```

```bash
dotnet add package Maat.Tax
```

```bash
dotnet add package Maat.Labor
```

```bash
dotnet add package Maat.Finance
```

Enquanto o pacote não estiver publicado (ou para testar uma versão local), há duas outras formas de usar.

**Opção A: referenciar o projeto** (mais simples, para quem está na mesma solução).

```bash
dotnet add SeuProjeto.csproj reference caminho/para/Maat/src/Maat.Core/Maat.Core.csproj
```

**Opção B: gerar o pacote e usá-lo de uma pasta local.**

```bash
dotnet pack src/Maat.Core -c Release -o ./pacotes
```

```bash
dotnet add SeuProjeto.csproj package Maat.Core --source ./pacotes
```

Depois, no arquivo C#, basta **um único `using`**:

```csharp
using MaatLib;
```

> **Por que `MaatLib` e não `Maat`?** Para você escrever `Maat.For(this)`, nenhum namespace pode se chamar `Maat`. Se existisse, o C# encontraria o namespace antes da classe e o código não compilaria (erro CS0234). Por isso os namespaces começam com `MaatLib`, e o pacote continua se chamando `Maat.Core`.

---

## 2. Primeiro uso, passo a passo

Imagine um cadastro de colaborador. Queremos garantir que:

- o nome foi informado e tem até 100 letras;
- o CPF foi informado e é válido;
- o e-mail foi informado e tem formato válido;
- o salário é maior que zero e não passa do teto;
- se for pessoa jurídica, o CNPJ é obrigatório e válido;
- o endereço foi informado e tem CEP com 8 dígitos e cidade.

### Passo 1: escreva a classe e o método `Validate`

```csharp
using MaatLib;

public sealed class Employee : IValidatable<Employee>
{
    public string? Name { get; set; }
    public string? Cpf { get; set; }
    public string? Email { get; set; }
    public decimal Salary { get; set; }
    public decimal SalaryCap { get; set; }
    public bool IsCompany { get; set; }
    public string? Cnpj { get; set; }
    public Address? Address { get; set; }

    public Result<Employee> Validate() =>
        Maat.For(this)                                   // 1. comece pelo objeto
            .Field(x => x.Name)                              // 2. escolha o campo
                .Required("Informe o nome do colaborador.")  // 3. aplique as regras
                .MaxLength(100)
            .Field(x => x.Cpf)
                .Required("Informe o CPF do colaborador.")
                .Cpf("O CPF {value} não é válido.")
            .Field(x => x.Email)
                .Required()
                .Email()
            .Field(x => x.Salary)
                .Positive()                                  // sem texto: usa a mensagem padrão
                .LessThanOrEqual(x => x.SalaryCap, "O salário não pode passar de {compare}.")
            .Field(x => x.Cnpj)
                .When(x => x.IsCompany)                      // só vale para pessoa jurídica
                .Required()
                .Cnpj()
            .Field(x => x.Address)
                .Required()
                .SetContract(new AddressContract())          // valida o objeto filho
            .Validate();                                     // 4. execute
}
```

### Passo 2: escreva o contrato do objeto filho

Um **contrato** é um conjunto de regras reutilizável. Aqui ele valida o endereço:

```csharp
public sealed class Address
{
    public string? ZipCode { get; set; }
    public string? City { get; set; }
}

public sealed class AddressContract : Contract<Address>
{
    protected override IContractBuilder<Address> Define(IContractBuilder<Address> contract) =>
        contract
            .Field(x => x.ZipCode).Required().Length(8, "O CEP deve ter 8 dígitos.").IsNumber()
            .Field(x => x.City).Required();
}
```

### Passo 3: valide e veja o resultado

```csharp
var employee = new Employee
{
    Name = "Ana Souza",
    Cpf = "123.456.789-00",          // CPF inválido
    Email = "ana@empresa",            // e-mail sem domínio completo
    Salary = 0m,                      // salário zerado
    SalaryCap = 5000m,
    Address = new Address { ZipCode = "0131" },   // CEP curto e sem cidade
};

Result<Employee> result = employee.Validate();

foreach (var error in result.Errors)
{
    Console.WriteLine(error);
}
```

Saída:

```text
[MAAT.CPF.INVALID] Cpf: O CPF 123.456.789-00 não é válido.
[MAAT.EMAIL] Email: O campo Email deve ser um e-mail válido.
[MAAT.POSITIVE] Salary: O campo Salary deve ser maior que zero.
[MAAT.EXACT_LENGTH] Address.ZipCode: O CEP deve ter 8 dígitos.
[MAAT.REQUIRED] Address.City: O campo City é obrigatório.
```

Cada linha traz o **código** do erro (que o seu sistema usa para decidir o que fazer), o **campo** (com o caminho completo, como `Address.ZipCode`) e a **mensagem** para o usuário.

Com dados corretos, como `Cpf = "529.982.247-25"`, `Email = "ana.souza@empresa.com.br"`, `Salary = 3500m` e um endereço completo, `result.IsSuccess` é `true`.

---

## 3. Como ler o resultado

`Validate()` não lança exceção quando os dados estão errados. Ele devolve um `Result<T>`, que é **sucesso** (com o objeto) **ou falha** (com a lista de erros). Esse padrão se chama *Either*.

A forma mais segura de ler é com `Match`, que obriga você a tratar os dois casos:

```csharp
string mensagem = employee.Validate().Match(
    valid  => $"{valid.Name} foi validado.",
    errors => $"{errors.Count} erro(s): " + string.Join(" | ", errors.Select(e => e.Message)));

// Sucesso:            "Ana Souza foi validado."
// Salário acima do teto: "1 erro(s): O salário não pode passar de 5000."
```

Outras formas de ler:

| Membro | O que faz |
|---|---|
| `result.IsSuccess` / `result.IsFailure` | Indica o estado |
| `result.Value` | O objeto validado (lança exceção se for falha) |
| `result.Errors` | A lista de erros (lança exceção se for sucesso) |
| `result.TryGetValue(out var value)` / `result.TryGetErrors(out var errors)` | Leitura sem exceção |
| `result.GetValueOrDefault(padrao)` | O valor, ou o padrão em caso de falha |
| `result.Switch(onSuccess, onFailure)` | Executa uma ação para cada caso |
| `result.Map(f)` / `result.Bind(f)` | Transforma o valor ou encadeia outra operação, propagando a falha |

Cada `Error` tem quatro informações:

| Propriedade | Exemplo | Para que serve |
|---|---|---|
| `Code` | `MAAT.CPF.INVALID` | Código estável: use-o no ERP para decidir o que fazer |
| `Field` | `Address.ZipCode` | Caminho do campo com erro |
| `Message` | `O CEP deve ter 8 dígitos.` | Texto para o usuário |
| `Severity` | `Error`, `Warning` ou `Information` | Gravidade, para exibir ou registrar |

---

## 4. Conceitos

| Termo | Significado |
|---|---|
| **Contrato** | O conjunto de regras de um objeto, iniciado por `Maat.For(objeto)` ou escrito como uma classe `Contract<T>` |
| **Campo** | A propriedade escolhida em `.Field(x => x.Propriedade)` |
| **Regra** | Uma verificação, como `.Required()` ou `.Cpf()`. Cada uma tem código e mensagem padrão |
| **Result** | O retorno: sucesso com o objeto ou falha com os erros |
| **Placeholder** | Um marcador como `{field}` ou `{value}`, trocado pelo valor real na mensagem |

### Fluxo da validação

```mermaid
flowchart TD
    A["Maat.For(objeto)"] --> B[".Field(x => x.Campo)"]
    B --> C{"Condição When?"}
    C -- "falsa" --> G["Pula as regras seguintes do campo"]
    C -- "verdadeira ou sem When" --> D["Executa a próxima regra"]
    D -- "válida" --> E{"Há mais regras no campo?"}
    E -- "sim" --> D
    E -- "não" --> H{"Há mais campos?"}
    D -- "inválida" --> F["Registra Error: código, campo, mensagem<br/>e para este campo"]
    F --> M{"Modo FailFast?"}
    M -- "sim" --> R
    M -- "não (Accumulate)" --> H
    G --> H
    H -- "sim" --> B
    H -- "não" --> R{"Algum erro?"}
    R -- "não" --> S["Result.Success(objeto)"]
    R -- "sim" --> X["Result.Failure(erros)"]
```

Dois detalhes importantes:

1. **Cada campo para na primeira regra que falha.** Se o CPF está vazio, você recebe só "Informe o CPF", e não também "CPF inválido".
2. **Por padrão, todos os campos são verificados** (`ValidationMode.Accumulate`), para o usuário ver todos os problemas de uma vez.

### Result e Error

```mermaid
classDiagram
    class Result~T~ {
        +bool IsSuccess
        +bool IsFailure
        +T Value
        +ErrorCollection Errors
        +Match(onSuccess, onFailure)
        +Map(f) Result~TNew~
        +Bind(f) Result~TNew~
    }
    class ErrorCollection {
        +int Count
        +Item(int index) Error
        +Concat(other) ErrorCollection
    }
    class Error {
        +string Code
        +string? Field
        +string Message
        +Severity Severity
    }
    class Severity {
        <<enumeration>>
        Error
        Warning
        Information
    }
    Result~T~ --> ErrorCollection : em caso de falha
    ErrorCollection "1" --> "1..*" Error
    Error --> Severity
```

---

## 5. Catálogo de regras

Toda regra tem duas formas:

```csharp
.Regra(string? message = null, string? code = null)        // texto fixo, opcional
.Regra(Func<T, string> message, string? code = null)       // texto montado a partir do objeto
```

As regras são **tipadas pelo campo**: `Cpf()` só aparece para textos e `Positive()` só para números. Se você tentar `Cpf()` em um `decimal`, o projeto nem compila.

**Sobre valores nulos:** só `Required`, `NotNull` e `NotEmpty` recusam nulo. Todas as outras consideram nulo válido. Assim, `.Cnpj()` sozinho deixa o campo opcional (se vier, precisa ser válido), e `.Required().Cnpj()` o torna obrigatório.

### Presença

| Regra | Campos | Exemplo | Código | Mensagem padrão |
|---|---|---|---|---|
| `Required()` | texto | `.Field(x => x.Name).Required()` | `MAAT.REQUIRED` | O campo {field} é obrigatório. (recusa nulo, vazio e só espaços) |
| `Required()` | objeto, tipo anulável (`int?`, `DateTime?`) | `.Field(x => x.Address).Required()` | `MAAT.REQUIRED` | O campo {field} é obrigatório. |
| `NotNull()` | objeto, tipo anulável | `.Field(x => x.Address).NotNull()` | `MAAT.NOT_NULL` | O campo {field} não pode ser nulo. |
| `Null()` | objeto, tipo anulável | `.Field(x => x.EndDate).When(x => x.IsActive).Null()` | `MAAT.NULL` | O campo {field} deve ser nulo. |
| `NotEmpty()` | texto, coleção (mantém o tipo do campo) | `.Field(x => x.Items).NotEmpty()` | `MAAT.NOT_EMPTY` | O campo {field} não pode ser vazio. |
| `Empty()` | texto, coleção | `.Field(x => x.Notes).Empty()` | `MAAT.EMPTY` | O campo {field} deve ser vazio. |

### Comparação

Funcionam com números, datas e qualquer tipo de valor comparável, inclusive na versão anulável (`decimal?`, `DateTime?`). Todas aceitam um valor fixo ou **outro campo** do mesmo objeto.

| Regra | Exemplo | Código | Mensagem padrão |
|---|---|---|---|
| `GreaterThan(valor)` | `.Field(x => x.Age).GreaterThan(17)` | `MAAT.GREATER_THAN` | O campo {field} deve ser maior que {compare}. |
| `GreaterThanOrEqual(valor)` | `.Field(x => x.End).GreaterThanOrEqual(x => x.Start)` | `MAAT.GREATER_THAN_OR_EQUAL` | O campo {field} deve ser maior ou igual a {compare}. |
| `LessThan(valor)` | `.Field(x => x.Discount).LessThan(100m)` | `MAAT.LESS_THAN` | O campo {field} deve ser menor que {compare}. |
| `LessThanOrEqual(valor)` | `.Field(x => x.Salary).LessThanOrEqual(x => x.SalaryCap)` | `MAAT.LESS_THAN_OR_EQUAL` | O campo {field} deve ser menor ou igual a {compare}. |
| `Equal(valor)` | `.Field(x => x.Confirmation).Equal(x => x.Password)` | `MAAT.EQUAL` | O campo {field} deve ser igual a {compare}. |
| `NotEqual(valor)` | `.Field(x => x.NewPassword).NotEqual(x => x.OldPassword)` | `MAAT.NOT_EQUAL` | O campo {field} deve ser diferente de {compare}. |
| `Between(min, max)` | `.Field(x => x.Percent).Between(0m, 100m)` | `MAAT.BETWEEN` | O campo {field} deve estar entre {min} e {max}. |
| `Positive()` | `.Field(x => x.Amount).Positive()` | `MAAT.POSITIVE` | O campo {field} deve ser maior que zero. |
| `PositiveOrZero()` | `.Field(x => x.Stock).PositiveOrZero()` | `MAAT.POSITIVE_OR_ZERO` | O campo {field} não pode ser negativo. |
| `Negative()` | `.Field(x => x.Adjustment).Negative()` | `MAAT.NEGATIVE` | O campo {field} deve ser menor que zero. |

`Equal` e `NotEqual` funcionam com qualquer tipo; para textos, a comparação diferencia maiúsculas de minúsculas. Os limites de `Between` são inclusivos.

### Texto

| Regra | Exemplo | Código | Mensagem padrão |
|---|---|---|---|
| `IsNumber()` | `.Field(x => x.Quantity).IsNumber()` | `MAAT.NUMBER` | O campo {field} deve ser numérico. |
| `Length(min, max)` | `.Field(x => x.Name).Length(3, 100)` | `MAAT.LENGTH` | O campo {field} deve ter entre {min} e {max} caracteres. |
| `Length(n)` | `.Field(x => x.ZipCode).Length(8)` | `MAAT.EXACT_LENGTH` | O campo {field} deve ter exatamente {length} caracteres. |
| `MinLength(n)` | `.Field(x => x.Password).MinLength(8)` | `MAAT.MIN_LENGTH` | O campo {field} deve ter ao menos {min} caracteres. |
| `MaxLength(n)` | `.Field(x => x.Name).MaxLength(100)` | `MAAT.MAX_LENGTH` | O campo {field} deve ter no máximo {max} caracteres. |
| `Email()` | `.Field(x => x.Email).Email()` | `MAAT.EMAIL` | O campo {field} deve ser um e-mail válido. |
| `Matches(padrao)` | `.Field(x => x.Plate).Matches("^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$")` | `MAAT.MATCHES` | O campo {field} está em um formato inválido. |

`IsNumber` aceita sinal opcional e ponto decimal (`-12.50`), sem separador de milhar, em qualquer cultura. `Email` verifica só o formato, não se a caixa postal existe. `Matches` usa expressão regular .NET, com tempo limite de 1 segundo.

### Documentos

| Regra | Exemplo | Código | Mensagem padrão |
|---|---|---|---|
| `Cpf()` | `.Field(x => x.Cpf).Cpf()` | `MAAT.CPF.INVALID` | O CPF {value} não é válido. |
| `Cnpj()` | `.Field(x => x.Cnpj).Cnpj()` | `MAAT.CNPJ.INVALID` | O CNPJ {value} não é válido. |

As duas aceitam o valor com ou sem máscara (`529.982.247-25` ou `52998224725`) e recusam sequências repetidas como `111.111.111-11`. `Cnpj()` já aceita o **CNPJ alfanumérico** (`12.ABC.345/01DE-35`), que começa a ser emitido em julho de 2026.

### Objetos filhos e regras próprias

| Regra | Exemplo | Código |
|---|---|---|
| `SetContract(contrato)` | `.Field(x => x.Address).SetContract(new AddressContract())` | os do contrato filho, com o campo prefixado (`Address.City`) |
| `Must(predicado)` | `.Field(x => x.BirthDate).Must(d => d <= DateTime.Today)` | `MAAT.PREDICATE.INVALID` (mensagem: O campo {field} é inválido.) |

> `Must` é uma **válvula de escape** para regras de negócio que não têm regra nomeada. Sempre que existir uma regra pronta, prefira a regra pronta, que tem código estável e mensagem padrão.

---

## 6. Personalizando mensagens e códigos

### Placeholders

Use estes marcadores em qualquer mensagem. Eles são preenchidos com cultura invariante (ponto como separador decimal):

| Placeholder | Valor | Disponível em |
|---|---|---|
| `{field}` | Nome do campo (ou o definido em `WithName`) | todas as regras |
| `{value}` | Valor informado | todas as regras |
| `{compare}` | Valor de comparação | `GreaterThan`, `LessThan`, `Equal` e afins |
| `{min}` / `{max}` | Limites | `Between`, `Length`, `MinLength`, `MaxLength` |
| `{length}` | Tamanho exigido (ou o atual, em `Length(min, max)`) | `Length` |

### Todas as formas de personalizar

```csharp
var person = new Person { Name = "", Salary = -10m };

var result = Maat.For(person)
    .Field(x => x.Name)
        .Required()
        .WithName("nome completo")                    // muda o {field}, não o caminho do erro
    .Field(x => x.Salary)
        .Positive(x => $"O salário de {x.Name} precisa ser positivo, mas veio {x.Salary}.", "RH001")
        .WithSeverity(Severity.Warning)              // gravidade da regra anterior
    .Validate();

// result.Errors[0].Message  -> "O campo nome completo é obrigatório."
// result.Errors[1].Code     -> "RH001"
// result.Errors[1].Severity -> Severity.Warning
```

`WithMessage` e `WithCode` trocam a mensagem e o código da **regra imediatamente anterior**:

```csharp
Maat.For(new Person { Name = "Al" })
    .Field(x => x.Name).MinLength(3).WithMessage("O nome precisa de {min} letras ou mais.").WithCode("RH010")
    .Validate();

// [RH010] Name: O nome precisa de 3 letras ou mais.
```

### Mensagens da empresa para todo o sistema

Com um `IMessageProvider`, você troca as mensagens padrão pelo código, sem mexer em cada regra. O `DictionaryMessageProvider` já vem pronto:

```csharp
var messages = new DictionaryMessageProvider(new Dictionary<string, string>
{
    ["MAAT.REQUIRED"] = "Por favor, preencha o campo {field}.",
});

Maat.For(new Person(), messages).Field(x => x.Name).Required().Validate();
// Por favor, preencha o campo Name.
```

A mensagem final é escolhida nesta ordem:

1. a mensagem escrita na própria regra (ou em `WithMessage`);
2. a mensagem do `IMessageProvider`;
3. a mensagem padrão da regra.

---

## 7. Cenários comuns

### Regras condicionais com `When`

`When` vale para as regras **seguintes** do mesmo campo. Várias condições se somam (todas precisam ser verdadeiras).

```csharp
.Field(x => x.Cnpj)
    .When(x => x.IsCompany)   // só pessoa jurídica
    .Required()
    .Cnpj()
```

Com `IsCompany = true` e `Cnpj` vazio, o erro é `[MAAT.REQUIRED] Cnpj: O campo Cnpj é obrigatório.`. Com `Cnpj = "12.ABC.345/01DE-35"`, a validação passa.

### Comparar com outro campo

Passe uma função que lê o outro campo. O valor dele aparece em `{compare}`:

```csharp
.Field(x => x.Salary)
    .LessThanOrEqual(x => x.SalaryCap, "O salário não pode passar de {compare}.")
// O salário não pode passar de 5000.
```

### Regra própria com `Must`

```csharp
Maat.For(person)
    .Field(x => x.BirthDate)
        .Must(date => date <= DateTime.Today, "A data de nascimento não pode estar no futuro.", "RH002")
    .Validate();

// [RH002] BirthDate: A data de nascimento não pode estar no futuro.
```

`Must` também aceita uma função com o objeto inteiro: `.Must((x, valor) => valor <= x.Limite)`.

### Parar no primeiro erro (`FailFast`)

```csharp
var builder = Maat.For(new Person { Name = null, Salary = 0m })
    .Field(x => x.Name).Required()
    .Field(x => x.Salary).Positive();

builder.Validate();                          // 2 erros (padrão: Accumulate)
builder.Validate(ValidationMode.FailFast);   // 1 erro: para no primeiro campo com problema
```

Use `Accumulate` em formulários (o usuário vê tudo) e `FailFast` em processamento em lote (economiza tempo).

### Juntar vários resultados

`Result.Combine` junta resultados e **acumula todos os erros**:

```csharp
Result<Unit> all = Result.Combine(
    Maat.For(new Person()).Field(x => x.Name).Required().Validate().Map(_ => Unit.Value),
    Maat.For(new Address()).Field(x => x.City).Required().Validate().Map(_ => Unit.Value));
// all.Errors.Count == 2

Result<string> label = Result.Combine(Result.Success("Ana"), Result.Success(30), (name, age) => $"{name}, {age} anos");
// label.Value == "Ana, 30 anos"
```

Há versões de `Combine` para 2 a 8 resultados.

### Outras formas de organizar

| Tipo | Quando usar |
|---|---|
| `IValidatable<T>` | O próprio objeto sabe se validar (`employee.Validate()`), como no passo a passo |
| `Contract<T>` | Regras reutilizáveis de um tipo, usadas em `SetContract` ou sozinhas: `new AddressContract().Validate(address)` |
| `IValidationRule<T>` + `CompositeValidator<T>` | Regras independentes, uma por classe, executadas juntas e com todos os erros acumulados |
| `IValidator<TEntrada, TSaida>` | Qualquer validador que transforma uma entrada em uma saída validada |

---

## 8. Algoritmos de dígito verificador

Namespace `MaatLib.Algorithms`. Todos devolvem `Result<char>`: o dígito, ou a falha `MAAT.ALGORITHM.EMPTY_INPUT` (entrada vazia) ou `MAAT.ALGORITHM.NON_DIGIT` (caractere que não é dígito).

```csharp
using MaatLib.Algorithms;

// Primeiro dígito do CPF 529.982.247-25
Modulo11.ComputeDigit("529982247", WeightSequence.Descending(2), Modulo11Policy.Complement());   // '2'

// Segundo dígito do CNPJ 11.222.333/0001-81
Modulo11.ComputeDigit("1122233300018", WeightSequence.Cyclic(2, 9), Modulo11Policy.Complement()); // '1'

Modulo10.ComputeGtinDigit("789835741001");   // '5'  (código de barras GTIN-13)
Luhn.ComputeDigit("7992739871");              // '3'  (cartões e ISIN)
Crc16Ccitt.ComputeHex("123456789");           // "29B1" (CRC do QR Code Pix)
```

| Peça | Opções |
|---|---|
| `WeightSequence` | `Descending(ultimo)` (CPF), `Cyclic(min, max)` (CNPJ, NF-e, boleto), `Ascending(primeiro)` (título de eleitor), `Explicit(pesos)` (PIS) |
| `Modulo11Policy` | `Complement()` (resto 0 ou 1 vira 0), `Complement('1', '1')` (boleto), `Complement('X', '0')`, `Remainder()` |
| `Modulo10` | `ComputeDigit` (pesos 2 e 1, FEBRABAN/Luhn) e `ComputeGtinDigit` (pesos 3 e 1, GS1) |
| `Modulo7` | `ComputeDigit(digitos, pesos, CheckDigitMode.Remainder ou Complement)` |
| `Crc16Ccitt` | `Compute(bytes)`, `Compute(texto)` e `ComputeHex(texto)` |

---

## 9. Texto, máscaras e LGPD

Namespace `MaatLib.Text`.

```csharp
using MaatLib.Text;

Normalizer.DigitsOnly("529.982.247-25");            // "52998224725"
Normalizer.AlphanumericOnly("12.abc.345/01de-35");  // "12ABC34501DE35"
Normalizer.RemoveAccents("João Conceição");         // "Joao Conceicao"
Normalizer.IsRepeatedSequence("11111111111");       // true

Masker.Apply("52998224725", "000.000.000-00");      // Success("529.982.247-25")
Masker.Apply("123", "000.000.000-00");              // Failure: MAAT.MASK.MISMATCH

// Ocultação para a LGPD: mantém o começo e o fim, preservando a pontuação
Masker.Redact("529.982.247-25", 3, 2);              // "529.***.***-25"
Masker.Redact("ana.souza@empresa.com.br", 2, 12);   // "an*.*****@empresa.com.br"
```

Na máscara, `0` aceita um dígito, `A` aceita uma letra, `*` aceita letra ou dígito, e qualquer outro caractere é copiado. A ocultação segue o princípio da necessidade da LGPD (Lei 13.709/2018, art. 6º, III).

---

## 10. Vigência, tabelas e XML

### Vigência (`MaatLib.Time`)

Alíquotas, leiautes e tabelas mudam com o tempo. `VersionedTable` guarda cada valor com sua vigência e recusa vigências sobrepostas já na criação:

```csharp
using MaatLib.Time;

var rates = new VersionedTable<string, decimal>(new[]
{
    new VersionedEntry<string, decimal>("CBS", new Validity(new DateTime(2026, 1, 1), new DateTime(2026, 12, 31)), 0.009m),
    new VersionedEntry<string, decimal>("CBS", new Validity(new DateTime(2027, 1, 1)), 0.088m),
});

rates.Get("CBS", new DateTime(2026, 6, 15));   // Success(0.009)
rates.Get("CBS", new DateTime(2030, 1, 1));    // Success(0.088)
rates.Get("CBS", new DateTime(2025, 12, 31));  // Failure: "Nenhum valor vigente para a chave CBS em 2025-12-31."
```

Para obter a data atual, receba um `IClock` no construtor e use `SystemClock.Instance` em produção. Assim os testes podem usar uma data fixa.

### Tabelas de domínio (`MaatLib.Tables`)

```csharp
using MaatLib.Tables;

const string csv = "# fonte: IBGE\n# data: 2026-01-01\nsigla;nome\nSP;São Paulo\nRJ;Rio de Janeiro\n";
CsvTable table = EmbeddedCsvReader.Parse(csv).Value;

table.Metadata["fonte"];     // "IBGE"
table.IndexOf("nome");       // 1

var states = new InMemoryTable<string, string>(table.Rows.Select(row => new KeyValuePair<string, string>(row[0], row[1])));
states.Get("RJ");            // Success("Rio de Janeiro")
states.Get("MG");            // Failure: "A chave MG não existe na tabela."
```

- `EmbeddedCsvReader.Read(assembly, nomeDoRecurso)` lê CSV embutido no assembly (UTF-8, separador `;`, aspas como no RFC 4180, metadados em linhas `# chave: valor`).
- `ITableProvider` permite que o ERP forneça tabelas mais novas sem atualizar a biblioteca: `new FallbackTableProvider(provedorDoErp, new EmbeddedTableProvider(assembly, "Prefixo"))`.

### XML (`MaatLib.Xml`)

```csharp
using MaatLib.Xml;

var validator = new XmlSchemaValidator(typeof(MinhaClasse).Assembly, "MeuProjeto.Schemas.pessoa.xsd");
Result<Unit> result = validator.Validate(xml);
// Cada violação vira um erro MAAT.XML.SCHEMA_VIOLATION com "Linha X, coluna Y: ..."
// XML ilegível ou com DTD vira MAAT.XML.MALFORMED
```

Os XSD são carregados uma única vez e a instância pode ser compartilhada entre threads. A verificação de assinatura digital (`IXmlSignatureVerifier`) e as consultas externas (`IAsyncQuery<TRequest, TResponse>`) são só interfaces: o ERP fornece a implementação, para que a biblioteca continue sem dependências.

### Todos os códigos de erro do Núcleo

| Código | Quando |
|---|---|
| `MAAT.REQUIRED` ... `MAAT.CNPJ.INVALID` | Regras do [catálogo](#5-catálogo-de-regras) |
| `MAAT.PREDICATE.INVALID` | `Must` não satisfeito |
| `MAAT.ALGORITHM.EMPTY_INPUT` / `MAAT.ALGORITHM.NON_DIGIT` | Entrada inválida para um algoritmo |
| `MAAT.MASK.MISMATCH` | Valor incompatível com a máscara |
| `MAAT.VALIDITY.NOT_FOUND` | Sem valor vigente na data |
| `MAAT.TABLE.KEY_NOT_FOUND` | Chave inexistente na tabela |
| `MAAT.CSV.RESOURCE_NOT_FOUND`, `MAAT.CSV.MISSING_HEADER`, `MAAT.CSV.COLUMN_COUNT_MISMATCH`, `MAAT.CSV.UNTERMINATED_QUOTE` | Problemas no CSV |
| `MAAT.XML.MALFORMED` / `MAAT.XML.SCHEMA_VIOLATION` | XML ilegível ou fora do esquema |

---

## 11. Arquitetura

```mermaid
flowchart LR
    subgraph Core["Maat.Core"]
        direction TB
        Entry["MaatLib<br/>Maat.For, regras, Result, Error"]
        Fluent["MaatLib.Fluent<br/>IFieldRule, RuleOutcome"]
        Alg["MaatLib.Algorithms<br/>Módulos 11, 10, 7, Luhn, CRC16"]
        Txt["MaatLib.Text<br/>Normalizer, Masker"]
        Time["MaatLib.Time<br/>Validity, VersionedTable"]
        Tab["MaatLib.Tables<br/>CSV, tabelas de domínio"]
        Xml["MaatLib.Xml<br/>Validação por XSD"]
        Qry["MaatLib.Queries<br/>Portas assíncronas"]
        Entry --> Fluent
        Entry --> Alg
        Entry --> Txt
    end
    Gen["Maat.Rules<br/>Validações genéricas"] --> Core
    Id["Maat.Identity<br/>Cadastros e identificação"] --> Gen
    Id --> Core
    Tax["Maat.Tax<br/>Fiscal e tributário"] --> Id
    Tax --> Gen
    Tax --> Core
    Labor["Maat.Labor<br/>Trabalhista e previdenciário"] --> Id
    Labor --> Gen
    Labor --> Core
    Fin["Maat.Finance<br/>Financeiro e pagamentos"] --> Id
    Fin --> Gen
    Fin --> Core
    Dom["Prompts 6 a 14<br/>saúde, logística..."] --> Fin
    Dom --> Labor
    Dom --> Tax
    Dom --> Id
    Dom --> Gen
    Dom --> Core
    ERP["ERP"] --> Dom
    ERP --> Core
```

Princípios que todos os módulos seguem (detalhes em [docs/architecture.md](docs/architecture.md)):

- **Uma classe por regra** e regras novas entram como classes novas, sem alterar as existentes (SOLID).
- **Tudo devolve `Result<T>`.** Exceção só para erro de programação, como passar `null` onde não pode.
- **Imutável e thread-safe**: a mesma instância pode ser usada por várias threads.
- **Sem dependências externas**: o que exigiria pacote vira uma interface (porta).

### Criando uma regra nova

1. Crie uma classe `internal sealed` que implementa `IFieldRule<T, TField>`, com `Code`, `DefaultMessage` e `Evaluate`.
2. Exponha a regra com um método de extensão em `IRuleBuilder<T, TField>`, com as duas sobrecargas de mensagem.
3. Teste valores válidos, inválidos e os limites, verificando sempre o código de erro exato.

O exemplo abaixo precisa de `using MaatLib.Fluent;` (onde ficam `IFieldRule` e `RuleOutcome`) e `using MaatLib.Text;`.

```csharp
internal sealed class CepRule<T> : IFieldRule<T, string?>
{
    internal static CepRule<T> Instance { get; } = new CepRule<T>();
    public string Code => "MAAT.CEP.INVALID";
    public string DefaultMessage => "O CEP {value} não é válido.";
    public RuleOutcome Evaluate(T instance, string? value) =>
        value is null || Normalizer.DigitsOnly(value).Length == 8 ? RuleOutcome.Valid : RuleOutcome.Invalid();
}

public static class CepRuleExtensions
{
    public static IRuleBuilder<T, string?> Cep<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null) =>
        (builder ?? throw new ArgumentNullException(nameof(builder))).AddRule(CepRule<T>.Instance, message, code);

    public static IRuleBuilder<T, string?> Cep<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null) =>
        (builder ?? throw new ArgumentNullException(nameof(builder))).AddRule(CepRule<T>.Instance, message, code);
}
```

---

## 12. Qualidade e build

O jeito mais simples é rodar o script, que faz tudo e falha se algum limite não for atingido:

```bash
./build.sh
```

No Windows, use `build.ps1`. Para rodar cada etapa separadamente:

**Compilar** os dois alvos (`netstandard2.0` e `net8.0`), sem nenhum aviso:

```bash
dotnet build Maat.sln -c Release
```

**Testar com cobertura mínima de 100%** de linha, branch e método:

```bash
dotnet test tests/Maat.Core.Tests -p:CollectCoverage=true -p:Threshold=100 -p:ThresholdType=line%2cbranch%2cmethod
```

Cada módulo tem o próprio projeto de teste, que mede só a cobertura do módulo. Para os outros módulos, troque o caminho por `tests/Maat.Rules.Tests`, `tests/Maat.Identity.Tests`, `tests/Maat.Tax.Tests`, `tests/Maat.Labor.Tests` ou `tests/Maat.Finance.Tests`.

> Use `%2c` no lugar das vírgulas. No zsh (terminal padrão do Mac), a vírgula literal quebra o parâmetro.

**Teste de mutação** com o Stryker.NET:

```bash
cd tests/Maat.Core.Tests && dotnet tool restore && dotnet stryker
```

O mesmo comando vale em `tests/Maat.Rules.Tests`, `tests/Maat.Identity.Tests`, `tests/Maat.Tax.Tests`, `tests/Maat.Labor.Tests` e `tests/Maat.Finance.Tests`.

O teste de mutação altera o código de propósito (troca `>` por `>=`, apaga uma linha, inverte uma condição) e confere se algum teste falha. Cada alteração é um "mutante", e um mutante "morto" é aquele que os testes detectaram. Com 100% de mutantes mortos, nenhuma alteração passa despercebida pelos testes. O relatório fica em `tests/Maat.Core.Tests/StrykerOutput/<data>/reports/mutation-report.html`.

### Pipeline no GitHub

| Workflow | Quando roda | O que faz |
|---|---|---|
| `ci.yml` | push e pull request na `main`, ou manualmente | Restore travado pelos `packages.lock.json`; build sem avisos e testes com 100% de cobertura em Linux, Windows e macOS; envio da cobertura ao Codecov; Stryker com 100% de mutantes mortos, um job por módulo (com resumo na página da execução e publicação no dashboard a cada push); pacotes NuGet de pré-visualização de todos os módulos como artefato |
| `release.yml` | tag `vX.Y.Z` ou `vX.Y.Z-sufixo` | Confere a tag e se ela está na `main`; roda o `build.sh` completo (100% de cobertura e de mutantes mortos) com a versão da tag; empacota todos os projetos `Maat*`; publica no NuGet por Trusted Publishing (OIDC, sem API key) e cria a GitHub Release com notas automáticas. Veja [Como publicar uma release](#como-publicar-uma-release) |
| `codeql.yml` | push, pull request e toda segunda-feira | Análise de segurança e qualidade do código C# |
| `dependabot.yml` | semanal | Atualiza pacotes de teste, actions e SDK do .NET |

Os workflows têm permissões mínimas (só leitura, exceto onde é preciso escrever), tempo limite por job e cancelamento de execuções antigas no mesmo pull request.

Os exemplos deste README são testados em `tests/Maat.Core.Tests/Documentation/`, os do README do `Maat.Rules` em `tests/Maat.Rules.Tests/Documentation/`, os do `Maat.Identity` em `tests/Maat.Identity.Tests/Documentation/`, os do `Maat.Tax` em `tests/Maat.Tax.Tests/Documentation/`, os do `Maat.Labor` em `tests/Maat.Labor.Tests/Documentation/` e os do `Maat.Finance` em `tests/Maat.Finance.Tests/Documentation/`. Se um exemplo deixar de funcionar, o build acusa.

### Como publicar uma release

A publicação no [nuget.org](https://www.nuget.org/packages/Maat.Core) é feita só pelo workflow `release.yml`, disparado por uma tag de versão. Ninguém publica da própria máquina e não existe API key guardada: o GitHub Actions gera um token OIDC, a action `NuGet/login` troca esse token por uma chave temporária (válida por cerca de uma hora) e o pacote é enviado com ela.

**Pré-requisito (uma vez só).** No nuget.org, em *Trusted Publishing*, a conta `marlonreis` precisa ter uma política ativa com:

| Campo | Valor |
|---|---|
| Publisher | GitHub Actions |
| Repository Owner | `MarlonReis` |
| Repository | `Maat` |
| Workflow | `release.yml` |
| Pacotes | `Maat*` |

> Se o arquivo `release.yml` for renomeado ou movido, ou se um pacote novo não começar com `Maat`, a política deixa de valer e o push é recusado.

**Passo a passo.**

1. Garanta que a `main` está verde no CI. As notas da GitHub Release são geradas a partir dos pull requests e commits desde a tag anterior, então mensagens no padrão Conventional Commits deixam as notas legíveis.
2. Escolha a versão seguindo o [versionamento semântico](https://semver.org/lang/pt-BR/): `MAJOR` para quebra de compatibilidade, `MINOR` para funcionalidade nova, `PATCH` para correção.
3. Crie a tag a partir da `main` e envie:

   ```bash
   git switch main && git pull
   git tag -a v0.1.0 -m "Maat 0.1.0"
   git push origin v0.1.0
   ```

4. Acompanhe a execução em *Actions > Release*. Ela:
   1. confere se a tag é uma versão semântica válida e se o commit está na `main`;
   2. roda o `build.sh` com a versão da tag (build sem avisos, 100% de cobertura e 100% de mutantes mortos);
   3. empacota todos os projetos empacotáveis da solução (`dotnet pack Maat.sln`) e confere se todos se chamam `Maat*` e estão na versão da tag;
   4. faz o login no NuGet por OIDC e publica os `.nupkg` e os símbolos `.snupkg`;
   5. cria a GitHub Release com os pacotes anexados e notas automáticas.
5. O pacote aparece no nuget.org em alguns minutos (a indexação na busca pode levar mais).

**Pré-releases.** Uma tag com sufixo, como `v0.2.0-rc.1` ou `v0.2.0-beta.2`, gera um pacote de pré-release no NuGet e uma GitHub Release marcada como *pre-release*.

**Se algo der errado.**

- Se o build, a cobertura ou a mutação falharem, nada é publicado. Corrija na `main`, apague a tag (`git push origin :refs/tags/v0.1.0` e `git tag -d v0.1.0`) e crie de novo.
- Uma versão já publicada no NuGet não pode ser sobrescrita. Se o push falhou no meio, rodar o workflow de novo é seguro (`--skip-duplicate`); se a versão saiu com defeito, despublique-a (*unlist*) no nuget.org e lance a próxima `PATCH`.
- Erro `403` ou de login no passo do NuGet quase sempre é a política de Trusted Publishing: confira dono, repositório, nome do workflow e o padrão `Maat*`.

### Como ativar os badges

Os badges apontam para o repositório `MarlonReis/Maat`. Em um fork, troque esse caminho no topo deste README e em `tests/Maat.Core.Tests/stryker-config.json`. Depois, configure cada serviço:

| Badge | O que fazer |
|---|---|
| **CI** e **CodeQL** | Publique o repositório no GitHub. Os workflows `ci.yml` e `codeql.yml` rodam sozinhos a cada push e pull request na `main`. |
| **Codecov** | Entre em [codecov.io](https://codecov.io) com a conta do GitHub, ative o repositório e salve o token como o segredo `CODECOV_TOKEN` em *Settings > Secrets and variables > Actions*. O CI já envia o `coverage.cobertura.xml`. |
| **Mutation score** | Entre em [dashboard.stryker-mutator.io](https://dashboard.stryker-mutator.io) com a conta do GitHub, habilite o repositório, copie a API key e salve-a como o segredo `STRYKER_DASHBOARD_API_KEY`. Com o segredo, o `build.sh` publica o resultado a cada push. |
| **NuGet** e **downloads** | Em [nuget.org](https://www.nuget.org), em *Trusted Publishing*, crie uma política com Repository Owner `MarlonReis`, Repository `Maat`, Workflow `release.yml` e pacotes `Maat*`. Não é preciso guardar API key: o `release.yml` troca o token OIDC do GitHub por uma chave temporária. Depois, siga [Como publicar uma release](#como-publicar-uma-release). |
| **Badges estáticos** (testes, cobertura, mutação, plataformas) | Não precisam de configuração. Atualize os números quando eles mudarem. Depois que o Codecov e o dashboard do Stryker estiverem ativos, os badges dinâmicos mostram os mesmos dados ao vivo e os estáticos de cobertura e mutação podem ser removidos. |

---

## 13. Normas consideradas

| Item | Norma ou leiaute |
|---|---|
| CPF | IN RFB 2.172/2024 (módulo 11, pesos 10 a 2 e 11 a 2) |
| CNPJ numérico e alfanumérico | IN RFB 2.119/2022 e IN RFB 2.229/2024 (módulo 11, pesos 2 a 9, letras valem o código ASCII menos 48) |
| Chave de acesso NF-e, NFC-e, CT-e e MDF-e | MOC NF-e 7.0, leiaute 4.00 (módulo 11) |
| Boleto | FEBRABAN, código de barras e linha digitável (módulos 10 e 11) |
| GTIN | GS1 General Specifications, seção 7.9 (módulo 10, pesos 3 e 1) |
| ISIN e cartões | ISO 6166 e ISO/IEC 7812-1 (Luhn) |
| BR Code Pix | Manual de Padrões para Iniciação do Pix (BACEN) e EMV QRCPS (CRC-16/CCITT-FALSE) |
| Ocultação de dados | LGPD, Lei 13.709/2018, art. 6º, III |

As normas, leiautes e tabelas de cada módulo, com a versão e a data de referência dos dados, estão no README do módulo: [Maat.Rules](src/Maat.Rules/README.md#10-normas-e-referências), [Maat.Identity](src/Maat.Identity/README.md#10-normas-e-referências), [Maat.Tax](src/Maat.Tax/README.md#10-normas-e-fontes), [Maat.Labor](src/Maat.Labor/README.md#11-normas-e-fontes) e [Maat.Finance](src/Maat.Finance/README.md#12-normas-e-versões).

---

## 14. Perguntas frequentes

**Qual pacote devo instalar?**
O do assunto que você vai validar, consultando a [tabela de módulos](#maat). Para CPF, CNPJ e CEP como objetos de valor, `Maat.Identity`; para NF-e, ICMS e Simples Nacional, `Maat.Tax`; para eSocial, INSS e FGTS, `Maat.Labor`. Cada pacote já traz o Núcleo e os módulos que usa, e um único `using MaatLib;` libera as regras fluentes de todos os pacotes instalados.

**A validação lança exceção quando os dados estão errados?**
Não. Dados errados viram erros dentro do `Result`. Exceções só acontecem por erro de programação, como `Maat.For(null)` ou `Length(-1)`.

**Como deixo um campo opcional, mas validado quando vier preenchido?**
Use só a regra, sem `Required`: `.Field(x => x.Cnpj).Cnpj()`. Nulo passa, e um valor preenchido precisa ser válido.

**Por que recebi só um erro para o CPF, se ele estava vazio e inválido?**
Cada campo para na primeira regra que falha. Se `Required` falhou, `Cpf` não é executado.

**Como traduzo ou padronizo as mensagens para todo o sistema?**
Crie um `DictionaryMessageProvider` (ou implemente `IMessageProvider`) e passe em `Maat.For(objeto, provedor)`.

**Posso confiar no texto da mensagem para tomar decisões no código?**
Não. Use o `Code` (como `MAAT.CPF.INVALID`), que é estável. O texto pode mudar ou ser personalizado.

**O `Cnpj()` aceita o CNPJ com letras?**
Sim. Ele aceita o CNPJ numérico e o alfanumérico, com ou sem máscara, inclusive com letras minúsculas.

**Preciso usar `Must` para alguma coisa comum?**
Normalmente não. Procure primeiro no [catálogo](#5-catálogo-de-regras). `Must` é para regras específicas do seu negócio.

**Onde está o prompt usado para gerar esta documentação?**
Em [docs/prompts/documentacao-modulo.md](docs/prompts/documentacao-modulo.md). Ele serve para documentar os próximos módulos no mesmo padrão.
