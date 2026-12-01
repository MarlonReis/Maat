# Política de segurança

## Versões suportadas

Recebem correções de segurança a versão mais recente publicada e a branch `main`.

## Como relatar uma vulnerabilidade

Não abra uma issue pública. Use o relato privado do GitHub em **Security > Report a vulnerability** (GitHub Security Advisories), com a descrição, os passos para reproduzir e o impacto esperado. A resposta inicial é dada em até 5 dias úteis.

## Boas práticas do projeto

- A biblioteca não tem dependências externas, o que reduz a superfície de ataque.
- O XML é lido com DTD proibido e sem resolução de recursos externos.
- Expressões regulares fornecidas pelo usuário (`Matches`) rodam com tempo limite de 1 segundo.
- O código é analisado pelo CodeQL a cada push e semanalmente, e as dependências de teste e as actions são atualizadas pelo Dependabot.
