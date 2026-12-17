# M_Hub Manager

<!-- M-DISTRIBUTION:BEGIN -->
## Distribuição M_STORE / M_STORE distribution

**Estado verificado em 17-12-2026:** Gestor Windows, fora do catálogo de instalação MGU. Consultar os artefactos de avaliação e respetivas limitações abaixo.

[Catálogo atual](https://github.com/nunovelasco-creator/M_STORE/blob/main/catalog.json) · [Estado da sincronização](https://github.com/nunovelasco-creator/M_STORE/blob/main/status.json) · [Política de integração e documentação](https://github.com/nunovelasco-creator/M_STORE/blob/main/UPSTREAM_POLICY.md)

O catálogo atual prevalece sobre este registo datado. A inclusão no catálogo não constitui validação física no MGU.
<!-- M-DISTRIBUTION:END -->

<!-- M-DOCS:BEGIN -->
## Estado atual / Current status

> Secção gerada automaticamente a partir do código, releases e catálogo. Não implica validação física no MGU. As secções descritivas abaixo mantêm o histórico do projeto.

- **Última alteração na main:** [b36cc03b](https://github.com/nunovelasco-creator/M_Hub/commit/b36cc03b6b7ddeeafd60c86391db5dc96ca8f3fc) — 2026-12-16
- **Código e histórico:** [Commits](https://github.com/nunovelasco-creator/M_Hub/commits/main) · [Releases](https://github.com/nunovelasco-creator/M_Hub/releases) · [Testes / Actions](https://github.com/nunovelasco-creator/M_Hub/actions)

### Versões no código / Source versions

| Componente | Versão | Fonte |
|---|---|---|
| M&#95;Hub | 0.2.0 | [Manifesto](https://github.com/nunovelasco-creator/M_Hub/blob/main/M_Hub.csproj) |

### Publicações recentes / Recent releases

Ainda não há releases versionadas publicadas neste repositório.
- [Consultar versões efetivamente disponíveis na M_STORE](https://github.com/nunovelasco-creator/M_STORE#estado-atual--current-status)

### Histórico recente / Recent changes

- [b36cc03b](https://github.com/nunovelasco-creator/M_Hub/commit/b36cc03b6b7ddeeafd60c86391db5dc96ca8f3fc) · 2026-12-16 — Automate README status and project homepage after changes and releases
- [78cc79db](https://github.com/nunovelasco-creator/M_Hub/commit/78cc79dbf32a4e643b5235e49fc5aa53334d8076) · 2026-12-08 — docs: reference verified Windows preview build 21 and current artifact
- [befc3491](https://github.com/nunovelasco-creator/M_Hub/commit/befc3491c1cdae2a0340083fe148c09c7fa5028e) · 2026-12-07 — Document successful Windows installer smoke test and current preview artifact
- [a7682731](https://github.com/nunovelasco-creator/M_Hub/commit/a7682731450cda5bcb3875dc5c7877bd5aad84f3) · 2026-12-07 — CI: smoke test actual preview installation and removal before packaging
- [6aa7304e](https://github.com/nunovelasco-creator/M_Hub/commit/6aa7304e8f442ba986ee30e8d94da32cbfcb3f40) · 2026-12-07 — Document successful preview installer build and checksum verification
- [6b5db3f7](https://github.com/nunovelasco-creator/M_Hub/commit/6b5db3f7cb500294c04a78989d20bcfab7604e02) · 2026-12-07 — Package preview installer and portable ZIP with SHA256 manifest
- [a6066519](https://github.com/nunovelasco-creator/M_Hub/commit/a6066519259325005c198f0314c3be97d0167eaf) · 2026-12-07 — Add per-user Windows x64 preview installer definition
- [656aaa05](https://github.com/nunovelasco-creator/M_Hub/commit/656aaa05ee1e69cb049fe9a7fda1548248fc4bec) · 2026-12-07 — Document Windows preview installation and validation boundaries

<!-- M-DOCS:END -->

Gestor de aplicações BMW iDrive 7 e 8 em desenvolvimento. A compatibilidade física ainda não está validada.

## Instalação da versão de avaliação (Windows 10/11 x64)

1. Inicie sessão no GitHub e abra [Windows build n.º 21](https://github.com/nunovelasco-creator/M_Hub/actions/runs/47836300084).
2. Descarregue o [artefacto M_Hub-preview-packages](https://github.com/nunovelasco-creator/M_Hub/actions/runs/47836300084/artifacts/16065979553) e extraia o ZIP.
3. Antes de executar o instalador ou extrair a versão portátil, compare os hashes SHA256 dos ficheiros com o manifesto incluído (`Get-FileHash -Algorithm SHA256 -LiteralPath .\M_Hub_Setup_x64.exe`). A compilação é autónoma, sem necessidade de instalar .NET separadamente.
4. Execute o instalador de avaliação ou o M_Hub.exe da versão portátil extraída. Utilize apenas perfis e credenciais sintéticos, sem ligação ao veículo.
5. Para remover a versão instalada, utilize Definições > Aplicações do Windows. Não elimine dados de perfil sem confirmar a existência de um backup recuperável.

## Validação e segurança

A compilação n.º 21 e os testes smoke de integridade do Vault terminaram com sucesso. Estes testes não comprovam a recuperação integral de chaves SSH, as permissões efetivas em todas as versões do Windows ou a compatibilidade ID7/ID8 em veículos reais.

Não publique passwords, chaves privadas ou backups em claro. A sincronização de backups exige um repositório privado cuja visibilidade tenha sido verificada e arquivos autenticados e encriptados. Não utilize a versão de avaliação para modificar aplicações num veículo.

## Estado da entrega

A compilação n.º 21 gerou os pacotes de avaliação, incluindo o instalador e os checksums. O teste automatizado de instalação e desinstalação silenciosas em Windows passou na compilação n.º 21. A validação interativa da interface, os manuais finais, os testes de recuperação integral e a validação física continuam pendentes. Consulte [GitHub Actions](https://github.com/nunovelasco-creator/M_Hub/actions) para resultados de compilação.
