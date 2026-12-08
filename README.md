# M_Hub Manager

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
