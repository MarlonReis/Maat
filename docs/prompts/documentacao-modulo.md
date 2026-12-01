# Prompt: documentação de um módulo da Veritas

Use este prompt para gerar (ou regerar) a documentação de qualquer módulo da Veritas. Troque `<MODULO>` pelo nome do projeto, como `Veritas.Core` ou `Veritas.Fiscal`, e `<ARQUIVO>` pelo destino, como `README.md` na raiz ou `src/<MODULO>/README.md`.

---

Papel: você é um redator técnico sênior e engenheiro .NET. Vai escrever a documentação do módulo `<MODULO>` da Veritas, uma biblioteca C# de validação regulatória brasileira, e gravá-la em `<ARQUIVO>`.

Público: desde a pessoa que nunca usou a Veritas (e pode estar começando em C#) até o desenvolvedor sênior do ERP. A pessoa leiga precisa conseguir validar o primeiro objeto só lendo o documento, sem abrir o código.

Fontes obrigatórias (leia antes de escrever, e não invente nada que não esteja nelas):
1. O código em `src/<MODULO>/`: tipos públicos, assinaturas, XML docs, códigos de erro (`*ErrorCodes`) e mensagens padrão (`Resources/*.resx`).
2. Os testes em `tests/<MODULO>.Tests/`, que mostram o comportamento real, inclusive limites e casos de erro.
3. `docs/architecture.md`, com as convenções do projeto.
4. Os arquivos de build: `Directory.Build.props`, `build.sh`, `build.ps1`, `stryker-config.json` e o pipeline de CI.

Idioma e tom: português do Brasil, frases completas e diretas, sem jargão sem explicação. Na primeira vez que aparecer um termo (Either, contrato, placeholder, mutante), explique-o em uma frase. Nomes de tipos e métodos ficam em inglês, exatamente como no código.

Estrutura obrigatória, nesta ordem:
1. **O que é**: um parágrafo sobre o problema que o módulo resolve e para quem, mais uma lista curta com as garantias (alvos, zero dependências, cobertura, mutação).
2. **Instalação**: como referenciar o projeto ou o pacote, o `using` necessário e por que o namespace tem esse nome.
3. **Primeiro uso, passo a passo**: uma classe de exemplo completa, validada com `Veritas.For(this)`, e como ler o resultado com `Match`, `IsSuccess`/`Errors`. Mostre a saída esperada.
4. **Conceitos**: o `Result<T>` (Either), `Error` e `ErrorCollection`, campos, regras, contratos, com um diagrama Mermaid do fluxo de validação e outro (classDiagram) com a hierarquia de `Result`/`Error`.
5. **Catálogo de regras**: uma tabela com todas as regras públicas, contendo assinatura, tipos de campo aceitos, exemplo de uma linha, código de erro e mensagem padrão. Diga como cada regra trata o valor nulo.
6. **Personalização**: mensagens por regra, placeholders (`{field}`, `{value}`, `{compare}`, `{min}`, `{max}`, `{length}`), mensagem por função, `WithMessage`, `WithCode`, `WithSeverity`, `WithName` e `IMessageProvider`.
7. **Cenários comuns**: regras condicionais (`When`), comparação entre campos, objetos filhos (`SetContract`/`Contract<T>`), regra customizada (`Must`, deixando claro que é só um escape), `Accumulate` × `FailFast` e combinação de resultados (`Result.Combine`).
8. **Demais recursos do módulo**: cada namespace público com uma explicação e um exemplo curto.
9. **Arquitetura**: um diagrama Mermaid dos namespaces e de como os próximos módulos se apoiam neste, com o roteiro resumido para criar uma regra nova.
10. **Qualidade e build**: comandos para build, testes com cobertura e Stryker, cada um em seu próprio bloco `bash`. No limite de cobertura, use `ThresholdType=line%2cbranch%2cmethod` (o zsh quebra a vírgula literal).
11. **Normas e referências**: tabela com cada norma ou leiaute considerado e a versão.
12. **Perguntas frequentes**: de 5 a 8 dúvidas reais de quem está começando.

Regras para os exemplos:
- Todo exemplo deve compilar contra o código atual, em C# 8. Copie cada um para um teste em `tests/<MODULO>.Tests/Documentation/` e rode os testes. Se algum exemplo não compilar ou não der o resultado mostrado, corrija o exemplo, nunca o teste.
- Mostre o resultado esperado de cada exemplo em comentário (`// ...`) ou em um bloco logo abaixo.
- Use dados realistas e válidos (CPF 529.982.247-25, CNPJ 11.222.333/0001-81, CNPJ alfanumérico 12.ABC.345/01DE-35), nunca dados de pessoas reais.

Critérios de aceite:
- Nenhum tipo, método, código de erro ou mensagem citado deixa de existir no código.
- Pelo menos três diagramas Mermaid que renderizam no GitHub.
- Os testes de documentação passam, e a solução continua com build sem avisos, 100% de cobertura e 100% de mutantes mortos.
