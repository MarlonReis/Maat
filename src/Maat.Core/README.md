# Maat.Core

Núcleo da Maat, a biblioteca de validação regulatória brasileira. Traz o retorno `Result<T>` (padrão Either), os erros estruturados, a API fluente `Maat.For(...)` com as regras nomeadas e os blocos usados por todos os módulos de domínio: algoritmos de dígito verificador, normalização de texto, vigência, tabelas de domínio e validação de XML.

- Alvos: `netstandard2.0` e `net8.0`, compilado em C# 8 (funciona em C# 8, 9, 10 e superiores).
- Zero dependências: só a BCL.
- 100% de cobertura de linha, branch e método e 100% de mutantes mortos (Stryker.NET, nível `Complete`).
- API em inglês, mensagens padrão em pt-BR.

## Exemplo

```csharp
using MaatLib;

public sealed class Employee : IValidatable<Employee>
{
    public string? Cpf { get; set; }
    public string? Cnpj { get; set; }
    public string? Email { get; set; }
    public decimal Salary { get; set; }
    public decimal SalaryCap { get; set; }
    public bool IsCompany { get; set; }
    public Address? Address { get; set; }

    public Result<Employee> Validate() =>
        Maat.For(this)
            .Field(x => x.Cpf)
                .Required("Informe o CPF do colaborador.")
                .Cpf("O CPF {value} não é válido.")
            .Field(x => x.Email)
                .Required()
                .Email()
            .Field(x => x.Salary)
                .Positive()   // usa a mensagem padrão
                .LessThanOrEqual(x => x.SalaryCap, "O salário não pode passar de {compare}.", "RH001")
            .Field(x => x.Cnpj).When(x => x.IsCompany).Required().Cnpj()
            .Field(x => x.Address).Required().SetContract(new AddressContract())
            .Validate();
}

public sealed class AddressContract : Contract<Address>
{
    protected override IContractBuilder<Address> Define(IContractBuilder<Address> contract) =>
        contract
            .Field(x => x.ZipCode).Required().Length(8, "O CEP deve ter 8 dígitos.")
            .Field(x => x.City).Required();
}

string resposta = employee.Validate().Match(
    ok => "Colaborador válido.",
    errors => string.Join(Environment.NewLine, errors.Select(e => e.Message)));
```

Cada regra tem a assinatura `Regra(string? message = null, string? code = null)`, aceita os marcadores `{field}`, `{value}`, `{compare}`, `{min}` e `{max}`, e tem a sobrecarga `Regra(Func<T, string> message, string? code = null)` para montar a mensagem a partir do objeto. As regras são tipadas pelo campo: `Cpf()` só aparece para textos e `Positive()` só para números, e o compilador barra combinações erradas.

> **Por que `using MaatLib`?** Para `Maat.For(this)` compilar, nenhum namespace pode se chamar `Maat` (o C# encontraria o namespace antes da classe). Por isso os namespaces começam com `MaatLib`, enquanto o pacote NuGet e o assembly continuam se chamando `Maat.Core`.

## Regras disponíveis no Núcleo

| Regra | Tipos de campo | Código | Mensagem padrão |
|---|---|---|---|
| `Required()` | texto, objeto, tipo anulável | `MAAT.REQUIRED` | O campo {field} é obrigatório. (texto só com espaços também falha) |
| `NotNull()` / `Null()` | objeto, tipo anulável | `MAAT.NOT_NULL` / `MAAT.NULL` | O campo {field} não pode ser nulo. / deve ser nulo. |
| `NotEmpty()` / `Empty()` | texto, coleção (mantém o tipo do campo) | `MAAT.NOT_EMPTY` / `MAAT.EMPTY` | O campo {field} não pode ser vazio. / deve ser vazio. |
| `IsNumber()` | texto | `MAAT.NUMBER` | O campo {field} deve ser numérico. |
| `GreaterThan(v)` ou `GreaterThan(x => x.Outro)` | número, data, qualquer struct comparável e seu anulável | `MAAT.GREATER_THAN` | O campo {field} deve ser maior que {compare}. |
| `GreaterThanOrEqual`, `LessThan`, `LessThanOrEqual` | idem | `MAAT.GREATER_THAN_OR_EQUAL`, `MAAT.LESS_THAN`, `MAAT.LESS_THAN_OR_EQUAL` | ... {compare}. |
| `Equal(v)` / `NotEqual(v)`, também com `x => x.Outro` | qualquer tipo | `MAAT.EQUAL` / `MAAT.NOT_EQUAL` | O campo {field} deve ser igual a / diferente de {compare}. |
| `Between(min, max)` | número, data e anuláveis | `MAAT.BETWEEN` | O campo {field} deve estar entre {min} e {max}. |
| `Positive()`, `PositiveOrZero()`, `Negative()` | número e anuláveis | `MAAT.POSITIVE`, `MAAT.POSITIVE_OR_ZERO`, `MAAT.NEGATIVE` | ... maior que zero. / não pode ser negativo. / menor que zero. |
| `Length(min, max)`, `Length(n)`, `MinLength(n)`, `MaxLength(n)` | texto | `MAAT.LENGTH`, `MAAT.EXACT_LENGTH`, `MAAT.MIN_LENGTH`, `MAAT.MAX_LENGTH` | O campo {field} deve ter entre {min} e {max} caracteres. etc. |
| `Email()` | texto | `MAAT.EMAIL` | O campo {field} deve ser um e-mail válido. |
| `Matches(pattern)` | texto | `MAAT.MATCHES` | O campo {field} está em um formato inválido. |
| `Cpf()` | texto, com ou sem máscara | `MAAT.CPF.INVALID` | O CPF {value} não é válido. |
| `Cnpj()` | texto, numérico ou alfanumérico | `MAAT.CNPJ.INVALID` | O CNPJ {value} não é válido. |
| `SetContract(contrato)` | objeto | códigos do contrato filho | erros com caminho `Campo.Filho` |
| `Must(predicado)` | qualquer | `MAAT.PREDICATE.INVALID` | Escape para regras de negócio sem regra nomeada |

Todas as regras, exceto `Required`, `NotNull` e `NotEmpty`, consideram o valor nulo válido. Assim, `Cnpj()` sozinho torna o campo opcional, e `Required().Cnpj()` o torna obrigatório. Cada campo para na primeira regra que falha. `Validate()` acumula os erros de todos os campos, e `Validate(ValidationMode.FailFast)` para no primeiro campo com erro.

## O que o Núcleo oferece

| Área | Tipos | O que valida ou faz |
|---|---|---|
| Either | `Result<T>`, `Result`, `Unit` | `Success`/`Failure`, `Match`, `Switch`, `Map`, `Bind`, `MapErrors`, `GetValueOrDefault`, `TryGetValue`, `TryGetErrors`, `Combine` (2 a 8 resultados, acumulando erros) |
| Erros | `Error`, `ErrorCollection`, `Severity`, `CoreErrorCodes` | Erro com `Code`, `Field`, `Message` e `Severity`; coleção imutável e não vazia |
| API fluente | `Maat.For`, `IContractBuilder<T>`, `IRuleBuilder<T, TField>`, `IFieldRule<T, TField>`, `RuleOutcome` | `Field`, `When`, `WithMessage`, `WithCode`, `WithSeverity`, `WithName`, `Validate(ValidationMode)` e as regras da tabela acima |
| Contratos | `IValidator<TIn, TOut>`, `IValidationRule<T>`, `IValidatable<T>`, `Contract<T>`, `CompositeValidator<T>` | Validadores reutilizáveis e intercambiáveis |
| Mensagens | `IMessageProvider`, `DictionaryMessageProvider` | Troca das mensagens padrão por código |
| Algoritmos | `Modulo11`, `Modulo10`, `Luhn`, `Modulo7`, `Crc16Ccitt`, `WeightSequence`, `Modulo11Policy` | DV de CPF, CNPJ, chave de acesso, boleto, GTIN, ISIN, PIS; CRC do BR Code Pix |
| Texto | `Normalizer`, `Masker` | Só dígitos, só alfanuméricos, sem acentos, sem máscara, sequência repetida; aplicar máscara e ocultar dados (LGPD) |
| Tempo | `IClock`, `SystemClock`, `Validity`, `VersionedTable<TKey, TValue>` | Vigência de normas e alíquotas, sem sobreposição |
| Tabelas | `IDomainTable<TKey, TItem>`, `InMemoryTable`, `EmbeddedCsvReader`, `CsvTable`, `ITableProvider`, `EmbeddedTableProvider`, `FallbackTableProvider` | Tabelas de domínio embutidas em CSV, com atualização pelo ERP |
| XML | `IXmlSchemaValidator`, `XmlSchemaValidator`, `IXmlSignatureVerifier` | Validação por XSD com linha e coluna; porta para assinatura XMLDSig |
| Consultas | `IAsyncQuery<TRequest, TResponse>` | Porta para consultas externas, sem HTTP na lib |

## Mensagens e códigos

A mensagem de um erro é escolhida nesta ordem: a passada na regra (ou em `WithMessage`), a do `IMessageProvider` e a padrão em pt-BR. Os marcadores `{field}`, `{value}`, `{compare}`, `{min}` e `{max}` são preenchidos com cultura invariante.

| Código | Quando |
|---|---|
| `MAAT.REQUIRED` ... `MAAT.CNPJ.INVALID` | Regras nomeadas (tabela acima) |
| `MAAT.PREDICATE.INVALID` | `Must` não satisfeito |
| `MAAT.ALGORITHM.EMPTY_INPUT` | Sequência de dígitos vazia |
| `MAAT.ALGORITHM.NON_DIGIT` | Caractere que não é dígito |
| `MAAT.MASK.MISMATCH` | Valor incompatível com a máscara |
| `MAAT.VALIDITY.NOT_FOUND` | Sem valor vigente na data |
| `MAAT.TABLE.KEY_NOT_FOUND` | Chave inexistente na tabela |
| `MAAT.CSV.RESOURCE_NOT_FOUND` | Recurso CSV não encontrado |
| `MAAT.CSV.MISSING_HEADER` | CSV sem cabeçalho |
| `MAAT.CSV.COLUMN_COUNT_MISMATCH` | Linha com colunas a mais ou a menos |
| `MAAT.CSV.UNTERMINATED_QUOTE` | Aspas sem fechamento |
| `MAAT.XML.MALFORMED` | XML ilegível ou com DTD |
| `MAAT.XML.SCHEMA_VIOLATION` | Violação do XSD |

## Normas e versões consideradas

| Item | Norma |
|---|---|
| CPF | IN RFB 2.172/2024 (módulo 11, pesos 10 a 2 e 11 a 2) |
| CNPJ (numérico e alfanumérico) | IN RFB 2.119/2022 e IN RFB 2.229/2024 (módulo 11, pesos 2 a 9) |
| Chave de acesso NF-e, NFC-e, CT-e e MDF-e | MOC NF-e 7.0, leiaute 4.00 (módulo 11) |
| Boleto | FEBRABAN, leiaute de código de barras e linha digitável (módulos 10 e 11) |
| GTIN | GS1 General Specifications, seção 7.9 (módulo 10, pesos 3 e 1) |
| ISIN e cartões | ISO 6166 e ISO/IEC 7812-1 (Luhn) |
| BR Code Pix | Manual de Padrões para Iniciação do Pix (BACEN) e EMV QRCPS (CRC-16/CCITT-FALSE) |
| Ocultação de dados | LGPD, Lei 13.709/2018, art. 6º, III |

## Módulos que se apoiam no Núcleo

| Pacote | Área | Documentação |
|---|---|---|
| `Maat.Rules` | Validações genéricas: presença, texto, números, datas, coleções, formatos, enums, conversão, segurança de entrada e composição | [src/Maat.Rules/README.md](../Maat.Rules/README.md) |
| `Maat.Identity` | Cadastros e identificação: CPF, CNPJ, CAEPF, CNO, CIB, CNAE, título de eleitor, CEP, IBGE, país, CNS, GTIN e a base comum do Brasil | [src/Maat.Identity/README.md](../Maat.Identity/README.md) |
| `Maat.Tax` | Fiscal e tributário: IE, CFOP, CST, CSOSN, NCM, CEST, ICMS, IRRF, Simples Nacional, PGFN e reforma tributária | [src/Maat.Tax/README.md](../Maat.Tax/README.md) |
| `Maat.Labor` | Trabalhista e previdenciário: eSocial S-1.3, MTE, INSS e FGTS Digital | [src/Maat.Labor/README.md](../Maat.Labor/README.md) |

Veja [docs/architecture.md](../../docs/architecture.md) para o desenho completo e o roteiro de criação de novos módulos.
