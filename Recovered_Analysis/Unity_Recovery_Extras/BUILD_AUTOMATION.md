# Unity Build Automation: estado e uso da reconstrução

## Raiz e versão do projeto

A raiz do projeto que o UBA deve receber é a raiz deste repositório, onde estão `Assets/`, `Packages/` e `ProjectSettings/`. As cenas habilitadas em `ProjectSettings/EditorBuildSettings.asset` são:

- `Assets/Scenes/Bootstrap.unity`
- `Assets/Scenes/Main.unity`

Há 2.084 prefabs exportados na árvore atual.

**Não confundir a versão do APK com a versão do projeto reconstruído:**

- APK original: Unity `2020.3.30f1`, conforme a análise do APK.
- Projeto atualmente versionado: `2022.3.62f3`, conforme `ProjectSettings/ProjectVersion.txt`.
- Tentativa UBA analisada: o log confirma que o agente montou e executou Unity `2022.3.62f3`.

O README antigo sugeria 2020.3.30f1 como editor do projeto, mas isso não corresponde ao `ProjectVersion.txt` da raiz atual. Não force downgrade para 2020.3 sem testar uma cópia separada; uma migração de projeto não é determinada apenas pela versão de Unity usada para criar o APK.

## O que o log UBA realmente demonstra

Na tentativa registrada como build 9 do target `default-android8`:

1. O UBA clonou `MRLana69/compie` na branch `main` e identificou `2022.3.62f3`.
2. Unity iniciou em Batch Mode, carregou o suporte Android e resolveu os 35 pacotes registrados.
3. O processo Bee de compilação dos scripts concluiu com `ExitCode: 0`; o log contém milhares de avisos C# como `CS0169` e `CS0649`, mas não foi encontrado nenhum erro `error CS...`.
4. Mais tarde, o wrapper do UBA registrou apenas `FATAL: Unity player export failed!` e `Build of 'default-android8' failed`.

O log fornecido não contém a exceção interna nem a stack trace que expliquem a falha de exportação. Também não confirma a hipótese anterior de `NullReferenceException` no CIL Linker/ManagedStripped. A linha `FATAL` é o resumo do UBA, não a causa raiz. O erro real precisa ser obtido no Editor.log completo ou no build report/diagnostic artifacts do mesmo job.

O manifesto de artefatos da tentativa lista `Assembly-CSharp.dll` e vários plugins gerenciados, o que é consistente com a etapa de compilação de scripts ter produzido assemblies. Os avisos de campos não utilizados, por si só, não explicam a falha de exportação.

## Diagnóstico adicionado

Foi adicionado `Assets/Editor/RecoveryDiagnostics.cs`:

- Menu Unity: **Tools → Recovery → Scan Missing Scripts**.
- Também executa uma varredura não bloqueante no pré-build.
- Examina as cenas habilitadas no Build Settings e os prefabs em `Assets/`.
- Registra GameObjects com componentes MonoBehaviour ausentes, cenas de build ausentes, divergências de GUID/caminho e erros de leitura.
- Grava `Library/RecoveryDiagnostics/missing-scripts-report.txt`.
- Não apaga componentes, não reescreve cenas/prefabs e não tenta inventar scripts ou GUIDs.

Esse relatório ajuda a identificar danos na reconstrução, mas não substitui o Editor.log completo nem prova que componentes ausentes sejam a causa da exportação falhar.

## Próximos passos para a próxima tentativa

1. Executar novamente o UBA usando a branch de diagnóstico e guardar o Editor.log completo e o build report, não apenas o resumo do wrapper.
2. Abrir o relatório `Library/RecoveryDiagnostics/missing-scripts-report.txt` nos artefatos/cache do job.
3. Localizar a primeira mensagem real de erro anterior a `Unity player export failed`; procurar especialmente falhas de IL2CPP, linker, Gradle, plugins nativos ou empacotamento Android.
4. Só então aplicar uma correção direcionada. Não desativar stripping, trocar backend ou remover componentes indiscriminadamente sem que a stack trace indique essa necessidade.

## Limitação da recuperação

Os arquivos C# gerados pelo AssetRipper/Cpp2IL não preservam a lógica original do jogo. A análise documenta 71.878 definições de métodos mapeadas, mas métodos de gameplay aparecem com corpos vazios ou retornos padrão. Por exemplo, `ChallengeManager.cs` preserva estrutura e assinaturas, não o comportamento original.

Mesmo que o projeto gere um APK, ele será uma reconstrução técnica incompleta e não equivalente ao jogo original. Para restaurar o comportamento fielmente, será necessário recuperar o projeto-fonte original ou reimplementar a lógica ausente a partir de especificações e evidências legítimas. O APK sozinho não contém os arquivos-fonte completos.
