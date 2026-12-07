# Maat.Rules

Validações genéricas da Maat: as regras que todo sistema precisa e que não dependem de um documento ou leiaute fiscal específico, como tamanho de coleção, formato de URL, idade mínima, senha forte, conversão de texto em número e composição de regras com "ou" e "não". O módulo estende a API fluente do [Maat.Core](../Maat.Core/README.md) (`Maat.For(this).Field(...)`), e os módulos de domínio (Receita, SEFAZ, eSocial...) se apoiam nele.

- Alvos: `netstandard2.0` e `net8.0`, compilado em C# 8.
- Zero dependências: só a BCL e o `Maat.Core`.
- 100% de cobertura de linha, branch e método e 100% de mutantes mortos (Stryker.NET, nível `Complete`).
- Cerca de 190 regras em 11 áreas, cada uma com código de erro estável `MAAT.<AREA>.<MOTIVO>` e mensagem padrão em pt-BR.
- Nenhuma regra usa a cultura da thread: datas, números e textos têm cultura ou formato explícito.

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

Referencie o pacote (ele traz o `Maat.Core` junto):

```bash
dotnet add package Maat.Rules
```

Dentro deste repositório, use a referência de projeto:

```xml
<ProjectReference Include="..\..\src\Maat.Rules\Maat.Rules.csproj" />
```

Um único `using MaatLib;` traz `Maat.For` e todas as regras, porque as classes de extensão do módulo ficam no namespace `MaatLib`, junto com as do Núcleo. Os tipos de apoio ficam em namespaces por área e só são necessários quando você os cita:

| Namespace | Tipos |
|---|---|
| `MaatLib.Rules` | Códigos de erro (`StringErrorCodes`, `DateErrorCodes`...) |
| `MaatLib.Rules.Conversion` | `Converters` e `IValueConverter<TTarget>` |
| `MaatLib.Rules.Security` | `PasswordOptions` e `FileType` |
| `MaatLib.Rules.Dates` | `DateFormats` |
| `MaatLib.Rules.Numbers` | `IntegerType` |
| `MaatLib.Rules.Collections` | `SortDirection` |
| `MaatLib.Rules.Formats` | `GuidFormats` |

> **Por que `MaatLib` e não `Maat`?** Para `Maat.For(this)` compilar, nenhum namespace pode se chamar `Maat`: o C# encontraria o namespace antes da classe. O pacote e o assembly continuam se chamando `Maat.Rules`.

## 2. Primeiro uso, passo a passo

### Passo 1: descreva as regras do objeto

Um formulário de cadastro com login, senha, site opcional, quantidade digitada como texto, data de nascimento e etiquetas:

```csharp
using System;
using System.Collections.Generic;
using System.Globalization;
using MaatLib;
using MaatLib.Rules.Conversion;
using MaatLib.Rules.Security;
using MaatLib.Time;

public sealed class SignUpForm : IValidatable<SignUpForm>
{
    private readonly IClock clock;

    public SignUpForm() : this(SystemClock.Instance) { }

    public SignUpForm(IClock clock) => this.clock = clock;

    public string? Login { get; set; }
    public string? Password { get; set; }
    public string? ConfirmPassword { get; set; }
    public string? Website { get; set; }
    public string? Quantity { get; set; }
    public DateTime BirthDate { get; set; }
    public IReadOnlyList<string>? Tags { get; set; }

    public Result<SignUpForm> Validate() =>
        Maat.For(this)
            .Field(x => x.Login).Required().Slug().MaxLength(20)
            .Field(x => x.Password).Required().StrongPasswordExcludingUser(PasswordOptions.Default, x => x.Login)
            .Field(x => x.ConfirmPassword).EqualTo(x => x.Password)
            .Field(x => x.Website).Optional().Url()
            .Field(x => x.Quantity).Required().ConvertTo(Converters.Int32(CultureInfo.InvariantCulture)).GreaterThan(0)
            .Field(x => x.BirthDate).MinAge(18, clock)
            .Field(x => x.Tags).MaxCount(3).Unique()
            .Validate();
}
```

O que cada linha faz:

- `Required`, `MaxLength`, `GreaterThan` e `Must` vêm do Núcleo; as demais vêm deste módulo. Todas se encadeiam do mesmo jeito.
- `Optional()` faz as regras seguintes do campo valerem só quando há algo digitado: nulo, `""` e `"  "` passam.
- `ConvertTo(...)` converte o texto e troca o tipo das regras seguintes: depois dele, `GreaterThan(0)` compara um `int`.
- `MinAge(18, clock)` recebe o relógio (`IClock`). Em produção use `SystemClock.Instance`; nos testes, um relógio fixo.

### Passo 2: valide e leia o resultado

`Validate()` devolve um `Result<SignUpForm>`: ou o próprio objeto (sucesso), ou a lista de erros (falha).

```csharp
var form = new SignUpForm
{
    Login = "Ana Souza",
    Password = "anasouza",
    ConfirmPassword = "ana",
    Website = "ftp://ana.dev",
    Quantity = "dez",
    BirthDate = new DateTime(2010, 5, 20),
    Tags = new[] { "erp", "fiscal", "erp" },
};

foreach (var error in form.Validate().Errors)
{
    Console.WriteLine(error);
}
```

Saída (com hoje em 02/12/2026):

```text
[MAAT.FORMAT.SLUG] Login: O campo Login deve conter apenas letras minúsculas, dígitos e hifens entre palavras.
[MAAT.SECURITY.STRONG_PASSWORD] Password: A senha em Password é fraca: deve ter uma letra maiúscula.
[MAAT.COMPARE.EQUAL_TO] ConfirmPassword: O campo ConfirmPassword deve ser igual ao campo Password.
[MAAT.FORMAT.URL] Website: O campo Website deve ser uma URL absoluta com um destes esquemas: http, https.
[MAAT.CONVERT.INVALID] Quantity: O campo Quantity não pode ser convertido para Int32.
[MAAT.DATE.MIN_AGE] BirthDate: A idade em BirthDate deve ser de pelo menos 18 anos.
[MAAT.COLLECTION.UNIQUE] Tags: O campo Tags não pode ter itens repetidos (erp).
```

Com dados corretos (`Login = "ana-souza"`, `Password = "Maat#2026"`, `Quantity = "10"`...), use `Match` para tratar os dois casos:

```csharp
string answer = form.Validate().Match(
    ok => "Cadastro válido.",
    errors => string.Join(Environment.NewLine, errors.Select(e => e.Message)));
// "Cadastro válido."
```

Cada campo para no primeiro erro, e os campos seguintes continuam sendo validados. O ERP deve decidir pelo `Code` do erro, nunca pelo texto da mensagem.

## 3. Conceitos

Os conceitos são os do Núcleo, resumidos aqui:

- **`Result<T>`** é um *Either*: um valor que é um de dois casos, sucesso (com o objeto) ou falha (com os erros). Nenhuma regra lança exceção por dado inválido; exceção só aparece por erro de programação, como passar `null` onde não pode.
- **`Error`** tem `Code`, `Message`, `Field` (o caminho, como `Items[1].Sku`) e `Severity`. **`ErrorCollection`** é a lista imutável de erros.
- **Campo** é cada `Field(x => ...)`; **regra** é cada chamada encadeada depois dele; **contrato** (`Contract<T>`) é um conjunto de regras reaproveitável para um tipo.
- **Marcador** (*placeholder*) é um trecho como `{field}` ou `{max}` que a mensagem troca pelo valor real.

### Fluxo da validação

```mermaid
flowchart TD
    A["Maat.For(objeto)"] --> B["Field(x => x.Campo)"]
    B --> C{"Condição de When?"}
    C -- "falsa" --> B2["Pula a regra"]
    C -- "verdadeira" --> D{"Valor nulo?"}
    D -- "sim" --> E["Válido, exceto nas regras de presença<br/>(Required, NotNull, NotEmpty, HasValue)<br/>e em Must e MustAsync, que recebem o nulo"]
    D -- "não" --> F["Regra avalia o valor"]
    F -- "Optional() e valor vazio" --> E
    F -- "ConvertTo e texto não converte" --> G["Erro MAAT.CONVERT.INVALID<br/>e o campo para"]
    F -- "inválido" --> H["Error com código, mensagem<br/>e caminho do campo"]
    F -- "válido" --> I["Próxima regra do campo"]
    H --> J["Próximo Field"]
    I --> J
    E --> I
    J --> K["Validate() ou ValidateAsync()"]
    K --> L["Result&lt;T&gt;: sucesso ou ErrorCollection"]
```

### Result e Error

```mermaid
classDiagram
    class Result~T~ {
        +bool IsSuccess
        +bool IsFailure
        +T Value
        +ErrorCollection Errors
        +Match(onSuccess, onFailure)
        +Map(map)
        +Bind(bind)
    }
    class ErrorCollection {
        +int Count
        +Error this[int]
    }
    class Error {
        +string Code
        +string Message
        +string? Field
        +Severity Severity
    }
    class Severity {
        <<enumeration>>
        Error
        Warning
        Information
    }
    Result~T~ --> ErrorCollection : falha
    ErrorCollection "1" *-- "1..*" Error
    Error --> Severity
```

## 4. Catálogo de regras

Cada regra tem duas sobrecargas: `Regra(..., string? message = null, string? code = null)` e `Regra(..., Func<T, string> message, string? code = null)`. A tabela mostra os parâmetros próprios de cada regra, os tipos de campo aceitos, um exemplo, o código e a mensagem padrão.

Na coluna **Nulo**, "válido" quer dizer que a regra deixa o valor nulo passar: combine com `Required` (ou `NotNull`) para exigir o campo. Na coluna **Campo**, "struct comparável" é qualquer tipo de valor que implementa `IComparable<T>` (números, `DateTime`, `TimeSpan`...), "classe comparável" é o equivalente para classes (`string`, `Version`...), "coleção" é qualquer classe que implementa `IEnumerable` (lista, array, `HashSet`...), e o `?` indica o `Nullable<T>`.

### Presença

Classe `PresenceRules`. Regras de presença: valor padrão, `Nullable<T>`, `Guid` vazio e campos opcionais.

| Regra | Campo | Exemplo | Código | Mensagem padrão | Nulo |
|---|---|---|---|---|---|
| `NotDefault()` | struct, struct? | `.Field(x => x.Id).NotDefault()` | `MAAT.PRESENCE.NOT_DEFAULT` | O campo {field} não pode ter o valor padrão. | válido |
| `HasValue()` | struct? | `.Field(x => x.DeliveryDate).HasValue()` | `MAAT.PRESENCE.HAS_VALUE` | O campo {field} deve ter um valor. | inválido |
| `NotEmpty()` | `Guid`, `Guid?` | `.Field(x => x.Id).NotEmpty()` | `MAAT.NOT_EMPTY` | O campo {field} não pode ser vazio. | inválido |
| `Empty()` | `Guid`, `Guid?` | `.Field(x => x.Id).Empty()` | `MAAT.EMPTY` | O campo {field} deve ser vazio. | válido |
| `Optional()` | qualquer | `.Field(x => x.Email).Optional().Email()` | o das regras seguintes | - | pula as regras seguintes |

### Texto

Classe `StringRules`. Regras de texto: tamanho em bytes, trechos, classes de caracteres, caixa, espaços e comparação sem acentos.

| Regra | Campo | Exemplo | Código | Mensagem padrão | Nulo |
|---|---|---|---|---|---|
| `ExactLength(int length)` | string? | `.Field(x => x.ZipCode).ExactLength(8)` | `MAAT.EXACT_LENGTH` | O campo {field} deve ter exatamente {length} caracteres. | válido |
| `ByteLength(int max, Encoding encoding)` | string? | `.Field(x => x.Name).ByteLength(60, Encoding.GetEncoding("ISO-8859-1"))` | `MAAT.STRING.BYTE_LENGTH` | O campo {field} deve ter no máximo {max} bytes; tem {length}. | válido |
| `StartsWith(string text, StringComparison comparison)` | string? | `.Field(x => x.Code).StartsWith("BR", StringComparison.Ordinal)` | `MAAT.STRING.STARTS_WITH` | O campo {field} deve começar com {compare}. | válido |
| `EndsWith(string text, StringComparison comparison)` | string? | `.Field(x => x.Code).EndsWith("BR", StringComparison.Ordinal)` | `MAAT.STRING.ENDS_WITH` | O campo {field} deve terminar com {compare}. | válido |
| `Contains(string text, StringComparison comparison)` | string? | `.Field(x => x.Code).Contains("BR", StringComparison.Ordinal)` | `MAAT.STRING.CONTAINS` | O campo {field} deve conter {compare}. | válido |
| `NotContains(string text, StringComparison comparison)` | string? | `.Field(x => x.Code).NotContains("BR", StringComparison.Ordinal)` | `MAAT.STRING.NOT_CONTAINS` | O campo {field} não pode conter {compare}. | válido |
| `Digits()` | string? | `.Field(x => x.Phone).Digits()` | `MAAT.STRING.DIGITS` | O campo {field} deve conter apenas dígitos. | válido |
| `Letters()` | string? | `.Field(x => x.FirstName).Letters()` | `MAAT.STRING.LETTERS` | O campo {field} deve conter apenas letras. | válido |
| `Alphanumeric()` | string? | `.Field(x => x.Code).Alphanumeric()` | `MAAT.STRING.ALPHANUMERIC` | O campo {field} deve conter apenas letras e dígitos. | válido |
| `Ascii()` | string? | `.Field(x => x.FileName).Ascii()` | `MAAT.STRING.ASCII` | O campo {field} deve conter apenas caracteres ASCII. | válido |
| `NoAccents()` | string? | `.Field(x => x.Name).NoAccents()` | `MAAT.STRING.NO_ACCENTS` | O campo {field} não pode ter acentos. | válido |
| `UpperCase()` | string? | `.Field(x => x.State).UpperCase()` | `MAAT.STRING.UPPER_CASE` | O campo {field} deve estar em letras maiúsculas. | válido |
| `LowerCase()` | string? | `.Field(x => x.Login).LowerCase()` | `MAAT.STRING.LOWER_CASE` | O campo {field} deve estar em letras minúsculas. | válido |
| `Trimmed()` | string? | `.Field(x => x.Name).Trimmed()` | `MAAT.STRING.TRIMMED` | O campo {field} não pode começar nem terminar com espaços. | válido |
| `NoControlChars()` | string? | `.Field(x => x.Name).NoControlChars()` | `MAAT.STRING.NO_CONTROL_CHARS` | O campo {field} não pode ter caracteres de controle. | válido |
| `AllowedChars(string allowed)` | string? | `.Field(x => x.Code).AllowedChars("ABCDEF0123456789")` | `MAAT.STRING.ALLOWED_CHARS` | O campo {field} só pode conter os caracteres {compare}. | válido |
| `EqualIgnoringCaseAndAccents(string? value)` | string? | `.Field(x => x.CompanyName).EqualIgnoringCaseAndAccents("ACAO LTDA")` | `MAAT.STRING.EQUAL_IGNORING_CASE_AND_ACCENTS` | O campo {field} deve ser igual a {compare}. | válido |
| `EqualIgnoringCaseAndAccents(Func<T, string?> other)` | string? | `.Field(x => x.CompanyName).EqualIgnoringCaseAndAccents(x => x.RegisteredName)` | `MAAT.STRING.EQUAL_IGNORING_CASE_AND_ACCENTS` | O campo {field} deve ser igual a {compare}. | válido |

### Números

Classe `NumberRules`. Regras numéricas: texto numérico com cultura explícita, zero, múltiplos, paridade, casas decimais, precisão, finitude, percentual e estouro.

| Regra | Campo | Exemplo | Código | Mensagem padrão | Nulo |
|---|---|---|---|---|---|
| `IsInteger()` | string? | `.Field(x => x.Amount).IsInteger()` | `MAAT.NUMBER.INTEGER` | O campo {field} deve ser um número inteiro. | válido |
| `IsInteger(CultureInfo culture)` | string? | `.Field(x => x.Amount).IsInteger(CultureInfo.GetCultureInfo("pt-BR"))` | `MAAT.NUMBER.INTEGER` | O campo {field} deve ser um número inteiro. | válido |
| `IsDecimal()` | string? | `.Field(x => x.Amount).IsDecimal()` | `MAAT.NUMBER.DECIMAL` | O campo {field} deve ser um número decimal. | válido |
| `IsDecimal(CultureInfo culture)` | string? | `.Field(x => x.Amount).IsDecimal(CultureInfo.GetCultureInfo("pt-BR"))` | `MAAT.NUMBER.DECIMAL` | O campo {field} deve ser um número decimal. | válido |
| `Zero()` | struct comparável, struct comparável? | `.Field(x => x.Discount).Zero()` | `MAAT.NUMBER.ZERO` | O campo {field} deve ser zero. | válido |
| `NotZero()` | struct comparável, struct comparável? | `.Field(x => x.Discount).NotZero()` | `MAAT.NUMBER.NOT_ZERO` | O campo {field} não pode ser zero. | válido |
| `MultipleOf(int divisor)` | int, int? | `.Field(x => x.Quantity).MultipleOf(6)` | `MAAT.NUMBER.MULTIPLE_OF` | O campo {field} deve ser múltiplo de {compare}. | válido |
| `MultipleOf(long divisor)` | long, long? | `.Field(x => x.Quantity).MultipleOf(6)` | `MAAT.NUMBER.MULTIPLE_OF` | O campo {field} deve ser múltiplo de {compare}. | válido |
| `MultipleOf(decimal divisor)` | decimal, decimal? | `.Field(x => x.Quantity).MultipleOf(6)` | `MAAT.NUMBER.MULTIPLE_OF` | O campo {field} deve ser múltiplo de {compare}. | válido |
| `Even()` | int, int?, long, long? | `.Field(x => x.Sequence).Even()` | `MAAT.NUMBER.EVEN` | O campo {field} deve ser um número par. | válido |
| `Odd()` | int, int?, long, long? | `.Field(x => x.Sequence).Odd()` | `MAAT.NUMBER.ODD` | O campo {field} deve ser um número ímpar. | válido |
| `MaxDecimalPlaces(int max)` | decimal, decimal? | `.Field(x => x.UnitPrice).MaxDecimalPlaces(2)` | `MAAT.NUMBER.MAX_DECIMAL_PLACES` | O campo {field} deve ter no máximo {max} casas decimais. | válido |
| `PrecisionScale(int precision, int scale)` | decimal, decimal? | `.Field(x => x.Amount).PrecisionScale(15, 2)` | `MAAT.NUMBER.PRECISION_SCALE` | O campo {field} deve ter no máximo {precision} dígitos, com até {scale} casas decimais. | válido |
| `Finite()` | double, double?, float, float? | `.Field(x => x.Value).Finite()` | `MAAT.NUMBER.FINITE` | O campo {field} deve ser um número finito. | válido |
| `Percentage()` | decimal, decimal?, double, double?, int, int? | `.Field(x => x.DiscountRate).Percentage()` | `MAAT.NUMBER.PERCENTAGE` | O campo {field} deve ser um percentual entre 0 e 100. | válido |
| `FitsIn(IntegerType type)` | decimal, decimal?, long, long? | `.Field(x => x.Quantity).FitsIn(IntegerType.Int32)` | `MAAT.NUMBER.FITS_IN` | O campo {field} deve estar entre {min} e {max} para caber em {compare}. | válido |

### Comparação

Classe `ComparisonRules`. Regras de comparação: intervalo aberto, igualdade com comparador, tipos de referência comparáveis, listas e confirmação de campo.

| Regra | Campo | Exemplo | Código | Mensagem padrão | Nulo |
|---|---|---|---|---|---|
| `ExclusiveBetween(TField min, TField max)` | struct comparável, struct comparável? | `.Field(x => x.Rate).ExclusiveBetween(0m, 1m)` | `MAAT.COMPARE.EXCLUSIVE_BETWEEN` | O campo {field} deve estar entre {min} e {max}, sem incluir os limites. | válido |
| `Equal(TField value, IEqualityComparer<TField> comparer)` | qualquer | `.Field(x => x.Login).Equal("admin", StringComparer.OrdinalIgnoreCase)` | `MAAT.EQUAL` | O campo {field} deve ser igual a {compare}. | válido |
| `Equal(Func<T, TField> other, IEqualityComparer<TField> comparer)` | qualquer | `.Field(x => x.Email).Equal(x => x.BackupEmail, StringComparer.OrdinalIgnoreCase)` | `MAAT.EQUAL` | O campo {field} deve ser igual a {compare}. | válido |
| `NotEqual(TField value, IEqualityComparer<TField> comparer)` | qualquer | `.Field(x => x.Login).NotEqual("admin", StringComparer.OrdinalIgnoreCase)` | `MAAT.NOT_EQUAL` | O campo {field} deve ser diferente de {compare}. | válido |
| `NotEqual(Func<T, TField> other, IEqualityComparer<TField> comparer)` | qualquer | `.Field(x => x.Email).NotEqual(x => x.BackupEmail, StringComparer.OrdinalIgnoreCase)` | `MAAT.NOT_EQUAL` | O campo {field} deve ser diferente de {compare}. | válido |
| `GreaterThan(TField value)` | classe comparável | `.Field(x => x.Version).GreaterThan(new Version(1, 0))` | `MAAT.GREATER_THAN` | O campo {field} deve ser maior que {compare}. | válido |
| `GreaterThan(Func<T, TField?> other)` | classe comparável | `.Field(x => x.Version).GreaterThan(x => x.MinimumVersion)` | `MAAT.GREATER_THAN` | O campo {field} deve ser maior que {compare}. | válido |
| `GreaterThanOrEqual(TField value)` | classe comparável | `.Field(x => x.Version).GreaterThanOrEqual(new Version(1, 0))` | `MAAT.GREATER_THAN_OR_EQUAL` | O campo {field} deve ser maior ou igual a {compare}. | válido |
| `GreaterThanOrEqual(Func<T, TField?> other)` | classe comparável | `.Field(x => x.Version).GreaterThanOrEqual(x => x.MinimumVersion)` | `MAAT.GREATER_THAN_OR_EQUAL` | O campo {field} deve ser maior ou igual a {compare}. | válido |
| `LessThan(TField value)` | classe comparável | `.Field(x => x.Version).LessThan(new Version(1, 0))` | `MAAT.LESS_THAN` | O campo {field} deve ser menor que {compare}. | válido |
| `LessThan(Func<T, TField?> other)` | classe comparável | `.Field(x => x.Version).LessThan(x => x.MinimumVersion)` | `MAAT.LESS_THAN` | O campo {field} deve ser menor que {compare}. | válido |
| `LessThanOrEqual(TField value)` | classe comparável | `.Field(x => x.Version).LessThanOrEqual(new Version(1, 0))` | `MAAT.LESS_THAN_OR_EQUAL` | O campo {field} deve ser menor ou igual a {compare}. | válido |
| `LessThanOrEqual(Func<T, TField?> other)` | classe comparável | `.Field(x => x.Version).LessThanOrEqual(x => x.MinimumVersion)` | `MAAT.LESS_THAN_OR_EQUAL` | O campo {field} deve ser menor ou igual a {compare}. | válido |
| `In(IEnumerable<TField> values)` | qualquer | `.Field(x => x.State).In(new[] { "SP", "RJ" })` | `MAAT.COMPARE.IN` | O campo {field} deve ser um destes valores: {compare}. | válido |
| `In(IEnumerable<TField> values, IEqualityComparer<TField> comparer)` | qualquer | `.Field(x => x.State).In(new[] { "SP", "RJ" }, StringComparer.OrdinalIgnoreCase)` | `MAAT.COMPARE.IN` | O campo {field} deve ser um destes valores: {compare}. | válido |
| `NotIn(IEnumerable<TField> values)` | qualquer | `.Field(x => x.State).NotIn(new[] { "SP", "RJ" })` | `MAAT.COMPARE.NOT_IN` | O campo {field} não pode ser um destes valores: {compare}. | válido |
| `NotIn(IEnumerable<TField> values, IEqualityComparer<TField> comparer)` | qualquer | `.Field(x => x.State).NotIn(new[] { "SP", "RJ" }, StringComparer.OrdinalIgnoreCase)` | `MAAT.COMPARE.NOT_IN` | O campo {field} não pode ser um destes valores: {compare}. | válido |
| `EqualTo(Expression<Func<T, TField>> other)` | qualquer | `.Field(x => x.Password).EqualTo(x => x.ConfirmPassword)` | `MAAT.COMPARE.EQUAL_TO` | O campo {field} deve ser igual ao campo {compare}. | veja a regra |

### Datas e horas

Classe `DateRules`. Regras de datas e horas: texto de data, datas relativas a hoje pelo `IClock`, ordem entre datas, idade, competência, horário, dia da semana e limites do SQL Server.

| Regra | Campo | Exemplo | Código | Mensagem padrão | Nulo |
|---|---|---|---|---|---|
| `IsDate(IEnumerable<string> formats)` | string? | `.Field(x => x.IssueDate).IsDate(new[] { DateFormats.DayMonthYear })` | `MAAT.DATE.DATE` | O campo {field} deve ser uma data válida no formato {compare}. | válido |
| `InPast(IClock clock)` | `DateTime`, `DateTime?`, `DateTimeOffset`, `DateTimeOffset?` | `.Field(x => x.IssueDate).InPast(SystemClock.Instance)` | `MAAT.DATE.IN_PAST` | O campo {field} deve estar no passado. | válido |
| `InFuture(IClock clock)` | `DateTime`, `DateTime?`, `DateTimeOffset`, `DateTimeOffset?` | `.Field(x => x.IssueDate).InFuture(SystemClock.Instance)` | `MAAT.DATE.IN_FUTURE` | O campo {field} deve estar no futuro. | válido |
| `Today(IClock clock)` | `DateTime`, `DateTime?`, `DateTimeOffset`, `DateTimeOffset?` | `.Field(x => x.IssueDate).Today(SystemClock.Instance)` | `MAAT.DATE.TODAY` | O campo {field} deve ser a data de hoje. | válido |
| `NotInFuture(IClock clock)` | `DateTime`, `DateTime?`, `DateTimeOffset`, `DateTimeOffset?` | `.Field(x => x.IssueDate).NotInFuture(SystemClock.Instance)` | `MAAT.DATE.NOT_IN_FUTURE` | O campo {field} não pode estar no futuro. | válido |
| `After(DateTime value)` | `DateTime`, `DateTime?` | `.Field(x => x.EndDate).After(new DateTime(2025, 1, 1))` | `MAAT.DATE.AFTER` | O campo {field} deve ser posterior a {compare}. | válido |
| `After(Func<T, DateTime> other)` | `DateTime`, `DateTime?` | `.Field(x => x.EndDate).After(x => x.StartDate)` | `MAAT.DATE.AFTER` | O campo {field} deve ser posterior a {compare}. | válido |
| `After(DateTimeOffset value)` | `DateTimeOffset`, `DateTimeOffset?` | `.Field(x => x.EndDate).After(new DateTime(2025, 1, 1))` | `MAAT.DATE.AFTER` | O campo {field} deve ser posterior a {compare}. | válido |
| `After(Func<T, DateTimeOffset> other)` | `DateTimeOffset`, `DateTimeOffset?` | `.Field(x => x.EndDate).After(x => x.StartDate)` | `MAAT.DATE.AFTER` | O campo {field} deve ser posterior a {compare}. | válido |
| `Before(DateTime value)` | `DateTime`, `DateTime?` | `.Field(x => x.EndDate).Before(new DateTime(2025, 1, 1))` | `MAAT.DATE.BEFORE` | O campo {field} deve ser anterior a {compare}. | válido |
| `Before(Func<T, DateTime> other)` | `DateTime`, `DateTime?` | `.Field(x => x.EndDate).Before(x => x.StartDate)` | `MAAT.DATE.BEFORE` | O campo {field} deve ser anterior a {compare}. | válido |
| `Before(DateTimeOffset value)` | `DateTimeOffset`, `DateTimeOffset?` | `.Field(x => x.EndDate).Before(new DateTime(2025, 1, 1))` | `MAAT.DATE.BEFORE` | O campo {field} deve ser anterior a {compare}. | válido |
| `Before(Func<T, DateTimeOffset> other)` | `DateTimeOffset`, `DateTimeOffset?` | `.Field(x => x.EndDate).Before(x => x.StartDate)` | `MAAT.DATE.BEFORE` | O campo {field} deve ser anterior a {compare}. | válido |
| `Between(Func<T, DateTime> min, Func<T, DateTime> max)` | `DateTime`, `DateTime?` | `.Field(x => x.Date).Between(x => x.PeriodStart, x => x.PeriodEnd)` | `MAAT.DATE.BETWEEN` | O campo {field} deve estar entre {min} e {max}. | válido |
| `Between(Func<T, DateTimeOffset> min, Func<T, DateTimeOffset> max)` | `DateTimeOffset`, `DateTimeOffset?` | `.Field(x => x.Date).Between(x => x.PeriodStart, x => x.PeriodEnd)` | `MAAT.DATE.BETWEEN` | O campo {field} deve estar entre {min} e {max}. | válido |
| `MinAge(int years, IClock clock)` | `DateTime`, `DateTime?` | `.Field(x => x.BirthDate).MinAge(18, SystemClock.Instance)` | `MAAT.DATE.MIN_AGE` | A idade em {field} deve ser de pelo menos {min} anos. | válido |
| `MaxAge(int years, IClock clock)` | `DateTime`, `DateTime?` | `.Field(x => x.BirthDate).MaxAge(75, SystemClock.Instance)` | `MAAT.DATE.MAX_AGE` | A idade em {field} deve ser de no máximo {max} anos. | válido |
| `YearMonth()` | string? | `.Field(x => x.Period).YearMonth()` | `MAAT.DATE.YEAR_MONTH` | O campo {field} deve ser uma competência no formato MM/AAAA. | válido |
| `Time()` | string? | `.Field(x => x.Start).Time()` | `MAAT.DATE.TIME` | O campo {field} deve ser um horário no formato HH:mm ou HH:mm:ss. | válido |
| `DayOfWeekIn(IEnumerable<DayOfWeek> days)` | `DateTime`, `DateTime?` | `.Field(x => x.Date).DayOfWeekIn(new[] { DayOfWeek.Monday, DayOfWeek.Wednesday })` | `MAAT.DATE.DAY_OF_WEEK` | O campo {field} deve cair em um destes dias: {compare}. | válido |
| `NotWeekend()` | `DateTime`, `DateTime?` | `.Field(x => x.DueDate).NotWeekend()` | `MAAT.DATE.NOT_WEEKEND` | O campo {field} não pode cair em sábado ou domingo. | válido |
| `SqlDateTimeRange()` | `DateTime`, `DateTime?` | `.Field(x => x.CreatedAt).SqlDateTimeRange()` | `MAAT.DATE.SQL_DATE_TIME_RANGE` | O campo {field} deve estar entre 01/01/1753 e 31/12/9999. | válido |

### Coleções

Classe `CollectionRules`. Regras de coleções: quantidade, nulos, unicidade, pertinência, quantificadores, ordem e validação de cada item.

| Regra | Campo | Exemplo | Código | Mensagem padrão | Nulo |
|---|---|---|---|---|---|
| `Count(int min, int max)` | coleção | `.Field(x => x.Items).Count(1, 990)` | `MAAT.COLLECTION.COUNT` | O campo {field} deve ter entre {min} e {max} itens; tem {count}. | válido |
| `MinCount(int min)` | coleção | `.Field(x => x.Items).MinCount(1)` | `MAAT.COLLECTION.MIN_COUNT` | O campo {field} deve ter pelo menos {min} itens; tem {count}. | válido |
| `MaxCount(int max)` | coleção | `.Field(x => x.Items).MaxCount(990)` | `MAAT.COLLECTION.MAX_COUNT` | O campo {field} deve ter no máximo {max} itens; tem {count}. | válido |
| `NoNullItems()` | coleção | `.Field(x => x.Items).NoNullItems()` | `MAAT.COLLECTION.NO_NULL_ITEMS` | O campo {field} não pode ter itens nulos. | válido |
| `Unique(Func<TItem, TKey> key)` | `IEnumerable<TItem>?` | `.Field(x => x.Items).Unique(i => i.Sku)` | `MAAT.COLLECTION.UNIQUE` | O campo {field} não pode ter itens repetidos ({compare}). | válido |
| `Unique()` | `IEnumerable<TItem>?` | `.Field(x => x.Roles).Unique()` | `MAAT.COLLECTION.UNIQUE` | O campo {field} não pode ter itens repetidos ({compare}). | válido |
| `ContainsItem(TItem item)` | `IEnumerable<TItem>?` | `.Field(x => x.Roles).ContainsItem("admin")` | `MAAT.COLLECTION.CONTAINS_ITEM` | O campo {field} deve conter {compare}. | válido |
| `NotContainsItem(TItem item)` | `IEnumerable<TItem>?` | `.Field(x => x.Roles).NotContainsItem("admin")` | `MAAT.COLLECTION.NOT_CONTAINS_ITEM` | O campo {field} não pode conter {compare}. | válido |
| `All(Func<TItem, bool> predicate)` | `IEnumerable<TItem>?` | `.Field(x => x.Items).All(i => i.Quantity > 0)` | `MAAT.COLLECTION.ALL` | Todos os itens de {field} devem atender à condição. | válido |
| `Any(Func<TItem, bool> predicate)` | `IEnumerable<TItem>?` | `.Field(x => x.Items).Any(i => i.Quantity > 0)` | `MAAT.COLLECTION.ANY` | Pelo menos um item de {field} deve atender à condição. | válido |
| `None(Func<TItem, bool> predicate)` | `IEnumerable<TItem>?` | `.Field(x => x.Items).None(i => i.Quantity > 0)` | `MAAT.COLLECTION.NONE` | Nenhum item de {field} pode atender à condição. | válido |
| `Ordered(SortDirection direction)` | `IEnumerable<TItem>?` | `.Field(x => x.DueDates).Ordered(SortDirection.Ascending)` | `MAAT.COLLECTION.ORDERED` | Os itens de {field} devem estar em ordem {compare}. | válido |
| `Ordered(IComparer<TItem> comparer, SortDirection direction)` | `IEnumerable<TItem>?` | `.Field(x => x.Names).Ordered(StringComparer.Ordinal, SortDirection.Ascending)` | `MAAT.COLLECTION.ORDERED` | Os itens de {field} devem estar em ordem {compare}. | válido |
| `ForEach(IValidator<TItem, TOutput> contract)` | `IEnumerable<TItem>?` | `.Field(x => x.Items).NotEmpty().ForEach(new ItemContract())` | o das regras seguintes | - | válido |

### Padrões e formatos

Classe `FormatRules`. Regras de padrões e formatos: expressão regular com tempo limite, URL, GUID, IP, CIDR, hexadecimal, Base64, telefone E.164, slug, cor, MAC, SemVer e XML.

| Regra | Campo | Exemplo | Código | Mensagem padrão | Nulo |
|---|---|---|---|---|---|
| `Matches(Regex regex)` | string? | `private static readonly Regex Code = new Regex("^[A-Z]{3}$", RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));` | `MAAT.MATCHES` | O campo {field} está em um formato inválido. | válido |
| `Url()` | string? | `.Field(x => x.Website).Url()` | `MAAT.FORMAT.URL` | O campo {field} deve ser uma URL absoluta com um destes esquemas: {compare}. | válido |
| `Url(IEnumerable<string> schemes)` | string? | `.Field(x => x.Webhook).Url(new[] { "https" })` | `MAAT.FORMAT.URL` | O campo {field} deve ser uma URL absoluta com um destes esquemas: {compare}. | válido |
| `Guid()` | string? | `.Field(x => x.CorrelationId).Guid()` | `MAAT.FORMAT.GUID` | O campo {field} deve ser um GUID válido. | válido |
| `Guid(GuidFormats formats)` | string? | `.Field(x => x.CorrelationId).Guid(GuidFormats.D)` | `MAAT.FORMAT.GUID` | O campo {field} deve ser um GUID válido. | válido |
| `IpAddress()` | string? | `.Field(x => x.Value).IpAddress()` | `MAAT.FORMAT.IP_ADDRESS` | O campo {field} deve ser um endereço IP válido. | válido |
| `IpV4()` | string? | `.Field(x => x.Value).IpV4()` | `MAAT.FORMAT.IP_V4` | O campo {field} deve ser um endereço IPv4 válido. | válido |
| `IpV6()` | string? | `.Field(x => x.Value).IpV6()` | `MAAT.FORMAT.IP_V6` | O campo {field} deve ser um endereço IPv6 válido. | válido |
| `Cidr()` | string? | `.Field(x => x.Value).Cidr()` | `MAAT.FORMAT.CIDR` | O campo {field} deve ser uma faixa CIDR válida, como 10.0.0.0/8. | válido |
| `Hex()` | string? | `.Field(x => x.Value).Hex()` | `MAAT.FORMAT.HEX` | O campo {field} deve conter apenas dígitos hexadecimais. | válido |
| `Base64()` | string? | `.Field(x => x.Value).Base64()` | `MAAT.FORMAT.BASE64` | O campo {field} deve estar em Base64. | válido |
| `Base64Url()` | string? | `.Field(x => x.Value).Base64Url()` | `MAAT.FORMAT.BASE64_URL` | O campo {field} deve estar em Base64Url. | válido |
| `PhoneE164()` | string? | `.Field(x => x.Value).PhoneE164()` | `MAAT.FORMAT.PHONE_E164` | O campo {field} deve ser um telefone no formato internacional, como +5511999998888. | válido |
| `Slug()` | string? | `.Field(x => x.Value).Slug()` | `MAAT.FORMAT.SLUG` | O campo {field} deve conter apenas letras minúsculas, dígitos e hifens entre palavras. | válido |
| `HexColor()` | string? | `.Field(x => x.Value).HexColor()` | `MAAT.FORMAT.HEX_COLOR` | O campo {field} deve ser uma cor hexadecimal, como #1A2B3C. | válido |
| `MacAddress()` | string? | `.Field(x => x.Value).MacAddress()` | `MAAT.FORMAT.MAC_ADDRESS` | O campo {field} deve ser um endereço MAC válido. | válido |
| `SemVer()` | string? | `.Field(x => x.Value).SemVer()` | `MAAT.FORMAT.SEM_VER` | O campo {field} deve ser uma versão semântica, como 1.2.3. | válido |
| `WellFormedXml()` | string? | `.Field(x => x.Value).WellFormedXml()` | `MAAT.FORMAT.WELL_FORMED_XML` | O campo {field} deve ser um XML bem formado. | válido |

### Enumerações e tabelas

Classe `EnumRules`. Regras de enumerações e conjuntos: valor definido, flags, nome do enum em texto e tabela de domínio.

| Regra | Campo | Exemplo | Código | Mensagem padrão | Nulo |
|---|---|---|---|---|---|
| `IsInEnum()` | enum, enum? | `.Field(x => x.Status).IsInEnum()` | `MAAT.ENUM.IN_ENUM` | O campo {field} deve ser um valor de {compare}. | válido |
| `ValidFlags()` | enum, enum? | `.Field(x => x.Permissions).ValidFlags()` | `MAAT.ENUM.VALID_FLAGS` | O campo {field} tem bits não definidos em {compare}. | válido |
| `IsEnumName(Type enumType)` | string? | `.Field(x => x.PaymentType).IsEnumName(typeof(PaymentType))` | `MAAT.ENUM.ENUM_NAME` | O campo {field} deve ser um nome de {compare}. | válido |
| `InTable(IDomainTable<TKey, TItem> table)` | classe, struct?, struct | `.Field(x => x.Cfop).InTable(cfopTable)` | `MAAT.ENUM.IN_TABLE` | O campo {field} não existe na tabela de domínio. | válido |

### Tipos e conversão

Classe `ConversionRules`. Regras de tipos e conversão: valor lógico em texto e conversão encadeada para outro tipo, sempre com cultura explícita.

| Regra | Campo | Exemplo | Código | Mensagem padrão | Nulo |
|---|---|---|---|---|---|
| `IsBoolean()` | string? | `.Field(x => x.Active).IsBoolean()` | `MAAT.CONVERT.BOOLEAN` | O campo {field} deve ser um valor lógico, como sim ou não. | válido |
| `ConvertTo(IValueConverter<TTarget> converter)` | string? | `.Field(x => x.Quantity).ConvertTo(Converters.Int32(CultureInfo.InvariantCulture)).GreaterThan(0)` | `MAAT.CONVERT.INVALID` | O campo {field} não pode ser convertido para {compare}. | válido |

### Segurança de entrada

Classe `SecurityRules`. Regras de segurança de entrada: senha forte, HTML e script em texto livre, caracteres invisíveis, nomes de arquivo e assinatura e tamanho de arquivos.

| Regra | Campo | Exemplo | Código | Mensagem padrão | Nulo |
|---|---|---|---|---|---|
| `StrongPassword()` | string? | `.Field(x => x.Password).Required().StrongPassword()` | `MAAT.SECURITY.STRONG_PASSWORD` | A senha em {field} é fraca: {reason} | válido |
| `StrongPassword(PasswordOptions options)` | string? | `.Field(x => x.Password).StrongPassword(new PasswordOptions(minLength: 12))` | `MAAT.SECURITY.STRONG_PASSWORD` | A senha em {field} é fraca: {reason} | válido |
| `StrongPasswordExcludingUser(PasswordOptions options, Func<T, string?> user)` | string? | `.Field(x => x.Password).StrongPasswordExcludingUser(PasswordOptions.Default, x => x.Login)` | `MAAT.SECURITY.STRONG_PASSWORD` | A senha em {field} é fraca: {reason} | válido |
| `NoHtml()` | string? | `.Field(x => x.Name).NoHtml()` | `MAAT.SECURITY.NO_HTML` | O campo {field} não pode conter HTML. | válido |
| `NoScript()` | string? | `.Field(x => x.Name).NoScript()` | `MAAT.SECURITY.NO_SCRIPT` | O campo {field} não pode conter scripts. | válido |
| `NoInvisibleChars()` | string? | `.Field(x => x.Name).NoInvisibleChars()` | `MAAT.SECURITY.NO_INVISIBLE_CHARS` | O campo {field} não pode ter caracteres invisíveis ou de controle de direção. | válido |
| `SafeFileName()` | string? | `.Field(x => x.Name).SafeFileName()` | `MAAT.SECURITY.SAFE_FILE_NAME` | O campo {field} deve ser um nome de arquivo seguro. | válido |
| `FileSignature(FileType types)` | byte[]? | `.Field(x => x.Content).FileSignature(FileType.Pdf \| FileType.Png)` | `MAAT.SECURITY.FILE_SIGNATURE` | O conteúdo de {field} não é de um destes tipos: {compare}. | válido |
| `MaxSize(long max)` | byte[]? | `.Field(x => x.Content).MaxSize(5 * 1024 * 1024)` | `MAAT.SECURITY.MAX_SIZE` | O campo {field} deve ter no máximo {max} bytes; tem {length}. | válido |

### Composição

Classe `CompositionRules`. Regras de composição: negação, alternativa e predicado assíncrono.

| Regra | Campo | Exemplo | Código | Mensagem padrão | Nulo |
|---|---|---|---|---|---|
| `Not(Func<IRuleBuilder<T, TField>, IRuleBuilder<T, TField>> rules)` | qualquer | `.Field(x => x.Name).Not(b => b.Contains("teste", StringComparison.OrdinalIgnoreCase))` | `MAAT.COMPOSITION.NOT` | O campo {field} não pode atender à regra {compare}. | válido |
| `Or(Func<IRuleBuilder<T, TField>, IRuleBuilder<T, TField>> first, Func<IRuleBuilder<T, TField>, IRuleBuilder<T, TField>> second)` | qualquer | `.Field(x => x.Document).Or(b => b.Cpf(), b => b.Cnpj())` | `MAAT.COMPOSITION.OR` | O campo {field} deve atender a pelo menos uma das alternativas. | válido |
| `MustAsync(Func<TField, CancellationToken, Task<bool>> predicate)` | qualquer | `.Field(x => x.Login).MustAsync((login, token) => repository.IsFreeAsync(login, token))` | `MAAT.PREDICATE.INVALID` | O campo {field} é inválido. | vai para o predicado |
| `MustAsync(Func<T, TField, CancellationToken, Task<bool>> predicate)` | qualquer | `.Field(x => x.Login).MustAsync((u, login, token) => repository.IsFreeAsync(u.TenantId, login, token))` | `MAAT.PREDICATE.INVALID` | O campo {field} é inválido. | vai para o predicado |

## 5. Personalização

Toda regra aceita mensagem e código próprios, com os mesmos marcadores do Núcleo e alguns a mais:

| Marcador | Valor | Regras |
|---|---|---|
| `{field}` | Nome do campo (ou o de `WithName`) | Todas |
| `{value}` | Valor recebido | Todas |
| `{compare}` | Valor ou campo de comparação, tipo, lista ou motivo | Comparação, trechos, enums, formatos com lista, composição |
| `{min}` / `{max}` | Limites | `Count`, `MinAge`, `MaxAge`, `ByteLength`, `MaxSize`, `FitsIn`, `ExclusiveBetween`... |
| `{count}` | Quantidade atual de itens | `Count`, `MinCount`, `MaxCount` |
| `{length}` | Tamanho atual ou exigido | `ExactLength`, `ByteLength`, `MaxSize` |
| `{precision}` / `{scale}` | Dígitos e casas de `decimal(p, s)` | `PrecisionScale` |
| `{reason}` | Primeiro motivo da recusa | `StrongPassword` |

```csharp
var result = Maat.For(form)
    .Field(x => x.Tags).MaxCount(3, "Use no máximo {max} etiquetas; você usou {count}.", "APP.TAGS")
    .Validate();
// [APP.TAGS] Tags: Use no máximo 3 etiquetas; você usou 4.
```

As outras formas de personalizar são as do Núcleo e valem para todas as regras deste módulo:

- `Regra(x => $"...", code)`: mensagem montada a partir do objeto validado.
- `.WithMessage("...")`, `.WithCode("...")` e `.WithSeverity(Severity.Warning)`: alteram a última regra adicionada.
- `.WithName("Quantidade")`: troca o nome do campo no marcador `{field}`.
- `IMessageProvider`: troca as mensagens padrão de todo o sistema pelo código do erro (veja o README do Núcleo).

## 6. Cenários comuns

### Validar cada item de uma lista (`ForEach`)

`ForEach` aplica um contrato a cada item e põe o índice no caminho do erro. Itens nulos são ignorados (use `NoNullItems` para recusá-los).

```csharp
public sealed class OrderItemContract : Contract<OrderItem>
{
    protected override IContractBuilder<OrderItem> Define(IContractBuilder<OrderItem> contract) =>
        contract
            .Field(x => x.Sku).Required()
            .Field(x => x.Price).GreaterThan(0m).MaxDecimalPlaces(2);
}

var order = new Order
{
    Items = new[]
    {
        new OrderItem { Sku = "A1", Price = 10m },
        new OrderItem { Sku = null, Price = 0.001m },
    },
};

var result = Maat.For(order).Field(x => x.Items).Unique(i => i.Sku).ForEach(new OrderItemContract()).NotEmpty().Validate();
// [MAAT.REQUIRED] Items[1].Sku: O campo Sku é obrigatório.
// [MAAT.NUMBER.MAX_DECIMAL_PLACES] Items[1].Price: O campo Price deve ter no máximo 2 casas decimais.
```

As regras de coleção mantêm o tipo do campo, então `Count`, `MinCount`, `MaxCount`, `NoNullItems` e o `NotEmpty` do Núcleo podem vir antes ou depois de `Unique`, `All`, `Ordered` e `ForEach`.

### Uma regra ou outra (`Or`) e negação (`Not`)

```csharp
var result = Maat.For(customer).Field(x => x.Document).Required().Or(r => r.Cpf(), r => r.Cnpj()).Validate();
// "529.982.247-25" e "11.222.333/0001-81" passam
// "123": [MAAT.COMPOSITION.OR] Document: O campo Document deve atender a pelo menos uma das alternativas.

var reserved = Maat.For(customer)
    .Field(x => x.Login).Not(r => r.EqualIgnoringCaseAndAccents("admin"), "O login {value} é reservado.")
    .Validate();
// Login "Admin": [MAAT.COMPOSITION.NOT] Login: O login Admin é reservado.
```

Dentro de `Or` e `Not` só entram regras síncronas; `When`, `WithMessage`, `MustAsync` e afins lançam `InvalidOperationException`, porque ali a mensagem e a condição são as da composição.

### Converter texto antes de validar (`ConvertTo`)

Campos que chegam como texto (formulário, CSV, planilha) são convertidos com cultura explícita, e as regras seguintes recebem o valor convertido:

```csharp
var result = Maat.For(form)
    .Field(x => x.Amount).Required()
        .ConvertTo(Converters.Decimal(CultureInfo.GetCultureInfo("pt-BR"))).GreaterThan(0m).MaxDecimalPlaces(2)
    .Validate();
// "1.234,56": válido
// "1234.56":  [MAAT.CONVERT.INVALID] Amount: O campo Amount não pode ser convertido para Decimal.
// "0,00":     [MAAT.GREATER_THAN] Amount: O campo Amount deve ser maior que 0.
// "10,999":   [MAAT.NUMBER.MAX_DECIMAL_PLACES] Amount: O campo Amount deve ter no máximo 2 casas decimais.
```

O conversor de decimal confere o agrupamento de milhar: em pt-BR, `1234.56` é recusado, ao contrário do `decimal.Parse`, que leria 123456. Coloque `Required` antes de `ConvertTo`: depois da conversão, as regras do tipo de destino não veem o nulo.

### Consulta assíncrona (`MustAsync`)

Para regras que dependem de banco ou serviço, `MustAsync` recebe um predicado assíncrono e o contrato é validado com `ValidateAsync`:

```csharp
Func<string?, CancellationToken, Task<bool>> loginIsFree = (login, token) => repository.IsFreeAsync(login, token);

var result = await Maat.For(customer)
    .Field(x => x.Login).Required().MustAsync(loginIsFree, "O login {value} já existe.", "APP.LOGIN_TAKEN")
    .ValidateAsync(cancellationToken);
// [APP.LOGIN_TAKEN] Login: O login ana já existe.
```

Chamar `Validate()` em um contrato com `MustAsync` lança `InvalidOperationException`. Como o `Must` do Núcleo, `MustAsync` é só uma válvula de escape: condição que se repete vira regra nomeada.

### Datas com relógio explícito

Regras que dependem de "hoje" (`InPast`, `InFuture`, `Today`, `NotInFuture`, `MinAge`, `MaxAge`) recebem um `IClock`, para que os testes não dependam da data em que rodam:

```csharp
var result = Maat.For(invoice)
    .Field(x => x.IssueDate).NotInFuture(clock)
    .Field(x => x.DueDate).After(x => x.IssueDate)
    .Validate();
// Hoje 02/12/2026, emissão 03/12/2026 e vencimento 01/12/2026:
// [MAAT.DATE.NOT_IN_FUTURE] IssueDate: O campo IssueDate não pode estar no futuro.
// [MAAT.DATE.AFTER] DueDate: O campo DueDate deve ser posterior a 03/12/2026.
```

Quem nasceu em 29 de fevereiro completa anos em 1º de março nos anos que não são bissextos (Código Civil, art. 132, § 3º).

### Arquivos enviados pelo usuário

```csharp
var result = Maat.For(upload)
    .Field(x => x.FileName).Required().SafeFileName()
    .Field(x => x.Content).Required().MaxSize(5 * 1024 * 1024).FileSignature(FileType.Pdf | FileType.Png)
    .Validate();
// FileName "../nota.pdf": [MAAT.SECURITY.SAFE_FILE_NAME] FileName: O campo FileName deve ser um nome de arquivo seguro.
```

`FileSignature` confere os bytes iniciais (o "número mágico" do formato), não a extensão do nome. `NoHtml` e `NoScript` ajudam a recusar entrada suspeita, mas não substituem a codificação da saída na hora de exibir o texto.

### Enums que chegam de fora

```csharp
var result = Maat.For(customer).Field(x => x.Status).IsInEnum().Validate();
// Status = (Status)99: [MAAT.ENUM.IN_ENUM] Status: O campo Status deve ser um valor de Status.
```

## 7. Demais recursos do módulo

**`MaatLib.Rules.Conversion`**: `Converters` traz conversores prontos (`Boolean`, `Guid`, `Int32(culture)`, `Int64(culture)`, `Decimal(culture)`, `DateTime(formats)` e `Enum<TEnum>()`). Para outro tipo, implemente `IValueConverter<TTarget>` (`TargetName` e `Result<TTarget> Convert(string text)`) e use-o em `ConvertTo`. Os conversores também funcionam sozinhos:

```csharp
Result<int> quantity = Converters.Int32(CultureInfo.InvariantCulture).Convert("42"); // sucesso com 42
Result<bool> active = Converters.Boolean.Convert("Não");                            // sucesso com false
```

**`MaatLib.Rules.Security`**: `PasswordOptions(minLength, requireUppercase, requireLowercase, requireDigit, requireSymbol, maxSequenceLength)` define a política de senha (o padrão, `PasswordOptions.Default`, pede 8 caracteres, as quatro classes e recusa sequências de 4 ou mais, como `1234` ou `aaaa`). `FileType` lista os tipos reconhecidos por `FileSignature`: `Pdf`, `Png`, `Jpeg`, `Zip` (inclusive DOCX e XLSX) e `Xml`.

**`MaatLib.Rules.Dates`**: `DateFormats` tem os formatos usuais para `IsDate` e `Converters.DateTime`: `Compact` (`ddMMyyyy`), `DayMonthYear` (`dd/MM/yyyy`), `IsoDate`, `IsoDateTime` e `IsoDateTimeOffset`.

**`MaatLib.Rules.Numbers`**: `IntegerType` (`Byte`, `Int16`, `Int32`, `Int64`) diz para `FitsIn` em qual tipo inteiro o valor precisa caber.

**`MaatLib.Rules.Collections`** e **`MaatLib.Rules.Formats`**: `SortDirection` (`Ascending`, `Descending`) para `Ordered` e `GuidFormats` (`N`, `D`, `B`, `P`, `All`) para `Guid`.

**`MaatLib.Rules`**: uma classe de códigos por área (`PresenceErrorCodes`, `StringErrorCodes`, `NumberErrorCodes`, `ComparisonErrorCodes`, `DateErrorCodes`, `CollectionErrorCodes`, `FormatErrorCodes`, `EnumErrorCodes`, `ConversionErrorCodes`, `SecurityErrorCodes`, `CompositionErrorCodes`), para o ERP comparar sem digitar o texto:

```csharp
if (result.Errors.Any(e => e.Code == CollectionErrorCodes.Unique)) { /* ... */ }
```

## 8. Arquitetura

```mermaid
flowchart LR
    subgraph Core["Maat.Core"]
        Fluent["MaatLib.Fluent<br/>IRuleBuilder, IFieldRule,<br/>IAsyncFieldRule, RuleOutcome"]
        Entry["MaatLib<br/>Maat.For, Result, Error,<br/>regras do Núcleo"]
    end
    subgraph Rules["Maat.Rules"]
        Ext["MaatLib<br/>PresenceRules, StringRules, NumberRules,<br/>DateRules, CollectionRules, FormatRules,<br/>EnumRules, ConversionRules, SecurityRules,<br/>CompositionRules..."]
        Impl["MaatLib.Rules.*<br/>uma classe internal por regra"]
        Codes["MaatLib.Rules<br/>*ErrorCodes"]
        Ext --> Impl
        Impl --> Codes
    end
    Rules --> Core
    Id["Maat.Identity<br/>CPF, CNPJ, CEP, GTIN..."] --> Rules
    Tax["Maat.Tax<br/>SEFAZ, Receita, Simples, PGFN"] --> Rules
    Labor["Maat.Labor<br/>eSocial, INSS, FGTS, MTE"] --> Rules
    Tax --> Id
    Labor --> Id
    Dom["Próximos módulos<br/>BACEN, saúde..."] --> Rules
    ERP["ERP"] --> Tax
    ERP --> Labor
    ERP --> Dom
```

Cada regra é uma classe `internal sealed`, genérica no tipo do objeto validado, que implementa `IFieldRule<T, TField>` (ou `IAsyncFieldRule<T, TField>`). A classe de extensão pública só a expõe, com as duas sobrecargas de mensagem. Regras novas entram como classes novas, sem alterar as existentes.

Roteiro para criar uma regra nova neste módulo:

1. Escolha a área e acrescente o código (`MAAT.<AREA>.<MOTIVO>`) na classe `*ErrorCodes` e a mensagem em `Resources/RuleMessages.resx`.
2. Crie a classe da regra na pasta da área, derivando de `Rule<T, TField>` (que já trata o nulo como válido) e implementando `IsValid` e, se a mensagem usar marcadores próprios, `Describe`.
3. Exponha as duas sobrecargas na classe de extensão da área, com XML doc completo e `<example>`.
4. Teste com `[Theory]`, conferindo o código, o campo e a mensagem exatos, os limites e as duas sobrecargas, e rode o Stryker até 100%.

## 9. Qualidade e build

Tudo de uma vez (build, testes com 100% de cobertura e Stryker com 100% de mutantes mortos em todos os módulos):

```bash
./build.sh
```

Compilar os dois alvos sem nenhum aviso:

```bash
dotnet build Maat.sln -c Release
```

Testes do módulo com cobertura mínima de 100% de linha, branch e método (a cobertura mede só o `Maat.Rules`; o Núcleo tem a própria suíte):

```bash
dotnet test tests/Maat.Rules.Tests -c Release -p:CollectCoverage=true -p:Threshold=100 -p:ThresholdType=line%2cbranch%2cmethod
```

Teste de mutação. Um mutante é uma alteração proposital no código (trocar `>` por `>=`, inverter uma condição); ele "morre" quando algum teste falha por causa dela:

```bash
cd tests/Maat.Rules.Tests && dotnet tool restore && dotnet stryker
```

O relatório fica em `tests/Maat.Rules.Tests/StrykerOutput/<data>/reports/mutation-report.html`. No CI, o workflow `ci.yml` roda os testes e o Stryker de cada módulo, e o `release.yml` empacota todos os projetos `Maat*`, inclusive este.

## 10. Normas e referências

| Referência | Versão | Onde é usada |
|---|---|---|
| RFC 3986 (URI), via `System.Uri` | 2005 | `Url` |
| RFC 4648 (Base16, Base64 e Base64Url) | 2006 | `Hex`, `Base64`, `Base64Url` |
| RFC 4632 (CIDR) e RFC 4291 (IPv6) | 2006 | `IpAddress`, `IpV4`, `IpV6`, `Cidr` |
| RFC 5321 (limites de e-mail: 64 no usuário, 254 no total) | 2008 | `Email` do Núcleo |
| Recomendação ITU-T E.164 | 11/2010 | `PhoneE164` |
| Semantic Versioning | 2.0.0 | `SemVer` |
| IEEE 802 (MAC-48) | 2014 | `MacAddress` |
| XML 1.0 | 5ª edição | `WellFormedXml` (DTD proibido) |
| ISO 32000 (PDF), RFC 2083 (PNG), ISO/IEC 10918 (JPEG), APPNOTE (ZIP) | vigentes | `FileSignature` |
| OWASP ASVS, seção 2.1 (senhas) | 4.0.3 | `StrongPassword` |
| Unicode, categoria Cf, e CVE-2021-42574 (Trojan Source) | a tabela Unicode do .NET em uso | `NoInvisibleChars` |
| Nomes reservados do Windows (CON, NUL, COM1...) | documentação da Microsoft | `SafeFileName` |
| Código Civil (Lei 10.406/2002), art. 132, § 3º | 2002 | `MinAge`, `MaxAge` |
| Tipo `datetime` do SQL Server (01/01/1753 a 31/12/9999) | SQL Server 2022 | `SqlDateTimeRange` |

## 11. Perguntas frequentes

**Por que meu campo nulo passou na validação?** Quase todas as regras consideram o nulo válido, para que o campo possa ser opcional. Para exigir o valor, comece com `Required()` (texto) ou `NotNull()`/`HasValue()` (outros tipos).

**Qual a diferença entre `Optional()` e simplesmente não usar `Required()`?** Sem `Required()`, só o nulo passa; `""` ainda é validado (e falha em `Email()`, por exemplo). Com `Optional()`, nulo, texto em branco e coleção vazia pulam as regras seguintes do campo.

**`IsDecimal()` aceita `1234.56`?** Depende da cultura. A regra sem parâmetro usa a cultura invariante (ponto decimal). Para texto digitado no Brasil, use `IsDecimal(CultureInfo.GetCultureInfo("pt-BR"))`, que aceita `1.234,56` e recusa `1234.56`.

**Por que `MinAge` pede um `IClock`?** Para que o resultado não dependa do dia em que o código roda. Em produção use `SystemClock.Instance`; nos testes, um relógio com data fixa.

**Como validar uma senha que não pode conter o login?** Use `StrongPasswordExcludingUser(PasswordOptions.Default, x => x.Login)`. O nome é diferente de `StrongPassword` de propósito: com o mesmo nome, `x => x.Login` ficaria ambíguo com a sobrecarga de mensagem dinâmica.

**Posso usar `When` dentro de `Or`?** Não. Coloque o `When` antes do `Or`, no próprio campo: `.When(x => x.IsCompany).Or(r => r.Cpf(), r => r.Cnpj())`.

**Como sei qual código de erro tratar no ERP?** Pelas classes `*ErrorCodes` do namespace `MaatLib.Rules` ou pela coluna "Código" do [catálogo](#4-catálogo-de-regras). Os códigos são estáveis; as mensagens podem mudar.
