# Projeto preparado para Unity Build Automation

## O que esta pasta contém

Esta pasta é a raiz de um projeto Unity: `Assets/`, `Packages/` e `ProjectSettings/` ficam diretamente aqui. O `ProjectSettings/ProjectVersion.txt` fixa exatamente **Unity 2022.3.62f3**. `EditorBuildSettings.asset` inclui `Assets/Scenes/level0.unity` e `Assets/Scenes/level1.unity` nessa ordem inicial. O script `Assets/Editor/BuildAutomationPreparation.cs` preenche valores Android ausentes/padrão, incluindo application ID `com.DuoHeHuoShan.SubwaySurfMiami`, versão `1.105.0` e orientação retrato; também define IL2CPP e ARM64 para corresponder ao APK. Não sobrescreve uma lista de cenas já existente.

A lista `level0`/`level1` é uma hipótese operacional baseada nos nomes das cenas; confirme o fluxo correto antes de publicar. O script de Editor não contém a lógica do jogo e não substitui os scripts IL2CPP recuperados.

## Como usar com Build Automation

A [documentação oficial de conexão do controle de versão](https://docs.unity.com/en-us/build-automation/get-started-with-build-automation/connect-your-version-control-system) exige que o projeto esteja hospedado em controle de versão. Extraia o conteúdo desta pasta para a raiz do repositório que você controla e envie `Assets/`, todos os `.meta`, `Packages/`, `ProjectSettings/`, `.gitignore`, `.gitattributes` e este README. Não envie `Library/`, `Temp/`, `Obj/` nem `Builds/`.

No Unity Dashboard, conecte esse repositório ao Build Automation, selecione a branch e crie uma configuração Android. Escolha Unity `2022.3.62f3` ou habilite autodetecção pelo `ProjectSettings/ProjectVersion.txt`; configure a versão de Android SDK disponível para esse Editor. Para distribuir um build assinado, configure keystore e senhas em Credentials no Dashboard — não as coloque neste projeto/ZIP. A [documentação de configuração](https://docs.unity.com/en-us/build-automation/basic-build-configuration/overview) descreve esses campos e a exigência de source control. Consulte também as [notas de versão oficiais do Editor 2022.3.62f3](https://unity.com/releases/editor/whats-new/2022.3.62f3) e a [API Unity 2022.3 para arquiteturas Android](https://docs.unity3d.com/2022.3/Documentation/ScriptReference/PlayerSettings.Android-targetArchitectures.html).

Nenhum repositório remoto foi criado, nenhum token/keystore foi incluído e esta pasta não foi enviada ao seu Unity Dashboard. O ZIP deve ser extraído e enviado ao repositório antes que o Build Automation possa buscar o projeto.

## Limitações conhecidas antes de qualquer build de produção

- O projeto é uma reconstrução a partir de APK Unity 2020.3.48f1c1; a primeira abertura com 2022.3.62f3 deve migrar assets.
- Faltavam `ProjectSettings.asset` e `EditorBuildSettings.asset`. Este pacote adiciona o segundo e permite ao Editor gerar/configurar PlayerSettings; confirme esses valores após importação.
- O APK original declara Google Play Billing 5.1.0 e Unity Ads. Os AAR/JAR desses SDKs não estão integrados nesta pasta; recompilar não reativa automaticamente compras ou anúncios.
- O versionCode original não foi confirmado na saída de manifesto disponível; antes de publicar ou atualizar uma instalação existente, revise/incremente `PlayerSettings > Android > Bundle Version Code`.
- O código C# é derivado da saída IL2CPP; corpos de muitos métodos foram substituídos por stubs. A compilação pode apontar erros ou, mesmo se compilar, não restaurará o comportamento original do jogo.
- O build não foi executado no Unity Editor nem no serviço Build Automation. Revise o Console, SDK Android, dependências e cenas antes de considerar o projeto funcional.
