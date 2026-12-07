# Maat.Finance

Financeiro e pagamentos da Maat: as validações que um ERP brasileiro faz antes de pagar um boleto, enviar um Pix, gravar uma conta bancária, conceder crédito ou chamar uma API do Open Finance. O módulo cobre o Banco Central (COMPE, ISPB, agência e conta com o DV de cada banco, tipos de conta, indicadores de referência e o marco cambial), o CMN (CET, teto do cheque especial e do rotativo, estágios de risco da Resolução 4.966, margem consignável e correspondentes), o Pix (chaves, BR Code com CRC16, EndToEndId, txid, limite noturno, MED, Pix Automático, Pix Agendado e cobrança com vencimento), o Open Finance (consentimento, FAPI, iniciação de pagamento e as portas de diretório e de JSON Schema) e a FEBRABAN (código de barras e linha digitável do boleto com o fator de vencimento reiniciado em 22/02/2025, arrecadação de 48 dígitos, CNAB 240 e 400 em streaming e as ocorrências do retorno). Ele estende a API fluente do [Maat.Core](../../README.md) (`Maat.For(this).Field(...)`) e se apoia no [Maat.Rules](../Maat.Rules/README.md) e no [Maat.Identity](../Maat.Identity/README.md).

- Alvos: `netstandard2.0` e `net8.0`, compilado em C# 8.
- Zero dependências: só a BCL e os módulos `Maat.Core`, `Maat.Rules` e `Maat.Identity`. Nenhum `PackageReference` na biblioteca.
- 100% de cobertura de linha, branch e método e 100% de mutantes mortos (Stryker.NET, nível `Complete`), sem supressões.
- 42 regras fluentes (84 sobrecargas, contando as duas formas de mensagem) e 88 códigos de erro estáveis `MAAT.<AREA>.<MOTIVO>`, nas áreas `BANK`, `PIX`, `OPENFINANCE`, `BOLETO` e `CNAB`.
- O DV de agência e conta é uma estratégia por banco (`IAccountCheckDigitCalculator`), registrada pelo código COMPE; os leiautes CNAB são declarados em dados, e o leiaute de um banco é só mais um `CnabLayout`.
- Consultas externas (diretório de participantes e JSON Schema do Open Finance) são portas: interfaces que o seu sistema implementa, sem HTTP dentro da biblioteca.

## Sumário

1. [Instalação](#1-instalação)
2. [Primeiro uso](#2-primeiro-uso)
3. [Conceitos](#3-conceitos)
4. [Catálogo de regras](#4-catálogo-de-regras)
5. [Objetos de valor e cálculos](#5-objetos-de-valor-e-cálculos)
6. [Boleto e fator de vencimento](#6-boleto-e-fator-de-vencimento)
7. [CNAB 240 e 400](#7-cnab-240-e-400)
8. [Tabelas embutidas](#8-tabelas-embutidas)
9. [Personalização](#9-personalização)
10. [Códigos de erro](#10-códigos-de-erro)
11. [Qualidade e build](#11-qualidade-e-build)
12. [Normas e versões](#12-normas-e-versões)
13. [Arquitetura](#13-arquitetura)
14. [Perguntas frequentes](#14-perguntas-frequentes)

## 1. Instalação

```bash
dotnet add package Maat.Finance
```

Dentro deste repositório, use a referência de projeto:

```xml
<ProjectReference Include="..\..\src\Maat.Finance\Maat.Finance.csproj" />
```

Um único `using MaatLib;` traz `Maat.For` e todas as regras fluentes, porque as classes de extensão (`BacenRules`, `CmnRules`, `PixRules`, `OpenFinanceRules` e `FebrabanRules`) ficam no namespace `MaatLib`. Os tipos ficam em namespaces por área:

| Namespace | Tipos |
|---|---|
| `MaatLib.Finance` | `FinanceTables`, `FinanceCode<TSelf>` e os códigos de erro (`BankErrorCodes`, `PixErrorCodes`, `OpenFinanceErrorCodes`, `BoletoErrorCodes`, `CnabErrorCodes`) |
| `MaatLib.Finance.Bacen` | `Compe`, `Ispb`, `FinancialInstitution`, `BankAccount`, `IAccountCheckDigitCalculator`, `BancoDoBrasilCheckDigit`, `BradescoCheckDigit`, `ItauCheckDigit`, `AccountCheckDigits`, `AccountType`, `AccountTypes`, `ReferenceIndex`, `ReferenceIndexes`, `FxPurpose`, `ExchangeLimits` |
| `MaatLib.Finance.Cmn` | `CashFlow`, `EffectiveCost`, `CreditLimits`, `CreditStage`, `CreditStages`, `ConsignedRegime`, `ConsignedProduct`, `ConsignedMargin`, `BankingCorrespondent` |
| `MaatLib.Finance.Pix` | `PixKey`, `PixKeyType`, `BrCode`, `EndToEndId`, `TxId`, `PixNightLimit`, `MedDeadlines`, `PixAutomatic`, `PixRecurrence`, `DueChargeTerms`, `ChargeComponent`, `FixedDateDiscount` |
| `MaatLib.Finance.OpenFinance` | `ConsentStatus`, `ConsentRules`, `FapiSecurity`, `PaymentInitiation`, `LocalInstrument`, `IParticipantDirectory`, `IJsonSchemaValidator` |
| `MaatLib.Finance.Febraban` | `BoletoBarcode`, `BoletoLine`, `DueDateFactor`, `CollectionCode`, `CnabLayout`, `CnabRecordLayout`, `CnabRecordRole`, `CnabField`, `CnabFieldType`, `CnabLayouts`, `CnabReader`, `CnabRecord`, `CnabSummary`, `CnabOccurrence` |

## 2. Primeiro uso

Um pagamento que pode sair por Pix ou por boleto, com a conta de origem:

```csharp
using MaatLib;

public enum PaymentType { Pix, Boleto }

public sealed class Payment
{
    public PaymentType PaymentType { get; set; }
    public string? PixKey { get; set; }
    public string? Barcode { get; set; }
    public string? BankCode { get; set; }
    public string? Account { get; set; }
    public decimal Amount { get; set; }
    public DateTime Moment { get; set; }

    public Result<Payment> Validate() =>
        Maat.For(this)
            .Field(x => x.PixKey).When(x => x.PaymentType == PaymentType.Pix).Required().PixKey("A chave Pix {value} não é válida.")
            .Field(x => x.Barcode).When(x => x.PaymentType == PaymentType.Boleto).Required().BoletoLine()
            .Field(x => x.BankCode).Required().Compe()
            .Field(x => x.Account).Required().BankAccount(x => x.BankCode)
            .Field(x => x.Amount).When(x => x.PaymentType == PaymentType.Pix).WithinNightLimit(x => x.Moment, _ => 1000m)
            .Validate();
}
```

Com chave, conta e valor corretos, `Validate()` devolve sucesso. Com a conta `0001-9/00012345-6` no Banco do Brasil, devolve:

```text
MAAT.BANK.ACCOUNT  Account  O campo Account deve ser agência e conta válidas para o banco 001.
```

## 3. Conceitos

- **Nulo é válido.** Toda regra deste módulo aceita o campo nulo; combine com `Required()` do Núcleo para exigir o campo. As exceções são as regras sobre `decimal` (que não é anulável) e `ConsistentCet`, que falha quando as parcelas são nulas, porque sem elas não há CET a conferir.
- **Duas sobrecargas por regra.** Uma recebe a mensagem como texto opcional com marcadores (`{field}`, `{value}`, `{compare}`) e um código opcional; a outra recebe uma função que monta a mensagem a partir do objeto validado. Valores em `{compare}` saem com ponto decimal (`1000`, `350.00`) e datas em `dd/MM/yyyy`.
- **Regras que dependem de hoje** (`ScheduledPix`) recebem um `IClock`, para teste e para reprocessar uma data passada.
- **Objetos de valor** (`Compe`, `Ispb`, `BankAccount`, `FxPurpose`, `PixKey`, `BrCode`, `EndToEndId`, `TxId`, `BoletoBarcode`, `BoletoLine`, `CollectionCode`) são imutáveis, comparam por valor e têm `Create(texto)` (que devolve `Result<T>` com o motivo da falha) e `IsValid(texto)`. `Create` aceita o texto com máscara e espaços onde o documento costuma vir formatado (linha digitável, CPF e CNPJ da chave Pix, agência e conta).
- **Cálculos** devolvem `Result<T>`: entrada fora do domínio (renda negativa, fator zero, fluxos vazios) vira falha com código, nunca exceção. Exceção só para erro de programação (argumento nulo, enum fora do intervalo).
- **Portas.** A biblioteca não faz HTTP: `IParticipantDirectory` consulta o diretório de participantes do Open Finance e `IJsonSchemaValidator` valida o JSON contra o esquema da especificação. Uma falha da porta (`Result.Failure`) é tratada como recusa.

## 4. Catálogo de regras

Todas as regras ficam no namespace `MaatLib` e têm as duas sobrecargas descritas acima. `{compare}` aparece na mensagem padrão das regras que comparam com outro valor (banco, limite, prazo).

### Banco Central (`BacenRules`)

| Regra | Campo | Código | O que exige |
|---|---|---|---|
| `Compe()` | `string?` | `MAAT.BANK.COMPE` | Exige código COMPE de 3 dígitos existente na tabela de instituições. |
| `Ispb()` | `string?` | `MAAT.BANK.ISPB` | Exige ISPB com 8 dígitos. |
| `BankAccount(bankCode)` | `string?` | `MAAT.BANK.ACCOUNT` | Exige agência e conta no formato `agência[-dv]/conta-dv`, com os DV conferidos pela estratégia do banco. |
| `AccountType()` | `string?` | `MAAT.BANK.ACCOUNT_TYPE` | Exige tipo de conta ISO 20022: CACC, SVGS, TRAN ou SLRY. |
| `ReferenceIndex()` | `string?` | `MAAT.BANK.REFERENCE_INDEX` | Exige indicador de referência SELIC, CDI, TR, IPCA ou PTAX, sem diferenciar maiúsculas. |
| `FxPurpose()` | `string?` | `MAAT.BANK.FX_PURPOSE` | Exige código de finalidade de câmbio de 5 dígitos existente na tabela. |
| `InformalExchangeLimit()` | `decimal` | `MAAT.BANK.INFORMAL_EXCHANGE` | Exige valor positivo e de até US$ 500 na troca eventual de moeda em espécie entre pessoas físicas. |
| `CashDeclared(declared)` | `decimal` | `MAAT.BANK.CASH_DECLARATION` | Exige a declaração de porte de valores quando o valor passa de US$ 10.000. |

### CMN (`CmnRules`)

| Regra | Campo | Código | O que exige |
|---|---|---|---|
| `ConsistentCet(financedAmount, releaseDate, flows)` | `decimal` | `MAAT.BANK.CET` | Exige CET anual positivo e coerente com o valor liberado e as parcelas, com tolerância de meio centésimo. |
| `OverdraftRate()` | `decimal` | `MAAT.BANK.OVERDRAFT_RATE` | Exige juros do cheque especial entre 0% e 8% ao mês. |
| `RevolvingCharges(principal)` | `decimal` | `MAAT.BANK.REVOLVING_CHARGES` | Exige encargos do rotativo do cartão entre zero e 100% do valor original da dívida. |
| `CreditStage(daysOverdue)` | `CreditStage` | `MAAT.BANK.CREDIT_STAGE` | Exige estágio de risco definido e não melhor que o mínimo do atraso (acima de 30 dias, estágio 2; acima de 90, estágio 3). |
| `ExpectedLoss(exposure)` | `decimal` | `MAAT.BANK.EXPECTED_LOSS` | Exige perda esperada entre zero e a exposição. |
| `WithinConsignedMargin(netIncome, regime, product)` | `decimal` | `MAAT.BANK.CONSIGNED_MARGIN` | Exige parcela até a margem consignável do produto no regime; `{compare}` recebe a margem. |
| `CorrespondentFee()` | `decimal` | `MAAT.BANK.CORRESPONDENT_FEE` | Exige tarifa zero cobrada pelo correspondente no País por conta própria. |

### Pix (`PixRules`)

| Regra | Campo | Código | O que exige |
|---|---|---|---|
| `PixKey()` | `string?` | `MAAT.PIX.KEY` | Exige chave Pix válida de qualquer tipo (CPF, CNPJ, e-mail, celular ou aleatória). |
| `PixKey(type)` | `string?` | `MAAT.PIX.KEY_OF_TYPE` | Exige chave Pix válida do tipo informado. |
| `BrCode()` | `string?` | `MAAT.PIX.BRCODE` | Exige BR Code do Pix válido (TLV EMV, GUI br.gov.bcb.pix, campos obrigatórios e CRC16). |
| `EndToEndId()` | `string?` | `MAAT.PIX.END_TO_END_ID` | Exige EndToEndId de 32 caracteres (E ou D, ISPB, data e hora UTC e 11 caracteres). |
| `StaticTxId()` | `string?` | `MAAT.PIX.STATIC_TXID` | Exige txid de QR Code estático: 1 a 25 letras ou dígitos. |
| `DynamicTxId()` | `string?` | `MAAT.PIX.DYNAMIC_TXID` | Exige txid de cobrança dinâmica: 26 a 35 letras ou dígitos. |
| `WithinNightLimit(moment, limit)` | `decimal` | `MAAT.PIX.NIGHT_LIMIT` | Exige valor até o limite noturno quando a transação ocorre das 20h às 6h. |
| `MedRequestInTime(transactionDate)` | `DateTime?` | `MAAT.PIX.MED_DEADLINE` | Exige pedido de devolução pelo MED em até 80 dias da transação. |
| `MedContestationInTime(returnDate)` | `DateTime?` | `MAAT.PIX.MED_CONTESTATION` | Exige contestação da devolução em até 30 dias (devoluções até 31/08/2026) ou 80 dias (a partir de 01/09/2026). |
| `AutomaticPixWindow(dueDate)` | `DateTime?` | `MAAT.PIX.AUTOMATIC_WINDOW` | Exige envio da cobrança do Pix Automático entre 10 e 2 dias antes do pagamento. |
| `ScheduledPix(clock)` | `DateTime?` | `MAAT.PIX.SCHEDULE` | Exige data de agendamento futura. |
| `PixRecurrence()` | `string?` | `MAAT.PIX.RECURRENCE` | Exige periodicidade do Pix Automático: SEMANAL, MENSAL, TRIMESTRAL, SEMESTRAL ou ANUAL. |
| `ValidDueCharge()` | `DueChargeTerms?` | `MAAT.PIX.DUE_CHARGE` | Exige condições válidas de cobrança com vencimento (cobv); os erros detalhados vêm de `DueChargeTerms.Validate`. |

### Open Finance (`OpenFinanceRules`)

| Regra | Campo | Código | O que exige |
|---|---|---|---|
| `ConsentExpiration(createdAt)` | `DateTime?` | `MAAT.OPENFINANCE.CONSENT_EXPIRATION` | Exige expiração depois da criação e em até 12 meses. |
| `ConsentStatus()` | `string?` | `MAAT.OPENFINANCE.CONSENT_STATUS` | Exige situação de consentimento da API. |
| `ConsentTransition(previous)` | `ConsentStatus` | `MAAT.OPENFINANCE.CONSENT_TRANSITION` | Exige transição permitida a partir da situação anterior. |
| `ConsentPermissions()` | `IEnumerable<string>?` | `MAAT.OPENFINANCE.CONSENT_PERMISSIONS` | Exige permissões conhecidas, sem repetição e com RESOURCES_READ. |
| `FapiSigningAlgorithm()` | `string?` | `MAAT.OPENFINANCE.SIGNING_ALGORITHM` | Exige algoritmo de assinatura PS256. |
| `FapiTlsVersion()` | `string?` | `MAAT.OPENFINANCE.TLS_VERSION` | Exige TLS 1.2 ou 1.3. |
| `CertificateBound(certificateThumbprint)` | `string?` | `MAAT.OPENFINANCE.CERTIFICATE_BINDING` | Exige que o `cnf.x5t#S256` do token seja a impressão digital do certificado do cliente. |
| `ValidPaymentInitiation()` | `PaymentInitiation?` | `MAAT.OPENFINANCE.PAYMENT` | Exige iniciação de pagamento válida; os erros detalhados vêm de `PaymentInitiation.Validate`. |
| `ActiveParticipant(directory)` (assíncrona) | `string?` | `MAAT.OPENFINANCE.PARTICIPANT` | Exige organização ativa no diretório de participantes (regra assíncrona). |
| `MatchesOpenFinanceSchema(validator, schemaId)` (assíncrona) | `string?` | `MAAT.OPENFINANCE.SCHEMA` | Exige payload JSON conforme o esquema OpenAPI da versão (regra assíncrona). |

### FEBRABAN (`FebrabanRules`)

| Regra | Campo | Código | O que exige |
|---|---|---|---|
| `BoletoBarcode()` | `string?` | `MAAT.BOLETO.BARCODE` | Exige código de barras de boleto com 44 dígitos e DV geral em módulo 11. |
| `BoletoLine()` | `string?` | `MAAT.BOLETO.LINE` | Exige linha digitável com 47 dígitos, DV dos campos em módulo 10 e DV geral em módulo 11. |
| `CollectionCode()` | `string?` | `MAAT.BOLETO.COLLECTION` | Exige código de arrecadação de 44 ou 48 dígitos com os DV em módulo 10 ou 11. |
| `CnabOccurrence(bankCode)` | `string?` | `MAAT.CNAB.OCCURRENCE` | Exige código de ocorrência do retorno CNAB existente para o banco ou no padrão FEBRABAN. |
## 5. Objetos de valor e cálculos

```csharp
// Banco Central
Compe.Create("341").Value.Institution.Name;                           // "Itaú Unibanco S.A."
BankAccount.Create("001", "0001-9/00012345-5").Value.ToString();      // "001 0001-9/00012345-5"
BankAccount.IsValid("341", "0057/12345-7");                           // true (Itaú: módulo 10, agência sem DV)
AccountTypes.ToCode(AccountType.Savings);                             // "SVGS"
ReferenceIndexes.SgsSeries(ReferenceIndexes.Parse("ipca").Value);   // 433 (série do SGS)
ExchangeLimits.RequiresCashDeclaration(10000.01m);                    // true

// CMN
var parcelas = new[] { new CashFlow(new DateTime(2027, 1, 1), 1100m) };
EffectiveCost.Check(10m, 1000m, new DateTime(2026, 1, 1), parcelas);  // sucesso: 10% a.a.
CreditStages.MinimumFor(45);                                          // CreditStage.Stage2
ConsignedMargin.Available(1000m, ConsignedRegime.Inss, ConsignedProduct.Loan); // 350
CreditLimits.IsOverdraftRateAllowed(8.01m);                           // false

// Pix
PixKey.Create("A@B.COM").Value.Type;                                  // PixKeyType.Email (valor "a@b.com")
var qr = BrCode.CreateStatic("+5511912345678", "Loja Exemplo", "SAO PAULO", 10.50m, "PEDIDO123").Value;
qr.Payload;   // "00020126360014br.gov.bcb.pix0114+5511912345678520400005303986540510.505802BR5912Loja Exemplo6009SAO PAULO62130509PEDIDO12363044DE3"
BrCode.Parse(qr.Payload).Value.Amount;                                // 10.50
EndToEndId.Create("E9040088820260115143012345abcdeF").Value.Ispb;     // "90400888"
TxId.IsValidDynamic("PEDIDO123");                                     // false (dinâmico exige 26 a 35)
PixNightLimit.IsWithinLimit(1500m, new DateTime(2026, 5, 20, 21, 0, 0)); // false (das 20 h às 6 h, até R$ 1.000)
MedDeadlines.ContestationDeadline(new DateTime(2026, 9, 1));          // 20/11/2026 (80 dias a partir de 01/09/2026)
PixAutomatic.IsInstructionInWindow(new DateTime(2026, 5, 18), new DateTime(2026, 5, 20)); // true

// Open Finance
ConsentRules.CanTransition(ConsentStatus.Authorised, ConsentStatus.Consumed);  // true
ConsentRules.ValidatePermissions(new[] { "ACCOUNTS_READ" }).IsFailure;         // true (falta RESOURCES_READ)
FapiSecurity.IsSigningAlgorithmAllowed("RS256");                                // false (só PS256)
```

## 6. Boleto e fator de vencimento

O boleto tem duas representações: o código de barras de 44 dígitos (`BoletoBarcode`, DV geral em módulo 11 na posição 5) e a linha digitável de 47 (`BoletoLine`, três campos com DV em módulo 10). Uma converte na outra:

```csharp
var linha = BoletoLine.Create("00190.00009 01234.567897 01234.567897 1 13270000015000").Value;
var barras = linha.ToBarcode();
barras.Value;                                  // "00191132700000150000000001234567890123456789"
barras.BankCode;                               // "001"
barras.Amount;                                 // 150.00
barras.DueDate(new DateTime(2026, 1, 1)).Value; // 15/01/2026
barras.ToLine().Format();                      // "00190.00009 01234.567897 01234.567897 1 13270000015000"
```

O fator de vencimento conta os dias desde 07/10/1997 e chegou a 9999 em 21/02/2025. Em 22/02/2025 ele voltou a 1000 (Carta Circular FEBRABAN), e cada fator passou a valer para duas datas distantes 9000 dias. `DueDateFactor.ToDate` escolhe a data mais próxima da data de referência que você informa (a de emissão ou a de hoje):

```csharp
DueDateFactor.FromDate(new DateTime(2025, 2, 21)).Value;          // 9999
DueDateFactor.FromDate(new DateTime(2025, 2, 22)).Value;          // 1000
DueDateFactor.FromDate(new DateTime(2025, 2, 23)).Value;          // 1001
DueDateFactor.ToDate(1000, new DateTime(2025, 3, 1)).Value;       // 22/02/2025
DueDateFactor.ToDate(1000, new DateTime(2000, 7, 3)).Value;       // 03/07/2000
```

O fator 0 indica boleto sem vencimento: `BoletoBarcode.HasDueDate` é `false` e `DueDate` devolve falha.

A arrecadação (contas de consumo, tributos e convênios) tem outro formato e fica em `CollectionCode`: 44 dígitos no código de barras e 48 na linha (quatro blocos de 11 com DV). O terceiro dígito (identificador de valor) escolhe o módulo: 6 ou 7 usam módulo 10, 8 ou 9 usam módulo 11.

```csharp
var conta = CollectionCode.Create("816300000014500123455551555555555559555555555559").Value;
conta.Value;        // "81630000001500123455555555555555555555555555"
conta.Segment;      // '1' (prefeituras)
conta.UsesModulo10; // true
```

## 7. CNAB 240 e 400

`CnabReader` lê o arquivo linha a linha de um `TextReader`, sem carregar tudo na memória. Cada registro é reconhecido pelos seletores do leiaute (posição e caractere fixos, como o tipo de registro na posição 8 e o segmento na 14) e tem os campos recortados por posição.

```csharp
using (var arquivo = File.OpenText("retorno.ret"))
{
    foreach (var registro in CnabReader.ReadRecords(arquivo, CnabLayouts.Febraban240))
    {
        if (registro.TryGetValue(out var r) && r.Layout.Name == "SegmentoT")
        {
            var nossoNumero = r.Fields["NossoNumero"];
        }
    }
}

var resumo = CnabReader.Validate(new StringReader(conteudo), CnabLayouts.Febraban240);
// sucesso: resumo.Value.Records, Batches e Details
// falha: um erro por linha (MAAT.CNAB.LENGTH, RECORD, NUMERIC, ORDER, COUNT ou SEQUENCE)
```

`Validate` confere o tamanho de cada linha, o tipo de cada registro, os campos numéricos, a ordem (header de arquivo, lotes com header, detalhes e trailer, trailer de arquivo), o sequencial dos detalhes no lote e no arquivo e as quantidades informadas nos trailers.

Leiautes prontos:

| Leiaute | Registros |
|---|---|
| `CnabLayouts.Febraban240` | HeaderArquivo, HeaderLote, segmentos P, Q e R (remessa), T e U (retorno), TrailerLote e TrailerArquivo, conforme o Layout Padrão FEBRABAN 240 versão 10.11 |
| `CnabLayouts.Cnab400` | Header (0), Detalhe (1) e Trailer (9), com o tipo de registro na posição 1, a ocorrência em 109 e o sequencial em 395 |

O leiaute de um banco é um `CnabLayout` declarado em dados, sem herança:

```csharp
var leiaute = new CnabLayout("Banco X 400", 400, new[]
{
    new CnabRecordLayout("Header", CnabRecordRole.FileHeader, new Dictionary<int, char> { [1] = '0' }, new CnabField[0]),
    new CnabRecordLayout("Detalhe", CnabRecordRole.Detail, new Dictionary<int, char> { [1] = '1' },
        new[] { new CnabField("Ocorrencia", 109, 2, CnabFieldType.Numeric), new CnabField("Sequencial", 395, 6, CnabFieldType.Numeric) }),
    new CnabRecordLayout("Trailer", CnabRecordRole.FileTrailer, new Dictionary<int, char> { [1] = '9' }, new CnabField[0]),
});
```

Os códigos de ocorrência do retorno ficam em `FinanceTables.FindOccurrence(banco, código)`: primeiro o código próprio do banco, depois o padrão FEBRABAN (banco `000`).

```csharp
FinanceTables.Embedded.FindOccurrence("341", "06").Value.Description; // "Liquidação" (padrão FEBRABAN)
FinanceTables.Embedded.FindOccurrence("341", "10").Value.Description; // "Baixa por ter sido liquidado" (Itaú)
```

## 8. Tabelas embutidas

As tabelas ficam em `Resources/Tables/*.csv` (separador `;`, cabeçalho de metadados com `#`), lidas sob demanda e guardadas em memória por `FinanceTables`.

| Tabela | Conteúdo |
|---|---|
| `instituicoes` | COMPE, ISPB e nome das principais instituições participantes do STR e do SPI |
| `cambio-finalidades` | códigos de finalidade das operações de câmbio |
| `cnab-ocorrencias` | ocorrências do retorno: padrão FEBRABAN (banco `000`) e códigos próprios de bancos |

Data de referência dos dados: 07/12/2026. A relação de instituições do Banco Central muda com frequência; para usar a lista completa, ou atualizar uma tabela sem nova versão da biblioteca, entregue o CSV pelo seu provedor:

```csharp
var tabelas = new FinanceTables(new FallbackTableProvider(meuProvedor, FinanceTables.EmbeddedProvider));
Compe.Create("336", tabelas);
FxPurpose.Create("12005", tabelas);
```

## 9. Personalização

**DV de agência e conta.** Cada banco é uma estratégia `IAccountCheckDigitCalculator`, registrada pelo código COMPE em `AccountCheckDigits`. O registro padrão tem Banco do Brasil (001), Bradesco (237) e Itaú (341); bancos sem estratégia têm só o formato conferido. Para acrescentar ou trocar um banco:

```csharp
public sealed class MeuBancoCheckDigit : IAccountCheckDigitCalculator
{
    public string BankCode => "999";
    public int AgencyLength => 4;
    public int AccountLength => 6;
    public char? ComputeAgencyDigit(string agency) => null;
    public char ComputeAccountDigit(string agency, string account) =>
        Modulo11.ComputeDigit(agency + account, WeightSequence.Cyclic(2, 9), Modulo11Policy.Complement('0', '0'));
}

var registro = AccountCheckDigits.Default.With(new MeuBancoCheckDigit());
BankAccount.Create("999", "1234/000001-9", registro);
```

Toda estratégia passa pelos mesmos testes de contrato (agência e conta só com dígitos, DV de um caractere, mesmo resultado para a mesma entrada).

**Mensagem e código.** Toda regra aceita mensagem e código próprios:

```csharp
Maat.For(pagamento)
    .Field(x => x.PixKey).PixKey("A chave Pix {value} não é válida.", "ERP.PIX")
    .Field(x => x.Barcode).BoletoLine(x => $"A linha do boleto de {x.Fornecedor} não confere.")
    .Validate();
```

**Portas do Open Finance.** O ERP implementa as consultas, e as regras assíncronas as chamam:

```csharp
public sealed class DiretorioOpenFinance : IParticipantDirectory
{
    public async Task<Result<bool>> IsActiveAsync(string organisationId, CancellationToken cancellationToken = default)
    {
        // consulta ao diretório de participantes (data.directory.openbankingbrasil.org.br), com cache
    }
}

var result = await Maat.For(requisicao)
    .Field(x => x.OrganisationId).ActiveParticipant(new DiretorioOpenFinance())
    .Field(x => x.Body).MatchesOpenFinanceSchema(meuValidadorJson, "payments-v4/consents")
    .ValidateAsync(token);
```

O JSON Schema fica fora da biblioteca porque o `netstandard2.0` não tem `System.Text.Json` sem pacote, e o módulo não tem dependências.

## 10. Códigos de erro

Os códigos são constantes estáveis: troque a mensagem à vontade, mas trate o erro pelo código. As regras fluentes usam o código geral da validação (`MAAT.PIX.KEY`); os métodos `Create` e `Validate` dos objetos de valor devolvem o código do motivo (`MAAT.PIX.KEY_TYPE`, `MAAT.PIX.KEY_INVALID`).

| Código | Constante | Significado |
|---|---|---|
| `MAAT.BANK.COMPE` | `BankErrorCodes.Compe` | Código COMPE inválido ou inexistente (regra fluente). |
| `MAAT.BANK.COMPE_FORMAT` | `BankErrorCodes.CompeFormat` | Código COMPE sem 3 dígitos. |
| `MAAT.BANK.COMPE_NOT_FOUND` | `BankErrorCodes.CompeNotFound` | Código COMPE inexistente na tabela de instituições. |
| `MAAT.BANK.ISPB` | `BankErrorCodes.Ispb` | ISPB inválido (regra fluente). |
| `MAAT.BANK.ISPB_FORMAT` | `BankErrorCodes.IspbFormat` | ISPB sem 8 dígitos. |
| `MAAT.BANK.ISPB_NOT_FOUND` | `BankErrorCodes.IspbNotFound` | ISPB inexistente na tabela de instituições. |
| `MAAT.BANK.ACCOUNT` | `BankErrorCodes.Account` | Agência e conta inválidas para o banco (regra fluente). |
| `MAAT.BANK.AGENCY_FORMAT` | `BankErrorCodes.AgencyFormat` | Agência fora do formato do banco. |
| `MAAT.BANK.AGENCY_CHECK_DIGIT` | `BankErrorCodes.AgencyCheckDigit` | DV da agência não confere. |
| `MAAT.BANK.ACCOUNT_FORMAT` | `BankErrorCodes.AccountFormat` | Conta fora do formato do banco ou sem DV. |
| `MAAT.BANK.ACCOUNT_CHECK_DIGIT` | `BankErrorCodes.AccountCheckDigit` | DV da conta não confere. |
| `MAAT.BANK.ACCOUNT_TYPE` | `BankErrorCodes.AccountType` | Tipo de conta inexistente (CACC, SVGS, TRAN ou SLRY). |
| `MAAT.BANK.REFERENCE_INDEX` | `BankErrorCodes.ReferenceIndex` | Indicador de referência inexistente. |
| `MAAT.BANK.FX_PURPOSE` | `BankErrorCodes.FxPurpose` | Código de finalidade de câmbio inválido (regra fluente). |
| `MAAT.BANK.FX_PURPOSE_FORMAT` | `BankErrorCodes.FxPurposeFormat` | Código de finalidade de câmbio sem 5 dígitos. |
| `MAAT.BANK.FX_PURPOSE_NOT_FOUND` | `BankErrorCodes.FxPurposeNotFound` | Código de finalidade de câmbio inexistente na tabela. |
| `MAAT.BANK.INFORMAL_EXCHANGE` | `BankErrorCodes.InformalExchange` | Troca de moeda entre pessoas físicas acima de US$ 500. |
| `MAAT.BANK.CASH_DECLARATION` | `BankErrorCodes.CashDeclaration` | Porte de valores acima de US$ 10.000 sem declaração. |
| `MAAT.BANK.CET` | `BankErrorCodes.Cet` | CET ausente ou incoerente com o contrato (regra fluente). |
| `MAAT.BANK.CET_MISSING` | `BankErrorCodes.CetMissing` | CET não informado (zero ou negativo). |
| `MAAT.BANK.CET_FLOWS` | `BankErrorCodes.CetFlows` | Valor liberado ou parcelas inválidos para o cálculo do CET. |
| `MAAT.BANK.CET_MISMATCH` | `BankErrorCodes.CetMismatch` | CET informado diferente do calculado pelos fluxos. |
| `MAAT.BANK.OVERDRAFT_RATE` | `BankErrorCodes.OverdraftRate` | Juros do cheque especial acima de 8% ao mês. |
| `MAAT.BANK.REVOLVING_CHARGES` | `BankErrorCodes.RevolvingCharges` | Encargos do rotativo acima de 100% da dívida original. |
| `MAAT.BANK.CREDIT_STAGE` | `BankErrorCodes.CreditStage` | Estágio de risco melhor que o mínimo do atraso. |
| `MAAT.BANK.EXPECTED_LOSS` | `BankErrorCodes.ExpectedLoss` | Perda esperada negativa ou acima da exposição. |
| `MAAT.BANK.CONSIGNED_MARGIN` | `BankErrorCodes.ConsignedMargin` | Parcela acima da margem consignável. |
| `MAAT.BANK.CONSIGNED_INCOME` | `BankErrorCodes.ConsignedIncome` | Renda líquida negativa no cálculo da margem. |
| `MAAT.BANK.CORRESPONDENT_FEE` | `BankErrorCodes.CorrespondentFee` | Tarifa cobrada pelo correspondente por conta própria. |
| `MAAT.BOLETO.BARCODE` | `BoletoErrorCodes.Barcode` | Código de barras do boleto inválido (regra fluente). |
| `MAAT.BOLETO.LINE` | `BoletoErrorCodes.Line` | Linha digitável inválida (regra fluente). |
| `MAAT.BOLETO.COLLECTION` | `BoletoErrorCodes.Collection` | Código de arrecadação inválido (regra fluente). |
| `MAAT.BOLETO.FORMAT` | `BoletoErrorCodes.Format` | Código de barras sem 44 dígitos ou linha sem 47. |
| `MAAT.BOLETO.CHECK_DIGIT` | `BoletoErrorCodes.CheckDigit` | DV geral do boleto não confere. |
| `MAAT.BOLETO.FIELD_CHECK_DIGIT` | `BoletoErrorCodes.FieldCheckDigit` | DV de um campo ou bloco da linha digitável não confere. |
| `MAAT.BOLETO.DUE_DATE_FACTOR` | `BoletoErrorCodes.DueDateFactor` | Fator de vencimento fora de 1000 a 9999. |
| `MAAT.BOLETO.COLLECTION_FORMAT` | `BoletoErrorCodes.CollectionFormat` | Código de arrecadação fora do formato. |
| `MAAT.BOLETO.COLLECTION_CHECK_DIGIT` | `BoletoErrorCodes.CollectionCheckDigit` | DV geral do código de arrecadação não confere. |
| `MAAT.CNAB.EMPTY` | `CnabErrorCodes.Empty` | Arquivo sem registros. |
| `MAAT.CNAB.LENGTH` | `CnabErrorCodes.Length` | Registro com tamanho diferente do leiaute. |
| `MAAT.CNAB.RECORD` | `CnabErrorCodes.Record` | Registro não reconhecido pelo leiaute. |
| `MAAT.CNAB.NUMERIC` | `CnabErrorCodes.Numeric` | Campo numérico com caractere não numérico. |
| `MAAT.CNAB.ORDER` | `CnabErrorCodes.Order` | Registro fora da ordem (header, lotes, trailer). |
| `MAAT.CNAB.COUNT` | `CnabErrorCodes.Count` | Total do trailer diferente do arquivo. |
| `MAAT.CNAB.SEQUENCE` | `CnabErrorCodes.Sequence` | Sequencial fora de ordem. |
| `MAAT.CNAB.OCCURRENCE` | `CnabErrorCodes.Occurrence` | Código de ocorrência inexistente para o banco. |
| `MAAT.OPENFINANCE.CONSENT_EXPIRATION` | `OpenFinanceErrorCodes.ConsentExpiration` | Expiração do consentimento antes da criação ou após 12 meses. |
| `MAAT.OPENFINANCE.CONSENT_STATUS` | `OpenFinanceErrorCodes.ConsentStatus` | Situação de consentimento inexistente. |
| `MAAT.OPENFINANCE.CONSENT_TRANSITION` | `OpenFinanceErrorCodes.ConsentTransition` | Transição de situação não permitida. |
| `MAAT.OPENFINANCE.CONSENT_PERMISSIONS` | `OpenFinanceErrorCodes.ConsentPermissions` | Permissões vazias, repetidas, desconhecidas ou sem RESOURCES_READ. |
| `MAAT.OPENFINANCE.SIGNING_ALGORITHM` | `OpenFinanceErrorCodes.SigningAlgorithm` | Algoritmo de assinatura diferente de PS256. |
| `MAAT.OPENFINANCE.TLS_VERSION` | `OpenFinanceErrorCodes.TlsVersion` | Versão de TLS abaixo de 1.2. |
| `MAAT.OPENFINANCE.CERTIFICATE_BINDING` | `OpenFinanceErrorCodes.CertificateBinding` | Token de acesso não vinculado ao certificado do cliente. |
| `MAAT.OPENFINANCE.PARTICIPANT` | `OpenFinanceErrorCodes.Participant` | Organização inativa ou ausente no diretório de participantes. |
| `MAAT.OPENFINANCE.SCHEMA` | `OpenFinanceErrorCodes.Schema` | Payload fora do esquema OpenAPI. |
| `MAAT.OPENFINANCE.PAYMENT` | `OpenFinanceErrorCodes.Payment` | Iniciação de pagamento inválida (regra fluente). |
| `MAAT.OPENFINANCE.PAYMENT_INSTRUMENT` | `OpenFinanceErrorCodes.PaymentInstrument` | Forma de iniciação inexistente. |
| `MAAT.OPENFINANCE.PAYMENT_PROXY` | `OpenFinanceErrorCodes.PaymentProxy` | Chave Pix ausente, inválida ou informada no MANU. |
| `MAAT.OPENFINANCE.PAYMENT_QRCODE` | `OpenFinanceErrorCodes.PaymentQrCode` | QR Code ausente, inválido, de outro tipo ou com outra chave. |
| `MAAT.OPENFINANCE.PAYMENT_ENROLLMENT` | `OpenFinanceErrorCodes.PaymentEnrollment` | Jornada sem redirecionamento sem vínculo de dispositivo. |
| `MAAT.OPENFINANCE.PAYMENT_RECURRING` | `OpenFinanceErrorCodes.PaymentRecurring` | Pix Automático sem consentimento recorrente. |
| `MAAT.PIX.KEY` | `PixErrorCodes.Key` | Chave Pix inválida (regra fluente). |
| `MAAT.PIX.KEY_OF_TYPE` | `PixErrorCodes.KeyOfType` | Chave Pix inválida para o tipo exigido (regra fluente). |
| `MAAT.PIX.KEY_TYPE` | `PixErrorCodes.KeyType` | Texto que não tem o formato de nenhum tipo de chave. |
| `MAAT.PIX.KEY_INVALID` | `PixErrorCodes.KeyInvalid` | Chave inválida para o tipo. |
| `MAAT.PIX.BRCODE` | `PixErrorCodes.BrCode` | BR Code inválido (regra fluente). |
| `MAAT.PIX.BRCODE_CRC` | `PixErrorCodes.BrCodeCrc` | BR Code sem o campo 63 ou com CRC16 diferente. |
| `MAAT.PIX.BRCODE_FORMAT` | `PixErrorCodes.BrCodeFormat` | BR Code com TLV malformado ou sem 000201. |
| `MAAT.PIX.BRCODE_GUI` | `PixErrorCodes.BrCodeGui` | BR Code sem conta com o GUI br.gov.bcb.pix. |
| `MAAT.PIX.BRCODE_KEY` | `PixErrorCodes.BrCodeKey` | BR Code sem chave e sem URL, ou com chave inválida. |
| `MAAT.PIX.BRCODE_FIELD` | `PixErrorCodes.BrCodeField` | Campo obrigatório do BR Code ausente ou inválido. |
| `MAAT.PIX.END_TO_END_ID` | `PixErrorCodes.EndToEndId` | EndToEndId fora do formato. |
| `MAAT.PIX.TXID` | `PixErrorCodes.TxId` | Txid fora do formato. |
| `MAAT.PIX.STATIC_TXID` | `PixErrorCodes.StaticTxId` | Txid inválido para QR Code estático (regra fluente). |
| `MAAT.PIX.DYNAMIC_TXID` | `PixErrorCodes.DynamicTxId` | Txid inválido para cobrança dinâmica (regra fluente). |
| `MAAT.PIX.NIGHT_LIMIT` | `PixErrorCodes.NightLimit` | Valor acima do limite noturno. |
| `MAAT.PIX.MED_DEADLINE` | `PixErrorCodes.MedDeadline` | Pedido de devolução pelo MED fora do prazo. |
| `MAAT.PIX.MED_CONTESTATION` | `PixErrorCodes.MedContestation` | Contestação da devolução fora do prazo. |
| `MAAT.PIX.AUTOMATIC_WINDOW` | `PixErrorCodes.AutomaticWindow` | Cobrança do Pix Automático fora da janela de 10 a 2 dias. |
| `MAAT.PIX.SCHEDULE` | `PixErrorCodes.Schedule` | Pix Agendado para hoje ou para o passado. |
| `MAAT.PIX.RECURRENCE` | `PixErrorCodes.Recurrence` | Periodicidade do Pix Automático inexistente. |
| `MAAT.PIX.DUE_CHARGE` | `PixErrorCodes.DueCharge` | Cobrança com vencimento inválida (regra fluente). |
| `MAAT.PIX.DUE_CHARGE_AMOUNT` | `PixErrorCodes.DueChargeAmount` | Valor original da cobv não positivo. |
| `MAAT.PIX.DUE_CHARGE_VALIDITY` | `PixErrorCodes.DueChargeValidity` | Validade após o vencimento negativa. |
| `MAAT.PIX.DUE_CHARGE_PENALTY` | `PixErrorCodes.DueChargePenalty` | Multa com modalidade ou valor inválidos. |
| `MAAT.PIX.DUE_CHARGE_INTEREST` | `PixErrorCodes.DueChargeInterest` | Juros com modalidade ou valor inválidos. |
| `MAAT.PIX.DUE_CHARGE_ABATEMENT` | `PixErrorCodes.DueChargeAbatement` | Abatimento com modalidade ou valor inválidos. |
| `MAAT.PIX.DUE_CHARGE_DISCOUNT` | `PixErrorCodes.DueChargeDiscount` | Desconto com modalidade, datas ou valores inválidos. |
## 11. Qualidade e build

```bash
dotnet build Maat.sln -c Release
dotnet test tests/Maat.Finance.Tests -c Release /p:CollectCoverage=true /p:Threshold=100 /p:ThresholdType=line%2Cbranch%2Cmethod
cd tests/Maat.Finance.Tests && dotnet stryker
```

- 536 testes, nomeados `Metodo_Cenario_ResultadoEsperado`, sem paralelismo (para o Stryker atribuir a cobertura de cada mutante ao teste certo).
- BR Code: o exemplo do Manual de Padrões para Iniciação do Pix (CRC `1D3D`), um QR estático e um dinâmico, e testes que mudam um campo por vez (GUI, moeda, país, tamanho do nome e da cidade, txid e CRC).
- Boleto: o fator de vencimento em 21/02/2025 (9999), 22/02/2025 (1000) e 23/02/2025 (1001), a conversão nos dois sentidos e o DV de cada campo da linha.
- Cada regra fluente é testada nas duas sobrecargas: mensagem padrão, mensagem fixa com marcadores, mensagem dinâmica, código próprio, `When`, caminho em contrato aninhado e argumentos nulos.
- As estratégias de DV de agência e conta passam pelos mesmos testes de contrato (LSP).
- `TreatWarningsAsErrors` com `AnalysisLevel` `latest-all`; documentação XML em português, com `<remarks>` citando a norma e `<example>`.

## 12. Normas e versões

| Área | Normas e leiautes considerados | Fonte dos dados |
|---|---|---|
| Instituições | Relação de participantes do STR e do SPI (Banco Central) | `instituicoes.csv`, conferida em 07/12/2026 |
| Agência e conta | Manuais de cobrança e de crédito em conta do Banco do Brasil (módulo 11 com X), Bradesco (módulo 11 com P) e Itaú (módulo 10 sobre agência e conta) | |
| Tipos de conta | ISO 20022 (CACC, SVGS, TRAN, SLRY), Manual do DICT e Open Finance Brasil | |
| Indicadores | Séries do SGS do Banco Central: SELIC (11), CDI (12), TR (226), IPCA (433) e PTAX (1) | |
| Câmbio | Lei 14.286/2021 (marco cambial), Resolução BCB 277/2022 (finalidades), Lei 14.286/2021, art. 14 (porte de valores acima de US$ 10.000) | `cambio-finalidades.csv` |
| CET | Resolução CMN 4.881/2020 | |
| Cheque especial e rotativo | Resolução CMN 4.765/2019 (8% a.m.); Lei 14.690/2023, art. 28, e Resolução CMN 5.112/2023 (encargos do rotativo até 100% da dívida, desde 03/01/2024) | |
| Risco de crédito | Resolução CMN 4.966/2021 e Resolução BCB 352/2023 (estágios e perda esperada, em vigor desde 01/01/2025) | |
| Consignado | Lei 10.820/2003 e Lei 14.509/2022 (35% de empréstimo, 5% de cartão e 5% de cartão benefício) | |
| Correspondentes | Resolução CMN 4.935/2021 | |
| Pix | Regulamento do Pix (Resolução BCB 1/2020, com as alterações até 2026), Manual do DICT, Manual de Padrões para Iniciação do Pix (BR Code e EndToEndId), API Pix v2 (cob e cobv), MED (Resolução BCB 103/2021 e o prazo de contestação de 80 dias a partir de 01/09/2026), Pix Automático (Resolução BCB 402/2024) | |
| Open Finance | Open Finance Brasil: consentimentos v3, pagamentos v4 (Pix, Pix Automático e jornada sem redirecionamento), perfil de segurança FAPI 1.0 Advanced com mTLS e PS256 | |
| Boleto | Especificações técnicas FEBRABAN do código de barras e da linha digitável; Carta Circular FEBRABAN do reinício do fator de vencimento em 22/02/2025 | |
| Arrecadação | Layout Padrão de Arrecadação/Recebimento com Utilização do Código de Barras FEBRABAN, versão 5 | |
| CNAB | Layout Padrão FEBRABAN 240 posições, versão 10.11 (cobrança, segmentos P, Q, R, T e U); CNAB 400 no formato comum aos bancos | `cnab-ocorrencias.csv` (Nota 6 do 240 e manuais dos bancos) |

Cada CSV traz a fonte e a data no cabeçalho `#`. Quando uma regra mudou no tempo e há documentos antigos a validar, as duas versões convivem por data: o fator de vencimento (antes e depois de 22/02/2025) e o prazo de contestação do MED (antes e depois de 01/09/2026).

## 13. Arquitetura

```mermaid
flowchart LR
    subgraph Finance["Maat.Finance"]
        direction TB
        Ext["MaatLib<br/>BacenRules, CmnRules, PixRules,<br/>OpenFinanceRules, FebrabanRules"]
        Bacen["MaatLib.Finance.Bacen<br/>COMPE, ISPB, conta e DV por banco,<br/>tipos, indicadores, câmbio"]
        Cmn["MaatLib.Finance.Cmn<br/>CET, tetos, estágios,<br/>consignado, correspondentes"]
        Pix["MaatLib.Finance.Pix<br/>chaves, BR Code, EndToEndId,<br/>txid, prazos, cobv"]
        OF["MaatLib.Finance.OpenFinance<br/>consentimento, FAPI,<br/>pagamentos, portas"]
        Feb["MaatLib.Finance.Febraban<br/>boleto, arrecadação,<br/>CNAB 240 e 400"]
        Tab["FinanceTables<br/>3 CSV embutidos"]
        Ext --> Bacen & Cmn & Pix & OF & Feb
        Bacen & Feb --> Tab
    end
    Finance --> Identity["Maat.Identity<br/>CPF, CNPJ, telefone"]
    Finance --> Rules["Maat.Rules"]
    Finance --> Core["Maat.Core<br/>Result, Modulo10, Modulo11,<br/>Crc16Ccitt, tabelas, IClock"]
    ERP["ERP"] -- "implementa as portas<br/>IParticipantDirectory,<br/>IJsonSchemaValidator" --> Finance
```

- **Um namespace por área** (`Bacen`, `Cmn`, `Pix`, `OpenFinance`, `Febraban`), com os objetos de valor e os cálculos daquela área. As extensões fluentes ficam no namespace `MaatLib`, e os códigos de erro em `MaatLib.Finance`.
- **Algoritmos do Núcleo.** Os DV usam `Modulo10` e `Modulo11` com `WeightSequence` e `Modulo11Policy`, e o BR Code usa `Crc16Ccitt` (polinômio 0x1021, valor inicial 0xFFFF). O módulo não reimplementa nenhum deles.
- **Estratégias em vez de `switch`.** O DV de cada banco é uma classe `IAccountCheckDigitCalculator`, e o leiaute CNAB de cada banco é um `CnabLayout` em dados. Um banco novo entra sem alterar o código existente.
- **Streaming.** `CnabReader.ReadRecords` devolve os registros sob demanda; um arquivo de retorno com milhões de linhas não é carregado inteiro.
- **Sem E/S.** O diretório de participantes e o JSON Schema do Open Finance são portas que o ERP implementa.

Para criar uma regra nova, siga o roteiro de [docs/architecture.md](../../docs/architecture.md#8-roteiro-para-criar-um-módulo): o código vai na classe `*ErrorCodes` da área, a mensagem em `Resources/FinanceMessages.resx`, a regra em `Internal/FinanceRules.cs` e as duas sobrecargas na classe de extensão da área.

## 14. Perguntas frequentes

**Preciso instalar o `Maat.Identity` e o `Maat.Rules` separadamente?**
Não. O pacote `Maat.Finance` já depende deles e do `Maat.Core`, e o `using MaatLib;` traz as regras de todos.

**A biblioteca gera o QR Code do Pix?**
Ela gera e lê o payload do BR Code (o texto que vai dentro do QR) com `BrCode.CreateStatic` e `BrCode.Parse`. Desenhar a imagem fica com o ERP.

**Meu banco não está em `AccountCheckDigits.Default`. A conta é recusada?**
Não. Sem estratégia, só o formato é conferido (agência de até 5 dígitos, conta de até 20 e DV obrigatório). Para conferir o DV, registre a estratégia do banco com `AccountCheckDigits.Default.With(...)`.

**Um boleto emitido antes de 22/02/2025 com fator 1000 vence quando?**
Em 03/07/2000. Por isso `DueDate` e `DueDateFactor.ToDate` pedem uma data de referência: com a data de emissão do boleto, a biblioteca escolhe a data certa.

**A biblioteca chama a API do Open Finance ou do DICT?**
Não. Ela valida os modelos e as regras; as consultas externas são portas que o ERP implementa.

**Onde ficam o CPF e o CNPJ usados nas chaves Pix?**
No [Maat.Identity](../Maat.Identity/README.md). `PixKey` reaproveita a validação de lá.
