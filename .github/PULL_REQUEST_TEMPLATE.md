## O que muda

<!-- Descreva a mudança e o motivo. Cite a norma (lei, IN, NT, leiaute) quando houver. -->

## Módulo

- [ ] `Maat.Core`
- [ ] `Maat.Rules`
- [ ] `Maat.Identity`
- [ ] `Maat.Tax`
- [ ] `Maat.Labor`
- [ ] `Maat.Finance`

## Tipo

- [ ] Nova regra ou validação
- [ ] Correção
- [ ] Refatoração (sem mudança de comportamento)
- [ ] Documentação
- [ ] Build ou CI

## Checklist

- [ ] `./build.sh` passa localmente: build sem avisos, 100% de cobertura e 100% de mutantes mortos
- [ ] Testes no padrão `Metodo_Cenario_ResultadoEsperado`, verificando o código de erro exato
- [ ] Membros públicos com documentação XML, incluindo a norma de origem em `<remarks>`
- [ ] README do módulo, exemplos em `tests/Maat.<Modulo>.Tests/Documentation/` e `docs/architecture.md` atualizados, se a API pública mudou
- [ ] Mutantes equivalentes resolvidos com refatoração (explique abaixo), nunca com `// Stryker disable`

## Mutantes equivalentes e refatorações

<!-- Se algum mutante equivalente exigiu refatoração, explique aqui. -->
