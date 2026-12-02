# Arquitetura da Maat

Este documento descreve o Núcleo (`Maat.Core`) e as convenções que os módulos de domínio (Prompts 1 a 14) devem seguir. É o padrão de API para todas as bibliotecas do time.

## 1. Princípios

- **API em inglês, mensagens em pt-BR.** Tipos e membros seguem as Framework Design Guidelines da Microsoft. As mensagens padrão ficam em arquivos `.resx` em português.
- **C# 8, `netstandard2.0` e `net8.0`.** Nada posterior ao C# 8: sem records, `init`, file-scoped namespace, global using, `required` ou primary constructors. Atributos de nulidade ausentes em `netstandard2.0` entram como polyfills internos.
- **Zero dependências.** Nenhum `PackageReference` nas bibliotecas. O que exigiria pacote (XMLDSig, HTTP, JSON em `netstandard2.0`) vira uma porta (interface) sem implementação.
- **Either em tudo.** Todo método público de validação, criação ou cálculo devolve `Result<T>`. Exceções só para erro de programação (argumento nulo, estado `default` do struct, configuração inválida). Nenhum `try/catch` para controlar fluxo; a única captura do Núcleo traduz o `XmlException` do parser da BCL em `Result`.
- **SOLID.** Uma classe por regra ou algoritmo; novas UFs, versões de leiaute ou bancos entram como novas estratégias; implementações intercambiáveis cobertas pelos mesmos testes de contrato; interfaces pequenas; dependências (`IClock`, `ITableProvider`, portas de consulta) recebidas no construtor.
- **Qualidade imposta no build.** `TreatWarningsAsErrors`, `AnalysisLevel latest-all`, `EnforceCodeStyleInBuild`, XML docs obrigatórios (CS1591 é erro), 100% de cobertura e 100% de mutantes mortos, sem `// Stryker disable` e sem excluir arquivos.

## 2. O Either: `Result<T>`

```
Result<T> = Success(T) | Failure(ErrorCollection)
```

- `readonly struct`, imutável, com igualdade por valor. O `default` é um estado não inicializado: qualquer leitura lança `InvalidOperationException` (exceto `Equals`, `GetHashCode` e `ToString`).
- Fábricas na classe estática `Result`: `Success(value)`, `Success()` (para `Unit`), `Failure<T>(errors)`, `Failure<T>(error)`, `Failure<T>(code, message, field)`.
- Operações: `Match`, `Switch`, `Map`, `Bind`, `MapErrors`, `GetValueOrDefault`, `TryGetValue`, `TryGetErrors`, `Value` e `Errors`.
- `Result.Combine(...)` é a validação aplicativa: acumula os erros de todos os resultados, na ordem, em vez de parar no primeiro. Há versões de 2 a 8 resultados tipados com função de composição.
- As leis do functor e da mônada (identidade e composição do `Map`, identidades e associatividade do `Bind`) são testadas.

Cada `Error` tem `Code` estável (`MAAT.DOMINIO.MOTIVO`, como `MAAT.CPF.INVALID`), `Field` (caminho, como `Address.ZipCode`), `Message` e `Severity`. O ERP decide pelo código, nunca pelo texto.

## 3. A API fluente

```csharp
public Result<Employee> Validate() =>
    Maat.For(this)
        .Field(x => x.Cpf)
            .Required("Informe o CPF do colaborador.")
            .Cpf("O CPF {value} não é válido.")
        .Field(x => x.Salary)
            .Positive()
            .LessThanOrEqual(x => x.SalaryCap, "O salário não pode passar de {compare}.")
        .Field(x => x.Cnpj).When(x => x.IsCompany).Required().Cnpj()
        .Field(x => x.Address).Required().SetContract(new AddressContract())
        .Validate();
```

> **Namespaces `MaatLib`.** Em C#, um nome simples encontra primeiro um namespace com aquele nome. Se algum namespace se chamasse `Maat`, `Maat.For(...)` não compilaria (erro CS0234). Por isso os namespaces começam com `MaatLib` (`MaatLib`, `MaatLib.Fluent`, `MaatLib.Algorithms`...), enquanto pacotes e assemblies mantêm o nome `Maat.*` (`Maat.Core`, `Maat.Fiscal`...). Os módulos seguintes usam `MaatLib.<Dominio>` e põem as extensões de regra no namespace `MaatLib`, para que um único `using MaatLib;` traga todas as regras.

Como funciona:

1. `Maat.For(instance)` cria um `IContractBuilder<T>` novo, sem estado compartilhado.
2. `Field(x => x.Prop)` aceita só acesso direto a propriedade ou campo do parâmetro. O nome vira o `Error.Field`, e o delegate compilado fica em cache por membro (sem reflexão a cada validação).
3. O retorno é `IRuleBuilder<T, TField>`, **covariante em `TField`**. As regras são métodos de extensão sobre ele, tipados pelo campo: uma regra de `string?` aparece para campos `string` e `string?`, e o compilador impede `Cpf()` em um `decimal`.
4. `When(cond)` vale para as regras seguintes do mesmo campo; várias condições se somam. `WithMessage`, `WithCode` e `WithSeverity` valem para a regra imediatamente anterior. `WithName` muda o `{field}` sem mudar o caminho.
5. Cada campo para na primeira regra que falha. `Validate()` acumula todos os campos (`ValidationMode.Accumulate`); `Validate(ValidationMode.FailFast)` para no primeiro campo com erro.
6. `SetContract(contract)` valida o objeto filho com outro `IValidator<TField, TOut>` (normalmente um `Contract<TField>`), prefixando o caminho dos erros. Não roda quando o valor é nulo.

Escolha da mensagem: (1) a mensagem da própria regra ou de `WithMessage`; (2) a do `IMessageProvider` passado em `Maat.For(instance, provider)`, buscada pelo código original da regra; (3) a mensagem padrão da regra. Os marcadores `{field}`, `{value}` e os argumentos da regra (`{compare}`, `{min}`, `{max}`...) são substituídos com cultura invariante; marcadores desconhecidos ficam como estão.

## 4. Regras nomeadas

As regras nomeadas são a forma principal de validar. O Núcleo já traz `Required`, `NotNull`, `Null`, `NotEmpty`, `Empty`, `IsNumber`, `GreaterThan`, `GreaterThanOrEqual`, `LessThan`, `LessThanOrEqual` (com valor fixo ou `x => x.OutroCampo`), `Equal`, `NotEqual`, `Between`, `Positive`, `PositiveOrZero`, `Negative`, `Length`, `MinLength`, `MaxLength`, `Email`, `Matches`, `Cpf` e `Cnpj`. `Must` existe só como escape para regras de negócio sem regra nomeada.

As validações genéricas ficam no módulo `Maat.Rules` (Prompt 1): presença, texto, números, datas, coleções, comparação, formatos, enums, conversão (`ConvertTo` com `IValueConverter<TTarget>`), segurança de entrada e composição (`Or`, `Not`, `MustAsync`). As classes de extensão ficam no namespace `MaatLib`, as regras em `MaatLib.Rules.<Area>` e os códigos em `MaatLib.Rules.<Area>ErrorCodes`. O catálogo completo está em [src/Maat.Rules/README.md](../src/Maat.Rules/README.md). Os módulos de domínio devem reaproveitá-las antes de criar regra nova.

Os cadastros e identificação ficam no módulo `Maat.Identity` (Prompt 2), que referencia `Maat.Core` e `Maat.Rules`. Cada documento é um objeto de valor que herda de `Identifier<TSelf>` (`Create`, `IsValid`, `Value`, `Format()`, `Mask()`, igualdade ordinal) e fica em um namespace por órgão (`MaatLib.Identity.ReceitaFederal`, `.RfbRegistries`, `.Electoral`, `.Address`, `.Health`, `.Gs1`), para não colidir com as regras fluentes de mesmo nome; a base comum do país fica em `MaatLib.Brazil`. Os códigos ficam em `MaatLib.Identity.<Area>ErrorCodes`, as tabelas oficiais em CSV embutido lidas por `IdentityTables` (trocável por `ITableProvider`) e as consultas externas são portas (`ICpfStatusQuery`, `ICnpjStatusQuery`, `IVoterStatusQuery`, `ICnsRegistryQuery`, `IGtinRegistryQuery`). Os próximos módulos devem receber esses objetos de valor em vez de revalidar texto. O catálogo está em [src/Maat.Identity/README.md](../src/Maat.Identity/README.md).

Recursos da API fluente usados pelos módulos:

- `IAsyncFieldRule<T, TField>` e `AddAsyncRule`, para regras que consultam E/S; o contrato é então validado com `ValidateAsync(cancellationToken)`, e `Validate()` lança `InvalidOperationException`.
- `Include(IValidator<T, T>)`, para juntar outro contrato do mesmo tipo.
- `AddContract` com erros de caminho começando por `[`, que entram sem ponto: é assim que `ForEach` produz `Items[3].Price`.
- Regras de coleção que mantêm o tipo do campo (`where TField : class?, IEnumerable?`), para que `NotEmpty()` possa vir antes de regras tipadas nos itens.

### Como escrever uma regra (módulos 1 a 14)

Cada regra é uma classe `internal sealed` que implementa `IFieldRule<T, TField>` e é exposta por um método de extensão público com duas sobrecargas:

```csharp
internal sealed class CepRule<T> : IFieldRule<T, string?>
{
    internal static CepRule<T> Instance { get; } = new CepRule<T>();

    public string Code => CepErrorCodes.Invalid;            // "MAAT.CEP.INVALID"
    public string DefaultMessage => CepMessages.Invalid;     // "O CEP {value} não é válido." (.resx)

    public RuleOutcome Evaluate(T instance, string? value) =>
        value is null || Cep.Create(value).IsSuccess ? RuleOutcome.Valid : RuleOutcome.Invalid();
}

namespace MaatLib
{
    public static class CepRuleExtensions
    {
        public static IRuleBuilder<T, string?> Cep<T>(this IRuleBuilder<T, string?> builder, string? message = null, string? code = null) =>
            (builder ?? throw new ArgumentNullException(nameof(builder))).AddRule(CepRule<T>.Instance, message, code);

        public static IRuleBuilder<T, string?> Cep<T>(this IRuleBuilder<T, string?> builder, Func<T, string> message, string? code = null) =>
            (builder ?? throw new ArgumentNullException(nameof(builder))).AddRule(CepRule<T>.Instance, message, code);
    }
}
```

A regra é genérica em `T` porque a variância de `IFieldRule<in T, in TField>` só vale para tipos de referência, e o objeto validado pode ser um struct.

Regras:

- **Nulo é válido**, exceto nas regras de obrigatoriedade (`Required`, `NotNull`). Assim `Cpf()` sozinho torna o campo opcional.
- Regras que comparam com outro campo recebem `Func<T, TCompare>` e informam o valor em `RuleOutcome.Invalid().WithArgument("compare", valor)`.
- Para tipos de referência, a extensão recebe `IRuleBuilder<T, TField?>`; para tipos de valor, `IRuleBuilder<T, TField>` e, se fizer sentido, uma sobrecarga para `TField?`.
- Códigos em classes estáticas de constantes (`CpfErrorCodes.Invalid = "MAAT.CPF.INVALID"`), mensagens em `.resx` em pt-BR acessadas por propriedades com `nameof`.

## 5. Objetos de valor ("parse, don't validate")

Documentos (CPF, CNPJ, IE, chave de acesso...) também existem como objetos de valor:

- `sealed class`, construtor privado, `IEquatable<T>`.
- `public static Result<Cpf> Create(string text)`: normaliza, valida e devolve o objeto ou os erros.
- Propriedade `Value` normalizada (só dígitos ou alfanuméricos maiúsculos) e `Format()` com a máscara oficial.
- Depois de criado, o tipo garante a validade; as camadas seguintes não revalidam.

## 6. Portas

| Porta | Uso |
|---|---|
| `IClock` | Data atual para regras de vigência (`SystemClock.Instance` em produção, relógio fixo nos testes) |
| `ITableProvider` | Tabelas de domínio mais novas fornecidas pelo ERP, com `FallbackTableProvider(erp, new EmbeddedTableProvider(...))` |
| `IXmlSignatureVerifier` | Assinatura XMLDSig (implementada fora da lib) |
| `IAsyncQuery<TRequest, TResponse>` | Consultas externas: `Task<Result<T>> XxxAsync(..., CancellationToken cancellationToken = default)`, sem HTTP na lib; falha de comunicação vira `Failure` |

## 7. Blocos reutilizáveis

- **Algoritmos** (`Maat.Core.Algorithms`): `Modulo11` com `WeightSequence` (`Ascending`, `Descending`, `Cyclic`, `Explicit`) e `Modulo11Policy` (`Complement(whenTen, whenEleven)`, `Remainder(whenTen)`); `Modulo10` (FEBRABAN/Luhn e GTIN); `Luhn`; `Modulo7`; `Crc16Ccitt`.
- **Texto** (`Maat.Core.Text`): `Normalizer` e `Masker` (máscara `0` dígito, `A` letra, `*` alfanumérico; `Redact` para LGPD).
- **Tempo** (`Maat.Core.Time`): `Validity` e `VersionedTable<TKey, TValue>`, que recusa vigências sobrepostas na construção.
- **Tabelas** (`Maat.Core.Tables`): `EmbeddedCsvReader` (UTF-8, `;`, aspas RFC 4180, metadados `# chave: valor`), `CsvTable`, `InMemoryTable`.
- **XML** (`Maat.Core.Xml`): `XmlSchemaValidator`, com XSD embutido, cache thread-safe, DTD proibido e um erro por violação com linha e coluna.

## 8. Roteiro para criar um módulo

1. Criar `src/Maat.<Modulo>/Maat.<Modulo>.csproj` (herda `src/Directory.Build.props`) com `<RootNamespace>MaatLib.<Modulo></RootNamespace>` e `ProjectReference` para `Maat.Core`, sem `PackageReference`.
2. Criar `tests/Maat.<Modulo>.Tests/` (herda `tests/Directory.Build.props`) com `stryker-config.json` copiado do Núcleo, trocando o nome do projeto, e `<Include>[Maat.<Modulo>]*</Include>` no `.csproj`, para a cobertura medir só o módulo. Acrescentar o módulo na matriz do job `mutation` do `ci.yml` e na lista de arquivos enviados ao Codecov.
3. Escrever os objetos de valor, as regras (`IFieldRule`) e as extensões fluentes, com códigos `MAAT.<DOMINIO>.<MOTIVO>` e mensagens em `.resx`.
4. Documentar todo membro público com `<summary>`, `<param>`, `<returns>` (sucesso e cada código de erro), `<remarks>` com a norma de origem e `<example>` nos pontos de entrada.
5. Testar no padrão `Metodo_Cenario_ResultadoEsperado`, com `[Theory]` e dados reais, sempre verificando o código de erro exato. Fakes escritos à mão, sem bibliotecas de mock ou asserção.
6. Rodar `./build.sh` até passar: build sem avisos, 100% de cobertura e 100% de mutantes mortos. Mutante equivalente se resolve refatorando o código, nunca com supressão.
7. Escrever o `README.md` do módulo com as validações, exemplos e a versão das normas e leiautes.
