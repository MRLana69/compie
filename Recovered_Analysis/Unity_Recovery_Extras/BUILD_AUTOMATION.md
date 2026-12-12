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

Este trecho descreve a tentativa 9. A tentativa 11 (`default-android8`, 2026-12-11) tem a stack trace completa; ver a seção seguinte. A linha `FATAL` é só o resumo do UBA.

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

## Tentativa 11 (`default-android8`, 2026-12-11): causa e correções

O log traz o erro real. Há duas falhas que travam o build:

1. **CIL Linker com `NullReferenceException` em `ResolveFromAssemblyStep.ProcessExecutable`** (ManagedStripped, exit code 1).
   Causa provável: as 63 DLLs que já estavam em `Assets/Plugins` (cópias do APK) não tinham o flag `IMAGE_FILE_DLL` (0x2000) no cabeçalho COFF. Com subsystem Console e sem entry point, o Cecil as classifica como executáveis, e o linker tenta ler um entry point que não existe.
   Correção: flag 0x2000 ligada nas 64 DLLs de `Assets/` (inclusive a TMP restaurada). `Newtonsoft.Json.dll` tem strong name; alterar o cabeçalho muda o hash, mas Mono/IL2CPP não validam essa assinatura.

2. **`Player export failed. Reason: Script attached to 'BoardValueText' ... is missing`** (1.097 avisos no log).
   - 2.478 componentes TMP (`TextMeshProUGUI`, `TMP_InputField`, `TMP_Dropdown`, `TMP_Settings`, `TMP_StyleSheet`, `TMP_FontAsset`) apontavam para o GUID `67dfb1fd…`. Esse é o GUID da DLL `Unity.TextMeshPro.dll` do APK: os `fileID` são hashes por classe, o mesmo padrão usado pelos 383 componentes de UI que referenciam `UnityEngine.UI.dll` (GUID `d3e719b5…`) e nenhum referencia o pacote uGUI.
   Correção: `Assets/Plugins/Unity.TextMeshPro.dll` restaurada com esse GUID (cópia idêntica de `assetripper_primary_content/Assemblies/`). `com.unity.textmeshpro` saiu de `Packages/manifest.json`, porque dois assemblies `Unity.TextMeshPro` causam conflito. `UnityEngine.UI.dll` passou a carregar também no Editor, já que o uGUI do pacote saiu junto.
   - 22 scripts de debug (`DebugSettings`, `DebugSpawnSettings`, `DebugAchievementsSettings`, toggles de debug) não existem no repositório. Os GUIDs não aparecem em nenhum `.meta` nem na árvore recuperada. 32 componentes órfãos foram removidos de 5 prefabs de debug, e referências a eles viraram `{fileID: 0}`. O menu de debug desses prefabs perde esses comportamentos. Para recuperá-los, é preciso extrair as classes do APK e apontar o GUID original.
   - 883 `.cs` estavam sem `.meta`. A Unity gera GUIDs novos a cada importação, e isso quebra referências. Agora todos têm `.meta` com GUID fixo.

**Não verificado:** não há Unity Editor neste ambiente. As correções foram checadas por análise estática: GUIDs de scripts resolvidos (0 não resolvidos), DLLs com flag de library, YAML dos prefabs editados sem referências pendentes. Um build de verdade ainda precisa ser rodado no UBA.

**Ainda aberto:** o log avisa `Loading addressable methods: Failed`. O pacote `com.unity.addressables` não está no manifest, e não foi adicionado porque a versão não pode ser confirmada a partir do repositório. Se o próximo log reclamar do Addressables, a versão precisa ser escolhida para 2022.3.

**Próximo passo:** rodar o UBA de novo e guardar o Editor.log completo, não só o resumo do wrapper.

## Tentativa 13 (`default-android8`, 2026-12-12): TextCoreModule

- O NRE do CIL Linker sumiu. O build agora passa do ManagedStripped e falha com `ILLink: error IL1999: Failed to resolve type TMPro.TMP_SpriteGlyph in assembly Unity.TextMeshPro`. Isso confirma que a correção do flag de DLL resolveu a primeira falha.
- Causa da falha nova: a `Unity.TextMeshPro.dll` restaurada referencia `UnityEngine.TextCoreModule`, que não resolve com a lista de pacotes atual (`Unable to resolve reference 'UnityEngine.TextCoreModule'`). Sem o assembly TMP, o `Assembly-CSharp` não carrega ("Reference has errors 'Unity.TextMeshPro'"), e aparecem os missing scripts de `Bootstrap.unity` (`App`, `BootstrapsLoader`, `SafeAreaProvider`). Esses são todos scripts do `Assembly-CSharp`, então devem sumir junto com o TMP.
- Comparando com a tentativa 11, a única diferença nos pacotes resolvidos é `com.unity.ugui@1.0.0` (e `com.unity.textmeshpro@3.0.6`, que não pode coexistir com a DLL restaurada). Por isso o `com.unity.ugui@1.0.0` voltou ao manifest, e o `UnityEngine.UI.dll` voltou a `Editor: enabled 0`, como estava no repositório original, para não duplicar o uGUI no Editor.
- Hipótese, não confirmada: o TextCore entra via ugui. Se a próxima tentativa ainda reclamar de `UnityEngine.TextCoreModule`, o próximo passo é inspecionar quais pacotes do `Library/PackageCache` referenciam esse módulo.

## Tentativa 14 (default-android8, 2026-12-12): TMP remapeado para o pacote

- NRE do linker (tentativa 11): continua resolvido.
- Erro restante: `Unable to resolve reference 'UnityEngine.TextCoreModule'` na `Unity.TextMeshPro.dll` legada. Sem ela carregar, o linker falha em `TMPro.TMP_SpriteGlyph` (IL1999) e o `Assembly-CSharp` não carrega junto. O módulo `UnityEngine.TextCoreModule` não existe no 2022.3.62f3; só existem `UnityEngine.TextCoreTextEngineModule` e `UnityEngine.TextCoreFontEngineModule`.
- A hipótese da tentativa 13 (TextCore vindo do ugui) está descartada: o log 14 repete o erro com o ugui no manifest.
- Correção: removida a DLL legada e o `.meta`; `com.unity.textmeshpro@3.0.6` voltou ao manifest. As 2574 referências que apontavam pro GUID `67dfb1fd…` (a DLL removida) foram trocadas pelos GUIDs dos scripts do pacote, com `fileID: 11500000`. Isso fecha o que a PR #2 deixou pela metade: o pacote estava no manifest, mas as cenas continuavam apontando pra DLL, e daí os missing scripts.
- GUIDs dos scripts: tirados do log da tentativa 11, que importou o pacote 3.0.6 (`Start importing Packages/com.unity.textmeshpro/... using Guid(...)`). Não foi possível consultar o repo upstream.
- fileID → classe: feito pelo conjunto de campos serializados de cada bloco, porque o fileID de script vindo de DLL não é o nome da classe.

| fileID | Classe | Refs |
|---|---|---|
| 1453722849 | TextMeshProUGUI | 2543 (2447 em prefab/asset + 96 em `.anim`) |
| 1908110080 | TMP_SubMeshUI | 6 |
| 1148083418 | TMP_Dropdown | 12 |
| -1620774994 | TMP_InputField | 2 |
| -667331979 | TMP_FontAsset | 9 |
| -395462249 | TMP_Settings | 1 |
| -1936749209 | TMP_StyleSheet | 1 |

- Verificação estática: todo GUID de script resolve (38526 refs do repo, 2574 do pacote), e o diff altera só linhas de referência.
- Não verificado: sem Unity Editor. Se o UBA reclamar de novo, o próximo passo é o `Loading addressable methods: Failed` (`com.unity.addressables` não está no manifest).

## Tentativa 15 (default-android8, 2026-12-12): TMP passa, linker falha no Firebase

- O TMP carregou: nenhum `Unable to resolve`, nenhum `will not be loaded`, nenhum missing script. O linker avançou até o nó 114/310 (tentativa 14 parou no 104/308).
- Erro atual: `ILLink: error IL1005` em `Firebase.AppUtilPINVOKE.SWIGExceptionHelper.SWIGRegisterExceptionCallbacks_AppUtil` (assembly `Firebase.App.dll`), com `System.NullReferenceException` em `MarkStep.ProcessInteropMethod`. ExitCode 3.
- A linha `Player export failed. Reason: ... IntInterval.cs ... CS0414` é só um warning que o wrapper capturou. A causa real é o linker.
- Não é regressão do TMP. O `Firebase.App.dll` entrou no repo pela PR #2 (commit `1bd5b79a`) e nunca tinha passado do linker; os erros anteriores escondiam isso.
- O DLL não está truncado: `Invoke`, `BeginInvoke`, `EndInvoke` e os tipos SWIG estão presentes, e o código-fonte recuperado bate com ele.
- Suspeita: os DLLs do Firebase no repo não são os originais do SDK. O `Firebase.App.dll` original vem com characteristics `0x0022` (EXE, subsystem console), enquanto DLL compilada por csc/Unity sai como `0x2022`. A mudança de flag da tentativa 11 só trocou o NRE anterior (`ResolveFromAssemblyStep.ProcessExecutable`) por este.
- Não confirmado: a causa exata do NRE no linker.
- Próximo passo: substituir `Assets/Plugins/Firebase.*.dll` pelos DLLs oficiais do Firebase Unity SDK na mesma versão que o projeto usa. Alternativa de teste: Managed Stripping Level = Disabled no Android. Pode não pular o linker, e não foi testada.
- Não verificado no Unity Editor.
