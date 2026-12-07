# M_Hub Manager

Gestor de aplicações BMW iDrive 7 e 8 em desenvolvimento. A compatibilidade física ainda não está validada.

## Instalação da versão de avaliação (Windows 10/11 x64)

1. Inicie sessão no GitHub e abra [Windows build n.º 15](https://github.com/nunovelasco-creator/M_Hub/actions/runs/47767076072).
2. Descarregue o artefacto `M_Hub-win-x64` e extraia todo o ZIP para uma pasta local dedicada.
3. Execute `M_Hub.exe` na pasta extraída. A compilação é autónoma (self-contained); não é necessário instalar o runtime .NET separadamente.
4. Para esta avaliação, utilize apenas perfis e credenciais sintéticos, sem ligação ao veículo.

## Validação e segurança

A compilação n.º 15 e os testes smoke de integridade do Vault terminaram com sucesso. Estes testes não comprovam a recuperação integral de chaves SSH, as permissões efetivas em todas as versões do Windows ou a compatibilidade ID7/ID8 em veículos reais.

Não publique passwords, chaves privadas ou backups em claro. A sincronização de backups exige um repositório privado cuja visibilidade tenha sido verificada e arquivos autenticados e encriptados. Não utilize a versão de avaliação para modificar aplicações num veículo.

## Estado da entrega

O pacote portátil de avaliação está disponível. O instalador Setup, os manuais finais, os testes de recuperação integral e a validação física continuam pendentes. Consulte [GitHub Actions](https://github.com/nunovelasco-creator/M_Hub/actions) para resultados de compilação.
