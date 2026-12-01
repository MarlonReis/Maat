# Como contribuir

1. Leia o [README](README.md) e o [docs/architecture.md](docs/architecture.md), que trazem as convenções do projeto.
2. Crie uma branch a partir da `main`, como `feature/regra-cep` ou `fix/cnpj-alfanumerico`.
3. Escreva a regra como uma classe nova (SOLID), com código de erro estável `MAAT.DOMINIO.MOTIVO` e mensagem em pt-BR no `.resx`.
4. Escreva os testes no padrão `Metodo_Cenario_ResultadoEsperado`, verificando o código de erro exato.
5. Rode `./build.sh` (ou `build.ps1` no Windows) e só abra o pull request quando ele passar: build sem avisos, 100% de cobertura e 100% de mutantes mortos.
6. Use mensagens de commit no padrão [Conventional Commits](https://www.conventionalcommits.org/pt-br/), como `feat(core): adiciona regra Cep`.

## Versionamento

O projeto segue o [versionamento semântico](https://semver.org/lang/pt-BR/). Uma release é publicada no NuGet ao criar uma tag `vX.Y.Z`:

```bash
git tag -a v0.1.0 -m "Maat 0.1.0" && git push origin v0.1.0
```

O passo a passo completo, incluindo pré-releases e o que fazer se algo falhar, está em [Como publicar uma release](README.md#como-publicar-uma-release).
